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
    public class DetailsVenteDAO
    {
        // Ajouter un détail de vente
        public static bool Ajouter(DetailsVente dv)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "INSERT INTO details_vente (id_Vent, Ref_Prod, Nom_Prod, Qte_Vent, Prix_Vente, Total) " +
                               "VALUES (@idVent, @refProd, @nomProd, @qteVent, @prixVente, @total)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idVent", dv.id_Vent);
                cmd.Parameters.AddWithValue("@refProd", dv.Ref_Prod);
                cmd.Parameters.AddWithValue("@nomProd", dv.Nom_Prod);
                cmd.Parameters.AddWithValue("@qteVent", dv.Qte_Vent);
                cmd.Parameters.AddWithValue("@prixVente", dv.Prix_Vente);
                cmd.Parameters.AddWithValue("@total", dv.Total);

                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du détail: " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                ConnexionDB.CloseConnection(conn);
            }
        }

        // Modifier un détail de vente
        public static bool Modifier(DetailsVente dv)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "UPDATE details_vente SET Qte_Vent=@qteVent, Prix_Vente=@prixVente, " +
                               "Total=@total WHERE idDetail=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", dv.idDetail);
                cmd.Parameters.AddWithValue("@qteVent", dv.Qte_Vent);
                cmd.Parameters.AddWithValue("@prixVente", dv.Prix_Vente);
                cmd.Parameters.AddWithValue("@total", dv.Total);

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

        // Supprimer un détail de vente
        public static bool Supprimer(int idDetail)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "DELETE FROM details_vente WHERE idDetail=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idDetail);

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

        // Récupérer tous les détails d'une vente
        public static List<DetailsVente> GetDetailsByVente(int idVent)
        {
            List<DetailsVente> liste = new List<DetailsVente>();
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return liste;

                string query = "SELECT * FROM details_vente WHERE id_Vent=@idVent";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idVent", idVent);

                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    DetailsVente dv = new DetailsVente
                    {
                        idDetail = reader.GetInt32("idDetail"),
                        id_Vent = reader.GetInt32("id_Vent"),
                        Ref_Prod = reader.GetString("Ref_Prod"),
                        Nom_Prod = reader.IsDBNull(reader.GetOrdinal("Nom_Prod")) ? "" : reader.GetString("Nom_Prod"),
                        Qte_Vent = reader.GetInt32("Qte_Vent"),
                        Prix_Vente = reader.GetDecimal("Prix_Vente"),
                        Total = reader.GetDecimal("Total")
                    };
                    liste.Add(dv);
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

        // Supprimer tous les détails d'une vente
        public static bool SupprimerParVente(int idVent)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "DELETE FROM details_vente WHERE id_Vent=@idVent";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idVent", idVent);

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
    }
}
