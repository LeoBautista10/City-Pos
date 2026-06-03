using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class PolicyProcessVM
    {

        public int Sys_PolicyProcessTypeId_FK { get; set; }
        public string PolicyProcessType { get; set; }
        public int ProcessItemCount { get; set; }
        public int PolicyItemCount { get; set; }

        public PolicyProcessVM(SyncPOL m)
        {
        }


        public PolicyProcessVM() { }

    }
}