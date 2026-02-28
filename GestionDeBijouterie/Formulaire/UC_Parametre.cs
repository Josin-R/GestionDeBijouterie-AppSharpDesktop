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
    public partial class UC_Parametre : UserControl
    {
        private static UC_Parametre UserParametre;
        //Creer un instance pour le UC
        public static UC_Parametre Instance
        {
            get
            {
                if (UserParametre == null)
                {
                    UserParametre = new UC_Parametre();
                }
                return UserParametre;
            }
        }

        public UC_Parametre()
        {
            InitializeComponent();
            dataGridViewPrmtre.CellClick += dataGridViewPrmtre_CellClick;
            ChargerUtilisateur();
        }

        private void ChargerUtilisateur()
        {
            try
            {
                // Empêche la génération automatique des colonnes (on garde seulement celles que tu as créées)
                dataGridViewPrmtre.AutoGenerateColumns = false;

                // Récupère la liste des Fournisseurs depuis le DAO
                List<Utilisateur> Utilisateurs = UtilisateurDAO.GetAllUtilisateurs();

                // Nettoie l'ancien contenu
                dataGridViewPrmtre.Rows.Clear();

                // Remplit le DataGridView
                foreach (var u in Utilisateurs)
                {
                    dataGridViewPrmtre.Rows.Add(false, // colonne "Select" (case à cocher)
                                                u.id_UTIL,
                                                u.Nom_UTIL,
                                                u.Mdp_UTIL);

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
            Formulaire.FRML_Ajout_Modif_Parametre frmlAMPa = new Formulaire.FRML_Ajout_Modif_Parametre();
            frmlAMPa.ShowDialog();
            ChargerUtilisateur();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textRecherche_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string recherche = textRecherche.Text.ToLower().Trim();

                if (string.IsNullOrWhiteSpace(recherche) || recherche == "recherche")
                {
                    ChargerUtilisateur();
                    return;
                }

                dataGridViewPrmtre.AutoGenerateColumns = false;
                List<Utilisateur> utilisateurs = UtilisateurDAO.GetAllUtilisateurs();
                dataGridViewPrmtre.Rows.Clear();

                var utilisateursFiltres = utilisateurs.Where(u =>
                    u.Nom_UTIL.ToLower().Contains(recherche) ||
                    u.id_UTIL.ToString().Contains(recherche)
                ).ToList();

                foreach (var u in utilisateursFiltres)
                {
                    dataGridViewPrmtre.Rows.Add(
                        false,
                        u.id_UTIL,
                        u.Nom_UTIL,
                        u.Mdp_UTIL
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnSup_Click(object sender, EventArgs e)
        {
            // Compter combien de lignes sont cochées
            int nbSelectionnes = 0;
            List<int> idsASupprimer = new List<int>();

            foreach (DataGridViewRow row in dataGridViewPrmtre.Rows)
            {
                if (row.Cells[0].Value != null && (bool)row.Cells[0].Value == true)
                {
                    nbSelectionnes++;
                    idsASupprimer.Add(Convert.ToInt32(row.Cells["id_UTIL"].Value));
                }
            }

            if (nbSelectionnes == 0)
            {
                MessageBox.Show("Veuillez cocher au moins un utilisateur à supprimer.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment supprimer {nbSelectionnes} utilisateur(s) ?\nCette action est irréversible.",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int nbSupprimes = 0;
                int nbEchecs = 0;

                foreach (int id in idsASupprimer)
                {
                    if (UtilisateurDAO.Supprimer(id))
                        nbSupprimes++;
                    else
                        nbEchecs++;
                }

                if (nbSupprimes > 0)
                {
                    MessageBox.Show("{nbSupprimes} utilisateur(s) supprimé(s) avec succès.",
                        "Suppression réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (nbEchecs > 0)
                {
                    MessageBox.Show("{nbEchecs} utilisateur(s) n'ont pas pu être supprimé(s).",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                ChargerUtilisateur();
            }
        }

        private void btnModifi_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une ligne est sélectionnée
            if (dataGridViewPrmtre.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur à modifier.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Récupérer l'ID de l'utilisateur sélectionné
                int idUtil = Convert.ToInt32(dataGridViewPrmtre.SelectedRows[0].Cells["id_UTIL"].Value);

                // Créer l'objet Utilisateur à partir de la ligne sélectionnée
                Utilisateur utilisateur = new Utilisateur
                {
                    id_UTIL = idUtil,
                    Nom_UTIL = dataGridViewPrmtre.SelectedRows[0].Cells["Nom_UTIL"].Value.ToString(),
                    Mdp_UTIL = dataGridViewPrmtre.SelectedRows[0].Cells["Mdp_UTIL"].Value.ToString()
                };

                // Ouvrir le formulaire de modification
                FRML_Ajout_Modif_Parametre frmlAMPar = new FRML_Ajout_Modif_Parametre();
                frmlAMPar.Label1.Text = "Modifier Utilisateur";
                frmlAMPar.BtnActualise.Visible = false;
                frmlAMPar.BtnEnregistre.Text = "Modifier";

                // Passer l'utilisateur et charger les données
                frmlAMPar.UtilisateurAModifier = utilisateur;
                frmlAMPar.ChargerDonneesUtilisateur();

                frmlAMPar.ShowDialog();
                ChargerUtilisateur(); // Recharger après modification
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewClient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Gérer le clic sur la case à cocher
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                dataGridViewPrmtre.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void textRecherche_Leave(object sender, EventArgs e)
        {
            if (textRecherche.Text == "Recherche")
            {
                textRecherche.Text = "";
                textRecherche.ForeColor = Color.Black;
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

        private void UC_Parametre_Load(object sender, EventArgs e)
        {
            ChargerUtilisateur();
        }

        private void dataGridViewPrmtre_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Sélectionner la ligne complète au clic
            if (e.RowIndex >= 0)
            {
                dataGridViewPrmtre.Rows[e.RowIndex].Selected = true;
            }
        }
    }
}
