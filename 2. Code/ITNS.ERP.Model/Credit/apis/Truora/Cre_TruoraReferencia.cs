using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Cre_TruoraReferencia : CommonTableTrackingWithId
    {
        public string ProcessId { get; set; }
        public string ProcessStatus { get; set; }
        public string ProcessDetail { get; set; }
        public int? CreClienteId_Ref { get; set; }
        public Cre_TruoraReferencia() { }
    }
}
