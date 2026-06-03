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
    public class ANP_Process_MachinesVM
    {
        public int? ANP_ProcessId { get; set; }
        public int MachineId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int? Order { get; set; }
        public decimal? Hours { get; set; }
        public ANP_Process_MachinesVM() { }
        public ANP_Process_MachinesVM(ANP_Process_Machines anp_p_m)
        {
            this.ANP_ProcessId = anp_p_m.ANP_ProcessId_FK;
            this.MachineId = anp_p_m.MachineId_FK;
            this.Name = anp_p_m.Name;
            this.Location = anp_p_m.Location;
            this.Order = anp_p_m.Order;
            this.Hours = anp_p_m.Hours;
        }
    }
}