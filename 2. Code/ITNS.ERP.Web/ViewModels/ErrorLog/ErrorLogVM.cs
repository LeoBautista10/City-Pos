using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.ErrorLog
{
    public class ErrorLogVM
    {
        public int? CompanyId { get; set; }
        public string AppName { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public int? ProcessId { get; set; }
        public int? ReferenceId { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public DateTime Created_Date { get; set; }


        public ErrorLogVM(Model.ErrorLog m)
        {
            this.ActionName = m.ActionName;
            this.AppName = m.AppName;
            this.CompanyId = m.CompanyId;
            this.ControllerName = m.ControllerName;
            this.Error = m.Error;
            this.ErrorDescription = m.ErrorDescription;
            this.ProcessId = m.ProcessId;
            this.ReferenceId = m.ReferenceId;
            this.Created_Date = m.Created_Date;
        }


        public ErrorLogVM() { }

    }
}