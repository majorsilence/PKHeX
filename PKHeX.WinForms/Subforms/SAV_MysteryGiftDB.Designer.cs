namespace PKHeX.WinForms
{
    partial class SAV_MysteryGiftDB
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
            SCR_Box = new Majorsilence.Forms.VScrollBar();
            menuStrip1 = new Majorsilence.Forms.MenuStrip();
            Menu_Close = new Majorsilence.Forms.ToolStripMenuItem();
            Menu_Exit = new Majorsilence.Forms.ToolStripMenuItem();
            Menu_Tools = new Majorsilence.Forms.ToolStripMenuItem();
            Menu_OpenDB = new Majorsilence.Forms.ToolStripMenuItem();
            Menu_Export = new Majorsilence.Forms.ToolStripMenuItem();
            Menu_Import = new Majorsilence.Forms.ToolStripMenuItem();
            P_Results = new Majorsilence.Forms.Panel();
            MysteryPokeGrid = new PKHeX.WinForms.Controls.PokeGrid();
            CB_HeldItem = new Majorsilence.Forms.ComboBox();
            CB_Species = new Majorsilence.Forms.ComboBox();
            CB_Move4 = new Majorsilence.Forms.ComboBox();
            CB_Move3 = new Majorsilence.Forms.ComboBox();
            CB_Move2 = new Majorsilence.Forms.ComboBox();
            CB_Move1 = new Majorsilence.Forms.ComboBox();
            Label_HeldItem = new Majorsilence.Forms.Label();
            Label_Species = new Majorsilence.Forms.Label();
            B_Search = new Majorsilence.Forms.Button();
            L_Move1 = new Majorsilence.Forms.Label();
            L_Move2 = new Majorsilence.Forms.Label();
            L_Move3 = new Majorsilence.Forms.Label();
            L_Move4 = new Majorsilence.Forms.Label();
            B_Reset = new Majorsilence.Forms.Button();
            L_Count = new Majorsilence.Forms.Label();
            L_Viewed = new Majorsilence.Forms.Label();
            CHK_IsEgg = new Majorsilence.Forms.CheckBox();
            CHK_Shiny = new Majorsilence.Forms.CheckBox();
            TLP_Filters = new Majorsilence.Forms.TableLayoutPanel();
            FLP_Format = new Majorsilence.Forms.FlowLayoutPanel();
            CB_FormatComparator = new Majorsilence.Forms.ComboBox();
            CB_Format = new Majorsilence.Forms.ComboBox();
            L_Format = new Majorsilence.Forms.Label();
            FLP_Level = new Majorsilence.Forms.FlowLayoutPanel();
            mnu = new Majorsilence.Forms.ContextMenuStrip(components);
            mnuView = new Majorsilence.Forms.ToolStripMenuItem();
            mnuSaveMG = new Majorsilence.Forms.ToolStripMenuItem();
            mnuSavePK = new Majorsilence.Forms.ToolStripMenuItem();
            hover = new Majorsilence.Forms.ToolTip(components);
            TC_SearchSettings = new Majorsilence.Forms.TabControl();
            Tab_General = new Majorsilence.Forms.TabPage();
            Tab_Advanced = new Majorsilence.Forms.TabPage();
            B_Add = new Majorsilence.Forms.Button();
            RTB_Instructions = new Majorsilence.Forms.RichTextBox();
            menuStrip1.SuspendLayout();
            P_Results.SuspendLayout();
            TLP_Filters.SuspendLayout();
            FLP_Format.SuspendLayout();
            mnu.SuspendLayout();
            TC_SearchSettings.SuspendLayout();
            Tab_General.SuspendLayout();
            Tab_Advanced.SuspendLayout();
            SuspendLayout();
            // 
            // SCR_Box
            // 
            SCR_Box.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            SCR_Box.LargeChange = 1;
            SCR_Box.Location = new System.Drawing.Point(299, 3);
            SCR_Box.Name = "SCR_Box";
            SCR_Box.Size = new System.Drawing.Size(24, 397);
            SCR_Box.TabIndex = 1;
            SCR_Box.Scroll += UpdateScroll;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = System.Drawing.Color.Transparent;
            menuStrip1.Items.AddRange(new Majorsilence.Forms.ToolStripItem[] { Menu_Close, Menu_Tools });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Majorsilence.Forms.Padding(7, 2, 0, 2);
            menuStrip1.Size = new System.Drawing.Size(692, 25);
            menuStrip1.TabIndex = 65;
            menuStrip1.Text = "menuStrip1";
            // 
            // Menu_Close
            // 
            Menu_Close.DropDownItems.AddRange(new Majorsilence.Forms.ToolStripItem[] { Menu_Exit });
            Menu_Close.Name = "Menu_Close";
            Menu_Close.Size = new System.Drawing.Size(39, 21);
            Menu_Close.Text = "File";
            // 
            // Menu_Exit
            // 
            Menu_Exit.Image = Properties.Resources.exit;
            Menu_Exit.Name = "Menu_Exit";
            Menu_Exit.ShortcutKeys = Majorsilence.Forms.Keys.Control | Majorsilence.Forms.Keys.E;
            Menu_Exit.ShowShortcutKeys = false;
            Menu_Exit.Size = new System.Drawing.Size(100, 22);
            Menu_Exit.Text = "&Close";
            Menu_Exit.Click += Menu_Exit_Click;
            // 
            // Menu_Tools
            // 
            Menu_Tools.DropDownItems.AddRange(new Majorsilence.Forms.ToolStripItem[] { Menu_OpenDB, Menu_Export, Menu_Import });
            Menu_Tools.Name = "Menu_Tools";
            Menu_Tools.Size = new System.Drawing.Size(51, 21);
            Menu_Tools.Text = "Tools";
            // 
            // Menu_OpenDB
            // 
            Menu_OpenDB.Image = Properties.Resources.folder;
            Menu_OpenDB.Name = "Menu_OpenDB";
            Menu_OpenDB.Size = new System.Drawing.Size(226, 22);
            Menu_OpenDB.Text = "Open Database Folder";
            Menu_OpenDB.Click += OpenDB;
            // 
            // Menu_Export
            // 
            Menu_Export.Image = Properties.Resources.export;
            Menu_Export.Name = "Menu_Export";
            Menu_Export.Size = new System.Drawing.Size(226, 22);
            Menu_Export.Text = "Export Results to Folder";
            Menu_Export.Click += Menu_Export_Click;
            // 
            // Menu_Import
            // 
            Menu_Import.Image = Properties.Resources.savePKM;
            Menu_Import.Name = "Menu_Import";
            Menu_Import.Size = new System.Drawing.Size(226, 22);
            Menu_Import.Text = "Import Results to SaveFile";
            Menu_Import.Click += Menu_Import_Click;
            // 
            // P_Results
            // 
            P_Results.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            P_Results.BackColor = Majorsilence.Forms.SystemColors.ButtonHighlight;
            P_Results.BorderStyle = Majorsilence.Forms.BorderStyle.FixedSingle;
            P_Results.Controls.Add(MysteryPokeGrid);
            P_Results.Controls.Add(SCR_Box);
            P_Results.Location = new System.Drawing.Point(14, 37);
            P_Results.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            P_Results.Name = "P_Results";
            P_Results.Size = new System.Drawing.Size(332, 406);
            P_Results.TabIndex = 66;
            // 
            // MysteryPokeGrid
            // 
            MysteryPokeGrid.BackgroundImageLayout = Majorsilence.Forms.ImageLayout.Stretch;
            MysteryPokeGrid.Location = new System.Drawing.Point(2, 2);
            MysteryPokeGrid.Margin = new Majorsilence.Forms.Padding(0);
            MysteryPokeGrid.Name = "MysteryPokeGrid";
            MysteryPokeGrid.Size = new System.Drawing.Size(293, 399);
            MysteryPokeGrid.TabIndex = 2;
            // 
            // CB_HeldItem
            // 
            CB_HeldItem.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            CB_HeldItem.AutoCompleteMode = Majorsilence.Forms.AutoCompleteMode.SuggestAppend;
            CB_HeldItem.AutoCompleteSource = Majorsilence.Forms.AutoCompleteSource.ListItems;
            CB_HeldItem.FormattingEnabled = true;
            CB_HeldItem.Location = new System.Drawing.Point(75, 52);
            CB_HeldItem.Margin = new Majorsilence.Forms.Padding(0, 0, 0, 1);
            CB_HeldItem.Name = "CB_HeldItem";
            CB_HeldItem.Size = new System.Drawing.Size(142, 25);
            CB_HeldItem.TabIndex = 69;
            // 
            // CB_Species
            // 
            CB_Species.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            CB_Species.AutoCompleteMode = Majorsilence.Forms.AutoCompleteMode.SuggestAppend;
            CB_Species.AutoCompleteSource = Majorsilence.Forms.AutoCompleteSource.ListItems;
            CB_Species.FormattingEnabled = true;
            CB_Species.Location = new System.Drawing.Point(75, 26);
            CB_Species.Margin = new Majorsilence.Forms.Padding(0, 0, 0, 1);
            CB_Species.Name = "CB_Species";
            CB_Species.Size = new System.Drawing.Size(142, 25);
            CB_Species.TabIndex = 67;
            // 
            // CB_Move4
            // 
            CB_Move4.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            CB_Move4.AutoCompleteMode = Majorsilence.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move4.AutoCompleteSource = Majorsilence.Forms.AutoCompleteSource.ListItems;
            CB_Move4.FormattingEnabled = true;
            CB_Move4.Location = new System.Drawing.Point(75, 156);
            CB_Move4.Margin = new Majorsilence.Forms.Padding(0, 0, 0, 1);
            CB_Move4.Name = "CB_Move4";
            CB_Move4.Size = new System.Drawing.Size(142, 25);
            CB_Move4.TabIndex = 74;
            // 
            // CB_Move3
            // 
            CB_Move3.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            CB_Move3.AutoCompleteMode = Majorsilence.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move3.AutoCompleteSource = Majorsilence.Forms.AutoCompleteSource.ListItems;
            CB_Move3.FormattingEnabled = true;
            CB_Move3.Location = new System.Drawing.Point(75, 130);
            CB_Move3.Margin = new Majorsilence.Forms.Padding(0, 0, 0, 1);
            CB_Move3.Name = "CB_Move3";
            CB_Move3.Size = new System.Drawing.Size(142, 25);
            CB_Move3.TabIndex = 73;
            // 
            // CB_Move2
            // 
            CB_Move2.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            CB_Move2.AutoCompleteMode = Majorsilence.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move2.AutoCompleteSource = Majorsilence.Forms.AutoCompleteSource.ListItems;
            CB_Move2.FormattingEnabled = true;
            CB_Move2.Location = new System.Drawing.Point(75, 104);
            CB_Move2.Margin = new Majorsilence.Forms.Padding(0, 0, 0, 1);
            CB_Move2.Name = "CB_Move2";
            CB_Move2.Size = new System.Drawing.Size(142, 25);
            CB_Move2.TabIndex = 72;
            // 
            // CB_Move1
            // 
            CB_Move1.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            CB_Move1.AutoCompleteMode = Majorsilence.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move1.AutoCompleteSource = Majorsilence.Forms.AutoCompleteSource.ListItems;
            CB_Move1.FormattingEnabled = true;
            CB_Move1.Location = new System.Drawing.Point(75, 78);
            CB_Move1.Margin = new Majorsilence.Forms.Padding(0, 0, 0, 1);
            CB_Move1.Name = "CB_Move1";
            CB_Move1.Size = new System.Drawing.Size(142, 25);
            CB_Move1.TabIndex = 71;
            // 
            // Label_HeldItem
            // 
            Label_HeldItem.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            Label_HeldItem.AutoSize = true;
            Label_HeldItem.Location = new System.Drawing.Point(4, 56);
            Label_HeldItem.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            Label_HeldItem.Name = "Label_HeldItem";
            Label_HeldItem.Size = new System.Drawing.Size(67, 17);
            Label_HeldItem.TabIndex = 93;
            Label_HeldItem.Text = "Held Item:";
            Label_HeldItem.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // Label_Species
            // 
            Label_Species.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            Label_Species.AutoSize = true;
            Label_Species.Location = new System.Drawing.Point(16, 30);
            Label_Species.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            Label_Species.Name = "Label_Species";
            Label_Species.Size = new System.Drawing.Size(55, 17);
            Label_Species.TabIndex = 90;
            Label_Species.Text = "Species:";
            Label_Species.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // B_Search
            // 
            B_Search.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            B_Search.Location = new System.Drawing.Point(355, 411);
            B_Search.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_Search.Name = "B_Search";
            B_Search.Size = new System.Drawing.Size(330, 32);
            B_Search.TabIndex = 102;
            B_Search.Text = "Search!";
            B_Search.UseVisualStyleBackColor = true;
            B_Search.Click += B_Search_Click;
            // 
            // L_Move1
            // 
            L_Move1.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            L_Move1.AutoSize = true;
            L_Move1.Location = new System.Drawing.Point(16, 82);
            L_Move1.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            L_Move1.Name = "L_Move1";
            L_Move1.Size = new System.Drawing.Size(55, 17);
            L_Move1.TabIndex = 105;
            L_Move1.Text = "Move 1:";
            L_Move1.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // L_Move2
            // 
            L_Move2.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            L_Move2.AutoSize = true;
            L_Move2.Location = new System.Drawing.Point(16, 108);
            L_Move2.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            L_Move2.Name = "L_Move2";
            L_Move2.Size = new System.Drawing.Size(55, 17);
            L_Move2.TabIndex = 106;
            L_Move2.Text = "Move 2:";
            L_Move2.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // L_Move3
            // 
            L_Move3.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            L_Move3.AutoSize = true;
            L_Move3.Location = new System.Drawing.Point(16, 134);
            L_Move3.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            L_Move3.Name = "L_Move3";
            L_Move3.Size = new System.Drawing.Size(55, 17);
            L_Move3.TabIndex = 107;
            L_Move3.Text = "Move 3:";
            L_Move3.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // L_Move4
            // 
            L_Move4.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            L_Move4.AutoSize = true;
            L_Move4.Location = new System.Drawing.Point(16, 160);
            L_Move4.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            L_Move4.Name = "L_Move4";
            L_Move4.Size = new System.Drawing.Size(55, 17);
            L_Move4.TabIndex = 108;
            L_Move4.Text = "Move 4:";
            L_Move4.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // B_Reset
            // 
            B_Reset.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Right;
            B_Reset.AutoSize = true;
            B_Reset.AutoSizeMode = Majorsilence.Forms.AutoSizeMode.GrowAndShrink;
            B_Reset.Location = new System.Drawing.Point(604, 0);
            B_Reset.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_Reset.Name = "B_Reset";
            B_Reset.Size = new System.Drawing.Size(88, 27);
            B_Reset.TabIndex = 111;
            B_Reset.Text = "Reset Filters";
            B_Reset.UseVisualStyleBackColor = true;
            B_Reset.Click += ResetFilters;
            // 
            // L_Count
            // 
            L_Count.Location = new System.Drawing.Point(115, 21);
            L_Count.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_Count.Name = "L_Count";
            L_Count.Size = new System.Drawing.Size(97, 15);
            L_Count.TabIndex = 114;
            L_Count.Text = "Count: {0}";
            L_Count.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleCenter;
            // 
            // L_Viewed
            // 
            L_Viewed.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            L_Viewed.AutoSize = true;
            L_Viewed.Location = new System.Drawing.Point(10, 445);
            L_Viewed.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_Viewed.Name = "L_Viewed";
            L_Viewed.Size = new System.Drawing.Size(99, 17);
            L_Viewed.TabIndex = 117;
            L_Viewed.Text = "Last Viewed: {0}";
            L_Viewed.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // CHK_IsEgg
            // 
            CHK_IsEgg.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            CHK_IsEgg.AutoSize = true;
            CHK_IsEgg.Checked = true;
            CHK_IsEgg.CheckState = Majorsilence.Forms.CheckState.Indeterminate;
            CHK_IsEgg.Location = new System.Drawing.Point(75, 4);
            CHK_IsEgg.Margin = new Majorsilence.Forms.Padding(0, 4, 0, 1);
            CHK_IsEgg.Name = "CHK_IsEgg";
            CHK_IsEgg.Size = new System.Drawing.Size(50, 21);
            CHK_IsEgg.TabIndex = 98;
            CHK_IsEgg.Text = "Egg";
            CHK_IsEgg.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            CHK_IsEgg.ThreeState = true;
            CHK_IsEgg.UseVisualStyleBackColor = true;
            // 
            // CHK_Shiny
            // 
            CHK_Shiny.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            CHK_Shiny.AutoSize = true;
            CHK_Shiny.Checked = true;
            CHK_Shiny.CheckState = Majorsilence.Forms.CheckState.Indeterminate;
            CHK_Shiny.Location = new System.Drawing.Point(18, 4);
            CHK_Shiny.Margin = new Majorsilence.Forms.Padding(0, 4, 0, 1);
            CHK_Shiny.Name = "CHK_Shiny";
            CHK_Shiny.Size = new System.Drawing.Size(57, 21);
            CHK_Shiny.TabIndex = 99;
            CHK_Shiny.Text = "Shiny";
            CHK_Shiny.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            CHK_Shiny.ThreeState = true;
            CHK_Shiny.UseVisualStyleBackColor = true;
            // 
            // TLP_Filters
            // 
            TLP_Filters.AutoScroll = true;
            TLP_Filters.AutoScrollMargin = new System.Drawing.Size(3, 3);
            TLP_Filters.AutoSize = true;
            TLP_Filters.ColumnCount = 2;
            TLP_Filters.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            TLP_Filters.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            TLP_Filters.Controls.Add(FLP_Format, 1, 15);
            TLP_Filters.Controls.Add(L_Format, 0, 15);
            TLP_Filters.Controls.Add(CHK_Shiny, 0, 0);
            TLP_Filters.Controls.Add(Label_Species, 0, 1);
            TLP_Filters.Controls.Add(CB_Species, 1, 1);
            TLP_Filters.Controls.Add(Label_HeldItem, 0, 3);
            TLP_Filters.Controls.Add(CB_HeldItem, 1, 3);
            TLP_Filters.Controls.Add(FLP_Level, 1, 5);
            TLP_Filters.Controls.Add(L_Move1, 0, 9);
            TLP_Filters.Controls.Add(CB_Move1, 1, 9);
            TLP_Filters.Controls.Add(L_Move2, 0, 10);
            TLP_Filters.Controls.Add(CB_Move2, 1, 10);
            TLP_Filters.Controls.Add(L_Move3, 0, 11);
            TLP_Filters.Controls.Add(CB_Move3, 1, 11);
            TLP_Filters.Controls.Add(L_Move4, 0, 12);
            TLP_Filters.Controls.Add(CB_Move4, 1, 12);
            TLP_Filters.Controls.Add(CHK_IsEgg, 1, 0);
            TLP_Filters.Dock = Majorsilence.Forms.DockStyle.Fill;
            TLP_Filters.Location = new System.Drawing.Point(0, 0);
            TLP_Filters.Margin = new Majorsilence.Forms.Padding(0);
            TLP_Filters.Name = "TLP_Filters";
            TLP_Filters.RowCount = 17;
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            TLP_Filters.Size = new System.Drawing.Size(322, 372);
            TLP_Filters.TabIndex = 118;
            // 
            // FLP_Format
            // 
            FLP_Format.AutoSize = true;
            FLP_Format.Controls.Add(CB_FormatComparator);
            FLP_Format.Controls.Add(CB_Format);
            FLP_Format.Location = new System.Drawing.Point(75, 182);
            FLP_Format.Margin = new Majorsilence.Forms.Padding(0);
            FLP_Format.Name = "FLP_Format";
            FLP_Format.Size = new System.Drawing.Size(141, 26);
            FLP_Format.TabIndex = 124;
            // 
            // CB_FormatComparator
            // 
            CB_FormatComparator.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            CB_FormatComparator.DropDownStyle = Majorsilence.Forms.ComboBoxStyle.DropDownList;
            CB_FormatComparator.FormattingEnabled = true;
            CB_FormatComparator.Items.AddRange(new object[] { "Any", ">=", "==", "<=" });
            CB_FormatComparator.Location = new System.Drawing.Point(0, 0);
            CB_FormatComparator.Margin = new Majorsilence.Forms.Padding(0, 0, 0, 1);
            CB_FormatComparator.Name = "CB_FormatComparator";
            CB_FormatComparator.Size = new System.Drawing.Size(62, 25);
            CB_FormatComparator.TabIndex = 122;
            CB_FormatComparator.SelectedIndexChanged += ChangeFormatFilter;
            // 
            // CB_Format
            // 
            CB_Format.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            CB_Format.DropDownStyle = Majorsilence.Forms.ComboBoxStyle.DropDownList;
            CB_Format.DropDownWidth = 100;
            CB_Format.FormattingEnabled = true;
            CB_Format.Items.AddRange(new object[] { "Any", ".wc9", ".wc8", ".wc7", ".wc6", ".pgf", ".pcd/pgt/.wc4" });
            CB_Format.Location = new System.Drawing.Point(62, 0);
            CB_Format.Margin = new Majorsilence.Forms.Padding(0, 0, 0, 1);
            CB_Format.Name = "CB_Format";
            CB_Format.Size = new System.Drawing.Size(79, 25);
            CB_Format.TabIndex = 121;
            CB_Format.Visible = false;
            // 
            // L_Format
            // 
            L_Format.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            L_Format.AutoSize = true;
            L_Format.Location = new System.Drawing.Point(19, 186);
            L_Format.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            L_Format.Name = "L_Format";
            L_Format.Size = new System.Drawing.Size(52, 17);
            L_Format.TabIndex = 122;
            L_Format.Text = "Format:";
            L_Format.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // FLP_Level
            // 
            FLP_Level.Anchor = Majorsilence.Forms.AnchorStyles.Left;
            FLP_Level.AutoSize = true;
            FLP_Level.Location = new System.Drawing.Point(75, 78);
            FLP_Level.Margin = new Majorsilence.Forms.Padding(0);
            FLP_Level.Name = "FLP_Level";
            FLP_Level.Size = new System.Drawing.Size(0, 0);
            FLP_Level.TabIndex = 119;
            // 
            // mnu
            // 
            mnu.Items.AddRange(new Majorsilence.Forms.ToolStripItem[] { mnuView, mnuSaveMG, mnuSavePK });
            mnu.Name = "contextMenuStrip1";
            mnu.Size = new System.Drawing.Size(135, 70);
            // 
            // mnuView
            // 
            mnuView.Image = Properties.Resources.other;
            mnuView.Name = "mnuView";
            mnuView.Size = new System.Drawing.Size(134, 22);
            mnuView.Text = "View";
            mnuView.Click += ClickView;
            // 
            // mnuSaveMG
            // 
            mnuSaveMG.Image = Properties.Resources.gift;
            mnuSaveMG.Name = "mnuSaveMG";
            mnuSaveMG.Size = new System.Drawing.Size(134, 22);
            mnuSaveMG.Text = "Save Gift";
            mnuSaveMG.Click += ClickSaveMG;
            // 
            // mnuSavePK
            // 
            mnuSavePK.Image = Properties.Resources.savePKM;
            mnuSavePK.Name = "mnuSavePK";
            mnuSavePK.Size = new System.Drawing.Size(134, 22);
            mnuSavePK.Text = "Save PKM";
            mnuSavePK.Click += ClickSavePK;
            // 
            // TC_SearchSettings
            // 
            TC_SearchSettings.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            TC_SearchSettings.Controls.Add(Tab_General);
            TC_SearchSettings.Controls.Add(Tab_Advanced);
            TC_SearchSettings.ItemSize = new System.Drawing.Size(57, 32);
            TC_SearchSettings.Location = new System.Drawing.Point(355, 0);
            TC_SearchSettings.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            TC_SearchSettings.Name = "TC_SearchSettings";
            TC_SearchSettings.SelectedIndex = 0;
            TC_SearchSettings.Size = new System.Drawing.Size(330, 412);
            TC_SearchSettings.TabIndex = 120;
            // 
            // Tab_General
            // 
            Tab_General.Controls.Add(TLP_Filters);
            Tab_General.Location = new System.Drawing.Point(4, 36);
            Tab_General.Margin = new Majorsilence.Forms.Padding(0);
            Tab_General.Name = "Tab_General";
            Tab_General.Size = new System.Drawing.Size(322, 372);
            Tab_General.TabIndex = 0;
            Tab_General.Text = "General";
            Tab_General.UseVisualStyleBackColor = true;
            // 
            // Tab_Advanced
            // 
            Tab_Advanced.Controls.Add(B_Add);
            Tab_Advanced.Controls.Add(RTB_Instructions);
            Tab_Advanced.Location = new System.Drawing.Point(4, 36);
            Tab_Advanced.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            Tab_Advanced.Name = "Tab_Advanced";
            Tab_Advanced.Size = new System.Drawing.Size(322, 372);
            Tab_Advanced.TabIndex = 1;
            Tab_Advanced.Text = "Advanced";
            Tab_Advanced.UseVisualStyleBackColor = true;
            // 
            // B_Add
            // 
            B_Add.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Right;
            B_Add.Location = new System.Drawing.Point(252, 0);
            B_Add.Margin = new Majorsilence.Forms.Padding(0);
            B_Add.Name = "B_Add";
            B_Add.Size = new System.Drawing.Size(70, 27);
            B_Add.TabIndex = 121;
            B_Add.Text = "Add";
            B_Add.UseVisualStyleBackColor = true;
            B_Add.Click += B_Add_Click;
            // 
            // RTB_Instructions
            // 
            RTB_Instructions.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            RTB_Instructions.Location = new System.Drawing.Point(0, 55);
            RTB_Instructions.Margin = new Majorsilence.Forms.Padding(0);
            RTB_Instructions.Name = "RTB_Instructions";
            RTB_Instructions.Size = new System.Drawing.Size(322, 317);
            RTB_Instructions.TabIndex = 120;
            RTB_Instructions.Text = "";
            // 
            // SAV_MysteryGiftDB
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(692, 463);
            Controls.Add(B_Reset);
            Controls.Add(TC_SearchSettings);
            Controls.Add(B_Search);
            Controls.Add(L_Viewed);
            Controls.Add(L_Count);
            Controls.Add(P_Results);
            Controls.Add(menuStrip1);
            FormBorderStyle = Majorsilence.Forms.FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.Icon;
            Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SAV_MysteryGiftDB";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "Database";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            P_Results.ResumeLayout(false);
            TLP_Filters.ResumeLayout(false);
            TLP_Filters.PerformLayout();
            FLP_Format.ResumeLayout(false);
            mnu.ResumeLayout(false);
            TC_SearchSettings.ResumeLayout(false);
            Tab_General.ResumeLayout(false);
            Tab_General.PerformLayout();
            Tab_Advanced.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Majorsilence.Forms.VScrollBar SCR_Box;
        private Majorsilence.Forms.MenuStrip menuStrip1;
        private Majorsilence.Forms.ToolStripMenuItem Menu_Close;
        private Majorsilence.Forms.ToolStripMenuItem Menu_Exit;
        private Majorsilence.Forms.ToolStripMenuItem Menu_Tools;
        private Majorsilence.Forms.ToolStripMenuItem Menu_OpenDB;
        private Majorsilence.Forms.Panel P_Results;
        private Majorsilence.Forms.ComboBox CB_HeldItem;
        public Majorsilence.Forms.ComboBox CB_Species;
        private Majorsilence.Forms.ComboBox CB_Move4;
        private Majorsilence.Forms.ComboBox CB_Move3;
        private Majorsilence.Forms.ComboBox CB_Move2;
        private Majorsilence.Forms.ComboBox CB_Move1;
        private Majorsilence.Forms.Label Label_HeldItem;
        private Majorsilence.Forms.Label Label_Species;
        private Majorsilence.Forms.Button B_Search;
        private Majorsilence.Forms.Label L_Move1;
        private Majorsilence.Forms.Label L_Move2;
        private Majorsilence.Forms.Label L_Move3;
        private Majorsilence.Forms.Label L_Move4;
        private Majorsilence.Forms.Button B_Reset;
        private Majorsilence.Forms.Label L_Count;
        private Majorsilence.Forms.Label L_Viewed;
        private Majorsilence.Forms.ToolStripMenuItem Menu_Export;
        private Majorsilence.Forms.TableLayoutPanel TLP_Filters;
        public Majorsilence.Forms.CheckBox CHK_Shiny;
        public Majorsilence.Forms.CheckBox CHK_IsEgg;
        private Majorsilence.Forms.FlowLayoutPanel FLP_Level;
        private Majorsilence.Forms.Label L_Format;
        private Majorsilence.Forms.FlowLayoutPanel FLP_Format;
        private Majorsilence.Forms.ComboBox CB_FormatComparator;
        private Majorsilence.Forms.ComboBox CB_Format;
        private Majorsilence.Forms.ToolStripMenuItem Menu_Import;
        private Controls.PokeGrid MysteryPokeGrid;
        private Majorsilence.Forms.ContextMenuStrip mnu;
        private Majorsilence.Forms.ToolStripMenuItem mnuView;
        private Majorsilence.Forms.ToolStripMenuItem mnuSaveMG;
        private Majorsilence.Forms.ToolStripMenuItem mnuSavePK;
        private Majorsilence.Forms.ToolTip hover;
        private Majorsilence.Forms.TabControl TC_SearchSettings;
        private Majorsilence.Forms.TabPage Tab_General;
        private Majorsilence.Forms.TabPage Tab_Advanced;
        private Majorsilence.Forms.RichTextBox RTB_Instructions;
        private Majorsilence.Forms.Button B_Add;
    }
}
