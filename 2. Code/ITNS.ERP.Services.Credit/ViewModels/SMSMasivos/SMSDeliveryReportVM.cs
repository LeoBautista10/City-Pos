using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.SMSMasivos
{
    public class SMSDeliveryReportVM : SMSReponseVM
    {
        public string message { get; set; }
        public List<SMSDeliveryReportReportVM> report { get; set; }
    }
    public class SMSDeliveryReportReportVM
    {
        public string name { get; set; }
        public string created_date { get; set; }
        public string reference { get; set; }
        public string number { get; set; }
        public string message { get; set; }
        public string sent_date { get; set; }
        public string status { get; set; }
        public string @operator { get; set; }
        public string type { get; set; }
    }
}
