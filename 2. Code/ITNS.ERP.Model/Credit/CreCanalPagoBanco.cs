using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCanalPagoBanco : CommonTableTrackingWithId
    {
        public CanalPago CanalPagoEnum { get; set; }
        public int BankId_FK { get; set; }
    }

}
