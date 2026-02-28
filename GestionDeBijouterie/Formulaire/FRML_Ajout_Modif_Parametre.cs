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
    public partial class FRML_Ajout_Modif_Parametre : Form
    {
        // Propriétés publiques pour accéder aux contrôles
        public Button BtnEnregistre { get { return btnEnregistre; } }
        public Label Label1 { get { return label1; } }
        public Button BtnActualise { get { return btnActualise; } }

        public Utilisateur UtilisateurAModifier { get; set; }

        public FRML_Ajout_Modif_Parametre()
        {
            InitializeComponent();
        }

        // Charger les données d'un utilisateur existant (pour modification)
        public void ChargerDonneesUtilisateur()
        {
            if (UtilisateurAModifier != null)
            {
                textUtilisateur.Text = UtilisateurAModifier.Nom_UTIL;
                textUtilisateur.ForeColor = Color.Black;

                textBoxMpts.Text = UtilisateurAModifier.Mdp_UTIL;
                textBoxMpts.ForeColor = Color.Black;
            }
        }

        //champs obligatoire
        string testObligatoire()
        {
            if (textUtilisateur.Text == "" || textUtilisateur.Text == "Nom d'Utilisateur")
            {
                return "Entre le Nom d'Utilisateur";
            }
            if (textBoxMpts.Text == "" || textBoxMpts.Text == "Mot de Passe")
            {
                return "Entre les Mots de Passe";
            }
            // Validation longueur minimale du mot de passe
            if (textBoxMpts.Text.Length < 4)
            {
                return "Le mot de passe doit contenir au moins 4 caractères";
            }
            return null;
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnActualise_Click(object sender, EventArgs e)
        {
            //Vider les textBox
            textUtilisateur.Text = "Nom d'Utilisateur"; textUtilisateur.ForeColor = Color.Black;
            textBoxMpts.Text = "Mot de Passe"; textBoxMpts.ForeColor = Color.Black;
        }

        private void textUtilisateur_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textUtilisateur.Text == "Nom d'Utilisateur")
            {
                textUtilisateur.Text = "";
                textUtilisateur.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textUtilisateur_Leave(object sender, EventArgs e)
        {
            if (textUtilisateur.Text == "")
            {
                textUtilisateur.Text = "Nom d'Utilisateur";
                textUtilisateur.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxMpts_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxMpts.Text == "Mot de Passe")
            {
                textBoxMpts.Text = "";
                textBoxMpts.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxMpts_Leave(object sender, EventArgs e)
        {
            if (textBoxMpts.Text == "")
            {
                textBoxMpts.Text = "Mot de Passe";
                textBoxMpts.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void btnEnregistre_Click(object sender, EventArgs e)
        {
            string message = testObligatoire();
            if (message != null)
            {
                MessageBox.Show(message, "Champs obligatoires",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (UtilisateurAModifier == null)
                {
                    // Mode AJOUT
                    Utilisateur u = new Utilisateur
                    {
                        Nom_UTIL = textUtilisateur.Text.Trim(),
                        Mdp_UTIL = textBoxMpts.Text.Trim()
                    };

                    if (UtilisateurDAO.Ajouter(u))
                    {
                        MessageBox.Show("Utilisateur ajouté avec succès !", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Vider les champs
                        textUtilisateur.Clear();
                        textBoxMpts.Clear();
                    }
                }
                else
                {
                    // Mode MODIFICATION
                    UtilisateurAModifier.Nom_UTIL = textUtilisateur.Text.Trim();
                    UtilisateurAModifier.Mdp_UTIL = textBoxMpts.Text.Trim();

                    if (UtilisateurDAO.Modifier(UtilisateurAModifier))
                    {
                        MessageBox.Show("Utilisateur modifié avec succès !", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
