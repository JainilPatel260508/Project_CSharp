namespace SimpleCalc
{
    public partial class frmSimpleCalc : Form
    {
        public frmSimpleCalc()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtRes.Text = (Convert.ToDecimal(txtNo1.Text) + Convert.ToDecimal(txtNo2.Text)).ToString();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            txtRes.Text = (Convert.ToDecimal(txtNo1.Text) - Convert.ToDecimal(txtNo2.Text)).ToString();
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            txtRes.Text = (Convert.ToDecimal(txtNo1.Text) * Convert.ToDecimal(txtNo2.Text)).ToString();
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtNo2.Text) != 0)
            {
                MessageBox.Show("Is Not Valid!!According to fundamental of maths");
                return;
            }
            txtRes.Text = (Convert.ToDecimal(txtNo1.Text) / Convert.ToDecimal(txtNo2.Text)).ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtNo1_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))           
                return;
            if (char.IsDigit(e.KeyChar))           
                return;            
            if (e.KeyChar == '.')            
                return;            

            e.Handled = true;
            MessageBox.Show("Only decimal numbers are allowed.");
        }

        private void txtNo2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (char.IsDigit(e.KeyChar))
                return;
            if (e.KeyChar == '.')
                return;

            e.Handled = true;
            MessageBox.Show("Only decimal numbers are allowed.");
        }
    }
}
