namespace PKHeX.WinForms
{
    partial class SAV_Inventory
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
            components = new System.ComponentModel.Container();
            B_Cancel = new Majorsilence.Forms.Button();
            B_Save = new Majorsilence.Forms.Button();
            tabControl1 = new Majorsilence.Forms.TabControl();
            B_GiveAll = new Majorsilence.Forms.Button();
            B_Sort = new Majorsilence.Forms.Button();
            sortMenu = new Majorsilence.Forms.ContextMenuStrip(components);
            mnuSortName = new Majorsilence.Forms.ToolStripMenuItem();
            mnuSortNameReverse = new Majorsilence.Forms.ToolStripMenuItem();
            mnuSortCount = new Majorsilence.Forms.ToolStripMenuItem();
            mnuSortCountReverse = new Majorsilence.Forms.ToolStripMenuItem();
            mnuSortIndex = new Majorsilence.Forms.ToolStripMenuItem();
            mnuSortIndexReverse = new Majorsilence.Forms.ToolStripMenuItem();
            giveMenu = new Majorsilence.Forms.ContextMenuStrip(components);
            giveAll = new Majorsilence.Forms.ToolStripMenuItem();
            giveNone = new Majorsilence.Forms.ToolStripMenuItem();
            giveModify = new Majorsilence.Forms.ToolStripMenuItem();
            L_Count = new Majorsilence.Forms.Label();
            NUD_Count = new Majorsilence.Forms.NumericUpDown();
            tableLayoutPanel1 = new Majorsilence.Forms.TableLayoutPanel();
            toolStripSeparator1 = new Majorsilence.Forms.ToolStripSeparator();
            toolStripSeparator2 = new Majorsilence.Forms.ToolStripSeparator();
            sortMenu.SuspendLayout();
            giveMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUD_Count).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // B_Cancel
            // 
            B_Cancel.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            B_Cancel.Location = new System.Drawing.Point(252, 37);
            B_Cancel.Margin = new Majorsilence.Forms.Padding(0, 0, 4, 0);
            B_Cancel.Name = "B_Cancel";
            B_Cancel.Size = new System.Drawing.Size(88, 27);
            B_Cancel.TabIndex = 14;
            B_Cancel.Text = "Cancel";
            B_Cancel.UseVisualStyleBackColor = true;
            B_Cancel.Click += B_Cancel_Click;
            // 
            // B_Save
            // 
            B_Save.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            B_Save.Location = new System.Drawing.Point(252, 3);
            B_Save.Margin = new Majorsilence.Forms.Padding(0, 0, 4, 0);
            B_Save.Name = "B_Save";
            B_Save.Size = new System.Drawing.Size(88, 27);
            B_Save.TabIndex = 15;
            B_Save.Text = "Save";
            B_Save.UseVisualStyleBackColor = true;
            B_Save.Click += B_Save_Click;
            // 
            // tabControl1
            // 
            tabControl1.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            tabControl1.Location = new System.Drawing.Point(0, 0);
            tabControl1.Margin = new Majorsilence.Forms.Padding(0);
            tabControl1.Name = "tabControl1";
            tabControl1.Padding = new System.Drawing.Point(0, 0);
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(346, 293);
            tabControl1.TabIndex = 17;
            tabControl1.SelectedIndexChanged += SwitchBag;
            // 
            // B_GiveAll
            // 
            B_GiveAll.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            B_GiveAll.AutoSize = true;
            B_GiveAll.Location = new System.Drawing.Point(4, 37);
            B_GiveAll.Margin = new Majorsilence.Forms.Padding(4, 0, 0, 0);
            B_GiveAll.Name = "B_GiveAll";
            B_GiveAll.Size = new System.Drawing.Size(104, 27);
            B_GiveAll.TabIndex = 18;
            B_GiveAll.Text = "Give All";
            B_GiveAll.UseVisualStyleBackColor = true;
            B_GiveAll.Click += B_GiveAll_Click;
            // 
            // B_Sort
            // 
            B_Sort.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            B_Sort.AutoSize = true;
            B_Sort.ContextMenuStrip = sortMenu;
            B_Sort.Location = new System.Drawing.Point(4, 3);
            B_Sort.Margin = new Majorsilence.Forms.Padding(4, 0, 0, 0);
            B_Sort.Name = "B_Sort";
            B_Sort.Size = new System.Drawing.Size(104, 27);
            B_Sort.TabIndex = 19;
            B_Sort.Text = "Sort";
            B_Sort.UseVisualStyleBackColor = true;
            B_Sort.Click += B_Sort_Click;
            // 
            // sortMenu
            // 
            sortMenu.Items.AddRange(new Majorsilence.Forms.ToolStripItem[] { mnuSortName, mnuSortNameReverse, toolStripSeparator2, mnuSortCount, mnuSortCountReverse, toolStripSeparator1, mnuSortIndex, mnuSortIndexReverse });
            sortMenu.Name = "modifyMenu";
            sortMenu.Size = new System.Drawing.Size(170, 148);
            // 
            // mnuSortName
            // 
            mnuSortName.Image = Properties.Resources.alphaAZ;
            mnuSortName.Name = "mnuSortName";
            mnuSortName.Size = new System.Drawing.Size(169, 22);
            mnuSortName.Text = "Name";
            mnuSortName.Click += SortByName;
            // 
            // mnuSortNameReverse
            // 
            mnuSortNameReverse.Image = Properties.Resources.alphaZA;
            mnuSortNameReverse.Name = "mnuSortNameReverse";
            mnuSortNameReverse.Size = new System.Drawing.Size(169, 22);
            mnuSortNameReverse.Text = "Name (Reverse)";
            mnuSortNameReverse.Click += SortByName;
            // 
            // mnuSortCount
            // 
            mnuSortCount.Image = Properties.Resources.numlohi;
            mnuSortCount.Name = "mnuSortCount";
            mnuSortCount.Size = new System.Drawing.Size(169, 22);
            mnuSortCount.Text = "Count";
            mnuSortCount.Click += SortByCount;
            // 
            // mnuSortCountReverse
            // 
            mnuSortCountReverse.Image = Properties.Resources.numhilo;
            mnuSortCountReverse.Name = "mnuSortCountReverse";
            mnuSortCountReverse.Size = new System.Drawing.Size(169, 22);
            mnuSortCountReverse.Text = "Count (Reverse)";
            mnuSortCountReverse.Click += SortByCount;
            // 
            // mnuSortIndex
            // 
            mnuSortIndex.Image = Properties.Resources.numlohi;
            mnuSortIndex.Name = "mnuSortIndex";
            mnuSortIndex.Size = new System.Drawing.Size(169, 22);
            mnuSortIndex.Text = "Index";
            mnuSortIndex.Click += SortByIndex;
            // 
            // mnuSortIndexReverse
            // 
            mnuSortIndexReverse.Image = Properties.Resources.numhilo;
            mnuSortIndexReverse.Name = "mnuSortIndexReverse";
            mnuSortIndexReverse.Size = new System.Drawing.Size(169, 22);
            mnuSortIndexReverse.Text = "Index (Reverse)";
            mnuSortIndexReverse.Click += SortByIndex;
            // 
            // giveMenu
            // 
            giveMenu.Items.AddRange(new Majorsilence.Forms.ToolStripItem[] { giveAll, giveNone, giveModify });
            giveMenu.Name = "modifyMenu";
            giveMenu.Size = new System.Drawing.Size(118, 70);
            // 
            // giveAll
            // 
            giveAll.Image = Properties.Resources.database;
            giveAll.Name = "giveAll";
            giveAll.Size = new System.Drawing.Size(117, 22);
            giveAll.Text = "All";
            giveAll.Click += GiveAllItems;
            // 
            // giveNone
            // 
            giveNone.Image = Properties.Resources.open;
            giveNone.Name = "giveNone";
            giveNone.Size = new System.Drawing.Size(117, 22);
            giveNone.Text = "None";
            giveNone.Click += RemoveAllItems;
            // 
            // giveModify
            // 
            giveModify.Image = Properties.Resources.settings;
            giveModify.Name = "giveModify";
            giveModify.Size = new System.Drawing.Size(117, 22);
            giveModify.Text = "Modify";
            giveModify.Click += ModifyAllItems;
            // 
            // L_Count
            // 
            L_Count.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            L_Count.AutoSize = true;
            L_Count.Location = new System.Drawing.Point(111, 17);
            L_Count.Name = "L_Count";
            L_Count.Size = new System.Drawing.Size(45, 17);
            L_Count.TabIndex = 20;
            L_Count.Text = "Count:";
            // 
            // NUD_Count
            // 
            NUD_Count.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            NUD_Count.Location = new System.Drawing.Point(111, 38);
            NUD_Count.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NUD_Count.Name = "NUD_Count";
            NUD_Count.Size = new System.Drawing.Size(49, 25);
            NUD_Count.TabIndex = 21;
            NUD_Count.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            tableLayoutPanel1.Controls.Add(B_Save, 2, 0);
            tableLayoutPanel1.Controls.Add(B_Cancel, 2, 1);
            tableLayoutPanel1.Controls.Add(B_GiveAll, 0, 1);
            tableLayoutPanel1.Controls.Add(B_Sort, 0, 0);
            tableLayoutPanel1.Controls.Add(L_Count, 1, 0);
            tableLayoutPanel1.Controls.Add(NUD_Count, 1, 1);
            tableLayoutPanel1.Dock = Majorsilence.Forms.DockStyle.Bottom;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 293);
            tableLayoutPanel1.Margin = new Majorsilence.Forms.Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new Majorsilence.Forms.RowStyle(Majorsilence.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new Majorsilence.Forms.RowStyle(Majorsilence.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new System.Drawing.Size(344, 68);
            tableLayoutPanel1.TabIndex = 22;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new System.Drawing.Size(166, 6);
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new System.Drawing.Size(166, 6);
            // 
            // SAV_Inventory
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(344, 361);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(tabControl1);
            Icon = Properties.Resources.Icon;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(320, 400);
            Name = "SAV_Inventory";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "Inventory Editor";
            sortMenu.ResumeLayout(false);
            giveMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)NUD_Count).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private Majorsilence.Forms.Button B_Cancel;
        private Majorsilence.Forms.Button B_Save;
        private Majorsilence.Forms.TabControl tabControl1;
        private Majorsilence.Forms.Button B_GiveAll;
        private Majorsilence.Forms.Button B_Sort;
        private Majorsilence.Forms.ContextMenuStrip sortMenu;
        private Majorsilence.Forms.ToolStripMenuItem mnuSortNameReverse;
        private Majorsilence.Forms.ToolStripMenuItem mnuSortCountReverse;
        private Majorsilence.Forms.ContextMenuStrip giveMenu;
        private Majorsilence.Forms.ToolStripMenuItem giveNone;
        private Majorsilence.Forms.ToolStripMenuItem giveAll;
        private Majorsilence.Forms.ToolStripMenuItem mnuSortName;
        private Majorsilence.Forms.ToolStripMenuItem mnuSortCount;
        private Majorsilence.Forms.Label L_Count;
        private Majorsilence.Forms.NumericUpDown NUD_Count;
        private Majorsilence.Forms.ToolStripMenuItem giveModify;
        private Majorsilence.Forms.ToolStripMenuItem mnuSortIndex;
        private Majorsilence.Forms.ToolStripMenuItem mnuSortIndexReverse;
        private Majorsilence.Forms.TableLayoutPanel tableLayoutPanel1;
        private Majorsilence.Forms.ToolStripSeparator toolStripSeparator2;
        private Majorsilence.Forms.ToolStripSeparator toolStripSeparator1;
    }
}
