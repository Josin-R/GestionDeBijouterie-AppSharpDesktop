using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using GestionDeBijouterie.Class;
using GestionDeBijouterie.ConnectionDB;

namespace GestionDeBijouterie.Data_Access_Object
{
    public class ProduitDAO
    {
        // Ajouter un produit
        public static bool Ajouter(Produit p)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "INSERT INTO produit (Ref_Prod, Nom_Prod, Type_Prod, Caract_Prod, " +
                               "Qte_Prod, Prix_decimal, Num_Frms) " +
                               "VALUES (@ref, @nom, @type, @caract, @qte, @prix, @numFrms)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ref", p.Ref_Prod);
                cmd.Parameters.AddWithValue("@nom", p.Nom_Prod);
                cmd.Parameters.AddWithValue("@type", p.Type_Prod);
                cmd.Parameters.AddWithValue("@caract", p.Caract_Prod);
                cmd.Parameters.AddWithValue("@qte", p.Qte_Prod);
                cmd.Parameters.AddWithValue("@prix", p.Prix_decimal);
                cmd.Parameters.AddWithValue("@numFrms", p.Num_Frms);

                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de l'ajout: " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                ConnexionDB.CloseConnection(conn);
            }
        }

        // Modifier un produit
        public static bool Modifier(Produit p)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "UPDATE produit SET Nom_Prod=@nom, Type_Prod=@type, " +
                               "Caract_Prod=@caract, Qte_Prod=@qte, Prix_decimal=@prix, " +
                               "Num_Frms=@numFrms WHERE Ref_Prod=@ref";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ref", p.Ref_Prod);
                cmd.Parameters.AddWithValue("@nom", p.Nom_Prod);
                cmd.Parameters.AddWithValue("@type", p.Type_Prod);
                cmd.Parameters.AddWithValue("@caract", p.Caract_Prod);
                cmd.Parameters.AddWithValue("@qte", p.Qte_Prod);
                cmd.Parameters.AddWithValue("@prix", p.Prix_decimal);
                cmd.Parameters.AddWithValue("@numFrms", p.Num_Frms);

                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de la modification: " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                ConnexionDB.CloseConnection(conn);
            }
        }

        // Supprimer un produit
        public static bool Supprimer(string refProd)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "DELETE FROM produit WHERE Ref_Prod=@ref";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ref", refProd);

                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de la suppression: " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                ConnexionDB.CloseConnection(conn);
            }
        }

        // Récupérer tous les produits
        public static List<Produit> GetAllProduits()
        {
            List<Produit> liste = new List<Produit>();
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return liste;

                string query = "SELECT * FROM produit ORDER BY Nom_Prod";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Produit p = new Produit
                    {
                        Ref_Prod = reader.GetString("Ref_Prod"),
                        Nom_Prod = reader.GetString("Nom_Prod"),
                        Type_Prod = reader.IsDBNull(reader.GetOrdinal("Type_Prod")) ? "" : reader.GetString("Type_Prod"),
                        Caract_Prod = reader.IsDBNull(reader.GetOrdinal("Caract_Prod")) ? "" : reader.GetString("Caract_Prod"),
                        Qte_Prod = reader.GetInt32("Qte_Prod"),
                        Prix_decimal = reader.GetDecimal("Prix_decimal"),
                        Num_Frms = reader.GetInt32("Num_Frms")
                    };
                    liste.Add(p);
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de la récupération: " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                    reader.Close();
                ConnexionDB.CloseConnection(conn);
            }
            return liste;
        }

        // Rechercher un produit par référence
        public static Produit GetProduitByRef(string refProd)
        {
            Produit p = null;
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return null;

                string query = "SELECT * FROM produit WHERE Ref_Prod=@ref";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ref", refProd);

                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    p = new Produit
                    {
                        Ref_Prod = reader.GetString("Ref_Prod"),
                        Nom_Prod = reader.GetString("Nom_Prod"),
                        Type_Prod = reader.IsDBNull(reader.GetOrdinal("Type_Prod")) ? "" : reader.GetString("Type_Prod"),
                        Caract_Prod = reader.IsDBNull(reader.GetOrdinal("Caract_Prod")) ? "" : reader.GetString("Caract_Prod"),
                        Qte_Prod = reader.GetInt32("Qte_Prod"),
                        Prix_decimal = reader.GetDecimal("Prix_decimal"),
                        Num_Frms = reader.GetInt32("Num_Frms")
                    };
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de la recherche: " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                    reader.Close();
                ConnexionDB.CloseConnection(conn);
            }
            return p;
        }

        // Mettre à jour la quantité d'un produit
        public static bool UpdateQuantite(string refProd, int nouvelleQte)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "UPDATE produit SET Qte_Prod=@qte WHERE Ref_Prod=@ref";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ref", refProd);
                cmd.Parameters.AddWithValue("@qte", nouvelleQte);

                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de la mise à jour: " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                ConnexionDB.CloseConnection(conn);
            }
        }
    }
}
