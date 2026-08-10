using PKHeX.WinForms.Controls;

namespace PKHeX.WinForms
{
    partial class MoveShopEditor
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
            B_Save = new Majorsilence.Forms.Button();
            B_Cancel = new Majorsilence.Forms.Button();
            B_None = new Majorsilence.Forms.Button();
            B_All = new Majorsilence.Forms.Button();
            tipName = new Majorsilence.Forms.ToolTip(components);
            dgv = new DoubleBufferedDataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // B_Save
            // 
            B_Save.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            B_Save.Location = new System.Drawing.Point(350, 346);
            B_Save.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_Save.Name = "B_Save";
            B_Save.Size = new System.Drawing.Size(105, 27);
            B_Save.TabIndex = 1;
            B_Save.Text = "Save";
            B_Save.UseVisualStyleBackColor = true;
            B_Save.Click += B_Save_Click;
            // 
            // B_Cancel
            // 
            B_Cancel.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            B_Cancel.Location = new System.Drawing.Point(238, 346);
            B_Cancel.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_Cancel.Name = "B_Cancel";
            B_Cancel.Size = new System.Drawing.Size(105, 27);
            B_Cancel.TabIndex = 2;
            B_Cancel.Text = "Cancel";
            B_Cancel.UseVisualStyleBackColor = true;
            B_Cancel.Click += B_Cancel_Click;
            // 
            // B_None
            // 
            B_None.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            B_None.Location = new System.Drawing.Point(126, 346);
            B_None.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_None.Name = "B_None";
            B_None.Size = new System.Drawing.Size(105, 27);
            B_None.TabIndex = 5;
            B_None.Text = "Remove All";
            B_None.UseVisualStyleBackColor = true;
            B_None.Click += B_None_Click;
            // 
            // B_All
            // 
            B_All.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            B_All.Location = new System.Drawing.Point(14, 346);
            B_All.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_All.Name = "B_All";
            B_All.Size = new System.Drawing.Size(105, 27);
            B_All.TabIndex = 4;
            B_All.Text = "Give All";
            B_All.UseVisualStyleBackColor = true;
            B_All.Click += B_All_Click;
            // 
            // dgv
            // 
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.AllowUserToResizeRows = false;
            dgv.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            dgv.BackgroundColor = Majorsilence.Forms.SystemColors.ControlLightLight;
            dgv.ColumnHeadersBorderStyle = Majorsilence.Forms.DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeightSizeMode = Majorsilence.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.EditMode = Majorsilence.Forms.DataGridViewEditMode.EditOnEnter;
            dgv.Location = new System.Drawing.Point(14, 14);
            dgv.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = Majorsilence.Forms.DataGridViewSelectionMode.CellSelect;
            dgv.ShowEditingIcon = false;
            dgv.Size = new System.Drawing.Size(441, 325);
            dgv.TabIndex = 12;
            dgv.ColumnHeaderMouseClick += ColumnHeaderMouseClick;
            // 
            // MoveShopEditor
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(469, 387);
            Controls.Add(dgv);
            Controls.Add(B_None);
            Controls.Add(B_All);
            Controls.Add(B_Cancel);
            Controls.Add(B_Save);
            Icon = Properties.Resources.Icon;
            Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MoveShopEditor";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "Move Shop Editor";
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Majorsilence.Forms.Button B_Save;
        private Majorsilence.Forms.Button B_Cancel;
        private Majorsilence.Forms.Button B_None;
        private Majorsilence.Forms.Button B_All;
        private Majorsilence.Forms.ToolTip tipName;
        private DoubleBufferedDataGridView dgv;
    }
}
