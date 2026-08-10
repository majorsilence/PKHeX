namespace PKHeX.WinForms.Controls
{
    partial class ExperienceBar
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
            components = new System.ComponentModel.Container();
            PAN_ExpPercent = new Majorsilence.Forms.Panel();
            TT_Exp = new Majorsilence.Forms.ToolTip(components);
            SuspendLayout();
            // 
            // PAN_ExpPercent
            // 
            PAN_ExpPercent.BackColor = System.Drawing.Color.DeepSkyBlue;
            PAN_ExpPercent.Cursor = Majorsilence.Forms.Cursors.SizeWE;
            PAN_ExpPercent.Dock = Majorsilence.Forms.DockStyle.Left;
            PAN_ExpPercent.Location = new System.Drawing.Point(0, 0);
            PAN_ExpPercent.Margin = new Majorsilence.Forms.Padding(0);
            PAN_ExpPercent.Name = "PAN_ExpPercent";
            PAN_ExpPercent.Size = new System.Drawing.Size(40, 12);
            PAN_ExpPercent.TabIndex = 0;
            PAN_ExpPercent.MouseDown += HandleMouseDown;
            PAN_ExpPercent.MouseEnter += HandleMouseEnter;
            PAN_ExpPercent.MouseLeave += HandleMouseLeave;
            PAN_ExpPercent.MouseMove += HandleMouseMove;
            PAN_ExpPercent.MouseUp += HandleMouseUp;
            //
            // TT_Exp
            //
            TT_Exp.AutoPopDelay = 30000;
            TT_Exp.InitialDelay = 0;
            TT_Exp.ReshowDelay = 0;
            TT_Exp.ShowAlways = true;
            TT_Exp.UseAnimation = false;
            // 
            // ExperienceBar
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Font;
            BackColor = Majorsilence.Forms.SystemColors.ControlLight;
            Controls.Add(PAN_ExpPercent);
            Cursor = Majorsilence.Forms.Cursors.SizeWE;
            Margin = new Majorsilence.Forms.Padding(0);
            Name = "ExperienceBar";
            Size = new System.Drawing.Size(100, 12);
            MouseCaptureChanged += HandleMouseCaptureChanged;
            MouseDown += HandleMouseDown;
            MouseEnter += HandleMouseEnter;
            MouseLeave += HandleMouseLeave;
            MouseMove += HandleMouseMove;
            MouseUp += HandleMouseUp;
            MouseWheel += OnScroll;
            ResumeLayout(false);
        }

        #endregion

        private Majorsilence.Forms.Panel PAN_ExpPercent;
        private Majorsilence.Forms.ToolTip TT_Exp;
    }
}
