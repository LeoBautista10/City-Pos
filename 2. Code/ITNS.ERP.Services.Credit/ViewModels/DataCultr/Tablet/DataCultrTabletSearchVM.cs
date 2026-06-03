using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.DataCultr
{
    public class DataCultrTabletSearchVM
    {
        public string imei { get; set; }
    }
    public class DataCultrTabletHit
    {
        public string IMEI1 { get; set; }
        public string IMEI2 { get; set; }
        public string BRAND { get; set; }
        public string MODEL { get; set; }
        public string LANG { get; set; }
        public string MARKET_NAME { get; set; }
        public DateTime INVENTORY_DATE { get; set; }
        public DateTime? REGISTRATION_DATE { get; set; }
        public DateTime TNC_ACCEPTANCE_DATE { get; set; }
        public int total_counts { get; set; }
        public int total { get; set; }
        public List<DataCultrTabletHit> hits { get; set; }
    }

    public class DataCultrTabletResponseSearchVM
    {
        public int total { get; set; }
        public List<DataCultrTabletHit> hits { get; set; }
    }

}
