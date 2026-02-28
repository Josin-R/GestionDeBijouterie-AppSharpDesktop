using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeBijouterie.Formulaire
{
    public partial class FRML_Menu : Form
    {
        public FRML_Menu()
        {
            InitializeComponent();
        }

        private void btnProduit_Click(object sender, EventArgs e)
        {
            panelBtn.Top = btnProduit.Top;
            panelBtn2.Top = btnProduit.Top;

            if (!panelAffichage.Controls.Contains(UC_Produit.Instance))
            {
                panelAffichage.Controls.Add(UC_Produit.Instance);
                UC_Produit.Instance.Dock = DockStyle.Fill;
                UC_Produit.Instance.BringToFront();
            }
            else
            {
                UC_Produit.Instance.BringToFront();
            }
        }

        private void btnFourni_Click(object sender, EventArgs e)
        {
            panelBtn.Top = btnFourni.Top;
            panelBtn2.Top = btnFourni.Top;

            if (!panelAffichage.Controls.Contains(UC_Fournisseur.Instance))
            {
                panelAffichage.Controls.Add(UC_Fournisseur.Instance);
                UC_Fournisseur.Instance.Dock = DockStyle.Fill;
                UC_Fournisseur.Instance.BringToFront();
            }
            else
            {
                UC_Fournisseur.Instance.BringToFront();
            }
        }

        private void btnMoins_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            panelBtn.Top = btnClient.Top;
            panelBtn2.Top = btnClient.Top;

            if (!panelAffichage.Controls.Contains(UC_Client.Instance))
            {
                panelAffichage.Controls.Add(UC_Client.Instance);
                UC_Client.Instance.Dock = DockStyle.Fill;
                UC_Client.Instance.BringToFront();
            }
            else
            {
                UC_Client.Instance.BringToFront();
            }
        }

        private void btnVente_Click(object sender, EventArgs e)
        {
            panelBtn.Top = btnVente.Top;
            panelBtn2.Top = btnVente.Top;

            if (!panelAffichage.Controls.Contains(UC_Vente.Instance))
            {
                panelAffichage.Controls.Add(UC_Vente.Instance);
                UC_Vente.Instance.Dock = DockStyle.Fill;
                UC_Vente.Instance.BringToFront();
            }
            else
            {
                UC_Vente.Instance.BringToFront();
            }
        }

        private void btnStasit_Click(object sender, EventArgs e)
        {
            panelBtn.Top = btnStasit.Top;
            panelBtn2.Top = btnStasit.Top;

            if (!panelAffichage.Controls.Contains(UC_Statistique.Instance))
            {
                panelAffichage.Controls.Add(UC_Statistique.Instance);
                UC_Statistique.Instance.Dock = DockStyle.Fill;
                UC_Statistique.Instance.BringToFront();
            }
            else
            {
                UC_Statistique.Instance.BringToFront();
            }
        }

        private void btnParame_Click(object sender, EventArgs e)
        {
            // Demander authentification avant d'accéder aux paramètres
            FRML_Login loginSecurise = new FRML_Login();
            loginSecurise.Text = "Authentification requise";

            DialogResult result = loginSecurise.ShowDialog();

            if (result == DialogResult.OK)
            {
                panelBtn.Top = btnParame.Top;
                panelBtn2.Top = btnParame.Top;

                if (!panelAffichage.Controls.Contains(UC_Parametre.Instance))
                {
                    panelAffichage.Controls.Add(UC_Parametre.Instance);
                    UC_Parametre.Instance.Dock = DockStyle.Fill;
                    UC_Parametre.Instance.BringToFront();
                }
                else
                {
                    UC_Parametre.Instance.BringToFront();
                }
            }
            else
            {
                MessageBox.Show("Authentification échouée. Accès refusé.",
                    "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeco_Click(object sender, EventArgs e)
        {
            panelBtn.Top = btnDeco.Top;
            panelBtn2.Top = btnDeco.Top;

            DialogResult result = MessageBox.Show("Voulez-vous vraiment vous déconnecter ?",
                "Déconnexion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                // Ferme le menu en cours
                //this.Hide();
                this.Close();

                // Ouvre à nouveau le formulaire de Login
                FRML_Login login = new FRML_Login();
                login.Show();

            }
        }

        private void FRML_Menu_Load(object sender, EventArgs e)
        {

        }

    }
}
