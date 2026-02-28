using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace GestionDeBijouterie.ConnectionDB
{
    public class ConnexionDB
    {
        // Chaîne de connexion 
        private static string connectionString = "Server=localhost;Database=gestion_bijouterie;Uid=root;Pwd=;Port=3306;";

        // Méthode pour obtenir la connexion
        public static MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection connection = new MySqlConnection(connectionString);
                connection.Open();
                return connection;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur de connexion à la base de données:\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Méthode pour fermer la connexion
        public static void CloseConnection(MySqlConnection connection)
        {
            try
            {
                if (connection != null && connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de la fermeture de la connexion:\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tester la connexion
        public static bool TestConnection()
        {
            try
            {
                MySqlConnection conn = GetConnection();
                if (conn != null && conn.State == System.Data.ConnectionState.Open)
                {
                    CloseConnection(conn);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
