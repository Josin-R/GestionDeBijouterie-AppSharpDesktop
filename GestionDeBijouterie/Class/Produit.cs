using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeBijouterie.Class
{
    public class Produit
    {
        public string Ref_Prod { get; set; }
        public string Nom_Prod { get; set; }
        public string Type_Prod { get; set; }
        public string Caract_Prod { get; set; }
        public int Qte_Prod { get; set; }
        public decimal Prix_decimal { get; set; }
        public int Num_Frms { get; set; }

        // Constructeur par défaut
        public Produit()
        {
        }

        // Constructeur avec paramètres
        public Produit(string ref_Prod, string nom_Prod, string type_Prod, string caract_Prod,
                       int qte_Prod, decimal prix_decimal, int num_Frms)
        {
            this.Ref_Prod = ref_Prod;
            this.Nom_Prod = nom_Prod;
            this.Type_Prod = type_Prod;
            this.Caract_Prod = caract_Prod;
            this.Qte_Prod = qte_Prod;
            this.Prix_decimal = prix_decimal;
            this.Num_Frms = num_Frms;
        }

        public override string ToString()
        {
            return Nom_Prod;
        }
    }
}
