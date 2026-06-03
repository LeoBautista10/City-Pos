using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.HeyBank.DATR
{
    public class HeyBankDATRConfig : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public string Valor { get; set; }
        public bool Encrypt { get; set; }

        public HeyBankDATRConfig() { }
    }
}
