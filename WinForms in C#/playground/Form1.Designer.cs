namespace playground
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
            label1 = new Label();
            label2 = new Label();
            integerOne = new TextBox();
            integerTwo = new TextBox();
            addition = new Button();
            multiplication = new Button();
            subtraction = new Button();
            division = new Button();
            label3 = new Label();
            resultBox = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(84, 77);
            label1.Name = "label1";
            label1.Size = new Size(110, 32);
            label1.TabIndex = 0;
            label1.Text = "Integer 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(84, 143);
            label2.Name = "label2";
            label2.Size = new Size(110, 32);
            label2.TabIndex = 0;
            label2.Text = "Integer 2";
            // 
            // integerOne
            // 
            integerOne.Location = new Point(250, 80);
            integerOne.Name = "integerOne";
            integerOne.Size = new Size(284, 31);
            integerOne.TabIndex = 1;
            integerOne.TextChanged += textBox1_TextChanged;
            // 
            // integerTwo
            // 
            integerTwo.Location = new Point(250, 146);
            integerTwo.Name = "integerTwo";
            integerTwo.Size = new Size(284, 31);
            integerTwo.TabIndex = 1;
            // 
            // addition
            // 
            addition.Location = new Point(153, 236);
            addition.Name = "addition";
            addition.Size = new Size(85, 43);
            addition.TabIndex = 2;
            addition.Text = "+";
            addition.UseVisualStyleBackColor = true;
            addition.Click += addition_Click;
            // 
            // multiplication
            // 
            multiplication.Location = new Point(335, 236);
            multiplication.Name = "multiplication";
            multiplication.Size = new Size(85, 43);
            multiplication.TabIndex = 2;
            multiplication.Text = "*";
            multiplication.UseVisualStyleBackColor = true;
            multiplication.Click += multiplication_Click;
            // 
            // subtraction
            // 
            subtraction.Location = new Point(244, 236);
            subtraction.Name = "subtraction";
            subtraction.Size = new Size(85, 43);
            subtraction.TabIndex = 2;
            subtraction.Text = "-";
            subtraction.UseVisualStyleBackColor = true;
            subtraction.Click += subtraction_Click;
            // 
            // division
            // 
            division.Location = new Point(426, 236);
            division.Name = "division";
            division.Size = new Size(85, 43);
            division.TabIndex = 2;
            division.Text = "/";
            division.UseVisualStyleBackColor = true;
            division.Click += division_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(153, 327);
            label3.Name = "label3";
            label3.Size = new Size(78, 32);
            label3.TabIndex = 0;
            label3.Text = "Result";
            // 
            // resultBox
            // 
            resultBox.Location = new Point(250, 328);
            resultBox.Name = "resultBox";
            resultBox.Size = new Size(284, 31);
            resultBox.TabIndex = 1;
            resultBox.TextChanged += resultBox_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(subtraction);
            Controls.Add(division);
            Controls.Add(multiplication);
            Controls.Add(addition);
            Controls.Add(resultBox);
            Controls.Add(integerTwo);
            Controls.Add(integerOne);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Playground Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox integerOne;
        private TextBox integerTwo;
        private Button addition;
        private Button multiplication;
        private Button subtraction;
        private Button division;
        private Label label3;
        private TextBox resultBox;
    }
}
