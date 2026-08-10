namespace PKHeX.WinForms.Controls
{
    partial class CatchRate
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            FLP_CatchRate = new Majorsilence.Forms.FlowLayoutPanel();
            NUD_CatchRate = new Majorsilence.Forms.NumericUpDown();
            B_Clear = new Majorsilence.Forms.Button();
            B_Reset = new Majorsilence.Forms.Button();
            FLP_CatchRate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUD_CatchRate).BeginInit();
            SuspendLayout();
            // 
            // FLP_CatchRate
            // 
            FLP_CatchRate.AutoSize = true;
            FLP_CatchRate.Controls.Add(NUD_CatchRate);
            FLP_CatchRate.Controls.Add(B_Clear);
            FLP_CatchRate.Controls.Add(B_Reset);
            FLP_CatchRate.Dock = Majorsilence.Forms.DockStyle.Fill;
            FLP_CatchRate.Location = new System.Drawing.Point(0, 0);
            FLP_CatchRate.Margin = new Majorsilence.Forms.Padding(0);
            FLP_CatchRate.Name = "FLP_CatchRate";
            FLP_CatchRate.Size = new System.Drawing.Size(168, 25);
            FLP_CatchRate.TabIndex = 1;
            // 
            // NUD_CatchRate
            // 
            NUD_CatchRate.Location = new System.Drawing.Point(0, 0);
            NUD_CatchRate.Margin = new Majorsilence.Forms.Padding(0);
            NUD_CatchRate.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            NUD_CatchRate.Name = "NUD_CatchRate";
            NUD_CatchRate.Size = new System.Drawing.Size(40, 25);
            NUD_CatchRate.TabIndex = 0;
            NUD_CatchRate.Value = new decimal(new int[] { 255, 0, 0, 0 });
            NUD_CatchRate.ValueChanged += ChangeValue;
            // 
            // B_Clear
            // 
            B_Clear.Location = new System.Drawing.Point(40, 0);
            B_Clear.Margin = new Majorsilence.Forms.Padding(0);
            B_Clear.Name = "B_Clear";
            B_Clear.Size = new System.Drawing.Size(64, 24);
            B_Clear.TabIndex = 1;
            B_Clear.Text = "Clear";
            B_Clear.UseVisualStyleBackColor = true;
            B_Clear.Click += Clear;
            // 
            // B_Reset
            // 
            B_Reset.Location = new System.Drawing.Point(104, 0);
            B_Reset.Margin = new Majorsilence.Forms.Padding(0);
            B_Reset.Name = "B_Reset";
            B_Reset.Size = new System.Drawing.Size(64, 24);
            B_Reset.TabIndex = 2;
            B_Reset.Text = "Reset";
            B_Reset.UseVisualStyleBackColor = true;
            B_Reset.Click += Reset;
            // 
            // CatchRate
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            AutoSize = true;
            AutoSizeMode = Majorsilence.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(FLP_CatchRate);
            Name = "CatchRate";
            Size = new System.Drawing.Size(168, 25);
            FLP_CatchRate.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)NUD_CatchRate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Majorsilence.Forms.FlowLayoutPanel FLP_CatchRate;
        private Majorsilence.Forms.NumericUpDown NUD_CatchRate;
        private Majorsilence.Forms.Button B_Clear;
        private Majorsilence.Forms.Button B_Reset;
    }
}
