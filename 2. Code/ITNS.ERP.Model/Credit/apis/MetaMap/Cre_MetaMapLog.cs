using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.MetaMap
{
    public class Cre_MetaMapLog : CommonTableTrackingWithId
    {
        public string Info { get; set; }
        public DateTime Fecha { get; set; }
        public string VerificationId { get; set; }
        public string VerificationStatus { get; set; }
        public string WorkFlowId { get; set; }
        public string IdentityId { get; set; }
        public int? MetaMapIdReferencia { get; set; }
        public string MetaMapReferencia { get; set; }

        public Cre_MetaMapLog() { }
    }
}
