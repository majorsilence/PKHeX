using PKHeX.Core;

namespace PKHeX.WinForms
{
    partial class SAV_HallOfFame3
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
            LB_Entries = new Majorsilence.Forms.ListBox();
            CB_Species = new Majorsilence.Forms.ComboBox();
            NUD_Members = new Majorsilence.Forms.NumericUpDown();
            TB_PID = new Majorsilence.Forms.TextBox();
            TB_Nickname = new PKHeX.WinForms.Controls.RenderedString();
            L_TID = new Majorsilence.Forms.Label();
            L_SID = new Majorsilence.Forms.Label();
            L_PID = new Majorsilence.Forms.Label();
            L_Nickname = new Majorsilence.Forms.Label();
            L_Level = new Majorsilence.Forms.Label();
            NUD_Level = new Majorsilence.Forms.NumericUpDown();
            B_Save = new Majorsilence.Forms.Button();
            B_Cancel = new Majorsilence.Forms.Button();
            TB_TID = new Majorsilence.Forms.MaskedTextBox();
            TB_SID = new Majorsilence.Forms.MaskedTextBox();
            CHK_Shiny = new Majorsilence.Forms.CheckBox();
            B_Clear = new Majorsilence.Forms.Button();
            PB_Sprite = new Majorsilence.Forms.PictureBox();
            B_ImportParty = new Majorsilence.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)NUD_Members).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_Level).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PB_Sprite).BeginInit();
            SuspendLayout();
            // 
            // LB_Entries
            // 
            LB_Entries.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            LB_Entries.FormattingEnabled = true;
            LB_Entries.Location = new System.Drawing.Point(12, 14);
            LB_Entries.Name = "LB_Entries";
            LB_Entries.Size = new System.Drawing.Size(120, 242);
            LB_Entries.TabIndex = 0;
            // 
            // CB_Species
            // 
            CB_Species.FormattingEnabled = true;
            CB_Species.Location = new System.Drawing.Point(223, 87);
            CB_Species.Name = "CB_Species";
            CB_Species.Size = new System.Drawing.Size(119, 25);
            CB_Species.TabIndex = 2;
            // 
            // NUD_Members
            // 
            NUD_Members.Location = new System.Drawing.Point(181, 14);
            NUD_Members.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            NUD_Members.Name = "NUD_Members";
            NUD_Members.Size = new System.Drawing.Size(35, 25);
            NUD_Members.TabIndex = 3;
            // 
            // TB_PID
            // 
            TB_PID.CharacterCasing = Majorsilence.Forms.CharacterCasing.Upper;
            TB_PID.Font = new Majorsilence.Forms.Drawing.Font("Courier New", 8.25F, Majorsilence.Forms.Drawing.FontStyle.Regular, Majorsilence.Forms.Drawing.GraphicsUnit.Point, 0);
            TB_PID.Location = new System.Drawing.Point(223, 175);
            TB_PID.MaxLength = 8;
            TB_PID.Name = "TB_PID";
            TB_PID.Size = new System.Drawing.Size(68, 20);
            TB_PID.TabIndex = 5;
            TB_PID.Text = "00000000";
            TB_PID.TextAlign = Majorsilence.Forms.HorizontalAlignment.Center;
            // 
            // TB_Nickname
            // 
            TB_Nickname.DisplayContext = EntityContext.Gen3;
            TB_Nickname.Location = new System.Drawing.Point(223, 117);
            TB_Nickname.MaxLength = 10;
            TB_Nickname.Name = "TB_Nickname";
            TB_Nickname.Size = new System.Drawing.Size(120, 25);
            TB_Nickname.TabIndex = 6;
            TB_Nickname.Text = "WWWWWWWW";
            // 
            // L_TID
            // 
            L_TID.Location = new System.Drawing.Point(137, 196);
            L_TID.Name = "L_TID";
            L_TID.Size = new System.Drawing.Size(80, 24);
            L_TID.TabIndex = 7;
            L_TID.Text = "TID:";
            L_TID.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // L_SID
            // 
            L_SID.Location = new System.Drawing.Point(137, 220);
            L_SID.Name = "L_SID";
            L_SID.Size = new System.Drawing.Size(80, 24);
            L_SID.TabIndex = 8;
            L_SID.Text = "SID:";
            L_SID.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // L_PID
            // 
            L_PID.Location = new System.Drawing.Point(137, 172);
            L_PID.Name = "L_PID";
            L_PID.Size = new System.Drawing.Size(80, 24);
            L_PID.TabIndex = 9;
            L_PID.Text = "PID:";
            L_PID.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // L_Nickname
            // 
            L_Nickname.Location = new System.Drawing.Point(137, 115);
            L_Nickname.Name = "L_Nickname";
            L_Nickname.Size = new System.Drawing.Size(80, 24);
            L_Nickname.TabIndex = 10;
            L_Nickname.Text = "Nickname:";
            L_Nickname.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // L_Level
            // 
            L_Level.Location = new System.Drawing.Point(137, 145);
            L_Level.Name = "L_Level";
            L_Level.Size = new System.Drawing.Size(80, 24);
            L_Level.TabIndex = 11;
            L_Level.Text = "Level:";
            L_Level.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // NUD_Level
            // 
            NUD_Level.Location = new System.Drawing.Point(223, 146);
            NUD_Level.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            NUD_Level.Name = "NUD_Level";
            NUD_Level.Size = new System.Drawing.Size(40, 25);
            NUD_Level.TabIndex = 12;
            NUD_Level.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // B_Save
            // 
            B_Save.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            B_Save.Location = new System.Drawing.Point(389, 191);
            B_Save.Name = "B_Save";
            B_Save.Size = new System.Drawing.Size(89, 27);
            B_Save.TabIndex = 13;
            B_Save.Text = "Save";
            B_Save.UseVisualStyleBackColor = true;
            B_Save.Click += B_Save_Click;
            // 
            // B_Cancel
            // 
            B_Cancel.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            B_Cancel.Location = new System.Drawing.Point(389, 224);
            B_Cancel.Name = "B_Cancel";
            B_Cancel.Size = new System.Drawing.Size(89, 27);
            B_Cancel.TabIndex = 14;
            B_Cancel.Text = "Cancel";
            B_Cancel.UseVisualStyleBackColor = true;
            B_Cancel.Click += B_Cancel_Click;
            // 
            // TB_TID
            // 
            TB_TID.Location = new System.Drawing.Point(223, 198);
            TB_TID.Mask = "00000";
            TB_TID.Name = "TB_TID";
            TB_TID.Size = new System.Drawing.Size(44, 25);
            TB_TID.TabIndex = 15;
            TB_TID.Text = "00000";
            TB_TID.TextAlign = Majorsilence.Forms.HorizontalAlignment.Center;
            // 
            // TB_SID
            // 
            TB_SID.Location = new System.Drawing.Point(223, 222);
            TB_SID.Mask = "00000";
            TB_SID.Name = "TB_SID";
            TB_SID.Size = new System.Drawing.Size(44, 25);
            TB_SID.TabIndex = 16;
            TB_SID.Text = "00000";
            TB_SID.TextAlign = Majorsilence.Forms.HorizontalAlignment.Center;
            // 
            // CHK_Shiny
            // 
            CHK_Shiny.AutoSize = true;
            CHK_Shiny.Enabled = false;
            CHK_Shiny.Location = new System.Drawing.Point(297, 175);
            CHK_Shiny.Name = "CHK_Shiny";
            CHK_Shiny.Size = new System.Drawing.Size(57, 21);
            CHK_Shiny.TabIndex = 17;
            CHK_Shiny.Text = "Shiny";
            CHK_Shiny.UseVisualStyleBackColor = true;
            // 
            // B_Clear
            // 
            B_Clear.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Right;
            B_Clear.Location = new System.Drawing.Point(389, 14);
            B_Clear.Name = "B_Clear";
            B_Clear.Size = new System.Drawing.Size(89, 27);
            B_Clear.TabIndex = 18;
            B_Clear.Text = "Clear";
            B_Clear.UseVisualStyleBackColor = true;
            B_Clear.Click += B_Clear_Click;
            // 
            // PB_Sprite
            // 
            PB_Sprite.BorderStyle = Majorsilence.Forms.BorderStyle.FixedSingle;
            PB_Sprite.Location = new System.Drawing.Point(223, 14);
            PB_Sprite.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            PB_Sprite.Name = "PB_Sprite";
            PB_Sprite.Size = new System.Drawing.Size(81, 67);
            PB_Sprite.SizeMode = Majorsilence.Forms.PictureBoxSizeMode.CenterImage;
            PB_Sprite.TabIndex = 32;
            PB_Sprite.TabStop = false;
            // 
            // B_ImportParty
            // 
            B_ImportParty.Anchor = Majorsilence.Forms.AnchorStyles.Right;
            B_ImportParty.Location = new System.Drawing.Point(389, 65);
            B_ImportParty.Name = "B_ImportParty";
            B_ImportParty.Size = new System.Drawing.Size(89, 100);
            B_ImportParty.TabIndex = 33;
            B_ImportParty.Text = "Import All From Party";
            B_ImportParty.UseVisualStyleBackColor = true;
            B_ImportParty.Click += B_ImportParty_Click;
            // 
            // SAV_HallOfFame3
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(490, 263);
            Controls.Add(B_ImportParty);
            Controls.Add(PB_Sprite);
            Controls.Add(B_Clear);
            Controls.Add(CHK_Shiny);
            Controls.Add(TB_SID);
            Controls.Add(TB_TID);
            Controls.Add(B_Cancel);
            Controls.Add(B_Save);
            Controls.Add(NUD_Level);
            Controls.Add(L_Level);
            Controls.Add(L_Nickname);
            Controls.Add(L_PID);
            Controls.Add(L_SID);
            Controls.Add(L_TID);
            Controls.Add(TB_Nickname);
            Controls.Add(TB_PID);
            Controls.Add(NUD_Members);
            Controls.Add(CB_Species);
            Controls.Add(LB_Entries);
            FormBorderStyle = Majorsilence.Forms.FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.Icon;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SAV_HallOfFame3";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "Hall of Fame Viewer";
            ((System.ComponentModel.ISupportInitialize)NUD_Members).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_Level).EndInit();
            ((System.ComponentModel.ISupportInitialize)PB_Sprite).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Majorsilence.Forms.ListBox LB_Entries;
        private Majorsilence.Forms.ComboBox CB_Species;
        private Majorsilence.Forms.NumericUpDown NUD_Members;
        private Majorsilence.Forms.TextBox TB_PID;
        private PKHeX.WinForms.Controls.RenderedString TB_Nickname;
        private Majorsilence.Forms.Label L_TID;
        private Majorsilence.Forms.Label L_SID;
        private Majorsilence.Forms.Label L_PID;
        private Majorsilence.Forms.Label L_Nickname;
        private Majorsilence.Forms.Label L_Level;
        private Majorsilence.Forms.NumericUpDown NUD_Level;
        private Majorsilence.Forms.Button B_Save;
        private Majorsilence.Forms.Button B_Cancel;
        private Majorsilence.Forms.MaskedTextBox TB_TID;
        private Majorsilence.Forms.MaskedTextBox TB_SID;
        private Majorsilence.Forms.CheckBox CHK_Shiny;
        private Majorsilence.Forms.Button B_Clear;
        private Majorsilence.Forms.PictureBox PB_Sprite;
        private Majorsilence.Forms.Button B_ImportParty;
    }
}
