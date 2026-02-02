namespace Week3Playground
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            week3playGround = new GroupBox();
            personCourse = new TextBox();
            exitButton = new Button();
            submitButton = new Button();
            PythoncheckBox = new CheckBox();
            JavacheckBox = new CheckBox();
            CScheckBox = new CheckBox();
            CppCheckBox = new CheckBox();
            CcheckBox = new CheckBox();
            personNonBinary = new RadioButton();
            personFemale = new RadioButton();
            personMale = new RadioButton();
            listBoxChoices = new ListBox();
            personAddress = new TextBox();
            personName = new TextBox();
            Course = new Label();
            Address = new Label();
            Name = new Label();
            week3playGround.SuspendLayout();
            SuspendLayout();
            // 
            // week3playGround
            // 
            week3playGround.Controls.Add(personCourse);
            week3playGround.Controls.Add(exitButton);
            week3playGround.Controls.Add(submitButton);
            week3playGround.Controls.Add(PythoncheckBox);
            week3playGround.Controls.Add(JavacheckBox);
            week3playGround.Controls.Add(CScheckBox);
            week3playGround.Controls.Add(CppCheckBox);
            week3playGround.Controls.Add(CcheckBox);
            week3playGround.Controls.Add(personNonBinary);
            week3playGround.Controls.Add(personFemale);
            week3playGround.Controls.Add(personMale);
            week3playGround.Controls.Add(listBoxChoices);
            week3playGround.Controls.Add(personAddress);
            week3playGround.Controls.Add(personName);
            week3playGround.Controls.Add(Course);
            week3playGround.Controls.Add(Address);
            week3playGround.Controls.Add(Name);
            week3playGround.ForeColor = SystemColors.ControlText;
            week3playGround.Location = new Point(12, 12);
            week3playGround.Name = "week3playGround";
            week3playGround.Size = new Size(730, 355);
            week3playGround.TabIndex = 0;
            week3playGround.TabStop = false;
            week3playGround.Text = "Week 3 Playground";
            // 
            // personCourse
            // 
            personCourse.Location = new Point(113, 181);
            personCourse.Name = "personCourse";
            personCourse.Size = new Size(300, 31);
            personCourse.TabIndex = 17;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(383, 303);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(96, 35);
            exitButton.TabIndex = 16;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            // 
            // submitButton
            // 
            submitButton.Location = new Point(265, 303);
            submitButton.Name = "submitButton";
            submitButton.Size = new Size(96, 35);
            submitButton.TabIndex = 15;
            submitButton.Text = "Submit";
            submitButton.UseVisualStyleBackColor = true;
            // 
            // PythoncheckBox
            // 
            PythoncheckBox.AutoSize = true;
            PythoncheckBox.Location = new Point(577, 224);
            PythoncheckBox.Name = "PythoncheckBox";
            PythoncheckBox.Size = new Size(94, 29);
            PythoncheckBox.TabIndex = 14;
            PythoncheckBox.Text = "Python";
            PythoncheckBox.UseVisualStyleBackColor = true;
            // 
            // JavacheckBox
            // 
            JavacheckBox.AutoSize = true;
            JavacheckBox.Location = new Point(577, 189);
            JavacheckBox.Name = "JavacheckBox";
            JavacheckBox.Size = new Size(71, 29);
            JavacheckBox.TabIndex = 13;
            JavacheckBox.Text = "Java";
            JavacheckBox.UseVisualStyleBackColor = true;
            // 
            // CScheckBox
            // 
            CScheckBox.AutoSize = true;
            CScheckBox.Location = new Point(449, 259);
            CScheckBox.Name = "CScheckBox";
            CScheckBox.Size = new Size(60, 29);
            CScheckBox.TabIndex = 12;
            CScheckBox.Text = "C#";
            CScheckBox.UseVisualStyleBackColor = true;
            // 
            // CppCheckBox
            // 
            CppCheckBox.AutoSize = true;
            CppCheckBox.Location = new Point(449, 224);
            CppCheckBox.Name = "CppCheckBox";
            CppCheckBox.Size = new Size(73, 29);
            CppCheckBox.TabIndex = 11;
            CppCheckBox.Text = "C++";
            CppCheckBox.UseVisualStyleBackColor = true;
            // 
            // CcheckBox
            // 
            CcheckBox.AutoSize = true;
            CcheckBox.Location = new Point(450, 189);
            CcheckBox.Name = "CcheckBox";
            CcheckBox.Size = new Size(49, 29);
            CcheckBox.TabIndex = 10;
            CcheckBox.Text = "C";
            CcheckBox.UseVisualStyleBackColor = true;
            // 
            // personNonBinary
            // 
            personNonBinary.AutoSize = true;
            personNonBinary.Location = new Point(443, 116);
            personNonBinary.Name = "personNonBinary";
            personNonBinary.Size = new Size(127, 29);
            personNonBinary.TabIndex = 9;
            personNonBinary.TabStop = true;
            personNonBinary.Text = "Non-binary";
            personNonBinary.UseVisualStyleBackColor = true;
            // 
            // personFemale
            // 
            personFemale.AutoSize = true;
            personFemale.Location = new Point(443, 81);
            personFemale.Name = "personFemale";
            personFemale.Size = new Size(93, 29);
            personFemale.TabIndex = 8;
            personFemale.TabStop = true;
            personFemale.Text = "Female";
            personFemale.UseVisualStyleBackColor = true;
            // 
            // personMale
            // 
            personMale.AutoSize = true;
            personMale.Location = new Point(443, 46);
            personMale.Name = "personMale";
            personMale.Size = new Size(75, 29);
            personMale.TabIndex = 7;
            personMale.TabStop = true;
            personMale.Text = "Male";
            personMale.UseVisualStyleBackColor = true;
            // 
            // listBoxChoices
            // 
            listBoxChoices.FormattingEnabled = true;
            listBoxChoices.Items.AddRange(new object[] { "BSCE", "BSChe", "BSCpE", "BSME", "BSEE", "BSIE", "BSCS", "BSIT" });
            listBoxChoices.Location = new Point(113, 224);
            listBoxChoices.Name = "listBoxChoices";
            listBoxChoices.Size = new Size(300, 54);
            listBoxChoices.TabIndex = 6;
            listBoxChoices.SelectedIndexChanged += listBoxChoices_SelectedIndexChanged;
            // 
            // personAddress
            // 
            personAddress.Location = new Point(113, 113);
            personAddress.Name = "personAddress";
            personAddress.Size = new Size(300, 31);
            personAddress.TabIndex = 4;
            // 
            // personName
            // 
            personName.Location = new Point(113, 55);
            personName.Name = "personName";
            personName.Size = new Size(300, 31);
            personName.TabIndex = 3;
            // 
            // Course
            // 
            Course.AutoSize = true;
            Course.Location = new Point(21, 184);
            Course.Name = "Course";
            Course.Size = new Size(71, 25);
            Course.TabIndex = 2;
            Course.Text = "Course:";
            // 
            // Address
            // 
            Address.AutoSize = true;
            Address.Location = new Point(21, 116);
            Address.Name = "Address";
            Address.Size = new Size(81, 25);
            Address.TabIndex = 1;
            Address.Text = "Address:";
            Address.Click += Address_Click;
            // 
            // Name
            // 
            Name.AutoSize = true;
            Name.Location = new Point(21, 58);
            Name.Name = "Name";
            Name.Size = new Size(63, 25);
            Name.TabIndex = 0;
            Name.Text = "Name:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(week3playGround);
            Name.Text = "Name:";
            Text = "Form1";
            week3playGround.ResumeLayout(false);
            week3playGround.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox week3playGround;
        private Label Course;
        private Label Address;
        private Label Name;
        private ListBox listBoxChoices;
        private TextBox personAddress;
        private TextBox personName;
        private Button submitButton;
        private CheckBox PythoncheckBox;
        private CheckBox JavacheckBox;
        private CheckBox CScheckBox;
        private CheckBox CppCheckBox;
        private CheckBox CcheckBox;
        private RadioButton personNonBinary;
        private RadioButton personFemale;
        private RadioButton personMale;
        private Button exitButton;
        private TextBox personCourse;
    }
}
