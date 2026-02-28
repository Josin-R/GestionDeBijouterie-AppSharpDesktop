using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeBijouterie.Class
{
    public class Fournisseur
    {
        public int Num_Frms { get; set; }
        public string Nom_Frms { get; set; }
        public string Adr_Frms { get; set; }
        public string Tel_Frms { get; set; }
        public string Type_Frms { get; set; }

        // Constructeur par défaut
        public Fournisseur()
        {
        }

        // Constructeur avec paramètres
        public Fournisseur(int num_Frms, string nom_Frms, string adr_Frms, string tel_Frms, string type_Frms)
        {
            this.Num_Frms = num_Frms;
            this.Nom_Frms = nom_Frms;
            this.Adr_Frms = adr_Frms;
            this.Tel_Frms = tel_Frms;
            this.Type_Frms = type_Frms;
        }

        public override string ToString()
        {
            return Nom_Frms;
        }
    }
}
