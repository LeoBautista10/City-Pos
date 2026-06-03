using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Trustonic
{
    // Request Upload Api
    public class TrustonicUploadDevicesVM
    {
        public TrustonicUploadDevicesVM()
        {
            deviceList = new List<UploadDeviceList>();
        }
        public List<UploadDeviceList> deviceList { get; set; }
    }

    public class UploadDeviceList
    {
        public UploadDeviceList()
        {
            serviceList = new List<UploadServiceList>();
        }
        public string deviceUid { get; set; }
        public string idType { get; set; }
        public string deviceType { get; set; }
        public int reloadDays { get; set; }
        public List<UploadServiceList> serviceList { get; set; }
    }

    public class UploadServiceList
    {
        public string serviceName { get; set; }
        public string paymentMethod { get; set; }
    }

    // Response Upload Api

    public class TrustonicResponseUploadDeviceVM
    {
        public string uploadID { get; set; }
        public string uploadStatus { get; set; }
        public int totalDeviceCount { get; set; }
        public int validDeviceCount { get; set; }
        public int invalidDeviceCount { get; set; }
        public List<TrustonicResponseUploadDevice> deviceList { get; set; }
    }

    public class TrustonicResponseUploadDevice
    {
        public string deviceUid { get; set; }
        public string uploadStatus { get; set; }
        public string serviceName { get; set; }
        public string serviceStatus { get; set; }
        public string resultCode { get; set; }
        public string resultMessafe { get; set; }
    }

}
