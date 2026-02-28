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
    public class UtilisateurDAO
    {
        // Vérifier le login
        public static Utilisateur Authentifier(string nomUtil, string mdpUtil)
        {
            Utilisateur user = null;
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return null;

                string query = "SELECT * FROM utilisateur WHERE Nom_UTIL=@nom AND Mdp_UTIL=@mdp";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nom", nomUtil);
                cmd.Parameters.AddWithValue("@mdp", mdpUtil);

                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    user = new Utilisateur
                    {
                        id_UTIL = reader.GetInt32("id_UTIL"),
                        Nom_UTIL = reader.GetString("Nom_UTIL"),
                        Mdp_UTIL = reader.GetString("Mdp_UTIL")
                    };
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur d'authentification: " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                    reader.Close();
                ConnexionDB.CloseConnection(conn);
            }
            return user;
        }

        // Ajouter un utilisateur
        public static bool Ajouter(Utilisateur u)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "INSERT INTO utilisateur (Nom_UTIL, Mdp_UTIL) VALUES (@nom, @mdp)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nom", u.Nom_UTIL);
                cmd.Parameters.AddWithValue("@mdp", u.Mdp_UTIL);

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

        // Modifier un utilisateur
        public static bool Modifier(Utilisateur u)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "UPDATE utilisateur SET Nom_UTIL=@nom, Mdp_UTIL=@mdp WHERE id_UTIL=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", u.id_UTIL);
                cmd.Parameters.AddWithValue("@nom", u.Nom_UTIL);
                cmd.Parameters.AddWithValue("@mdp", u.Mdp_UTIL);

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

        // Supprimer un utilisateur
        public static bool Supprimer(int idUtil)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "DELETE FROM utilisateur WHERE id_UTIL=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idUtil);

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

        // Récupérer tous les utilisateurs
        public static List<Utilisateur> GetAllUtilisateurs()
        {
            List<Utilisateur> liste = new List<Utilisateur>();
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return liste;

                string query = "SELECT * FROM utilisateur ORDER BY Nom_UTIL";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Utilisateur u = new Utilisateur
                    {
                        id_UTIL = reader.GetInt32("id_UTIL"),
                        Nom_UTIL = reader.GetString("Nom_UTIL"),
                        Mdp_UTIL = reader.GetString("Mdp_UTIL")
                    };
                    liste.Add(u);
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
    }
}