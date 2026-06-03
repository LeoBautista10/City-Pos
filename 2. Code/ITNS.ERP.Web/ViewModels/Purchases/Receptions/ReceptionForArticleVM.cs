using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Receptions
{
    public class ReceptionForArticleVM
    {
        public string Reception { get; set; }
        public string PurchaseOrder { get; set; }
        public DateTime Date_PO { get; set; }
        public DateTime Date_PO_Required { get; set; }
        public DateTime Date_Reception { get; set; }
        public string Provider { get; set; }
        public string Article { get; set; }
        public decimal Quantity_PO { get; set; }
        public decimal Quantity_RE { get; set; }
        public decimal Quantity_RE_KG { get; set; } = 0;
        public int? Lot { get; set; }
        public int? LotItemFolio { get; set; }
        public int ReceptionId { get; set; }
        public int POId { get; set; } 
        public bool? Received { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; } 
        public string Brand { get; set; }
        public string Buyer2 { get; set; }
        public string UM { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public decimal UnitCostMXN { get; set; }
        public decimal SubtotalMXN { get; set; } 
        public string Class { get; set; }

        public string InvoiceFolio { get; set; }
        public string InvoiceStatus { get; set; }
        public DateTime? DateInvoice { get; set; }
        public DateTime? DatePaid { get; set; }

        public ReceptionForArticleVM(ReceptionItem ri)
        {
            this.Class = ri.PurchaseOrderItem.Article.Class.Name;
            this.Received = ri.Reception.PurchaseOrder.Received;
            this.ReceptionId = ri.RE_ReceptionId_FK;
            this.Reception = string.Format("{0}{1}"
                    ,ri.Reception.Company.CompanyStartFolio.PrefixReception
                    ,ri.Reception.Folio
                );
            this.POId = ri.Reception.PO_PurchaseOrderId_FK;
            this.PurchaseOrder = string.Format("{0}{1}"
                    ,ri.Reception.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                    ,ri.Reception.PurchaseOrder.Folio
                );
            this.Date_PO = ri.Reception.PurchaseOrder.Created_Date;
            this.Date_PO_Required = ri.Reception.PurchaseOrder.RequiredDate;
            this.Date_Reception = ri.Reception.Created_Date;
            this.Provider = string.Format("{0} | {1}"
                    ,ri.Reception.PurchaseOrder.Provider.Code
                    ,ri.Reception.PurchaseOrder.Provider.Name
                );
            this.Quantity_PO = ri.PurchaseOrderItem.Quantity;
            this.Quantity_RE = ri.ToReceive;

            this.Group = ri.PurchaseOrderItem.Article.SubGroup.Group.Name;
            this.SubGroup = ri.PurchaseOrderItem.Article.SubGroup.Name;
            this.Brand = ri.PurchaseOrderItem.Article.Cat_Brand ==null?"": ri.PurchaseOrderItem.Article.Cat_Brand.Name;
            this.Buyer2 = (ri.PurchaseOrderItem.Buyers != null ? ri.PurchaseOrderItem.Buyers.Code : "");
            this.Received = ri.Reception.PurchaseOrder.Received;
            this.UM = ri.UnitOfMeasureConversion?.UM_Convert_UnitOfMeasure?.Code;
            this.Currency = ri.PurchaseOrderItem.PurchaseOrder.Quotation.Currency.Code;
            this.ExchangeRate = ri.Reception.ExchangeRate;
            this.UnitCost = ri.PurchaseOrderItem.UnitCost;
            this.Subtotal = ri.PurchaseOrderItem.UnitCost * ri.ToReceive;
            this.Total = this.Subtotal;

            this.UnitCostMXN = ri.PurchaseOrderItem.UnitCost* this.ExchangeRate;
            this.SubtotalMXN = this.Subtotal * this.ExchangeRate;
            decimal KgWeight = 0;
            if (ri.WHS_WarehouseLotItemId_FK != null)
            {
                this.Lot = ri.Warehouse_LotItem.Warehouse_Lot.Lot;
                this.LotItemFolio = ri.Warehouse_LotItem.Folio;
                this.Article = string.Format("{0} | {1}"
                    ,ri.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                    ,ri.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );
                KgWeight = ri.Warehouse_LotItem.BoxAverangeWeight??0;
            }
            else
            {
                this.Article = string.Format("{0} | {1}"
                    , ri.PurchaseOrderItem.Article.Code
                    , ri.PurchaseOrderItem.Article.Name
                ); 
            }

            if (ri.PurchaseOrderItem.PurchaseOrder.IsManifiesto)
            {
                this.UnitCostMXN = ri.PurchaseOrderItem.UnitCost * ri.PurchaseOrderItem.PurchaseOrder.ExchangeRate;
                this.SubtotalMXN = this.Subtotal * this.ExchangeRate;
                this.Quantity_RE_KG = this.Quantity_RE * KgWeight;

                var po = ri.PurchaseOrderItem.PurchaseOrder;
                if (po.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false).Count() > 0)
                {
                    foreach (var pp in po.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false && w.PPInvoice.CreditNote == false)
                        .Select(s => s.PPInvoice))
                    {
                        this.InvoiceFolio = pp.InvoiceFolio;
                        this.InvoiceStatus = pp.PPInvoiceStatus.Name;
                        this.DateInvoice = pp.InvoiceDate;
                        if (pp.PrograminDate != null)
                            this.DatePaid = pp.PrograminDate;
                        if (pp.PPTransactionInvoice.Count > 0)
                            this.DatePaid = pp.PPTransactionInvoice.Max(s => s.BankTransaction.Date_Bank);
                    }
                    
                }
            }
        }
    }
}