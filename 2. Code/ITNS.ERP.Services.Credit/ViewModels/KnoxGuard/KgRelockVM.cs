using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITNS.ERP.Model.System.enums.Creditos;

namespace ITNS.ERP.Services.Credit.ViewModels.KnoxGuard
{

    public class KgRelockParamsVM
    {
        public string IMEI { get; set; }
        public DateTime NextLockDate { get; set; }
        public int? UserId { get; set; } = 1;
        public List<KgRelockActionParamsVM> ActionList { get; set; }
    }

    public class KgRelockActionParamsVM
    {
        public KgRelockActions Action { get; set; }
        public DateTime TimeStamp { get; set; }
        public string Message { get; set; }
    }

    #region API

    public class KgRelockActionRequestApiVM
    {
        public string action { get; set; }
        public long timestamp { get; set; }
        public string message { get; set; }
    }

    public class KgRelockTimestampRequestApiVM
    {
        public KgRelockTimestampRequestApiVM()
        {
            actions = new List<KgRelockActionRequestApiVM>();
        }
        public string deviceUid { get; set; }
        public List<KgRelockActionRequestApiVM> actions { get; set; }
    }
    #endregion

}
