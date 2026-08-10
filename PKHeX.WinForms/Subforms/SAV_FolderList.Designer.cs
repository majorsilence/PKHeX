using System.Drawing;
using SystemColors = Majorsilence.Forms.SystemColors;
using Majorsilence.Forms.Drawing;

namespace PKHeX.WinForms
{
    partial class SAV_FolderList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Majorsilence.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new Majorsilence.Forms.DataGridViewCellStyle();
            Majorsilence.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new Majorsilence.Forms.DataGridViewCellStyle();
            FLP_Buttons = new Majorsilence.Forms.FlowLayoutPanel();
            TC_Tabs = new Majorsilence.Forms.TabControl();
            Tab_Recent = new Majorsilence.Forms.TabPage();
            dgDataRecent = new PKHeX.WinForms.Controls.DoubleBufferedDataGridView();
            Tab_Backup = new Majorsilence.Forms.TabPage();
            dgDataBackup = new PKHeX.WinForms.Controls.DoubleBufferedDataGridView();
            Tab_Folders = new Majorsilence.Forms.TabPage();
            CB_FilterColumn = new Majorsilence.Forms.ComboBox();
            TB_FilterTextContains = new Majorsilence.Forms.TextBox();
            TC_Tabs.SuspendLayout();
            Tab_Recent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgDataRecent).BeginInit();
            Tab_Backup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgDataBackup).BeginInit();
            Tab_Folders.SuspendLayout();
            SuspendLayout();
            // 
            // FLP_Buttons
            // 
            FLP_Buttons.AutoScroll = true;
            FLP_Buttons.Dock = Majorsilence.Forms.DockStyle.Fill;
            FLP_Buttons.Location = new Point(0, 0);
            FLP_Buttons.Name = "FLP_Buttons";
            FLP_Buttons.Padding = new Majorsilence.Forms.Padding(3);
            FLP_Buttons.Size = new Size(616, 331);
            FLP_Buttons.TabIndex = 0;
            // 
            // TC_Tabs
            // 
            TC_Tabs.Controls.Add(Tab_Recent);
            TC_Tabs.Controls.Add(Tab_Backup);
            TC_Tabs.Controls.Add(Tab_Folders);
            TC_Tabs.Dock = Majorsilence.Forms.DockStyle.Fill;
            TC_Tabs.Location = new Point(0, 0);
            TC_Tabs.Name = "TC_Tabs";
            TC_Tabs.SelectedIndex = 0;
            TC_Tabs.Size = new Size(624, 361);
            TC_Tabs.TabIndex = 1;
            // 
            // Tab_Recent
            // 
            Tab_Recent.Controls.Add(dgDataRecent);
            Tab_Recent.Location = new Point(4, 26);
            Tab_Recent.Name = "Tab_Recent";
            Tab_Recent.Size = new Size(616, 331);
            Tab_Recent.TabIndex = 1;
            Tab_Recent.Text = "Recent";
            Tab_Recent.UseVisualStyleBackColor = true;
            // 
            // dgDataRecent
            // 
            dgDataRecent.AllowUserToAddRows = false;
            dgDataRecent.AllowUserToDeleteRows = false;
            dgDataRecent.AllowUserToOrderColumns = true;
            dgDataRecent.AllowUserToResizeColumns = false;
            dgDataRecent.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = SystemColors.ControlLight;
            dgDataRecent.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgDataRecent.ClipboardCopyMode = Majorsilence.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dgDataRecent.ColumnHeadersHeightSizeMode = Majorsilence.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgDataRecent.Dock = Majorsilence.Forms.DockStyle.Fill;
            dgDataRecent.Location = new Point(0, 0);
            dgDataRecent.Margin = new Majorsilence.Forms.Padding(0);
            dgDataRecent.MultiSelect = false;
            dgDataRecent.Name = "dgDataRecent";
            dgDataRecent.RowHeadersVisible = false;
            dgDataRecent.SelectionMode = Majorsilence.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgDataRecent.Size = new Size(616, 331);
            dgDataRecent.TabIndex = 2;
            dgDataRecent.CellMouseDown += DataGridCellMouseDown;
            // 
            // Tab_Backup
            // 
            Tab_Backup.Controls.Add(dgDataBackup);
            Tab_Backup.Location = new Point(4, 26);
            Tab_Backup.Name = "Tab_Backup";
            Tab_Backup.Size = new Size(616, 331);
            Tab_Backup.TabIndex = 2;
            Tab_Backup.Text = "Backups";
            Tab_Backup.UseVisualStyleBackColor = true;
            // 
            // dgDataBackup
            // 
            dgDataBackup.AllowUserToAddRows = false;
            dgDataBackup.AllowUserToDeleteRows = false;
            dgDataBackup.AllowUserToOrderColumns = true;
            dgDataBackup.AllowUserToResizeColumns = false;
            dgDataBackup.AllowUserToResizeRows = false;
            dataGridViewCellStyle2.BackColor = SystemColors.ControlLight;
            dgDataBackup.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgDataBackup.ClipboardCopyMode = Majorsilence.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dgDataBackup.ColumnHeadersHeightSizeMode = Majorsilence.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgDataBackup.Dock = Majorsilence.Forms.DockStyle.Fill;
            dgDataBackup.Location = new Point(0, 0);
            dgDataBackup.MultiSelect = false;
            dgDataBackup.Name = "dgDataBackup";
            dgDataBackup.RowHeadersVisible = false;
            dgDataBackup.SelectionMode = Majorsilence.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgDataBackup.Size = new Size(616, 331);
            dgDataBackup.TabIndex = 1;
            dgDataBackup.CellMouseDown += DataGridCellMouseDown;
            // 
            // Tab_Folders
            // 
            Tab_Folders.Controls.Add(FLP_Buttons);
            Tab_Folders.Location = new Point(4, 26);
            Tab_Folders.Name = "Tab_Folders";
            Tab_Folders.Size = new Size(616, 331);
            Tab_Folders.TabIndex = 0;
            Tab_Folders.Text = "Folders";
            Tab_Folders.UseVisualStyleBackColor = true;
            // 
            // CB_FilterColumn
            // 
            CB_FilterColumn.DropDownStyle = Majorsilence.Forms.ComboBoxStyle.DropDownList;
            CB_FilterColumn.Location = new Point(327, 0);
            CB_FilterColumn.Name = "CB_FilterColumn";
            CB_FilterColumn.Size = new Size(121, 25);
            CB_FilterColumn.TabIndex = 0;
            CB_FilterColumn.SelectedIndexChanged += ChangeFilterIndex;
            // 
            // TB_FilterTextContains
            // 
            TB_FilterTextContains.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            TB_FilterTextContains.Location = new Point(449, 0);
            TB_FilterTextContains.Name = "TB_FilterTextContains";
            TB_FilterTextContains.Size = new Size(175, 25);
            TB_FilterTextContains.TabIndex = 2;
            TB_FilterTextContains.TextChanged += ChangeFilterText;
            // 
            // SAV_FolderList
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new Size(624, 361);
            Controls.Add(TB_FilterTextContains);
            Controls.Add(CB_FilterColumn);
            Controls.Add(TC_Tabs);
            Icon = Properties.Resources.Icon;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(640, 400);
            Name = "SAV_FolderList";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "Folder List";
            KeyDown += OnKeyDown;
            TC_Tabs.ResumeLayout(false);
            Tab_Recent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgDataRecent).EndInit();
            Tab_Backup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgDataBackup).EndInit();
            Tab_Folders.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Majorsilence.Forms.FlowLayoutPanel FLP_Buttons;
        private Majorsilence.Forms.TabControl TC_Tabs;
        private Majorsilence.Forms.TabPage Tab_Folders;
        private Majorsilence.Forms.TabPage Tab_Recent;
        private Majorsilence.Forms.TabPage Tab_Backup;
        private PKHeX.WinForms.Controls.DoubleBufferedDataGridView dgDataBackup;
        private PKHeX.WinForms.Controls.DoubleBufferedDataGridView dgDataRecent;
        private Majorsilence.Forms.ComboBox CB_FilterColumn;
        private Majorsilence.Forms.TextBox TB_FilterTextContains;
    }
}
