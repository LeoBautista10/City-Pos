using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Maintenances;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.MaintenanceWorkOrder
{
    public class MaintenanceWorkOrderFileVM : MaintenanceFileVM
    {
        public MaintenanceWorkOrderFileVM(MaintenanceFile mf)
        {
            this.Id = mf.Id;
            this.Name = string.Format("{0}", mf.Name);
        }

        public MaintenanceWorkOrderFileVM() { }
    }
}