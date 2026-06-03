using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.KnoxGuard
{

    #region API

    #region GetPinWithPassKey
    public class KgGetPinWithPassKeyRequestApiVM
    {
        public string deviceUid { get; set; }
        public string challenge { get; set; }
    }

    public class KgGetPinWithPassKeyResponseApiVM
    {
        public string objectId { get; set; }
        public string requestedId { get; set; }
        public string result { get; set; }
        public string[] pinNumber { get; set; }
    }

    #endregion

    #region GetPinWithoutPassKey
    public class KgGetPinRequestApiVM
    {
        public string deviceUid { get; set; }
    }

    public class KgGetPinResponseApiVM
    {
        public string objectId { get; set; }
        public string requestedId { get; set; }
        public string result { get; set; }
        public string lockPin { get; set; }
    }
    #endregion

    #endregion
}
