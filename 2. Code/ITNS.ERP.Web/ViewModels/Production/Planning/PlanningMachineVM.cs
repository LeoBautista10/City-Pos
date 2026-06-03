using ITNS.ERP.Model; 
using System.Collections.Generic; 
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Production.Planning
{
    public class PlanningMachineVM
    {
        public string Process { get; set; }
        public int MachineID { get; set; }
        public List<SelectListItem> MachineOption { get; set; }
        public int ProcessID { get; set; }
        public int Order { get; set; }
        public string Machine { get; set; }
        public decimal? Hours { get; set; }
        public decimal QtyHours { get; set; }
        public int Qty { get; set; }

        public int w1 { get; set; }
        public int y1 { get; set; }
        public int week1 { get; set; }
        public decimal Hd_w1 { get; set; }
        public decimal Hs_w1 { get; set; }
        public decimal Hp_w1 { get; set; }
        public decimal Hpornce_w1 { get; set; }
        public int Qty_w1 { get; set; }
        public decimal Hs_Schedule1 { get; set; }

        public int w2 { get; set; }
        public int y2 { get; set; }
        public int week2 { get; set; }
        public decimal Hd_w2 { get; set; }
        public decimal Hs_w2 { get; set; }
        public decimal Hp_w2 { get; set; }
        public decimal Hpornce_w2 { get; set; }
        public int Qty_w2 { get; set; }
        public decimal Hs_Schedule2 { get; set; }

        public int w3 { get; set; }
        public int y3 { get; set; }
        public int week3 { get; set; }
        public decimal Hd_w3 { get; set; }
        public decimal Hs_w3 { get; set; }
        public decimal Hp_w3 { get; set; }
        public decimal Hpornce_w3 { get; set; }
        public int Qty_w3 { get; set; }
        public decimal Hs_Schedule3 { get; set; }

        public int w4 { get; set; }
        public int y4 { get; set; }
        public int week4 { get; set; }
        public decimal Hd_w4 { get; set; }
        public decimal Hs_w4 { get; set; }
        public decimal Hp_w4 { get; set; }
        public decimal Hpornce_w4 { get; set; }
        public int Qty_w4 { get; set; }
        public decimal Hs_Schedule4 { get; set; }

        public List<WeekPlanningVM> Week { get; set; }

        public PlanningMachineVM()
        { }

        public PlanningMachineVM(ProductionDataMachine rqep)
        {
            this.ProcessID = rqep.Machine.Cat_ProcessId_FK;
            this.Process = string.Format("{0}-{1}", rqep.Machine.Process.Code, rqep.Machine.Process.Name);
            this.MachineID = rqep.Cat_MachineId_FK;
            this.Machine = string.Format("{0}-{1}", rqep.Machine.Code, rqep.Machine.Name);
            this.Order = rqep.Order;
            this.Hours = rqep.Hours;
            MachineOption = new List<SelectListItem>();
            MachineOption.Add(new SelectListItem
            {
                Text = rqep.Machine.Code + "-" + rqep.Machine.Name
                ,
                Value = rqep.Cat_MachineId_FK.ToString()
            });

            if (rqep.OptionalMachine != null)
                MachineOption.Add(new SelectListItem
                {
                    Text = rqep.OptionalMachine.Code + "-" + rqep.OptionalMachine.Name
                  ,
                    Value = rqep.Cat_OptionalMachineId_FK.ToString()
                });

            
        }
        public PlanningMachineVM(Machine rqep)
        {
            this.ProcessID = 0;
            this.Process = "";
            this.MachineID = rqep.Id;
            this.Machine = string.Format("{0}-{1}", rqep.Code, rqep.Name);
            this.Hours = rqep.HourDefault;
        }
    }
}