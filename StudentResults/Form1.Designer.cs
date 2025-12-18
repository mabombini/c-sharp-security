namespace StudentResults
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.login_Panel = new System.Windows.Forms.Panel();
            this.Login_Button = new System.Windows.Forms.Button();
            this.password_TextBox = new System.Windows.Forms.TextBox();
            this.userID_TextBox = new System.Windows.Forms.TextBox();
            this.password_Label = new System.Windows.Forms.Label();
            this.userID_Label = new System.Windows.Forms.Label();
            this.login_Label = new System.Windows.Forms.Label();
            this.studentAccess_Panel = new System.Windows.Forms.Panel();
            this.LogOff_Student_Button = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.projectMark_TextBox = new System.Windows.Forms.TextBox();
            this.examMark_TextBox = new System.Windows.Forms.TextBox();
            this.studentName_TextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.teacherAccess_Panel = new System.Windows.Forms.Panel();
            this.studentMarks_DataGridView = new System.Windows.Forms.DataGridView();
            this.teacherView_Label = new System.Windows.Forms.Label();
            this.LogOff_Teacher_Button = new System.Windows.Forms.Button();
            this.login_Panel.SuspendLayout();
            this.studentAccess_Panel.SuspendLayout();
            this.teacherAccess_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentMarks_DataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // login_Panel
            // 
            this.login_Panel.BackColor = System.Drawing.Color.White;
            this.login_Panel.Controls.Add(this.Login_Button);
            this.login_Panel.Controls.Add(this.password_TextBox);
            this.login_Panel.Controls.Add(this.userID_TextBox);
            this.login_Panel.Controls.Add(this.password_Label);
            this.login_Panel.Controls.Add(this.userID_Label);
            this.login_Panel.Controls.Add(this.login_Label);
            this.login_Panel.Location = new System.Drawing.Point(0, 0);
            this.login_Panel.Name = "login_Panel";
            this.login_Panel.Size = new System.Drawing.Size(500, 400);
            this.login_Panel.TabIndex = 0;
            this.login_Panel.Visible = false;
            // 
            // Login_Button
            // 
            this.Login_Button.Location = new System.Drawing.Point(211, 245);
            this.Login_Button.Name = "Login_Button";
            this.Login_Button.Size = new System.Drawing.Size(75, 23);
            this.Login_Button.TabIndex = 5;
            this.Login_Button.Text = "LOG IN";
            this.Login_Button.UseVisualStyleBackColor = true;
            this.Login_Button.Click += new System.EventHandler(this.login_Button_Click);
            // 
            // password_TextBox
            // 
            this.password_TextBox.Location = new System.Drawing.Point(211, 163);
            this.password_TextBox.Name = "password_TextBox";
            this.password_TextBox.Size = new System.Drawing.Size(171, 20);
            this.password_TextBox.TabIndex = 4;
            // 
            // userID_TextBox
            // 
            this.userID_TextBox.Location = new System.Drawing.Point(211, 104);
            this.userID_TextBox.Name = "userID_TextBox";
            this.userID_TextBox.Size = new System.Drawing.Size(171, 20);
            this.userID_TextBox.TabIndex = 3;
            // 
            // password_Label
            // 
            this.password_Label.AutoSize = true;
            this.password_Label.Location = new System.Drawing.Point(50, 170);
            this.password_Label.Name = "password_Label";
            this.password_Label.Size = new System.Drawing.Size(122, 13);
            this.password_Label.TabIndex = 2;
            this.password_Label.Text = "Enter 12-char password:";
            // 
            // userID_Label
            // 
            this.userID_Label.AutoSize = true;
            this.userID_Label.Location = new System.Drawing.Point(47, 111);
            this.userID_Label.Name = "userID_Label";
            this.userID_Label.Size = new System.Drawing.Size(72, 13);
            this.userID_Label.TabIndex = 1;
            this.userID_Label.Text = "Enter userID: ";
            // 
            // login_Label
            // 
            this.login_Label.AutoSize = true;
            this.login_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_Label.Location = new System.Drawing.Point(43, 31);
            this.login_Label.Name = "login_Label";
            this.login_Label.Size = new System.Drawing.Size(339, 24);
            this.login_Label.TabIndex = 0;
            this.login_Label.Text = "Login screen to access Student Results";
            // 
            // studentAccess_Panel
            // 
            this.studentAccess_Panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.studentAccess_Panel.Controls.Add(this.LogOff_Student_Button);
            this.studentAccess_Panel.Controls.Add(this.label4);
            this.studentAccess_Panel.Controls.Add(this.projectMark_TextBox);
            this.studentAccess_Panel.Controls.Add(this.examMark_TextBox);
            this.studentAccess_Panel.Controls.Add(this.studentName_TextBox);
            this.studentAccess_Panel.Controls.Add(this.label3);
            this.studentAccess_Panel.Controls.Add(this.label2);
            this.studentAccess_Panel.Controls.Add(this.label1);
            this.studentAccess_Panel.Location = new System.Drawing.Point(500, 0);
            this.studentAccess_Panel.Name = "studentAccess_Panel";
            this.studentAccess_Panel.Size = new System.Drawing.Size(500, 400);
            this.studentAccess_Panel.TabIndex = 1;
            // 
            // LogOff_Student_Button
            // 
            this.LogOff_Student_Button.Location = new System.Drawing.Point(190, 258);
            this.LogOff_Student_Button.Name = "LogOff_Student_Button";
            this.LogOff_Student_Button.Size = new System.Drawing.Size(75, 23);
            this.LogOff_Student_Button.TabIndex = 8;
            this.LogOff_Student_Button.Text = "LOG OFF";
            this.LogOff_Student_Button.UseVisualStyleBackColor = true;
            this.LogOff_Student_Button.Click += new System.EventHandler(this.LogOff_Student_Button_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(44, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Student Results";
            // 
            // projectMark_TextBox
            // 
            this.projectMark_TextBox.Location = new System.Drawing.Point(190, 176);
            this.projectMark_TextBox.Name = "projectMark_TextBox";
            this.projectMark_TextBox.Size = new System.Drawing.Size(100, 20);
            this.projectMark_TextBox.TabIndex = 6;
            // 
            // examMark_TextBox
            // 
            this.examMark_TextBox.Location = new System.Drawing.Point(190, 129);
            this.examMark_TextBox.Name = "examMark_TextBox";
            this.examMark_TextBox.Size = new System.Drawing.Size(100, 20);
            this.examMark_TextBox.TabIndex = 5;
            // 
            // studentName_TextBox
            // 
            this.studentName_TextBox.Location = new System.Drawing.Point(190, 81);
            this.studentName_TextBox.Name = "studentName_TextBox";
            this.studentName_TextBox.Size = new System.Drawing.Size(181, 20);
            this.studentName_TextBox.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(41, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Project Mark (/100): ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(41, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Exam Mark (/100): ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Student Name: ";
            // 
            // teacherAccess_Panel
            // 
            this.teacherAccess_Panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.teacherAccess_Panel.Controls.Add(this.LogOff_Teacher_Button);
            this.teacherAccess_Panel.Controls.Add(this.studentMarks_DataGridView);
            this.teacherAccess_Panel.Controls.Add(this.teacherView_Label);
            this.teacherAccess_Panel.Location = new System.Drawing.Point(1000, 0);
            this.teacherAccess_Panel.Name = "teacherAccess_Panel";
            this.teacherAccess_Panel.Size = new System.Drawing.Size(500, 400);
            this.teacherAccess_Panel.TabIndex = 2;
            // 
            // studentMarks_DataGridView
            // 
            this.studentMarks_DataGridView.BackgroundColor = System.Drawing.Color.White;
            this.studentMarks_DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.studentMarks_DataGridView.Location = new System.Drawing.Point(29, 81);
            this.studentMarks_DataGridView.Name = "studentMarks_DataGridView";
            this.studentMarks_DataGridView.Size = new System.Drawing.Size(439, 163);
            this.studentMarks_DataGridView.TabIndex = 9;
            // 
            // teacherView_Label
            // 
            this.teacherView_Label.AutoSize = true;
            this.teacherView_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.teacherView_Label.Location = new System.Drawing.Point(25, 33);
            this.teacherView_Label.Name = "teacherView_Label";
            this.teacherView_Label.Size = new System.Drawing.Size(145, 20);
            this.teacherView_Label.TabIndex = 8;
            this.teacherView_Label.Text = "All Student Results";
            // 
            // LogOff_Teacher_Button
            // 
            this.LogOff_Teacher_Button.Location = new System.Drawing.Point(29, 257);
            this.LogOff_Teacher_Button.Name = "LogOff_Teacher_Button";
            this.LogOff_Teacher_Button.Size = new System.Drawing.Size(75, 23);
            this.LogOff_Teacher_Button.TabIndex = 10;
            this.LogOff_Teacher_Button.Text = "LOG OFF";
            this.LogOff_Teacher_Button.UseVisualStyleBackColor = true;
            this.LogOff_Teacher_Button.Click += new System.EventHandler(this.LogOff_Teacher_Button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1505, 406);
            this.Controls.Add(this.teacherAccess_Panel);
            this.Controls.Add(this.studentAccess_Panel);
            this.Controls.Add(this.login_Panel);
            this.Name = "Form1";
            this.Text = "Student Results";
            this.login_Panel.ResumeLayout(false);
            this.login_Panel.PerformLayout();
            this.studentAccess_Panel.ResumeLayout(false);
            this.studentAccess_Panel.PerformLayout();
            this.teacherAccess_Panel.ResumeLayout(false);
            this.teacherAccess_Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentMarks_DataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel login_Panel;
        private System.Windows.Forms.Button Login_Button;
        private System.Windows.Forms.TextBox password_TextBox;
        private System.Windows.Forms.TextBox userID_TextBox;
        private System.Windows.Forms.Label password_Label;
        private System.Windows.Forms.Label userID_Label;
        private System.Windows.Forms.Label login_Label;
        private System.Windows.Forms.Panel studentAccess_Panel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox projectMark_TextBox;
        private System.Windows.Forms.TextBox examMark_TextBox;
        private System.Windows.Forms.TextBox studentName_TextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel teacherAccess_Panel;
        private System.Windows.Forms.DataGridView studentMarks_DataGridView;
        private System.Windows.Forms.Label teacherView_Label;
        private System.Windows.Forms.Button LogOff_Student_Button;
        private System.Windows.Forms.Button LogOff_Teacher_Button;
    }
}

