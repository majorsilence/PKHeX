namespace PKHeX.WinForms
{
    partial class SAV_PokedexSM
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
            LB_Species = new Majorsilence.Forms.ListBox();
            CHK_P1 = new Majorsilence.Forms.CheckBox();
            CHK_P2 = new Majorsilence.Forms.CheckBox();
            CHK_P3 = new Majorsilence.Forms.CheckBox();
            CHK_P4 = new Majorsilence.Forms.CheckBox();
            CHK_P5 = new Majorsilence.Forms.CheckBox();
            CHK_P6 = new Majorsilence.Forms.CheckBox();
            CHK_P7 = new Majorsilence.Forms.CheckBox();
            CHK_P8 = new Majorsilence.Forms.CheckBox();
            CHK_P9 = new Majorsilence.Forms.CheckBox();
            CHK_L7 = new Majorsilence.Forms.CheckBox();
            CHK_L6 = new Majorsilence.Forms.CheckBox();
            CHK_L5 = new Majorsilence.Forms.CheckBox();
            CHK_L4 = new Majorsilence.Forms.CheckBox();
            CHK_L3 = new Majorsilence.Forms.CheckBox();
            CHK_L2 = new Majorsilence.Forms.CheckBox();
            CHK_L1 = new Majorsilence.Forms.CheckBox();
            L_goto = new Majorsilence.Forms.Label();
            CB_Species = new Majorsilence.Forms.ComboBox();
            B_GiveAll = new Majorsilence.Forms.Button();
            B_Save = new Majorsilence.Forms.Button();
            B_Modify = new Majorsilence.Forms.Button();
            GB_Language = new Majorsilence.Forms.GroupBox();
            CHK_L9 = new Majorsilence.Forms.CheckBox();
            CHK_L8 = new Majorsilence.Forms.CheckBox();
            GB_Encountered = new Majorsilence.Forms.GroupBox();
            GB_Owned = new Majorsilence.Forms.GroupBox();
            GB_Displayed = new Majorsilence.Forms.GroupBox();
            modifyMenu = new Majorsilence.Forms.ContextMenuStrip(components);
            mnuSeenNone = new Majorsilence.Forms.ToolStripMenuItem();
            mnuSeenAll = new Majorsilence.Forms.ToolStripMenuItem();
            mnuCaughtNone = new Majorsilence.Forms.ToolStripMenuItem();
            mnuCaughtAll = new Majorsilence.Forms.ToolStripMenuItem();
            mnuComplete = new Majorsilence.Forms.ToolStripMenuItem();
            mnuFormNone = new Majorsilence.Forms.ToolStripMenuItem();
            mnuForm1 = new Majorsilence.Forms.ToolStripMenuItem();
            mnuFormAll = new Majorsilence.Forms.ToolStripMenuItem();
            LB_Forms = new Majorsilence.Forms.ListBox();
            GB_Language.SuspendLayout();
            GB_Encountered.SuspendLayout();
            GB_Owned.SuspendLayout();
            GB_Displayed.SuspendLayout();
            modifyMenu.SuspendLayout();
            SuspendLayout();
            // 
            // B_Cancel
            // 
            B_Cancel.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            B_Cancel.Location = new System.Drawing.Point(285, 301);
            B_Cancel.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            B_Cancel.Name = "B_Cancel";
            B_Cancel.Size = new System.Drawing.Size(93, 26);
            B_Cancel.TabIndex = 0;
            B_Cancel.Text = "Cancel";
            B_Cancel.UseVisualStyleBackColor = true;
            B_Cancel.Click += B_Cancel_Click;
            // 
            // LB_Species
            // 
            LB_Species.FormattingEnabled = true;
            LB_Species.ItemHeight = 15;
            LB_Species.Location = new System.Drawing.Point(14, 46);
            LB_Species.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            LB_Species.Name = "LB_Species";
            LB_Species.Size = new System.Drawing.Size(186, 199);
            LB_Species.TabIndex = 2;
            LB_Species.SelectedIndexChanged += ChangeLBSpecies;
            // 
            // CHK_P1
            // 
            CHK_P1.AutoSize = true;
            CHK_P1.Location = new System.Drawing.Point(21, 18);
            CHK_P1.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_P1.Name = "CHK_P1";
            CHK_P1.Size = new System.Drawing.Size(64, 19);
            CHK_P1.TabIndex = 3;
            CHK_P1.Text = "Owned";
            CHK_P1.UseVisualStyleBackColor = true;
            // 
            // CHK_P2
            // 
            CHK_P2.AutoSize = true;
            CHK_P2.Location = new System.Drawing.Point(7, 29);
            CHK_P2.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_P2.Name = "CHK_P2";
            CHK_P2.Size = new System.Drawing.Size(52, 19);
            CHK_P2.TabIndex = 4;
            CHK_P2.Text = "Male";
            CHK_P2.UseVisualStyleBackColor = true;
            CHK_P2.Click += ChangeEncountered;
            // 
            // CHK_P3
            // 
            CHK_P3.AutoSize = true;
            CHK_P3.Location = new System.Drawing.Point(7, 49);
            CHK_P3.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_P3.Name = "CHK_P3";
            CHK_P3.Size = new System.Drawing.Size(64, 19);
            CHK_P3.TabIndex = 5;
            CHK_P3.Text = "Female";
            CHK_P3.UseVisualStyleBackColor = true;
            CHK_P3.Click += ChangeEncountered;
            // 
            // CHK_P4
            // 
            CHK_P4.AutoSize = true;
            CHK_P4.Location = new System.Drawing.Point(7, 69);
            CHK_P4.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_P4.Name = "CHK_P4";
            CHK_P4.Size = new System.Drawing.Size(84, 19);
            CHK_P4.TabIndex = 6;
            CHK_P4.Text = "Shiny Male";
            CHK_P4.UseVisualStyleBackColor = true;
            CHK_P4.Click += ChangeEncountered;
            // 
            // CHK_P5
            // 
            CHK_P5.AutoSize = true;
            CHK_P5.Location = new System.Drawing.Point(7, 89);
            CHK_P5.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_P5.Name = "CHK_P5";
            CHK_P5.Size = new System.Drawing.Size(96, 19);
            CHK_P5.TabIndex = 7;
            CHK_P5.Text = "Shiny Female";
            CHK_P5.UseVisualStyleBackColor = true;
            CHK_P5.Click += ChangeEncountered;
            // 
            // CHK_P6
            // 
            CHK_P6.AutoSize = true;
            CHK_P6.Location = new System.Drawing.Point(7, 29);
            CHK_P6.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_P6.Name = "CHK_P6";
            CHK_P6.Size = new System.Drawing.Size(52, 19);
            CHK_P6.TabIndex = 8;
            CHK_P6.Text = "Male";
            CHK_P6.UseVisualStyleBackColor = true;
            CHK_P6.Click += ChangeDisplayed;
            // 
            // CHK_P7
            // 
            CHK_P7.AutoSize = true;
            CHK_P7.Location = new System.Drawing.Point(7, 49);
            CHK_P7.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_P7.Name = "CHK_P7";
            CHK_P7.Size = new System.Drawing.Size(64, 19);
            CHK_P7.TabIndex = 9;
            CHK_P7.Text = "Female";
            CHK_P7.UseVisualStyleBackColor = true;
            CHK_P7.Click += ChangeDisplayed;
            // 
            // CHK_P8
            // 
            CHK_P8.AutoSize = true;
            CHK_P8.Location = new System.Drawing.Point(7, 69);
            CHK_P8.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_P8.Name = "CHK_P8";
            CHK_P8.Size = new System.Drawing.Size(84, 19);
            CHK_P8.TabIndex = 10;
            CHK_P8.Text = "Shiny Male";
            CHK_P8.UseVisualStyleBackColor = true;
            CHK_P8.Click += ChangeDisplayed;
            // 
            // CHK_P9
            // 
            CHK_P9.AutoSize = true;
            CHK_P9.Location = new System.Drawing.Point(7, 89);
            CHK_P9.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_P9.Name = "CHK_P9";
            CHK_P9.Size = new System.Drawing.Size(96, 19);
            CHK_P9.TabIndex = 11;
            CHK_P9.Text = "Shiny Female";
            CHK_P9.UseVisualStyleBackColor = true;
            CHK_P9.Click += ChangeDisplayed;
            // 
            // CHK_L7
            // 
            CHK_L7.AutoSize = true;
            CHK_L7.Location = new System.Drawing.Point(21, 135);
            CHK_L7.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_L7.Name = "CHK_L7";
            CHK_L7.Size = new System.Drawing.Size(63, 19);
            CHK_L7.TabIndex = 19;
            CHK_L7.Text = "Korean";
            CHK_L7.UseVisualStyleBackColor = true;
            // 
            // CHK_L6
            // 
            CHK_L6.AutoSize = true;
            CHK_L6.Location = new System.Drawing.Point(21, 116);
            CHK_L6.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_L6.Name = "CHK_L6";
            CHK_L6.Size = new System.Drawing.Size(67, 19);
            CHK_L6.TabIndex = 18;
            CHK_L6.Text = "Spanish";
            CHK_L6.UseVisualStyleBackColor = true;
            // 
            // CHK_L5
            // 
            CHK_L5.AutoSize = true;
            CHK_L5.Location = new System.Drawing.Point(21, 96);
            CHK_L5.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_L5.Name = "CHK_L5";
            CHK_L5.Size = new System.Drawing.Size(68, 19);
            CHK_L5.TabIndex = 17;
            CHK_L5.Text = "German";
            CHK_L5.UseVisualStyleBackColor = true;
            // 
            // CHK_L4
            // 
            CHK_L4.AutoSize = true;
            CHK_L4.Location = new System.Drawing.Point(21, 76);
            CHK_L4.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_L4.Name = "CHK_L4";
            CHK_L4.Size = new System.Drawing.Size(58, 19);
            CHK_L4.TabIndex = 16;
            CHK_L4.Text = "Italian";
            CHK_L4.UseVisualStyleBackColor = true;
            // 
            // CHK_L3
            // 
            CHK_L3.AutoSize = true;
            CHK_L3.Location = new System.Drawing.Point(21, 56);
            CHK_L3.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_L3.Name = "CHK_L3";
            CHK_L3.Size = new System.Drawing.Size(62, 19);
            CHK_L3.TabIndex = 15;
            CHK_L3.Text = "French";
            CHK_L3.UseVisualStyleBackColor = true;
            // 
            // CHK_L2
            // 
            CHK_L2.AutoSize = true;
            CHK_L2.Location = new System.Drawing.Point(21, 38);
            CHK_L2.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_L2.Name = "CHK_L2";
            CHK_L2.Size = new System.Drawing.Size(64, 19);
            CHK_L2.TabIndex = 14;
            CHK_L2.Text = "English";
            CHK_L2.UseVisualStyleBackColor = true;
            // 
            // CHK_L1
            // 
            CHK_L1.AutoSize = true;
            CHK_L1.Location = new System.Drawing.Point(21, 18);
            CHK_L1.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_L1.Name = "CHK_L1";
            CHK_L1.Size = new System.Drawing.Size(73, 19);
            CHK_L1.TabIndex = 13;
            CHK_L1.Text = "Japanese";
            CHK_L1.UseVisualStyleBackColor = true;
            // 
            // L_goto
            // 
            L_goto.AutoSize = true;
            L_goto.Location = new System.Drawing.Point(14, 19);
            L_goto.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_goto.Name = "L_goto";
            L_goto.Size = new System.Drawing.Size(35, 15);
            L_goto.TabIndex = 20;
            L_goto.Text = "goto:";
            // 
            // CB_Species
            // 
            CB_Species.AutoCompleteMode = Majorsilence.Forms.AutoCompleteMode.Suggest;
            CB_Species.AutoCompleteSource = Majorsilence.Forms.AutoCompleteSource.ListItems;
            CB_Species.DropDownWidth = 95;
            CB_Species.FormattingEnabled = true;
            CB_Species.Items.AddRange(new object[] { "0" });
            CB_Species.Location = new System.Drawing.Point(58, 15);
            CB_Species.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CB_Species.Name = "CB_Species";
            CB_Species.Size = new System.Drawing.Size(142, 23);
            CB_Species.TabIndex = 21;
            CB_Species.SelectedIndexChanged += ChangeCBSpecies;
            CB_Species.SelectedValueChanged += ChangeCBSpecies;
            // 
            // B_GiveAll
            // 
            B_GiveAll.Location = new System.Drawing.Point(208, 12);
            B_GiveAll.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            B_GiveAll.Name = "B_GiveAll";
            B_GiveAll.Size = new System.Drawing.Size(70, 26);
            B_GiveAll.TabIndex = 23;
            B_GiveAll.Text = "Check All";
            B_GiveAll.UseVisualStyleBackColor = true;
            B_GiveAll.Click += B_GiveAll_Click;
            // 
            // B_Save
            // 
            B_Save.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            B_Save.Location = new System.Drawing.Point(385, 301);
            B_Save.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            B_Save.Name = "B_Save";
            B_Save.Size = new System.Drawing.Size(93, 26);
            B_Save.TabIndex = 24;
            B_Save.Text = "Save";
            B_Save.UseVisualStyleBackColor = true;
            B_Save.Click += B_Save_Click;
            // 
            // B_Modify
            // 
            B_Modify.Location = new System.Drawing.Point(405, 12);
            B_Modify.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            B_Modify.Name = "B_Modify";
            B_Modify.Size = new System.Drawing.Size(70, 26);
            B_Modify.TabIndex = 25;
            B_Modify.Text = "Modify...";
            B_Modify.UseVisualStyleBackColor = true;
            B_Modify.Click += B_Modify_Click;
            // 
            // GB_Language
            // 
            GB_Language.Controls.Add(CHK_L9);
            GB_Language.Controls.Add(CHK_L8);
            GB_Language.Controls.Add(CHK_L7);
            GB_Language.Controls.Add(CHK_L6);
            GB_Language.Controls.Add(CHK_L5);
            GB_Language.Controls.Add(CHK_L4);
            GB_Language.Controls.Add(CHK_L3);
            GB_Language.Controls.Add(CHK_L2);
            GB_Language.Controls.Add(CHK_L1);
            GB_Language.Location = new System.Drawing.Point(350, 95);
            GB_Language.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            GB_Language.Name = "GB_Language";
            GB_Language.Padding = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            GB_Language.Size = new System.Drawing.Size(126, 199);
            GB_Language.TabIndex = 26;
            GB_Language.TabStop = false;
            GB_Language.Text = "Languages";
            // 
            // CHK_L9
            // 
            CHK_L9.AutoSize = true;
            CHK_L9.Location = new System.Drawing.Point(21, 175);
            CHK_L9.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_L9.Name = "CHK_L9";
            CHK_L9.Size = new System.Drawing.Size(74, 19);
            CHK_L9.TabIndex = 21;
            CHK_L9.Text = "Chinese2";
            CHK_L9.UseVisualStyleBackColor = true;
            // 
            // CHK_L8
            // 
            CHK_L8.AutoSize = true;
            CHK_L8.Location = new System.Drawing.Point(21, 155);
            CHK_L8.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            CHK_L8.Name = "CHK_L8";
            CHK_L8.Size = new System.Drawing.Size(68, 19);
            CHK_L8.TabIndex = 20;
            CHK_L8.Text = "Chinese";
            CHK_L8.UseVisualStyleBackColor = true;
            // 
            // GB_Encountered
            // 
            GB_Encountered.Controls.Add(CHK_P5);
            GB_Encountered.Controls.Add(CHK_P4);
            GB_Encountered.Controls.Add(CHK_P3);
            GB_Encountered.Controls.Add(CHK_P2);
            GB_Encountered.Location = new System.Drawing.Point(208, 46);
            GB_Encountered.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            GB_Encountered.Name = "GB_Encountered";
            GB_Encountered.Padding = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            GB_Encountered.Size = new System.Drawing.Size(135, 120);
            GB_Encountered.TabIndex = 27;
            GB_Encountered.TabStop = false;
            GB_Encountered.Text = "Seen";
            // 
            // GB_Owned
            // 
            GB_Owned.Controls.Add(CHK_P1);
            GB_Owned.Location = new System.Drawing.Point(350, 46);
            GB_Owned.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            GB_Owned.Name = "GB_Owned";
            GB_Owned.Padding = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            GB_Owned.Size = new System.Drawing.Size(126, 41);
            GB_Owned.TabIndex = 28;
            GB_Owned.TabStop = false;
            GB_Owned.Text = "Owned";
            // 
            // GB_Displayed
            // 
            GB_Displayed.Controls.Add(CHK_P9);
            GB_Displayed.Controls.Add(CHK_P8);
            GB_Displayed.Controls.Add(CHK_P7);
            GB_Displayed.Controls.Add(CHK_P6);
            GB_Displayed.Location = new System.Drawing.Point(208, 174);
            GB_Displayed.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            GB_Displayed.Name = "GB_Displayed";
            GB_Displayed.Padding = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            GB_Displayed.Size = new System.Drawing.Size(135, 120);
            GB_Displayed.TabIndex = 31;
            GB_Displayed.TabStop = false;
            GB_Displayed.Text = "Displayed";
            // 
            // modifyMenu
            // 
            modifyMenu.Items.AddRange(new Majorsilence.Forms.ToolStripItem[] { mnuSeenNone, mnuSeenAll, mnuCaughtNone, mnuCaughtAll, mnuComplete });
            modifyMenu.Name = "modifyMenu";
            modifyMenu.Size = new System.Drawing.Size(150, 114);
            // 
            // mnuSeenNone
            // 
            mnuSeenNone.Name = "mnuSeenNone";
            mnuSeenNone.Size = new System.Drawing.Size(149, 22);
            mnuSeenNone.Text = "Seen none";
            mnuSeenNone.Click += ModifyAll;
            // 
            // mnuSeenAll
            // 
            mnuSeenAll.Name = "mnuSeenAll";
            mnuSeenAll.Size = new System.Drawing.Size(149, 22);
            mnuSeenAll.Text = "Seen all";
            mnuSeenAll.Click += ModifyAll;
            // 
            // mnuCaughtNone
            // 
            mnuCaughtNone.Name = "mnuCaughtNone";
            mnuCaughtNone.Size = new System.Drawing.Size(149, 22);
            mnuCaughtNone.Text = "Caught none";
            mnuCaughtNone.Click += ModifyAll;
            // 
            // mnuCaughtAll
            // 
            mnuCaughtAll.Name = "mnuCaughtAll";
            mnuCaughtAll.Size = new System.Drawing.Size(149, 22);
            mnuCaughtAll.Text = "Caught all";
            mnuCaughtAll.Click += ModifyAll;
            // 
            // mnuComplete
            // 
            mnuComplete.Name = "mnuComplete";
            mnuComplete.Size = new System.Drawing.Size(149, 22);
            mnuComplete.Text = "Complete Dex";
            mnuComplete.Click += ModifyAll;
            // 
            // mnuFormNone
            // 
            mnuFormNone.Name = "mnuFormNone";
            mnuFormNone.Size = new System.Drawing.Size(32, 19);
            // 
            // mnuForm1
            // 
            mnuForm1.Name = "mnuForm1";
            mnuForm1.Size = new System.Drawing.Size(32, 19);
            // 
            // mnuFormAll
            // 
            mnuFormAll.Name = "mnuFormAll";
            mnuFormAll.Size = new System.Drawing.Size(32, 19);
            // 
            // LB_Forms
            // 
            LB_Forms.FormattingEnabled = true;
            LB_Forms.ItemHeight = 15;
            LB_Forms.Location = new System.Drawing.Point(14, 256);
            LB_Forms.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            LB_Forms.Name = "LB_Forms";
            LB_Forms.Size = new System.Drawing.Size(186, 64);
            LB_Forms.TabIndex = 32;
            LB_Forms.SelectedIndexChanged += ChangeLBForms;
            // 
            // SAV_PokedexSM
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(486, 336);
            Controls.Add(LB_Forms);
            Controls.Add(GB_Displayed);
            Controls.Add(GB_Owned);
            Controls.Add(GB_Encountered);
            Controls.Add(GB_Language);
            Controls.Add(B_Modify);
            Controls.Add(B_Save);
            Controls.Add(B_GiveAll);
            Controls.Add(CB_Species);
            Controls.Add(L_goto);
            Controls.Add(LB_Species);
            Controls.Add(B_Cancel);
            FormBorderStyle = Majorsilence.Forms.FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.Icon;
            Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SAV_PokedexSM";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "Pokédex Editor";
            GB_Language.ResumeLayout(false);
            GB_Language.PerformLayout();
            GB_Encountered.ResumeLayout(false);
            GB_Encountered.PerformLayout();
            GB_Owned.ResumeLayout(false);
            GB_Owned.PerformLayout();
            GB_Displayed.ResumeLayout(false);
            GB_Displayed.PerformLayout();
            modifyMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Majorsilence.Forms.Button B_Cancel;
        private Majorsilence.Forms.ListBox LB_Species;
        private Majorsilence.Forms.CheckBox CHK_P1;
        private Majorsilence.Forms.CheckBox CHK_P2;
        private Majorsilence.Forms.CheckBox CHK_P3;
        private Majorsilence.Forms.CheckBox CHK_P4;
        private Majorsilence.Forms.CheckBox CHK_P5;
        private Majorsilence.Forms.CheckBox CHK_P6;
        private Majorsilence.Forms.CheckBox CHK_P7;
        private Majorsilence.Forms.CheckBox CHK_P8;
        private Majorsilence.Forms.CheckBox CHK_P9;
        private Majorsilence.Forms.CheckBox CHK_L7;
        private Majorsilence.Forms.CheckBox CHK_L6;
        private Majorsilence.Forms.CheckBox CHK_L5;
        private Majorsilence.Forms.CheckBox CHK_L4;
        private Majorsilence.Forms.CheckBox CHK_L3;
        private Majorsilence.Forms.CheckBox CHK_L2;
        private Majorsilence.Forms.CheckBox CHK_L1;
        private Majorsilence.Forms.Label L_goto;
        private Majorsilence.Forms.ComboBox CB_Species;
        private Majorsilence.Forms.Button B_GiveAll;
        private Majorsilence.Forms.Button B_Save;
        private Majorsilence.Forms.Button B_Modify;
        private Majorsilence.Forms.GroupBox GB_Language;
        private Majorsilence.Forms.GroupBox GB_Encountered;
        private Majorsilence.Forms.GroupBox GB_Owned;
        private Majorsilence.Forms.GroupBox GB_Displayed;
        private Majorsilence.Forms.ContextMenuStrip modifyMenu;
        private Majorsilence.Forms.ToolStripMenuItem mnuSeenNone;
        private Majorsilence.Forms.ToolStripMenuItem mnuSeenAll;
        private Majorsilence.Forms.ToolStripMenuItem mnuCaughtNone;
        private Majorsilence.Forms.ToolStripMenuItem mnuCaughtAll;
        private Majorsilence.Forms.ToolStripMenuItem mnuComplete;
        private Majorsilence.Forms.ToolStripMenuItem mnuFormNone;
        private Majorsilence.Forms.ToolStripMenuItem mnuForm1;
        private Majorsilence.Forms.ToolStripMenuItem mnuFormAll;
        private Majorsilence.Forms.CheckBox CHK_L8;
        private Majorsilence.Forms.CheckBox CHK_L9;
        private Majorsilence.Forms.ListBox LB_Forms;
    }
}
