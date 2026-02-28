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

using Microsoft.VisualBasic;

namespace GestionDeBijouterie.Formulaire
{
    public partial class FRML_Detail_Vente : Form
    {
        private List<DetailsVente> listePanier = new List<DetailsVente>();
        private decimal totalGeneral = 0;

        public FRML_Detail_Vente()
        {
            InitializeComponent();

            // Initialiser les contrôles
            ChargerProduits();
            ChargerClients();
            InitialiserTableauAchat();

            // Date du jour par défaut
            dateTimePicker1.Value = DateTime.Now;

        }

        // Charger tous les produits dans le tableau de gauche
        private void ChargerProduits()
        {
            try
            {
                dataGridViewProduit.AutoGenerateColumns = false;
                List<Produit> produits = ProduitDAO.GetAllProduits();

                dataGridViewProduit.Rows.Clear();

                foreach (var p in produits)
                {
                    dataGridViewProduit.Rows.Add(
                        p.Ref_Prod,
                        p.Nom_Prod,
                        p.Qte_Prod,
                        p.Prix_decimal.ToString("N2")
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des produits : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Charger les clients dans le ComboBox
        private void ChargerClients()
        {
            try
            {
                List<Client> clients = ClientDAO.GetAllClients();

                comboBoxClient.DataSource = clients;
                comboBoxClient.DisplayMember = "Nom_cli";
                comboBoxClient.ValueMember = "Num_Cli";

                // Format personnalisé pour afficher "Num - Nom Prénom"
                comboBoxClient.Format += (s, e) =>
                {
                    Client c = e.ListItem as Client;
                    if (c != null)
                    {
                        e.Value = c.Num_Cli + " - " + c.Nom_cli + " " + c.Prenom_cli;
                    }
                };

                comboBoxClient.SelectedIndex = -1; // Aucune sélection par défaut
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des clients : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Initialiser le tableau d'achat (panier)
        private void InitialiserTableauAchat()
        {
            dataGridViewAchat.AutoGenerateColumns = false;
            dataGridViewAchat.Rows.Clear();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FRML_Detail_Vente_Load(object sender, EventArgs e)
        {
            // Événement pour le double-clic sur les produits
            dataGridViewProduit.CellDoubleClick += dataGridViewProduit_CellDoubleClick;

            // Événement pour édition quantité dans le panier
            dataGridViewAchat.CellEndEdit += dataGridViewAchat_CellEndEdit;

            // Événement pour supprimer du panier
            dataGridViewAchat.KeyDown += dataGridViewAchat_KeyDown;
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            // Confirmer la fermeture si panier non vide
            if (listePanier.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Le panier contient des articles. Voulez-vous vraiment quitter sans enregistrer ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    return;
            }

            Close();
        }

        private void textRecherche_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string recherche = textRecherche.Text.ToLower().Trim();

                if (string.IsNullOrWhiteSpace(recherche))
                {
                    ChargerProduits();
                    return;
                }

                List<Produit> produits = ProduitDAO.GetAllProduits();
                dataGridViewProduit.Rows.Clear();

                var produitsFiltres = produits.Where(p =>
                    p.Ref_Prod.ToLower().Contains(recherche) ||
                    p.Nom_Prod.ToLower().Contains(recherche)
                ).ToList();

                foreach (var p in produitsFiltres)
                {
                    dataGridViewProduit.Rows.Add(
                        p.Ref_Prod,
                        p.Nom_Prod,
                        p.Qte_Prod,
                        p.Prix_decimal.ToString("N2")
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewProduit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBoxNom_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPrenom_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSexe_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxAdrs_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxVille_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEnregitrement_Click(object sender, EventArgs e)
        {
            // Validation
            if (comboBoxClient.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un client.",
                    "Client requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listePanier.Count == 0)
            {
                MessageBox.Show("Le panier est vide. Ajoutez des produits.",
                    "Panier vide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Créer la vente
                Vente vente = new Vente
                {
                    TOTAL_HT = totalGeneral,
                    Date_Vent = dateTimePicker1.Value,
                    Num_Cli = ((Client)comboBoxClient.SelectedItem).Num_Cli
                };

                // Enregistrer la vente et récupérer son ID
                int idVente = VenteDAO.Ajouter(vente);

                if (idVente > 0)
                {
                    // Enregistrer les détails
                    bool tousOk = true;
                    foreach (var detail in listePanier)
                    {
                        detail.id_Vent = idVente;

                        if (!DetailsVenteDAO.Ajouter(detail))
                        {
                            tousOk = false;
                            break;
                        }

                        // Mettre à jour le stock
                        Produit produit = ProduitDAO.GetProduitByRef(detail.Ref_Prod);
                        if (produit != null)
                        {
                            int nouvelleQte = produit.Qte_Prod - detail.Qte_Vent;
                            ProduitDAO.UpdateQuantite(detail.Ref_Prod, nouvelleQte);
                        }
                    }

                    if (tousOk)
                    {
                        MessageBox.Show("Vente enregistrée avec succès !\nNuméro de vente : " + idVente,
                            "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Réinitialiser le formulaire
                        ReinitialiserFormulaire();
                    }
                    else
                    {
                        MessageBox.Show("Erreur lors de l'enregistrement des détails.",
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'enregistrement de la vente.",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Réinitialiser le formulaire après enregistrement
        private void ReinitialiserFormulaire()
        {
            listePanier.Clear();
            ActualiserTableauAchat();
            comboBoxClient.SelectedIndex = -1;
            textBoxNom.Clear();
            textBoxPrenom.Clear();
            textBoxSexe.Clear();
            textBoxAdrs.Clear();
            textBoxVille.Clear();
            textBoxPhone.Clear();
            dateTimePicker1.Value = DateTime.Now;
            ChargerProduits();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewAchat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBoxClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxClient.SelectedIndex != -1)
            {
                Client client = comboBoxClient.SelectedItem as Client;

                if (client != null)
                {
                    textBoxNom.Text = client.Nom_cli;
                    textBoxPrenom.Text = client.Prenom_cli;
                    textBoxSexe.Text = client.Sexe;
                    textBoxAdrs.Text = client.Adr_cli;
                    textBoxVille.Text = client.Ville_cli;
                    textBoxPhone.Text = client.Tel_cli;
                }
            }
            else
            {
                // Vider les champs si aucune sélection
                textBoxNom.Clear();
                textBoxPrenom.Clear();
                textBoxSexe.Clear();
                textBoxAdrs.Clear();
                textBoxVille.Clear();
                textBoxPhone.Clear();
            }
        }

        // Double-clic sur un produit pour l'ajouter au panier
        private void dataGridViewProduit_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    string refProd = dataGridViewProduit.Rows[e.RowIndex].Cells[0].Value.ToString();
                    string nomProd = dataGridViewProduit.Rows[e.RowIndex].Cells[1].Value.ToString();
                    int qteStock = Convert.ToInt32(dataGridViewProduit.Rows[e.RowIndex].Cells[2].Value);
                    decimal prix = Convert.ToDecimal(dataGridViewProduit.Rows[e.RowIndex].Cells[3].Value);

                    // Vérifier le stock
                    if (qteStock <= 0)
                    {
                        MessageBox.Show("Ce produit est en rupture de stock.",
                            "Stock insuffisant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Demander la quantité à acheter
                    string input = Interaction.InputBox(
                        "Quantité à acheter (disponible : " + qteStock + ") :",
                        "Quantité",
                        "1");

                    if (string.IsNullOrWhiteSpace(input))
                        return;

                    int qteAcheter;
                    if (!int.TryParse(input, out qteAcheter) || qteAcheter <= 0)
                    {
                        MessageBox.Show("Quantité invalide.", "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (qteAcheter > qteStock)
                    {
                        MessageBox.Show("Quantité demandée supérieure au stock disponible.",
                            "Stock insuffisant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Vérifier si le produit existe déjà dans le panier
                    var existant = listePanier.FirstOrDefault(d => d.Ref_Prod == refProd);

                    if (existant != null)
                    {
                        // Mettre à jour la quantité
                        existant.Qte_Vent += qteAcheter;
                        existant.Total = existant.Qte_Vent * existant.Prix_Vente;
                    }
                    else
                    {
                        // Ajouter au panier
                        DetailsVente detail = new DetailsVente
                        {
                            Ref_Prod = refProd,
                            Nom_Prod = nomProd,
                            Qte_Vent = qteAcheter,
                            Prix_Vente = prix,
                            Total = qteAcheter * prix
                        };
                        listePanier.Add(detail);
                    }

                    // Rafraîchir le tableau d'achat
                    ActualiserTableauAchat();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'ajout : " + ex.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Actualiser le tableau d'achat (panier)
        private void ActualiserTableauAchat()
        {
            dataGridViewAchat.Rows.Clear();
            totalGeneral = 0;

            foreach (var detail in listePanier)
            {
                dataGridViewAchat.Rows.Add(
                    detail.Ref_Prod,
                    detail.Nom_Prod,
                    detail.Qte_Vent,
                    detail.Prix_Vente.ToString("N2"),
                    detail.Total.ToString("N2")
                );

                totalGeneral += detail.Total;
            }

            // Afficher le total (si vous avez un label pour le total)
            // labelTotal.Text = "Total : " + totalGeneral.ToString("N2") + " Ar";
        }

        // Modifier la quantité dans le panier
        private void dataGridViewAchat_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2 && e.RowIndex >= 0) // Colonne Quantite
            {
                try
                {
                    string refProd = dataGridViewAchat.Rows[e.RowIndex].Cells[0].Value.ToString();
                    int nouvelleQte = Convert.ToInt32(dataGridViewAchat.Rows[e.RowIndex].Cells[2].Value);

                    if (nouvelleQte <= 0)
                    {
                        MessageBox.Show("La quantité doit être supérieure à 0.",
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ActualiserTableauAchat();
                        return;
                    }

                    // Mettre à jour dans le panier
                    var detail = listePanier.FirstOrDefault(d => d.Ref_Prod == refProd);
                    if (detail != null)
                    {
                        detail.Qte_Vent = nouvelleQte;
                        detail.Total = detail.Qte_Vent * detail.Prix_Vente;
                        ActualiserTableauAchat();
                    }
                }
                catch
                {
                    MessageBox.Show("Quantité invalide.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ActualiserTableauAchat();
                }
            }
        }

        // Supprimer un produit du panier (clic droit ou touche Suppr)
        private void dataGridViewAchat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dataGridViewAchat.SelectedRows.Count > 0)
            {
                string refProd = dataGridViewAchat.SelectedRows[0].Cells[0].Value.ToString();

                var detail = listePanier.FirstOrDefault(d => d.Ref_Prod == refProd);
                if (detail != null)
                {
                    listePanier.Remove(detail);
                    ActualiserTableauAchat();
                }
            }
        }

        private void textRecherche_Enter(object sender, EventArgs e)
        {
            if (textRecherche.Text == "Recherche")
            {
                textRecherche.Text = "";
                textRecherche.ForeColor = Color.Black;
            }
        }

        private void textRecherche_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textRecherche.Text))
            {
                textRecherche.Text = "Recherche";
                textRecherche.ForeColor = Color.Black;
                ChargerProduits(); // Recharger après ajout
            }
        }
    }
}
