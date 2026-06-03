using System.Collections.Generic;
using ITNS.ERP.Model;

namespace ITNS.ERP.Model
{
    public class Machine : CommonCat
    {
        public Machine()
        {
            this.ProductionData_Machine = new HashSet<ProductionDataMachine>();
            this.ProductionData_OptionalMachine = new HashSet<ProductionDataMachine>();
            this.ProductionData_History_Machine = new HashSet<ProductionData_HistoryMachine>();
            this.ProductionData_History_OptionalMachine = new HashSet<ProductionData_HistoryMachine>();
            this.PlanningMachine = new HashSet<PlanningMachine>();
            this.PlanningMachineRecordExtras = new HashSet<PlanningMachineRecordExtras>();
            this.PlanningWeek = new HashSet<PlanningWeek>();
            this.PlanningClose_Machine = new HashSet<PlanningClose_Machine>();
            this.Maintenance = new HashSet<Maintenance>();
            this.RQ_ProcessItem = new HashSet<RequestQuotationProcessItem>();
            this.RQ_OptionalProcessItem = new HashSet<RequestQuotationProcessItem>();
            this.Sam_Engineer = new HashSet<SampleApplicationEngineer>();
            this.Sam_Machine = new HashSet<SampleApplicationProcess>();
            this.Sam_OptionalMachine = new HashSet<SampleApplicationProcess>();
            this.ANP_Planning_Machines = new HashSet<ANP_Planning_Machines>();
            this.ANP_Process_Machines = new HashSet<ANP_Process_Machines>();
            
        }

        public int Cat_ProcessId_FK { get; set; }
        public int HourDefault { get; set; }
        public int Cat_LocationId_FK { get; set; }
        


        public virtual Company Company { get; set; }
        public virtual Process Process { get; set; }
        public virtual Location Location { get; set; }
        public virtual LaborAndIndirectCosts LaborAndIndirectCosts { get; set; }
        public virtual ICollection<RequestQuotationProcessItem> RQ_ProcessItem { get; set; }
        public virtual ICollection<RequestQuotationProcessItem> RQ_OptionalProcessItem { get; set; }
        public virtual ICollection<ProductionDataMachine> ProductionData_Machine { get; set; }
        public virtual ICollection<ProductionDataMachine> ProductionData_OptionalMachine { get; set; }
        public virtual ICollection<ProductionData_HistoryMachine> ProductionData_History_Machine { get; set; }
        public virtual ICollection<ProductionData_HistoryMachine> ProductionData_History_OptionalMachine { get; set; }
        public virtual ICollection<PlanningMachine> PlanningMachine { get; set; }
        public virtual ICollection<PlanningMachineRecordExtras> PlanningMachineRecordExtras { get; set; }
        public virtual ICollection<PlanningWeek> PlanningWeek { get; set; }
        public virtual ICollection<PlanningClose_Machine> PlanningClose_Machine { get; set; }
        public virtual ICollection<Maintenance> Maintenance { get; set; }
        public virtual ICollection<SampleApplicationEngineer> Sam_Engineer { get; set; }
        public virtual ICollection<SampleApplicationProcess> Sam_Machine { get; set; }
        public virtual ICollection<SampleApplicationProcess> Sam_OptionalMachine { get; set; }
        public virtual ICollection<ANP_Planning_Machines> ANP_Planning_Machines { get; set; }
        public virtual ICollection<ANP_Process_Machines> ANP_Process_Machines { get; set; }
    }
}
