using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.KnoxGuard
{
    #region API

    public class KgSendMessageRequestApiVM
    {
        public string deviceUid { get; set; }
        public string tel { get; set; }
        public bool enableFullscreen { get; set; }
        public string message { get; set; }
    }

    #endregion

}
