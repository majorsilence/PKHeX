using PKHeX.WinForms.Controls;

namespace PKHeX.WinForms
{
    partial class TechRecordEditor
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
            B_None = new Majorsilence.Forms.Button();
            B_All = new Majorsilence.Forms.Button();
            HasFlag = new Majorsilence.Forms.DataGridViewCheckBoxColumn();
            Index = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            Type = new Majorsilence.Forms.DataGridViewImageColumn();
            TypeInt = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            MoveName = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            dgv = new DoubleBufferedDataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // B_Save
            // 
            B_Save.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            B_Save.Location = new System.Drawing.Point(126, 401);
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
            B_Cancel.Location = new System.Drawing.Point(14, 401);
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
            B_None.Location = new System.Drawing.Point(126, 368);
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
            B_All.Location = new System.Drawing.Point(14, 368);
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
            dgv.ColumnHeadersBorderStyle = Majorsilence.Forms.DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeightSizeMode = Majorsilence.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Columns.AddRange(new Majorsilence.Forms.DataGridViewColumn[] { HasFlag, Index, Type, TypeInt, MoveName });
            dgv.EditMode = Majorsilence.Forms.DataGridViewEditMode.EditOnEnter;
            dgv.Location = new System.Drawing.Point(3, 1);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = Majorsilence.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgv.ShowEditingIcon = false;
            dgv.Size = new System.Drawing.Size(243, 362);
            dgv.TabIndex = 6;
            dgv.CellClick += ClickCell;
            dgv.ColumnHeaderMouseClick += SortColumn;
            dgv.KeyDown += PressKeyCell;
            // 
            // HasFlag
            // 
            HasFlag.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            HasFlag.Frozen = true;
            HasFlag.HeaderText = "";
            HasFlag.Name = "HasFlag";
            HasFlag.ReadOnly = true;
            HasFlag.Resizable = Majorsilence.Forms.DataGridViewTriState.False;
            HasFlag.SortMode = Majorsilence.Forms.DataGridViewColumnSortMode.Automatic;
            HasFlag.Width = 19;
            // 
            // Index
            // 
            Index.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            Index.HeaderText = "";
            Index.Name = "Index";
            Index.ReadOnly = true;
            Index.Width = 19;
            // 
            // Type
            // 
            Type.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.DisplayedCellsExceptHeader;
            Type.HeaderText = "";
            Type.ImageLayout = Majorsilence.Forms.DataGridViewImageCellLayout.Zoom;
            Type.Name = "Type";
            Type.ReadOnly = true;
            Type.Resizable = Majorsilence.Forms.DataGridViewTriState.False;
            Type.SortMode = Majorsilence.Forms.DataGridViewColumnSortMode.Programmatic;
            Type.Width = 5;
            // 
            // TypeInt
            // 
            TypeInt.HeaderText = "";
            TypeInt.Name = "TypeInt";
            TypeInt.ReadOnly = true;
            TypeInt.Visible = false;
            // 
            // MoveName
            // 
            MoveName.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.Fill;
            MoveName.HeaderText = "";
            MoveName.Name = "MoveName";
            MoveName.ReadOnly = true;
            // 
            // TechRecordEditor
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(248, 441);
            Controls.Add(dgv);
            Controls.Add(B_None);
            Controls.Add(B_All);
            Controls.Add(B_Cancel);
            Controls.Add(B_Save);
            Icon = Properties.Resources.Icon;
            Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(264, 480);
            Name = "TechRecordEditor";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "TR Relearn Editor";
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Majorsilence.Forms.Button B_Save;
        private Majorsilence.Forms.Button B_Cancel;
        private Majorsilence.Forms.Button B_None;
        private Majorsilence.Forms.Button B_All;
        private Majorsilence.Forms.DataGridViewCheckBoxColumn HasFlag;
        private DoubleBufferedDataGridView dgv;
        private Majorsilence.Forms.DataGridViewTextBoxColumn Index;
        private Majorsilence.Forms.DataGridViewImageColumn Type;
        private Majorsilence.Forms.DataGridViewTextBoxColumn TypeInt;
        private Majorsilence.Forms.DataGridViewTextBoxColumn MoveName;
    }
}
