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
    public class ANP_ProcessVM
    {
        public int? Id { get; set; }
        public int? TypeProcess { get; set; }
        public string FolioInstructionProcess { get; set; }
        public int? TypePackingId { get; set; }
        public string TypePacking { get; set; }
        public int? QuantityPacking { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string dateString { get; set; }
        public string Observation { get; set; }
        public List<ANP_Process_MachinesVM> LstMachines { get; set; }
        public ANP_ProcessVM() { }
        public ANP_ProcessVM(ANP a)
        {
            this.Id = a.ANP_Process.Select(x => x.Id).FirstOrDefault();
            this.TypeProcess= a.ANP_Process.Select(x => x.TypeProcess).FirstOrDefault();
            this.FolioInstructionProcess = a.ANP_Process.Select(x => x.FolioInstructionProcess).FirstOrDefault();
            this.TypePackingId= a.ANP_Process.Select(x => x.TypePackingId_FK).FirstOrDefault();
            this.QuantityPacking= a.ANP_Process.Select(x => x.QuantityPacking).FirstOrDefault();
            this.ReleaseDate= a.ANP_Process.Select(x => x.ReleaseDate).FirstOrDefault();

            this.Observation= a.ANP_Process.Select(x => x.Observation).FirstOrDefault();
            this.TypePacking=a.ANP_Process.Select(x => x.TypePacking.Name).FirstOrDefault();

            List<ANP_Process_MachinesVM> ANP_PlanningMachine = new List<ANP_Process_MachinesVM>();
            foreach (var planning in a.ANP_Process)
            {
                foreach (var machine in planning.ANP_Process_Machines)
                {
                    ANP_PlanningMachine.Add(new ANP_Process_MachinesVM(machine));
                }
            }
            this.LstMachines = ANP_PlanningMachine;
        }
    }
}