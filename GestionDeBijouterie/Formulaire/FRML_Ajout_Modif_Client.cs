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
    public partial class FRML_Ajout_Modif_Client : Form
    {
        // Ajoutez ces propriétés pour accéder aux contrôles
        public Button BtnEnregistre { get { return btnEnregistre; } }
        public Label LblTitre { get { return label1; } }
        public Button BtnActualise { get { return btnActualise; } }

        public Client ClientAModifier { get; set; }

        public FRML_Ajout_Modif_Client()
        {
            InitializeComponent();
        }

        // Charger les données d'un client existant (pour modification)
        public void ChargerDonneesClient()
        {
            if (ClientAModifier != null)
            {
                textNom.Text = ClientAModifier.Nom_cli;
                textNom.ForeColor = Color.Black;

                textBoxPrenom.Text = ClientAModifier.Prenom_cli;
                textBoxPrenom.ForeColor = Color.Black;

                textBoxAdresse.Text = ClientAModifier.Adr_cli;
                textBoxAdresse.ForeColor = Color.Black;

                textBoxNPhone.Text = ClientAModifier.Tel_cli;
                textBoxNPhone.ForeColor = Color.Black;

                textBoxVille.Text = ClientAModifier.Ville_cli;
                textBoxVille.ForeColor = Color.Black;

                if (!string.IsNullOrEmpty(ClientAModifier.Sexe))
                {
                    comboBoxSexe.SelectedItem = ClientAModifier.Sexe;
                }
            }
        }

        //champs obligatoire
        string testObligatoire()
        {
            if(textNom.Text==""|| textNom.Text=="Nom de Client")
            {
                return "Entre le Nom de Client";
            }
            if (comboBoxSexe.SelectedItem == null)
            {
                return "Veuillez choisir le Sexe";
            } 
            if (textBoxAdresse.Text == "" || textBoxAdresse.Text == "Adresse de Client")
            {
                return "Entre l'Adresse de Client";
            }
            if (textBoxNPhone.Text == "" || textBoxNPhone.Text == "N° Phone du Client")
            {
                return "Entre les N° Phone du Client";
            }
            if (textBoxVille.Text == "" || textBoxVille.Text == "Ville du Client")
            {
                return "Entre le Ville du Client";
            }
            return null;
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textNom_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textNom.Text == "Nom de Client")
            {
                textNom.Text = "";
                textNom.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textNom_Leave(object sender, EventArgs e)
        {
            if (textNom.Text == "")
            {
                textNom.Text = "Nom de Client";
                textNom.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxPrenom_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxPrenom.Text == "Prenom de Client")
            {
                textBoxPrenom.Text = "";
                textBoxPrenom.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxPrenom_Leave(object sender, EventArgs e)
        {
            if (textBoxPrenom.Text == "")
            {
                textBoxPrenom.Text = "Prenom de Client";
                textBoxPrenom.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxAdresse_Enter(object sender, EventArgs e)
        {
            
                //pour vider le textBox
            if (textBoxAdresse.Text == "Adresse de Client")
            {
                textBoxAdresse.Text = "";
                textBoxAdresse.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxAdresse_Leave(object sender, EventArgs e)
        {
            if (textBoxAdresse.Text == "")
            {
                textBoxAdresse.Text = "Adresse de Client";
                textBoxAdresse.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxNPhone_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxNPhone.Text == "N° Phone du Client")
            {
                textBoxNPhone.Text = "";
                textBoxNPhone.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxNPhone_Leave(object sender, EventArgs e)
        {
            if (textBoxNPhone.Text == "")
            {
                textBoxNPhone.Text = "N° Phone du Client";
                textBoxNPhone.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxVille_Enter(object sender, EventArgs e)
        {       
                //pour vider le textBox
            if (textBoxVille.Text == "Ville du Client")
            {
                textBoxVille.Text = "";
                textBoxVille.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxVille_Leave(object sender, EventArgs e)
        {
            if (textBoxVille.Text == "")
            {
                textBoxVille.Text = "Ville du Client";
                textBoxVille.ForeColor = Color.Black;//change couleur de text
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
                if (ClientAModifier == null)
                {
                    // Mode AJOUT
                    Client c = new Client
                    {
                        Nom_cli = textNom.Text.Trim(),
                        Prenom_cli = textBoxPrenom.Text == "Prenom de Client"
                                        ? null
                                        : textBoxPrenom.Text.Trim(),
                        Tel_cli = textBoxNPhone.Text.Trim(),
                        Adr_cli = textBoxAdresse.Text.Trim(),
                        Ville_cli = textBoxVille.Text.Trim(),
                        Sexe = comboBoxSexe.SelectedItem != null
                                    ? comboBoxSexe.SelectedItem.ToString()
                                    : ""
                    };

                    if (ClientDAO.Ajouter(c))
                    {
                        MessageBox.Show("Client ajouté avec succès !", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Vider les champs
                        textNom.Clear();
                        textBoxPrenom.Clear();
                        textBoxNPhone.Clear();
                        textBoxAdresse.Clear();
                        textBoxVille.Clear();
                        comboBoxSexe.SelectedIndex = -1;
                    }
                }
                else
                {
                    // Mode MODIFICATION
                    ClientAModifier.Nom_cli = textNom.Text.Trim();
                    ClientAModifier.Prenom_cli =
                        textBoxPrenom.Text == "Prenom de Client"
                            ? null
                            : textBoxPrenom.Text.Trim();
                    ClientAModifier.Tel_cli = textBoxNPhone.Text.Trim();
                    ClientAModifier.Adr_cli = textBoxAdresse.Text.Trim();
                    ClientAModifier.Ville_cli = textBoxVille.Text.Trim();
                    ClientAModifier.Sexe = comboBoxSexe.SelectedItem != null ? comboBoxSexe.SelectedItem.ToString() : "";

                    if (ClientDAO.Modifier(ClientAModifier))
                    {
                        MessageBox.Show("Client modifié avec succès !", "Succès",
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

        private void btnActualise_Click(object sender, EventArgs e)
        {
            //Vider les textBox
            textNom.Text = "Nom de Client"; textNom.ForeColor = Color.Black;
            textBoxPrenom.Text = "Prenom de Client"; textBoxPrenom.ForeColor = Color.Black;
            comboBoxSexe.Text = null;
            textBoxAdresse.Text = "Adresse de Client"; textNom.ForeColor = Color.Black;
            textBoxNPhone.Text = "N° Phone du Client"; textNom.ForeColor = Color.Black;
            textBoxVille.Text = "Ville du Client"; textNom.ForeColor = Color.Black;

        }

        private void textBoxNPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textNom_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPrenom_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxSexe_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxAdresse_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxVille_TextChanged(object sender, EventArgs e)
        {

        }

        private void textNom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if( !char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; //Annuler l'affichage du caractere
            }
        }

        private void textBoxPrenom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; //Annuler l'affichage du caractere
            }
        }

    }
}
