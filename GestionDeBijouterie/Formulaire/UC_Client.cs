using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeBijouterie.Data_Access_Object;
using GestionDeBijouterie.Class;
using System.Windows.Forms;


namespace GestionDeBijouterie.Formulaire
{
    public partial class UC_Client : UserControl
    {
        private static UC_Client UserClient;
            //Creer un instance pour le UC
        public static UC_Client Instance
        {
            get
            {
                if (UserClient == null)
                {
                    UserClient = new UC_Client();
                }
                return UserClient;
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        public UC_Client()
        {
            InitializeComponent();
            ChargerClients();
        }

        private void ChargerClients()
        {
            try
            {
                // Empêche la génération automatique des colonnes (on garde seulement celles que tu as créées)
                dataGridViewClient.AutoGenerateColumns = false;

                // Récupère la liste des clients depuis le DAO
                List<Client> clients = ClientDAO.GetAllClients();

                // Nettoie l'ancien contenu
                dataGridViewClient.Rows.Clear();

                // Remplit le DataGridView
                foreach (var c in clients)
                {
                    dataGridViewClient.Rows.Add(false, // colonne "Select" (case à cocher)
                                                c.Num_Cli,
                                                c.Nom_cli,
                                                c.Prenom_cli,
                                                c.Sexe,
                                                c.Adr_cli,
                                                c.Ville_cli,
                                                c.Tel_cli);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des clients : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Recherche en temps réel
        private void textRecherche_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string recherche = textRecherche.Text.ToLower().Trim();

                if (string.IsNullOrWhiteSpace(recherche) || recherche == "recherche")
                {
                    ChargerClients();
                    return;
                }

                dataGridViewClient.AutoGenerateColumns = false;
                List<Client> clients = ClientDAO.GetAllClients();
                dataGridViewClient.Rows.Clear();

                var clientsFiltres = clients.Where(c =>
                    c.Nom_cli.ToLower().Contains(recherche) ||
                    c.Prenom_cli.ToLower().Contains(recherche) ||
                    c.Tel_cli.Contains(recherche) ||
                    c.Ville_cli.ToLower().Contains(recherche)
                ).ToList();

                foreach (var c in clientsFiltres)
                {
                    dataGridViewClient.Rows.Add(false,
                                                c.Num_Cli,
                                                c.Nom_cli,
                                                c.Prenom_cli,
                                                c.Sexe,
                                                c.Adr_cli,
                                                c.Ville_cli,
                                                c.Tel_cli);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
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
                ChargerClients(); // Recharger après ajout
            }
        }

        private void btnAjout_Click(object sender, EventArgs e)
        {
            //afficher une autre formualire
            FRML_Ajout_Modif_Client frmlAM = new FRML_Ajout_Modif_Client();
            frmlAM.ShowDialog();
            ChargerClients();
        }

        private void btnModifi_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une ligne est sélectionnée
            if (dataGridViewClient.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un client à modifier.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Récupérer le numéro du client sélectionné
                int numCli = Convert.ToInt32(dataGridViewClient.SelectedRows[0].Cells["Num_Cli"].Value);

                // Récupérer les données complètes du client
                Client client = ClientDAO.GetClientByNum(numCli);

                if (client == null)
                {
                    MessageBox.Show("Client introuvable.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Ouvrir le formulaire de modification
                FRML_Ajout_Modif_Client frmlAM = new FRML_Ajout_Modif_Client();
                frmlAM.LblTitre.Text = "Modifier Client";
                frmlAM.BtnActualise.Visible = false;
                frmlAM.BtnEnregistre.Text = "Modifier";

                // Remplir les champs avec les données du client
                frmlAM.ClientAModifier = client;
                frmlAM.ChargerDonneesClient();

                frmlAM.ShowDialog();
                ChargerClients(); // Recharger après modification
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
                dataGridViewClient.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dataGridViewClient_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Sélectionner la ligne complète au clic
            if (e.RowIndex >= 0)
            {
                dataGridViewClient.Rows[e.RowIndex].Selected = true;
            }
        }

        private void UC_Client_Load(object sender, EventArgs e)
        {
            ChargerClients(); // Dès que le UC s’affiche, on charge la liste
        }

        private void btnSup_Click(object sender, EventArgs e)
        {
            // Compter combien de lignes sont cochées
            int nbSelectionnes = 0;
            List<int> idsASupprimer = new List<int>();

            foreach (DataGridViewRow row in dataGridViewClient.Rows)
            {
                if (row.Cells[0].Value != null && (bool)row.Cells[0].Value == true)
                {
                    nbSelectionnes++;
                    idsASupprimer.Add(Convert.ToInt32(row.Cells["Num_Cli"].Value));
                }
            }

            if (nbSelectionnes == 0)
            {
                MessageBox.Show("Veuillez cocher au moins un client à supprimer.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment supprimer " + nbSelectionnes + "client(s) ?\nCette action est irréversible.",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int nbSupprimes = 0;
                int nbEchecs = 0;

                foreach (int id in idsASupprimer)
                {
                    if (ClientDAO.Supprimer(id))
                        nbSupprimes++;
                    else
                        nbEchecs++;
                }

                if (nbSupprimes > 0)
                {
                    MessageBox.Show(+ nbSupprimes +" client(s) supprimé(s) avec succès.",
                        "Suppression réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (nbEchecs > 0)
                {
                    MessageBox.Show( + nbEchecs +" client(s) n'ont pas pu être supprimé(s).",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                ChargerClients();
            }
        }
    }
}
