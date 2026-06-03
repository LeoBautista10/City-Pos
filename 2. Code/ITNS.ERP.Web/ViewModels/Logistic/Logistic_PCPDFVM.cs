using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Invoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Logistic
{
    public class Logistic_PCPDFVM
    { 
        public Logistic_PCPDFVM()
        {
        }
        public CompanyVM _Company { get; set; }  

        public string TruckName { get; set; }
        public string TruckCode { get; set; }
        public string TruckPlaca { get; set; }
        public string Date { get; set; } 

        public List<Logistic_SalePDFVM> Logistic_SalePDFVM { get; set; }
        public Logistic_PCPDFVM(Model.IdentificacionVehicular log, DateTime Date)
        {
            this.Logistic_SalePDFVM = new List<Logistic_SalePDFVM>();
            this._Company = new CompanyVM(log.Company);
            this.TruckCode = log.Code;
            this.TruckName = log.Name;
            this.TruckPlaca = log.Placa;
            this.Date = Date.ToShortDateString();

            foreach (var i in log.Sale.Where(w=> w.ProgramLoadDate==Date && w.SA_StatusId_FK != 7))
            {
                foreach (var ii in i.SaleItem)
                {
                    this.Logistic_SalePDFVM.Add(new Logistic.Logistic_SalePDFVM(ii));
                }
            }
        }
    }
     
    public class Logistic_SalePDFVM
    {
        public Logistic_SalePDFVM()
        {
        }

        public string Folio { get; set; }
        public string Customer { get; set; }
        public string ShipTo { get; set; }
        public string Warhouse { get; set; }
        public string Seller { get; set; }
        public string CodeArticle { get; set; }
        public string Article { get; set; }
        public decimal Quantity { get; set; }
        public string Comment { get; set; }

        public Logistic_SalePDFVM(Model.SaleItem log )
        {
            this.Folio = log.Sale.Company.CompanyStartFolio.PrefixSale + log.Sale.Folio;
            this.Customer = log.Sale.Customer.Name;
            this.ShipTo = log.Sale.CustomerShipTo.FullAddres;
            this.Warhouse = log.Sale.Warehouse.Name;
            this.Seller = log.Sale.User_Seller.FullName;
            this.CodeArticle = log.Article.Code;
            this.Article = log.Article.Name;
            this.Quantity = log.Quantity;
            this.Comment = log.Comments;
        }
    }
}