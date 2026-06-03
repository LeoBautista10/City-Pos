using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Trustonic
{
    public class TrustonicLockVM
    {
        public TrustonicLockVM()
        {
            lockList = new List<TrustonicDeviceLock>();
        }
        public List<TrustonicDeviceLock> lockList { get; set; }
    }
    public class TrustonicDeviceLock
    {
        public string deviceUid { get; set; }
        public string lockType { get; set; }
        public string lockMsgTitle { get; set; }
        public string lockMsgContent { get; set; }
    }


    // Response Lock device API

    public class TrustonicResponseLockVM
    {
        public List<TrustonicResponseDeviceLock> lockResponseList { get; set; }
    }

    public class TrustonicResponseDeviceLock
    {
        public string deviceUid { get; set; }
        public int resultCode { get; set; }
        public string resultMessage { get; set; }
    }

}
