using System.Reflection.Metadata;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace puzzle
{
    public partial class frmPuzzle : Form
    {
        int[] tab = new int[16];
        int isCom = 0;
        public frmPuzzle()
        {
            InitializeComponent();
        }

        private void frmPuzzle_Load(object sender, EventArgs e)
        {
            isCom = 0;
            randNo();
        }
        private void randNo()
        {
            Array.Clear(tab);
            int i = 0, k;
            Random rand = new Random();
            for (i = 0; i < 15; i++)
            {
                k = rand.Next(1, 16);
                if (tab.Contains(k) == false)
                    tab[i] = k;
                else
                    i--;
            }
            tab[15] = 0;
            i = 0;
            foreach (Control ctrl in grpPuz.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.Text = tab[i].ToString();
                    i++;
                }
            }
            btn16.Text = " ";
        }
        private void btnRestart_Click(object sender, EventArgs e)
        {
            isCom = 0;
            randNo();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int k = btn.TabIndex;
            // MessageBox.Show("You clicked: " + btn.TabIndex);
            if(isCom==1)
               MessageBox.Show("Game Is Already Completed,Enter Restart button to solve again...");
            if (k + 1 < 16 && k + 1 >= 0 && tab[k + 1] == 0)
                swap(k, k + 1,btn);
            else if (k - 1 < 16 && k - 1 >= 0 && tab[k - 1] == 0)
                swap(k, k - 1, btn);
            else if (k + 4 < 16 && k + 4 >= 0 && tab[k + 4] == 0)
                swap(k, k + 4, btn);
            else if (k - 4 < 16 && k - 4 >= 0 && tab[k - 4] == 0)
                swap(k, k - 4, btn);
            else
                MessageBox.Show("Invalid Move,Please choose another valid move!!!");

            isWin();
        }

        private void swap(int i,int j,Button btn)
        {
            tab[i] = tab[i] + tab[j];
            tab[j] = tab[i] - tab[j];
            tab[i] = tab[i] - tab[j];
            //swap text of button
            foreach (Control ctrl in grpPuz.Controls)
            {
                
                    if (ctrl.TabIndex == j)
                    {
                        string temp = btn.Text;
                        btn.Text = ctrl.Text;
                        ctrl.Text = temp;
                        break;
                    }   
            }

        }

        private void isWin()
        {
            var flag = 0;
            for (var i = 0; i < 15; i++)
            {
                if (tab[i] != (i + 1))
                {
                    flag = 1;
                    break;
                }
            }

            if (flag == 0)
            {
                MessageBox.Show("Congratulation you have completed the game!!! Enter Restart button to solve again this puzzle");
                txtRes.Text = "Game Over...";
                isCom = 1;
            }
        }
    }
}
