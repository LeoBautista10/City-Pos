using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Internal_Transfers.Queries
{
    public class DAASGetInternalTransferSchedulesVM
    {
        public string issuerAccountNumber { get; set; }
        public List<DAASGetInternalTransferScheduleList> transferScheduleList { get; set; }
    }
    public class DAASGetInternalTransferSchedule
    {
        public int frequency { get; set; }
        public int period { get; set; }
        public object initialDate { get; set; }
        public int numberExecutions { get; set; }
        public long? finalDate { get; set; }
    }

    public class DAASGetInternalTransferScheduleList
    {
        public string transferScheduleId { get; set; }
        public string recipientAccountId { get; set; }
        public double amount { get; set; }
        public string transferDescription { get; set; }
        public DAASGetInternalTransferSchedule schedule { get; set; }
        public int sendReminder { get; set; }
    }
}
