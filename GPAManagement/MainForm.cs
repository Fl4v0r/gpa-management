using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace GPAManagement
{
    public partial class MainForm : Form
    {
        private const string FileHeader = "GPAManagement\t1";
        private static readonly decimal[] GradePoints = { 4.5m, 4.0m, 3.5m, 3.0m, 2.5m, 2.0m, 1.5m, 1.0m, 0m };

        private sealed class Course
        {
            public int Year;
            public int Semester;
            public string Name;
            public string Category;
            public int Credits;
            public int GradeIndex;
        }

        private List<Course> courses = new List<Course>();

        public MainForm()
        {
            InitializeComponent();
            yearBox.SelectedIndex = 0;
            semesterBox.SelectedIndex = 0;
            RefreshCourses();
        }

        private void TermChanged(object sender, EventArgs e)
        {
            RefreshCourses();
        }

        private void ResetEditor()
        {
            nameBox.Clear();
            categoryBox.SelectedIndex = 0;
            creditsBox.Value = creditsBox.Minimum;
            gradeBox.SelectedIndex = 0;
        }

        private Course SelectedCourse()
        {
            return courseGrid.SelectedRows.Count == 0
                ? null
                : (Course)courseGrid.SelectedRows[0].Tag;
        }

        private void GridSelectionChanged(object sender, EventArgs e)
        {
            Course course = SelectedCourse();
            editButton.Enabled = course != null;
            deleteButton.Enabled = course != null;

            if (course == null)
                return;

            nameBox.Text = course.Name;
            categoryBox.SelectedItem = course.Category;
            creditsBox.Value = course.Credits;
            gradeBox.SelectedIndex = course.GradeIndex;
        }

        private Course ReadCourse()
        {
            string name = nameBox.Text.Trim();
            if (!ValidCourseName(name))
            {
                MessageBox.Show(this, "과목명을 입력하세요. 탭과 줄바꿈은 사용할 수 없습니다.");
                nameBox.Focus();
                return null;
            }

            return new Course
            {
                Year = yearBox.SelectedIndex + 1,
                Semester = semesterBox.SelectedIndex + 1,
                Name = name,
                Category = (string)categoryBox.SelectedItem,
                Credits = (int)creditsBox.Value,
                GradeIndex = gradeBox.SelectedIndex
            };
        }

        private static bool ValidCourseName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.IndexOfAny(new[] { '\t', '\r', '\n' }) < 0;
        }

        private void AddCourse(object sender, EventArgs e)
        {
            Course course = ReadCourse();
            if (course == null)
                return;

            courses.Add(course);
            RefreshCourses();
        }

        private void EditCourse(object sender, EventArgs e)
        {
            Course selected = SelectedCourse();
            if (selected == null)
                return;

            Course updated = ReadCourse();
            if (updated == null)
                return;

            courses[courses.IndexOf(selected)] = updated;
            RefreshCourses();
        }

        private void DeleteCourse(object sender, EventArgs e)
        {
            Course selected = SelectedCourse();
            if (selected == null)
                return;

            if (MessageBox.Show(this, "선택한 과목을 삭제하시겠습니까?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            courses.Remove(selected);
            RefreshCourses();
        }

        private void RefreshCourses()
        {
            int year = yearBox.SelectedIndex + 1;
            int semester = semesterBox.SelectedIndex + 1;
            decimal termPoints = 0;
            decimal totalPoints = 0;
            long termCredits = 0;
            long totalCredits = 0;
            courseGrid.Rows.Clear();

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
                int row = courseGrid.Rows.Add(course.Name, course.Category, course.Credits,
                    gradeBox.Items[course.GradeIndex]);
                courseGrid.Rows[row].Tag = course;
            }

            // 행을 다시 채우면 자동으로 선택될 수 있으므로 입력란도 초기화한다.
            courseGrid.ClearSelection();
            editButton.Enabled = false;
            deleteButton.Enabled = false;
            ResetEditor();
            termGpaLabel.Text = "학기 평균 평점  " + FormatGpa(termPoints, termCredits);
            totalGpaLabel.Text = "전체 평균 평점  " + FormatGpa(totalPoints, totalCredits);
        }

        private static string FormatGpa(decimal points, long credits)
        {
            return credits == 0 ? "—" : (points / credits).ToString("0.00") + " / 4.50";
        }

        private void SaveCourses(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "텍스트 파일 (*.txt)|*.txt";
                dialog.DefaultExt = "txt";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    string[] lines = new string[courses.Count + 1];
                    lines[0] = FileHeader;
                    for (int index = 0; index < courses.Count; index++)
                    {
                        Course course = courses[index];
                        lines[index + 1] = string.Join("\t", new[]
                        {
                            course.Year.ToString(CultureInfo.InvariantCulture),
                            course.Semester.ToString(CultureInfo.InvariantCulture),
                            course.Name,
                            course.Category,
                            course.Credits.ToString(CultureInfo.InvariantCulture),
                            (string)gradeBox.Items[course.GradeIndex]
                        });
                    }
                    File.WriteAllLines(dialog.FileName, lines, new UTF8Encoding(true));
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

        private void LoadCourses(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "텍스트 파일 (*.txt)|*.txt";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    List<Course> loaded = ReadCourses(dialog.FileName);
                    if (courses.Count > 0 && MessageBox.Show(this,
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

        private List<Course> ReadCourses(string path)
        {
            string[] lines = File.ReadAllLines(path, new UTF8Encoding(false, true));
            if (lines.Length == 0 || lines[0] != FileHeader)
                throw new FormatException("학점 관리 프로그램에서 저장한 텍스트 파일을 선택하세요.");

            // 파일 전체가 유효한 경우에만 현재 과목 목록을 교체한다.
            List<Course> loaded = new List<Course>();
            for (int index = 1; index < lines.Length; index++)
            {
                string[] fields = lines[index].Split('\t');
                int year;
                int semester;
                int credits;
                if (fields.Length != 6 ||
                    !int.TryParse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture, out year) ||
                    year < 1 || year > yearBox.Items.Count ||
                    !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out semester) ||
                    semester < 1 || semester > semesterBox.Items.Count ||
                    !ValidCourseName(fields[2]) || !categoryBox.Items.Contains(fields[3]) ||
                    !int.TryParse(fields[4], NumberStyles.None, CultureInfo.InvariantCulture, out credits) ||
                    credits < creditsBox.Minimum || credits > creditsBox.Maximum ||
                    !gradeBox.Items.Contains(fields[5]))
                {
                    throw new FormatException((index + 1) + "번째 줄의 과목 정보가 올바르지 않습니다.");
                }

                loaded.Add(new Course
                {
                    Year = year,
                    Semester = semester,
                    Name = fields[2],
                    Category = fields[3],
                    Credits = credits,
                    GradeIndex = gradeBox.Items.IndexOf(fields[5])
                });
            }

            return loaded;
        }

        private void ShowFileError(string action, Exception error)
        {
            MessageBox.Show(this, action + "에 실패했습니다.\n" + error.Message,
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
