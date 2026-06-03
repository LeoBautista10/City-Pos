using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Trustonic
{
    public class TrustonicDeviceInfoVM
    {
        public TrustonicDeviceInfoVM()
        {
            deviceList = new List<TrustonicDeviceInfo>();
        }
        public List<TrustonicDeviceInfo> deviceList { get; set; }
    }

    public class TrustonicDeviceInfo
    {
        public string deviceUid { get; set; }
    }


    // Response Device info API

    public class TrustonicResponseDeviceInfoVM
    {
        public List<DeviceResponseList> deviceResponseList { get; set; }
    }

    public class DeviceResponseList
    {
        public string IMEI2 { get; set; }
        public string currentPolicy { get; set; }
        public string deviceMarketName { get; set; }
        public DateTime lastChanged { get; set; }
        public DateTime createdTimeStamp { get; set; }
        public string transitionState { get; set; }
        public string tenantName { get; set; }
        public string deviceUniqueID { get; set; }
        public string createdBy { get; set; }
        public int? expirationTime { get; set; }
        public string TAC { get; set; }
        public string stateInfo { get; set; }
        public string deviceModel { get; set; }
        public string serviceDetails { get; set; }
        public DateTime? lastCheckIn { get; set; }
        public string deviceManufacturer { get; set; }
    }

}
