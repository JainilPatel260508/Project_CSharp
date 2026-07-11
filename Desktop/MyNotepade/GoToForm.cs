using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyNotepad
{
    public partial class GoToForm : Form
    {
        public int LineNumber { get; private set; }

        public GoToForm(int maxLines)
        {
            InitializeComponent();

            txtLineNumber.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            btnOk.Click += (s, e) =>
            {
                if (int.TryParse(txtLineNumber.Text, out int line))
                {
                    if (line > 0 && line <= maxLines)
                    {
                        LineNumber = line;
                        DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show($"Enter a line number between 1 and {maxLines}.", "Invalid Input");
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid number.");
                }
            };
        }
    }
}
