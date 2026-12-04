using System.Drawing;
using System.Windows.Forms;

namespace GPAManagement
{
    partial class Form1
    {
        private Label lbl_year;
        private ComboBox cmb_year;
        private Label lbl_semester;
        private ComboBox cmb_semester;
        private Label lbl_name;
        private Label lbl_category;
        private Label lbl_credits;
        private Label lbl_grade;
        private TextBox tb_name;
        private ComboBox cmb_category;
        private NumericUpDown num_credits;
        private ComboBox cmb_grade;
        private Button btn_add;
        private Button btn_edit;
        private Button btn_delete;
        private DataGridView dgv_courses;
        private Label lbl_termGpa;
        private Label lbl_totalGpa;
        private Button btn_save;
        private Button btn_load;
        private DataGridViewTextBoxColumn col_name;
        private DataGridViewTextBoxColumn col_category;
        private DataGridViewTextBoxColumn col_credits;
        private DataGridViewTextBoxColumn col_grade;

        private void InitializeComponent()
        {
            lbl_year = new Label();
            cmb_year = new ComboBox();
            lbl_semester = new Label();
            cmb_semester = new ComboBox();
            lbl_name = new Label();
            lbl_category = new Label();
            lbl_credits = new Label();
            lbl_grade = new Label();
            tb_name = new TextBox();
            cmb_category = new ComboBox();
            num_credits = new NumericUpDown();
            cmb_grade = new ComboBox();
            btn_add = new Button();
            btn_edit = new Button();
            btn_delete = new Button();
            dgv_courses = new DataGridView();
            lbl_termGpa = new Label();
            lbl_totalGpa = new Label();
            btn_save = new Button();
            btn_load = new Button();
            col_name = new DataGridViewTextBoxColumn();
            col_category = new DataGridViewTextBoxColumn();
            col_credits = new DataGridViewTextBoxColumn();
            col_grade = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)num_credits).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv_courses).BeginInit();
            SuspendLayout();

            col_name.Name = "col_name";
            col_name.HeaderText = "과목명";
            col_name.FillWeight = 48F;
            col_name.SortMode = DataGridViewColumnSortMode.NotSortable;

            col_category.Name = "col_category";
            col_category.HeaderText = "이수 구분";
            col_category.FillWeight = 22F;
            col_category.SortMode = DataGridViewColumnSortMode.NotSortable;

            col_credits.Name = "col_credits";
            col_credits.HeaderText = "학점";
            col_credits.FillWeight = 15F;
            col_credits.SortMode = DataGridViewColumnSortMode.NotSortable;

            col_grade.Name = "col_grade";
            col_grade.HeaderText = "성적";
            col_grade.FillWeight = 15F;
            col_grade.SortMode = DataGridViewColumnSortMode.NotSortable;

            lbl_year.Name = "lbl_year";
            lbl_year.Location = new Point(16, 20);
            lbl_year.AutoSize = true;
            lbl_year.Text = "학년";

            cmb_year.Name = "cmb_year";
            cmb_year.Location = new Point(62, 16);
            cmb_year.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_year.Items.AddRange(new object[] { "1학년", "2학년", "3학년", "4학년" });
            cmb_year.Size = new Size(95, 23);
            cmb_year.TabIndex = 0;

            lbl_semester.Name = "lbl_semester";
            lbl_semester.Location = new Point(180, 20);
            lbl_semester.AutoSize = true;
            lbl_semester.Text = "학기";

            cmb_semester.Name = "cmb_semester";
            cmb_semester.Location = new Point(226, 16);
            cmb_semester.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_semester.Items.AddRange(new object[] { "1학기", "2학기" });
            cmb_semester.Size = new Size(95, 23);
            cmb_semester.TabIndex = 1;

            lbl_name.Name = "lbl_name";
            lbl_name.Location = new Point(16, 59);
            lbl_name.AutoSize = true;
            lbl_name.Text = "과목명";

            lbl_category.Name = "lbl_category";
            lbl_category.Location = new Point(329, 59);
            lbl_category.AutoSize = true;
            lbl_category.Text = "이수 구분";

            lbl_credits.Name = "lbl_credits";
            lbl_credits.Location = new Point(478, 59);
            lbl_credits.AutoSize = true;
            lbl_credits.Text = "학점";

            lbl_grade.Name = "lbl_grade";
            lbl_grade.Location = new Point(581, 59);
            lbl_grade.AutoSize = true;
            lbl_grade.Text = "성적";

            tb_name.Name = "tb_name";
            tb_name.Location = new Point(16, 80);
            tb_name.Size = new Size(298, 23);
            tb_name.TabIndex = 2;

            cmb_category.Name = "cmb_category";
            cmb_category.Location = new Point(329, 80);
            cmb_category.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_category.Items.AddRange(new object[] { "전공", "교양", "기타" });
            cmb_category.Size = new Size(134, 23);
            cmb_category.TabIndex = 3;

            num_credits.Name = "num_credits";
            num_credits.Location = new Point(478, 80);
            num_credits.Minimum = 1;
            num_credits.Maximum = 99;
            num_credits.Size = new Size(88, 23);
            num_credits.Value = 1;
            num_credits.TabIndex = 4;

            cmb_grade.Name = "cmb_grade";
            cmb_grade.Location = new Point(581, 80);
            cmb_grade.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_grade.Items.AddRange(new object[] { "A+", "A0", "B+", "B0", "C+", "C0", "D+", "D0", "F" });
            cmb_grade.Size = new Size(117, 23);
            cmb_grade.TabIndex = 5;

            btn_add.Name = "btn_add";
            btn_add.Location = new Point(16, 117);
            btn_add.Size = new Size(92, 30);
            btn_add.Text = "추가";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.TabIndex = 6;

            btn_edit.Name = "btn_edit";
            btn_edit.Location = new Point(116, 117);
            btn_edit.Size = new Size(92, 30);
            btn_edit.Text = "수정";
            btn_edit.UseVisualStyleBackColor = true;
            btn_edit.TabIndex = 7;

            btn_delete.Name = "btn_delete";
            btn_delete.Location = new Point(216, 117);
            btn_delete.Size = new Size(92, 30);
            btn_delete.Text = "삭제";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.TabIndex = 8;

            dgv_courses.Name = "dgv_courses";
            dgv_courses.Location = new Point(16, 160);
            dgv_courses.AllowUserToAddRows = false;
            dgv_courses.AllowUserToDeleteRows = false;
            dgv_courses.AllowUserToResizeRows = false;
            dgv_courses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_courses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_courses.Columns.AddRange(new DataGridViewColumn[] { col_name, col_category, col_credits, col_grade });
            dgv_courses.MultiSelect = false;
            dgv_courses.ReadOnly = true;
            dgv_courses.RowHeadersVisible = false;
            dgv_courses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_courses.Size = new Size(682, 254);
            dgv_courses.TabIndex = 9;

            lbl_termGpa.Name = "lbl_termGpa";
            lbl_termGpa.Location = new Point(16, 435);
            lbl_termGpa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbl_termGpa.AutoSize = true;
            lbl_termGpa.Text = "학기 평균 평점  —";

            lbl_totalGpa.Name = "lbl_totalGpa";
            lbl_totalGpa.Location = new Point(16, 464);
            lbl_totalGpa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbl_totalGpa.AutoSize = true;
            lbl_totalGpa.Text = "전체 평균 평점  —";

            btn_save.Name = "btn_save";
            btn_save.Location = new Point(484, 444);
            btn_save.Size = new Size(100, 30);
            btn_save.Text = "저장";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_save.TabIndex = 10;

            btn_load.Name = "btn_load";
            btn_load.Location = new Point(598, 444);
            btn_load.Size = new Size(100, 30);
            btn_load.Text = "불러오기";
            btn_load.UseVisualStyleBackColor = true;
            btn_load.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_load.TabIndex = 11;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 492);
            MinimumSize = new Size(730, 445);
            Name = "Form1";
            Text = "대학생 학점 관리 프로그램";
            Controls.Add(lbl_year);
            Controls.Add(cmb_year);
            Controls.Add(lbl_semester);
            Controls.Add(cmb_semester);
            Controls.Add(lbl_name);
            Controls.Add(lbl_category);
            Controls.Add(lbl_credits);
            Controls.Add(lbl_grade);
            Controls.Add(tb_name);
            Controls.Add(cmb_category);
            Controls.Add(num_credits);
            Controls.Add(cmb_grade);
            Controls.Add(btn_add);
            Controls.Add(btn_edit);
            Controls.Add(btn_delete);
            Controls.Add(dgv_courses);
            Controls.Add(lbl_termGpa);
            Controls.Add(lbl_totalGpa);
            Controls.Add(btn_save);
            Controls.Add(btn_load);

            btn_add.Click += btn_add_Click;
            btn_edit.Click += btn_edit_Click;
            btn_delete.Click += btn_delete_Click;
            btn_save.Click += btn_save_Click;
            btn_load.Click += btn_load_Click;
            cmb_year.SelectedIndexChanged += cmb_year_SelectedIndexChanged;
            cmb_semester.SelectedIndexChanged += cmb_semester_SelectedIndexChanged;
            dgv_courses.SelectionChanged += dgv_courses_SelectionChanged;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)num_credits).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv_courses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
