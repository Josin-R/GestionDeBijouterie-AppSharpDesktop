using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeBijouterie.Class
{
    public class Vente
    {
        public int id_Vent { get; set; }
        public decimal TOTAL_HT { get; set; }
        public DateTime Date_Vent { get; set; }
        public int Num_Cli { get; set; }

        // Constructeur par défaut
        public Vente()
        {
            Date_Vent = DateTime.Now;
        }

        // Constructeur avec paramètres
        public Vente(int id_Vent, decimal total_HT, DateTime date_Vent, int num_Cli)
        {
            this.id_Vent = id_Vent;
            this.TOTAL_HT = total_HT;
            this.Date_Vent = date_Vent;
            this.Num_Cli = num_Cli;
        }
    }
}
