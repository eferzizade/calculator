namespace Complex_Calculator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtDisplay = new RichTextBox();
            ce = new Button();
            c = new Button();
            sort = new Button();
            percent = new Button();
            add = new Button();
            nine = new Button();
            eight = new Button();
            seven = new Button();
            subtract = new Button();
            six = new Button();
            five = new Button();
            four = new Button();
            multiply = new Button();
            three = new Button();
            two = new Button();
            one = new Button();
            divide = new Button();
            equals = new Button();
            zero = new Button();
            dot = new Button();
            SuspendLayout();
            // 
            // txtDisplay
            // 
            txtDisplay.BackColor = SystemColors.ButtonHighlight;
            txtDisplay.Location = new Point(12, 28);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(260, 96);
            txtDisplay.TabIndex = 0;
            txtDisplay.Text = "";
            txtDisplay.TextChanged += richBox_TextChanged;
            // 
            // ce
            // 
            ce.BackColor = Color.SkyBlue;
            ce.Location = new Point(12, 146);
            ce.Name = "ce";
            ce.Size = new Size(52, 37);
            ce.TabIndex = 2;
            ce.Text = "CE";
            ce.UseVisualStyleBackColor = false;
            ce.Click += ce_Click;
            // 
            // c
            // 
            c.BackColor = Color.SkyBlue;
            c.Location = new Point(83, 146);
            c.Name = "c";
            c.Size = new Size(52, 37);
            c.TabIndex = 3;
            c.Text = "C";
            c.UseVisualStyleBackColor = false;
            c.Click += c_Click;
            // 
            // sort
            // 
            sort.BackColor = Color.SkyBlue;
            sort.Location = new Point(152, 146);
            sort.Name = "sort";
            sort.Size = new Size(52, 37);
            sort.TabIndex = 4;
            sort.Text = "Sort";
            sort.UseVisualStyleBackColor = false;
            sort.Click += sort_Click;
            // 
            // percent
            // 
            percent.BackColor = Color.SkyBlue;
            percent.Location = new Point(221, 146);
            percent.Name = "percent";
            percent.Size = new Size(51, 37);
            percent.TabIndex = 5;
            percent.Text = "%";
            percent.UseVisualStyleBackColor = false;
            percent.Click += percent_Click;
            // 
            // add
            // 
            add.BackColor = Color.SkyBlue;
            add.Location = new Point(221, 198);
            add.Name = "add";
            add.Size = new Size(52, 37);
            add.TabIndex = 9;
            add.Text = "+";
            add.UseVisualStyleBackColor = false;
            // 
            // nine
            // 
            nine.BackColor = Color.AliceBlue;
            nine.Location = new Point(153, 198);
            nine.Name = "nine";
            nine.Size = new Size(52, 37);
            nine.TabIndex = 8;
            nine.Text = "9";
            nine.UseVisualStyleBackColor = false;
            nine.Click += nine_Click;
            // 
            // eight
            // 
            eight.BackColor = Color.AliceBlue;
            eight.Location = new Point(84, 198);
            eight.Name = "eight";
            eight.Size = new Size(52, 37);
            eight.TabIndex = 7;
            eight.Text = "8";
            eight.UseVisualStyleBackColor = false;
            eight.Click += eight_Click;
            // 
            // seven
            // 
            seven.BackColor = Color.AliceBlue;
            seven.Location = new Point(13, 198);
            seven.Name = "seven";
            seven.Size = new Size(52, 37);
            seven.TabIndex = 6;
            seven.Text = "7";
            seven.UseVisualStyleBackColor = false;
            seven.Click += seven_Click;
            // 
            // subtract
            // 
            subtract.BackColor = Color.SkyBlue;
            subtract.Location = new Point(221, 251);
            subtract.Name = "subtract";
            subtract.Size = new Size(52, 37);
            subtract.TabIndex = 13;
            subtract.Text = "-";
            subtract.UseVisualStyleBackColor = false;
            // 
            // six
            // 
            six.BackColor = Color.AliceBlue;
            six.Location = new Point(153, 251);
            six.Name = "six";
            six.Size = new Size(52, 37);
            six.TabIndex = 12;
            six.Text = "6";
            six.UseVisualStyleBackColor = false;
            six.Click += six_Click;
            // 
            // five
            // 
            five.BackColor = Color.AliceBlue;
            five.Location = new Point(84, 251);
            five.Name = "five";
            five.Size = new Size(52, 37);
            five.TabIndex = 11;
            five.Text = "5";
            five.UseVisualStyleBackColor = false;
            five.Click += five_Click;
            // 
            // four
            // 
            four.BackColor = Color.AliceBlue;
            four.Location = new Point(13, 251);
            four.Name = "four";
            four.Size = new Size(52, 37);
            four.TabIndex = 10;
            four.Text = "4";
            four.UseVisualStyleBackColor = false;
            four.Click += four_Click;
            // 
            // multiply
            // 
            multiply.BackColor = Color.SkyBlue;
            multiply.Location = new Point(221, 305);
            multiply.Name = "multiply";
            multiply.Size = new Size(52, 37);
            multiply.TabIndex = 17;
            multiply.Text = "*";
            multiply.UseVisualStyleBackColor = false;
            // 
            // three
            // 
            three.BackColor = Color.AliceBlue;
            three.Location = new Point(153, 305);
            three.Name = "three";
            three.Size = new Size(52, 37);
            three.TabIndex = 16;
            three.Text = "3";
            three.UseVisualStyleBackColor = false;
            three.Click += three_Click;
            // 
            // two
            // 
            two.BackColor = Color.AliceBlue;
            two.Location = new Point(84, 305);
            two.Name = "two";
            two.Size = new Size(52, 37);
            two.TabIndex = 15;
            two.Text = "2";
            two.UseVisualStyleBackColor = false;
            two.Click += two_Click;
            // 
            // one
            // 
            one.BackColor = Color.AliceBlue;
            one.Location = new Point(13, 305);
            one.Name = "one";
            one.Size = new Size(52, 37);
            one.TabIndex = 14;
            one.Text = "1";
            one.UseVisualStyleBackColor = false;
            one.Click += one_Click;
            // 
            // divide
            // 
            divide.BackColor = Color.SkyBlue;
            divide.Location = new Point(221, 357);
            divide.Name = "divide";
            divide.Size = new Size(52, 37);
            divide.TabIndex = 21;
            divide.Text = "/";
            divide.UseVisualStyleBackColor = false;
            // 
            // equals
            // 
            equals.BackColor = Color.DodgerBlue;
            equals.Location = new Point(153, 357);
            equals.Name = "equals";
            equals.Size = new Size(52, 37);
            equals.TabIndex = 20;
            equals.Text = "=";
            equals.UseVisualStyleBackColor = false;
            equals.Click += equals_Click;
            // 
            // zero
            // 
            zero.BackColor = Color.AliceBlue;
            zero.Location = new Point(84, 357);
            zero.Name = "zero";
            zero.Size = new Size(52, 37);
            zero.TabIndex = 19;
            zero.Text = "0";
            zero.UseVisualStyleBackColor = false;
            zero.Click += zero_Click;
            // 
            // dot
            // 
            dot.BackColor = Color.SkyBlue;
            dot.Location = new Point(13, 357);
            dot.Name = "dot";
            dot.Size = new Size(52, 37);
            dot.TabIndex = 18;
            dot.Text = ".";
            dot.UseVisualStyleBackColor = false;
            dot.Click += dot_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DodgerBlue;
            ClientSize = new Size(284, 421);
            Controls.Add(divide);
            Controls.Add(equals);
            Controls.Add(zero);
            Controls.Add(dot);
            Controls.Add(multiply);
            Controls.Add(three);
            Controls.Add(two);
            Controls.Add(one);
            Controls.Add(subtract);
            Controls.Add(six);
            Controls.Add(five);
            Controls.Add(four);
            Controls.Add(add);
            Controls.Add(nine);
            Controls.Add(eight);
            Controls.Add(seven);
            Controls.Add(percent);
            Controls.Add(sort);
            Controls.Add(c);
            Controls.Add(ce);
            Controls.Add(txtDisplay);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox txtDisplay;
        private Button ce;
        private Button c;
        private Button sort;
        private Button percent;
        private Button add;
        private Button nine;
        private Button eight;
        private Button seven;
        private Button subtract;
        private Button six;
        private Button five;
        private Button four;
        private Button multiply;
        private Button three;
        private Button two;
        private Button one;
        private Button divide;
        private Button equals;
        private Button zero;
        private Button dot;
    }
}
