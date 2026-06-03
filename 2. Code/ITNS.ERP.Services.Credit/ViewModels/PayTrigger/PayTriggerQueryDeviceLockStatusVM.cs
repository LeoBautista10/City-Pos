using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.PayTrigger
{

    #region API

    public class PayTriggerQueryDeviceLockStatusApiRequestVM
    {
        public string apiKey { get; set; }
        public string deviceTag { get; set; }
        public string imei { get; set; }
        public string orderNum { get; set; }
    }

    public class PayTriggerQueryDeviceLockStatusDataApiResponseVM
    {
        public int? lockState { get; set; }
        public int? serverState { get; set; }
        public string orderNum { get; set; }
        public int? mobileStatus { get; set; }
        public int? serverLockStatus { get; set; }
        public int? activeTime { get; set; }
        public int? lastConnectTime { get; set; }
        public int? lockRuleNum { get; set; }
        public string lockTypeSwitch { get; set; }
        public int? clientRemoveTime { get; set; }
        public int? serverRemoveTime { get; set; }
        public string imei { get; set; }
        public string frameworkVersion { get; set; }
        public string apkVersion { get; set; }
        public bool? serverAntiTheftFunction { get; set; }
        public bool? clientAntiTheftFunction { get; set; }
        public long? showTime { get; set; }
        public int? answerDuration { get; set; }
        public int? showType { get; set; }
        public int? fileNum { get; set; }
        public string serverLockTypeSwitch { get; set; }
        public int? lockCreateTime { get; set; }
        public int? lockCompleteTime { get; set; }
        public string model { get; set; }
        public int? ram { get; set; }
        public int? rom { get; set; }
        public string buildNumber { get; set; }
        public string antiCrackingVer { get; set; }
    }
    #endregion

}
