using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.KnoxGuard
{
    #region API
    public class KgUploadInformationResponseApiVM
    {
        public string result { get; set; }
        public string status { get; set; }
        public List<KgUploadInfoDeviceResponseApiVM> devices { get; set; }
    }

    public class KgUploadInfoDeviceResponseApiVM
    {
        public string id { get; set; }
        public string imei { get; set; }
        public string serial { get; set; }
        public string model { get; set; }
        public string status { get; set; }
        public string error { get; set; }
    }

    #endregion

}
