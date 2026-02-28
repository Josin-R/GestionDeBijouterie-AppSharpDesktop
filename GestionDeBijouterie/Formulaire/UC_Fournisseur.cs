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
    public partial class UC_Fournisseur : UserControl
    {
        private static UC_Fournisseur UserFournisseur;
        //Creer un instance pour le UC
        public static UC_Fournisseur Instance
        {
            get
            {
                if (UserFournisseur == null)
                {
                    UserFournisseur = new UC_Fournisseur();
                }
                return UserFournisseur;
            }
        }

        public UC_Fournisseur()
        {
            InitializeComponent();
            ChargerFournisseurs();
        }

        private void ChargerFournisseurs()
        {
            try
            {
                // Empêche la génération automatique des colonnes (on garde seulement celles que tu as créées)
                dataGridViewFrns.AutoGenerateColumns = false;

                // Récupère la liste des Fournisseurs depuis le DAO
                List<Fournisseur> Fournisseurs = FournisseurDAO.GetAllFournisseurs();

                // Nettoie l'ancien contenu
                dataGridViewFrns.Rows.Clear();

                // Remplit le DataGridView
                foreach (var f in Fournisseurs)
                {
                    dataGridViewFrns.Rows.Add(false, // colonne "Select" (case à cocher)
                                                f.Num_Frms,
                                                f.Nom_Frms,
                                                f.Adr_Frms,
                                                f.Tel_Frms,
                                                f.Type_Frms);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des fournisseurs : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      

        private void btnAjout_Click(object sender, EventArgs e)
        {
                //afficher une autre formualire
            Formulaire.FRML_Ajout_Modif_Fournisseur frmlAMF = new Formulaire.FRML_Ajout_Modif_Fournisseur();
            frmlAMF.ShowDialog();
            ChargerFournisseurs();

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
            if (dataGridViewFrns.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un fournisseur à modifier.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int numFrms = Convert.ToInt32(dataGridViewFrns.SelectedRows[0].Cells["Num_Frms"].Value);
                Fournisseur fournisseur = FournisseurDAO.GetFournisseurByNum(numFrms);

                if (fournisseur == null)
                {
                    MessageBox.Show("Fournisseur introuvable.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                FRML_Ajout_Modif_Fournisseur frmlAMFor = new FRML_Ajout_Modif_Fournisseur();
                frmlAMFor.Label1.Text = "Modifier Fournisseur";
                frmlAMFor.BtnActualise.Visible = false;
                frmlAMFor.BtnEnregistre.Text = "Modifier";
                frmlAMFor.FournisseurAModifier = fournisseur;
                frmlAMFor.ChargerDonneesFournisseur();
                frmlAMFor.ShowDialog();
                ChargerFournisseurs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UC_Fournisseur_Load(object sender, EventArgs e)
        {
            ChargerFournisseurs();
        }

        private void textRecherche_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textRecherche.Text))
            {
                textRecherche.Text = "Recherche";
                textRecherche.ForeColor = Color.Black;
            }
        }

        private void dataGridViewFrns_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Gérer le clic sur la case à cocher
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                dataGridViewFrns.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dataGridViewFrns_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Sélectionner la ligne complète au clic
            if (e.RowIndex >= 0)
            {
                dataGridViewFrns.Rows[e.RowIndex].Selected = true;
            }
        }

        private void btnSup_Click(object sender, EventArgs e)
        {
            int nbSelectionnes = 0;
            List<int> idsASupprimer = new List<int>();

            foreach (DataGridViewRow row in dataGridViewFrns.Rows)
            {
                if (row.Cells[0].Value != null && (bool)row.Cells[0].Value == true)
                {
                    nbSelectionnes++;
                    idsASupprimer.Add(Convert.ToInt32(row.Cells["Num_Frms"].Value));
                }
            }

            if (nbSelectionnes == 0)
            {
                MessageBox.Show("Veuillez cocher au moins un fournisseur à supprimer.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment supprimer " + nbSelectionnes + " fournisseur(s) ?\nCette action est irréversible.",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int nbSupprimes = 0;
                int nbEchecs = 0;

                foreach (int id in idsASupprimer)
                {
                    if (FournisseurDAO.Supprimer(id))
                        nbSupprimes++;
                    else
                        nbEchecs++;
                }

                if (nbSupprimes > 0)
                {
                    MessageBox.Show( + nbSupprimes + " fournisseur(s) supprimé(s) avec succès.",
                        "Suppression réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (nbEchecs > 0)
                {
                    MessageBox.Show( + nbEchecs +" fournisseur(s) n'ont pas pu être supprimé(s).",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                ChargerFournisseurs();
            }
        }

        private void textRecherche_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string recherche = textRecherche.Text.ToLower().Trim();

                if (string.IsNullOrWhiteSpace(recherche) || recherche == "recherche")
                {
                    ChargerFournisseurs();
                    return;
                }

                dataGridViewFrns.AutoGenerateColumns = false;
                List<Fournisseur> fournisseurs = FournisseurDAO.GetAllFournisseurs();
                dataGridViewFrns.Rows.Clear();

                var fournisseursFiltres = fournisseurs.Where(f =>
                    f.Nom_Frms.ToLower().Contains(recherche) ||
                    f.Tel_Frms.Contains(recherche) ||
                    f.Adr_Frms.ToLower().Contains(recherche) ||
                    f.Type_Frms.ToLower().Contains(recherche)
                ).ToList();

                foreach (var f in fournisseursFiltres)
                {
                    dataGridViewFrns.Rows.Add(false,
                                                f.Num_Frms,
                                                f.Nom_Frms,
                                                f.Adr_Frms,
                                                f.Tel_Frms,
                                                f.Type_Frms);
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
