using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.Invoices.Reports
{
    class InvoiceReportVM
    {
        public string Invoice { get; set; }
        public DateTime DateInvoice { get; set; }
        public string Order { get; set; }
        public DateTime? SaleItemRequiredDate { get; set; }
        public string Seller { get; set; }
        public string SellerImagen { get; set; }
        public int SellerId { get; set; }
        public int CustomerId { get; set; }
        public string Customer { get; set; }
        public string ShipTo { get; set; }
        public string Code { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public string UM { get; set; }
        public string CodeProd { get; set; }
        public string Brand { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string Class { get; set; }
        public string Buyer { get; set; }
        public string WarehouseSale { get; set; }
        public string Provider { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal PU { get; set; }
        public decimal PU_MXN { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Subtotal_MX { get; set; }
        public decimal Subtotal_USD { get; set; }
        public decimal IVA { get; set; }
        public decimal IVA_MX { get; set; }
        public decimal Total { get; set; }
        public decimal ToPay { get; set; }
        public decimal UnitCost { get; set; }
        public decimal? Utility { get; set; }
        public decimal? UtilityPercentage { get; set; }
        public int TypeInvoiceId { get; set; }
        public decimal SpecificCost { get; set; }

        public int SaleId { get; set; }
        public int InvoiceId { get; set; }
        public int? TypeOperarion { get; set; }

        public decimal MXN_TotalCost { get; set; }
        public decimal Utility_NetSalesProduct { get; set; }
        public decimal UtilityPercentage_NetSalesProduct { get; set; }
        public decimal TotalUtility_ReportForCustomer { get; set; }
        public decimal UtilityPercentage_ReportForCustomer { get; set; }

        /*
            Factura=1,
            NC_Finaciera = 2,
            NC_Devolucion = 3,
            Anticipio = 4,
            Servicio  = 5,
        */

        public decimal? Real_UnitCost_GIF { get; set; }
        public decimal? Real_UnitCost_Material { get; set; }
        public decimal? Real_UnitCost_MO { get; set; }
        public decimal? CostReal { get; set; }
        public decimal? CostTotalStandar { get; set; }
        public decimal? CostFinal { get; set; }


        public decimal? Real_UnitCost { get; set; }
        public decimal? Standar_Total_Material { get; set; }
        public decimal? Standar_Total_MO { get; set; }
        public decimal? Standar_Total_GIF { get; set; }
        public decimal? Standar_Total { get; set; }
        public decimal? Real_Total_Material { get; set; }
        public decimal? Real_Total_MO { get; set; }
        public decimal? Real_Total_GIF { get; set; }
        public decimal? Real_Total { get; set; }
        public decimal? Quantity { get; set; }
        public decimal AverageCostSale { get; set; }
        public decimal CostSaleAverage { get; set; }

        public string FolioPO { get; set; }
        public int Id_PO { get; set; }
        public List<string> FolioInvoiceProvider { get; set; }
        public decimal FollioInvoiceTotalP { get; set; }
        public decimal Direct_POR { get; set; }
        public string Comments { get; set; }
        public List<InvoiceReportItemLotVM> Lts_Lots { get; set; }
        //public List<NC_InvoiceAP> Lst_NC_InvociceAP { get; set; }
        public List<CommitionItemVM> Margen { get; set; }
        public bool NewClient { get; set; }

        public DateTime? DatePay { get; set; }
        public DateTime? LimitPaymentDate { get; set; }
        public int PaymentDays { get; set; }
        public List<NC_InvoiceAP> Lst_NC_InvociceAP { get; set; }
         
        

        public InvoiceReportVM(CFDI_InvoiceItem i, Currency USD_exchange, Warehouse_Historical _Historical = null)
        {

            
            try
            {
                this.DateInvoice = i.Created_Date;
                this.TypeOperarion = i.Invoice.Cat_TypeInvoiceId_FK;
                this.InvoiceId = i.InvoiceId_FK;

                if (i.SaleItem != null)
                {
                    this.Order = string.Format("{0}{1}-{2}", i.Invoice.Company.CompanyStartFolio.PrefixSale, i.SaleItem.Sale.Folio, i.SaleItem.Index);
                    this.SaleItemRequiredDate = i.SaleItem.RequiredDate;
                    this.SaleId = i.SaleItem.SA_SaleId_FK;
                }
                else
                {
                    switch (i.Invoice.Cat_TypeInvoiceId_FK)
                    {

                        case 2:
                            this.Order = Resource.CreditNoteFinancial;
                            break;
                        case 3:
                            this.Order = Resource.CreditNoteReturn;
                            break;
                        case 4:
                            this.Order = Resource.Advance;
                            break;
                        case 5:
                            this.Order = Resource.ServiceInvoice;
                            break;
                        case 6:
                            this.Order = Resource.Payment;
                            break;

                    }
                }

                this.TypeInvoiceId = i.Invoice.Cat_TypeInvoiceId_FK.Value;
                this.Seller = i.Invoice?.Customer?.User?.FullName;
                this.SellerId = i.Invoice.User.Id;
                if (i.SaleItem != null)
                {
                    if (i.SaleItem.Sale.User_Seller != null)
                    {
                        this.Seller = i.SaleItem.Sale.User_Seller.FullName;
                        this.SellerId = i.SaleItem.Sale.SellerId_FK.Value;
                    }
                    this.WarehouseSale = string.Format("{0} || {1}", i.SaleItem.Sale.Warehouse.Code, i.SaleItem.Sale.Warehouse.Name);
                }
                this.CustomerId = i.Invoice.Cat_CustomerId_FK;
                this.Customer = string.Format("{0} | {1}", i.Invoice.Customer.Code, i.Invoice.Customer.Name);
                this.Code = i.Article.Code;
                this.ArticleId = i.Cat_ArticleId_FK;
                this.Article = i.Article.Name;
                this.Brand = string.Format("{0} || {1}", i.Article?.Cat_Brand?.Code, i.Article?.Cat_Brand?.Name);
                this.Group = string.Format("{0} || {1}", i.Article?.SubGroup?.Group.Code, i.Article?.SubGroup?.Group.Name); ;
                this.SubGroup = string.Format("{0} || {1}", i.Article?.SubGroup.Code, i.Article?.SubGroup?.Name); ;
                this.Class = string.Format("{0} || {1}", i.Article?.Class.Code, i.Article?.Class.Name);
                this.Buyer = string.Format("{0} || {1}", i.Article?.Cat_Brand?.Buyers?.Code, i.Article?.Cat_Brand?.Buyers?.Name);


                if (i.Article.Code == "CI")
                    this.Code = i.Invoice.Observations;

                this.UM = i.Article.UnitOfMeasure.Code;
                this.CodeProd = string.Format("{0} | {1}", i.Article.Description, i.Article.UnitOfMeasure.Code);
                this.Currency = string.Format("{0}", i.Invoice.Currency.Code);
                this.ExchangeRate = i.Invoice.WinLostHistoryItem.Count() != 0 ? i.Invoice.WinLostHistoryItem.OrderByDescending(o => o.Created_Date).FirstOrDefault().ExchangeRate_OR : i.Invoice.ExchangeRate;


                List<InvoiceReportItemLotVM> lst = new List<InvoiceReportItemLotVM>();


                if (i.PickingListItem != null)
                {
                    foreach (var lot in i.PickingListItem.PickingListItemLot)
                    {
                        var dev = new InvoiceReportItemLotVM(lot, USD_exchange);
                        lst.Add(dev);
                    }

                }
                else
                {
                    if (_Historical != null)
                        lst.Add(new InvoiceReportItemLotVM(i, USD_exchange, _Historical));
                    else if (i.Invoice.Cat_SAT_TypeDocumentId_FK != 1)
                    {
                        var ilot = new InvoiceReportItemLotVM(i, USD_exchange);

                        switch (i.Invoice.Cat_TypeInvoiceId_FK)
                        {

                            case 2:
                                this.Order = Resource.CreditNoteFinancial;
                                ilot.Amount *= -1;

                                break;
                            case 3:
                                ilot.Amount *= -1;
                                ilot.Quantity *= -1;


                                foreach (var item in i.Invoice.InvoiceRelationNC.Select(s => s.InvoiceId_AP))
                                {
                                    ITNS.ERP.Data.ERPContext eRPContext = new Data.ERPContext();
                                    var Invoice_AP = eRPContext.CFDI_Invoice.Where(a => a.Id == item.Value).FirstOrDefault();
                                    var CFDI_InvoiceItem = Invoice_AP.CFDI_InvoiceItem.Where(w => w.Cat_ArticleId_FK == i.Cat_ArticleId_FK).FirstOrDefault();
                                    if (CFDI_InvoiceItem != null)
                                    {
                                        if (CFDI_InvoiceItem.PickingListItem != null)
                                        {
                                            foreach (var lot in CFDI_InvoiceItem.PickingListItem.PickingListItemLot)
                                            {
                                                var o = new InvoiceReportItemLotVM(lot, USD_exchange);
                                                ilot.PO_Amount_Item = o.PO_Amount_Item;
                                                //ilot.SpecificCost = o.SpecificCost * -1;
                                                ilot.SpecificCost = o.SpecificCost;
                                                ilot.OtherCost = o.OtherCost;
                                                ilot.CostTotal = (ilot.SpecificCost) * i.Quantity;

                                                break;
                                            }
                                        }
                                    }
                                }
                                break;
                            case 4:

                                break;
                            case 5:

                                break;
                            case 6:

                                break;

                        }


                        //if (i.Invoice.Cat_TypeInvoiceId_FK == 3)
                        //    {


                        //    }
                        lst.Add(ilot);
                    }
                    else
                    {
                        var ilot = new InvoiceReportItemLotVM(i, USD_exchange);
                        lst.Add(ilot);

                    }
                }


                this.Lts_Lots = lst;

                List<NC_InvoiceAP> lst_NC = new List<NC_InvoiceAP>();
                if (i.Invoice.Cat_TypeInvoiceId_FK == 2 || i.Invoice.Cat_TypeInvoiceId_FK == 3)
                {

                    if (i.Invoice.InvoiceRelationNC != null)
                    {
                        foreach (var item in i.Invoice.InvoiceRelationNC)
                        {
                            CFDI_Invoice Invoice_AP =null;
                            if (item.Invoice_AP != null)
                                Invoice_AP = item.Invoice_AP;
                            else
                            {
                                if (item.InvoiceId_AP != null)
                                {
                                    ITNS.ERP.Data.ERPContext eRPContext = new Data.ERPContext();
                                    Invoice_AP = eRPContext.CFDI_Invoice.Where(a => a.Id == item.InvoiceId_AP.Value).FirstOrDefault();

                                }
                            }
                            if (Invoice_AP != null)
                            {
                                NC_InvoiceAP nc = new NC_InvoiceAP() { Id = item.Id, Folio = string.Format("{0}{1}", Invoice_AP.Company.CompanyStartFolio.PrefixInvoice, Invoice_AP.Folio) };

                                if (_Historical != null)
                                {
                                    var LotParent = Utilities.GetLotItemParent(_Historical.Warehouse_LotItem);
                                    if (LotParent != null)
                                    {
                                        List<NC_InvoiceAP> Pos = new List<NC_InvoiceAP>();
                                        foreach (var PO in LotParent.ReceptionItem)
                                        {
                                            Pos.Add(
                                                new NC_InvoiceAP()
                                                {
                                                    Id = PO.PurchaseOrderItem.PO_PurchaseOrderId_FK,
                                                    Folio = string.Format("{0}{1}", PO.PurchaseOrderItem.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, PO.PurchaseOrderItem.PurchaseOrder.Folio)
                                                }
                                                );

                                        }

                                        nc.POs = Pos;
                                    }
                                }
                                lst_NC.Add(nc);
                            }
                        }
                    }
                }
                this.Lst_NC_InvociceAP = lst_NC;


                switch (i.Invoice.Cat_TypeInvoiceId_FK)
                {
                    case 1:
                        this.Invoice = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixInvoice, i.Invoice.Folio);
                        this.DatePay = i.Invoice.BankTransaction.OrderByDescending(a => a.Date_Bank).FirstOrDefault()?.Date_Concilation;
                        this.PaymentDays = i.SaleItem != null ? i.SaleItem.Sale.PaymentTerms.Days : i.Invoice.Customer.PaymentTerms.Days;
                        if (i.PickingListItem.PickingList.Transit !=null)
                        {
                            var d = i.PickingListItem.PickingList.Transit.Name;
                            if (d != null && d != "")
                            {
                                this.PaymentDays += Convert.ToInt32(d);
                            }
                        } 
                        this.LimitPaymentDate = i.Invoice.Created_Date.AddDays(this.PaymentDays);

                        break;
                    case 2:
                        this.Invoice = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixCreditNote, i.Invoice.Folio);
                        this.Brand = Resource.Discount;
                        this.Group = Resource.Discount;
                        this.SubGroup = Resource.Discount;
                        this.Class = Resource.Discount;
                        this.Buyer = Resource.Discount;
                        //this.Seller = Resource.Discount;
                        break;
                    case 3:
                        this.Invoice = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixCreditNote, i.Invoice.Folio);
                        break;
                    case 5:
                        this.Invoice = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixInvoice, i.Invoice.Folio);
                        break;
                    default:
                        this.Invoice = string.Format("{0}{1}", "", i.Invoice.Folio);
                        break;
                }

            }
            catch (Exception e)
            {

                throw;
            }

        }

        public class NC_InvoiceAP
        {
            public int Id { get; set; }
            public string Folio { get; set; }

            public List<NC_InvoiceAP> POs { get; set; }

            public NC_InvoiceAP() { }
        }
    }
}
