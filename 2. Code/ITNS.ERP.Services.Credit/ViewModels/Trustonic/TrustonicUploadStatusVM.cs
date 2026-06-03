using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Trustonic
{
    public class TrustonicUploadStatusVM
    {
        public int UploadId { get; set; }
    }

    // Response Upload status Api

    public class TrustonicResponseUploadStatusVM
    {
        public string uploadID { get; set; }
        public string tenantName { get; set; }
        public string upload_channel { get; set; }
        public string uploadStatus { get; set; }
        public int totalDeviceCount { get; set; }
        public int validDeviceCount { get; set; }
        public int invalidDeviceCount { get; set; }
        public List<UploadStatusDeviceList> deviceList { get; set; }
    }

    public class UploadStatusDeviceList
    {
        public string deviceUid { get; set; }
        public string uploadStatus { get; set; }
        public string serviceName { get; set; }
        public string serviceStatus { get; set; }
        public string resultCode { get; set; }
        public string resultMessage { get; set; }
    }

}
