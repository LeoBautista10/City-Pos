using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.RequestQuotations;
using ITNS.ERP.Web.ViewModels.SampleApplication;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels
{
    public class ANP_Planning_MachinesVM
    {

        public int ANP_PlanningId { get; set; }
        public int MachineId { get; set; }
        public string Location { get; set; }
        public int Order { get; set; }
        public string Name { get; set; }
        public ANP_Planning_MachinesVM() { }
        public ANP_Planning_MachinesVM(ANP_Planning_Machines anp_m)
        {
            this.ANP_PlanningId = anp_m.ANP_PlanningId_FK;
            this.MachineId = anp_m.MachineId_FK;
            this.Location = anp_m.Location;
            this.Order = anp_m.Order;
            this.Name= string.Format("{0} | {1}", anp_m.Machine.Process.Code, anp_m.Machine.Process.Name);
        }

    }
}