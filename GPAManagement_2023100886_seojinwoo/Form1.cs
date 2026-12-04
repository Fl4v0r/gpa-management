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
        private static readonly double[] GradePoints = { 4.5, 4.0, 3.5, 3.0, 2.5, 2.0, 1.5, 1.0, 0 };

        private Subject[] subjects = new Subject[0];

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmb_year.SelectedIndex = 0;
            cmb_semester.SelectedIndex = 0;
            RefreshSubjects();
        }

        private void cmb_year_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSubjects();
        }

        private void cmb_semester_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSubjects();
        }

        // 선택한 표 행에 연결된 과목을 반환한다.
        private Subject SelectedSubject()
        {
            if (dgv_subjects.SelectedRows.Count == 0)
                return null;

            return (Subject)dgv_subjects.SelectedRows[0].Tag;
        }

        private void dgv_subjects_SelectionChanged(object sender, EventArgs e)
        {
            Subject subject = SelectedSubject();
            btn_edit.Enabled = (subject != null);
            btn_delete.Enabled = (subject != null);

            if (subject == null)
                return;

            tb_subject_name.Text = subject.Name;
            cmb_category.SelectedItem = subject.Category;
            num_credits.Value = subject.Credits;
            cmb_grade.SelectedIndex = subject.GradeIndex;
        }

        // 입력값을 확인하고 과목 정보에 반영한다.
        private bool ReadSubjectInput(Subject subject)
        {
            string name = tb_subject_name.Text.Trim();
            if (!ValidSubjectName(name))
            {
                MessageBox.Show(this, "과목명을 입력하세요. 탭과 줄바꿈은 사용할 수 없습니다.");
                return false;
            }

            subject.Year = cmb_year.SelectedIndex + 1;
            subject.Semester = cmb_semester.SelectedIndex + 1;
            subject.Name = name;
            subject.Category = (string)cmb_category.SelectedItem;
            subject.Credits = (int)num_credits.Value;
            subject.GradeIndex = cmb_grade.SelectedIndex;
            return true;
        }

        // 과목명이 비어 있거나 파일 구분 문자를 포함하는지 확인한다.
        private static bool ValidSubjectName(string name)
        {
            if (name == null || name.Trim() == "")
                return false;

            foreach (char character in name)
            {
                if (character == '\t' || character == '\r' || character == '\n')
                    return false;
            }

            return true;
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            Subject subject = new Subject();
            if (!ReadSubjectInput(subject))
                return;

            Array.Resize(ref subjects, subjects.Length + 1);
            subjects[subjects.Length - 1] = subject;
            RefreshSubjects();
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            Subject selected = SelectedSubject();
            if (selected == null)
                return;

            if (!ReadSubjectInput(selected))
                return;
            RefreshSubjects();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            Subject selected = SelectedSubject();
            if (selected == null)
                return;

            if (MessageBox.Show(this, "선택한 과목을 삭제하시겠습니까?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            for (int index = 0; index < subjects.Length; index++)
            {
                if (subjects[index] == selected)
                {
                    // 삭제한 자리 뒤의 과목을 한 칸씩 앞으로 옮긴다.
                    for (int next = index + 1; next < subjects.Length; next++)
                        subjects[next - 1] = subjects[next];

                    Array.Resize(ref subjects, subjects.Length - 1);
                    RefreshSubjects();
                    break;
                }
            }
        }

        // 선택한 학기의 목록을 다시 그리고 학기별·전체 평점을 갱신한다.
        private void RefreshSubjects()
        {
            int year = cmb_year.SelectedIndex + 1;
            int semester = cmb_semester.SelectedIndex + 1;
            if (year == 0 || semester == 0)
                return;

            double termPoints = 0;
            double totalPoints = 0;
            long termCredits = 0;
            long totalCredits = 0;
            dgv_subjects.Rows.Clear();

            // 과목별 평점에 학점을 곱하고, 합계를 해당 범위의 학점 합계로 나눈다.
            foreach (Subject subject in subjects)
            {
                double points = GradePoints[subject.GradeIndex] * subject.Credits;
                totalPoints += points;
                totalCredits += subject.Credits;

                if (subject.Year != year || subject.Semester != semester)
                    continue;

                termPoints += points;
                termCredits += subject.Credits;
                int row = dgv_subjects.Rows.Add(subject.Name, subject.Category, subject.Credits,
                    cmb_grade.Items[subject.GradeIndex]);
                dgv_subjects.Rows[row].Tag = subject;
            }

            // 행을 다시 채우면 자동으로 선택될 수 있으므로 입력란도 초기화한다.
            dgv_subjects.ClearSelection();
            btn_edit.Enabled = false;
            btn_delete.Enabled = false;
            tb_subject_name.Text = "";
            cmb_category.SelectedIndex = 0;
            num_credits.Value = num_credits.Minimum;
            cmb_grade.SelectedIndex = 0;
            lbl_termGpa.Text = "학기 평균 평점  " + FormatGpa(termPoints, termCredits);
            lbl_totalGpa.Text = "전체 평균 평점  " + FormatGpa(totalPoints, totalCredits);
        }

        // 가중 평점을 소수점 둘째 자리까지 표시한다.
        private static string FormatGpa(double points, long credits)
        {
            if (credits == 0)
                return "—";

            // 100을 곱한 값으로 먼저 계산해 기존의 소수점 둘째 자리 반올림을 유지한다.
            double average = Math.Round(points * 100 / credits, MidpointRounding.AwayFromZero) / 100;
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
                    // UTF-8 BOM을 포함해 이전 버전과 같은 형식으로 저장한다.
                    using (StreamWriter writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                    {
                        writer.WriteLine(FileHeader);
                        foreach (Subject subject in subjects)
                        {
                            string line = string.Format(CultureInfo.InvariantCulture, "{0}\t{1}\t{2}\t{3}\t{4}\t{5}",
                                subject.Year, subject.Semester, subject.Name, subject.Category, subject.Credits,
                                cmb_grade.Items[subject.GradeIndex]);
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
                    Subject[] loaded = ReadSubjects(dialog.FileName);
                    if (subjects.Length > 0 && MessageBox.Show(this,
                        "현재 목록을 파일의 과목으로 바꾸시겠습니까? 저장하지 않은 변경 사항은 사라집니다.",
                        Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;

                    subjects = loaded;
                    RefreshSubjects();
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

        // 파일을 한 줄씩 검사해 과목 배열로 읽는다.
        private Subject[] ReadSubjects(string path)
        {
            // 검사가 끝날 때까지 기존 목록과 별도 배열에 보관한다.
            Subject[] loaded = new Subject[8];
            int count = 0;
            // 잘못된 UTF-8 바이트를 만나면 읽기를 중단한다.
            using (StreamReader reader = new StreamReader(path, new UTF8Encoding(false, true)))
            {
                if (reader.ReadLine() != FileHeader)
                    throw new FormatException("학점 관리 프로그램에서 저장한 텍스트 파일을 선택하세요.");

                string line = reader.ReadLine();
                while (line != null)
                {
                    string[] fields = line.Split('\t');
                    string rowError = (count + 2) + "번째 줄의 과목 정보가 올바르지 않습니다.";
                    if (fields.Length != 6)
                        throw new FormatException(rowError);

                    int year;
                    int semester;
                    int credits;
                    try
                    {
                        // 부호와 공백을 허용하지 않아 기존 파일의 숫자 규칙을 유지한다.
                        year = int.Parse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture);
                        semester = int.Parse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture);
                        credits = int.Parse(fields[4], NumberStyles.None, CultureInfo.InvariantCulture);
                    }
                    catch (FormatException)
                    {
                        throw new FormatException(rowError);
                    }
                    catch (OverflowException)
                    {
                        throw new FormatException(rowError);
                    }

                    bool categoryFound = false;
                    foreach (string category in cmb_category.Items)
                    {
                        if (category == fields[3])
                        {
                            categoryFound = true;
                            break;
                        }
                    }

                    int gradeIndex = -1;
                    for (int index = 0; index < cmb_grade.Items.Count; index++)
                    {
                        if ((string)cmb_grade.Items[index] == fields[5])
                        {
                            gradeIndex = index;
                            break;
                        }
                    }

                    if (year < 1 || year > cmb_year.Items.Count ||
                        semester < 1 || semester > cmb_semester.Items.Count ||
                        credits < num_credits.Minimum || credits > num_credits.Maximum ||
                        !ValidSubjectName(fields[2]) || !categoryFound || gradeIndex == -1)
                    {
                        throw new FormatException(rowError);
                    }

                    Subject subject = new Subject();
                    subject.Year = year;
                    subject.Semester = semester;
                    subject.Name = fields[2];
                    subject.Category = fields[3];
                    subject.Credits = credits;
                    subject.GradeIndex = gradeIndex;

                    if (count == loaded.Length)
                        Array.Resize(ref loaded, loaded.Length * 2);
                    loaded[count] = subject;
                    count++;
                    line = reader.ReadLine();
                }
            }

            Array.Resize(ref loaded, count);
            return loaded;
        }

        // 저장이나 불러오기에 실패한 이유를 보여 준다.
        private void ShowFileError(string action, Exception error)
        {
            MessageBox.Show(this, action + "에 실패했습니다.\n" + error.Message,
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    class Subject
    {
        public int Year;
        public int Semester;
        public string Name = "";
        public string Category = "";
        public int Credits;
        public int GradeIndex;
    }
}
