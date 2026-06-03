using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class PurchaseOrderReceptionArticleVM
    {
        public int Id { get; set; }
        public int StatusId { get; set; }
        public string Folio { get; set; }
        public DateTime Date { get; set; }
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
        public string Group3 { get; set; }
        public string Class { get; set; }
        public DateTime? ReceptionDate { get; set; }

        public string InvoiceFolio { get; set; }
        public int? InvoiceStatusId { get; set; }
        public string InvoiceStatus { get; set; }
        public DateTime? DateInvoice { get; set; }
        public DateTime? DatePaid { get; set; }
        public string ObvservationOC { get; set; }
        public string ItemDescription { get; set; }
        public string Model { get; set; }
        public string Serie { get; set; }
        public string Tickets { get; set; }
        public string TicketDate { get; set; } // Nueva propiedad
        public string Estatus { get; set; }
        public string Month { get; set; }
        public DateTime DateRecived { get; set; }
        public List<ReceptionItemVM> ReceptionItemList { get; set; } = new List<ReceptionItemVM>();

        public List<string> SeriesList { get; set; } = new List<string>();

        public PurchaseOrderReceptionArticleVM(PurchaseOrderItem poi)
        {
            this.Id = poi.Id;
            this.Class = poi.Article.Class.Name;
            this.StatusId = poi.PurchaseOrder.Sys_PurchaseStatusId_FK;
            this.POId = poi.PO_PurchaseOrderId_FK;
            this.Folio = string.Format("{0}{1}"
                , poi.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                , poi.PurchaseOrder.Folio
                );
            this.Date = poi.Created_Date;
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

            this.UM = poi.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.Currency = poi.PurchaseOrder.Quotation.Currency.Code;
            this.ArticleCode = poi.Article.Code;
            this.ArticleName = poi.Article.Name;
            this.Quantity = poi.Quantity;
            this.QuantityKG = poi.Quantity / poi.UnitOfMeasureConversion.Equivalent;
            this.SubGroup = poi.Article.SubGroup.Name;
            this.Group = poi.Article.SubGroup.Group.Name;
            this.Group3 = poi.Article?.ThirdGroup?.Name;
            this.UnitCost = poi.UnitCost;
            this.Subtotal = poi.SubTotal;
            this.IVA = poi.PurchaseOrder.IVA == 0 ? 0 : poi.SubTotal * poi.PurchaseOrder.IVA / 100;
            this.Total = this.Subtotal + this.IVA;
            this.ExchangeRate = poi.PurchaseOrder.ExchangeRate;
            this.IntegratedCost = poi.PurchaseOrder.IntegratedCost == null ? false : poi.PurchaseOrder.IntegratedCost.Value;
            this.Temporary = poi.PurchaseOrder.ImportType == null ? false : poi.PurchaseOrder.ImportType.Value;
            this.BuyerId = poi.Created_User;
            this.Buyer = string.Format("{0} {1}", poi.PurchaseOrder.User.Name, poi.PurchaseOrder.User.LastName);

            this.UnitCostMXN = poi.UnitCost * poi.PurchaseOrder.ExchangeRate;
            this.SubtotalMXN = this.Subtotal * poi.PurchaseOrder.ExchangeRate;

            this.Buyer2 = (poi.Buyers != null ? poi.Buyers.Code : "");
            this.Brand = (poi.Article.Cat_BrandId_FK != null ? poi.Article.Cat_Brand.Name : "");

            this.Recibed = poi.ReceptionItem.Count == 0 ? false : true;
            this.ToQuantity = poi.ReceptionItem.Count == 0 ? 0 : poi.ReceptionItem.Sum(s => s.ToReceive);
            if (poi.ReceptionItem.Count != 0)
            {


                List<ReceptionItemVM> listReception = new List<ReceptionItemVM>();
                poi.ReceptionItem.ToList().ForEach(item => listReception.Add(new ReceptionItemVM(item)));
                this.ReceptionItemList = listReception;




                //this.ReceptionDate = poi.ReceptionItem.FirstOrDefault().Reception.Created_Date;
                //this.Serie = string.Join(", ", poi.ReceptionItem
                //                        .Where(r => !string.IsNullOrEmpty(r.NoSerialized))
                //                        .Select(r => r.NoSerialized));



                //var series = poi.ReceptionItem
                //.Where(r => !string.IsNullOrEmpty(r.NoSerialized))
                //.Select(r => r.NoSerialized.Trim())
                //.Distinct()
                //.ToList();


                //this.SeriesList = series;
                //this.Serie = string.Join(", ", series); // Por compatibilidad si ya lo usas en otra vista


                var lotItems = poi.ReceptionItem
                                .Where(r => r.Warehouse_LotItem != null)
                                .Select(r => r.Warehouse_LotItem)
                                .ToList();

                //var tickets = GetTicketsFromFinishedLots(lotItems);

                //this.Tickets = string.Join(", ", tickets);

                var ticketData = GetTicketsFromFinishedLots(lotItems);

                this.Tickets = string.Join(", ", ticketData.Select(t => t.Ticket));
                this.TicketDate = string.Join(", ", ticketData.Select(t => $"{t.Ticket} ({t.Fecha:yyyy-MM-dd})"));


             



            }

            if (poi.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false).Count() > 0)
            {
                foreach (var pp in poi.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false && w.PPInvoice.CreditNote == false && w.PPInvoice.Pedimento == false).Select(s => s.PPInvoice))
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


            if (poi.PurchaseOrder.Quotation != null && poi.PurchaseOrder.Quotation.RequisitionItem.Any())
                this.ObvservationOC = poi.PurchaseOrder.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations;

            this.ItemDescription = string.Format("{0}-{1}-{2}-{3}", poi.Article.Name, poi.Article.Classification_2?.Name, poi.Article.Description, poi.Article.Cat_Brand?.Name);
            this.Model = poi.Article.Classification_2?.Name;

            this.Estatus = GetStatus(poi.PurchaseOrder.Sys_PurchaseStatusId_FK);
            this.Month = poi.Created_Date.ToString("MMMM");


        }


        

        private List<Warehouse_LotItem> GetChildrens(ICollection<Warehouse_LotItem> LotItems)
        {
            List<Warehouse_LotItem> Result = new List<Warehouse_LotItem>();
            foreach (var item in LotItems)
            {
                if (item.Warehouse_LotItem_Children != null && item.Warehouse_LotItem_Children.Any())
                {
                    Result.Add(item);
                    var _LotItems = GetChildrens(item.Warehouse_LotItem_Children);
                    Result.AddRange(_LotItems);
                }
                else
                    Result.Add(item);
            }

            return Result;
        }
        private List<(string Ticket, DateTime Fecha)> GetTicketsFromFinishedLots(ICollection<Warehouse_LotItem> lotItems)
        {
            var allLots = GetChildrens(lotItems);

            var finishedLots = allLots
                .Where(l => l.Finished && l.CurrentQuantity == 0)
                .ToList();

            var ticketTuples = finishedLots
                .SelectMany(l => l.Warehouse_Historical)
                .Where(h => h.Sys_HistoricalTypeMovementId_FK == 20 && !string.IsNullOrEmpty(h.ExtraInfo))
                .GroupBy(h => h.ExtraInfo)
                .Select(g => (
                    Ticket: g.Key,
                    Fecha: g.Min(h => h.Created_Date) // Asegúrate de usar la propiedad correcta de fecha
                ))
                .ToList();

            return ticketTuples;
        }


        private string GetStatus(int status)
        {
            switch (status)
            {
                case 20: return Resource.Created;
                case 21: return Resource.InAuthorization + " 1";
                case 22: return Resource.InAuthorization + " 2";
                case 23: return Resource.InAuthorization + " 3";
                case 24: return Resource.Authorized;
                case 25: return Resource.Rejected;
                case 26: return Resource.Cancelled;
                default: return "Desconocido";
            }
        }


        public PurchaseOrderReceptionArticleVM() { }
    }
}