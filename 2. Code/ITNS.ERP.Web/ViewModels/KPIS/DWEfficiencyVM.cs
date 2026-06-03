using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class DWEfficiencyVM
    {
        public string Sale { get; set; }
        public int PlanningHeadId { get; set; }
        public string Planning { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public int ArticleId { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string DWs { get; set; }
        public decimal StandardQuantity { get; set; }
        public decimal QuantityUsed { get; set; }
        public bool InStandard { get; set; }
        public decimal Percentage_STD_Real { get; set; }
        public string Warehouse { get; set; }

        public DWEfficiencyVM(PlanningHead ph)
        {
            this.Sale = string.Format("{0}{1}-{2}"
                ,ph.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,ph.SaleItem.Sale.Folio
                ,ph.SaleItem.Index
                );
            this.PlanningHeadId = ph.Id;
            this.Planning = string.Format("{0}{1}"
                ,ph.Company.CompanyStartFolio.PrefixPlanning
                ,ph.Folio
                );
            this.Year = ph.PlanningMachine.FirstOrDefault().PlanningWeek.Year;
            this.Week = ph.PlanningMachine.FirstOrDefault().PlanningWeek.Week;
        }

        public DWEfficiencyVM() { }
    }
}