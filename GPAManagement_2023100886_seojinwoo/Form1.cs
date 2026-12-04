using System;
using System.IO;
using System.Windows.Forms;

namespace GPAManagement_2023100886_seojinwoo
{
    public partial class Form1 : Form
    {
        private string FileHeader = "GPAManagement\t1";
        private string[] GradedResults = { "A+", "A0", "B+", "B0", "C+", "C0", "D+", "D0", "F" };
        private double[] GradePoints = { 4.5, 4.0, 3.5, 3.0, 2.5, 2.0, 1.5, 1.0, 0 };

        private Subject[] subjects = new Subject[0];

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string path = GetAutoSavePath();
                if (File.Exists(path))
                    subjects = ReadSubjects(path);
                else
                {
                    string initialPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "grades.txt");
                    if (File.Exists(initialPath))
                        subjects = ReadSubjects(initialPath);
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(this, "시작할 때 과목을 불러오지 못했습니다.\n" + error.Message,
                    Text, MessageBoxButtons.OK);
            }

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

        // 선택한 과목을 반환하는 함수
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

        // 입력값을 확인하고 과목에 반영하는 함수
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

        // 과목명 유효성 검사 함수
        private bool ValidSubjectName(string name)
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
            AutoSaveSubjects();
            RefreshSubjects();
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            Subject selected = SelectedSubject();
            if (selected == null)
                return;

            if (!ReadSubjectInput(selected))
                return;

            AutoSaveSubjects();
            RefreshSubjects();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            Subject selected = SelectedSubject();
            if (selected == null)
                return;

            if (MessageBox.Show(this, "선택한 과목을 삭제하시겠습니까?", Text,
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            for (int index = 0; index < subjects.Length; index++)
            {
                if (subjects[index] == selected)
                {
                    for (int next = index + 1; next < subjects.Length; next++)
                        subjects[next - 1] = subjects[next];

                    Array.Resize(ref subjects, subjects.Length - 1);
                    AutoSaveSubjects();
                    RefreshSubjects();
                    break;
                }
            }
        }

        // 과목 목록과 평균 평점을 갱신하는 함수
        private void RefreshSubjects()
        {
            int year = cmb_year.SelectedIndex + 1;
            int semester = cmb_semester.SelectedIndex + 1;
            if (year == 0 || semester == 0)
                return;

            double termPoints = 0;
            double totalPoints = 0;
            int termCredits = 0;
            int totalCredits = 0;
            dgv_subjects.Rows.Clear();

            foreach (Subject subject in subjects)
            {
                string grade = (string)cmb_grade.Items[subject.GradeIndex];
                int pointIndex = GetGradePointIndex(grade);
                bool inSelectedTerm = (subject.Year == year && subject.Semester == semester);
                if (pointIndex >= 0)
                {
                    double points = GradePoints[pointIndex] * subject.Credits;
                    totalPoints += points;
                    totalCredits += subject.Credits;
                    if (inSelectedTerm)
                    {
                        termPoints += points;
                        termCredits += subject.Credits;
                    }
                }

                if (!inSelectedTerm)
                    continue;

                int row = dgv_subjects.Rows.Add(subject.Name, subject.Category, subject.Credits, grade);
                dgv_subjects.Rows[row].Tag = subject;
            }

            dgv_subjects.ClearSelection();
            btn_edit.Enabled = false;
            btn_delete.Enabled = false;
            tb_subject_name.Text = "";
            cmb_category.SelectedIndex = 0;
            num_credits.Value = 1;
            cmb_grade.SelectedItem = "미입력";
            lbl_termGpa.Text = "학기 평균 평점  " + FormatGpa(termPoints, termCredits);
            lbl_totalGpa.Text = "전체 평균 평점  " + FormatGpa(totalPoints, totalCredits);
        }

        // 평점에 반영되는 성적의 배열 위치를 찾는 함수
        private int GetGradePointIndex(string grade)
        {
            for (int index = 0; index < GradedResults.Length; index++)
            {
                if (GradedResults[index] == grade)
                    return index;
            }

            return -1;
        }

        // 평균 평점 계산 및 표시용 함수
        private string FormatGpa(double points, int credits)
        {
            if (credits == 0)
                return "—";

            double average = points / credits;
            return average.ToString("0.00") + " / 4.50";
        }

        private void btn_save_Click(object sender, EventArgs eventArgs)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "텍스트 파일 (*.txt)|*.txt";
                dialog.DefaultExt = "txt";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    WriteSubjects(dialog.FileName);
                }
                catch (Exception e)
                {
                    MessageBox.Show(this, "저장에 실패했습니다.\n" + e.Message,
                        Text, MessageBoxButtons.OK);
                }
            }
        }

        private void btn_load_Click(object sender, EventArgs eventArgs)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "텍스트 파일 (*.txt)|*.txt";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    Subject[] loaded = ReadSubjects(dialog.FileName);
                    if (subjects.Length > 0 && MessageBox.Show(this,
                        "현재 목록을 파일의 과목으로 바꾸시겠습니까? 저장하지 않은 변경 사항은 사라집니다.",
                        Text, MessageBoxButtons.YesNo) != DialogResult.Yes)
                        return;

                    subjects = loaded;
                    RefreshSubjects();
                }
                catch (Exception e)
                {
                    MessageBox.Show(this, "불러오기에 실패했습니다.\n" + e.Message,
                        Text, MessageBoxButtons.OK);
                }
            }
        }

        // 사용자별 자동 저장 파일의 경로를 구하는 함수
        private string GetAutoSavePath()
        {
            string localData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localData, "GPAManagement", "grades-user.txt");
        }

        // 현재 과목을 텍스트 파일로 저장하는 함수
        private void WriteSubjects(string path)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                writer.WriteLine(FileHeader);
                foreach (Subject subject in subjects)
                {
                    string line = string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5}",
                        subject.Year, subject.Semester, subject.Name, subject.Category, subject.Credits,
                        cmb_grade.Items[subject.GradeIndex]);
                    writer.WriteLine(line);
                }
            }
        }

        // 임시 파일 쓰기를 마친 뒤 자동 저장 파일을 교체하는 함수
        private void AutoSaveSubjects()
        {
            try
            {
                string path = GetAutoSavePath();
                string directory = Path.GetDirectoryName(path);
                Directory.CreateDirectory(directory);
                string temporaryPath = Path.Combine(directory, Path.GetRandomFileName());
                try
                {
                    WriteSubjects(temporaryPath);
                    if (File.Exists(path))
                        File.Replace(temporaryPath, path, null);
                    else
                        File.Move(temporaryPath, path);
                }
                finally
                {
                    if (File.Exists(temporaryPath))
                        File.Delete(temporaryPath);
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(this, "자동 저장에 실패했습니다.\n" + error.Message,
                    Text, MessageBoxButtons.OK);
            }
        }

        // 파일을 검사하고 과목 배열로 읽는 함수
        private Subject[] ReadSubjects(string path)
        {
            Subject[] loaded = new Subject[0];
            using (StreamReader reader = new StreamReader(path))
            {
                if (reader.ReadLine() != FileHeader)
                    throw new FormatException("학점 관리 프로그램에서 저장한 텍스트 파일을 선택하세요.");

                string line = reader.ReadLine();
                while (line != null)
                {
                    string[] fields = line.Split('\t');
                    string rowError = (loaded.Length + 2) + "번째 줄의 과목 정보가 올바르지 않습니다.";
                    if (fields.Length != 6)
                        throw new FormatException(rowError);

                    int year = int.Parse(fields[0]);
                    int semester = int.Parse(fields[1]);
                    int credits = int.Parse(fields[4]);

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

                    Array.Resize(ref loaded, loaded.Length + 1);
                    loaded[loaded.Length - 1] = subject;
                    line = reader.ReadLine();
                }
            }

            return loaded;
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
