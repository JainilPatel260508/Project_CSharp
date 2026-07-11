namespace TicTacToe
{
    partial class frmTicTacToe
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>


        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHead = new Label();
            btn1 = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btn3 = new Button();
            btn2 = new Button();
            splitter1 = new Splitter();
            txtprt = new TextBox();
            btnRestart = new Button();
            SuspendLayout();
            // 
            // lblHead
            // 
            lblHead.AutoSize = true;
            lblHead.Font = new Font("Sitka Banner", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHead.Location = new Point(140, 15);
            lblHead.Name = "lblHead";
            lblHead.Size = new Size(213, 58);
            lblHead.TabIndex = 0;
            lblHead.Text = "Tic-Tac-Toe";
            // 
            // btn1
            // 
            btn1.Location = new Point(90, 81);
            btn1.Name = "btn1";
            btn1.Size = new Size(91, 70);
            btn1.TabIndex = 1;
            btn1.Text = " ";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(284, 233);
            btn9.Name = "btn9";
            btn9.Size = new Size(91, 70);
            btn9.TabIndex = 2;
            btn9.Text = " ";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += btn_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(187, 233);
            btn8.Name = "btn8";
            btn8.Size = new Size(91, 70);
            btn8.TabIndex = 3;
            btn8.Text = " ";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += btn_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(90, 233);
            btn7.Name = "btn7";
            btn7.Size = new Size(91, 70);
            btn7.TabIndex = 4;
            btn7.Text = " ";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += btn_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(284, 157);
            btn6.Name = "btn6";
            btn6.Size = new Size(91, 70);
            btn6.TabIndex = 5;
            btn6.Text = " ";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += btn_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(187, 157);
            btn5.Name = "btn5";
            btn5.Size = new Size(91, 70);
            btn5.TabIndex = 6;
            btn5.Text = " ";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btn_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(90, 157);
            btn4.Name = "btn4";
            btn4.Size = new Size(91, 70);
            btn4.TabIndex = 7;
            btn4.Text = " ";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btn_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(284, 81);
            btn3.Name = "btn3";
            btn3.Size = new Size(91, 70);
            btn3.TabIndex = 8;
            btn3.Text = " ";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(187, 81);
            btn2.Name = "btn2";
            btn2.Size = new Size(91, 70);
            btn2.TabIndex = 9;
            btn2.Text = " ";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn_Click;
            // 
            // splitter1
            // 
            splitter1.Dock = DockStyle.Bottom;
            splitter1.Location = new Point(0, 309);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(467, 117);
            splitter1.TabIndex = 10;
            splitter1.TabStop = false;
            // 
            // txtprt
            // 
            txtprt.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtprt.ForeColor = SystemColors.MenuText;
            txtprt.Location = new Point(90, 318);
            txtprt.Name = "txtprt";
            txtprt.ReadOnly = true;
            txtprt.Size = new Size(285, 39);
            txtprt.TabIndex = 11;
            txtprt.Text = "O's Turns";
            txtprt.TextAlign = HorizontalAlignment.Center;
            // 
            // btnRestart
            // 
            btnRestart.Font = new Font("Sitka Subheading Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRestart.Location = new Point(168, 363);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(119, 60);
            btnRestart.TabIndex = 12;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += btnRestart_Click;
            // 
            // frmTicTacToe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(467, 426);
            Controls.Add(btnRestart);
            Controls.Add(txtprt);
            Controls.Add(splitter1);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btn4);
            Controls.Add(btn5);
            Controls.Add(btn6);
            Controls.Add(btn7);
            Controls.Add(btn8);
            Controls.Add(btn9);
            Controls.Add(btn1);
            Controls.Add(lblHead);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmTicTacToe";
            Text = "Tic-Tac-Toe";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHead;
        private Button btn1;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btn3;
        private Button btn2;
        private Splitter splitter1;
        private TextBox txtprt;
        private Button btnRestart;
    }
}
