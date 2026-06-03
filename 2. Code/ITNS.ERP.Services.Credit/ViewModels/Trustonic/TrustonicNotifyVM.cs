using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Trustonic
{
    public class TrustonicMessageVM
    {
        public string imei { get; set; }
        public string Message { get; set; }
    }

    public class TrustonicNotifyVM
    {
        public TrustonicNotifyVM()
        {
            messageList = new List<TrustonicDeviceNotify>();
        }
        public List<TrustonicDeviceNotify> messageList { get; set; }
    }
    public class TrustonicDeviceNotify
    {
        public string deviceUid { get; set; }
        public string notificationType { get; set; }
        public string notificationTitle { get; set; }
        public string notificationContent { get; set; }
    }

    // Response Notify device API

    public class TrustonicResponseNotifyVM
    {
        public List<TrustonicResponseDeviceNotify> messageResponseList { get; set; }
    }

    public class TrustonicResponseDeviceNotify
    {
        public string deviceUid { get; set; }
        public int resultCode { get; set; }
        public string resultMessage { get; set; }
    }

    #region LockMessage

    public class TrustonicLockMessageVM
    {
        public TrustonicLockMessageVM()
        {
            lockMessageList = new List<TrustonicLockMessageItemVM>();
        }
        public List<TrustonicLockMessageItemVM> lockMessageList { get; set; }
    }

    public class TrustonicLockMessageItemVM
    {
        public string deviceUid { get; set; }
        public string messageTitle { get; set; }
        public string messageContent { get; set; }
    }

    public class TrustonicResponseLockMessageVM
    {
        public List<TrustonicResponseLockMessageItemVM> messageResponseList { get; set; }
    }

    public class TrustonicResponseLockMessageItemVM
    {
        public string deviceUid { get; set; }
        public int resultCode { get; set; }
        public string resultMessage { get; set; }
    }

    #endregion

}
