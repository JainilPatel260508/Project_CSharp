using System.Windows.Forms;
using System;
using System.Drawing.Printing;
using MyNotepad;
namespace MyNotepade
{
    public partial class frmNotepad : Form
    {
        string currentFilePath = "";
        private bool isTextChanged = false, isFileSaved = true;
        PrintDocument printDoc = new PrintDocument();
        public int lastSearchIndex = 0;
        public string lastSearchTerm = "";

        public frmNotepad()
        {
            InitializeComponent();
            UpdateLineColumnStatus();
            UpdateCharacterCount();
            UpdateZoomStatus();
            statusBarToolStripMenuItem.Checked = !statusStrip1.Visible;
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            FontMenuItem1.ShortcutKeys = Keys.Control | Keys.F;
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveAsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            PrintMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            FindStripMenuItem.ShortcutKeys = Keys.Control | Keys.F;
            findNextStripMenuItem.ShortcutKeys = Keys.F3;
            findPreviousStripMenuItem.ShortcutKeys = Keys.Shift | Keys.F3;
            GotoStripMenuItem.ShortcutKeys = Keys.Control | Keys.G;
            openToolStripMenuItem.ShowShortcutKeys = true;
            printDoc.PrintPage += new PrintPageEventHandler(PrintPageHandler);
        }

        private void richTextBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                contextMenuStrip.Items[0].Enabled = richTextBox1.CanUndo;//Undo
                contextMenuStrip.Items[1].Enabled = richTextBox1.SelectionLength > 0; // Cut
                contextMenuStrip.Items[2].Enabled = richTextBox1.SelectionLength > 0; // Copy
                contextMenuStrip.Items[3].Enabled = Clipboard.ContainsText();//Paste
                contextMenuStrip.Items[4].Enabled = richTextBox1.SelectionLength > 0;//Delete
                contextMenuStrip.Items[5].Enabled = (richTextBox1.Text == "") ? false : true;

                contextMenuStrip.Show(richTextBox1, e.Location);
            }
        }

        private void CutClick(object sender, EventArgs e)
        {
            if (richTextBox1.SelectedText.Length > 0)
                richTextBox1.Cut();
        }

        private void UndoClick(object sender, EventArgs e)
        {
            if (richTextBox1.Text != "")
                richTextBox1.Undo();

        }

        private void CopyClick(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
                richTextBox1.Copy();
        }

        private void PasteClick(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
                richTextBox1.Paste();
        }

        private void DeleteClick(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                richTextBox1.SelectedText = "";
            }
        }

        private void SelectAllClick(object sender, EventArgs e)
        {
            if (richTextBox1.Text != "")
                richTextBox1.SelectAll();
        }

        private void editToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            undoToolStripMenuItem.Enabled = richTextBox1.CanUndo;//Undo
            cutToolStripMenuItem.Enabled = richTextBox1.SelectionLength > 0; // Cut
            copyToolStripMenuItem.Enabled = richTextBox1.SelectionLength > 0; // Copy
            pasteToolStripMenuItem.Enabled = Clipboard.ContainsText();//Paste
            deleteToolStripMenuItem.Enabled = richTextBox1.SelectionLength > 0;//Delete
            sellectAllStripMenuItem.Enabled = (richTextBox1.Text == "") ? false : true;
        }

        private void zoominToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.ZoomFactor < 5.0f)
            {
                richTextBox1.ZoomFactor += 0.1f;
            }
            UpdateZoomStatus();
        }

        private void zoomoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.ZoomFactor > 0.2f)
            {
                richTextBox1.ZoomFactor -= 0.1f;
            }
            UpdateZoomStatus();
        }

        private void restoredefaultZoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.ZoomFactor = 1.0f;
            UpdateZoomStatus();
        }

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            UpdateLineColumnStatus();
        }

        private void UpdateLineColumnStatus()
        {
            int index = richTextBox1.SelectionStart;

            int line = richTextBox1.GetLineFromCharIndex(index);
            int col = index - richTextBox1.GetFirstCharIndexOfCurrentLine();

            lineColStatus.Text = $"Ln {line + 1}, Col {col + 1}      |";
        }
        private void UpdateCharacterCount()
        {
            int characterCount = richTextBox1.Text.Length;
            CharacterStatus.Text = $"Characters: {characterCount}     |";
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            UpdateCharacterCount();
            isTextChanged = true;
            isFileSaved = false;
        }

        private void UpdateZoomStatus()
        {
            zoomStatus.Text = $"Zoom: {(int)(richTextBox1.ZoomFactor * 100)}%      |";
        }

        private void richTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (ModifierKeys.HasFlag(Keys.Control))
            {
                if (e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.Add)
                {
                    richTextBox1.ZoomFactor += 0.1f;
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract)
                {
                    richTextBox1.ZoomFactor -= 0.1f;
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.D0 || e.KeyCode == Keys.NumPad0)
                {
                    richTextBox1.ZoomFactor = 1.0f;
                    e.Handled = true;
                }
            }
            UpdateZoomStatus();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            wordWrapToolStripMenuItem.Checked = !wordWrapToolStripMenuItem.Checked;
            richTextBox1.WordWrap = wordWrapToolStripMenuItem.Checked;
        }

        private void statusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusBarToolStripMenuItem.Checked = !statusStrip1.Visible;
            statusStrip1.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isTextChanged && !isFileSaved)
            {
                DialogResult result = MessageBox.Show(
                    "Do you want to save changes to your document?",
                    "Notepad",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    saveToolStripMenuItem_Click(sender, e);
                }
                /*else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }*/
            }
            if (!isTextChanged && isFileSaved)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();

                openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                openFileDialog.Title = "Open";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    string fileContent = File.ReadAllText(filePath);
                    richTextBox1.Text = fileContent;
                    currentFilePath = openFileDialog.FileName;
                    isTextChanged = false;
                    isFileSaved = true;
                }
            }
        }

        private void CloseMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FontMenuItem1_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();

            fontDialog.Font = richTextBox1.Font;
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                if (richTextBox1.SelectedText == "")
                    richTextBox1.Font = fontDialog.Font;
                else
                    richTextBox1.SelectionFont = fontDialog.Font;
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Save As";
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog.DefaultExt = "txt";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = saveFileDialog.FileName;
                File.WriteAllText(currentFilePath, richTextBox1.Text);
                MessageBox.Show("File saved successfully!");
                isTextChanged = false;
                isFileSaved = true;
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentFilePath))
            {
                File.WriteAllText(currentFilePath, richTextBox1.Text);
                isTextChanged = false;
                isFileSaved = true;
            }
            else
                saveAsToolStripMenuItem_Click(sender, e);

        }

        private void frmNotepad_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isTextChanged && !isFileSaved)
            {
                DialogResult result = MessageBox.Show(
                    "Do you want to save changes to your document?",
                    "Notepad",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    saveToolStripMenuItem_Click(sender, e);
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }
        // Print dialog and all...
        private void PrintMenuItem_Click(object sender, EventArgs e)
        {
            /*PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDoc;
            preview.ShowDialog();*/
            using (PrintDialog printDialog = new PrintDialog())
            {
                printDialog.Document = printDoc;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDoc.Print();
                }
            }
        }
        private void PrintPageHandler(object sender, PrintPageEventArgs e)
        {
            string textToPrint = richTextBox1.Text;
            Font printFont = richTextBox1.Font;

            e.Graphics.DrawString(textToPrint, printFont, Brushes.Black, e.MarginBounds.Left, e.MarginBounds.Top);
        }

        // 🔍 First Find
        public void FindFirst(string searchText)
        {
            lastSearchTerm = searchText;
            lastSearchIndex = 0;
            FindNext(searchText);
        }

        // 🔁 Find Next
        public void FindNext(string searchText)
        {
            int start = lastSearchIndex;
            int index = richTextBox1.Text.IndexOf(searchText, start, StringComparison.OrdinalIgnoreCase);

            if (index != -1)
            {
                richTextBox1.Select(index, searchText.Length);
                richTextBox1.ScrollToCaret();
                richTextBox1.Focus();
                lastSearchIndex = index + searchText.Length;
            }
            else
            {
                MessageBox.Show("No more matches...");
                lastSearchIndex = 0; // reset
            }
        }

        // 🔁 Find Previous
        public void FindPrevious(string searchText)
        {
            int start = lastSearchIndex - searchText.Length - 1;
            if (start < 0) start = richTextBox1.Text.Length;

            int index = richTextBox1.Text.LastIndexOf(searchText, start, StringComparison.OrdinalIgnoreCase);

            if (index != -1)
            {
                richTextBox1.Select(index, searchText.Length);
                richTextBox1.ScrollToCaret();
                richTextBox1.Focus();
                lastSearchIndex = index;
            }
            else
            {
                MessageBox.Show("No previous matches...");
                lastSearchIndex = richTextBox1.Text.Length;
            }
        }
        private void FindStripMenuItem1_Click(object sender, EventArgs e)
        {
            FindDialog findDialog = new FindDialog(this); // pass MainForm reference
            findDialog.Show();
        }

        private void menuBold_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newFontStyle = currentFont.Bold ? currentFont.Style & ~FontStyle.Bold : currentFont.Style | FontStyle.Bold;

                richTextBox1.SelectionFont = new Font(currentFont, newFontStyle);
            }
            else if (richTextBox1.TextLength > 0)
            {
                richTextBox1.SelectAll();

                Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
                Font boldFont = new Font(currentFont, FontStyle.Bold);

                richTextBox1.SelectionFont = boldFont;

                richTextBox1.DeselectAll();
            }
        }

        private void menuItalic_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectedText != null && richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newFontStyle = currentFont.Italic ? currentFont.Style & ~FontStyle.Italic : currentFont.Style | FontStyle.Italic;

                richTextBox1.SelectionFont = new Font(currentFont, newFontStyle);
            }
            else if (richTextBox1.TextLength > 0)
            {
                richTextBox1.SelectAll();

                Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
                Font italicFont = new Font(currentFont, FontStyle.Italic);

                richTextBox1.SelectionFont = italicFont;

                richTextBox1.DeselectAll();
            }
        }

        private void GotoStripMenuItem_Click(object sender, EventArgs e)
        {
            int totalLines = richTextBox1.Lines.Length;
            GoToForm goTo = new GoToForm(totalLines);

            if (goTo.ShowDialog() == DialogResult.OK)
            {
                int line = goTo.LineNumber - 1; // 0-based index
                int index = richTextBox1.GetFirstCharIndexFromLine(line);

                if (index >= 0)
                {
                    richTextBox1.Focus();
                    richTextBox1.SelectionStart = index;
                    richTextBox1.SelectionLength = 0;
                    richTextBox1.ScrollToCaret();
                }
            }
        }
    }
}