using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.KnoxGuard
{

    #region API
    public class KgUploadDevicesRequestApiVM
    {
        public KgUploadDevicesRequestApiVM()
        {
            deviceList = new List<KgUploadDevicesDeviceListRequestApiVM>();
        }
        public List<KgUploadDevicesDeviceListRequestApiVM> deviceList { get; set; }
        public bool autoAccept { get; set; }
        public bool autoLock { get; set; }
        public bool applySimControl { get; set; }
        public bool enableBlockFactoryReset { get; set; }
        public bool blockDOProvision { get; set; }
        public bool blockADBCommand { get; set; }
    }

    public class KgUploadDevicesDeviceListRequestApiVM
    {
        public string deviceUid { get; set; }
        public string approveId { get; set; }
    }

    public class KgUploadDevicesResponseApiVM
    {
        public string result { get; set; }
        public string uploadID { get; set; }
        public string uploadStatus { get; set; }
        public int totalDeviceCount { get; set; }
        public int validDeviceCount { get; set; }
        public int invalidDeviceCount { get; set; }
        public List<KgInvalidReasonResponseApiVM> invalidReasons { get; set; }
    }

    public class KgInvalidReasonResponseApiVM
    {
        public string deviceUid { get; set; }
        public string reason { get; set; }
    }
    #endregion

}
