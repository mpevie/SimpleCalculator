namespace SimpleCalculator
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
            txtB = new TextBox();
            txtA = new TextBox();
            Add = new Button();
            Subtract = new Button();
            Result = new Label();
            label1 = new Label();
            label2 = new Label();
            Multiply = new Button();
            Divide = new Button();
            SuspendLayout();
            // 
            // txtB
            // 
            txtB.Location = new Point(63, 234);
            txtB.Name = "txtB";
            txtB.Size = new Size(125, 27);
            txtB.TabIndex = 0;
            // 
            // txtA
            // 
            txtA.Location = new Point(63, 173);
            txtA.Name = "txtA";
            txtA.Size = new Size(122, 27);
            txtA.TabIndex = 1;
            // 
            // Add
            // 
            Add.Location = new Point(72, 369);
            Add.Name = "Add";
            Add.Size = new Size(73, 44);
            Add.TabIndex = 2;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // Subtract
            // 
            Subtract.Location = new Point(187, 369);
            Subtract.Name = "Subtract";
            Subtract.Size = new Size(95, 44);
            Subtract.TabIndex = 3;
            Subtract.Text = "Subtract";
            Subtract.UseVisualStyleBackColor = true;
            Subtract.Click += Subtract_Click;
            // 
            // Result
            // 
            Result.AutoSize = true;
            Result.Location = new Point(130, 320);
            Result.Name = "Result";
            Result.Size = new Size(0, 20);
            Result.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 320);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 5;
            label1.Text = "Result:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(63, 111);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 6;
            label2.Text = "Let's do Math!";
            // 
            // Multiply
            // 
            Multiply.Location = new Point(320, 369);
            Multiply.Name = "Multiply";
            Multiply.Size = new Size(109, 44);
            Multiply.TabIndex = 7;
            Multiply.Text = "Multiply";
            Multiply.UseVisualStyleBackColor = true;
            Multiply.Click += Multiply_Click;
            // 
            // Divide
            // 
            Divide.Location = new Point(466, 369);
            Divide.Name = "Divide";
            Divide.Size = new Size(108, 44);
            Divide.TabIndex = 8;
            Divide.Text = "Divide";
            Divide.UseVisualStyleBackColor = true;
            Divide.Click += Divide_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Divide);
            Controls.Add(Multiply);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Result);
            Controls.Add(Subtract);
            Controls.Add(Add);
            Controls.Add(txtA);
            Controls.Add(txtB);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtB;
        private TextBox txtA;
        private Button Add;
        private Button Subtract;
        private Label Result;
        private Label label1;
        private Label label2;
        private Button Multiply;
        private Button Divide;
    }
}
