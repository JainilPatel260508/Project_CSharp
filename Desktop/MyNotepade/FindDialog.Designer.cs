namespace MyNotepad
{
    partial class FindDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FindDialog));
            txtFind = new TextBox();
            btnNext = new Button();
            btnPrev = new Button();
            btnCancel = new Button();
            btnFind = new Button();
            SuspendLayout();
            // 
            // txtFind
            // 
            txtFind.Location = new Point(12, 12);
            txtFind.Name = "txtFind";
            txtFind.Size = new Size(803, 28);
            txtFind.TabIndex = 0;
            // 
            // btnNext
            // 
            btnNext.BackgroundImage = (Image)resources.GetObject("btnNext.BackgroundImage");
            btnNext.Location = new Point(879, 1);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(52, 49);
            btnNext.TabIndex = 1;
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrev
            // 
            btnPrev.BackgroundImage = (Image)resources.GetObject("btnPrev.BackgroundImage");
            btnPrev.Location = new Point(936, 1);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(49, 49);
            btnPrev.TabIndex = 2;
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackgroundImage = (Image)resources.GetObject("btnCancel.BackgroundImage");
            btnCancel.Location = new Point(991, 1);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(47, 49);
            btnCancel.TabIndex = 3;
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(821, 1);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(49, 49);
            btnFind.TabIndex = 4;
            btnFind.Text = "🔍";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            // 
            // FindDialog
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1054, 58);
            Controls.Add(btnFind);
            Controls.Add(btnCancel);
            Controls.Add(btnPrev);
            Controls.Add(btnNext);
            Controls.Add(txtFind);
            Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FindDialog";
            StartPosition = FormStartPosition.Manual;
            Text = "Find";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFind;
        private Button btnNext;
        private Button btnPrev;
        private Button btnCancel;
        private Button btnFind;
    }
}