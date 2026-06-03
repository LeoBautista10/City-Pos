using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Receptions
{
    public class PDFReceptionVM 
    {
        public string PurchaseOrderFolio { get; set; }
        public DateTime DatePurchaseOrder { get; set; }
        public DateTime PurchaseOrderRequiredDate { get; set; }
        public DateTime ReceptionDate { get; set; }
        public string Warehouse { get; set; }
        public string ReceptionFolio { get; set; }
        public CompanyVM _Company { get; set; }
        public ProviderVM Provider { get; set; }
        public string Provider_Code { get; set; }
        public string Provider_City { get; set; }
        public string Provider_State { get; set; }
        public string Provider_Country { get; set; }
        public List<PDFReceptionItemVM> Items { get; set; }
        public CustomAgentVM _CustomAgentVM { get; set; }
        public WarehouseVM _Warehouse { get; set; }
        public string Warehouse_City { get; set; }
        public string Warehouse_State { get; set; }
        public string Warehouse_Country { get; set; }
        public string Currency { get; set; }


        public PDFReceptionVM(Reception r)
        {
            this.PurchaseOrderFolio = string.Format("{0}{1}", r.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, r.PurchaseOrder.Folio);
            this.DatePurchaseOrder = r.PurchaseOrder.Created_Date;
            this.PurchaseOrderRequiredDate = r.PurchaseOrder.RequiredDate;
            this.ReceptionDate = r.Created_Date;
            //this.Provider = string.Format("{0} | {1}", r.PurchaseOrder.Provider.Code, r.PurchaseOrder.Provider.Name);
            this.Warehouse = string.Format("{0}", r.PurchaseOrder.Warehouse.Name);
            this.ReceptionFolio = string.Format("{0}{1}", r.Company.CompanyStartFolio.PrefixReception, r.Folio);
            this._Company = new CompanyVM(r.Company);
            List<PDFReceptionItemVM> Item = new List<PDFReceptionItemVM>();
            foreach (var item in r.ReceptionItem)
                Item.Add(new PDFReceptionItemVM(item));

            this.Items = Item;
            this.Provider = new ProviderVM(r.PurchaseOrder.Provider);
            this.Provider_Code = r.PurchaseOrder.Provider.Code;
            this.Provider_City = r.PurchaseOrder.Provider.City.Name;
            this.Provider_State = r.PurchaseOrder.Provider.City.State.Name;
            this.Provider_Country = r.PurchaseOrder.Provider.City.State.Country.Name;
            if (r.PurchaseOrder.Provider_CB != null)
                this._CustomAgentVM = new CustomAgentVM(r.PurchaseOrder.Provider_CB);

            this._Warehouse = new WarehouseVM(r.PurchaseOrder.Warehouse);
            this.Warehouse_City = r.PurchaseOrder.Warehouse.City.Name;
            this.Warehouse_State = r.PurchaseOrder.Warehouse.City.State.Name;
            this.Warehouse_Country = r.PurchaseOrder.Warehouse.City.State.Country.Name;
            this.Currency = r.PurchaseOrder.Quotation.Currency.Name;

        }

        public PDFReceptionVM() { }
    }
}