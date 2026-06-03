using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Production.Planning
{
    public class PlanningWeekItem
    {
        public int Id { get; set; }
        public string Folio { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public int QtyPize { get; set; }
        public string UserName { get; set; }
        public string CreatedDate { get; set; }
        public int ActualWeek { get; set; }
        public int ActualYear { get; set; }
        public bool? Scheduled { get; set; }

        public List<PlanningMachinesItems> PlanningMachinesItems { get; set; }
        public List<PlanningMaterialVM> PlanningMaterialVM { get; set; }

        public PlanningWeekItem()
        { }

        public PlanningWeekItem(PlanningHead o, string PrefixPlanning)
        {
            Id = o.Id;
            Year = o.PlanningMachine.FirstOrDefault().PlanningWeek.Year;
            Week = o.PlanningMachine.FirstOrDefault().PlanningWeek.Week;
            QtyPize = o.QtyPize;
            PlanningMachinesItems = new List<PlanningMachinesItems>();
            PlanningMaterialVM = new List<PlanningMaterialVM>();
            Folio = string.Format("{0}{1}", PrefixPlanning, o.Folio);
            CreatedDate = o.Created_Date.ToString();
            UserName = o.UserCreate.FullName; 
            Scheduled = o.PlanningMachine.FirstOrDefault().Scheduled;
            foreach (var m in o.PlanningMachine)
            {
                PlanningMachinesItems.Add(new PlanningMachinesItems(m));
            }
            foreach (var m in o.PlanningMaterial)
            {

                PlanningMaterialVM.Add(new PlanningMaterialVM(m));
            }
        }
    }

    public class PlanningMachinesItems
    {
        public string Process { get; set; }
        public int PlanningWeek_ID { get; set; }
        public string Machine { get; set; }
        public decimal Hours { get; set; }

        public PlanningMachinesItems(PlanningMachine m)
        {
            this.Machine = m.Machine.Name;
            this.Hours = m.Hours;
            this.PlanningWeek_ID = m.Pln_PlanningWeekId_FK; 
        }

        public PlanningMachinesItems()
        { }
    }
}