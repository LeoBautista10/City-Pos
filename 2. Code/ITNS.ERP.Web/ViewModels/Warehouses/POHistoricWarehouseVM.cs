using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class POHistoricWarehouseVM
    {
        public POHistoricWarehouseVM() { }

        public DateTime Date { get; set; }
        public string PurchaseOrder { get; set; }
        public string Provider { get; set; }
        public string TypeProduct { get; set; }
        public string Country { get; set; }

        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string Currency { get; set; }
        public string UM { get; set; }
        public string InvoiceFolio { get; set; }
        public string InvoiceDate { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Total { get; set; }
        public decimal ExchangeRate { get; set; }

        public int? PurchaseOrderId_FK { get; set; }
        public int? Cat_ArticleId_FK { get; set; }
        public int? PurchaseOrderItemId_FK { get; set; }
        public POHistoricWarehouseVM(WarehousePOItem_Historical itemHistoric)
        {
            this.Date = new DateTime(itemHistoric.Year, itemHistoric.Month, itemHistoric.Day);
            if (itemHistoric.PPInvoiceId_FK == null)
            {
                this.PurchaseOrder = string.Format("{0}{1}", itemHistoric.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, itemHistoric.PurchaseOrder.Folio);
                this.Currency = itemHistoric.PurchaseOrder.Quotation.Currency.Code;
                this.PurchaseOrderId_FK = itemHistoric.PurchaseOrderId_FK;
                this.Provider = itemHistoric.PurchaseOrder.Provider.Name;
                this.ArticleCode = itemHistoric.Article.Code;
                this.ArticleName = itemHistoric.Article.Name;
                this.Cat_ArticleId_FK = itemHistoric.Cat_ArticleId_FK;
                this.TypeProduct = itemHistoric.Article.SubGroup.Group.Name;
                this.Country = itemHistoric.Article.SubGroup.Name;
                this.UM = itemHistoric.PurchaseOrderItem.UnitOfMeasureConversion?.UM_Base_UnitOfMeasure?.Code;
                this.Quantity = itemHistoric.PurchaseOrderItem.Quantity;
                this.UnitCost = itemHistoric.PurchaseOrderItem.UnitCost;
                this.Total = this.Quantity * this.UnitCost;
                this.ExchangeRate = itemHistoric.PurchaseOrder.ExchangeRate;
                if (itemHistoric.PurchaseOrder.PPInvoiceOC.Count != 0)
                {
                    PPInvoice inv = itemHistoric.PurchaseOrder.PPInvoiceOC.Where(a => a.PPInvoice.Complement != true
                                                    && a.PPInvoice.Advance != true
                                                    && a.PPInvoice.CreditNote != true
                                                    && a.PPInvoice.Third_Parties != true
                                                    && a.PPInvoice.Pedimento != true
                                                    && a.PPInvoice.PP_InvoiceStatusID_FK != 9).FirstOrDefault().PPInvoice;
                    if (inv != null)
                    {
                        this.ExchangeRate = inv.WinLostHistoryItem.Count() != 0 ?
                            inv.WinLostHistoryItem.OrderByDescending(w => w.Created_Date).FirstOrDefault().ExchangeRate_OR
                            : inv.Rate;
                        this.InvoiceFolio = inv.InvoiceFolio;
                        this.InvoiceDate = inv.InvoiceDate.Value.ToShortDateString();
                    }
                }
            }
            else
            {
                this.PurchaseOrder = "";
                this.Currency = itemHistoric.PPInvoice.Currency.Code;
                this.Provider = itemHistoric.PPInvoice.Provider.Name;
                this.ArticleCode = "";
                this.ArticleName = "";
                this.TypeProduct = "";
                this.Country = "";
                this.UM = itemHistoric.PPInvoice.UnitOfMeasure ==null?"": itemHistoric.PPInvoice.UnitOfMeasure.Code;
                this.Quantity = itemHistoric.Quantity;
                this.UnitCost = itemHistoric.UnitCost;
                this.Total = this.Quantity * this.UnitCost;

                this.InvoiceFolio = itemHistoric.PPInvoice.InvoiceFolio;
                this.InvoiceDate = itemHistoric.PPInvoice.InvoiceDate.Value.ToShortDateString();
                this.ExchangeRate = itemHistoric.PPInvoice.WinLostHistoryItem.Count() != 0 ?
                    itemHistoric.PPInvoice.WinLostHistoryItem.OrderByDescending(w => w.Created_Date).FirstOrDefault().ExchangeRate_OR
                    : itemHistoric.PPInvoice.Rate;

            }

        }

    }
}