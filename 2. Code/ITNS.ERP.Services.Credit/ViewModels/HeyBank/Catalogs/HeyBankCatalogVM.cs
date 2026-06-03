using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.Catalogs
{
    public class HeyBankCatalogVM
    {
        public int catalogId { get; set; }
        public string name { get; set; }
        public string description { get; set; }
    }
    public class HeyBankCatalogItemsVM
    {
        public string id { get; set; }
        public string value { get; set; }
        public string description { get; set; }
    }
}
