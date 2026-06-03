using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Interbank_Transfer.Queries
{
    public class DAASGetInterbankTransferSchedulesVM
    {
        public string issuerAccountNumber { get; set; }
        public List<DAASGetInterbankTransferScheduleList> transferScheduleList { get; set; }


    }
    public class DAASGetInterbankTransferScheduleList
    {
        public string transferScheduleId { get; set; }
        public string recipientAccountId { get; set; }
        public double amount { get; set; }
        public string concept { get; set; }
        public string numericalReference { get; set; }
        public string type { get; set; }
        public int sendReminder { get; set; }
        public string accountType { get; set; } 
        public DAASGetInterbankTransferSchedule schedule { get; set; }
    }
    public class DAASGetInterbankTransferSchedule
    {
        public int frequency { get; set; }
        public int period { get; set; }
        public DateTime initialDate { get; set; }
        public DateTime? finalDate { get; set; }
        public int? numberExecutions { get; set; }
    }
}
