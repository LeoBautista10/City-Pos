using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.KnoxGuard
{

    #region API

    public class KgDeviceInfoRequestApiVM
    {
        public int pageNum { get; set; }
        public int pageSize { get; set; }
        public string search { get; set; }
    }

    public class KgDeviceInfoResponseApiVM
    {
        public string result { get; set; }
        public int totalCount { get; set; }
        public List<KgDeviceInfoListResponseApiVM> deviceList { get; set; }
    }

    public class KgDeviceInfoListResponseApiVM
    {
        public string objectId { get; set; }
        public string deviceUid { get; set; }
        public string approveId { get; set; }
        public string approveComment { get; set; }
        public long? createDate { get; set; }
        public long? modifiedDate { get; set; }
        public string status { get; set; }
        public bool? isDeviceSupportHotp { get; set; }
        public bool? isOfflineLocked { get; set; }
        public bool? isDeviceOffline { get; set; }
        public bool? simControlEnabled { get; set; }
        public bool? simControlApplied { get; set; }
        public long? lastSeen { get; set; }
        public long? relockTimestamp { get; set; }
        public bool? latestRelockApplied { get; set; }
        public bool? autoLockTarget { get; set; }
        public bool? isRelockReminderTarget { get; set; }
        public bool? isRelockReminderApplied { get; set; }
        public bool? isFactoryResetBlockTarget { get; set; }
        public bool? isFactoryResetBlockApplied { get; set; }
        public bool? isOfflineLockTarget { get; set; }
        public bool? isOfflineLockApplied { get; set; }
        public bool? isEnrollmentNoticeTarget { get; set; }
        public bool? isFunctionRestrictionsTarget { get; set; }
        public bool? isFunctionRestrictionsApplied { get; set; }
        public string agentVersion { get; set; }
        public string imei { get; set; }
        public string imei2 { get; set; }
        public bool? isSimControlLocked { get; set; }
        public string isAppBlockTarget { get; set; }
        public long? licenseExpiryDate { get; set; }
        public string firmwareVersion { get; set; }
    }

    #endregion


}
