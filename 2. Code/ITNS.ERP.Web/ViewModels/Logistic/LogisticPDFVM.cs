using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Invoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Logistic
{
    public class LogisticPDFVM
    {

        public LogisticPDFVM()
        {
        }
        public CompanyVM _Company { get; set; }
        public CustomerVM _Customer { get; set; }
        public string POFolio { get; set; }
        public string Warhouse { get; set; }
        public string WarhouseRFC { get; set; }
        public string Comments { get; set; }

        #region Origen 
        public string OR_FullAddres { get; set; }
        #endregion 

        public decimal? Qyt_Box { get; set; }
        public decimal? DistancyKM { get; set; }
        public string UM_SAT { get; set; }
        public DateTime? ETD_WS { get; set; }
        public DateTime? ETDDate { get; set; }
        public List<LogDestinyVM> LogDestiny { get; set; }
        public List<InvoiceItemVM> LstInvoice { get; set; }
        public List<string> Picking { get; set; }
        public List<string> Trans { get; set; }
        public List<string> Sale { get; set; }


        public LogisticPDFVM(Model.Logistic log )
        {
            this.ETD_WS = log.ETD_WS;
            this.ETDDate = log.ETD; 
            this._Company = new CompanyVM(log.PurchaseOrder.Company); 
            this.POFolio = log.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder + log.PurchaseOrder.Folio;
            this.LstInvoice = new List<InvoiceItemVM>();
            this._Customer = new CustomerVM();
            this.Qyt_Box = log.Qyt_Box;
            this.DistancyKM = log.DistancyKM;
            this.UM_SAT = log.UM_SAT;
            this.Comments = log.Comments;
            this.OR_FullAddres = log.OR_FullAddres;
            this.Warhouse = log.WarehouseOR!=null? log.WarehouseOR.Name:"";
            this.WarhouseRFC = log.WarehouseOR != null ? log.WarehouseOR.Provider!=null?log.WarehouseOR.Provider.RFC:"":"";
            this.LogDestiny = new List<LogDestinyVM>();
            this.Picking = new List<string>();
            this.Trans = new List<string>();
            this.Sale = new List<string>();
            int Index = 1;
            foreach (var i in log.Logistic_Destiny)
            {
                var c = new LogDestinyVM(i);
                c.Index = Index;
                this.LogDestiny.Add(c);
                this.LstInvoice.AddRange(c.LstInvoice);
                this.Picking.AddRange(c.S_PikingList);
                this.Trans.AddRange(c.S_Transfer);
                this.Sale.AddRange(c.S_Sale);
                if (c.Customer.Name != null)
                {
                    this._Customer = c.Customer;
                }
                Index++;
            }
        }
    }
}