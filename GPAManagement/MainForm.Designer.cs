using System.Drawing;
using System.Windows.Forms;

namespace GPAManagement
{
    partial class MainForm
    {
        private Label yearLabel;
        private ComboBox yearBox;
        private Label semesterLabel;
        private ComboBox semesterBox;
        private Label nameLabel;
        private Label categoryLabel;
        private Label creditsLabel;
        private Label gradeLabel;
        private TextBox nameBox;
        private ComboBox categoryBox;
        private NumericUpDown creditsBox;
        private ComboBox gradeBox;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private DataGridView courseGrid;
        private Label termGpaLabel;
        private Label totalGpaLabel;
        private Button saveButton;
        private Button loadButton;
        private DataGridViewTextBoxColumn nameColumn;
        private DataGridViewTextBoxColumn categoryColumn;
        private DataGridViewTextBoxColumn creditsColumn;
        private DataGridViewTextBoxColumn gradeColumn;

        private void InitializeComponent()
        {
            yearLabel = new Label();
            yearBox = new ComboBox();
            semesterLabel = new Label();
            semesterBox = new ComboBox();
            nameLabel = new Label();
            categoryLabel = new Label();
            creditsLabel = new Label();
            gradeLabel = new Label();
            nameBox = new TextBox();
            categoryBox = new ComboBox();
            creditsBox = new NumericUpDown();
            gradeBox = new ComboBox();
            addButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            courseGrid = new DataGridView();
            termGpaLabel = new Label();
            totalGpaLabel = new Label();
            saveButton = new Button();
            loadButton = new Button();
            nameColumn = new DataGridViewTextBoxColumn();
            categoryColumn = new DataGridViewTextBoxColumn();
            creditsColumn = new DataGridViewTextBoxColumn();
            gradeColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)creditsBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)courseGrid).BeginInit();
            SuspendLayout();

            nameColumn.Name = "nameColumn";
            nameColumn.HeaderText = "과목명";
            nameColumn.FillWeight = 48F;
            nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

            categoryColumn.Name = "categoryColumn";
            categoryColumn.HeaderText = "이수 구분";
            categoryColumn.FillWeight = 22F;
            categoryColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

            creditsColumn.Name = "creditsColumn";
            creditsColumn.HeaderText = "학점";
            creditsColumn.FillWeight = 15F;
            creditsColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

            gradeColumn.Name = "gradeColumn";
            gradeColumn.HeaderText = "성적";
            gradeColumn.FillWeight = 15F;
            gradeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

            yearLabel.Name = "yearLabel";
            yearLabel.Location = new Point(16, 20);
            yearLabel.AutoSize = true;
            yearLabel.Text = "학년";

            yearBox.Name = "yearBox";
            yearBox.Location = new Point(62, 16);
            yearBox.DropDownStyle = ComboBoxStyle.DropDownList;
            yearBox.Items.AddRange(new object[] { "1학년", "2학년", "3학년", "4학년" });
            yearBox.Size = new Size(95, 23);
            yearBox.TabIndex = 0;

            semesterLabel.Name = "semesterLabel";
            semesterLabel.Location = new Point(180, 20);
            semesterLabel.AutoSize = true;
            semesterLabel.Text = "학기";

            semesterBox.Name = "semesterBox";
            semesterBox.Location = new Point(226, 16);
            semesterBox.DropDownStyle = ComboBoxStyle.DropDownList;
            semesterBox.Items.AddRange(new object[] { "1학기", "2학기" });
            semesterBox.Size = new Size(95, 23);
            semesterBox.TabIndex = 1;

            nameLabel.Name = "nameLabel";
            nameLabel.Location = new Point(16, 59);
            nameLabel.AutoSize = true;
            nameLabel.Text = "과목명";

            categoryLabel.Name = "categoryLabel";
            categoryLabel.Location = new Point(329, 59);
            categoryLabel.AutoSize = true;
            categoryLabel.Text = "이수 구분";

            creditsLabel.Name = "creditsLabel";
            creditsLabel.Location = new Point(478, 59);
            creditsLabel.AutoSize = true;
            creditsLabel.Text = "학점";

            gradeLabel.Name = "gradeLabel";
            gradeLabel.Location = new Point(581, 59);
            gradeLabel.AutoSize = true;
            gradeLabel.Text = "성적";

            nameBox.Name = "nameBox";
            nameBox.Location = new Point(16, 80);
            nameBox.Size = new Size(298, 23);
            nameBox.TabIndex = 2;

            categoryBox.Name = "categoryBox";
            categoryBox.Location = new Point(329, 80);
            categoryBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryBox.Items.AddRange(new object[] { "전공", "교양", "기타" });
            categoryBox.Size = new Size(134, 23);
            categoryBox.TabIndex = 3;

            creditsBox.Name = "creditsBox";
            creditsBox.Location = new Point(478, 80);
            creditsBox.Minimum = 1;
            creditsBox.Maximum = 99;
            creditsBox.Size = new Size(88, 23);
            creditsBox.Value = 1;
            creditsBox.TabIndex = 4;

            gradeBox.Name = "gradeBox";
            gradeBox.Location = new Point(581, 80);
            gradeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            gradeBox.Items.AddRange(new object[] { "A+", "A0", "B+", "B0", "C+", "C0", "D+", "D0", "F" });
            gradeBox.Size = new Size(117, 23);
            gradeBox.TabIndex = 5;

            addButton.Name = "addButton";
            addButton.Location = new Point(16, 117);
            addButton.Size = new Size(92, 30);
            addButton.Text = "추가";
            addButton.UseVisualStyleBackColor = true;
            addButton.TabIndex = 6;

            editButton.Name = "editButton";
            editButton.Location = new Point(116, 117);
            editButton.Size = new Size(92, 30);
            editButton.Text = "수정";
            editButton.UseVisualStyleBackColor = true;
            editButton.TabIndex = 7;

            deleteButton.Name = "deleteButton";
            deleteButton.Location = new Point(216, 117);
            deleteButton.Size = new Size(92, 30);
            deleteButton.Text = "삭제";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.TabIndex = 8;

            courseGrid.Name = "courseGrid";
            courseGrid.Location = new Point(16, 160);
            courseGrid.AllowUserToAddRows = false;
            courseGrid.AllowUserToDeleteRows = false;
            courseGrid.AllowUserToResizeRows = false;
            courseGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            courseGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            courseGrid.Columns.AddRange(new DataGridViewColumn[] { nameColumn, categoryColumn, creditsColumn, gradeColumn });
            courseGrid.MultiSelect = false;
            courseGrid.ReadOnly = true;
            courseGrid.RowHeadersVisible = false;
            courseGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            courseGrid.Size = new Size(682, 254);
            courseGrid.TabIndex = 9;

            termGpaLabel.Name = "termGpaLabel";
            termGpaLabel.Location = new Point(16, 435);
            termGpaLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            termGpaLabel.AutoSize = true;
            termGpaLabel.Text = "학기 평균 평점  —";

            totalGpaLabel.Name = "totalGpaLabel";
            totalGpaLabel.Location = new Point(16, 464);
            totalGpaLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            totalGpaLabel.AutoSize = true;
            totalGpaLabel.Text = "전체 평균 평점  —";

            saveButton.Name = "saveButton";
            saveButton.Location = new Point(484, 444);
            saveButton.Size = new Size(100, 30);
            saveButton.Text = "저장";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveButton.TabIndex = 10;

            loadButton.Name = "loadButton";
            loadButton.Location = new Point(598, 444);
            loadButton.Size = new Size(100, 30);
            loadButton.Text = "불러오기";
            loadButton.UseVisualStyleBackColor = true;
            loadButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            loadButton.TabIndex = 11;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 492);
            MinimumSize = new Size(730, 445);
            Name = "MainForm";
            Text = "대학생 학점 관리 프로그램";
            Controls.Add(yearLabel);
            Controls.Add(yearBox);
            Controls.Add(semesterLabel);
            Controls.Add(semesterBox);
            Controls.Add(nameLabel);
            Controls.Add(categoryLabel);
            Controls.Add(creditsLabel);
            Controls.Add(gradeLabel);
            Controls.Add(nameBox);
            Controls.Add(categoryBox);
            Controls.Add(creditsBox);
            Controls.Add(gradeBox);
            Controls.Add(addButton);
            Controls.Add(editButton);
            Controls.Add(deleteButton);
            Controls.Add(courseGrid);
            Controls.Add(termGpaLabel);
            Controls.Add(totalGpaLabel);
            Controls.Add(saveButton);
            Controls.Add(loadButton);

            addButton.Click += AddCourse;
            editButton.Click += EditCourse;
            deleteButton.Click += DeleteCourse;
            saveButton.Click += SaveCourses;
            loadButton.Click += LoadCourses;
            yearBox.SelectedIndexChanged += TermChanged;
            semesterBox.SelectedIndexChanged += TermChanged;
            courseGrid.SelectionChanged += GridSelectionChanged;
            ((System.ComponentModel.ISupportInitialize)creditsBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)courseGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
