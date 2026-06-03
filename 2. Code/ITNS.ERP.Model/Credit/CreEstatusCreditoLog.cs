using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreEstatusCreditoLog : CommonTableTrackingWithId
    {
        public int EstatusCredito { get; set; }
        public DateTime FechaVencim { get; set; }
        public string Info { get; set; }
        public int? Cre_CreditoId_FK { get; set; }
        public virtual CreCredito Cre_Credito { get; set; }
    }
}
