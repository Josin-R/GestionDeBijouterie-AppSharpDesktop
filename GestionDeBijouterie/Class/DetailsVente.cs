using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeBijouterie.Class
{
    public class DetailsVente
    {
        public int idDetail { get; set; }
        public int id_Vent { get; set; }
        public string Ref_Prod { get; set; }
        public string Nom_Prod { get; set; }
        public int Qte_Vent { get; set; }
        public decimal Prix_Vente { get; set; }
        public decimal Total { get; set; }

        // Constructeur par défaut
        public DetailsVente()
        {
        }

        // Constructeur avec paramètres
        public DetailsVente(int idDetail, int id_Vent, string ref_Prod, string nom_Prod,
                           int qte_Vent, decimal prix_Vente, decimal total)
        {
            this.idDetail = idDetail;
            this.id_Vent = id_Vent;
            this.Ref_Prod = ref_Prod;
            this.Nom_Prod = nom_Prod;
            this.Qte_Vent = qte_Vent;
            this.Prix_Vente = prix_Vente;
            this.Total = total;
        }
    }
}
