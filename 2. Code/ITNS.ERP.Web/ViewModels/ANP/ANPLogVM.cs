using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.RequestQuotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels
{
    public class ANPLogVM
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


        public ANPLogVM(ANP_LOG rl)
        {
            this.User = rl.User.FullName;
            this.StatusId = rl.Sys_ANPStausId_FK;
            this.Status = rl.ANPStatus.Name;
            this.Date = rl.Created_Date;
            this.Hours = rl.Hours;
            this.CauseRejection = rl.CauseRejectionId_FK == null ? "" : rl.CauseRejection.Name;
            this.DepartmentReject = rl.DepartmentReject;
            this.DepartmentReturn = rl.DepartmentReturn;
            this.Observation = rl.Observation;
        }

        public ANPLogVM() { }
    }
}