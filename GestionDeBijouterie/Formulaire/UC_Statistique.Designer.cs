namespace GestionDeBijouterie.Formulaire
{
    partial class UC_Statistique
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
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnStatJour = new System.Windows.Forms.Button();
            this.btnStatMois = new System.Windows.Forms.Button();
            this.btnStatAn = new System.Windows.Forms.Button();
            this.btnTopProduits = new System.Windows.Forms.Button();
            this.btnComparaison = new System.Windows.Forms.Button();
            this.btnExporterStat = new System.Windows.Forms.Button();
            this.panelBoutons = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelBoutons.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(891, -6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(579, 68);
            this.label1.TabIndex = 16;
            this.label1.Text = "Statistique des Ventes";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pictureBox1.Image = global::GestionDeBijouterie.Properties.Resources.statistiques;
            this.pictureBox1.Location = new System.Drawing.Point(840, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 40);
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // btnStatJour
            // 
            this.btnStatJour.BackColor = System.Drawing.Color.White;
            this.btnStatJour.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStatJour.FlatAppearance.BorderSize = 3;
            this.btnStatJour.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStatJour.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStatJour.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatJour.Font = new System.Drawing.Font("Arial", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatJour.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnStatJour.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStatJour.Location = new System.Drawing.Point(0, 7);
            this.btnStatJour.Name = "btnStatJour";
            this.btnStatJour.Size = new System.Drawing.Size(291, 53);
            this.btnStatJour.TabIndex = 18;
            this.btnStatJour.Text = "📊 Par Jour";
            this.btnStatJour.UseVisualStyleBackColor = false;
            this.btnStatJour.Click += new System.EventHandler(this.btnStatJour_Click);
            // 
            // btnStatMois
            // 
            this.btnStatMois.BackColor = System.Drawing.Color.White;
            this.btnStatMois.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStatMois.FlatAppearance.BorderSize = 3;
            this.btnStatMois.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStatMois.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStatMois.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatMois.Font = new System.Drawing.Font("Arial", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatMois.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnStatMois.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStatMois.Location = new System.Drawing.Point(328, 7);
            this.btnStatMois.Name = "btnStatMois";
            this.btnStatMois.Size = new System.Drawing.Size(291, 53);
            this.btnStatMois.TabIndex = 19;
            this.btnStatMois.Text = "📈 Par Mois";
            this.btnStatMois.UseVisualStyleBackColor = false;
            this.btnStatMois.Click += new System.EventHandler(this.btnStatMois_Click);
            // 
            // btnStatAn
            // 
            this.btnStatAn.BackColor = System.Drawing.Color.White;
            this.btnStatAn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStatAn.FlatAppearance.BorderSize = 3;
            this.btnStatAn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStatAn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStatAn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatAn.Font = new System.Drawing.Font("Arial", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatAn.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnStatAn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStatAn.Location = new System.Drawing.Point(650, 7);
            this.btnStatAn.Name = "btnStatAn";
            this.btnStatAn.Size = new System.Drawing.Size(291, 53);
            this.btnStatAn.TabIndex = 20;
            this.btnStatAn.Text = "📅 Par An";
            this.btnStatAn.UseVisualStyleBackColor = false;
            this.btnStatAn.Click += new System.EventHandler(this.btnStatAn_Click);
            // 
            // btnTopProduits
            // 
            this.btnTopProduits.BackColor = System.Drawing.Color.White;
            this.btnTopProduits.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnTopProduits.FlatAppearance.BorderSize = 3;
            this.btnTopProduits.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnTopProduits.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnTopProduits.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTopProduits.Font = new System.Drawing.Font("Arial", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTopProduits.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnTopProduits.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTopProduits.Location = new System.Drawing.Point(421, 74);
            this.btnTopProduits.Name = "btnTopProduits";
            this.btnTopProduits.Size = new System.Drawing.Size(369, 53);
            this.btnTopProduits.TabIndex = 21;
            this.btnTopProduits.Text = "🏆 Top Produits";
            this.btnTopProduits.UseVisualStyleBackColor = false;
            this.btnTopProduits.Click += new System.EventHandler(this.btnTopProduits_Click);
            // 
            // btnComparaison
            // 
            this.btnComparaison.BackColor = System.Drawing.Color.White;
            this.btnComparaison.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnComparaison.FlatAppearance.BorderSize = 3;
            this.btnComparaison.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnComparaison.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnComparaison.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComparaison.Font = new System.Drawing.Font("Arial", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComparaison.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnComparaison.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnComparaison.Location = new System.Drawing.Point(-1, 74);
            this.btnComparaison.Name = "btnComparaison";
            this.btnComparaison.Size = new System.Drawing.Size(388, 53);
            this.btnComparaison.TabIndex = 22;
            this.btnComparaison.Text = "⚖️ Comparaison";
            this.btnComparaison.UseVisualStyleBackColor = false;
            this.btnComparaison.Click += new System.EventHandler(this.btnComparaison_Click);
            // 
            // btnExporterStat
            // 
            this.btnExporterStat.BackColor = System.Drawing.Color.White;
            this.btnExporterStat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnExporterStat.FlatAppearance.BorderSize = 3;
            this.btnExporterStat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnExporterStat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnExporterStat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExporterStat.Font = new System.Drawing.Font("Arial", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExporterStat.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnExporterStat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExporterStat.Location = new System.Drawing.Point(822, 74);
            this.btnExporterStat.Name = "btnExporterStat";
            this.btnExporterStat.Size = new System.Drawing.Size(291, 53);
            this.btnExporterStat.TabIndex = 23;
            this.btnExporterStat.Text = "💾 Exporter";
            this.btnExporterStat.UseVisualStyleBackColor = false;
            this.btnExporterStat.Click += new System.EventHandler(this.btnExporterStat_Click);
            // 
            // panelBoutons
            // 
            this.panelBoutons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBoutons.Controls.Add(this.btnComparaison);
            this.panelBoutons.Controls.Add(this.btnExporterStat);
            this.panelBoutons.Controls.Add(this.label1);
            this.panelBoutons.Controls.Add(this.pictureBox1);
            this.panelBoutons.Controls.Add(this.btnStatJour);
            this.panelBoutons.Controls.Add(this.btnStatMois);
            this.panelBoutons.Controls.Add(this.btnTopProduits);
            this.panelBoutons.Controls.Add(this.btnStatAn);
            this.panelBoutons.Location = new System.Drawing.Point(3, 3);
            this.panelBoutons.Name = "panelBoutons";
            this.panelBoutons.Size = new System.Drawing.Size(1387, 132);
            this.panelBoutons.TabIndex = 24;
            this.panelBoutons.Paint += new System.Windows.Forms.PaintEventHandler(this.panelBoutons_Paint);
            // 
            // UC_Statistique
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelBoutons);
            this.Name = "UC_Statistique";
            this.Size = new System.Drawing.Size(1390, 617);
            this.Load += new System.EventHandler(this.UC_Statistique_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelBoutons.ResumeLayout(false);
            this.panelBoutons.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnStatJour;
        private System.Windows.Forms.Button btnStatMois;
        private System.Windows.Forms.Button btnStatAn;
        private System.Windows.Forms.Button btnTopProduits;
        private System.Windows.Forms.Button btnComparaison;
        private System.Windows.Forms.Button btnExporterStat;
        private System.Windows.Forms.Panel panelBoutons;
    }
}
