using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.DataCultr
{
    public class DataCultrSearchVM
    {
        public string imei { get; set; }
    }
    public class DataCultrHit
    {
        public string IMEI { get; set; }
        public string IMEI2 { get; set; }
        public string BRAND { get; set; }
        public string MODEL { get; set; }
        public string MARKET_NAME { get; set; }
        public DateTime INVENTORY_DATE { get; set; }
        public DateTime? REGISTRATION_DATE { get; set; }
    }

    public class DataCultrResponseSearchVM
    {
        public int total_counts { get; set; }
        public int total { get; set; }
        public List<DataCultrHit> hits { get; set; }
    }

    // Search AutoLock Endpoint VMs

    public class DataCultrSearchAutoLock
    {
        public string actor { get; set; }
        public string imei { get; set; }
    }

    public class DataCultrResponseSearchAutoLock
    {
        public int total_counts { get; set; }
        public int total { get; set; }
    }

    // Get Last Online Endpoint Vms

    public class DataCultrGetLastOnlineVM
    {
        public string actor { get; set; }
        public string seen { get; set; }
    }


    public class DataCultrResponseGetLastOnlineVM
    {
        public string message { get; set; }
        public int total { get; set; }
        public int total_counts { get; set; }
        public List<DataCultrResponseHitGetLastOnlineVM> hits { get; set; }
    }
    public class DataCultrResponseHitGetLastOnlineVM
    {
        public string imei1 { get; set; }
        public string imei2 { get; set; }
        public string last_seen { get; set; }
    }

}
