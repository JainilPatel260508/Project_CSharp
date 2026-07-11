namespace SimpleCalc
{
    partial class frmSimpleCalc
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
            lblNo1 = new Label();
            txtNo1 = new TextBox();
            txtRes = new TextBox();
            lblRes = new Label();
            txtNo2 = new TextBox();
            lblNo2 = new Label();
            btnAdd = new Button();
            btnDiv = new Button();
            btnMul = new Button();
            btnSub = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblNo1
            // 
            lblNo1.AutoSize = true;
            lblNo1.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNo1.Location = new Point(100, 54);
            lblNo1.Name = "lblNo1";
            lblNo1.Size = new Size(68, 30);
            lblNo1.TabIndex = 0;
            lblNo1.Text = "No1 :";
            // 
            // txtNo1
            // 
            txtNo1.BackColor = SystemColors.Window;
            txtNo1.Location = new Point(174, 53);
            txtNo1.Name = "txtNo1";
            txtNo1.Size = new Size(179, 31);
            txtNo1.TabIndex = 1;
            txtNo1.KeyPress += txtNo1_KeyPress_1;
            // 
            // txtRes
            // 
            txtRes.BackColor = SystemColors.Control;
            txtRes.Location = new Point(174, 233);
            txtRes.Name = "txtRes";
            txtRes.ReadOnly = true;
            txtRes.Size = new Size(179, 31);
            txtRes.TabIndex = 3;
            // 
            // lblRes
            // 
            lblRes.AutoSize = true;
            lblRes.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRes.Location = new Point(55, 231);
            lblRes.Name = "lblRes";
            lblRes.Size = new Size(113, 30);
            lblRes.TabIndex = 2;
            lblRes.Text = "Result :";
            // 
            // txtNo2
            // 
            txtNo2.BackColor = SystemColors.Window;
            txtNo2.Location = new Point(174, 101);
            txtNo2.Name = "txtNo2";
            txtNo2.Size = new Size(179, 31);
            txtNo2.TabIndex = 5;
            txtNo2.KeyPress += txtNo2_KeyPress;
            // 
            // lblNo2
            // 
            lblNo2.AutoSize = true;
            lblNo2.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNo2.Location = new Point(100, 102);
            lblNo2.Name = "lblNo2";
            lblNo2.Size = new Size(74, 30);
            lblNo2.TabIndex = 4;
            lblNo2.Text = "No 2 :";
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Showcard Gothic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(47, 165);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(91, 44);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDiv
            // 
            btnDiv.Font = new Font("Showcard Gothic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDiv.Location = new Point(338, 165);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(91, 44);
            btnDiv.TabIndex = 7;
            btnDiv.Text = "Div";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += btnDiv_Click;
            // 
            // btnMul
            // 
            btnMul.Font = new Font("Showcard Gothic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMul.Location = new Point(241, 165);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(91, 44);
            btnMul.TabIndex = 8;
            btnMul.Text = "Mul";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += btnMul_Click;
            // 
            // btnSub
            // 
            btnSub.Font = new Font("Showcard Gothic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSub.Location = new Point(144, 165);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(91, 44);
            btnSub.TabIndex = 9;
            btnSub.Text = "Sub";
            btnSub.UseVisualStyleBackColor = true;
            btnSub.Click += btnSub_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Showcard Gothic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(174, 318);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 34);
            btnExit.TabIndex = 10;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmSimpleCalc
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(502, 386);
            Controls.Add(btnExit);
            Controls.Add(btnSub);
            Controls.Add(btnMul);
            Controls.Add(btnDiv);
            Controls.Add(btnAdd);
            Controls.Add(txtNo2);
            Controls.Add(lblNo2);
            Controls.Add(txtRes);
            Controls.Add(lblRes);
            Controls.Add(txtNo1);
            Controls.Add(lblNo1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmSimpleCalc";
            Text = "Simple Calc";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNo1;
        private TextBox txtNo1;
        private TextBox txtRes;
        private Label lblRes;
        private TextBox txtNo2;
        private Label lblNo2;
        private Button btnAdd;
        private Button btnDiv;
        private Button btnMul;
        private Button btnSub;
        private Button btnExit;
    }
}
