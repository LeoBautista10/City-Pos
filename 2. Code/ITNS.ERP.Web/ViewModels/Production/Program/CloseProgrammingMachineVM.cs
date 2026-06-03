using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.Program
{
    public class CloseProgrammingMachineVM
    {
        public int Order { get; set; }
        public string Procces { get; set; }
        public int MachineId { get; set; }
        public string Machine { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public int Day { get; set; }
        public decimal Hours { get; set; }
        public int Quantity { get; set; }
        public int Defective { get; set; }
        public decimal MachineHourCost { get; set; }
        public decimal MachineCost { get; set; }
        public decimal ManHourCost { get; set; }
        public decimal ManCost { get; set; }
        public bool? FinishedProduct { get; set; }


        public CloseProgrammingMachineVM(PlanningMachineRecord pmr)
        {
            var ProductionDataMachine = pmr.PlanningMachine.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault().ProductionDataMachine.FirstOrDefault(a => a.Cat_MachineId_FK == pmr.PlanningMachine.Cat_MachineId_FK);
            if (ProductionDataMachine == null)
            {
                ProductionDataMachine = pmr.PlanningMachine.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault().ProductionDataMachine.FirstOrDefault(a => a.Cat_OptionalMachineId_FK == pmr.PlanningMachine.Cat_MachineId_FK);
                if (ProductionDataMachine == null)
                    this.Order = 0;
                else
                    this.Order = ProductionDataMachine.Order;
            }
            else
                this.Order = ProductionDataMachine.Order;

            this.Procces = string.Format("{0} | {1}"
                ,pmr.PlanningMachine.Machine.Process.Code
                ,pmr.PlanningMachine.Machine.Process.Name
                );
            this.MachineId = pmr.PlanningMachine.Cat_MachineId_FK;
            this.Machine = string.Format("{0} | {1}"
                ,pmr.PlanningMachine.Machine.Code
                ,pmr.PlanningMachine.Machine.Name
                );
            this.Year = pmr.PlanningMachine.PlanningWeek.Year;
            this.Week = pmr.PlanningMachine.PlanningWeek.Week;
            this.Day = pmr.Day;
            this.Hours = pmr.Hours;
            this.Quantity = pmr.Quantity;
            this.Defective = pmr.Defective;
            this.MachineHourCost = pmr.PlanningMachine.Machine.LaborAndIndirectCosts == null ? 1 : pmr.PlanningMachine.Machine.LaborAndIndirectCosts.MachineHourCost;
            this.MachineCost = this.Hours * this.MachineHourCost;
            this.ManHourCost = pmr.PlanningMachine.Machine.LaborAndIndirectCosts == null ? 1 : pmr.PlanningMachine.Machine.LaborAndIndirectCosts.ManHourCost;
            this.ManCost = this.Hours * this.ManHourCost;
            this.FinishedProduct = pmr.PlanningMachine.FinishedProduct;
        }

        public CloseProgrammingMachineVM(PlanningClose_Machine pcm)
        {
            var ProductionDataMachine = pcm.PlanningClose.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault().ProductionDataMachine.FirstOrDefault(a => a.Cat_MachineId_FK == pcm.Cat_MachineId_FK);
            if (ProductionDataMachine == null)
            {
                ProductionDataMachine = pcm.PlanningClose.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault().ProductionDataMachine.FirstOrDefault(a => a.Cat_OptionalMachineId_FK == pcm.Cat_MachineId_FK);
                if (ProductionDataMachine == null)
                    this.Order = 0;
                else
                    this.Order = ProductionDataMachine.Order;
            }
            else
                this.Order = ProductionDataMachine.Order;

            this.Procces = string.Format("{0} | {1}"
                ,pcm.Machine.Process.Code
                ,pcm.Machine.Process.Name
                );
            this.MachineId = pcm.Cat_MachineId_FK;
            this.Machine = string.Format("{0} | {1}"
                ,pcm.Machine.Code
                ,pcm.Machine.Name
                );
            this.Year = pcm.Year;
            this.Week = pcm.Week;
            this.Day = pcm.Day;
            this.Hours = pcm.Hours;
            this.Quantity = Convert.ToInt32(pcm.Quantity);
            this.Defective = Convert.ToInt32(pcm.Defective);
            this.MachineHourCost = pcm.MachineHourCost;
            this.MachineCost = pcm.MachineCost;
            this.ManHourCost = pcm.ManHourCost;
            this.ManCost = pcm.ManCost;
            //this.FinishedProduct = pmr.PlanningMachine.FinishedProduct;
        }

        public CloseProgrammingMachineVM() { }
    }
}