using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeBijouterie.Class
{
    public class Client
    {
        public int Num_Cli { get; set; }
        public string Nom_cli { get; set; }
        public string Prenom_cli { get; set; }
        public string Tel_cli { get; set; }
        public string Adr_cli { get; set; }
        public string Ville_cli { get; set; }
        public string Sexe { get; set; }

        // Constructeur par défaut
        public Client()
        {
        }

        // Constructeur avec paramètres
        public Client(int num_Cli, string nom_cli, string prenom_cli, string tel_cli,
                      string adr_cli, string ville_cli, string sexe)
        {
            this.Num_Cli = num_Cli;
            this.Nom_cli = nom_cli;
            this.Prenom_cli = prenom_cli;
            this.Tel_cli = tel_cli;
            this.Adr_cli = adr_cli;
            this.Ville_cli = ville_cli;
            this.Sexe = sexe;
        }

        public override string ToString()
        {
            return Nom_cli + " " + Prenom_cli;
        }
    }
}
