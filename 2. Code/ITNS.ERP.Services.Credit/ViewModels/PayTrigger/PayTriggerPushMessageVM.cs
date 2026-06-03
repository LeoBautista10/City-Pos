using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.PayTrigger
{

    #region API

    public class PayTriggerPushMessageApiRequestVM
    {
        public string apiKey { get; set; }
        public string content { get; set; }
        public string deeplink { get; set; }
        public string deeplinkPkg { get; set; }
        public string deviceTag { get; set; }
        public string h5link { get; set; }
        public string imei { get; set; }
        public string imgUrl { get; set; }
        public int pushType { get; set; }
        public string title { get; set; }
    }


    #endregion

}
