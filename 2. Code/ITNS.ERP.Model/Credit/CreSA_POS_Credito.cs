using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreSA_POS_Credito
    {
        public int CreditoId { get; set; }
        public int SA_POSId { get; set; }

        public virtual CreCredito Credito { get; set; }
        public virtual SA_POS SA_POS { get; set; }

    }

}
