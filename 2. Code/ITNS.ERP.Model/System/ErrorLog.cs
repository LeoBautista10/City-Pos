using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ErrorLog : CommonTableTrackingWithId
    {

        public ErrorLog()
        {
        }

        public int? CompanyId { get; set; }
        public string AppName { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public int? ProcessId { get; set; }
        public int? ReferenceId { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }

    }
}
