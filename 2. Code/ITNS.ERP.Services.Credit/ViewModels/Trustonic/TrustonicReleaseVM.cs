using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Trustonic
{
    public class TrustonicReleaseVM
    {
        public TrustonicReleaseVM()
        {
            deviceReleaseList = new List<TrustonicDeviceRelease>();
        }
        public List<TrustonicDeviceRelease> deviceReleaseList { get; set; }
    }
    public class TrustonicDeviceRelease
    {
        public string deviceUid { get; set; }
        public string reason { get; set; }
    }

    // Response Release device API

    public class TrustonicResponseReleaseVM
    {
        public List<TrustonicResponseDeviceRelease> releaseResponseList { get; set; }
    }

    public class TrustonicResponseDeviceRelease
    {
        public string deviceUid { get; set; }
        public int resultCode { get; set; }
        public string resultMessage { get; set; }
    }

}
