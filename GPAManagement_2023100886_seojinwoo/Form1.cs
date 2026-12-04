using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace GPAManagement_2023100886_seojinwoo
{
    public partial class Form1 : Form
    {
        private const string FileHeader = "GPAManagement\t1";
        private static readonly decimal[] GradePoints = { 4.5m, 4.0m, 3.5m, 3.0m, 2.5m, 2.0m, 1.5m, 1.0m, 0m };

        private Course[] courses = new Course[0];

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmb_year.SelectedIndex = 0;
            cmb_semester.SelectedIndex = 0;
            RefreshCourses();
        }

        private void cmb_year_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshCourses();
        }

        private void cmb_semester_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshCourses();
        }

        private Course SelectedCourse()
        {
            if (dgv_courses.SelectedRows.Count == 0)
                return null;

            return (Course)dgv_courses.SelectedRows[0].Tag;
        }

        private void dgv_courses_SelectionChanged(object sender, EventArgs e)
        {
            Course course = SelectedCourse();
            btn_edit.Enabled = course != null;
            btn_delete.Enabled = course != null;

            if (course == null)
                return;

            tb_name.Text = course.Name;
            cmb_category.SelectedItem = course.Category;
            num_credits.Value = course.Credits;
            cmb_grade.SelectedIndex = course.GradeIndex;
        }

        private bool ReadCourseInput(Course course)
        {
            string name = tb_name.Text.Trim();
            if (!ValidCourseName(name))
            {
                MessageBox.Show(this, "과목명을 입력하세요. 탭과 줄바꿈은 사용할 수 없습니다.");
                tb_name.Focus();
                return false;
            }

            course.Year = cmb_year.SelectedIndex + 1;
            course.Semester = cmb_semester.SelectedIndex + 1;
            course.Name = name;
            course.Category = (string)cmb_category.SelectedItem;
            course.Credits = (int)num_credits.Value;
            course.GradeIndex = cmb_grade.SelectedIndex;
            return true;
        }

        private static bool ValidCourseName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            char[] invalidCharacters = { '\t', '\r', '\n' };
            return name.IndexOfAny(invalidCharacters) < 0;
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            Course course = new Course();
            if (!ReadCourseInput(course))
                return;

            Array.Resize(ref courses, courses.Length + 1);
            courses[courses.Length - 1] = course;
            RefreshCourses();
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            Course selected = SelectedCourse();
            if (selected == null)
                return;

            if (!ReadCourseInput(selected))
                return;
            RefreshCourses();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            Course selected = SelectedCourse();
            if (selected == null)
                return;

            if (MessageBox.Show(this, "선택한 과목을 삭제하시겠습니까?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            for (int index = 0; index < courses.Length; index++)
            {
                if (courses[index] == selected)
                {
                    // 삭제한 자리 뒤의 과목을 한 칸씩 앞으로 옮긴다.
                    for (int next = index + 1; next < courses.Length; next++)
                        courses[next - 1] = courses[next];

                    Array.Resize(ref courses, courses.Length - 1);
                    RefreshCourses();
                    break;
                }
            }
        }

        private void RefreshCourses()
        {
            int year = cmb_year.SelectedIndex + 1;
            int semester = cmb_semester.SelectedIndex + 1;
            if (year == 0 || semester == 0)
                return;

            decimal termPoints = 0;
            decimal totalPoints = 0;
            long termCredits = 0;
            long totalCredits = 0;
            dgv_courses.Rows.Clear();

            // 과목별 평점에 학점을 곱하고, 합계를 해당 범위의 학점 합계로 나눈다.
            foreach (Course course in courses)
            {
                decimal points = GradePoints[course.GradeIndex] * course.Credits;
                totalPoints += points;
                totalCredits += course.Credits;

                if (course.Year != year || course.Semester != semester)
                    continue;

                termPoints += points;
                termCredits += course.Credits;
                int row = dgv_courses.Rows.Add(course.Name, course.Category, course.Credits,
                    cmb_grade.Items[course.GradeIndex]);
                dgv_courses.Rows[row].Tag = course;
            }

            // 행을 다시 채우면 자동으로 선택될 수 있으므로 입력란도 초기화한다.
            dgv_courses.ClearSelection();
            btn_edit.Enabled = false;
            btn_delete.Enabled = false;
            tb_name.Clear();
            cmb_category.SelectedIndex = 0;
            num_credits.Value = num_credits.Minimum;
            cmb_grade.SelectedIndex = 0;
            lbl_termGpa.Text = "학기 평균 평점  " + FormatGpa(termPoints, termCredits);
            lbl_totalGpa.Text = "전체 평균 평점  " + FormatGpa(totalPoints, totalCredits);
        }

        private static string FormatGpa(decimal points, long credits)
        {
            if (credits == 0)
                return "—";

            decimal average = points / credits;
            return average.ToString("0.00") + " / 4.50";
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "텍스트 파일 (*.txt)|*.txt";
                dialog.DefaultExt = "txt";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    using (StreamWriter writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                    {
                        writer.WriteLine(FileHeader);
                        foreach (Course course in courses)
                        {
                            string line = string.Format(CultureInfo.InvariantCulture, "{0}\t{1}\t{2}\t{3}\t{4}\t{5}",
                                course.Year, course.Semester, course.Name, course.Category, course.Credits,
                                cmb_grade.Items[course.GradeIndex]);
                            writer.WriteLine(line);
                        }
                    }
                }
                catch (IOException ex)
                {
                    ShowFileError("저장", ex);
                }
                catch (UnauthorizedAccessException ex)
                {
                    ShowFileError("저장", ex);
                }
            }
        }

        private void btn_load_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "텍스트 파일 (*.txt)|*.txt";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    Course[] loaded = ReadCourses(dialog.FileName);
                    if (courses.Length > 0 && MessageBox.Show(this,
                        "현재 목록을 파일의 과목으로 바꾸시겠습니까? 저장하지 않은 변경 사항은 사라집니다.",
                        Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;

                    courses = loaded;
                    RefreshCourses();
                }
                catch (IOException ex)
                {
                    ShowFileError("불러오기", ex);
                }
                catch (UnauthorizedAccessException ex)
                {
                    ShowFileError("불러오기", ex);
                }
                catch (FormatException ex)
                {
                    ShowFileError("불러오기", ex);
                }
                catch (DecoderFallbackException ex)
                {
                    ShowFileError("불러오기", ex);
                }
            }
        }

        private Course[] ReadCourses(string path)
        {
            // 검사가 끝날 때까지 기존 목록과 별도 배열에 보관한다.
            Course[] loaded = new Course[8];
            int count = 0;
            using (StreamReader reader = new StreamReader(path, new UTF8Encoding(false, true)))
            {
                if (reader.ReadLine() != FileHeader)
                    throw new FormatException("학점 관리 프로그램에서 저장한 텍스트 파일을 선택하세요.");

                string line = reader.ReadLine();
                while (line != null)
                {
                    string[] fields = line.Split('\t');
                    int year;
                    int semester;
                    int credits;
                    if (fields.Length != 6 ||
                        !int.TryParse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture, out year) ||
                        year < 1 || year > cmb_year.Items.Count ||
                        !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out semester) ||
                        semester < 1 || semester > cmb_semester.Items.Count ||
                        !ValidCourseName(fields[2]) || !cmb_category.Items.Contains(fields[3]) ||
                        !int.TryParse(fields[4], NumberStyles.None, CultureInfo.InvariantCulture, out credits) ||
                        credits < num_credits.Minimum || credits > num_credits.Maximum ||
                        !cmb_grade.Items.Contains(fields[5]))
                    {
                        throw new FormatException((count + 2) + "번째 줄의 과목 정보가 올바르지 않습니다.");
                    }

                    Course course = new Course();
                    course.Year = year;
                    course.Semester = semester;
                    course.Name = fields[2];
                    course.Category = fields[3];
                    course.Credits = credits;
                    course.GradeIndex = cmb_grade.Items.IndexOf(fields[5]);

                    if (count == loaded.Length)
                        Array.Resize(ref loaded, loaded.Length * 2);
                    loaded[count] = course;
                    count++;
                    line = reader.ReadLine();
                }
            }

            Array.Resize(ref loaded, count);
            return loaded;
        }

        private void ShowFileError(string action, Exception error)
        {
            MessageBox.Show(this, action + "에 실패했습니다.\n" + error.Message,
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    class Course
    {
        public int Year;
        public int Semester;
        public string Name;
        public string Category;
        public int Credits;
        public int GradeIndex;
    }
}
