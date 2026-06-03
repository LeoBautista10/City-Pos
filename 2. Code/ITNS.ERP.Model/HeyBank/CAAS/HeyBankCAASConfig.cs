using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.HeyBank.CAAS
{
    public class HeyBankCAASConfig : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public string Valor { get; set; }
        public bool Encrypt { get; set; }
        public HeyBankCAASConfig() { }
    }
}
