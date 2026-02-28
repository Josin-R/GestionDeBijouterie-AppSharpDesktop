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
    public partial class FRML_Ajout_Modif_Produit : Form
    {
        // Propriétés publiques pour accéder aux contrôles
        public Button BtnEnregistre { get { return btnEnregistre; } }
        public Label Label1 { get { return label1; } }
        public Button BtnActualise { get { return btnActualise; } }

        public Produit ProduitAModifier { get; set; }

        public FRML_Ajout_Modif_Produit()
        {
            InitializeComponent();
            ChargerFournisseurs();
        }

        // Charger les fournisseurs dans le ComboBox
         private void ChargerFournisseurs()
        {
            try
            {
                List<Fournisseur> fournisseurs = FournisseurDAO.GetAllFournisseurs();
                
                comboBoxProd.DataSource = fournisseurs;
                comboBoxProd.DisplayMember = "Nom_Frms"; // Ce qui s'affiche
                comboBoxProd.ValueMember = "Num_Frms";   // La valeur réelle (ID)
                
                // Format personnalisé pour afficher "Num - Nom"
                comboBoxProd.Format += (s, e) =>
                {
                    Fournisseur f = e.ListItem as Fournisseur;
                    if (f != null)
                    {
                        e.Value = f.Num_Frms.ToString() + " - " + f.Nom_Frms;
                    }
                };
                
                comboBoxProd.SelectedIndex = -1; // Aucune sélection par défaut
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des fournisseurs : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

         // Charger les données d'un produit existant (pour modification)
         public void ChargerDonneesProduit()
         {
             if (ProduitAModifier != null)
             {
                 textRfrc.Text = ProduitAModifier.Ref_Prod;
                 textRfrc.ForeColor = Color.Black;
                 textRfrc.ReadOnly = true; // La référence ne peut pas être modifiée

                 textBoxNomP.Text = ProduitAModifier.Nom_Prod;
                 textBoxNomP.ForeColor = Color.Black;

                 textBoxTpP.Text = ProduitAModifier.Type_Prod;
                 textBoxTpP.ForeColor = Color.Black;

                 textBoxCrtP.Text = ProduitAModifier.Caract_Prod;
                 textBoxCrtP.ForeColor = Color.Black;

                 textBoxQtP.Text = ProduitAModifier.Qte_Prod.ToString();
                 textBoxQtP.ForeColor = Color.Black;

                 textBoxPrixP.Text = ProduitAModifier.Prix_decimal.ToString("0.00");
                 textBoxPrixP.ForeColor = Color.Black;

                 // Sélectionner le fournisseur dans le ComboBox
                 foreach (Fournisseur f in comboBoxProd.Items)
                 {
                     if (f.Num_Frms == ProduitAModifier.Num_Frms)
                     {
                         comboBoxProd.SelectedItem = f;
                         break;
                     }
                 }
             }
         }

        private void btnX_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnActualise_Click(object sender, EventArgs e)
        {
            //Vider les textBox
            textRfrc.Text = "Réference de Produit"; textRfrc.ForeColor = Color.Black;
            textBoxNomP.Text = "Nom de Produit"; textBoxNomP.ForeColor = Color.Black;
            comboBoxProd.SelectedIndex = -1;
            textBoxTpP.Text = "Type de Produit"; textBoxTpP.ForeColor = Color.Black;
            textBoxCrtP.Text = "Caractere de Produit"; textBoxCrtP.ForeColor = Color.Black;
            textBoxQtP.Text = "Quantité de Produit"; textBoxQtP.ForeColor = Color.Black;
            textBoxPrixP.Text = "Prix de Produit"; textBoxPrixP.ForeColor = Color.Black; 
        }

        private void textRfrc_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textRfrc.Text == "Réference de Produit")
            {
                textRfrc.Text = "";
                textRfrc.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textRfrc_Leave(object sender, EventArgs e)
        {
            if (textRfrc.Text == "")
            {
                textRfrc.Text = "Réference de Produit";
                textRfrc.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxNomP_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxNomP.Text == "Nom de Produit")
            {
                textBoxNomP.Text = "";
                textBoxNomP.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxNomP_Leave(object sender, EventArgs e)
        {
            if (textBoxNomP.Text == "")
            {
                textBoxNomP.Text = "Nom de Produit";
                textBoxNomP.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxTpP_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTpP_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxTpP.Text == "Type de Produit")
            {
                textBoxTpP.Text = "";
                textBoxTpP.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxTpP_Leave(object sender, EventArgs e)
        {
            if (textBoxTpP.Text == "")
            {
                textBoxTpP.Text = "Type de Produit";
                textBoxTpP.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxCrtP_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxCrtP.Text == "Caractere de Produit")
            {
                textBoxCrtP.Text = "";
                textBoxCrtP.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxCrtP_Leave(object sender, EventArgs e)
        {
            if (textBoxCrtP.Text == "")
            {
                textBoxCrtP.Text = "Caractere de Produit";
                textBoxCrtP.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxQtP_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxQtP.Text == "Quantité de Produit")
            {
                textBoxQtP.Text = "";
                textBoxQtP.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxQtP_Leave(object sender, EventArgs e)
        {
            if (textBoxQtP.Text == "")
            {
                textBoxQtP.Text = "Quantité de Produit";
                textBoxQtP.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxPrixP_Enter(object sender, EventArgs e)
        {
            //pour vider le textBox
            if (textBoxPrixP.Text == "Prix de Produit")
            {
                textBoxPrixP.Text = "";
                textBoxPrixP.ForeColor = Color.Black;//change couleur de text
            }
        }

        private void textBoxPrixP_Leave(object sender, EventArgs e)
        {
            if (textBoxPrixP.Text == "")
            {
                textBoxPrixP.Text = "Prix de Produit";
                textBoxPrixP.ForeColor = Color.Black;//change couleur de text
            }
        }

        // Validation des champs obligatoires
        string testObligatoire()
        {
            if (textRfrc.Text == "" || textRfrc.Text == "Réference de Produit")
                return "Entrez la référence du produit";

            if (textBoxNomP.Text == "" || textBoxNomP.Text == "Nom de Produit")
                return "Entrez le nom du produit";

            if (comboBoxProd.SelectedIndex == -1)
                return "Sélectionnez un fournisseur";

            if (textBoxTpP.Text == "" || textBoxTpP.Text == "Type de Produit")
                return "Entrez le type du produit";

            if (textBoxCrtP.Text == "" || textBoxCrtP.Text == "Caractere de Produit")
                return "Entrez les caractéristiques du produit";

            if (textBoxQtP.Text == "" || textBoxQtP.Text == "Quantité de Produit")
                return "Entrez la quantité";

            if (textBoxPrixP.Text == "" || textBoxPrixP.Text == "Prix de Produit")
                return "Entrez le prix";

            return null;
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
                if (ProduitAModifier == null)
                {
                    // Mode AJOUT
                    Produit p = new Produit
                    {
                        Ref_Prod = textRfrc.Text.Trim(),
                        Nom_Prod = textBoxNomP.Text.Trim(),
                        Type_Prod = textBoxTpP.Text.Trim(),
                        Caract_Prod = textBoxCrtP.Text.Trim(),
                        Qte_Prod = int.Parse(textBoxQtP.Text.Trim()),
                        Prix_decimal = decimal.Parse(textBoxPrixP.Text.Trim()),
                        Num_Frms = ((Fournisseur)comboBoxProd.SelectedItem).Num_Frms

                    };

                    if (ProduitDAO.Ajouter(p))
                    {
                        MessageBox.Show("Produit ajouté avec succès !", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Vider les champs
                        //ViderChamps();
                    }
                }
                else
                {
                    // Mode MODIFICATION
                    ProduitAModifier.Nom_Prod = textBoxNomP.Text.Trim();
                    ProduitAModifier.Type_Prod = textBoxTpP.Text.Trim();
                    ProduitAModifier.Caract_Prod = textBoxCrtP.Text.Trim();
                    ProduitAModifier.Qte_Prod = int.Parse(textBoxQtP.Text.Trim());
                    ProduitAModifier.Prix_decimal = decimal.Parse(textBoxPrixP.Text.Trim());
                    ProduitAModifier.Num_Frms = ((Fournisseur)comboBoxProd.SelectedItem).Num_Frms;

                    if (ProduitDAO.Modifier(ProduitAModifier))
                    {
                        MessageBox.Show("Produit modifié avec succès !", "Succès",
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

        private void textBoxQtP_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBoxPrixP_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Accepter les chiffres, le point, la virgule et backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',' && e.KeyChar != 8)
            {
                e.Handled = true;
            }

            // Empêcher multiple points/virgules
            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                (textBoxPrixP.Text.Contains('.') || textBoxPrixP.Text.Contains(',')))
            {
                e.Handled = true;
            }
        }

        private void FRML_Ajout_Modif_Produit_Load(object sender, EventArgs e)
        {

        }

        private void textBoxNomP_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; //Annuler l'affichage du caractere
            }
        }
    }
}
