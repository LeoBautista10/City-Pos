using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Production.Planning
{
    public class WeekMachineListVM
    {
        public string Planning { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public string Sale { get; set; }
        public decimal Requested { get; set; }
        public decimal Planned { get; set; }
        public string Material { get; set; }
        public string UM { get; set; }
        public decimal AmountMaterial { get; set; }
        public decimal Scheduled { get; set; }
        public decimal Stock { get; set; }


        public WeekMachineListVM(PlanningMaterial pm, bool? Scheduled)
        {
      

            this.Planning = string.Format("{0}{1}", pm.PlanningHead.Company.CompanyStartFolio.PrefixPlanning, pm.PlanningHead.Folio);
            
            this.Article = string.Format("{0} | {1}", pm.PlanningHead.SaleItem.Article.Code, pm.PlanningHead.SaleItem.Article.Name);
            this.Sale = string.Format("{0}{1}-{2}"
                ,pm.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,pm.PlanningHead.SaleItem.Sale.Folio
                ,pm.PlanningHead.SaleItem.Index
                );
            this.Requested = pm.PlanningHead.SaleItem.Quantity;
            this.Planned = pm.PlanningHead.PlanningMachine.FirstOrDefault().QtyPize;
            this.Material = string.Format("{0} | {1}", pm.Article.Code, pm.Article.Name);
            this.UM = string.Format("{0}", pm.Article.UnitOfMeasure.Code);
            this.AmountMaterial = pm.QtyPize;
            this.Scheduled = pm.PlanningHead.PlanningMachine.FirstOrDefault().Scheduled == true ? pm.QtyPize : 0;

            this.Stock = pm.Article.WarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum();
        }

        public WeekMachineListVM() { }
    }
}