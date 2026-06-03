using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.PayTrigger
{


    #region API

    public class PayTriggerBaseApiResponseVM
    {
        public int code { get; set; }
        public string message { get; set; }
    }
    
    public class PayTriggerBaseApiResponseVM<T>
    {
        public int code { get; set; }
        public string message { get; set; }
        public T data { get; set; }
    }

    public class PayTriggerBaseDeviceApiResponseVM
    {
        public string imei { get; set; }
        public string message { get; set; }
        public int errCode { get; set; }

    }

    public class PayTriggerWebHookDataResponseVM
    {
        public int activeTime { get; set; }
        public int? clientRemoveTime { get; set; }
        public string deviceTag { get; set; }
        public int expiration { get; set; }
        public string imei { get; set; }
        public int mobileStatus { get; set; }
        public int notifyType { get; set; }
        public string orderNum { get; set; }
        public string productModel { get; set; }
        public int? serverRemoveTime { get; set; }
        public int serverState { get; set; }
        public int state { get; set; }
    }

    #endregion

}
