namespace PKHeX.WinForms
{
    partial class StatusBrowser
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
            flp = new Majorsilence.Forms.FlowLayoutPanel();
            SuspendLayout();
            // 
            // flp
            // 
            flp.AutoSize = true;
            flp.Dock = Majorsilence.Forms.DockStyle.Fill;
            flp.Location = new System.Drawing.Point(0, 0);
            flp.Name = "flp";
            flp.Size = new System.Drawing.Size(127, 88);
            flp.TabIndex = 0;
            // 
            // StatusBrowser
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            AutoSize = true;
            AutoSizeMode = Majorsilence.Forms.AutoSizeMode.GrowAndShrink;
            ClientSize = new System.Drawing.Size(127, 88);
            Controls.Add(flp);
            FormBorderStyle = Majorsilence.Forms.FormBorderStyle.FixedToolWindow;
            Name = "StatusBrowser";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "Status Browser";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Majorsilence.Forms.FlowLayoutPanel flp;
    }
}
