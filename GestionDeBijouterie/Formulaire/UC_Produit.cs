using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionDeBijouterie.Data_Access_Object;
using GestionDeBijouterie.Class;

namespace GestionDeBijouterie.Formulaire
{
    public partial class UC_Produit : UserControl
    {
        private static UC_Produit UserProduit;

        //Creer un instance pour le UC
        public static UC_Produit Instance
        {
            get
            {
                if (UserProduit == null)
                {
                    UserProduit = new UC_Produit();
                }
                return UserProduit;
            }
        }

        public UC_Produit()
        {
            InitializeComponent();
        }

        private void ChargerProduits()
        {
            try
            {
                dataGridViewProduit.AutoGenerateColumns = false;
                List<Produit> produits = ProduitDAO.GetAllProduits();

                dataGridViewProduit.Rows.Clear();

                foreach (var p in produits)
                {
                    // Récupérer le nom du fournisseur
                    Fournisseur f = FournisseurDAO.GetFournisseurByNum(p.Num_Frms);
                    string nomFournisseur = f != null ? f.Nom_Frms : "N/A";

                    dataGridViewProduit.Rows.Add(
                        false,              // Select
                        p.Ref_Prod,
                        p.Nom_Prod,
                        p.Type_Prod,
                        p.Caract_Prod,
                        p.Qte_Prod,
                        p.Prix_decimal.ToString("N2") + " Ar",
                        nomFournisseur
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Méthode publique pour rafraîchir depuis l'extérieur
        public void RefreshData()
        {
            ChargerProduits();
        }
        private void btnAjout_Click(object sender, EventArgs e)
        {
            //afficher une autre formualire
            Formulaire.FRML_Ajout_Modif_Produit frmlAMPro = new Formulaire.FRML_Ajout_Modif_Produit();
            frmlAMPro.ShowDialog();
            ChargerProduits(); // Recharger après fermeture
        }

        private void textRecherche_Enter(object sender, EventArgs e)
        {
            if (textRecherche.Text == "Recherche")
            {
                textRecherche.Text = "";
                textRecherche.ForeColor = Color.Black;
            }
        }

        private void btnModifi_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une ligne est sélectionnée
            if (dataGridViewProduit.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un produit à modifier.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Récupérer la référence du produit sélectionné
                string refProd = dataGridViewProduit.SelectedRows[0].Cells["Ref_Prod"].Value.ToString();

                // Récupérer les données complètes du produit
                Produit produit = ProduitDAO.GetProduitByRef(refProd);

                if (produit == null)
                {
                    MessageBox.Show("Produit introuvable.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Ouvrir le formulaire de modification
                FRML_Ajout_Modif_Produit frmlAMPro = new FRML_Ajout_Modif_Produit();
                frmlAMPro.Label1.Text = "Modifier Produit";
                frmlAMPro.BtnActualise.Visible = false;
                frmlAMPro.BtnEnregistre.Text = "Modifier";

                // Remplir les champs avec les données du produit
                frmlAMPro.ProduitAModifier = produit;
                frmlAMPro.ChargerDonneesProduit();

                frmlAMPro.ShowDialog();
                ChargerProduits(); // Recharger après modification
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UC_Produit_Load(object sender, EventArgs e)
        {
            ChargerProduits();
        }

        private void dataGridViewProduit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Gérer le clic sur la case à cocher
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                dataGridViewProduit.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dataGridViewProduit_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Sélectionner la ligne complète au clic
            if (e.RowIndex >= 0)
            {
                dataGridViewProduit.Rows[e.RowIndex].Selected = true;
            }
        }

        private void btnSup_Click(object sender, EventArgs e)
        {
            // Compter combien de lignes sont cochées
            int nbSelectionnes = 0;
            List<string> refsASupprimer = new List<string>();

            foreach (DataGridViewRow row in dataGridViewProduit.Rows)
            {
                if (row.Cells[0].Value != null && (bool)row.Cells[0].Value == true)
                {
                    nbSelectionnes++;
                    refsASupprimer.Add(row.Cells["Ref_Prod"].Value.ToString());
                }
            }

            if (nbSelectionnes == 0)
            {
                MessageBox.Show("Veuillez cocher au moins un produit à supprimer.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment supprimer " + nbSelectionnes + " produit(s) ?\nCette action est irréversible.",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int nbSupprimes = 0;
                int nbEchecs = 0;

                foreach (string refProd in refsASupprimer)
                {
                    if (ProduitDAO.Supprimer(refProd))
                        nbSupprimes++;
                    else
                        nbEchecs++;
                }

                if (nbSupprimes > 0)
                {
                    MessageBox.Show(nbSupprimes + " produit(s) supprimé(s) avec succès.",
                        "Suppression réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (nbEchecs > 0)
                {
                    MessageBox.Show(nbEchecs + " produit(s) n'ont pas pu être supprimé(s).",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                ChargerProduits();
            }
        }

        private void textRecherche_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textRecherche.Text))
            {
                textRecherche.Text = "Recherche";
                textRecherche.ForeColor = Color.Black;
                ChargerProduits(); // Recharger la liste complète
            }
        }

        private void textRecherche_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string recherche = textRecherche.Text.ToLower().Trim();

                if (string.IsNullOrWhiteSpace(recherche) || recherche == "recherche")
                {
                    ChargerProduits();
                    return;
                }

                dataGridViewProduit.AutoGenerateColumns = false;
                List<Produit> produits = ProduitDAO.GetAllProduits();
                dataGridViewProduit.Rows.Clear();

                var produitsFiltres = produits.Where(p =>
                    p.Ref_Prod.ToLower().Contains(recherche) ||
                    p.Nom_Prod.ToLower().Contains(recherche) ||
                    p.Type_Prod.ToLower().Contains(recherche) ||
                    p.Caract_Prod.ToLower().Contains(recherche)
                ).ToList();

                foreach (var p in produitsFiltres)
                {
                    Fournisseur f = FournisseurDAO.GetFournisseurByNum(p.Num_Frms);
                    string nomFournisseur = f != null ? f.Nom_Frms : "N/A";

                    dataGridViewProduit.Rows.Add(
                        false,
                        p.Ref_Prod,
                        p.Nom_Prod,
                        p.Type_Prod,
                        p.Caract_Prod,
                        p.Qte_Prod,
                        p.Prix_decimal.ToString("N2"),
                        nomFournisseur
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
