using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StandardCalC
{
    public partial class frmStdCalc : Form
    {
        private double result = 0, temp = 0;
        int flag1 = 0, flag = 0, flag2=0;
        string oper;//,prev_oper;
        public frmStdCalc()
        {
            InitializeComponent();
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            lbl1.Text = "";
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            lbl1.Text = "";
            oper = "" ;
            result = 0;
            temp = 0;
            flag1 = 0;
            flag = 0;
            flag2 = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (lbl1.Text != "")
            {
                lbl1.Text = lbl1.Text.Substring(0, lbl1.Text.Length - 1);
                result = result - (result % 10)*10;
            }
        }

        private void btn_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button btn = (System.Windows.Forms.Button)sender;
            int flag = 0;
            switch(btn.Text)
            {
                case "x²":
                    temp= (Convert.ToDouble(lbl1.Text))* (Convert.ToDouble(lbl1.Text));
                    lbl1.Text = temp.ToString();
                    process(oper);
                    flag = 1;
                    break;


            }

            if ((!lbl1.Text.Contains(".") || btn.Text != "." )&& flag == 0)
                lbl1.Text += btn.Text;
        }

        private void btnopr_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button btn = (System.Windows.Forms.Button)sender;

            if (flag1 != 0 && flag == 0)
                equal_event();
             if (lbl1.Text != "")
            temp = Convert.ToDouble(lbl1.Text);
               
            oper = btn.Text;
            lbl1.Text = "";
            flag = 0;
            flag1 = 1;
        }
        private void process(string o)
        {
            if(lbl1.Text!="")
            {
                switch (o)
                {
                    case "+":
                        if (flag2 == 0)
                            result = Convert.ToDouble(lbl1.Text) + temp;
                        else
                            result += Convert.ToDouble(lbl1.Text);
                            lbl1.Text = result.ToString();
                        break;
                    case "x":
                        if (result == 0)
                            result = 1;
                        if(flag2==0)
                            result = temp*Convert.ToDouble(lbl1.Text);
                        else
                            result *= Convert.ToDouble(lbl1.Text);
                        lbl1.Text = result.ToString();
                        break;
                    case "-":
                        if(flag2==0)
                            result =temp- Convert.ToDouble(lbl1.Text);
                        else
                            result -= Convert.ToDouble(lbl1.Text);
                        lbl1.Text = result.ToString();
                        break;
                    case "÷":
                        
                        if (lbl1.Text == "0")
                        {
                            lbl1.Text = "Can't divide by zero...";
                            break;
                        }
                        else
                        {
                            if (result == 0)
                                result = 1;
                            if(flag2==0)
                                result =temp/ Convert.ToDouble(lbl1.Text);
                            else
                                result /= Convert.ToDouble(lbl1.Text);
                            lbl1.Text = result.ToString();
                            break;
                        }
                    case "=":
                        if (flag == 1)
                            process(oper);
                        //else

                            break;

                }
                flag2 = 1;
                temp = result;
            }
            else
                return;
        }

        private void btnRes_Click(object sender, EventArgs e)
        {
            flag = 1;
            flag2 = 1;
            temp=Convert.ToDouble(lbl1.Text);
            equal_event();
        }

        private void equal_event()
        {
            if (flag == 1)
                process("=");
            else
                process(oper);
        }
    }
}