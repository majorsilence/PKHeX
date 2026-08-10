namespace PKHeX.WinForms
{
    partial class SAV_RTC3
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
            B_Save = new Majorsilence.Forms.Button();
            B_Cancel = new Majorsilence.Forms.Button();
            B_Reset = new Majorsilence.Forms.Button();
            GB_Passed = new Majorsilence.Forms.GroupBox();
            L_ESecond = new Majorsilence.Forms.Label();
            L_EMinute = new Majorsilence.Forms.Label();
            L_EHour = new Majorsilence.Forms.Label();
            L_EDay = new Majorsilence.Forms.Label();
            NUD_ESecond = new Majorsilence.Forms.NumericUpDown();
            NUD_EMinute = new Majorsilence.Forms.NumericUpDown();
            NUD_EHour = new Majorsilence.Forms.NumericUpDown();
            NUD_EDay = new Majorsilence.Forms.NumericUpDown();
            GB_Initial = new Majorsilence.Forms.GroupBox();
            L_ISecond = new Majorsilence.Forms.Label();
            L_IMinute = new Majorsilence.Forms.Label();
            L_IHour = new Majorsilence.Forms.Label();
            L_IDay = new Majorsilence.Forms.Label();
            NUD_ISecond = new Majorsilence.Forms.NumericUpDown();
            NUD_IMinute = new Majorsilence.Forms.NumericUpDown();
            NUD_IHour = new Majorsilence.Forms.NumericUpDown();
            NUD_IDay = new Majorsilence.Forms.NumericUpDown();
            B_BerryFix = new Majorsilence.Forms.Button();
            GB_Passed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUD_ESecond).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_EMinute).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_EHour).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_EDay).BeginInit();
            GB_Initial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUD_ISecond).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_IMinute).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_IHour).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_IDay).BeginInit();
            SuspendLayout();
            // 
            // B_Save
            // 
            B_Save.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            B_Save.Location = new System.Drawing.Point(286, 174);
            B_Save.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_Save.Name = "B_Save";
            B_Save.Size = new System.Drawing.Size(88, 27);
            B_Save.TabIndex = 73;
            B_Save.Text = "Save";
            B_Save.UseVisualStyleBackColor = true;
            B_Save.Click += B_Save_Click;
            // 
            // B_Cancel
            // 
            B_Cancel.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            B_Cancel.Location = new System.Drawing.Point(286, 207);
            B_Cancel.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_Cancel.Name = "B_Cancel";
            B_Cancel.Size = new System.Drawing.Size(88, 27);
            B_Cancel.TabIndex = 72;
            B_Cancel.Text = "Cancel";
            B_Cancel.UseVisualStyleBackColor = true;
            B_Cancel.Click += B_Cancel_Click;
            // 
            // B_Reset
            // 
            B_Reset.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            B_Reset.Location = new System.Drawing.Point(14, 174);
            B_Reset.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_Reset.Name = "B_Reset";
            B_Reset.Size = new System.Drawing.Size(128, 60);
            B_Reset.TabIndex = 77;
            B_Reset.Text = "Reset RTC";
            B_Reset.UseVisualStyleBackColor = true;
            B_Reset.Click += B_Reset_Click;
            // 
            // GB_Passed
            // 
            GB_Passed.Controls.Add(L_ESecond);
            GB_Passed.Controls.Add(L_EMinute);
            GB_Passed.Controls.Add(L_EHour);
            GB_Passed.Controls.Add(L_EDay);
            GB_Passed.Controls.Add(NUD_ESecond);
            GB_Passed.Controls.Add(NUD_EMinute);
            GB_Passed.Controls.Add(NUD_EHour);
            GB_Passed.Controls.Add(NUD_EDay);
            GB_Passed.Location = new System.Drawing.Point(197, 14);
            GB_Passed.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            GB_Passed.Name = "GB_Passed";
            GB_Passed.Padding = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            GB_Passed.Size = new System.Drawing.Size(176, 142);
            GB_Passed.TabIndex = 75;
            GB_Passed.TabStop = false;
            GB_Passed.Text = "Time Elapsed";
            // 
            // L_ESecond
            // 
            L_ESecond.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            L_ESecond.AutoSize = true;
            L_ESecond.Location = new System.Drawing.Point(88, 115);
            L_ESecond.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_ESecond.Name = "L_ESecond";
            L_ESecond.Size = new System.Drawing.Size(57, 17);
            L_ESecond.TabIndex = 20;
            L_ESecond.Text = "Seconds";
            L_ESecond.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // L_EMinute
            // 
            L_EMinute.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            L_EMinute.AutoSize = true;
            L_EMinute.Location = new System.Drawing.Point(88, 85);
            L_EMinute.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_EMinute.Name = "L_EMinute";
            L_EMinute.Size = new System.Drawing.Size(54, 17);
            L_EMinute.TabIndex = 19;
            L_EMinute.Text = "Minutes";
            L_EMinute.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // L_EHour
            // 
            L_EHour.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            L_EHour.AutoSize = true;
            L_EHour.Location = new System.Drawing.Point(88, 55);
            L_EHour.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_EHour.Name = "L_EHour";
            L_EHour.Size = new System.Drawing.Size(43, 17);
            L_EHour.TabIndex = 18;
            L_EHour.Text = "Hours";
            L_EHour.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // L_EDay
            // 
            L_EDay.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            L_EDay.AutoSize = true;
            L_EDay.Location = new System.Drawing.Point(88, 25);
            L_EDay.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_EDay.Name = "L_EDay";
            L_EDay.Size = new System.Drawing.Size(36, 17);
            L_EDay.TabIndex = 14;
            L_EDay.Text = "Days";
            L_EDay.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // NUD_ESecond
            // 
            NUD_ESecond.Location = new System.Drawing.Point(7, 112);
            NUD_ESecond.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            NUD_ESecond.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            NUD_ESecond.Name = "NUD_ESecond";
            NUD_ESecond.Size = new System.Drawing.Size(77, 25);
            NUD_ESecond.TabIndex = 17;
            NUD_ESecond.TextAlign = Majorsilence.Forms.HorizontalAlignment.Right;
            // 
            // NUD_EMinute
            // 
            NUD_EMinute.Location = new System.Drawing.Point(7, 82);
            NUD_EMinute.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            NUD_EMinute.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            NUD_EMinute.Name = "NUD_EMinute";
            NUD_EMinute.Size = new System.Drawing.Size(77, 25);
            NUD_EMinute.TabIndex = 16;
            NUD_EMinute.TextAlign = Majorsilence.Forms.HorizontalAlignment.Right;
            // 
            // NUD_EHour
            // 
            NUD_EHour.Location = new System.Drawing.Point(7, 52);
            NUD_EHour.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            NUD_EHour.Maximum = new decimal(new int[] { 23, 0, 0, 0 });
            NUD_EHour.Name = "NUD_EHour";
            NUD_EHour.Size = new System.Drawing.Size(77, 25);
            NUD_EHour.TabIndex = 15;
            NUD_EHour.TextAlign = Majorsilence.Forms.HorizontalAlignment.Right;
            // 
            // NUD_EDay
            // 
            NUD_EDay.Location = new System.Drawing.Point(7, 22);
            NUD_EDay.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            NUD_EDay.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            NUD_EDay.Name = "NUD_EDay";
            NUD_EDay.Size = new System.Drawing.Size(77, 25);
            NUD_EDay.TabIndex = 14;
            NUD_EDay.TextAlign = Majorsilence.Forms.HorizontalAlignment.Right;
            // 
            // GB_Initial
            // 
            GB_Initial.Controls.Add(L_ISecond);
            GB_Initial.Controls.Add(L_IMinute);
            GB_Initial.Controls.Add(L_IHour);
            GB_Initial.Controls.Add(L_IDay);
            GB_Initial.Controls.Add(NUD_ISecond);
            GB_Initial.Controls.Add(NUD_IMinute);
            GB_Initial.Controls.Add(NUD_IHour);
            GB_Initial.Controls.Add(NUD_IDay);
            GB_Initial.Location = new System.Drawing.Point(14, 14);
            GB_Initial.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            GB_Initial.Name = "GB_Initial";
            GB_Initial.Padding = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            GB_Initial.Size = new System.Drawing.Size(176, 142);
            GB_Initial.TabIndex = 74;
            GB_Initial.TabStop = false;
            GB_Initial.Text = "Initial Time";
            // 
            // L_ISecond
            // 
            L_ISecond.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            L_ISecond.AutoSize = true;
            L_ISecond.Location = new System.Drawing.Point(88, 115);
            L_ISecond.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_ISecond.Name = "L_ISecond";
            L_ISecond.Size = new System.Drawing.Size(57, 17);
            L_ISecond.TabIndex = 20;
            L_ISecond.Text = "Seconds";
            L_ISecond.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // L_IMinute
            // 
            L_IMinute.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            L_IMinute.AutoSize = true;
            L_IMinute.Location = new System.Drawing.Point(88, 85);
            L_IMinute.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_IMinute.Name = "L_IMinute";
            L_IMinute.Size = new System.Drawing.Size(54, 17);
            L_IMinute.TabIndex = 19;
            L_IMinute.Text = "Minutes";
            L_IMinute.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // L_IHour
            // 
            L_IHour.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            L_IHour.AutoSize = true;
            L_IHour.Location = new System.Drawing.Point(88, 55);
            L_IHour.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_IHour.Name = "L_IHour";
            L_IHour.Size = new System.Drawing.Size(43, 17);
            L_IHour.TabIndex = 18;
            L_IHour.Text = "Hours";
            L_IHour.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // L_IDay
            // 
            L_IDay.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            L_IDay.AutoSize = true;
            L_IDay.Location = new System.Drawing.Point(88, 25);
            L_IDay.Margin = new Majorsilence.Forms.Padding(4, 0, 4, 0);
            L_IDay.Name = "L_IDay";
            L_IDay.Size = new System.Drawing.Size(36, 17);
            L_IDay.TabIndex = 14;
            L_IDay.Text = "Days";
            L_IDay.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // NUD_ISecond
            // 
            NUD_ISecond.Location = new System.Drawing.Point(8, 112);
            NUD_ISecond.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            NUD_ISecond.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            NUD_ISecond.Name = "NUD_ISecond";
            NUD_ISecond.Size = new System.Drawing.Size(77, 25);
            NUD_ISecond.TabIndex = 17;
            NUD_ISecond.TextAlign = Majorsilence.Forms.HorizontalAlignment.Right;
            // 
            // NUD_IMinute
            // 
            NUD_IMinute.Location = new System.Drawing.Point(8, 82);
            NUD_IMinute.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            NUD_IMinute.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            NUD_IMinute.Name = "NUD_IMinute";
            NUD_IMinute.Size = new System.Drawing.Size(77, 25);
            NUD_IMinute.TabIndex = 16;
            NUD_IMinute.TextAlign = Majorsilence.Forms.HorizontalAlignment.Right;
            // 
            // NUD_IHour
            // 
            NUD_IHour.Location = new System.Drawing.Point(8, 52);
            NUD_IHour.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            NUD_IHour.Maximum = new decimal(new int[] { 23, 0, 0, 0 });
            NUD_IHour.Name = "NUD_IHour";
            NUD_IHour.Size = new System.Drawing.Size(77, 25);
            NUD_IHour.TabIndex = 15;
            NUD_IHour.TextAlign = Majorsilence.Forms.HorizontalAlignment.Right;
            // 
            // NUD_IDay
            // 
            NUD_IDay.Location = new System.Drawing.Point(8, 22);
            NUD_IDay.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            NUD_IDay.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            NUD_IDay.Name = "NUD_IDay";
            NUD_IDay.Size = new System.Drawing.Size(77, 25);
            NUD_IDay.TabIndex = 14;
            NUD_IDay.TextAlign = Majorsilence.Forms.HorizontalAlignment.Right;
            // 
            // B_BerryFix
            // 
            B_BerryFix.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            B_BerryFix.Location = new System.Drawing.Point(151, 174);
            B_BerryFix.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_BerryFix.Name = "B_BerryFix";
            B_BerryFix.Size = new System.Drawing.Size(128, 60);
            B_BerryFix.TabIndex = 78;
            B_BerryFix.Text = "Berry Fix";
            B_BerryFix.UseVisualStyleBackColor = true;
            B_BerryFix.Click += B_BerryFix_Click;
            // 
            // SAV_RTC3
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(384, 249);
            Controls.Add(B_BerryFix);
            Controls.Add(B_Reset);
            Controls.Add(GB_Passed);
            Controls.Add(GB_Initial);
            Controls.Add(B_Save);
            Controls.Add(B_Cancel);
            FormBorderStyle = Majorsilence.Forms.FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.Icon;
            Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(231, 167);
            Name = "SAV_RTC3";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "Real Time Clock Editor";
            GB_Passed.ResumeLayout(false);
            GB_Passed.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUD_ESecond).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_EMinute).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_EHour).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_EDay).EndInit();
            GB_Initial.ResumeLayout(false);
            GB_Initial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUD_ISecond).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_IMinute).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_IHour).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_IDay).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Majorsilence.Forms.Button B_Save;
        private Majorsilence.Forms.Button B_Cancel;
        private Majorsilence.Forms.Button B_Reset;
        private Majorsilence.Forms.GroupBox GB_Passed;
        private Majorsilence.Forms.Label L_ESecond;
        private Majorsilence.Forms.Label L_EMinute;
        private Majorsilence.Forms.Label L_EHour;
        private Majorsilence.Forms.Label L_EDay;
        private Majorsilence.Forms.NumericUpDown NUD_ESecond;
        private Majorsilence.Forms.NumericUpDown NUD_EMinute;
        private Majorsilence.Forms.NumericUpDown NUD_EHour;
        private Majorsilence.Forms.NumericUpDown NUD_EDay;
        private Majorsilence.Forms.GroupBox GB_Initial;
        private Majorsilence.Forms.Label L_ISecond;
        private Majorsilence.Forms.Label L_IMinute;
        private Majorsilence.Forms.NumericUpDown NUD_ISecond;
        private Majorsilence.Forms.NumericUpDown NUD_IMinute;
        private Majorsilence.Forms.NumericUpDown NUD_IHour;
        private Majorsilence.Forms.NumericUpDown NUD_IDay;
        private Majorsilence.Forms.Label L_IDay;
        private Majorsilence.Forms.Label L_IHour;
        private Majorsilence.Forms.Button B_BerryFix;
    }
}
