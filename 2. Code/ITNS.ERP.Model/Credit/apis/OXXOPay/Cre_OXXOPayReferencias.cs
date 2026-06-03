using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.OXXOPay
{
    public class Cre_OXXOPayReferencias : CommonTableTrackingWithId
    {
        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }
        public string Referencia { get; set; }
        public DateTime FechaVencim { get; set; }
        public string OxxoPayCustomerId { get; set; }
        public bool Activa { get; set; }


    }
}
