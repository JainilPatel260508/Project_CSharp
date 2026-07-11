using MyNotepade;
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
    public partial class FindDialog : Form
    {
        private frmNotepad mainForm;

        public FindDialog(frmNotepad form)
        {
            InitializeComponent();
            mainForm = form;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string searchText = txtFind.Text;
            if (!string.IsNullOrEmpty(searchText))
            {
                mainForm.FindFirst(searchText);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string searchText = txtFind.Text;
            if (!string.IsNullOrEmpty(searchText))
            {
                mainForm.FindNext(searchText);
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            string searchText = txtFind.Text;
            if (!string.IsNullOrEmpty(searchText))
            {
                mainForm.FindPrevious(searchText);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
