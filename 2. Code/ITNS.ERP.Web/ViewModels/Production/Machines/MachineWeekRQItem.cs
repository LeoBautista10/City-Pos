using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Production.Machines
{
    public class MachineWeekRQItem
    {
        public string SaleFolio { get; set; }
        public int SaleId { get; set; }
        public int PlanningId { get; set; }
        public string FolioRQ { get; set; }
        public decimal Hours { get; set; }
        public string usuario { get; set; }
        public string DateCreate { get; set; }

        public MachineWeekRQItem()
        { }
    }
}