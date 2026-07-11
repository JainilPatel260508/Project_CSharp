namespace EmpMst
{
    partial class frmEmp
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
            gbEmployee = new GroupBox();
            dtpDob = new DateTimePicker();
            cmbDept = new ComboBox();
            lblDeparment = new Label();
            txtMobNo = new TextBox();
            lblMoNo = new Label();
            lblDOB = new Label();
            txtEmpName = new TextBox();
            lblEmpName = new Label();
            txtEmpId = new TextBox();
            lblEmpId = new Label();
            EmpId = new GroupBox();
            btnEdit = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancle = new Button();
            btnNew = new Button();
            grp = new GroupBox();
            dgEmpTable = new DataGridView();
            gbEmployee.SuspendLayout();
            EmpId.SuspendLayout();
            grp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgEmpTable).BeginInit();
            SuspendLayout();
            // 
            // gbEmployee
            // 
            gbEmployee.Controls.Add(dtpDob);
            gbEmployee.Controls.Add(cmbDept);
            gbEmployee.Controls.Add(lblDeparment);
            gbEmployee.Controls.Add(txtMobNo);
            gbEmployee.Controls.Add(lblMoNo);
            gbEmployee.Controls.Add(lblDOB);
            gbEmployee.Controls.Add(txtEmpName);
            gbEmployee.Controls.Add(lblEmpName);
            gbEmployee.Controls.Add(txtEmpId);
            gbEmployee.Controls.Add(lblEmpId);
            gbEmployee.Location = new Point(12, 12);
            gbEmployee.Name = "gbEmployee";
            gbEmployee.Size = new Size(988, 156);
            gbEmployee.TabIndex = 0;
            gbEmployee.TabStop = false;
            gbEmployee.Text = "Employee";
            // 
            // dtpDob
            // 
            dtpDob.Location = new Point(91, 93);
            dtpDob.Name = "dtpDob";
            dtpDob.Size = new Size(187, 31);
            dtpDob.TabIndex = 5;
            // 
            // cmbDept
            // 
            cmbDept.FormattingEnabled = true;
            cmbDept.Items.AddRange(new object[] { "Purchase", "Account" });
            cmbDept.Location = new Point(711, 95);
            cmbDept.Name = "cmbDept";
            cmbDept.Size = new Size(182, 33);
            cmbDept.TabIndex = 9;
            // 
            // lblDeparment
            // 
            lblDeparment.AutoSize = true;
            lblDeparment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDeparment.Location = new Point(585, 95);
            lblDeparment.Name = "lblDeparment";
            lblDeparment.Size = new Size(120, 25);
            lblDeparment.TabIndex = 8;
            lblDeparment.Text = "Department:";
            // 
            // txtMobNo
            // 
            txtMobNo.Location = new Point(396, 93);
            txtMobNo.Name = "txtMobNo";
            txtMobNo.Size = new Size(159, 31);
            txtMobNo.TabIndex = 7;
            txtMobNo.KeyPress += txtMobNo_KeyPress;
            // 
            // lblMoNo
            // 
            lblMoNo.AutoSize = true;
            lblMoNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMoNo.Location = new Point(284, 98);
            lblMoNo.Name = "lblMoNo";
            lblMoNo.Size = new Size(106, 25);
            lblMoNo.TabIndex = 6;
            lblMoNo.Text = "Mobile No:";
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDOB.Location = new Point(29, 98);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(56, 25);
            lblDOB.TabIndex = 4;
            lblDOB.Text = "DOB:";
            // 
            // txtEmpName
            // 
            txtEmpName.Location = new Point(383, 38);
            txtEmpName.Name = "txtEmpName";
            txtEmpName.Size = new Size(415, 31);
            txtEmpName.TabIndex = 3;
            // 
            // lblEmpName
            // 
            lblEmpName.AutoSize = true;
            lblEmpName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpName.Location = new Point(273, 38);
            lblEmpName.Name = "lblEmpName";
            lblEmpName.Size = new Size(109, 25);
            lblEmpName.TabIndex = 2;
            lblEmpName.Text = "Emp Name:";
            // 
            // txtEmpId
            // 
            txtEmpId.Location = new Point(108, 38);
            txtEmpId.Name = "txtEmpId";
            txtEmpId.ReadOnly = true;
            txtEmpId.Size = new Size(109, 31);
            txtEmpId.TabIndex = 1;
            // 
            // lblEmpId
            // 
            lblEmpId.AutoSize = true;
            lblEmpId.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmpId.Location = new Point(29, 38);
            lblEmpId.Name = "lblEmpId";
            lblEmpId.Size = new Size(76, 25);
            lblEmpId.TabIndex = 0;
            lblEmpId.Text = "Emp Id:";
            // 
            // EmpId
            // 
            EmpId.Controls.Add(btnEdit);
            EmpId.Controls.Add(btnSave);
            EmpId.Controls.Add(btnDelete);
            EmpId.Controls.Add(btnCancle);
            EmpId.Controls.Add(btnNew);
            EmpId.Location = new Point(12, 174);
            EmpId.Name = "EmpId";
            EmpId.Size = new Size(992, 70);
            EmpId.TabIndex = 1;
            EmpId.TabStop = false;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(305, 19);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(106, 34);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(417, 19);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(106, 34);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(529, 19);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(106, 34);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCancle
            // 
            btnCancle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancle.Location = new Point(641, 19);
            btnCancle.Name = "btnCancle";
            btnCancle.Size = new Size(106, 34);
            btnCancle.TabIndex = 1;
            btnCancle.Text = "Cancle";
            btnCancle.UseVisualStyleBackColor = true;
            btnCancle.Click += btnCancle_Click;
            // 
            // btnNew
            // 
            btnNew.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNew.Location = new Point(193, 19);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(106, 34);
            btnNew.TabIndex = 0;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // grp
            // 
            grp.Controls.Add(dgEmpTable);
            grp.Location = new Point(12, 250);
            grp.Name = "grp";
            grp.Size = new Size(992, 234);
            grp.TabIndex = 2;
            grp.TabStop = false;
            // 
            // dgEmpTable
            // 
            dgEmpTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgEmpTable.Location = new Point(6, 18);
            dgEmpTable.MultiSelect = false;
            dgEmpTable.Name = "dgEmpTable";
            dgEmpTable.RowHeadersWidth = 62;
            dgEmpTable.Size = new Size(980, 210);
            dgEmpTable.TabIndex = 0;
            dgEmpTable.RowHeaderMouseClick += dgEmpTable_RowHeaderMouseClick;
            // 
            // frmEmp
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1016, 496);
            Controls.Add(grp);
            Controls.Add(EmpId);
            Controls.Add(gbEmployee);
            Name = "frmEmp";
            Text = "Employee";
            Load += frmEmp_Load;
            gbEmployee.ResumeLayout(false);
            gbEmployee.PerformLayout();
            EmpId.ResumeLayout(false);
            grp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgEmpTable).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbEmployee;
        private GroupBox EmpId;
        private GroupBox grp;
        private DataGridView dgEmpTable;
        private TextBox txtEmpId;
        private Label lblEmpId;
        private TextBox txtEmpName;
        private Label lblEmpName;
        private Label lblDeparment;
        private TextBox txtMobNo;
        private Label lblMoNo;
        private Label lblDOB;
        private ComboBox cmbDept;
        private Button btnEdit;
        private Button btnSave;
        private Button btnDelete;
        private Button btnCancle;
        private Button btnNew;
        private DateTimePicker dtpDob;
    }
}
