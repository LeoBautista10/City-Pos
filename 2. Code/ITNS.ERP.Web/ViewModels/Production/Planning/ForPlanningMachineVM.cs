using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Production.Planning
{
    public class ForPlanningMachineVM
    {
        public string PlanningM { get; set; }
        public string ArticleM { get; set; }
        public string Order { get; set; }
        public string Machine { get; set; }
        public decimal TotalQty { get; set; }
        public decimal AmountMachine { get; set; }
        public decimal ScheduledM { get; set; }

        public ForPlanningMachineVM(PlanningMachine pmm, bool? Scheduled)
        {
            this.PlanningM = string.Format("{0}{1}", pmm.PlanningHead.Company.CompanyStartFolio.PrefixPlanning, pmm.PlanningHead.Folio);
            this.ArticleM = string.Format("{0} | {1}", pmm.PlanningHead.SaleItem.Article.Code, pmm.PlanningHead.SaleItem.Article.Name);
            this.Order = string.Format("{0}{1}-{2}"
                , pmm.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                , pmm.PlanningHead.SaleItem.Sale.Folio
                , pmm.PlanningHead.SaleItem.Index
                );
            this.Machine = string.Format("{0} | {1}", pmm.Machine.Code, pmm.Machine.Name);
            this.TotalQty = pmm.QtyPize;
            this.AmountMachine = pmm.Hours;
            this.ScheduledM = pmm.PlanningHead.PlanningMachine.FirstOrDefault().Scheduled == true ? pmm.Hours : 0;
        }

        public ForPlanningMachineVM(PlanningMachine pmm)
        {
            this.PlanningM = string.Format("{0}{1}", pmm.PlanningHead.Company.CompanyStartFolio.PrefixPlanning, pmm.PlanningHead.Folio);
            this.ArticleM = string.Format("{0} | {1}", pmm.PlanningHead.SaleItem.Article.Code, pmm.PlanningHead.SaleItem.Article.Name);
            this.Order = string.Format("{0}{1}-{2}"
                , pmm.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                , pmm.PlanningHead.SaleItem.Sale.Folio
                , pmm.PlanningHead.SaleItem.Index
                );
            this.Machine = string.Format("{0} | {1}", pmm.Machine.Code, pmm.Machine.Name);
            this.TotalQty = pmm.QtyPize;
            this.AmountMachine = pmm.Hours;
            this.ScheduledM = pmm.PlanningHead.PlanningMachine.FirstOrDefault().Scheduled == true ? pmm.Hours : 0;
        }

        public ForPlanningMachineVM() { }
    }
}