using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.PickingList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class PDFQuotationProjectVM: PreInvoice
    {
        public CustomerVM CustomerVM { get; set; }
        public string ProyectName { get; set; }
        public List<SaleProjectItemVM> lst { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TotalIva { get; set; }
        public decimal? Total { get; set; }
        public PDFQuotationProjectVM(Model.Sale s,  string PrefixSale, decimal TAxIva) {

            this.NamePincking = s.Observations;
            this.Folio = string.Format("{0}{1}",PrefixSale, s.Folio);
            this._Company = new CompanyVM(s.Company);
            this.PurchaseOrder = s.PurchaseOrder;
            this.CustomerVM = new CustomerVM(s.Customer);
            this.ProyectName = s.ObservationsForCustomer;


            //TODO CONCEPTO
            List<SaleProjectItemVM> Item = new List<SaleProjectItemVM>();
            if (s.Sale_ProjectConcept.Any())
                foreach (var group in s.Sale_ProjectConcept.OrderBy(a => a.Index))
                    foreach (var item in group.Sale_ProjectConceptItem)
                        Item.Add(new SaleProjectItemVM(item));
            this.lst = Item;


            if (this.lst!=null && lst.Count() > 0)
            {
                this.TotalIva = s.Customer.Foreign || s.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1)?0: Tofixed._Tofixed((this.lst.Sum(a => a.SubTotal * TAxIva).Value / 100), 2);
                this.SubTotal = Tofixed._Tofixed(this.lst.Sum(a => a.SubTotal).Value, 2);
                this.Total = Tofixed._Tofixed((SubTotal + TotalIva).Value, 2);
            }
           
        }

        public PDFQuotationProjectVM() { }

    }
}