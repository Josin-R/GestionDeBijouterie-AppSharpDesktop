using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;
using GestionDeBijouterie.Data_Access_Object;
using GestionDeBijouterie.Class;

namespace GestionDeBijouterie.Formulaire
{
    public partial class UC_Statistique : UserControl
    {
        private static UC_Statistique UserStatistique;
        private Chart chartStatistique;

        private System.Windows.Forms.Panel panelChart;

        //Creer un instance pour le UC
        public static UC_Statistique Instance
        {
            get
            {
                if (UserStatistique == null)
                {
                    UserStatistique = new UC_Statistique();
                }
                return UserStatistique;
            }
        }

        public UC_Statistique()
        {
            InitializeComponent();
            InitialiserChart();
        }

        private void InitialiserChart()
        {
            // CRÉER LE PANEL D'ABORD (c'est ça qui manquait !)
            panelChart = new System.Windows.Forms.Panel();
            panelChart.Location = new System.Drawing.Point(0, 100); // 100px du haut pour les boutons
            panelChart.Size = new System.Drawing.Size(this.Width, 400); // HAUTEUR RÉDUITE px
            panelChart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            panelChart.BackColor = Color.White;
            panelChart.BorderStyle = BorderStyle.FixedSingle;

            // Ajouter le panel au UserControl
            this.Controls.Add(panelChart);
            
            // Créer le Chart
            chartStatistique = new Chart();
            chartStatistique.Dock = DockStyle.Fill;
            chartStatistique.BackColor = Color.White;

            // Ajouter une ChartArea
            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.BackColor = Color.White;
            chartArea.BorderColor = Color.Gray;
            chartArea.BorderWidth = 1;
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisX.LabelStyle.Font = new Font("Arial", 9);
            chartArea.AxisY.LabelStyle.Font = new Font("Arial", 9);
            chartStatistique.ChartAreas.Add(chartArea);

            // Ajouter une légende
            Legend legend = new Legend("MainLegend");
            legend.Docking = Docking.Top;
            legend.Alignment = StringAlignment.Center;
            legend.Font = new Font("Arial", 10, FontStyle.Bold);
            chartStatistique.Legends.Add(legend);

            // Ajouter le chart au panel (vous devez avoir un panel dans votre interface)
            // Si vous n'avez pas de panel, ajoutez-le directement au UserControl
            /*if (panelChart != null)
            {
                panelChart.Controls.Add(chartStatistique);
            }
            else
            {
                this.Controls.Add(chartStatistique);
            }*/

            // Ajouter le chart au panel
            panelChart.Controls.Add(chartStatistique);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void UC_Statistique_Load(object sender, EventArgs e)
        {
            // Afficher par défaut les statistiques du jour
            AfficherStatistiquesJour();
        }

        private void btnStatJour_Click(object sender, EventArgs e)
        {
            AfficherStatistiquesJour();
        }

        private void AfficherStatistiquesJour()
        {
            try
            {
                chartStatistique.Series.Clear();
                chartStatistique.Titles.Clear();

                // Titre
                Title titre = new Title("Statistiques des Ventes - Aujourd'hui (" + DateTime.Now.ToString("dd/MM/yyyy") + ")");
                titre.Font = new Font("Arial", 14, FontStyle.Bold);
                titre.ForeColor = Color.FromArgb(41, 128, 185);
                chartStatistique.Titles.Add(titre);

                // Récupérer les ventes du jour
                List<Vente> toutesVentes = VenteDAO.GetAllVentes();
                var ventesJour = toutesVentes.Where(v => v.Date_Vent.Date == DateTime.Now.Date).ToList();

                if (ventesJour.Count == 0)
                {
                    AfficherMessageAucuneVente("Aucune vente aujourd'hui.");
                    return;
                }

                // Série pour les ventes
                Series series = new Series("Montant des ventes");
                series.ChartType = SeriesChartType.Column;
                series.Color = Color.FromArgb(52, 152, 219);
                series.BorderWidth = 2;
                series.IsValueShownAsLabel = true;
                series.Font = new Font("Arial", 9, FontStyle.Bold);

                // Regrouper par heure
                var ventesParHeure = ventesJour
                    .GroupBy(v => v.Date_Vent.Hour)
                    .OrderBy(g => g.Key)
                    .Select(g => new
                    {
                        Heure = g.Key + "h",
                        Total = g.Sum(v => v.TOTAL_HT)
                    })
                    .ToList();

                foreach (var item in ventesParHeure)
                {
                    series.Points.AddXY(item.Heure, item.Total);
                }

                chartStatistique.Series.Add(series);

                // Axe Y - Format monétaire
                chartStatistique.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
                chartStatistique.ChartAreas[0].AxisY.Title = "Montant (Ar)";
                chartStatistique.ChartAreas[0].AxisX.Title = "Heure";

                // Afficher le total du jour
                decimal totalJour = ventesJour.Sum(v => v.TOTAL_HT);
                Title sousTitre = new Title("Total du jour : " + totalJour.ToString("N2") + " Ar");
                sousTitre.Font = new Font("Arial", 12, FontStyle.Bold);
                sousTitre.ForeColor = Color.Green;
                sousTitre.Docking = Docking.Bottom;
                chartStatistique.Titles.Add(sousTitre);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Afficher un message quand il n'y a pas de ventes
        private void AfficherMessageAucuneVente(string message)
        {
            chartStatistique.Series.Clear();

            Series series = new Series("Aucune donnée");
            series.ChartType = SeriesChartType.Column;
            series.Points.AddXY("Aucune vente", 0);
            chartStatistique.Series.Add(series);

            Title titre = new Title(message);
            titre.Font = new Font("Arial", 14, FontStyle.Bold);
            titre.ForeColor = Color.Gray;
            chartStatistique.Titles.Add(titre);
        }

        // Méthode pour exporter les statistiques
        private void btnExporterStat_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Image PNG|*.png|Image JPEG|*.jpg";
                saveDialog.Title = "Exporter les statistiques";
                saveDialog.FileName = "Statistiques_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    chartStatistique.SaveImage(saveDialog.FileName, ChartImageFormat.Png);
                    MessageBox.Show("Statistiques exportées avec succès !",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'export : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Statistiques avancées - Top produits vendus
        private void btnTopProduits_Click(object sender, EventArgs e)
        {
            try
            {
                chartStatistique.Series.Clear();
                chartStatistique.Titles.Clear();

                // Titre
                Title titre = new Title("Top 10 des Produits les Plus Vendus");
                titre.Font = new Font("Arial", 14, FontStyle.Bold);
                titre.ForeColor = Color.FromArgb(39, 174, 96);
                chartStatistique.Titles.Add(titre);

                // Récupérer toutes les ventes
                List<Vente> toutesVentes = VenteDAO.GetAllVentes();
                List<DetailsVente> tousDetails = new List<DetailsVente>();

                foreach (var vente in toutesVentes)
                {
                    var details = DetailsVenteDAO.GetDetailsByVente(vente.id_Vent);
                    tousDetails.AddRange(details);
                }

                if (tousDetails.Count == 0)
                {
                    AfficherMessageAucuneVente("Aucune donnée disponible.");
                    return;
                }

                // Regrouper par produit et prendre le top 10
                var topProduits = tousDetails
                    .GroupBy(d => new { d.Ref_Prod, d.Nom_Prod })
                    .Select(g => new
                    {
                        Produit = g.Key.Nom_Prod,
                        QuantiteVendue = g.Sum(d => d.Qte_Vent),
                        ChiffreAffaires = g.Sum(d => d.Total)
                    })
                    .OrderByDescending(p => p.QuantiteVendue)
                    .Take(10)
                    .ToList();

                // Série pour les quantités
                Series seriesQte = new Series("Quantité vendue");
                seriesQte.ChartType = SeriesChartType.Bar;
                seriesQte.Color = Color.FromArgb(46, 204, 113);
                seriesQte.IsValueShownAsLabel = true;
                seriesQte.Font = new Font("Arial", 9, FontStyle.Bold);

                foreach (var item in topProduits)
                {
                    DataPoint point = new DataPoint();
                    point.SetValueXY(item.Produit, item.QuantiteVendue);
                    point.Label = item.QuantiteVendue.ToString();
                    point.ToolTip = item.Produit + "\nQuantité: " + item.QuantiteVendue + "\nCA: " + item.ChiffreAffaires.ToString("N2") + " Ar";
                    seriesQte.Points.Add(point);
                }

                chartStatistique.Series.Add(seriesQte);

                // Configuration des axes
                chartStatistique.ChartAreas[0].AxisX.Title = "Produits";
                chartStatistique.ChartAreas[0].AxisY.Title = "Quantité vendue";
                chartStatistique.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Comparaison avec le mois précédent
        private void btnComparaison_Click(object sender, EventArgs e)
        {
            try
            {
                chartStatistique.Series.Clear();
                chartStatistique.Titles.Clear();

                int moisActuel = DateTime.Now.Month;
                int moisPrecedent = moisActuel == 1 ? 12 : moisActuel - 1;
                int anneeActuelle = DateTime.Now.Year;
                int anneePrecedente = moisActuel == 1 ? anneeActuelle - 1 : anneeActuelle;

                // Titre
                Title titre = new Title("Comparaison des Ventes");
                titre.Font = new Font("Arial", 14, FontStyle.Bold);
                titre.ForeColor = Color.FromArgb(41, 128, 185);
                chartStatistique.Titles.Add(titre);

                // Récupérer les ventes
                List<Vente> toutesVentes = VenteDAO.GetAllVentes();
                
                var ventesMoisActuel = toutesVentes
                    .Where(v => v.Date_Vent.Month == moisActuel && v.Date_Vent.Year == anneeActuelle)
                    .ToList();

                var ventesMoisPrecedent = toutesVentes
                    .Where(v => v.Date_Vent.Month == moisPrecedent && v.Date_Vent.Year == anneePrecedente)
                    .ToList();

                // Série pour le graphique
                Series series = new Series("Chiffre d'affaires");
                series.ChartType = SeriesChartType.Column;
                series.IsValueShownAsLabel = true;
                series.Font = new Font("Arial", 10, FontStyle.Bold);

                decimal totalMoisPrecedent = ventesMoisPrecedent.Sum(v => v.TOTAL_HT);
                decimal totalMoisActuel = ventesMoisActuel.Sum(v => v.TOTAL_HT);

                string nomMoisPrecedent = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(moisPrecedent);
                string nomMoisActuel = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(moisActuel);

                DataPoint point1 = new DataPoint();
                point1.SetValueXY(nomMoisPrecedent, totalMoisPrecedent);
                point1.Color = Color.FromArgb(149, 165, 166);
                point1.Label = totalMoisPrecedent.ToString("N0");
                series.Points.Add(point1);

                DataPoint point2 = new DataPoint();
                point2.SetValueXY(nomMoisActuel, totalMoisActuel);
                point2.Color = totalMoisActuel >= totalMoisPrecedent ? 
                    Color.FromArgb(39, 174, 96) : Color.FromArgb(231, 76, 60);
                point2.Label = totalMoisActuel.ToString("N0");
                series.Points.Add(point2);

                chartStatistique.Series.Add(series);

                // Calcul de l'évolution
                decimal evolution = totalMoisPrecedent > 0 ? 
                    ((totalMoisActuel - totalMoisPrecedent) / totalMoisPrecedent) * 100 : 0;

                string texteEvolution = evolution > 0 ? 
                    "Évolution : +" + evolution.ToString("N2") + " %" :
                    "Évolution : " + evolution.ToString("N2") + " %";

                Title sousTitre = new Title(texteEvolution);
                sousTitre.Font = new Font("Arial", 12, FontStyle.Bold);
                sousTitre.ForeColor = evolution >= 0 ? Color.Green : Color.Red;
                sousTitre.Docking = Docking.Bottom;
                chartStatistique.Titles.Add(sousTitre);

                chartStatistique.ChartAreas[0].AxisY.Title = "Chiffre d'affaires (Ar)";
                chartStatistique.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStatMois_Click(object sender, EventArgs e)
        {
            AfficherStatistiquesMois();
        }

        private void AfficherStatistiquesMois()
        {
            try
            {
                chartStatistique.Series.Clear();
                chartStatistique.Titles.Clear();

                int moisActuel = DateTime.Now.Month;
                int anneeActuelle = DateTime.Now.Year;
                string nomMois = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(moisActuel);

                // Titre
                Title titre = new Title("Statistiques des Ventes - " + nomMois + " " + anneeActuelle);
                titre.Font = new Font("Arial", 14, FontStyle.Bold);
                titre.ForeColor = Color.FromArgb(155, 89, 182);
                chartStatistique.Titles.Add(titre);

                // Récupérer les ventes du mois
                List<Vente> toutesVentes = VenteDAO.GetAllVentes();
                var ventesMois = toutesVentes
                    .Where(v => v.Date_Vent.Month == moisActuel && v.Date_Vent.Year == anneeActuelle)
                    .ToList();

                if (ventesMois.Count == 0)
                {
                    AfficherMessageAucuneVente("Aucune vente ce mois-ci.");
                    return;
                }

                // Série pour les ventes - Graphique en courbe
                Series series = new Series("Chiffre d'affaires");
                series.ChartType = SeriesChartType.SplineArea;
                series.Color = Color.FromArgb(100, 155, 89, 182);
                series.BorderColor = Color.FromArgb(155, 89, 182);
                series.BorderWidth = 3;
                series.IsValueShownAsLabel = true;
                series.Font = new Font("Arial", 8, FontStyle.Bold);

                // Regrouper par jour
                var ventesParJour = ventesMois
                    .GroupBy(v => v.Date_Vent.Day)
                    .OrderBy(g => g.Key)
                    .Select(g => new
                    {
                        Jour = g.Key,
                        Total = g.Sum(v => v.TOTAL_HT),
                        NbVentes = g.Count()
                    })
                    .ToList();

                foreach (var item in ventesParJour)
                {
                    DataPoint point = new DataPoint();
                    point.SetValueXY(item.Jour, item.Total);
                    point.Label = item.Total.ToString("N0");
                    point.ToolTip = "Jour " + item.Jour + "\nCA: " + item.Total.ToString("N2") + " Ar\nNombre de ventes: " + item.NbVentes;
                    series.Points.Add(point);
                }

                chartStatistique.Series.Add(series);

                // Axe Y - Format monétaire
                chartStatistique.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
                chartStatistique.ChartAreas[0].AxisY.Title = "Chiffre d'affaires (Ar)";
                chartStatistique.ChartAreas[0].AxisX.Title = "Jour du mois";
                chartStatistique.ChartAreas[0].AxisX.Interval = 1;

                // Afficher le total du mois
                decimal totalMois = ventesMois.Sum(v => v.TOTAL_HT);
                int nbVentesMois = ventesMois.Count;
                Title sousTitre = new Title("Total du mois : " + totalMois.ToString("N2") + " Ar | " + nbVentesMois + " vente(s)");
                sousTitre.Font = new Font("Arial", 12, FontStyle.Bold);
                sousTitre.ForeColor = Color.Green;
                sousTitre.Docking = Docking.Bottom;
                chartStatistique.Titles.Add(sousTitre);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStatAn_Click(object sender, EventArgs e)
        {
            AfficherStatistiquesAn();
        }

        private void AfficherStatistiquesAn()
        {
            try
            {
                chartStatistique.Series.Clear();
                chartStatistique.Titles.Clear();

                int anneeActuelle = DateTime.Now.Year;

                // Titre
                Title titre = new Title("Statistiques des Ventes - Année " + anneeActuelle);
                titre.Font = new Font("Arial", 14, FontStyle.Bold);
                titre.ForeColor = Color.FromArgb(230, 126, 34);
                chartStatistique.Titles.Add(titre);

                // Récupérer les ventes de l'année
                List<Vente> toutesVentes = VenteDAO.GetAllVentes();
                var ventesAnnee = toutesVentes.Where(v => v.Date_Vent.Year == anneeActuelle).ToList();

                if (ventesAnnee.Count == 0)
                {
                    AfficherMessageAucuneVente("Aucune vente cette année.");
                    return;
                }

                // Série pour les ventes - Graphique en barres
                Series seriesCA = new Series("Chiffre d'affaires");
                seriesCA.ChartType = SeriesChartType.Column;
                seriesCA.Color = Color.FromArgb(41, 128, 185);
                seriesCA.BorderWidth = 2;
                seriesCA.IsValueShownAsLabel = true;
                seriesCA.Font = new Font("Arial", 8, FontStyle.Bold);

                // Série pour le nombre de ventes
                Series seriesNb = new Series("Nombre de ventes");
                seriesNb.ChartType = SeriesChartType.Line;
                seriesNb.Color = Color.FromArgb(231, 76, 60);
                seriesNb.BorderWidth = 3;
                seriesNb.MarkerStyle = MarkerStyle.Circle;
                seriesNb.MarkerSize = 8;
                seriesNb.YAxisType = AxisType.Secondary;
                seriesNb.IsValueShownAsLabel = true;
                seriesNb.Font = new Font("Arial", 8, FontStyle.Bold);

                // Regrouper par mois
                var ventesParMois = ventesAnnee
                    .GroupBy(v => v.Date_Vent.Month)
                    .OrderBy(g => g.Key)
                    .Select(g => new
                    {
                        Mois = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(g.Key),
                        Total = g.Sum(v => v.TOTAL_HT),
                        NbVentes = g.Count()
                    })
                    .ToList();

                foreach (var item in ventesParMois)
                {
                    seriesCA.Points.AddXY(item.Mois, item.Total);
                    seriesNb.Points.AddXY(item.Mois, item.NbVentes);
                }

                chartStatistique.Series.Add(seriesCA);
                chartStatistique.Series.Add(seriesNb);

                // Configuration des axes
                chartStatistique.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
                chartStatistique.ChartAreas[0].AxisY.Title = "Chiffre d'affaires (Ar)";
                chartStatistique.ChartAreas[0].AxisY2.Title = "Nombre de ventes";
                chartStatistique.ChartAreas[0].AxisX.Title = "Mois";

                // Afficher le total de l'année
                decimal totalAnnee = ventesAnnee.Sum(v => v.TOTAL_HT);
                int nbVentesAnnee = ventesAnnee.Count;
                decimal moyenneMois = totalAnnee / DateTime.Now.Month;

                Title sousTitre = new Title(
                    "Total annuel : " + totalAnnee.ToString("N2") + " Ar | " +
                    nbVentesAnnee + " vente(s) | Moyenne/mois : " + moyenneMois.ToString("N2") + " Ar");
                sousTitre.Font = new Font("Arial", 11, FontStyle.Bold);
                sousTitre.ForeColor = Color.Green;
                sousTitre.Docking = Docking.Bottom;
                chartStatistique.Titles.Add(sousTitre);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelBoutons_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
                  