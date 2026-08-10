using PKHeX.WinForms.Controls;

namespace PKHeX.WinForms
{
    partial class SAV_Geonet4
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
            B_SetAllLocations = new Majorsilence.Forms.Button();
            B_SetAllLegalLocations = new Majorsilence.Forms.Button();
            B_ClearLocations = new Majorsilence.Forms.Button();
            CHK_GlobalFlag = new Majorsilence.Forms.CheckBox();
            Item_CountryIndex = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            Item_Country = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            Item_RegionIndex = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            Item_Region = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            DGV_Geonet = new DoubleBufferedDataGridView();
            Item_Point = new Majorsilence.Forms.DataGridViewComboBoxColumn();
            ((System.ComponentModel.ISupportInitialize)DGV_Geonet).BeginInit();
            SuspendLayout();
            // 
            // B_Save
            // 
            B_Save.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            B_Save.Location = new System.Drawing.Point(435, 381);
            B_Save.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_Save.Name = "B_Save";
            B_Save.Size = new System.Drawing.Size(88, 27);
            B_Save.TabIndex = 6;
            B_Save.Text = "Save";
            B_Save.UseVisualStyleBackColor = true;
            B_Save.Click += B_Save_Click;
            // 
            // B_Cancel
            // 
            B_Cancel.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right;
            B_Cancel.Location = new System.Drawing.Point(341, 381);
            B_Cancel.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_Cancel.Name = "B_Cancel";
            B_Cancel.Size = new System.Drawing.Size(88, 27);
            B_Cancel.TabIndex = 5;
            B_Cancel.Text = "Cancel";
            B_Cancel.UseVisualStyleBackColor = true;
            B_Cancel.Click += B_Cancel_Click;
            // 
            // B_SetAllLocations
            // 
            B_SetAllLocations.Location = new System.Drawing.Point(13, 12);
            B_SetAllLocations.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_SetAllLocations.Name = "B_SetAllLocations";
            B_SetAllLocations.Size = new System.Drawing.Size(160, 27);
            B_SetAllLocations.TabIndex = 0;
            B_SetAllLocations.Text = "Set All Locations";
            B_SetAllLocations.UseVisualStyleBackColor = true;
            B_SetAllLocations.Click += B_SetAllLocations_Click;
            // 
            // B_SetAllLegalLocations
            // 
            B_SetAllLegalLocations.Location = new System.Drawing.Point(185, 12);
            B_SetAllLegalLocations.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_SetAllLegalLocations.Name = "B_SetAllLegalLocations";
            B_SetAllLegalLocations.Size = new System.Drawing.Size(160, 27);
            B_SetAllLegalLocations.TabIndex = 1;
            B_SetAllLegalLocations.Text = "Set All Legal Locations";
            B_SetAllLegalLocations.UseVisualStyleBackColor = true;
            B_SetAllLegalLocations.Click += B_SetAllLegalLocations_Click;
            // 
            // B_ClearLocations
            // 
            B_ClearLocations.Location = new System.Drawing.Point(357, 12);
            B_ClearLocations.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            B_ClearLocations.Name = "B_ClearLocations";
            B_ClearLocations.Size = new System.Drawing.Size(160, 27);
            B_ClearLocations.TabIndex = 2;
            B_ClearLocations.Text = "Clear Locations";
            B_ClearLocations.UseVisualStyleBackColor = true;
            B_ClearLocations.Click += B_ClearLocations_Click;
            // 
            // CHK_GlobalFlag
            // 
            CHK_GlobalFlag.Anchor = Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left;
            CHK_GlobalFlag.AutoSize = true;
            CHK_GlobalFlag.Location = new System.Drawing.Point(13, 355);
            CHK_GlobalFlag.Margin = new Majorsilence.Forms.Padding(4, 3, 4, 3);
            CHK_GlobalFlag.Name = "CHK_GlobalFlag";
            CHK_GlobalFlag.Size = new System.Drawing.Size(131, 19);
            CHK_GlobalFlag.TabIndex = 4;
            CHK_GlobalFlag.Text = "Whole Globe Visible";
            CHK_GlobalFlag.UseVisualStyleBackColor = true;
            // 
            // DGV_Geonet
            // 
            DGV_Geonet.AllowUserToAddRows = false;
            DGV_Geonet.AllowUserToDeleteRows = false;
            DGV_Geonet.AllowUserToResizeColumns = false;
            DGV_Geonet.AllowUserToResizeRows = false;
            DGV_Geonet.Anchor = Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right;
            DGV_Geonet.CellBorderStyle = Majorsilence.Forms.DataGridViewCellBorderStyle.None;
            DGV_Geonet.ColumnHeadersBorderStyle = Majorsilence.Forms.DataGridViewHeaderBorderStyle.Single;
            DGV_Geonet.ColumnHeadersHeightSizeMode = Majorsilence.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_Geonet.Columns.AddRange(new Majorsilence.Forms.DataGridViewColumn[] { Item_CountryIndex, Item_Country, Item_RegionIndex, Item_Region, Item_Point });
            DGV_Geonet.EditMode = Majorsilence.Forms.DataGridViewEditMode.EditOnEnter;
            DGV_Geonet.Location = new System.Drawing.Point(13, 45);
            DGV_Geonet.MultiSelect = false;
            DGV_Geonet.Name = "DGV_Geonet";
            DGV_Geonet.RowHeadersVisible = false;
            DGV_Geonet.SelectionMode = Majorsilence.Forms.DataGridViewSelectionMode.CellSelect;
            DGV_Geonet.Size = new System.Drawing.Size(505, 304);
            DGV_Geonet.StandardTab = true;
            DGV_Geonet.TabIndex = 3;
            // 
            // Item_CountryIndex
            // 
            Item_CountryIndex.HeaderText = "CountryIndex";
            Item_CountryIndex.Name = "Item_CountryIndex";
            Item_CountryIndex.ReadOnly = true;
            Item_CountryIndex.SortMode = Majorsilence.Forms.DataGridViewColumnSortMode.NotSortable;
            Item_CountryIndex.Visible = false;
            // 
            // Item_Country
            // 
            Item_Country.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.Fill;
            Item_Country.FillWeight = 150F;
            Item_Country.HeaderText = "Country";
            Item_Country.MinimumWidth = 50;
            Item_Country.Name = "Item_Country";
            Item_Country.ReadOnly = true;
            Item_Country.SortMode = Majorsilence.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Item_RegionIndex
            // 
            Item_RegionIndex.HeaderText = "RegionIndex";
            Item_RegionIndex.Name = "Item_RegionIndex";
            Item_RegionIndex.ReadOnly = true;
            Item_RegionIndex.SortMode = Majorsilence.Forms.DataGridViewColumnSortMode.NotSortable;
            Item_RegionIndex.Visible = false;
            // 
            // Item_Region
            // 
            Item_Region.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.Fill;
            Item_Region.FillWeight = 150F;
            Item_Region.HeaderText = "Region";
            Item_Region.MinimumWidth = 50;
            Item_Region.Name = "Item_Region";
            Item_Region.ReadOnly = true;
            Item_Region.SortMode = Majorsilence.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Item_Point
            // 
            Item_Point.DisplayStyle = Majorsilence.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            Item_Point.FillWeight = 50F;
            Item_Point.FlatStyle = Majorsilence.Forms.FlatStyle.Flat;
            Item_Point.HeaderText = "Point";
            Item_Point.MinimumWidth = 50;
            Item_Point.Name = "Item_Point";
            Item_Point.Resizable = Majorsilence.Forms.DataGridViewTriState.True;
            Item_Point.Width = 50;
            // 
            // SAV_Geonet4
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(530, 417);
            Controls.Add(DGV_Geonet);
            Controls.Add(CHK_GlobalFlag);
            Controls.Add(B_ClearLocations);
            Controls.Add(B_SetAllLegalLocations);
            Controls.Add(B_SetAllLocations);
            Controls.Add(B_Cancel);
            Controls.Add(B_Save);
            Icon = Properties.Resources.Icon;
            Margin = new Majorsilence.Forms.Padding(2);
            MaximizeBox = false;
            Name = "SAV_Geonet4";
            StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            Text = "Geonet Editor";
            ((System.ComponentModel.ISupportInitialize)DGV_Geonet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Majorsilence.Forms.Button B_Save;
        private Majorsilence.Forms.Button B_Cancel;
        private Majorsilence.Forms.Button B_SetAllLocations;
        private Majorsilence.Forms.Button B_SetAllLegalLocations;
        private Majorsilence.Forms.Button B_ClearLocations;
        private Majorsilence.Forms.CheckBox CHK_GlobalFlag;
        private DoubleBufferedDataGridView DGV_Geonet;
        private Majorsilence.Forms.DataGridViewTextBoxColumn Item_Country;
        private Majorsilence.Forms.DataGridViewTextBoxColumn Item_Region;
        private Majorsilence.Forms.DataGridViewComboBoxColumn Item_Point;
        private Majorsilence.Forms.DataGridViewTextBoxColumn Item_CountryIndex;
        private Majorsilence.Forms.DataGridViewTextBoxColumn Item_RegionIndex;
    }
}
