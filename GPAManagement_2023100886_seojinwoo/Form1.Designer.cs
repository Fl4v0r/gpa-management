namespace GPAManagement_2023100886_seojinwoo
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lbl_year = new System.Windows.Forms.Label();
            this.cmb_year = new System.Windows.Forms.ComboBox();
            this.lbl_semester = new System.Windows.Forms.Label();
            this.cmb_semester = new System.Windows.Forms.ComboBox();
            this.lbl_subject_name = new System.Windows.Forms.Label();
            this.lbl_category = new System.Windows.Forms.Label();
            this.lbl_credits = new System.Windows.Forms.Label();
            this.lbl_grade = new System.Windows.Forms.Label();
            this.tb_subject_name = new System.Windows.Forms.TextBox();
            this.cmb_category = new System.Windows.Forms.ComboBox();
            this.num_credits = new System.Windows.Forms.NumericUpDown();
            this.cmb_grade = new System.Windows.Forms.ComboBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.dgv_subjects = new System.Windows.Forms.DataGridView();
            this.lbl_termGpa = new System.Windows.Forms.Label();
            this.lbl_totalGpa = new System.Windows.Forms.Label();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_load = new System.Windows.Forms.Button();
            this.col_subject_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_credits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_grade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)this.num_credits).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.dgv_subjects).BeginInit();
            this.SuspendLayout();

            this.col_subject_name.Name = "col_subject_name";
            this.col_subject_name.HeaderText = "과목명";
            this.col_subject_name.FillWeight = 48F;
            this.col_subject_name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.col_category.Name = "col_category";
            this.col_category.HeaderText = "이수 구분";
            this.col_category.FillWeight = 22F;
            this.col_category.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.col_credits.Name = "col_credits";
            this.col_credits.HeaderText = "학점";
            this.col_credits.FillWeight = 15F;
            this.col_credits.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.col_grade.Name = "col_grade";
            this.col_grade.HeaderText = "성적";
            this.col_grade.FillWeight = 15F;
            this.col_grade.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.lbl_year.Name = "lbl_year";
            this.lbl_year.Location = new System.Drawing.Point(16, 20);
            this.lbl_year.AutoSize = true;
            this.lbl_year.Text = "학년";

            this.cmb_year.Name = "cmb_year";
            this.cmb_year.Location = new System.Drawing.Point(62, 16);
            this.cmb_year.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_year.Items.AddRange(new object[] { "1학년", "2학년", "3학년", "4학년" });
            this.cmb_year.Size = new System.Drawing.Size(95, 23);
            this.cmb_year.TabIndex = 0;

            this.lbl_semester.Name = "lbl_semester";
            this.lbl_semester.Location = new System.Drawing.Point(180, 20);
            this.lbl_semester.AutoSize = true;
            this.lbl_semester.Text = "학기";

            this.cmb_semester.Name = "cmb_semester";
            this.cmb_semester.Location = new System.Drawing.Point(226, 16);
            this.cmb_semester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_semester.Items.AddRange(new object[] { "1학기", "2학기" });
            this.cmb_semester.Size = new System.Drawing.Size(95, 23);
            this.cmb_semester.TabIndex = 1;

            this.lbl_subject_name.Name = "lbl_subject_name";
            this.lbl_subject_name.Location = new System.Drawing.Point(16, 59);
            this.lbl_subject_name.AutoSize = true;
            this.lbl_subject_name.Text = "과목명";

            this.lbl_category.Name = "lbl_category";
            this.lbl_category.Location = new System.Drawing.Point(329, 59);
            this.lbl_category.AutoSize = true;
            this.lbl_category.Text = "이수 구분";

            this.lbl_credits.Name = "lbl_credits";
            this.lbl_credits.Location = new System.Drawing.Point(478, 59);
            this.lbl_credits.AutoSize = true;
            this.lbl_credits.Text = "학점";

            this.lbl_grade.Name = "lbl_grade";
            this.lbl_grade.Location = new System.Drawing.Point(581, 59);
            this.lbl_grade.AutoSize = true;
            this.lbl_grade.Text = "성적";

            this.tb_subject_name.Name = "tb_subject_name";
            this.tb_subject_name.Location = new System.Drawing.Point(16, 80);
            this.tb_subject_name.Size = new System.Drawing.Size(298, 23);
            this.tb_subject_name.TabIndex = 2;

            this.cmb_category.Name = "cmb_category";
            this.cmb_category.Location = new System.Drawing.Point(329, 80);
            this.cmb_category.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_category.Items.AddRange(new object[] { "전공", "교양", "기타" });
            this.cmb_category.Size = new System.Drawing.Size(134, 23);
            this.cmb_category.TabIndex = 3;

            this.num_credits.Name = "num_credits";
            this.num_credits.Location = new System.Drawing.Point(478, 80);
            this.num_credits.Minimum = 0;
            this.num_credits.Maximum = 99;
            this.num_credits.Size = new System.Drawing.Size(88, 23);
            this.num_credits.Value = 1;
            this.num_credits.TabIndex = 4;

            this.cmb_grade.Name = "cmb_grade";
            this.cmb_grade.Location = new System.Drawing.Point(581, 80);
            this.cmb_grade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_grade.Items.AddRange(new object[] { "A+", "A0", "B+", "B0", "C+", "C0", "D+", "D0", "F", "미입력", "P", "NP" });
            this.cmb_grade.Size = new System.Drawing.Size(117, 23);
            this.cmb_grade.TabIndex = 5;

            this.btn_add.Name = "btn_add";
            this.btn_add.Location = new System.Drawing.Point(16, 117);
            this.btn_add.Size = new System.Drawing.Size(92, 30);
            this.btn_add.Text = "추가";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.TabIndex = 6;

            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Location = new System.Drawing.Point(116, 117);
            this.btn_edit.Size = new System.Drawing.Size(92, 30);
            this.btn_edit.Text = "수정";
            this.btn_edit.UseVisualStyleBackColor = true;
            this.btn_edit.TabIndex = 7;

            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Location = new System.Drawing.Point(216, 117);
            this.btn_delete.Size = new System.Drawing.Size(92, 30);
            this.btn_delete.Text = "삭제";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.TabIndex = 8;

            this.dgv_subjects.Name = "dgv_subjects";
            this.dgv_subjects.Location = new System.Drawing.Point(16, 160);
            this.dgv_subjects.AllowUserToAddRows = false;
            this.dgv_subjects.AllowUserToDeleteRows = false;
            this.dgv_subjects.AllowUserToResizeRows = false;
            this.dgv_subjects.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgv_subjects.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_subjects.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.col_subject_name, this.col_category, this.col_credits, this.col_grade });
            this.dgv_subjects.MultiSelect = false;
            this.dgv_subjects.ReadOnly = true;
            this.dgv_subjects.RowHeadersVisible = false;
            this.dgv_subjects.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_subjects.Size = new System.Drawing.Size(682, 254);
            this.dgv_subjects.TabIndex = 9;

            this.lbl_termGpa.Name = "lbl_termGpa";
            this.lbl_termGpa.Location = new System.Drawing.Point(16, 435);
            this.lbl_termGpa.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lbl_termGpa.AutoSize = true;
            this.lbl_termGpa.Text = "학기 평균 평점  —";

            this.lbl_totalGpa.Name = "lbl_totalGpa";
            this.lbl_totalGpa.Location = new System.Drawing.Point(16, 464);
            this.lbl_totalGpa.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lbl_totalGpa.AutoSize = true;
            this.lbl_totalGpa.Text = "전체 평균 평점  —";

            this.btn_save.Name = "btn_save";
            this.btn_save.Location = new System.Drawing.Point(484, 444);
            this.btn_save.Size = new System.Drawing.Size(100, 30);
            this.btn_save.Text = "저장";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btn_save.TabIndex = 10;

            this.btn_load.Name = "btn_load";
            this.btn_load.Location = new System.Drawing.Point(598, 444);
            this.btn_load.Size = new System.Drawing.Size(100, 30);
            this.btn_load.Text = "불러오기";
            this.btn_load.UseVisualStyleBackColor = true;
            this.btn_load.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btn_load.TabIndex = 11;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(714, 492);
            this.MinimumSize = new System.Drawing.Size(730, 445);
            this.Name = "Form1";
            this.Text = "대학생 학점 관리 프로그램";
            this.Controls.Add(this.lbl_year);
            this.Controls.Add(this.cmb_year);
            this.Controls.Add(this.lbl_semester);
            this.Controls.Add(this.cmb_semester);
            this.Controls.Add(this.lbl_subject_name);
            this.Controls.Add(this.lbl_category);
            this.Controls.Add(this.lbl_credits);
            this.Controls.Add(this.lbl_grade);
            this.Controls.Add(this.tb_subject_name);
            this.Controls.Add(this.cmb_category);
            this.Controls.Add(this.num_credits);
            this.Controls.Add(this.cmb_grade);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.btn_edit);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.dgv_subjects);
            this.Controls.Add(this.lbl_termGpa);
            this.Controls.Add(this.lbl_totalGpa);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.btn_load);

            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            this.btn_load.Click += new System.EventHandler(this.btn_load_Click);
            this.cmb_year.SelectedIndexChanged += new System.EventHandler(this.cmb_year_SelectedIndexChanged);
            this.cmb_semester.SelectedIndexChanged += new System.EventHandler(this.cmb_semester_SelectedIndexChanged);
            this.dgv_subjects.SelectionChanged += new System.EventHandler(this.dgv_subjects_SelectionChanged);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)this.num_credits).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.dgv_subjects).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_year;
        private System.Windows.Forms.ComboBox cmb_year;
        private System.Windows.Forms.Label lbl_semester;
        private System.Windows.Forms.ComboBox cmb_semester;
        private System.Windows.Forms.Label lbl_subject_name;
        private System.Windows.Forms.Label lbl_category;
        private System.Windows.Forms.Label lbl_credits;
        private System.Windows.Forms.Label lbl_grade;
        private System.Windows.Forms.TextBox tb_subject_name;
        private System.Windows.Forms.ComboBox cmb_category;
        private System.Windows.Forms.NumericUpDown num_credits;
        private System.Windows.Forms.ComboBox cmb_grade;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.DataGridView dgv_subjects;
        private System.Windows.Forms.Label lbl_termGpa;
        private System.Windows.Forms.Label lbl_totalGpa;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_load;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_subject_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_category;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_credits;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_grade;
    }
}
