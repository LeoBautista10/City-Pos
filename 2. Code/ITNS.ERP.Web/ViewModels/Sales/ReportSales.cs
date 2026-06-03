using ITNS.ERP.Web.ViewModels.Catalog;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class ReportSales
    {
        public CompanyVM CompanyVM { get; set; }
        public string Folio { get; set; }
        public CustomerShipToVM  _ShipTo { get; set; }
        public CustomerBillToVM _BillTo { get; set; }
        public DateTime DateOrder { get; set; }
        public DateTime CommitmentDate { get; set; }
        public string Incoterm { get; set; }
        public string Currency { get; set; }
        public List<ReportSalesItem> Items { get; set; }
        public bool Foreign { get; set; }
        public string Observation { get; set; }
        public string PaymentTerm { get; set; }
        public bool Autorized { get; set; }
        public bool ZeroRate { get; set; }
        public string Seller { get; set; }
        public string Warehouse { get; set; }
        public string Customer { get; set; }
        public string CustomerCode { get; set; }
        public decimal Iva { get; set; }
        public string POReference { get; set; }
        public string PhoneCustomer { get; set; }
        public DateTime? AuthorizationDate { get; set; }
        public string Currency_Name { get; set; }
        public string Incoterm_Name { get; set; }
        public string PaymentTerm_Name { get; set; }
        public string Reference { get; set; }
        public ReportSales(Model.Sale s)
        {

            this.DateOrder = s.Created_Date;
            this.CommitmentDate = s.CommitmentDate;
            this.Folio = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixSale, s.Folio);
            this.CompanyVM = new CompanyVM(s.Company);
            this._ShipTo = new CustomerShipToVM(s.CustomerShipTo);
            this._BillTo = new CustomerBillToVM(s.Customer.CustomerBillTo);
            this.Foreign = s.Customer.Foreign;
            this.Observation = s.ObservationsForCustomer;
            this.Incoterm = string.Format("{0}|{1}",s.Incoterm.Code, s.Incoterm.Name);
            this.PaymentTerm = string.Format("{0} | {1}", s.PaymentTerms.Code, s.PaymentTerms.Name);
            this.Currency = string.Format("{0} | {1}", s.Currency.Code, s.Currency.Name);
            this.Warehouse = string.Format("{0} | {1}", s.Warehouse.Code, s.Warehouse.Name);
            if (s.SA_StatusId_FK == 2 || s.SA_StatusId_FK == 4 || s.SA_StatusId_FK == 5)
                this.Autorized = true;
            else
                this.Autorized = false;

            this.Customer = string.Format("{0} | {1}", s.Customer.Code, s.Customer.Name);
            this.CustomerCode = s.Customer.Code;
            List<ReportSalesItem> SItem = new List<ReportSalesItem>();
            
            if (s.Sys_TypeSaleId_FK == (int)Model.System.enums.Sales.EnumTypeSales.NotaSalida)
            {
                foreach (var item in s.SaleItem.Where(a => a.Deleted != true))
                    foreach(var itemItems in item.ExitNoteItem)
                        SItem.Add(new ReportSalesItem(itemItems));
                    
                    
            }
            else
            {
                foreach (var item in s.SaleItem.Where(a=>a.Deleted!=true))
                    SItem.Add(new ReportSalesItem(item,s.Company.CompanySystemAlteration.DecimalPrecision));
            }
            
            

            this.Items = SItem;

            this.ZeroRate = s.IVA == 0;
            this.Iva = s.IVA;
            this.Seller = s.User_Seller?.FullName;
            this.POReference = s.PurchaseOrder;
            this.PhoneCustomer = s.Customer.PhoneNumber;
            this.AuthorizationDate = s.Authorized_Date;
            this.Currency_Name = s.Currency.Name;
            this.Incoterm_Name = s.Incoterm.Name;
            this.PaymentTerm_Name = s.PaymentTerms.Name;
            this.Reference = s.Reference;
        }
        public ReportSales() { }
    }
}