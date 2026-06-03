using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class LogVM
    {
        public string User { get; set; }

        public int StatusId { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
        public int Hours { get; set; }
        public string CauseRejection { get; set; }
        public string DepartmentReject { get; set; }
        public string DepartmentReturn { get; set; }
        public string Observation { get; set; }


        public LogVM(RequestQuotationLog rl)
        {
            this.User = rl.User.FullName;
            this.StatusId = rl.Sys_RequestQuotationStatusId_FK;
            this.Status = rl.RequestQuotationStatus.Name;
            this.Date = rl.Created_Date;
            this.Hours = rl.Hours;
            this.CauseRejection = rl.Cat_CauseRejectionId_FK == null ? "" : rl.CauseRejection.Name;
            this.DepartmentReject = rl.DepartmentReject;
            this.DepartmentReturn = rl.DepartmentReturn;
            this.Observation = rl.Observation;
        }

        public LogVM() { }
    }
}