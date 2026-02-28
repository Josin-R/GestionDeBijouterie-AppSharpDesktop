namespace GestionDeBijouterie.Formulaire
{
    partial class FRML_Ajout_Modif_Client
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
            this.textNom = new System.Windows.Forms.TextBox();
            this.textBoxPrenom = new System.Windows.Forms.TextBox();
            this.textBoxAdresse = new System.Windows.Forms.TextBox();
            this.textBoxNPhone = new System.Windows.Forms.TextBox();
            this.textBoxVille = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.comboBoxSexe = new System.Windows.Forms.ComboBox();
            this.btnActualise = new System.Windows.Forms.Button();
            this.btnEnregistre = new System.Windows.Forms.Button();
            this.btnX = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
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
            this.panel2.Size = new System.Drawing.Size(7, 744);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(7, 744);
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
            this.panel4.Size = new System.Drawing.Size(7, 737);
            this.panel4.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(146, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(182, 37);
            this.label1.TabIndex = 7;
            this.label1.Text = "Ajout client";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // textNom
            // 
            this.textNom.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textNom.Location = new System.Drawing.Point(92, 89);
            this.textNom.Multiline = true;
            this.textNom.Name = "textNom";
            this.textNom.Size = new System.Drawing.Size(309, 40);
            this.textNom.TabIndex = 14;
            this.textNom.Text = "Nom de Client";
            this.textNom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textNom.TextChanged += new System.EventHandler(this.textNom_TextChanged);
            this.textNom.Enter += new System.EventHandler(this.textNom_Enter);
            this.textNom.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textNom_KeyPress);
            this.textNom.Leave += new System.EventHandler(this.textNom_Leave);
            // 
            // textBoxPrenom
            // 
            this.textBoxPrenom.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPrenom.Location = new System.Drawing.Point(92, 182);
            this.textBoxPrenom.Multiline = true;
            this.textBoxPrenom.Name = "textBoxPrenom";
            this.textBoxPrenom.Size = new System.Drawing.Size(309, 40);
            this.textBoxPrenom.TabIndex = 15;
            this.textBoxPrenom.Text = "Prenom de Client";
            this.textBoxPrenom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxPrenom.TextChanged += new System.EventHandler(this.textBoxPrenom_TextChanged);
            this.textBoxPrenom.Enter += new System.EventHandler(this.textBoxPrenom_Enter);
            this.textBoxPrenom.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxPrenom_KeyPress);
            this.textBoxPrenom.Leave += new System.EventHandler(this.textBoxPrenom_Leave);
            // 
            // textBoxAdresse
            // 
            this.textBoxAdresse.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxAdresse.Location = new System.Drawing.Point(92, 369);
            this.textBoxAdresse.Multiline = true;
            this.textBoxAdresse.Name = "textBoxAdresse";
            this.textBoxAdresse.Size = new System.Drawing.Size(309, 40);
            this.textBoxAdresse.TabIndex = 17;
            this.textBoxAdresse.Text = "Adresse de Client";
            this.textBoxAdresse.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxAdresse.TextChanged += new System.EventHandler(this.textBoxAdresse_TextChanged);
            this.textBoxAdresse.Enter += new System.EventHandler(this.textBoxAdresse_Enter);
            this.textBoxAdresse.Leave += new System.EventHandler(this.textBoxAdresse_Leave);
            // 
            // textBoxNPhone
            // 
            this.textBoxNPhone.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNPhone.Location = new System.Drawing.Point(92, 549);
            this.textBoxNPhone.Multiline = true;
            this.textBoxNPhone.Name = "textBoxNPhone";
            this.textBoxNPhone.Size = new System.Drawing.Size(309, 40);
            this.textBoxNPhone.TabIndex = 18;
            this.textBoxNPhone.Text = "N° Phone du Client";
            this.textBoxNPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxNPhone.TextChanged += new System.EventHandler(this.textBoxNPhone_TextChanged);
            this.textBoxNPhone.Enter += new System.EventHandler(this.textBoxNPhone_Enter);
            this.textBoxNPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxNPhone_KeyPress);
            this.textBoxNPhone.Leave += new System.EventHandler(this.textBoxNPhone_Leave);
            // 
            // textBoxVille
            // 
            this.textBoxVille.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxVille.Location = new System.Drawing.Point(92, 464);
            this.textBoxVille.Multiline = true;
            this.textBoxVille.Name = "textBoxVille";
            this.textBoxVille.Size = new System.Drawing.Size(309, 40);
            this.textBoxVille.TabIndex = 19;
            this.textBoxVille.Text = "Ville du Client";
            this.textBoxVille.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxVille.TextChanged += new System.EventHandler(this.textBoxVille_TextChanged);
            this.textBoxVille.Enter += new System.EventHandler(this.textBoxVille_Enter);
            this.textBoxVille.Leave += new System.EventHandler(this.textBoxVille_Leave);
            // 
            // comboBoxSexe
            // 
            this.comboBoxSexe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSexe.Font = new System.Drawing.Font("Times New Roman", 13.8F);
            this.comboBoxSexe.FormattingEnabled = true;
            this.comboBoxSexe.Items.AddRange(new object[] {
            "Masculin",
            "Féminin"});
            this.comboBoxSexe.Location = new System.Drawing.Point(92, 273);
            this.comboBoxSexe.Name = "comboBoxSexe";
            this.comboBoxSexe.Size = new System.Drawing.Size(309, 34);
            this.comboBoxSexe.TabIndex = 22;
            this.comboBoxSexe.SelectedIndexChanged += new System.EventHandler(this.comboBoxSexe_SelectedIndexChanged);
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
            this.btnActualise.Location = new System.Drawing.Point(306, 650);
            this.btnActualise.Name = "btnActualise";
            this.btnActualise.Size = new System.Drawing.Size(188, 59);
            this.btnActualise.TabIndex = 21;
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
            this.btnEnregistre.Location = new System.Drawing.Point(18, 650);
            this.btnEnregistre.Name = "btnEnregistre";
            this.btnEnregistre.Size = new System.Drawing.Size(235, 59);
            this.btnEnregistre.TabIndex = 20;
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
            this.btnX.TabIndex = 6;
            this.btnX.UseVisualStyleBackColor = false;
            this.btnX.Click += new System.EventHandler(this.btnX_Click);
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
            this.button1.Image = global::GestionDeBijouterie.Properties.Resources.login_32;
            this.button1.Location = new System.Drawing.Point(50, 89);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(36, 40);
            this.button1.TabIndex = 23;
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
            this.button2.Image = global::GestionDeBijouterie.Properties.Resources.login_32;
            this.button2.Location = new System.Drawing.Point(50, 182);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(36, 40);
            this.button2.TabIndex = 24;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackColor = System.Drawing.Color.Transparent;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Image = global::GestionDeBijouterie.Properties.Resources.supporter;
            this.button3.Location = new System.Drawing.Point(50, 271);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(36, 40);
            this.button3.TabIndex = 25;
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button4.BackColor = System.Drawing.Color.Transparent;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Image = global::GestionDeBijouterie.Properties.Resources.ville_32;
            this.button4.Location = new System.Drawing.Point(50, 369);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(36, 40);
            this.button4.TabIndex = 26;
            this.button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            this.button5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button5.BackColor = System.Drawing.Color.Transparent;
            this.button5.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.button5.FlatAppearance.BorderSize = 0;
            this.button5.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Image = global::GestionDeBijouterie.Properties.Resources.emplacement;
            this.button5.Location = new System.Drawing.Point(50, 464);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(36, 40);
            this.button5.TabIndex = 27;
            this.button5.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            this.button6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button6.BackColor = System.Drawing.Color.Transparent;
            this.button6.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.button6.FlatAppearance.BorderSize = 0;
            this.button6.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Image = global::GestionDeBijouterie.Properties.Resources.Phone_32;
            this.button6.Location = new System.Drawing.Point(50, 549);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(36, 40);
            this.button6.TabIndex = 28;
            this.button6.UseVisualStyleBackColor = false;
            // 
            // FRML_Ajout_Modif_Client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(507, 751);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.comboBoxSexe);
            this.Controls.Add(this.btnActualise);
            this.Controls.Add(this.btnEnregistre);
            this.Controls.Add(this.textBoxVille);
            this.Controls.Add(this.textBoxNPhone);
            this.Controls.Add(this.textBoxAdresse);
            this.Controls.Add(this.textBoxPrenom);
            this.Controls.Add(this.textNom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnX);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRML_Ajout_Modif_Client";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRML_Ajout_Modif_Client";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnX;
        private System.Windows.Forms.TextBox textNom;
        private System.Windows.Forms.TextBox textBoxPrenom;
        private System.Windows.Forms.TextBox textBoxAdresse;
        private System.Windows.Forms.TextBox textBoxNPhone;
        private System.Windows.Forms.TextBox textBoxVille;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnEnregistre;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button btnActualise;
        private System.Windows.Forms.ComboBox comboBoxSexe;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
    }
}