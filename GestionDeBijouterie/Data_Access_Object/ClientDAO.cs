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
    public class ClientDAO
    {
        // Ajouter un client
        public static bool Ajouter(Client c)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "INSERT INTO clients (Nom_cli, Prenom_cli, Tel_cli, Adr_cli, Ville_cli, Sexe) " +
                               "VALUES (@nom, @prenom, @tel, @adr, @ville, @sexe)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nom", c.Nom_cli);
                cmd.Parameters.AddWithValue("@prenom",
                    string.IsNullOrEmpty(c.Prenom_cli)
                        ? (object)DBNull.Value
                        : c.Prenom_cli);
                cmd.Parameters.AddWithValue("@tel", c.Tel_cli);
                cmd.Parameters.AddWithValue("@adr", c.Adr_cli);
                cmd.Parameters.AddWithValue("@ville", c.Ville_cli);
                cmd.Parameters.AddWithValue("@sexe", c.Sexe);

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

        // Modifier un client
        public static bool Modifier(Client c)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "UPDATE clients SET Nom_cli=@nom, Prenom_cli=@prenom, Tel_cli=@tel, " +
                               "Adr_cli=@adr, Ville_cli=@ville, Sexe=@sexe WHERE Num_Cli=@num";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@num", c.Num_Cli);
                cmd.Parameters.AddWithValue("@nom", c.Nom_cli);
                cmd.Parameters.AddWithValue("@prenom",
                    string.IsNullOrEmpty(c.Prenom_cli)
                        ? (object)DBNull.Value
                        : c.Prenom_cli);
                cmd.Parameters.AddWithValue("@tel", c.Tel_cli);
                cmd.Parameters.AddWithValue("@adr", c.Adr_cli);
                cmd.Parameters.AddWithValue("@ville", c.Ville_cli);
                cmd.Parameters.AddWithValue("@sexe", c.Sexe);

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

        // Supprimer un client
        public static bool Supprimer(int numCli)
        {
            MySqlConnection conn = null;
            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return false;

                string query = "DELETE FROM clients WHERE Num_Cli=@num";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@num", numCli);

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

        // Récupérer tous les clients
        public static List<Client> GetAllClients()
        {
            List<Client> liste = new List<Client>();
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return liste;

                string query = "SELECT * FROM clients ORDER BY Nom_cli";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Client c = new Client
                    {
                        Num_Cli = reader.GetInt32("Num_Cli"),
                        Nom_cli = reader.GetString("Nom_cli"),
                        Prenom_cli = reader.IsDBNull(reader.GetOrdinal("Prenom_cli")) ? "" : reader.GetString("Prenom_cli"),
                        Tel_cli = reader.IsDBNull(reader.GetOrdinal("Tel_cli")) ? "" : reader.GetString("Tel_cli"),
                        Adr_cli = reader.IsDBNull(reader.GetOrdinal("Adr_cli")) ? "" : reader.GetString("Adr_cli"),
                        Ville_cli = reader.IsDBNull(reader.GetOrdinal("Ville_cli")) ? "" : reader.GetString("Ville_cli"),
                        Sexe = reader.IsDBNull(reader.GetOrdinal("Sexe")) ? "" : reader.GetString("Sexe")
                    };
                    liste.Add(c);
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

        // Rechercher un client par numéro
        public static Client GetClientByNum(int numCli)
        {
            Client c = null;
            MySqlConnection conn = null;
            MySqlDataReader reader = null;

            try
            {
                conn = ConnexionDB.GetConnection();
                if (conn == null) return null;

                string query = "SELECT * FROM clients WHERE Num_Cli=@num";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@num", numCli);

                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    c = new Client
                    {
                        Num_Cli = reader.GetInt32("Num_Cli"),
                        Nom_cli = reader.GetString("Nom_cli"),
                        Prenom_cli = reader.IsDBNull(reader.GetOrdinal("Prenom_cli")) ? "" : reader.GetString("Prenom_cli"),
                        Tel_cli = reader.IsDBNull(reader.GetOrdinal("Tel_cli")) ? "" : reader.GetString("Tel_cli"),
                        Adr_cli = reader.IsDBNull(reader.GetOrdinal("Adr_cli")) ? "" : reader.GetString("Adr_cli"),
                        Ville_cli = reader.IsDBNull(reader.GetOrdinal("Ville_cli")) ? "" : reader.GetString("Ville_cli"),
                        Sexe = reader.IsDBNull(reader.GetOrdinal("Sexe")) ? "" : reader.GetString("Sexe")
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
            return c;
        }
    }
}