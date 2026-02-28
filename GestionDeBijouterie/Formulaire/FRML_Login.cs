using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionDeBijouterie.Data_Access_Object;
using GestionDeBijouterie.Class;

namespace GestionDeBijouterie.Formulaire
{
    public partial class FRML_Login : Form
    {
        private bool motDePasseVisible = false; // pour alterner l’affichage du mot de passe

        public FRML_Login()
        {
            InitializeComponent();
            textMtdePasse.UseSystemPasswordChar = true; // cacher par défaut le mot de passe
        }

        // Vérifie les champs obligatoires
        string testObligatoire()
        {
            if (string.IsNullOrWhiteSpace(textNom.Text) || textNom.Text == "Nom ou Numero d'Utilisateur")
                return "Veuillez entrer le nom ou le numéro d'utilisateur.";
            if (string.IsNullOrWhiteSpace(textMtdePasse.Text) || textMtdePasse.Text == "Mot de Passe")
                return "Veuillez entrer votre mot de passe.";
            return null;
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            //Application.Exit();
            Close();

        }

        private void btnMoins_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void textNom_Enter(object sender, EventArgs e)
        {
            if (textNom.Text == "Nom ou Numero d'Utilisateur")
            {
                textNom.Text = "";
                textNom.ForeColor = Color.Black;
            }
        }

        private void textNom_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textNom.Text))
            {
                textNom.Text = "Nom ou Numero d'Utilisateur";
                textNom.ForeColor = Color.Black;
            }
        }

        private void textMtdePasse_Enter(object sender, EventArgs e)
        {
            if (textMtdePasse.Text == "Mot de Passe")
            {
                textMtdePasse.Text = "";
                textMtdePasse.ForeColor = Color.Black;
                textMtdePasse.UseSystemPasswordChar = true;
            }
        }

        private void textMtdePasse_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textMtdePasse.Text))
            {
                textMtdePasse.Text = "Mot de Passe";
                textMtdePasse.ForeColor = Color.Black;
                textMtdePasse.UseSystemPasswordChar = false;
            }
        }

        private void btnOublier_Click(object sender, EventArgs e)
        {
            FRML_CompteOublie frmlC = new FRML_CompteOublie();
            frmlC.ShowDialog();
        }

        // --- Connexion utilisateur ---
        private void btnSeConne_Click(object sender, EventArgs e)
        {
            string message = testObligatoire();
            if (message != null)
            {
                MessageBox.Show(message, "Champs obligatoires",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nomUtil = textNom.Text.Trim();
            string mdpUtil = textMtdePasse.Text.Trim();

            Utilisateur utilisateur = UtilisateurDAO.Authentifier(nomUtil, mdpUtil);

            if (utilisateur != null)
            {
                // Si c'est un dialogue modal (pour paramètres)
                if (this.Modal)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Connexion normale
                    MessageBox.Show("Connexion réussie !", "Bienvenue",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FRML_Menu menu = new FRML_Menu();
                    menu.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
            }
        }
        // --- Icône œil pour afficher/cacher le mot de passe ---
        private void picAfficherMdp_Click(object sender, EventArgs e)
        {
            if (motDePasseVisible)
            {
                textMtdePasse.UseSystemPasswordChar = true;
                picAfficherMdp.Image = Properties.Resources.protection; 
                motDePasseVisible = false;
            }
            else
            {
                textMtdePasse.UseSystemPasswordChar = false;
                picAfficherMdp.Image = Properties.Resources.eye; 
                motDePasseVisible = true;
            }
        }

        
    }
}