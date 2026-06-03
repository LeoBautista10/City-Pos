using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.MoonFlow
{
    public class ResponseMoonFlowViewAPIBatchVM
    {
        public string id { get; set; }
        public string registerDate { get; set; }
        public string startDate { get; set; }
        public string finishDate { get; set; }
        public List<string> errors { get; set; }
        public string status { get; set; }
        public string type { get; set; }
    }
}
