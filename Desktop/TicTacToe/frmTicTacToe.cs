using System.Reflection.Metadata;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TicTacToe
{
    public partial class frmTicTacToe : Form
    {
        private int k = 1;
        public frmTicTacToe()
        {
            InitializeComponent();
        }

        private void txtPtr()
        {
            if (k > 4)
                isWin();

            if (k != 0)
            {
                if (k % 2 == 0)
                    txtprt.Text = "X's Turns";
                else
                    txtprt.Text = "O's Turns";
            }
        }

        private void btn_Click(object sender, EventArgs e)
        {

            System.Windows.Forms.Button btn = (System.Windows.Forms.Button)sender;
            if (k == 0)
                MessageBox.Show("Game Has Completed");
            else
            {
                if (btn.Text != "X" && btn.Text != "O")
                {
                    if (k % 2 == 0)
                        btn.Text = "X";

                    else
                        btn.Text = "O";
                    k++;
                }
                else
                    MessageBox.Show("Cannot Click Again!!!");

                txtPtr();
            }
        }

        private void isWin()
        {
            if ((btn1.Text + btn2.Text + btn3.Text) == "XXX" || (btn1.Text + btn2.Text + btn3.Text) == "OOO")
                print_res();
            else if ((btn4.Text + btn5.Text + btn6.Text) == "XXX" || (btn4.Text + btn5.Text + btn6.Text) == "OOO")
                print_res();
            else if ((btn7.Text + btn8.Text + btn9.Text) == "XXX" || (btn7.Text + btn8.Text + btn9.Text) == "OOO")
                print_res();
            else if ((btn1.Text + btn4.Text + btn7.Text) == "XXX" || (btn1.Text + btn4.Text + btn7.Text) == "OOO")
                print_res();
            else if ((btn2.Text + btn5.Text + btn8.Text) == "XXX" || (btn2.Text + btn5.Text + btn8.Text) == "OOO")
                print_res();
            else if ((btn3.Text + btn6.Text + btn9.Text) == "XXX" || (btn3.Text + btn6.Text + btn9.Text) == "OOO")
                print_res();
            else if ((btn1.Text + btn5.Text + btn9.Text) == "XXX" || (btn1.Text + btn5.Text + btn9.Text) == "OOO")
                print_res();
            else if ((btn3.Text + btn5.Text + btn7.Text) == "XXX" || (btn3.Text + btn5.Text + btn7.Text) == "OOO")
                print_res();
            else if (k == 10)
            {
                txtprt.Text = "It's Draw";
                k = 0;
            }
        }
        private void print_res()
        {
            if (k % 2 == 1)
                txtprt.Text = "X Is Winner!!!";
            else
                txtprt.Text = "O is winner!!!";
            k = 0;
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            k = 1;
            btn1.Text = " ";
            btn2.Text = " ";
            btn3.Text = " ";
            btn4.Text = " ";
            btn5.Text = " ";
            btn6.Text = " ";
            btn7.Text = " ";
            btn8.Text = " ";
            btn9.Text = " ";
            txtprt.Text = "O's Turns";
        }
    }
}
