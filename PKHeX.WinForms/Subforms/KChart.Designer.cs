namespace PKHeX.WinForms
{
    partial class KChart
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
            if (disposing && (components is not null))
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
            DGV = new PKHeX.WinForms.Controls.DoubleBufferedDataGridView();
            d_Index = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            Sprite = new Majorsilence.Forms.DataGridViewImageColumn();
            SpecName = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            New = new Majorsilence.Forms.DataGridViewCheckBoxColumn();
            BST = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            CatchRate = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            Type1 = new Majorsilence.Forms.DataGridViewImageColumn();
            Type2 = new Majorsilence.Forms.DataGridViewImageColumn();
            HP = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            ATK = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            DEF = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            SPA = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            SPD = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            SPE = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            Ability0 = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            Ability1 = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            AbilityH = new Majorsilence.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(DGV)).BeginInit();
            SuspendLayout();
            // 
            // DGV
            // 
            DGV.AllowUserToAddRows = false;
            DGV.AllowUserToDeleteRows = false;
            DGV.AllowUserToResizeColumns = false;
            DGV.AllowUserToResizeRows = false;
            DGV.ColumnHeadersHeightSizeMode = Majorsilence.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV.Columns.AddRange(new Majorsilence.Forms.DataGridViewColumn[] {
            d_Index,
            Sprite,
            SpecName,
            New,
            BST,
            CatchRate,
            Type1,
            Type2,
            HP,
            ATK,
            DEF,
            SPA,
            SPD,
            SPE,
            Ability0,
            Ability1,
            AbilityH});
            DGV.Dock = Majorsilence.Forms.DockStyle.Fill;
            DGV.Location = new System.Drawing.Point(0, 0);
            DGV.Name = "DGV";
            DGV.Size = new System.Drawing.Size(1077, 615);
            DGV.TabIndex = 33;
            // 
            // d_Index
            // 
            d_Index.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            d_Index.HeaderText = "Dex#";
            d_Index.Name = "d_Index";
            d_Index.ReadOnly = true;
            d_Index.Width = 58;
            // 
            // Sprite
            // 
            Sprite.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            Sprite.HeaderText = "Sprite";
            Sprite.Name = "Sprite";
            Sprite.ReadOnly = true;
            Sprite.Width = 40;
            // 
            // SpecName
            // 
            SpecName.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            SpecName.HeaderText = "Name";
            SpecName.Name = "SpecName";
            SpecName.ReadOnly = true;
            SpecName.Width = 60;
            // 
            // New
            // 
            New.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            New.HeaderText = "Native";
            New.Name = "New";
            New.ReadOnly = true;
            New.Width = 44;
            // 
            // BST
            // 
            BST.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            BST.HeaderText = "BST";
            BST.Name = "BST";
            BST.ReadOnly = true;
            BST.Width = 53;
            // 
            // CatchRate
            // 
            CatchRate.HeaderText = "Catch Rate";
            CatchRate.Name = "CatchRate";
            CatchRate.ReadOnly = true;
            CatchRate.Width = 85;
            // 
            // Type1
            // 
            Type1.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            Type1.HeaderText = "Type1";
            Type1.Name = "Type1";
            Type1.ReadOnly = true;
            Type1.Width = 43;
            // 
            // Type2
            // 
            Type2.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            Type2.HeaderText = "Type2";
            Type2.Name = "Type2";
            Type2.ReadOnly = true;
            Type2.Width = 43;
            // 
            // HP
            // 
            HP.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            HP.HeaderText = "HP";
            HP.Name = "HP";
            HP.ReadOnly = true;
            HP.Width = 47;
            // 
            // ATK
            // 
            ATK.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            ATK.HeaderText = "ATK";
            ATK.Name = "ATK";
            ATK.ReadOnly = true;
            ATK.Width = 53;
            // 
            // DEF
            // 
            DEF.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            DEF.HeaderText = "DEF";
            DEF.Name = "DEF";
            DEF.ReadOnly = true;
            DEF.Width = 53;
            // 
            // SPA
            // 
            SPA.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            SPA.HeaderText = "SPA";
            SPA.Name = "SPA";
            SPA.ReadOnly = true;
            SPA.Width = 53;
            // 
            // SPD
            // 
            SPD.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            SPD.HeaderText = "SPD";
            SPD.Name = "SPD";
            SPD.ReadOnly = true;
            SPD.Width = 54;
            // 
            // SPE
            // 
            SPE.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            SPE.HeaderText = "SPE";
            SPE.Name = "SPE";
            SPE.ReadOnly = true;
            SPE.Width = 53;
            // 
            // Ability0
            // 
            Ability0.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            Ability0.HeaderText = "Ability 1";
            Ability0.Name = "Ability0";
            Ability0.ReadOnly = true;
            Ability0.Width = 68;
            // 
            // Ability1
            // 
            Ability1.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            Ability1.HeaderText = "Ability 2";
            Ability1.Name = "Ability1";
            Ability1.ReadOnly = true;
            Ability1.Width = 68;
            // 
            // AbilityH
            // 
            AbilityH.AutoSizeMode = Majorsilence.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            AbilityH.HeaderText = "Hidden Ability";
            AbilityH.Name = "AbilityH";
            AbilityH.ReadOnly = true;
            AbilityH.Width = 96;
            // 
            // KChart
            // 
            AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(1077, 615);
            Controls.Add(DGV);
            MinimumSize = new System.Drawing.Size(1093, 654);
            Name = "KChart";
            Text = "KChart";
            ((System.ComponentModel.ISupportInitialize)(DGV)).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private PKHeX.WinForms.Controls.DoubleBufferedDataGridView DGV;
        private Majorsilence.Forms.DataGridViewTextBoxColumn d_Index;
        private Majorsilence.Forms.DataGridViewImageColumn Sprite;
        private Majorsilence.Forms.DataGridViewTextBoxColumn SpecName;
        private Majorsilence.Forms.DataGridViewCheckBoxColumn New;
        private Majorsilence.Forms.DataGridViewTextBoxColumn BST;
        private Majorsilence.Forms.DataGridViewTextBoxColumn CatchRate;
        private Majorsilence.Forms.DataGridViewImageColumn Type1;
        private Majorsilence.Forms.DataGridViewImageColumn Type2;
        private Majorsilence.Forms.DataGridViewTextBoxColumn HP;
        private Majorsilence.Forms.DataGridViewTextBoxColumn ATK;
        private Majorsilence.Forms.DataGridViewTextBoxColumn DEF;
        private Majorsilence.Forms.DataGridViewTextBoxColumn SPA;
        private Majorsilence.Forms.DataGridViewTextBoxColumn SPD;
        private Majorsilence.Forms.DataGridViewTextBoxColumn SPE;
        private Majorsilence.Forms.DataGridViewTextBoxColumn Ability0;
        private Majorsilence.Forms.DataGridViewTextBoxColumn Ability1;
        private Majorsilence.Forms.DataGridViewTextBoxColumn AbilityH;
    }
}
