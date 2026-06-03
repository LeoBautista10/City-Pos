using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.PayTrigger
{

    #region API

    public class PayTriggerRemoveDeviceLockApiRequestVM
    {
        public string apiKey { get; set; }
        public string deviceTag { get; set; }
        public string imei { get; set; }
    }

    #endregion

}
