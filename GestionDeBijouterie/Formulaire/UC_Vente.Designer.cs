namespace GestionDeBijouterie.Formulaire
{
    partial class UC_Vente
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridViewVente = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.id_Vent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAjout = new System.Windows.Forms.Button();
            this.panel7 = new System.Windows.Forms.Panel();
            this.textRecherche = new System.Windows.Forms.TextBox();
            this.btnVoirDetails = new System.Windows.Forms.Button();
            this.btnImpression = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVente)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(598, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(502, 68);
            this.label1.TabIndex = 18;
            this.label1.Text = "Gestion des Ventes";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::GestionDeBijouterie.Properties.Resources.commande;
            this.pictureBox1.Location = new System.Drawing.Point(546, 31);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 51);
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // dataGridViewVente
            // 
            this.dataGridViewVente.AllowUserToAddRows = false;
            this.dataGridViewVente.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewVente.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.ButtonShadow;
            dataGridViewCellStyle19.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle19.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewVente.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle19;
            this.dataGridViewVente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewVente.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.id_Vent,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dataGridViewVente.EnableHeadersVisualStyles = false;
            this.dataGridViewVente.Location = new System.Drawing.Point(5, 193);
            this.dataGridViewVente.Name = "dataGridViewVente";
            this.dataGridViewVente.RowHeadersVisible = false;
            this.dataGridViewVente.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle20.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle20.SelectionForeColor = System.Drawing.Color.SteelBlue;
            this.dataGridViewVente.RowsDefaultCellStyle = dataGridViewCellStyle20;
            this.dataGridViewVente.RowTemplate.Height = 24;
            this.dataGridViewVente.Size = new System.Drawing.Size(1148, 414);
            this.dataGridViewVente.TabIndex = 21;
            this.dataGridViewVente.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewVente_CellClick);
            this.dataGridViewVente.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewVente_CellContentClick);
            this.dataGridViewVente.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewVente_CellContentDoubleClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Select";
            this.Column1.Name = "Column1";
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // id_Vent
            // 
            this.id_Vent.DataPropertyName = "id_Vent";
            this.id_Vent.HeaderText = "N° du Vente";
            this.id_Vent.Name = "id_Vent";
            this.id_Vent.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Date ";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "N° du Client";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Prix Total";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // btnAjout
            // 
            this.btnAjout.BackColor = System.Drawing.Color.Green;
            this.btnAjout.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjout.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnAjout.Image = global::GestionDeBijouterie.Properties.Resources.plus;
            this.btnAjout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAjout.Location = new System.Drawing.Point(5, 108);
            this.btnAjout.Name = "btnAjout";
            this.btnAjout.Size = new System.Drawing.Size(260, 66);
            this.btnAjout.TabIndex = 20;
            this.btnAjout.Text = "Ajouter";
            this.btnAjout.UseVisualStyleBackColor = false;
            this.btnAjout.Click += new System.EventHandler(this.btnAjout_Click_1);
            // 
            // panel7
            // 
            this.panel7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel7.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel7.Location = new System.Drawing.Point(877, 166);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(260, 4);
            this.panel7.TabIndex = 33;
            // 
            // textRecherche
            // 
            this.textRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textRecherche.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textRecherche.Location = new System.Drawing.Point(877, 108);
            this.textRecherche.Multiline = true;
            this.textRecherche.Name = "textRecherche";
            this.textRecherche.Size = new System.Drawing.Size(260, 56);
            this.textRecherche.TabIndex = 32;
            this.textRecherche.Text = "Recherche";
            this.textRecherche.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textRecherche.TextChanged += new System.EventHandler(this.textRecherche_TextChanged);
            this.textRecherche.Enter += new System.EventHandler(this.textRecherche_Enter);
            this.textRecherche.Leave += new System.EventHandler(this.textRecherche_Leave);
            // 
            // btnVoirDetails
            // 
            this.btnVoirDetails.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnVoirDetails.BackColor = System.Drawing.Color.Transparent;
            this.btnVoirDetails.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoirDetails.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnVoirDetails.Image = global::GestionDeBijouterie.Properties.Resources.Caractere;
            this.btnVoirDetails.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVoirDetails.Location = new System.Drawing.Point(262, 108);
            this.btnVoirDetails.Name = "btnVoirDetails";
            this.btnVoirDetails.Size = new System.Drawing.Size(260, 66);
            this.btnVoirDetails.TabIndex = 34;
            this.btnVoirDetails.Text = "Voir Details";
            this.btnVoirDetails.UseVisualStyleBackColor = false;
            this.btnVoirDetails.Click += new System.EventHandler(this.btnVoirDetails_Click);
            // 
            // btnImpression
            // 
            this.btnImpression.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnImpression.BackColor = System.Drawing.Color.Teal;
            this.btnImpression.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImpression.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnImpression.Image = global::GestionDeBijouterie.Properties.Resources.Imprimer;
            this.btnImpression.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImpression.Location = new System.Drawing.Point(621, 104);
            this.btnImpression.Name = "btnImpression";
            this.btnImpression.Size = new System.Drawing.Size(260, 66);
            this.btnImpression.TabIndex = 35;
            this.btnImpression.Text = "Impression";
            this.btnImpression.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnImpression.UseVisualStyleBackColor = false;
            this.btnImpression.Click += new System.EventHandler(this.btnImpression_Click);
            // 
            // UC_Vente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnImpression);
            this.Controls.Add(this.btnVoirDetails);
            this.Controls.Add(this.panel7);
            this.Controls.Add(this.textRecherche);
            this.Controls.Add(this.dataGridViewVente);
            this.Controls.Add(this.btnAjout);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "UC_Vente";
            this.Size = new System.Drawing.Size(1158, 617);
            this.Load += new System.EventHandler(this.UC_Vente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVente)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewVente;
        private System.Windows.Forms.Button btnAjout;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.TextBox textRecherche;
        private System.Windows.Forms.Button btnVoirDetails;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_Vent;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.Button btnImpression;
    }
}
