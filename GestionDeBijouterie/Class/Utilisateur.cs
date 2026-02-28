using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeBijouterie.Class
{
    public class Utilisateur
    {
        public int id_UTIL { get; set; }
        public string Nom_UTIL { get; set; }
        public string Mdp_UTIL { get; set; }

        // Constructeur par défaut
        public Utilisateur()
        {
        }

        // Constructeur avec paramètres
        public Utilisateur(int id_UTIL, string nom_UTIL, string mdp_UTIL)
        {
            this.id_UTIL = id_UTIL;
            this.Nom_UTIL = nom_UTIL;
            this.Mdp_UTIL = mdp_UTIL;
        }

        public override string ToString()
        {
            return Nom_UTIL;
        }
    }
}

