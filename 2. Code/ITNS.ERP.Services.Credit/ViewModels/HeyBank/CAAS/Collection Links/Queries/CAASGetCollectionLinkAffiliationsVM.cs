using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Collection_Links.Queries
{
    public class CAASGetCollectionLinkAffiliationsVM
    {
        public int affiliationId { get; set; }
        public string name { get; set; }
        public string status { get; set; }
    }
}
