namespace PKHeX.WinForms.Controls
{
    partial class TrainerSID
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
            TB_Five = new Majorsilence.Forms.MaskedTextBox();
            TB_Four = new Majorsilence.Forms.MaskedTextBox();
            SuspendLayout();
            // 
            // TB_Five
            // 
            TB_Five.BorderStyle = Majorsilence.Forms.BorderStyle.FixedSingle;
            TB_Five.Location = new System.Drawing.Point(0, 0);
            TB_Five.Margin = new Majorsilence.Forms.Padding(0);
            TB_Five.Mask = "00000";
            TB_Five.Name = "TB_Five";
            TB_Five.Size = new System.Drawing.Size(40, 25);
            TB_Five.TabIndex = 0;
            TB_Five.Text = "12345";
            TB_Five.TextAlign = Majorsilence.Forms.HorizontalAlignment.Center;
            TB_Five.TextChanged += RaiseValueChanged;
            // 
            // TB_Four
            // 
            TB_Four.BorderStyle = Majorsilence.Forms.BorderStyle.FixedSingle;
            TB_Four.Location = new System.Drawing.Point(0, 0);
            TB_Four.Margin = new Majorsilence.Forms.Padding(0);
            TB_Four.Mask = "0000";
            TB_Four.Name = "TB_Four";
            TB_Four.Size = new System.Drawing.Size(32, 25);
            TB_Four.TabIndex = 1;
            TB_Four.Text = "1234";
            TB_Four.TextAlign = Majorsilence.Forms.HorizontalAlignment.Center;
            TB_Four.TextChanged += RaiseValueChanged;
            // 
            // TrainerSID
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            Controls.Add(TB_Four);
            Controls.Add(TB_Five);
            Margin = new Majorsilence.Forms.Padding(0);
            Name = "TrainerSID";
            Size = new System.Drawing.Size(40, 25);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Majorsilence.Forms.MaskedTextBox TB_Five;
        private Majorsilence.Forms.MaskedTextBox TB_Four;
    }
}
