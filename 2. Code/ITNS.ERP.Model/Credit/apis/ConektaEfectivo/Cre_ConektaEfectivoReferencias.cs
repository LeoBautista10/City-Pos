using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.ConektaEfectivo
{
    public class Cre_ConektaEfectivoReferencias : CommonTableTrackingWithId
    {
        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }
        public string Referencia { get; set; }
        public DateTime FechaVencim { get; set; }
        public string CustomerId { get; set; }
        public bool Activa { get; set; }
        public string BBVAConvenio { get; set; }
    }
}
