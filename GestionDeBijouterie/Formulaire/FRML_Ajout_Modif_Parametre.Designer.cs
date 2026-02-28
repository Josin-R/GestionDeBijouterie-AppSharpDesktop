namespace GestionDeBijouterie.Formulaire
{
    partial class FRML_Ajout_Modif_Parametre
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnActualise = new System.Windows.Forms.Button();
            this.btnEnregistre = new System.Windows.Forms.Button();
            this.btnX = new System.Windows.Forms.Button();
            this.textBoxMpts = new System.Windows.Forms.TextBox();
            this.textUtilisateur = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(507, 7);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 7);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(7, 450);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(7, 450);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(500, 7);
            this.panel3.TabIndex = 2;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel4.Location = new System.Drawing.Point(500, 7);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(7, 443);
            this.panel4.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(100, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 37);
            this.label1.TabIndex = 8;
            this.label1.Text = "Ajout utilisateur";
            // 
            // btnActualise
            // 
            this.btnActualise.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnActualise.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnActualise.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnActualise.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualise.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualise.Image = global::GestionDeBijouterie.Properties.Resources.annuler;
            this.btnActualise.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnActualise.Location = new System.Drawing.Point(306, 354);
            this.btnActualise.Name = "btnActualise";
            this.btnActualise.Size = new System.Drawing.Size(188, 59);
            this.btnActualise.TabIndex = 23;
            this.btnActualise.Text = "Actualise";
            this.btnActualise.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnActualise.UseVisualStyleBackColor = true;
            this.btnActualise.Click += new System.EventHandler(this.btnActualise_Click);
            // 
            // btnEnregistre
            // 
            this.btnEnregistre.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.btnEnregistre.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.btnEnregistre.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Green;
            this.btnEnregistre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnregistre.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnregistre.Image = global::GestionDeBijouterie.Properties.Resources.ajouter;
            this.btnEnregistre.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnregistre.Location = new System.Drawing.Point(18, 354);
            this.btnEnregistre.Name = "btnEnregistre";
            this.btnEnregistre.Size = new System.Drawing.Size(235, 59);
            this.btnEnregistre.TabIndex = 22;
            this.btnEnregistre.Text = "Enregistre";
            this.btnEnregistre.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEnregistre.UseVisualStyleBackColor = true;
            this.btnEnregistre.Click += new System.EventHandler(this.btnEnregistre_Click);
            // 
            // btnX
            // 
            this.btnX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnX.BackColor = System.Drawing.Color.Transparent;
            this.btnX.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnX.FlatAppearance.BorderSize = 0;
            this.btnX.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnX.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnX.Image = global::GestionDeBijouterie.Properties.Resources.quitter_32;
            this.btnX.Location = new System.Drawing.Point(464, 7);
            this.btnX.Name = "btnX";
            this.btnX.Size = new System.Drawing.Size(36, 40);
            this.btnX.TabIndex = 24;
            this.btnX.UseVisualStyleBackColor = false;
            this.btnX.Click += new System.EventHandler(this.btnX_Click);
            // 
            // textBoxMpts
            // 
            this.textBoxMpts.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMpts.Location = new System.Drawing.Point(86, 224);
            this.textBoxMpts.Multiline = true;
            this.textBoxMpts.Name = "textBoxMpts";
            this.textBoxMpts.Size = new System.Drawing.Size(309, 40);
            this.textBoxMpts.TabIndex = 26;
            this.textBoxMpts.Text = "Mot de Passe";
            this.textBoxMpts.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxMpts.Enter += new System.EventHandler(this.textBoxMpts_Enter);
            this.textBoxMpts.Leave += new System.EventHandler(this.textBoxMpts_Leave);
            // 
            // textUtilisateur
            // 
            this.textUtilisateur.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textUtilisateur.Location = new System.Drawing.Point(86, 131);
            this.textUtilisateur.Multiline = true;
            this.textUtilisateur.Name = "textUtilisateur";
            this.textUtilisateur.Size = new System.Drawing.Size(309, 40);
            this.textUtilisateur.TabIndex = 25;
            this.textUtilisateur.Text = "Nom d\'Utilisateur";
            this.textUtilisateur.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textUtilisateur.Enter += new System.EventHandler(this.textUtilisateur_Enter);
            this.textUtilisateur.Leave += new System.EventHandler(this.textUtilisateur_Leave);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = global::GestionDeBijouterie.Properties.Resources.client;
            this.button1.Location = new System.Drawing.Point(44, 131);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(36, 40);
            this.button1.TabIndex = 27;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = global::GestionDeBijouterie.Properties.Resources.Motdepasse_32;
            this.button2.Location = new System.Drawing.Point(44, 224);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(36, 40);
            this.button2.TabIndex = 28;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // FRML_Ajout_Modif_Parametre
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(507, 457);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBoxMpts);
            this.Controls.Add(this.textUtilisateur);
            this.Controls.Add(this.btnX);
            this.Controls.Add(this.btnActualise);
            this.Controls.Add(this.btnEnregistre);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRML_Ajout_Modif_Parametre";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRML_Ajout_Modif_Parametre";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button btnActualise;
        private System.Windows.Forms.Button btnEnregistre;
        private System.Windows.Forms.Button btnX;
        private System.Windows.Forms.TextBox textBoxMpts;
        private System.Windows.Forms.TextBox textUtilisateur;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}