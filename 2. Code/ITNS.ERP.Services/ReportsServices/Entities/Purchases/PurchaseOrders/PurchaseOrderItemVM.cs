using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Purchases.PurchaseOrders
{
    public class PurchaseOrderItemVM
    {
        public int StatusId { get; set; }
        public string Folio { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime RequiredDate { get; set; }
        public string Provider { get; set; }
        public string Warehouse { get; set; }
        public string Currency { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string UM { get; set; }
        public decimal Quantity { get; set; }
        public decimal QuantityKG { get; set; }
        public decimal UnitCost { get; set; }
        public decimal UnitCostMXN { get; set; }
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }
        public decimal SubtotalMXN { get; set; }
        public decimal ExchangeRate { get; set; }
        public bool IntegratedCost { get; set; }
        public bool Temporary { get; set; }
        public int BuyerId { get; set; }
        public string Buyer { get; set; }
        public int POId { get; set; }
        public string Buyer2 { get; set; }
        public string Brand { get; set; }
        public bool Recibed { get; set; }
        public decimal ToQuantity { get; set; }

        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string Class { get; set; }
        public DateTime? ReceptionDate { get; set; }

        public string InvoiceFolio { get; set; }
        public int? InvoiceStatusId { get; set; }
        public string InvoiceStatus { get; set; }
        public DateTime? DateInvoice { get; set; }
        public DateTime? DatePaid { get; set; }
        public string Incoterm { get; set; }
        public string CityIncoterm { get; set; }
        public string StatusRow { get; set; }
        public string Observations { get; set; }
        public string DestinationRegion { get; set; }
        public PurchaseOrderItemVM(PurchaseOrderItem poi)
        {

            this.Class = poi.Article.Class.Name;
            this.StatusId = poi.PurchaseOrder.Sys_PurchaseStatusId_FK;
            this.POId = poi.PO_PurchaseOrderId_FK;
            this.Folio = string.Format("{0}{1}"
                , poi.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                , poi.PurchaseOrder.Folio
                );
            this.CreatedDate = poi.PurchaseOrder.Created_Date; ;
            this.RequiredDate = poi.PurchaseOrder.RequiredDate;
            this.Provider = string.Format("{0} | {1}"
                , poi.PurchaseOrder.Provider.Code
                , poi.PurchaseOrder.Provider.Name
                );

            if (poi.PurchaseOrder.WHS_WarehouseId_FK != null)
                this.Warehouse = string.Format("{0} | {1}"
                , poi.PurchaseOrder.Warehouse.Code
                , poi.PurchaseOrder.Warehouse.Name
                );

            this.UM = poi.UnitOfMeasureConversion?.UM_Convert_UnitOfMeasure.Code;
            this.Currency = poi.PurchaseOrder.Quotation.Currency.Code;
            this.ArticleCode = poi.Article.Code;
            this.ArticleName = poi.Article.Name;
            this.Quantity = poi.Quantity;
            this.QuantityKG = poi.Quantity / (poi.UnitOfMeasureConversion == null ? 1 : poi.UnitOfMeasureConversion.Equivalent);
            this.SubGroup = poi.Article.SubGroup.Name;
            this.Group = poi.Article.SubGroup.Group.Name;
            this.UnitCost = poi.UnitCost;
            this.Subtotal = poi.SubTotal;
            this.IVA = poi.PurchaseOrder.IVA == 0 ? 0 : poi.SubTotal * poi.PurchaseOrder.IVA / 100;
            this.Total = this.Subtotal + this.IVA;
            this.ExchangeRate = poi.PurchaseOrder.ExchangeRate;
            this.IntegratedCost = poi.PurchaseOrder.IntegratedCost == null ? false : poi.PurchaseOrder.IntegratedCost.Value;
            this.Temporary = poi.PurchaseOrder.ImportType != null && poi.PurchaseOrder.ImportType.Value;
            this.BuyerId = poi.Created_User;
            this.Buyer = string.Format("{0} {1}", poi.PurchaseOrder.User.Name, poi.PurchaseOrder.User.LastName);

            this.UnitCostMXN = poi.UnitCost * poi.PurchaseOrder.ExchangeRate;
            this.SubtotalMXN = this.Subtotal * poi.PurchaseOrder.ExchangeRate;

            this.Buyer2 = (poi.Buyers != null ? poi.Buyers.Code : "");
            this.Brand = (poi.Brand != null ? poi.Brand.Name : "");

            this.Recibed = poi.ReceptionItem.Count == 0 ? false : true;
            this.ToQuantity = poi.ReceptionItem.Count == 0 ? 0 : poi.ReceptionItem.Sum(s => s.ToReceive);
            if (poi.ReceptionItem.Count != 0)
            {
                this.ReceptionDate = poi.ReceptionItem.FirstOrDefault().Reception.Created_Date;
            }

            if (poi.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false).Count() > 0)
            {
                foreach (var pp in poi.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false).Select(s => s.PPInvoice))
                {
                    this.InvoiceFolio = pp.InvoiceFolio;
                    this.InvoiceStatus = pp.PPInvoiceStatus.Name;
                    this.InvoiceStatusId = pp.PP_InvoiceStatusID_FK;
                    this.DateInvoice = pp.InvoiceDate;
                    if (pp.PrograminDate != null)
                        this.DatePaid = pp.PrograminDate;
                    if (pp.PPTransactionInvoice.Count > 0)
                        this.DatePaid = pp.PPTransactionInvoice.Max(s => s.BankTransaction.Date_Bank);
                }
            }

            this.Incoterm = poi.PurchaseOrder.Incoterm?.Code;
            this.CityIncoterm = poi.PurchaseOrder.City?.Name;

            this.Observations = poi.ObservationsProvider;
            this.StatusRow = GetStatus(this.StatusId);
            this.DestinationRegion = poi.PurchaseOrder?.RegionDestination?.Name;
        }

        public PurchaseOrderItemVM()
        {

        }

        public static string GetStatus(int StatusId)
        {
            var StatusSale = "";
            switch (StatusId)
            {
                case 20:
                    StatusSale = Resource.Created;
                    break;
                case 21:
                    StatusSale = string.Format("{0} 1", Resource.InAuthorization);
                    break;
                case 22:
                    StatusSale = string.Format("{0} 2", Resource.InAuthorization);
                    break;
                case 23:
                    StatusSale = string.Format("{0} 3", Resource.InAuthorization);
                    break;
                case 24:
                    StatusSale = Resource.Authorized;
                    break;
                case 25:
                    StatusSale = Resource.Rejected;
                    break;
                case 26:
                    StatusSale = Resource.Cancelled;
                    break;
            }
            return StatusSale;
        }
    }
}
