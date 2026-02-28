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
    public class VenteDAO
    {
        // Ajouter une vente et retourner son ID
        public static int Ajouter(Vente v)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return 0;

                string query = "INSERT INTO vente (TOTAL_HT, Date_Vent, Num_Cli) " +
                               "VALUES (@total, @date, @numCli); SELECT LAST_INSERT_ID();";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@total", v.TOTAL_HT);
                cmd.Parameters.AddWithValue("@date", v.Date_Vent.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@numCli", v.Num_Cli);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
                return 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de l'ajout: " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
            finally
            {
                ConnexionDB.CloseConnection(conn);
            }
        }

        // Modifier une vente
        public static bool Modifier(Vente v)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "UPDATE vente SET TOTAL_HT=@total, Date_Vent=@date, " +
                               "Num_Cli=@numCli WHERE id_Vent=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", v.id_Vent);
                cmd.Parameters.AddWithValue("@total", v.TOTAL_HT);
                cmd.Parameters.AddWithValue("@date", v.Date_Vent.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@numCli", v.Num_Cli);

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

        // Supprimer une vente (et ses détails)
        public static bool Supprimer(int idVent)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                // Supprimer d'abord les détails
                string query1 = "DELETE FROM details_vente WHERE id_Vent=@id";
                MySqlCommand cmd1 = new MySqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@id", idVent);
                cmd1.ExecuteNonQuery();

                // Puis supprimer la vente
                string query2 = "DELETE FROM vente WHERE id_Vent=@id";
                MySqlCommand cmd2 = new MySqlCommand(query2, conn);
                cmd2.Parameters.AddWithValue("@id", idVent);

                int result = cmd2.ExecuteNonQuery();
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

        // Récupérer toutes les ventes
        public static List<Vente> GetAllVentes()
        {
            List<Vente> liste = new List<Vente>();
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return liste;

                string query = "SELECT * FROM vente ORDER BY Date_Vent DESC";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Vente v = new Vente
                    {
                        id_Vent = reader.GetInt32("id_Vent"),
                        TOTAL_HT = reader.GetDecimal("TOTAL_HT"),
                        Date_Vent = reader.GetDateTime("Date_Vent"),
                        Num_Cli = reader.GetInt32("Num_Cli")
                    };
                    liste.Add(v);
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

        // Rechercher une vente par ID
        public static Vente GetVenteById(int idVent)
        {
            Vente v = null;
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return null;

                string query = "SELECT * FROM vente WHERE id_Vent=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idVent);

                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    v = new Vente
                    {
                        id_Vent = reader.GetInt32("id_Vent"),
                        TOTAL_HT = reader.GetDecimal("TOTAL_HT"),
                        Date_Vent = reader.GetDateTime("Date_Vent"),
                        Num_Cli = reader.GetInt32("Num_Cli")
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
            return v;
        }
    }
}
