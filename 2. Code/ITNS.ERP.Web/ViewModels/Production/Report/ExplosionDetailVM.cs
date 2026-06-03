using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.Production.Report
{
    public class ExplosionDetailVM
    {
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public DateTime Date { get; set; }
        public decimal Balance { get; set; }


        public ExplosionDetailVM(SaleItem si)
        {
            this.Name = string.Format("{0}{1}"
                ,si.Sale.Company.CompanyStartFolio.PrefixSale
                ,si.Sale.Folio
                );
            this.Quantity = (-1) * (si.Quantity - si.QuantityPickingList);
            this.Date = si.RequiredDate;
        }

        public ExplosionDetailVM(PlanningMachine pm)
        {
            this.Name = string.Format("{0}{1}"
                ,pm.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixPlanning
                ,pm.PlanningHead.SaleItem.Sale.Folio
                );
            this.Quantity = pm.QtyPize;
        }

        public ExplosionDetailVM() { }
    }
}