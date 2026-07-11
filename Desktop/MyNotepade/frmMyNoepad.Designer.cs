namespace MyNotepade
{
    partial class frmNotepad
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNotepad));
            menuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            PrintMenuItem = new ToolStripMenuItem();
            CloseMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            undoToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            cutToolStripMenuItem = new ToolStripMenuItem();
            copyToolStripMenuItem = new ToolStripMenuItem();
            pasteToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            sellectAllStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator7 = new ToolStripSeparator();
            FindStripMenuItem = new ToolStripMenuItem();
            findNextStripMenuItem = new ToolStripMenuItem();
            findPreviousStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator8 = new ToolStripSeparator();
            FontMenuItem1 = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            zoomToolStripMenuItem = new ToolStripMenuItem();
            zoominToolStripMenuItem = new ToolStripMenuItem();
            zoomoutToolStripMenuItem = new ToolStripMenuItem();
            restoredefaultZoomToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            statusBarToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator6 = new ToolStripSeparator();
            wordWrapToolStripMenuItem = new ToolStripMenuItem();
            menuBold = new ToolStripMenuItem();
            menuItalic = new ToolStripMenuItem();
            richTextBox1 = new RichTextBox();
            statusStrip1 = new StatusStrip();
            lineColStatus = new ToolStripStatusLabel();
            CharacterStatus = new ToolStripStatusLabel();
            zoomStatus = new ToolStripStatusLabel();
            contextMenuStrip = new ContextMenuStrip(components);
            undoToolStripMenuItem1 = new ToolStripMenuItem();
            cutToolStripMenuItem1 = new ToolStripMenuItem();
            copyToolStripMenuItem1 = new ToolStripMenuItem();
            pasteToolStripMenuItem1 = new ToolStripMenuItem();
            deleteToolStripMenuItem1 = new ToolStripMenuItem();
            selectAllToolStripMenuItem = new ToolStripMenuItem();
            GotoStripMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            statusStrip1.SuspendLayout();
            contextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip.ImageScalingSize = new Size(24, 24);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, viewToolStripMenuItem, menuBold, menuItalic });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(840, 40);
            menuStrip.TabIndex = 0;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, toolStripSeparator3, saveAsToolStripMenuItem, saveToolStripMenuItem, toolStripSeparator4, PrintMenuItem, CloseMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(67, 36);
            fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Image = (Image)resources.GetObject("openToolStripMenuItem.Image");
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(270, 40);
            openToolStripMenuItem.Text = "&Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(267, 6);
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Image = (Image)resources.GetObject("saveAsToolStripMenuItem.Image");
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(270, 40);
            saveAsToolStripMenuItem.Text = "&Save As";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Image = (Image)resources.GetObject("saveToolStripMenuItem.Image");
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(270, 40);
            saveToolStripMenuItem.Text = "S&ave";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(267, 6);
            // 
            // PrintMenuItem
            // 
            PrintMenuItem.Image = (Image)resources.GetObject("PrintMenuItem.Image");
            PrintMenuItem.Name = "PrintMenuItem";
            PrintMenuItem.Size = new Size(270, 40);
            PrintMenuItem.Text = "Print";
            PrintMenuItem.Click += PrintMenuItem_Click;
            // 
            // CloseMenuItem
            // 
            CloseMenuItem.Image = (Image)resources.GetObject("CloseMenuItem.Image");
            CloseMenuItem.Name = "CloseMenuItem";
            CloseMenuItem.Size = new Size(270, 40);
            CloseMenuItem.Text = "Close";
            CloseMenuItem.Click += CloseMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { undoToolStripMenuItem, toolStripSeparator2, cutToolStripMenuItem, copyToolStripMenuItem, pasteToolStripMenuItem, deleteToolStripMenuItem, toolStripSeparator1, sellectAllStripMenuItem, toolStripSeparator7, FindStripMenuItem, findNextStripMenuItem, findPreviousStripMenuItem, GotoStripMenuItem, toolStripSeparator8, FontMenuItem1 });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(70, 36);
            editToolStripMenuItem.Text = "&Edit";
            editToolStripMenuItem.DropDownOpening += editToolStripMenuItem_DropDownOpening;
            // 
            // undoToolStripMenuItem
            // 
            undoToolStripMenuItem.Image = (Image)resources.GetObject("undoToolStripMenuItem.Image");
            undoToolStripMenuItem.Name = "undoToolStripMenuItem";
            undoToolStripMenuItem.Size = new Size(270, 40);
            undoToolStripMenuItem.Text = "&Undo";
            undoToolStripMenuItem.Click += UndoClick;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(267, 6);
            // 
            // cutToolStripMenuItem
            // 
            cutToolStripMenuItem.Image = (Image)resources.GetObject("cutToolStripMenuItem.Image");
            cutToolStripMenuItem.Name = "cutToolStripMenuItem";
            cutToolStripMenuItem.Size = new Size(270, 40);
            cutToolStripMenuItem.Text = "Cu&t";
            cutToolStripMenuItem.Click += CutClick;
            // 
            // copyToolStripMenuItem
            // 
            copyToolStripMenuItem.Image = (Image)resources.GetObject("copyToolStripMenuItem.Image");
            copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            copyToolStripMenuItem.Size = new Size(270, 40);
            copyToolStripMenuItem.Text = "&Copy";
            copyToolStripMenuItem.Click += CopyClick;
            // 
            // pasteToolStripMenuItem
            // 
            pasteToolStripMenuItem.Image = (Image)resources.GetObject("pasteToolStripMenuItem.Image");
            pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            pasteToolStripMenuItem.Size = new Size(270, 40);
            pasteToolStripMenuItem.Text = "&Paste";
            pasteToolStripMenuItem.Click += PasteClick;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Image = (Image)resources.GetObject("deleteToolStripMenuItem.Image");
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(270, 40);
            deleteToolStripMenuItem.Text = "&Delete";
            deleteToolStripMenuItem.Click += DeleteClick;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(267, 6);
            // 
            // sellectAllStripMenuItem
            // 
            sellectAllStripMenuItem.Image = (Image)resources.GetObject("sellectAllStripMenuItem.Image");
            sellectAllStripMenuItem.Name = "sellectAllStripMenuItem";
            sellectAllStripMenuItem.Size = new Size(270, 40);
            sellectAllStripMenuItem.Text = "&Select All";
            sellectAllStripMenuItem.Click += SelectAllClick;
            // 
            // toolStripSeparator7
            // 
            toolStripSeparator7.Name = "toolStripSeparator7";
            toolStripSeparator7.Size = new Size(267, 6);
            // 
            // FindStripMenuItem
            // 
            FindStripMenuItem.Name = "FindStripMenuItem";
            FindStripMenuItem.Size = new Size(270, 40);
            FindStripMenuItem.Text = "Find";
            FindStripMenuItem.Click += FindStripMenuItem1_Click;
            // 
            // findNextStripMenuItem
            // 
            findNextStripMenuItem.Name = "findNextStripMenuItem";
            findNextStripMenuItem.Size = new Size(270, 40);
            findNextStripMenuItem.Text = "Find Next";
            findNextStripMenuItem.Click += FindStripMenuItem1_Click;
            // 
            // findPreviousStripMenuItem
            // 
            findPreviousStripMenuItem.Name = "findPreviousStripMenuItem";
            findPreviousStripMenuItem.Size = new Size(270, 40);
            findPreviousStripMenuItem.Text = "Find Previous";
            findPreviousStripMenuItem.Click += FindStripMenuItem1_Click;
            // 
            // toolStripSeparator8
            // 
            toolStripSeparator8.Name = "toolStripSeparator8";
            toolStripSeparator8.Size = new Size(267, 6);
            // 
            // FontMenuItem1
            // 
            FontMenuItem1.Name = "FontMenuItem1";
            FontMenuItem1.Size = new Size(270, 40);
            FontMenuItem1.Text = "Font";
            FontMenuItem1.Click += FontMenuItem1_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { zoomToolStripMenuItem, toolStripSeparator5, statusBarToolStripMenuItem, toolStripSeparator6, wordWrapToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(81, 36);
            viewToolStripMenuItem.Text = "&View";
            // 
            // zoomToolStripMenuItem
            // 
            zoomToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { zoominToolStripMenuItem, zoomoutToolStripMenuItem, restoredefaultZoomToolStripMenuItem });
            zoomToolStripMenuItem.Name = "zoomToolStripMenuItem";
            zoomToolStripMenuItem.Size = new Size(270, 40);
            zoomToolStripMenuItem.Text = "&zoom";
            // 
            // zoominToolStripMenuItem
            // 
            zoominToolStripMenuItem.Image = (Image)resources.GetObject("zoominToolStripMenuItem.Image");
            zoominToolStripMenuItem.Name = "zoominToolStripMenuItem";
            zoominToolStripMenuItem.Size = new Size(346, 40);
            zoominToolStripMenuItem.Text = "Zoom &in";
            zoominToolStripMenuItem.Click += zoominToolStripMenuItem_Click;
            // 
            // zoomoutToolStripMenuItem
            // 
            zoomoutToolStripMenuItem.Image = (Image)resources.GetObject("zoomoutToolStripMenuItem.Image");
            zoomoutToolStripMenuItem.Name = "zoomoutToolStripMenuItem";
            zoomoutToolStripMenuItem.Size = new Size(346, 40);
            zoomoutToolStripMenuItem.Text = "Zoom &out";
            zoomoutToolStripMenuItem.Click += zoomoutToolStripMenuItem_Click;
            // 
            // restoredefaultZoomToolStripMenuItem
            // 
            restoredefaultZoomToolStripMenuItem.Name = "restoredefaultZoomToolStripMenuItem";
            restoredefaultZoomToolStripMenuItem.Size = new Size(346, 40);
            restoredefaultZoomToolStripMenuItem.Text = "Restore &default zoom";
            restoredefaultZoomToolStripMenuItem.Click += restoredefaultZoomToolStripMenuItem_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(267, 6);
            // 
            // statusBarToolStripMenuItem
            // 
            statusBarToolStripMenuItem.Checked = true;
            statusBarToolStripMenuItem.CheckState = CheckState.Checked;
            statusBarToolStripMenuItem.Name = "statusBarToolStripMenuItem";
            statusBarToolStripMenuItem.Size = new Size(270, 40);
            statusBarToolStripMenuItem.Text = "&Status Bar";
            statusBarToolStripMenuItem.Click += statusBarToolStripMenuItem_Click;
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new Size(267, 6);
            // 
            // wordWrapToolStripMenuItem
            // 
            wordWrapToolStripMenuItem.Checked = true;
            wordWrapToolStripMenuItem.CheckState = CheckState.Checked;
            wordWrapToolStripMenuItem.Name = "wordWrapToolStripMenuItem";
            wordWrapToolStripMenuItem.Size = new Size(270, 40);
            wordWrapToolStripMenuItem.Text = "&Word Wrap";
            wordWrapToolStripMenuItem.Click += toolStripMenuItem1_Click;
            // 
            // menuBold
            // 
            menuBold.Name = "menuBold";
            menuBold.Size = new Size(78, 36);
            menuBold.Text = "Bold";
            menuBold.Click += menuBold_Click;
            // 
            // menuItalic
            // 
            menuItalic.Name = "menuItalic";
            menuItalic.Size = new Size(89, 36);
            menuItalic.Text = "Italics";
            menuItalic.Click += menuItalic_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.AcceptsTab = true;
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(0, 40);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ScrollBars = RichTextBoxScrollBars.Vertical;
            richTextBox1.Size = new Size(840, 367);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            richTextBox1.SelectionChanged += richTextBox1_SelectionChanged;
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            richTextBox1.KeyDown += richTextBox1_KeyDown;
            richTextBox1.MouseUp += richTextBox1_MouseUp;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lineColStatus, CharacterStatus, zoomStatus });
            statusStrip1.Location = new Point(0, 407);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(840, 32);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lineColStatus
            // 
            lineColStatus.Name = "lineColStatus";
            lineColStatus.Size = new Size(179, 25);
            lineColStatus.Text = "toolStripStatusLabel1";
            // 
            // CharacterStatus
            // 
            CharacterStatus.Name = "CharacterStatus";
            CharacterStatus.Size = new Size(179, 25);
            CharacterStatus.Text = "toolStripStatusLabel2";
            // 
            // zoomStatus
            // 
            zoomStatus.Name = "zoomStatus";
            zoomStatus.Size = new Size(179, 25);
            zoomStatus.Text = "toolStripStatusLabel3";
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.ImageScalingSize = new Size(24, 24);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { undoToolStripMenuItem1, cutToolStripMenuItem1, copyToolStripMenuItem1, pasteToolStripMenuItem1, deleteToolStripMenuItem1, selectAllToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(164, 196);
            // 
            // undoToolStripMenuItem1
            // 
            undoToolStripMenuItem1.Image = (Image)resources.GetObject("undoToolStripMenuItem1.Image");
            undoToolStripMenuItem1.Name = "undoToolStripMenuItem1";
            undoToolStripMenuItem1.Size = new Size(163, 32);
            undoToolStripMenuItem1.Text = "Undo";
            undoToolStripMenuItem1.Click += UndoClick;
            // 
            // cutToolStripMenuItem1
            // 
            cutToolStripMenuItem1.Image = (Image)resources.GetObject("cutToolStripMenuItem1.Image");
            cutToolStripMenuItem1.Name = "cutToolStripMenuItem1";
            cutToolStripMenuItem1.Size = new Size(163, 32);
            cutToolStripMenuItem1.Text = "Cut";
            cutToolStripMenuItem1.Click += CutClick;
            // 
            // copyToolStripMenuItem1
            // 
            copyToolStripMenuItem1.Image = (Image)resources.GetObject("copyToolStripMenuItem1.Image");
            copyToolStripMenuItem1.Name = "copyToolStripMenuItem1";
            copyToolStripMenuItem1.Size = new Size(163, 32);
            copyToolStripMenuItem1.Text = "Copy";
            copyToolStripMenuItem1.Click += CopyClick;
            // 
            // pasteToolStripMenuItem1
            // 
            pasteToolStripMenuItem1.Image = (Image)resources.GetObject("pasteToolStripMenuItem1.Image");
            pasteToolStripMenuItem1.Name = "pasteToolStripMenuItem1";
            pasteToolStripMenuItem1.Size = new Size(163, 32);
            pasteToolStripMenuItem1.Text = "Paste";
            pasteToolStripMenuItem1.Click += PasteClick;
            // 
            // deleteToolStripMenuItem1
            // 
            deleteToolStripMenuItem1.Image = (Image)resources.GetObject("deleteToolStripMenuItem1.Image");
            deleteToolStripMenuItem1.Name = "deleteToolStripMenuItem1";
            deleteToolStripMenuItem1.Size = new Size(163, 32);
            deleteToolStripMenuItem1.Text = "Delete";
            deleteToolStripMenuItem1.Click += DeleteClick;
            // 
            // selectAllToolStripMenuItem
            // 
            selectAllToolStripMenuItem.Image = (Image)resources.GetObject("selectAllToolStripMenuItem.Image");
            selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
            selectAllToolStripMenuItem.Size = new Size(163, 32);
            selectAllToolStripMenuItem.Text = "Select All";
            selectAllToolStripMenuItem.Click += SelectAllClick;
            // 
            // GotoStripMenuItem
            // 
            GotoStripMenuItem.Name = "GotoStripMenuItem";
            GotoStripMenuItem.Size = new Size(270, 40);
            GotoStripMenuItem.Text = "Go to";
            GotoStripMenuItem.Click += GotoStripMenuItem_Click;
            // 
            // frmNotepad
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(840, 439);
            Controls.Add(richTextBox1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "frmNotepad";
            Text = "Notepad";
            FormClosing += frmNotepad_FormClosing;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            contextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private RichTextBox richTextBox1;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem undoToolStripMenuItem;
        private ToolStripMenuItem cutToolStripMenuItem;
        private ToolStripMenuItem copyToolStripMenuItem;
        private ToolStripMenuItem pasteToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem zoomToolStripMenuItem;
        private ToolStripMenuItem zoominToolStripMenuItem;
        private ToolStripMenuItem zoomoutToolStripMenuItem;
        private ToolStripMenuItem restoredefaultZoomToolStripMenuItem;
        private ToolStripMenuItem statusBarToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem undoToolStripMenuItem1;
        private ToolStripMenuItem cutToolStripMenuItem1;
        private ToolStripMenuItem copyToolStripMenuItem1;
        private ToolStripMenuItem pasteToolStripMenuItem1;
        private ToolStripMenuItem deleteToolStripMenuItem1;
        private ToolStripMenuItem selectAllToolStripMenuItem;
        private ToolStripStatusLabel lineColStatus;
        private ToolStripStatusLabel CharacterStatus;
        private ToolStripStatusLabel zoomStatus;
        private ToolStripMenuItem wordWrapToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem sellectAllStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripMenuItem PrintMenuItem;
        private ToolStripSeparator toolStripSeparator7;
        private ToolStripMenuItem FontMenuItem1;
        private ToolStripMenuItem CloseMenuItem;
        private ToolStripMenuItem FindStripMenuItem;
        private ToolStripMenuItem findNextStripMenuItem;
        private ToolStripMenuItem findPreviousStripMenuItem;
        private ToolStripSeparator toolStripSeparator8;
        private ToolStripMenuItem menuBold;
        private ToolStripMenuItem menuItalic;
        private ToolStripMenuItem GotoStripMenuItem;
    }
}
