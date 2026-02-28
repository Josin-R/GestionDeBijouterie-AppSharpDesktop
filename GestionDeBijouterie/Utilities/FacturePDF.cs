using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using GestionDeBijouterie.Class;
using GestionDeBijouterie.Data_Access_Object;

namespace GestionDeBijouterie.Utilities
{
    public class FacturePDF
    {
        public static void GenererFacture(int idVente)
        {
            try
            {
                // Récupérer les données de la vente
                Vente vente = VenteDAO.GetVenteById(idVente);
                if (vente == null)
                {
                    MessageBox.Show("Vente introuvable.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Client client = ClientDAO.GetClientByNum(vente.Num_Cli);
                List<DetailsVente> details = DetailsVenteDAO.GetDetailsByVente(idVente);

                // Créer le dossier Factures s'il n'existe pas
                string dossier = Path.Combine(Application.StartupPath, "Factures");
                if (!Directory.Exists(dossier))
                    Directory.CreateDirectory(dossier);

                // Nom du fichier
                string nomFichier = Path.Combine(dossier,
                    "Facture_" + idVente + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");

                // Créer le document PDF
                Document document = new Document(PageSize.A4, 50, 50, 25, 25);
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(nomFichier, FileMode.Create));
                document.Open();

                // Polices
                Font fontTitre = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
                Font fontSousTitre = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK);
                Font fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
                Font fontTableauHeader = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);
                Font fontTotal = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK);

                // === EN-TÊTE ===
                Paragraph titre = new Paragraph("FACTURE", fontTitre);
                titre.Alignment = Element.ALIGN_CENTER;
                titre.SpacingAfter = 20f;
                document.Add(titre);

                // Informations de l'entreprise
                Paragraph entreprise = new Paragraph();
                entreprise.Add(new Chunk("BIJOUTERIE SAMY TSARA\n", fontSousTitre));
                entreprise.Add(new Chunk("Fianarantsoa, Madagascar\n", fontNormal));
                entreprise.Add(new Chunk("Tél: +261 34 61 0787 77\n", fontNormal));
                entreprise.Add(new Chunk("Email: contactsamytsara@bijouterie.mg\n\n", fontNormal));
                entreprise.Alignment = Element.ALIGN_LEFT;
                document.Add(entreprise);

                // Ligne de séparation
                document.Add(new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator())));
                document.Add(new Paragraph(" "));

                // === INFORMATIONS VENTE ===
                PdfPTable tableInfo = new PdfPTable(2);
                tableInfo.WidthPercentage = 100;
                tableInfo.SetWidths(new float[] { 1f, 1f });

                // Colonne gauche - Info facture
                PdfPCell cellGauche = new PdfPCell();
                cellGauche.Border = Rectangle.NO_BORDER;
                cellGauche.AddElement(new Paragraph("N° Facture: " + idVente, fontSousTitre));
                cellGauche.AddElement(new Paragraph("Date: " + vente.Date_Vent.ToString("dd/MM/yyyy"), fontNormal));
                cellGauche.AddElement(new Paragraph(" "));
                tableInfo.AddCell(cellGauche);

                // Colonne droite - Info client
                PdfPCell cellDroite = new PdfPCell();
                cellDroite.Border = Rectangle.NO_BORDER;
                cellDroite.AddElement(new Paragraph("CLIENT", fontSousTitre));
                if (client != null)
                {
                    cellDroite.AddElement(new Paragraph(client.Nom_cli + " " + client.Prenom_cli, fontNormal));
                    cellDroite.AddElement(new Paragraph(client.Adr_cli + ", " + client.Ville_cli, fontNormal));
                    cellDroite.AddElement(new Paragraph("Tél: " + client.Tel_cli, fontNormal));
                }
                tableInfo.AddCell(cellDroite);

                document.Add(tableInfo);
                document.Add(new Paragraph(" "));

                // === TABLEAU DES ARTICLES ===
                PdfPTable tableArticles = new PdfPTable(5);
                tableArticles.WidthPercentage = 100;
                tableArticles.SetWidths(new float[] { 2f, 3f, 1.5f, 2f, 2f });

                // En-tête du tableau avec fond bleu
                BaseColor couleurHeader = new BaseColor(41, 128, 185); // Bleu

                PdfPCell headerRef = new PdfPCell(new Phrase("Référence", fontTableauHeader));
                headerRef.BackgroundColor = couleurHeader;
                headerRef.HorizontalAlignment = Element.ALIGN_CENTER;
                headerRef.Padding = 8;
                tableArticles.AddCell(headerRef);

                PdfPCell headerNom = new PdfPCell(new Phrase("Désignation", fontTableauHeader));
                headerNom.BackgroundColor = couleurHeader;
                headerNom.HorizontalAlignment = Element.ALIGN_CENTER;
                headerNom.Padding = 8;
                tableArticles.AddCell(headerNom);

                PdfPCell headerQte = new PdfPCell(new Phrase("Quantité", fontTableauHeader));
                headerQte.BackgroundColor = couleurHeader;
                headerQte.HorizontalAlignment = Element.ALIGN_CENTER;
                headerQte.Padding = 8;
                tableArticles.AddCell(headerQte);

                PdfPCell headerPrix = new PdfPCell(new Phrase("Prix Unit.", fontTableauHeader));
                headerPrix.BackgroundColor = couleurHeader;
                headerPrix.HorizontalAlignment = Element.ALIGN_CENTER;
                headerPrix.Padding = 8;
                tableArticles.AddCell(headerPrix);

                PdfPCell headerTotal = new PdfPCell(new Phrase("Total", fontTableauHeader));
                headerTotal.BackgroundColor = couleurHeader;
                headerTotal.HorizontalAlignment = Element.ALIGN_CENTER;
                headerTotal.Padding = 8;
                tableArticles.AddCell(headerTotal);

                // Lignes des articles
                BaseColor couleurLigne1 = new BaseColor(236, 240, 241); // Gris clair
                bool alternerCouleur = false;

                foreach (var detail in details)
                {
                    BaseColor couleurFond = alternerCouleur ? couleurLigne1 : BaseColor.WHITE;

                    PdfPCell cellRef = new PdfPCell(new Phrase(detail.Ref_Prod, fontNormal));
                    cellRef.BackgroundColor = couleurFond;
                    cellRef.Padding = 5;
                    tableArticles.AddCell(cellRef);

                    PdfPCell cellNom = new PdfPCell(new Phrase(detail.Nom_Prod, fontNormal));
                    cellNom.BackgroundColor = couleurFond;
                    cellNom.Padding = 5;
                    tableArticles.AddCell(cellNom);

                    PdfPCell cellQte = new PdfPCell(new Phrase(detail.Qte_Vent.ToString(), fontNormal));
                    cellQte.BackgroundColor = couleurFond;
                    cellQte.HorizontalAlignment = Element.ALIGN_CENTER;
                    cellQte.Padding = 5;
                    tableArticles.AddCell(cellQte);

                    PdfPCell cellPrix = new PdfPCell(new Phrase(detail.Prix_Vente.ToString("N2") + " Ar", fontNormal));
                    cellPrix.BackgroundColor = couleurFond;
                    cellPrix.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellPrix.Padding = 5;
                    tableArticles.AddCell(cellPrix);

                    PdfPCell cellTotalLigne = new PdfPCell(new Phrase(detail.Total.ToString("N2") + " Ar", fontNormal));
                    cellTotalLigne.BackgroundColor = couleurFond;
                    cellTotalLigne.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellTotalLigne.Padding = 5;
                    tableArticles.AddCell(cellTotalLigne);

                    alternerCouleur = !alternerCouleur;
                }

                document.Add(tableArticles);
                document.Add(new Paragraph(" "));

                // === TOTAL ===
                PdfPTable tableTotal = new PdfPTable(2);
                tableTotal.WidthPercentage = 100;
                tableTotal.SetWidths(new float[] { 3f, 1f });

                PdfPCell cellVide = new PdfPCell(new Phrase(" "));
                cellVide.Border = Rectangle.NO_BORDER;
                tableTotal.AddCell(cellVide);

                PdfPCell cellTotalFinal = new PdfPCell(new Phrase("TOTAL HT: " + vente.TOTAL_HT.ToString("N2") + " Ar", fontTotal));
                cellTotalFinal.HorizontalAlignment = Element.ALIGN_RIGHT;
                cellTotalFinal.BackgroundColor = new BaseColor(52, 73, 94); // Bleu foncé
                cellTotalFinal.Padding = 10;
                Phrase phraseTotal = new Phrase("TOTAL HT: " + vente.TOTAL_HT.ToString("N2") + " Ar",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.WHITE));
                cellTotalFinal = new PdfPCell(phraseTotal);
                cellTotalFinal.HorizontalAlignment = Element.ALIGN_RIGHT;
                cellTotalFinal.BackgroundColor = new BaseColor(52, 73, 94);
                cellTotalFinal.Padding = 10;
                tableTotal.AddCell(cellTotalFinal);

                document.Add(tableTotal);

                // === PIED DE PAGE ===
                document.Add(new Paragraph("\n\n"));
                Paragraph footer = new Paragraph("Merci de votre confiance !\n" +
                    "Cette facture est générée automatiquement.",
                    FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 9, BaseColor.GRAY));
                footer.Alignment = Element.ALIGN_CENTER;
                document.Add(footer);

                // Fermer le document
                document.Close();
                writer.Close();

                // Demander si on veut ouvrir le PDF
                DialogResult result = MessageBox.Show(
                    "Facture générée avec succès !\n\nVoulez-vous l'ouvrir maintenant ?",
                    "Succès",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    Process.Start(nomFichier);
                }
                else
                {
                    MessageBox.Show("Facture sauvegardée dans :\n" + nomFichier,
                        "Emplacement", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la génération de la facture :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}