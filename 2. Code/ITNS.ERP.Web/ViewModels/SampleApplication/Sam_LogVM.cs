using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class Sam_LogVM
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

        public Sam_LogVM(SampleApplicationLog sal)
        {
            this.User = sal.UserDetail.FullName;
            this.StatusId = sal.SampleApplicationStatusId_FK;
            this.Status = sal.SampleApplicationStatus.Status;
            this.Date = sal.Created_Date;
            this.Hours = sal.Hours;
            this.CauseRejection = sal.CauseRejectionId_FK == null ? "" : sal.CauseRejection.Name;
            this.DepartmentReject = sal.DepartmentReject;
            this.DepartmentReturn = sal.DepartmentReturn;
            this.Observation = sal.Observation;
        }

        public Sam_LogVM() { }
    }
}