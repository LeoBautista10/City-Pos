using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Trustonic
{
    public class TrustonicUnlockVM
    {
        public TrustonicUnlockVM()
        {
            unLockList = new List<TrustonicDeviceUnlock>();
        }
        public List<TrustonicDeviceUnlock> unLockList { get; set; }
    }

    public class TrustonicDeviceUnlock
    {
        public string deviceUid { get; set; }
    }

    // Response Unlock device API

    public class TrustonicResponseUnlockVM
    {
        public List<TrustonicResponseDeviceUnlock> unlockResponseList { get; set; }
    }

    public class TrustonicResponseDeviceUnlock
    {
        public string deviceUid { get; set; }
        public int resultCode { get; set; }
        public string resultMessage { get; set; }
    }

}
