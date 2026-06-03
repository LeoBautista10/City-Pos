using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.PayTrigger
{

    #region API

    public class PayTriggerPreEnrollSignRequestVM
    {
        public string apiKey { get; set; }
        public List<PayTriggerPreEnrollImeiInfoApiRequestVM> imeiInfo { get; set; }
        public bool preLockFlag { get; set; }
    }

    public class PayTriggerPreEnrollInputApiRequestVM
    {
        public string apiKey { get; set; }
        public string imeiInfo { get; set; }
        public bool preLockFlag { get; set; }
    }

    public class PayTriggerPreEnrollImeiInfoApiRequestVM
    {
        public int? cycleType { get; set; }
        public long expiration { get; set; }
        public string imei { get; set; }
        public string model { get; set; }
        public string orderNum { get; set; }
        public string ram { get; set; }
        public string rom { get; set; }
        public string deeplink { get; set; }
        public string deeplinkPkg { get; set; }
        public bool? nfcFlag { get; set; }
        public int? ruleNum { get; set; }
        public string planGaid { get; set; }
        public bool? nextRepaymentTimeSwitch { get; set; }
    }

    public class PayTriggerPreEnrollDeviceApiResponseVM
    {
        public string imei { get; set; }
        public string message { get; set; }
        public int errCode { get; set; }
        
    }


    #endregion

}
