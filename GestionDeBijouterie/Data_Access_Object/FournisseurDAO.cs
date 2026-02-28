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
    public class FournisseurDAO
    {
        // Ajouter un fournisseur
        public static bool Ajouter(Fournisseur f)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "INSERT INTO fournisseur (Nom_Frms, Adr_Frms, Tel_Frms, Type_Frms) " +
                               "VALUES (@nom, @adr, @tel, @type)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nom", f.Nom_Frms);
                cmd.Parameters.AddWithValue("@adr", f.Adr_Frms);
                cmd.Parameters.AddWithValue("@tel", f.Tel_Frms);
                cmd.Parameters.AddWithValue("@type", f.Type_Frms);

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

        // Modifier un fournisseur
        public static bool Modifier(Fournisseur f)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "UPDATE fournisseur SET Nom_Frms=@nom, Adr_Frms=@adr, " +
                               "Tel_Frms=@tel, Type_Frms=@type WHERE Num_Frms=@num";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@num", f.Num_Frms);
                cmd.Parameters.AddWithValue("@nom", f.Nom_Frms);
                cmd.Parameters.AddWithValue("@adr", f.Adr_Frms);
                cmd.Parameters.AddWithValue("@tel", f.Tel_Frms);
                cmd.Parameters.AddWithValue("@type", f.Type_Frms);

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

        // Supprimer un fournisseur
        public static bool Supprimer(int numFrms)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "DELETE FROM fournisseur WHERE Num_Frms=@num";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@num", numFrms);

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

        // Récupérer tous les fournisseurs
        public static List<Fournisseur> GetAllFournisseurs()
        {
            List<Fournisseur> liste = new List<Fournisseur>();
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return liste;

                string query = "SELECT * FROM fournisseur ORDER BY Nom_Frms";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Fournisseur f = new Fournisseur
                    {
                        Num_Frms = reader.GetInt32("Num_Frms"),
                        Nom_Frms = reader.GetString("Nom_Frms"),
                        Adr_Frms = reader.IsDBNull(reader.GetOrdinal("Adr_Frms")) ? "" : reader.GetString("Adr_Frms"),
                        Tel_Frms = reader.IsDBNull(reader.GetOrdinal("Tel_Frms")) ? "" : reader.GetString("Tel_Frms"),
                        Type_Frms = reader.IsDBNull(reader.GetOrdinal("Type_Frms")) ? "" : reader.GetString("Type_Frms")
                    };
                    liste.Add(f);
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

        // Rechercher un fournisseur par numéro
        public static Fournisseur GetFournisseurByNum(int numFrms)
        {
            Fournisseur f = null;
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return null;

                string query = "SELECT * FROM fournisseur WHERE Num_Frms=@num";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@num", numFrms);

                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    f = new Fournisseur
                    {
                        Num_Frms = reader.GetInt32("Num_Frms"),
                        Nom_Frms = reader.GetString("Nom_Frms"),
                        Adr_Frms = reader.IsDBNull(reader.GetOrdinal("Adr_Frms")) ? "" : reader.GetString("Adr_Frms"),
                        Tel_Frms = reader.IsDBNull(reader.GetOrdinal("Tel_Frms")) ? "" : reader.GetString("Tel_Frms"),
                        Type_Frms = reader.IsDBNull(reader.GetOrdinal("Type_Frms")) ? "" : reader.GetString("Type_Frms")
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
            return f;
        }
    }
}