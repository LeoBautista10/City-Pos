using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels
{
    public class ProviderPVM
    {
        #region PurchaseOrderVM
        public int Id { get; set; }
        public string Folio { get; set; }
        public DateTime Date { get; set; }
        public string Text_Date { get; set; }
        public DateTime RequiredDate { get; set; }
        public string Text_RequiredDate { get; set; }
        public int StatusId { get; set; }
        public int ProviderId { get; set; }
        public string Provider { get; set; }
        public int CurrencyId { get; set; }
        public string Currency { get; set; }
        public int? PaymentTermsId { get; set; }
        public string PaymentTerms { get; set; }
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string Group { get; set; }
        public bool? OpenPurchaseOrder { get; set; }
        public bool Foreign { get; set; }
        public int? CustomAgentId { get; set; }
        public bool? ImportType { get; set; }
        public bool? IntegratedCost { get; set; } 
        public decimal Total { get; set; }
        public string Text_Total { get; set; }
        public string ItemJson { get; set; }
        #endregion

        #region PPInvoice 
        public int InvoiceStatusId { get; set; }
        public string InvoiceFolio { get; set; }
        public string InvoiceStatusName { get; set; }
        public List<SelectListItem> InvoiceFileName { get; set; }
        public string PPinvoiceHistoricalJson { get; set; }
        public bool? in_use { get; set; }
        public bool? Received { get; set; }
        #endregion

        public ProviderPVM()
        {
            InvoiceFileName = new List<SelectListItem>(); 
        }

        public ProviderPVM(PurchaseOrder po, string prefixPO)
        {
            this.Id = po.Id;
            this.Folio = string.Format("{0}{1}", prefixPO, po.Folio); 
            this.Date = po.Created_Date;
            this.Text_Date = po.Created_Date.ToString();
            this.Text_RequiredDate = po.RequiredDate.ToShortDateString();
            this.Text_Total = string.Format("{0:c4}", po.Total);
            this.RequiredDate = po.RequiredDate;
            this.StatusId = po.Sys_PurchaseStatusId_FK;
            this.ProviderId = po.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.CurrencyId = po.Cat_ProviderId_FK;
            this.Currency = string.Format("{0} | {1}", po.Quotation.Currency.Code, po.Quotation.Currency.Name);
            this.PaymentTermsId = po.Cat_PaymentTermId_FK;
            this.PaymentTerms = string.Format("{0} | {1}", po.PaymentTerms.Code, po.PaymentTerms.Name);
            this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
            //this.in_use = false;
            this.Total = po.Total;
            this.OpenPurchaseOrder = po.OpenPurchaseOrder;

            this.Received = po.Received;
            this.Foreign = po.Provider.Foreign;
            this.ImportType = po.ImportType;
            this.IntegratedCost = po.IntegratedCost;

            List<PurchaseOrderItemVM> Item = new List<PurchaseOrderItemVM>();
            if (po.PurchaseOrderItem != null)
                foreach (var item in po.PurchaseOrderItem)
                    Item.Add(new PurchaseOrderItemVM(item));
             
            this.ItemJson = JsonConvert.SerializeObject(Item);

            InvoiceFileName = new List<SelectListItem>();
            if (po.PPInvoice.Count > 0)
            {
                PPInvoice PI = po.PPInvoice.FirstOrDefault();

                InvoiceStatusId = PI.PPInvoiceStatus.Id;
                InvoiceStatusName = PI.PPInvoiceStatus.Name;
                InvoiceFolio = PI.InvoiceFolio;
                InvoiceFileName = PI.PPInvoiceFile.Select(s => new SelectListItem { Value = s.Id + "", Text = s.Name }).ToList();

                List<PPInvoiceHistoricalVM> ItemPIH = new List<PPInvoiceHistoricalVM>();
                if (PI.PPInvoiceHistorical != null)
                    foreach (var item in PI.PPInvoiceHistorical)
                        ItemPIH.Add(new PPInvoiceHistoricalVM(item));

                this.PPinvoiceHistoricalJson = JsonConvert.SerializeObject(ItemPIH);
            }
        }
    }
}