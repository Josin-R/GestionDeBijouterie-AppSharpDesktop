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
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace GestionDeBijouterie.Formulaire
{
    public partial class UC_Vente : UserControl
    {
        private static UC_Vente UserVente;

        //Creer un instance pour le UC
        public static UC_Vente Instance
        {
            get
            {
                if (UserVente == null)
                {
                    UserVente = new UC_Vente();
                }
                return UserVente;
            }
        }

        public UC_Vente()
        {
            InitializeComponent();
        }

        // Charger toutes les ventes dans le tableau
        private void ChargerVentes()
        {
            try
            {
                dataGridViewVente.AutoGenerateColumns = false;
                List<Vente> ventes = VenteDAO.GetAllVentes();

                dataGridViewVente.Rows.Clear();

                foreach (var v in ventes)
                {
                    // Récupérer le nom du client
                    Client client = ClientDAO.GetClientByNum(v.Num_Cli);
                    string nomClient = client != null ?
                        client.Num_Cli + " - " + client.Nom_cli + " " + client.Prenom_cli :
                        "Client " + v.Num_Cli;

                    dataGridViewVente.Rows.Add(
                        false,              // Checkbox Select
                        v.id_Vent,
                        v.Date_Vent.ToString("dd/MM/yyyy"),
                        nomClient,
                        v.TOTAL_HT.ToString("N2") + " Ar"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des ventes : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Méthode publique pour rafraîchir depuis l'extérieur
        public void RefreshData()
        {
            ChargerVentes();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void UC_Vente_Load(object sender, EventArgs e)
        {
            ChargerVentes();
        }

        private void btnAjout_Click(object sender, EventArgs e)
        {
            FRML_Detail_Vente frmlDetailVente = new FRML_Detail_Vente();
            frmlDetailVente.ShowDialog();
            ChargerVentes(); // Recharger après fermeture
        }

        private void btnAjout_Click_1(object sender, EventArgs e)
        {
            btnAjout_Click(sender, e);
        }

        private void dataGridViewVente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Gérer le clic sur la case à cocher
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                dataGridViewVente.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dataGridViewVente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Sélectionner la ligne complète au clic
            if (e.RowIndex >= 0)
            {
                dataGridViewVente.Rows[e.RowIndex].Selected = true;
            }
        }

        private void dataGridViewVente_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnVoirDetails_Click(sender, e);
            }
        }

        private void textRecherche_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string recherche = textRecherche.Text.ToLower().Trim();

                if (string.IsNullOrWhiteSpace(recherche))
                {
                    ChargerVentes();
                    return;
                }

                dataGridViewVente.AutoGenerateColumns = false;
                List<Vente> ventes = VenteDAO.GetAllVentes();
                dataGridViewVente.Rows.Clear();

                foreach (var v in ventes)
                {
                    Client client = ClientDAO.GetClientByNum(v.Num_Cli);
                    string nomClient = client != null ?
                        client.Nom_cli + " " + client.Prenom_cli : "";

                    // Filtrer par numéro de vente, date ou nom de client
                    if (v.id_Vent.ToString().Contains(recherche) ||
                        v.Date_Vent.ToString("dd/MM/yyyy").Contains(recherche) ||
                        nomClient.ToLower().Contains(recherche))
                    {
                        string clientDisplay = client != null ?
                            client.Num_Cli + " - " + client.Nom_cli + " " + client.Prenom_cli :
                            "Client " + v.Num_Cli;

                        dataGridViewVente.Rows.Add(
                            false,
                            v.id_Vent,
                            v.Date_Vent.ToString("dd/MM/yyyy"),
                            clientDisplay,
                            v.TOTAL_HT.ToString("N2") + " Ar"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVoirDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewVente.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une vente.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idVent = Convert.ToInt32(dataGridViewVente.SelectedRows[0].Cells["id_Vent"].Value);

                // Récupérer la vente et ses détails
                Vente vente = VenteDAO.GetVenteById(idVent);
                List<DetailsVente> details = DetailsVenteDAO.GetDetailsByVente(idVent);

                if (vente == null)
                {
                    MessageBox.Show("Vente introuvable.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Construire le message avec les détails
                Client client = ClientDAO.GetClientByNum(vente.Num_Cli);
                string message = "=== DÉTAILS DE LA VENTE ===\n\n";
                message += "Numéro : " + vente.id_Vent + "\n";
                message += "Date : " + vente.Date_Vent.ToString("dd/MM/yyyy HH:mm") + "\n";
                message += "Client : " + (client != null ? client.Nom_cli + " " + client.Prenom_cli : "N/A") + "\n\n";
                message += "--- PRODUITS ---\n";

                foreach (var d in details)
                {
                    message += d.Nom_Prod + " x " + d.Qte_Vent + " = " + d.Total.ToString("N2") + " Ar\n";
                }

                message += "\n--- TOTAL ---\n";
                message += "Total HT : " + vente.TOTAL_HT.ToString("N2") + " Ar";

                MessageBox.Show(message, "Détails de la vente #" + idVent,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImpression_Click(object sender, EventArgs e)
        {
            if (dataGridViewVente.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une vente à imprimer.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idVent = Convert.ToInt32(dataGridViewVente.SelectedRows[0].Cells["id_Vent"].Value);

                // Générer la facture PDF
                GestionDeBijouterie.Utilities.FacturePDF.GenererFacture(idVent);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                ChargerVentes(); // Recharger après ajout
            }
        }
    }
}
