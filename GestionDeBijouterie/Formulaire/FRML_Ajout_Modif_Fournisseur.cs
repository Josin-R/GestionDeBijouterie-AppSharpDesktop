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
    public partial class FRML_Ajout_Modif_Fournisseur : Form
    {
        public Fournisseur FournisseurAModifier { get; set; }

        public Button BtnEnregistre { get { return btnEnregistre; } }
        public Label Label1 { get { return label1; } }
        public Button BtnActualise { get { return btnActualise; } }

        public FRML_Ajout_Modif_Fournisseur()
        {
            InitializeComponent();
        }

        public void ChargerDonneesFournisseur()
        {
            if (FournisseurAModifier != null)
            {
                textNom.Text = FournisseurAModifier.Nom_Frms;
                textNom.ForeColor = Color.Black;

                textBoxAdresse.Text = FournisseurAModifier.Adr_Frms;
                textBoxAdresse.ForeColor = Color.Black;

                textBoxNPhone.Text = FournisseurAModifier.Tel_Frms;
                textBoxNPhone.ForeColor = Color.Black;

                textBoxType.Text = FournisseurAModifier.Type_Frms;
                textBoxType.ForeColor = Color.Black;
            }
        }

        //champs obligatoire
        string testObligatoire()
        {
            if (textNom.Text == "" || textNom.Text == "Nom de Fournisseur")
            {
                return "Entre le Nom de Fournisseur";
            }
            if (textBoxAdresse.Text == "" || textBoxAdresse.Text == "Adresse de Fournisseur")
            {
                return "Entre l'Adresse de Fournisseur";
            }
            if (textBoxNPhone.Text == "" || textBoxNPhone.Text == "N° Phone du Fournisseur")
            {
                return "Entre les N° Phone du Fournisseur";
            }
            if (textBoxType.Text == "" || textBoxType.Text == "Type de Fournisseur")
            {
                return "Entre le type du Fournisseur";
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
            textNom.Text = "Nom de Fournisseur"; textNom.ForeColor = Color.Black;
            textBoxAdresse.Text = "Adresse de Fournisseur"; textBoxAdresse.ForeColor = Color.Black;
            textBoxNPhone.Text = "N° Phone du Fournisseur"; textBoxNPhone.ForeColor = Color.Black;
            textBoxType.Text = "Type de Fournisseur"; textBoxType.ForeColor = Color.Black;
        }

        private void btnEnregistre_Click(object sender, EventArgs e)
        {/*
            if (testObligatoire() != null)
            {
                MessageBox.Show(testObligatoire(), "Obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

            }

            // Créer un client avec les valeurs des champs
            Fournisseur f = new Fournisseur
            {
                Nom_Frms = textNom.Text,
                Adr_Frms = textBoxAdresse.Text,
                Tel_Frms = textBoxNPhone.Text,
                Type_Frms = textBoxType.Text,
            };

            // Appeler le DAO pour ajouter
            if (FournisseurDAO.Ajouter(f))
            {
                MessageBox.Show("Fournisseur ajouté avec succès !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recharger la liste dans le tableau
                //ChargerClients();

                // Vider les champs
                textNom.Clear();
                textBoxAdresse.Clear();
                textBoxNPhone.Clear();
                textBoxType.Clear();
            }*/

            string message = testObligatoire();
            if (message != null)
            {
                MessageBox.Show(message, "Champs obligatoires",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (FournisseurAModifier == null)
                {
                    // Mode AJOUT
                    Fournisseur f = new Fournisseur
                    {
                        Nom_Frms = textNom.Text.Trim(),
                        Adr_Frms = textBoxAdresse.Text.Trim(),
                        Tel_Frms = textBoxNPhone.Text.Trim(),
                        Type_Frms = textBoxType.Text.Trim()
                    };

                    if (FournisseurDAO.Ajouter(f))
                    {
                        MessageBox.Show("Fournisseur ajouté avec succès !", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //ViderChamps();
                    }
                }
                else
                {
                    // Mode MODIFICATION
                    FournisseurAModifier.Nom_Frms = textNom.Text.Trim();
                    FournisseurAModifier.Adr_Frms = textBoxAdresse.Text.Trim();
                    FournisseurAModifier.Tel_Frms = textBoxNPhone.Text.Trim();
                    FournisseurAModifier.Type_Frms = textBoxType.Text.Trim();

                    if (FournisseurDAO.Modifier(FournisseurAModifier))
                    {
                        MessageBox.Show("Fournisseur modifié avec succès !", "Succès",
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

        private void textNom_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textNom.Text == "Nom de Fournisseur")
            {
                textNom.Text = "";
                textNom.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textNom_Leave(object sender, EventArgs e)
        {
            if (textNom.Text == "")
            {
                textNom.Text = "Nom de Fournisseur";
                textNom.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxAdresse_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxAdresse.Text == "Adresse de Fournisseur")
            {
                textBoxAdresse.Text = "";
                textBoxAdresse.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxAdresse_Leave(object sender, EventArgs e)
        {
            if (textBoxAdresse.Text == "")
            {
                textBoxAdresse.Text = "Adresse de Fournisseur";
                textBoxAdresse.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxNPhone_Leave(object sender, EventArgs e)
        {
            if (textBoxNPhone.Text == "")
            {
                textBoxNPhone.Text = "N° Phone du Fournisseur";
                textBoxNPhone.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxNPhone_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxNPhone.Text == "N° Phone du Fournisseur")
            {
                textBoxNPhone.Text = "";
                textBoxNPhone.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxType_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxType.Text == "Type de Fournisseur")
            {
                textBoxType.Text = "";
                textBoxType.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxType_Leave(object sender, EventArgs e)
        {
            if (textBoxType.Text == "")
            {
                textBoxType.Text = "Type de Fournisseur";
                textBoxType.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxNPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            //textBox numeric
            if (e.KeyChar < 48 || e.KeyChar > 57) //Code asci des numeros
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
        }

        private void textBoxType_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; //Annuler l'affichage du caractere
            }
        }
    }
}
