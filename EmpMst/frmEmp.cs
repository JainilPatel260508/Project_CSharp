using EmpMst.DAL;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

namespace EmpMst
{
    public partial class frmEmp : Form
    {
        bool Isnew = false;
        public frmEmp()
        {
            InitializeComponent();
        }

        private void frmEmp_Load(object sender, EventArgs e)
        {
            getEmpData();
            showLastData();
            btnDelete.Enabled = false;
            btnEdit.Enabled = false;
            btnSave.Enabled = false;
        }
        private void getEmpData()
        {
            dbDAL objDAL = new dbDAL();
            dgEmpTable.DataSource = objDAL.getdata();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Isnew = true;
            dtpDob.TabIndex = 0;
            txtEmpName.Text = string.Empty;
            txtMobNo.Text = string.Empty;
            txtEmpId.Text = string.Empty;
            cmbDept.SelectedIndex = -1;

            btnEdit.Enabled = false;
            btnSave.Enabled = true;
            btnDelete.Enabled = false;
            btnNew.Enabled = false;
            dgEmpTable.Enabled = false;
            gbEmployee.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtpDob.Text == DateTime.Now.ToString() || txtEmpName.Text == string.Empty || txtMobNo.Text == string.Empty || cmbDept.SelectedIndex == -1)
            {
                MessageBox.Show("Enter valid all input!!!");
                showLastData();
                return;
            }
            else if (txtMobNo.Text.Length != 10)
            {
                MessageBox.Show("Enter 10 digits!!!");
                showLastData();
                return;
            }
            else
            {
                string sql = "";
                if (Isnew)
                {
                    sql = "Insert into Employee(EmpName,Dob,MobNo,DeptId) select";
                    sql += " '" + txtEmpName.Text + "','" + dtpDob.Text + "','" + txtMobNo.Text + "',";
                    sql += (cmbDept.SelectedIndex + 1).ToString();
                    //MessageBox.Show(sql);
                }
                else
                {
                    sql = "update Employee";
                    sql += " set EmpName='" + txtEmpName.Text + "', dob='" + dtpDob.Text + "', MobNo='" + txtMobNo.Text + "', DeptId=" + (cmbDept.SelectedIndex + 1).ToString();
                    sql += " where EmpId=" + txtEmpId.Text;
                }
                dbDAL objDal = new dbDAL();
                int res = objDal.ExeEmp(sql);
                if (res == 1)
                {
                    MessageBox.Show("Data is successfully saved.");
                    getEmpData();
                }
                else
                {
                    MessageBox.Show("Data is not saved.");
                }
            }
            getEmpData();
            showLastData();
            dgEmpTable.Enabled = true;
            gbEmployee.Enabled = false;
            btnSave.Enabled = false;
            btnNew.Enabled = true;
            btnDelete.Enabled = false;
            btnEdit.Enabled = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Isnew = false;
            btnNew.Enabled = false;
            btnDelete.Enabled = true;
            btnEdit.Enabled = false;
            btnSave.Enabled = true;
            dgEmpTable.Enabled = false;
            gbEmployee.Enabled = true;
        }

        private void showLastData()
        {
            gbEmployee.Enabled = false;
            DataGridViewRow row = dgEmpTable.Rows[(dgEmpTable.Rows.Count - 2)];
            txtEmpId.Text = row.Cells["EmpId"].Value.ToString();
            txtEmpName.Text = row.Cells["EmpName"].Value.ToString();
            dtpDob.Text = row.Cells["Dob"].Value.ToString();
            txtMobNo.Text = row.Cells["MobNo"].Value.ToString();
            cmbDept.SelectedIndex = (Convert.ToInt16(row.Cells["DeptId"].Value) - 1);
        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            showLastData();
            dgEmpTable.Enabled = true;
            gbEmployee.Enabled = false;
            btnSave.Enabled = false;
            btnNew.Enabled = true;
            btnDelete.Enabled = true;
            btnEdit.Enabled = true;
        }

        private void txtMobNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (char.IsDigit(e.KeyChar))
                return;

            e.Handled = true;
            MessageBox.Show("Only numbers are allowed!!!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                    "Do you want to delete?",
                    "Warning",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning
             );
            if (result == DialogResult.Yes)
            {
                string sql = "";
                //DataGridViewRow row = dgEmpTable.SelectedRows[0];
                //txtEmpId.Text = row.Cells["EmpId"].Value.ToString();
                sql = "Delete from Employee where EmpId = " + txtEmpId.Text;
                dbDAL objDal = new dbDAL();
                int res = objDal.ExeEmp(sql);
                if (res == 1)
                {
                    MessageBox.Show("Data is successfully deleted.");
                    getEmpData();
                }
                else
                {
                    MessageBox.Show("Data is not deleted.");
                }
                getEmpData();
                showLastData();
            }
        }

        private void dgEmpTable_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            gbEmployee.Enabled = false;
            try
            {
                // MessageBox.Show(e.RowIndex.ToString());
                DataGridViewRow row = dgEmpTable.SelectedRows[0];
                txtEmpId.Text = row.Cells["EmpId"].Value.ToString();
                txtEmpName.Text = row.Cells["EmpName"].Value.ToString();
                dtpDob.Text = row.Cells["Dob"].Value.ToString();
                txtMobNo.Text = row.Cells["MobNo"].Value.ToString();
                cmbDept.SelectedIndex = (Convert.ToInt16(row.Cells["DeptId"].Value) - 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            btnNew.Enabled = true;
            btnDelete.Enabled = true;
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            gbEmployee.Enabled = false;
        }
    }
}
