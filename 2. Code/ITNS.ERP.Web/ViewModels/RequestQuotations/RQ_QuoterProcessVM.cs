using System;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_QuoterProcessVM
    {
        public int ProcessId { get; set; }
        public string Process { get; set; }
        public int? Hours { get; set; }
        public decimal MachineHourCost { get; set; }
        public string Machine { get; set; } 
        public decimal CostMachine { get; set; } 
        public decimal ManHourCost { get; set; }
        public decimal CostMan { get; set; }

        public RQ_QuoterProcessVM(RequestQuotationProcessItem rqpi)
        {
            this.ProcessId = rqpi.Machine.Cat_ProcessId_FK;
            this.Process = string.Format("{0} | {1}", rqpi.Machine.Process.Code, rqpi.Machine.Process.Name);
            this.Machine = string.Format("{0} | {1}", rqpi.Machine.Code, rqpi.Machine.Name);
            this.Hours = rqpi.Hours.Value;

            if (rqpi.Hours != null)
            {
                this.MachineHourCost = rqpi.Machine.LaborAndIndirectCosts?.MachineHourCost ?? 0m;
                this.ManHourCost = rqpi.Machine.LaborAndIndirectCosts?.ManHourCost ?? 0m;
            }
            else
            {
                this.MachineHourCost = 1;
                this.ManHourCost = 1;
            }

            if (rqpi.Hours != null)
            {
                this.CostMachine = rqpi.Hours.Value * this.MachineHourCost;
                this.CostMan = rqpi.Hours.Value * this.ManHourCost;
            }
            else
            {
                this.CostMachine = 0 * this.MachineHourCost;
                this.CostMan = 0 * this.ManHourCost;
            }
        }

        public RQ_QuoterProcessVM() { }
    }
}