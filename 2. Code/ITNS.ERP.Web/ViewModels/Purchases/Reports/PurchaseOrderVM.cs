using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Reports
{
    public class PurchaseOrderVM
    {
        public CompanyVM _Company { get; set; }
        public CustomerVM _Customer { get; set; }
        public DateTime DateOfIssue { get; set; }
        public string Folio { get; set; }
        public ProviderVM Provider { get; set; }
        public string Provider_City { get; set; }
        public string Provider_State { get; set; }
        public string Provider_Country { get; set; }
        public List<PurchaseOrderItemVM> Items { get; set; }
        public CustomAgentVM _CustomAgentVM { get; set; }
        public string Warehouse { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TotalIVA { get; set; }
        public decimal Total { get; set; }
        public string PaymentTerm { get; set; }
        public string Numbertxt { get; set; }
        public string UserCreated { get; set; }
        public string UserAuthorized { get; set; }
        public DateTime DateAuthorized { get; set; }
        public decimal Extension { get; set; }
        public DateTime DeliveryDate { get; set; }
        public decimal? RetentionAmount { get; set; }
        public bool Retention { get; set; }
        public string RetentionRate { get; set; }
        public decimal RateIVA { get; set; }
        public string Incoterm { get; set; }
        public string Observations { get; set; }
        public bool ExternalPO { get; set; }
        public string IncPO { get; set; }
        public WarehouseVM _Warehouse{get; set;}
        public string Warehouse_City { get; set; }
        public string Warehouse_State { get; set; }
        public string Warehouse_Country { get; set; }

        #region Logistic
        public bool ETD_W { get; set; }
        public DateTime? ETD_S { get; set; }
        public DateTime? ETD_E { get; set; }
        public bool ETA_W { get; set; }
        public DateTime? ETA_S { get; set; }
        public DateTime? ETA_E { get; set; }
        #endregion
        public string IncotermDirection { get; set; }
        public bool IsManifiesto { get; set; }
        public bool IsThisPurchaseOnConsignment { get; set; }
        public string Provider_Code { get; set; }
        public string Currency { get; set; }
        public string WHS_Name { get; set; }
        public string Incoterm_Name { get; set; }
        public string Incoterm_Code { get; set; }
        public string Currency_Name { get; set; }
        public bool ArticleService { get; set; }
        public bool Authorized { get; set; } = false;
        public string Reference { get; set; }
        public PurchaseOrderVM(Model.PurchaseOrder p)
    {
            this.Folio = string.Format("{0}{1}",p.Company.CompanyStartFolio.PrefixPurchaseOrder, p.Folio);
            this._Company = new CompanyVM(p.Company);
            this.Provider = new ProviderVM(p.Provider);
            this.Provider_City = p.Provider.City.Name;
            this.Provider_State = p.Provider.City.State.Name;
            this.Provider_Country = p.Provider.City.State.Country.Name;
            this.DateOfIssue = p.Created_Date;
            this.Warehouse = string.Format("{0}|{1}", p.Warehouse.Code, p.Warehouse.Name);
            //this.Warehouse = p.Warehouse.Name;
            this.RetentionAmount = p.RetentionAmount == null ? 0 : p.RetentionAmount.Value;
            this.Incoterm = p.Incoterm != null ? string.Format("{0}|{1}", p.Incoterm.Code, p.Incoterm.Name) : "";
            this.Subtotal = (this.RetentionAmount.Value+p.Total) - p.TotalIVA;//(p.Total+p.RetentionAmount==null?0:p.RetentionAmount.Value) - p.TotalIVA;
            this.TotalIVA = p.TotalIVA;
            this.Total = p.Total;
            this.PaymentTerm = p.PaymentTerms.Name;
            this.DeliveryDate = p.RequiredDate;
            if (p.Provider_CB != null)
                this._CustomAgentVM = new CustomAgentVM(p.Provider_CB);

            this.Retention = p.Retention;
            
            this.RetentionRate = p.ValueTaxes == null ? "" : string.Format("{0} {1}%", p.ValueTaxes.Taxes.Name, p.ValueTaxes.Value.ToString("#"));
            
            this._Warehouse = new WarehouseVM(p.Warehouse);
            this.Warehouse_City = p.Warehouse.City.Name;
            this.Warehouse_State = p.Warehouse.City.State.Name;
            this.Warehouse_Country = p.Warehouse.City.State.Country.Name;

            if (p.PurchaseOrderItem != null)
            {
                if (p.PurchaseOrderItem.FirstOrDefault() != null)
                {
                    if (p.PurchaseOrderItem.FirstOrDefault().RequisitionItem.Count > 0)
                    {
                        if (p.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault() != null)
                        {
                            if (p.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition != null)
                                this.Observations = p.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition.Observations;
                            else
                                this.Observations = "";
                        }
                    }
                }
            }
            else
                this.Observations = "";

            if (p.PurchaseOrderItem!=null)
            {
                List<PurchaseOrderItemVM> lst = new List<PurchaseOrderItemVM>();
                foreach (var item in p.PurchaseOrderItem)
                    lst.Add(new PurchaseOrderItemVM(item));

                this.Items = lst;

            }

            if(p.User!=null)
                this.UserCreated = p.User.FullName;
            this.RateIVA = p.IVA;

            this.ExternalPO = p.PO_External;
            this.IncPO = p.PurchaseOrderExternal_INC?.Folio.ToString();

            #region Logistic
            this.ETD_W = p.ETD_W;
            this.ETD_S = p.ETD_S;
            this.ETD_E = p.ETD_E;

            this.ETA_W = p.ETA_W;
            this.ETA_S = p.ETA_S;
            this.ETA_E = p.ETA_E;
            #endregion

            this.IncotermDirection =p.City==null?"": string.Format("{0}, {1}, {2}", p.City.State.Country.Code, p.City.State.Name, p.City.Name);
            this.IsManifiesto = p.IsManifiesto;
            this.IsThisPurchaseOnConsignment = p.IsThisPurchaseOnConsignment;

            if (p.IsManifiesto && p.PurchaseOrderItem.Any(a=>a.ReceptionItem.Count()>0))
            {
                this.Subtotal = p.PurchaseOrderItem.Where(a => a.Hidden).Sum(a => a.SubTotal);
                this.Total = this.Subtotal;
                
            }
            this.Provider_Code = p.Provider.Code;
            this.Currency = string.Format("{0} | {1}", p.Quotation.Currency.Code, p.Quotation.Currency.Name);
            this.WHS_Name = p.Warehouse.Name;
            this.Incoterm_Name = p.Incoterm != null ? string.Format("{0}", p.Incoterm.Name) : "";
            this.Incoterm_Code = p.Incoterm != null ? string.Format("{0}", p.Incoterm.Code) : "";
            this.Currency_Name = p.Quotation.Currency.Name;


            this.ArticleService = p.ArticleService;

            if (p.Sys_PurchaseStatusId_FK == 24)
                this.Authorized = true;

            this.Reference = p.Reference;
        }

        public PurchaseOrderVM() { }
    }
}