using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Model;
using WebGrease.Css.Extensions;
using Autofac.Features.ResolveAnything;
using ITNS.ERP.Web.ViewModels.Sales.Reports;
using ITNS.ERP.Web.Helpers;

namespace ITNS.ERP.Web.ViewModels.Invoice.Reports
{


    public class InvoiceReportVM
    {
        public string Invoice { get; set; }
        public DateTime DateInvoice { get; set; }
        public int StatusID { get; set; }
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
        public string TypeInvoice { get; set; }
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
        public List<NC_InvoiceAP> Lst_NC_InvociceAP { get; set; }
        public List<CommitionItemVM> Margen { get; set; }
        public bool NewClient { get; set; }
        public string UUID { get; set; }
        public string UserCreate { get; set; }
        public DateTime? LimitPaymentDate { get; set; }
        public int PaymentDays { get; set; }

        public string City { get; set; }
        public string State { get; set; }
        /// SE AGREGARON
        public decimal AverageCost { get; set; }
        public decimal MXN_TotalCost2 { get; set; }
        public decimal TotalUtility_ReportForCustomer2 { get; set; }
        public decimal UtilityPercentage_ReportForCustomer2 { get; set; }
        public decimal Total_USD { get; set; }
        public decimal Total_MX { get; set; }
        public decimal Retention_USD { get; set; }
        public decimal Retention_MX { get; set; }
        public string StatusText { get; set; }
        public InvoiceReportVM(CFDI_InvoiceItem i, string PrefixInvoice, string PrefixSale, Currency USD_exchange)
        {
            this.Invoice = string.Format("{0}{1}", PrefixInvoice, i.Invoice.Folio);
            this.StatusID = i.Invoice.InvoiceStatusId_FK;

            this.DateInvoice = i.Created_Date;
            this.TypeOperarion = i.Invoice.Cat_TypeInvoiceId_FK;
            this.InvoiceId = i.InvoiceId_FK;

            if (i.SaleItem != null)
            {
                this.Order = string.Format("{0}{1}-{2}", PrefixSale, i.SaleItem.Sale.Folio, i.SaleItem.Index);
                this.SaleItemRequiredDate = i.SaleItem.RequiredDate;
                this.SaleId = i.SaleItem.SA_SaleId_FK;
            }
            else
            {
                if (i.Invoice.Cat_TypeInvoiceId_FK == 4)
                    this.Order = Resource.Advance;
                else
                    this.Order = Resource.Service;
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
            }
            this.CustomerId = i.Invoice.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", i.Invoice.Customer.Code, i.Invoice.Customer.Name);
            this.Code = i.Article.Code;
            this.ArticleId = i.Cat_ArticleId_FK;
            this.Article = i.Article.Name;
            this.Brand = string.Format("{0} | {1}", i.Article?.Cat_Brand?.Code, i.Article?.Cat_Brand?.Name);
            this.WarehouseSale = i.PickingListItem?.SaleItem.Sale.Warehouse.Code;
            if (i.Article.Code == "CI")
                this.Code = i.Invoice.Observations;

            this.UM = i.Article.UnitOfMeasure.Code;
            this.CodeProd = string.Format("{0} | {1}", i.Article.Description, i.Article.UnitOfMeasure.Code);
            this.Amount = Tofixed._Tofixed(i.Quantity, 2);
            this.Quantity = Tofixed._Tofixed(i.Quantity, 2);
            this.Currency = string.Format("{0}", i.Invoice.Currency.Code);
            this.ExchangeRate = i.Invoice.WinLostHistoryItem.Count() != 0 ? i.Invoice.WinLostHistoryItem.OrderByDescending(o => o.Created_Date).FirstOrDefault().ExchangeRate_OR : i.Invoice.ExchangeRate;
            this.PU = Tofixed._Tofixed(i.UnitPrice, 4);
            this.Subtotal = Tofixed._Tofixed(i.Amount, 2);

            bool WithIVA = false;

            if (i.Invoice.Cat_SAT_TypeDocumentId_FK == 2 && (i.Invoice.Cat_TypeInvoiceId_FK == 2 || i.Invoice.Cat_TypeInvoiceId_FK == 3))
            {
                if (i.Invoice.SubTotal < i.Invoice.Total)
                    WithIVA = true;
            }
            else
            {

                if (i.Invoice.CustomerShipTo != null)
                {
                    this.ShipTo = i.Invoice.CustomerShipTo.Name;

                    if (!i.Invoice.Customer.Foreign)
                    {
                        if (i.Invoice.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else if (i.PickingListItem != null)
                {
                    this.ShipTo = i.PickingListItem.PickingList.Sale.CustomerShipTo.Name;

                    if (!i.Invoice.Customer.Foreign)
                    {
                        if (i.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else
                {
                    if (!i.Invoice.Customer.Foreign)
                    {
                        if (i.Invoice.Customer.CustomerShipTo.Any(a => a.TypeOperationId != 1))
                            WithIVA = true;
                    }
                }
            }

            if (WithIVA)
            {
                if (i.Invoice.Cat_SAT_TypeDocumentId_FK == 2 && (i.Invoice.Cat_TypeInvoiceId_FK == 2 || i.Invoice.Cat_TypeInvoiceId_FK == 3))
                    this.IVA = Tofixed._Tofixed(i.IVA, 2);
                else
                    this.IVA = Tofixed._Tofixed(((this.Subtotal * i.Invoice.IVA) / 100), 2);
            }

            this.IVA_MX = this.IVA != 0 ? Tofixed._Tofixed((this.IVA * this.ExchangeRate), 2) : 0;

            this.PU_MXN = Tofixed._Tofixed((this.PU * this.ExchangeRate) / 1, 4);

            this.Total = Tofixed._Tofixed(Subtotal + IVA, 2);

            decimal sumaUnitCost = 0;
            if (i.PickingListItem != null)
            {
                // unidad de medida KG
                if (i.PickingListItem.SaleItem.Cat_UnitOfMeasureId_FK == 1)
                {
                    var uniquePurchaseOrders = new HashSet<PurchaseOrder>();
                    var it = 0;
                    foreach (var item in i.PickingListItem.PickingListItemLot)
                    {
                        if (i.PickingListItem.PickingListItemLot != null)
                        {
                            foreach (var lot in i.PickingListItem.PickingListItemLot.AsParallel())
                            {
                                var lotItemOriginal = Utilities.GetLotItemParent(lot.Warehouse_LotItem);

                                if (lotItemOriginal != null && lotItemOriginal.ReceptionItem.Count > 0)
                                {
                                    var purchaseOrder = lotItemOriginal.ReceptionItem
                                        .FirstOrDefault()?.PurchaseOrderItem?.PurchaseOrder;

                                    if (purchaseOrder != null)
                                    {
                                        uniquePurchaseOrders.Add(purchaseOrder);
                                    }
                                }
                            }
                        }
                    }

                    var IdsItemManifiesto = i.PickingListItem.PickingListItemManifiesto
                        .GroupBy(x => x.CatArticle_ItemId_FK)
                        .Select(s => s.Key)
                        .ToList();

                    foreach (var purchaseOrder in uniquePurchaseOrders)
                    {
                        //var matchingItems = purchaseOrder.PurchaseOrderItem
                        //    .Where(poi => IdsItemManifiesto.Contains((int)poi.Cat_ArticleId_FK) && !poi.Hidden)
                        //    .ToList();


                        var matchingItems = purchaseOrder.PurchaseOrderItem
                            .Where(poi =>
                                   poi.ReceptionItem.Any(ri =>
                                   ri.ReceptionItemManifiesto.Any(rim =>
                                   IdsItemManifiesto.Contains(rim.CatArticle_ItemId_FK)
                             )
                            )
                           ).ToList();

                        foreach (var item2 in matchingItems)
                        {
                            foreach (var item3 in item2.ReceptionItem)
                            {
                                foreach (var item4 in item3.ReceptionItemManifiesto
                                //.Where(rim => rim.CatArticle_ItemId_FK == item2.Cat_ArticleId_FK)
                                )
                                {
                                    sumaUnitCost += item2.UnitCost / item4.BoxAverangeWeight;
                                    it++;
                                }
                            }
                        }
                    }
                    this.AverageCost = sumaUnitCost / (it == 0 ? 1 : it);

                }

                else
                {
                    if (i.PickingListItem != null)
                    {
                        foreach (var item in i.PickingListItem.PickingListItemLot)
                        {
                            sumaUnitCost += item.Warehouse_LotItem.Warehouse_Lot.UnitCost;
                        }
                    }

                    var count = i.PickingListItem?.PickingListItemLot?.Count ?? 0;

                    this.AverageCost = count == 0 ? 0 : sumaUnitCost / count;
                }


            }




            ///this.AverageCost = sumaUnitCost / (i.PickingListItem?.PickingListItemLot?.Count ?? 1);

            this.ToPay = i.Invoice.ToPay * this.ExchangeRate;
           
            this.Subtotal_MX = this.Subtotal * this.ExchangeRate;
            this.Subtotal_USD = this.Subtotal;


            if (this.ExchangeRate == 1)
            {
                if (USD_exchange.ExchangeRateHistoric.Any(s => s.Created_Date == i.Created_Date.Date))
                {
                    this.ExchangeRate = USD_exchange.ExchangeRateHistoric.Where(s => s.Created_Date == i.Created_Date.Date).FirstOrDefault().ExchangeRate;
                    this.Subtotal_USD = Subtotal / ExchangeRate;
                }
            }

            if (PrefixInvoice == i.Invoice.Company.CompanyStartFolio.PrefixCreditNote)
            {
                this.Total *= -1;
                this.ToPay = 0;
                this.Subtotal *= -1;
                this.IVA *= -1;
                this.IVA_MX *= -1;
                this.Subtotal_MX *= -1;
                this.Subtotal_USD *= -1;
            }
            this.CostTotalStandar = this.UnitCost * this.Amount;

            Model.UnitOfMeasure UMOriginalPO = new UnitOfMeasure();
            if (i.PickingListItem != null)
            {
                this.SpecificCost = i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.UnitCost;

                Fill_standard_Real(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem,i.AverageCost);

                //this.FolioPO = Helpers.Utilities.GetLotItemParent( i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                if (i.PickingListItem.PickingListItemLot.Any())
                {
                    var Warehouse_LotItem = Helpers.Utilities.GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);

                    if (Warehouse_LotItem.ReceptionItem.Any())
                    {
                        this.FolioPO = string.Format("{0}{1}", Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.Company.CompanyStartFolio.PrefixPurchaseOrder, Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio);
                        this.Id_PO = Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                        if(i.PickingListItem.SaleItem.Sale.Sys_TypeSaleId_FK == (int)Model.System.enums.Sales.EnumTypeSales.ManifiestoSalida)
                            UMOriginalPO = Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure;

                        List<string> InvoiceP = new List<string>();
                        foreach (var Invoiceprovider in Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC)
                        {
                            InvoiceP.Add(Invoiceprovider.PPInvoice.InvoiceFolio);
                            this.FollioInvoiceTotalP += Invoiceprovider.PPInvoice.AmountMXN;
                        }

                        this.FolioInvoiceProvider = InvoiceP;
                    }
                }
            }

            if (i.PickingListItem != null && i.PickingListItem.SaleItem.Sale.Sys_TypeSaleId_FK==(int)Model.System.enums.Sales.EnumTypeSales.ManifiestoSalida)
            {
                if (UMOriginalPO.Id != i.PickingListItem.SaleItem.Cat_UnitOfMeasureId_FK)
                {
                    this.UnitCost = i.PickingListItem.PickingListItemLot.FirstOrDefault().PickingListItemManifiesto.BoxAverangeWeight * i.PickingListItem.SaleItem.UnitPrice;
                    //this.Total = this.Quantity * this.UnitCost;
                }
            }
            else
            {
                this.UnitCost = Tofixed._Tofixed(i.AverageCost, 4); // es el que estaba en el reporte ORIGINAL 
            }

            this.AverageCostSale = i.AverageCost;
            this.CostSaleAverage = this.AverageCostSale * i.Quantity;

            decimal diference = 0, Real_UnitCost = 0;
            Real_UnitCost = this.Real_Total == null ? 0 : this.Real_Total.Value;

            diference = (Real_UnitCost == 0 ? 0 : Real_UnitCost - this.CostSaleAverage);
            //diference = Real_UnitCost - this.CostSaleAverage;

            this.CostReal = diference;


            this.Comments = i.Invoice.CFDI_InvoiceItem.FirstOrDefault().Observations;
            //this.costa
            this.CostFinal = (this.UnitCost * this.Amount) + this.CostReal;
            this.Utility = this.Subtotal_MX-this.CostFinal;//Tofixed._Tofixed(this.PU_MXN - this.UnitCost, 4);
            this.UtilityPercentage = (this.Utility / this.Subtotal_MX);

            this.MXN_TotalCost = i.AverageCost * i.Quantity; // asi estaba en el reporte ORIGINAL
           
            this.Utility_NetSalesProduct = this.Subtotal_MX - this.MXN_TotalCost;
            this.UtilityPercentage_NetSalesProduct = this.Utility_NetSalesProduct / this.Subtotal_MX;
            this.TotalUtility_ReportForCustomer = this.Subtotal_MX - this.MXN_TotalCost;
            this.UtilityPercentage_ReportForCustomer = (this.TotalUtility_ReportForCustomer / this.Subtotal_MX) * 100;

          

            #region NewClient
            NewClient = false;
            int TotalInvoice = i.Invoice.Customer.CFDI_Invoice.Count();
            int TotalMount = i.Invoice.Customer.CFDI_Invoice.Where(s => s.Created_Date.Month == DateTime.Now.Month && s.Created_Date.Year == DateTime.Now.Year).Count();

            if (TotalInvoice == TotalMount)
                NewClient = true;
            #endregion
            this.MXN_TotalCost2 = this.UnitCost * i.Quantity;
            //2   NCF Nota credito financiera
            //3	  NCD	Nota credito devolución
            if (i.Invoice.TypeInvoice.Id != 2 && i.Invoice.TypeInvoice.Id != 3)
            {
                this.TotalUtility_ReportForCustomer2 = this.Subtotal_MX - this.MXN_TotalCost2;
                this.UtilityPercentage_ReportForCustomer2 = (this.TotalUtility_ReportForCustomer2 / this.Subtotal_MX) * 100;
            }
        }

        public InvoiceReportVM(InvoiceReportVM i)
        {
            this.Code = i.Code;
            this.ArticleId = i.ArticleId;
            this.Article = i.Article;
            this.CodeProd = i.CodeProd;
            this.Amount = i.Amount;
            this.Currency = i.Currency;
            //this.ExchangeRate = i.Invoice.ExchangeRate;
            this.PU = i.PU;
            this.Subtotal = i.Subtotal;
            this.IVA = i.IVA;
            this.PU_MXN = i.PU_MXN;
            this.Total = i.Total;
            this.UnitCost = i.UnitCost;
            this.Utility = i.Utility;
            this.UtilityPercentage = i.UtilityPercentage;
            this.Subtotal_MX = i.Subtotal_MX;
            this.Subtotal_USD = i.Subtotal_USD;
            this.ExchangeRate = i.ExchangeRate;
            this.UM = i.UM;
            this.MXN_TotalCost = i.MXN_TotalCost;
            this.Utility_NetSalesProduct = i.Utility_NetSalesProduct;
            this.UtilityPercentage_NetSalesProduct = i.UtilityPercentage_NetSalesProduct;
        }


        public InvoiceReportVM(CFDI_Invoice i, Currency USD_exchange, bool USD)
        {
            this.Invoice = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio);
            this.DateInvoice = i.Created_Date;
            this.TypeOperarion = i.Cat_TypeInvoiceId_FK;
            this.InvoiceId = i.Id;
            this.StatusID = i.InvoiceStatusId_FK;

            if (i.CFDI_InvoiceItem.Any() && i.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
            {
                this.Order = string.Format("{0}{1}-{2}", i.Company.CompanyStartFolio.PrefixSale, i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Folio, i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Index);
                this.SaleItemRequiredDate = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.RequiredDate;
                this.SaleId = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.SA_SaleId_FK;
            }
            else
            {
                if (i.Cat_TypeInvoiceId_FK == 4)
                    this.Order = Resource.Advance;
                else
                    this.Order = Resource.Service;
            }
            this.TypeInvoiceId = i.Cat_TypeInvoiceId_FK.Value;
            this.Seller = i.User.FullName;
            this.SellerImagen = i.User.UserImagenPath;
            this.SellerId = i.User.Id;
            if (i.CFDI_InvoiceItem.Any(a => a.SaleItem != null))
            {
                if (i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller != null)
                {
                    this.Seller = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller.FullName;
                    this.SellerImagen = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller.UserImagenPath;
                    this.SellerId = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.SellerId_FK.Value;
                }
            }
            this.CustomerId = i.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", i.Customer.Code, i.Customer.Name);
            this.Currency = string.Format("{0}", i.Currency.Code);
            this.ExchangeRate = i.ExchangeRate;
            this.Subtotal = Tofixed._Tofixed(i.SubTotal, 2);

            #region obtenemos el IVA 
            if (i.IVA != 0 && i.SubTotal!= i.Total)
            {
                this.IVA = Tofixed._Tofixed(((i.SubTotal * i.IVA) / 100), 2);
                this.IVA_MX = Tofixed._Tofixed(((i.SubTotal * i.IVA) / 100), 2);
            }
            else
            {
                this.IVA = 0;
                this.IVA_MX = 0; 
            }
            #endregion

            this.Total = Tofixed._Tofixed(i.Total, 2);
            this.ToPay = Tofixed._Tofixed(i.ToPay, 2);

            this.Subtotal_MX = this.Subtotal ;
            this.Subtotal_USD = this.Subtotal;

            if (this.ExchangeRate == 1)
            {
                if (USD_exchange.ExchangeRateHistoric.Any(s => s.Created_Date == i.Created_Date.Date))
                {
                    this.ExchangeRate = USD_exchange.ExchangeRateHistoric.Where(s => s.Created_Date == i.Created_Date.Date).FirstOrDefault().ExchangeRate;
                    this.Subtotal_USD = Subtotal / ExchangeRate;
                    this.Total = Total / ExchangeRate;
                    this.ToPay = ToPay / ExchangeRate;
                    this.IVA = IVA / ExchangeRate;
                    this.Subtotal_MX = Subtotal_MX / ExchangeRate;
                }
            }

            //Utilidad
            this.PU = Tofixed._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.UnitPrice * s.Quantity), 4);
            this.PU_MXN = Tofixed._Tofixed((this.Subtotal_MX) / 1, 4);
            this.UnitCost = Tofixed._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.AverageCost * s.Quantity), 4);


            if (this.ExchangeRate == 1)
            {
                if (USD_exchange.ExchangeRateHistoric.Any(s => s.Created_Date == i.Created_Date.Date))
                {
                    this.ExchangeRate = USD_exchange.ExchangeRateHistoric.Where(s => s.Created_Date == i.Created_Date.Date).FirstOrDefault().ExchangeRate;

                    if (this.ExchangeRate == 0)
                        this.ExchangeRate = 1;
                    this.Subtotal_USD = Subtotal / ExchangeRate;
                    this.Total = Total / ExchangeRate;
                    this.ToPay = ToPay / ExchangeRate;
                    this.IVA = IVA / ExchangeRate;
                    this.IVA_MX = IVA_MX / ExchangeRate;
                    this.Subtotal_MX = Subtotal_MX / ExchangeRate;
                    this.Subtotal = Subtotal / ExchangeRate;

                    this.PU = PU / ExchangeRate;
                    this.PU_MXN = PU_MXN / ExchangeRate;
                    this.UnitCost = UnitCost / ExchangeRate;
                    this.Utility = Utility / ExchangeRate;
                }
            }
            else
            { 
                this.UnitCost = UnitCost / ExchangeRate; 
            }

            this.Utility = Tofixed._Tofixed(PU_MXN - UnitCost, 4);

            if (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3)
            {
                this.Total *= -1;
                this.ToPay = 0;
                this.PU_MXN *= -1;
                this.UnitCost *= -1;
                this.Utility *= -1;
                this.Subtotal *= -1;
                this.IVA *= -1;
                this.IVA_MX *= -1;
                this.Subtotal_MX *= -1;
                this.Subtotal_USD *= -1;
            }
        }

        public InvoiceReportVM(CFDI_Invoice i, Currency USD_exchange )
        {
            this.Invoice = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio);
            this.DateInvoice = i.Created_Date;
            this.TypeOperarion = i.Cat_TypeInvoiceId_FK;
            this.InvoiceId = i.Id;
            this.StatusID = i.InvoiceStatusId_FK;

            if (i.CFDI_InvoiceItem.Any() && i.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
            {
                this.Order = string.Format("{0}{1}-{2}", i.Company.CompanyStartFolio.PrefixSale, i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Folio, i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Index);
                this.SaleItemRequiredDate = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.RequiredDate;
                this.SaleId = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.SA_SaleId_FK;
            }
            else
            {
                if (i.Cat_TypeInvoiceId_FK == 4)
                    this.Order = Resource.Advance;
                else
                    this.Order = Resource.Service;
            }
            this.TypeInvoiceId = i.Cat_TypeInvoiceId_FK.Value;
            this.Seller = i.User.FullName;
            this.SellerImagen = i.User.UserImagenPath;
            this.SellerId = i.User.Id;
            if (i.CFDI_InvoiceItem.Any(a => a.SaleItem != null))
            {
                if (i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller != null)
                {
                    this.Seller = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller.FullName;
                    this.SellerImagen = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller.UserImagenPath;
                    this.SellerId = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.SellerId_FK.Value;
                }
            }
            this.CustomerId = i.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", i.Customer.Code, i.Customer.Name);
            this.Currency = string.Format("{0}", i.Currency.Code);
            this.ExchangeRate = i.ExchangeRate;
            this.Subtotal = Tofixed._Tofixed(i.SubTotal, 2);

            #region obtenemos el IVA
            bool WithIVA = false;
            if (i.Cat_SAT_TypeDocumentId_FK == 2 && (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3))
            {
                if (i.SubTotal < i.Total)
                    WithIVA = true;
            }
            else
            {

                if (i.CustomerShipTo != null)
                {
                    this.ShipTo = i.CustomerShipTo.Name;

                    if (!i.Customer.Foreign)
                    {
                        if (i.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else if (i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem != null)
                {
                    this.ShipTo = i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.Name;

                    if (!i.Customer.Foreign)
                    {
                        if (i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else
                {
                    if (!i.Customer.Foreign)
                    {
                        if (i.Customer.CustomerShipTo.Any(a => a.TypeOperationId != 1))
                            WithIVA = true;
                    }
                }
            }

            if (WithIVA)
            {
                if (i.Cat_SAT_TypeDocumentId_FK == 2 && (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3))
                    this.IVA = Tofixed._Tofixed(i.IVA, 2);
                else
                    this.IVA = Tofixed._Tofixed(((this.Subtotal * i.IVA) / 100), 2);
            }

            this.IVA_MX = this.IVA != 0 ? Tofixed._Tofixed((this.IVA * i.ExchangeRate), 2) : 0;
            #endregion

            this.Total = Tofixed._Tofixed(i.Total * i.ExchangeRate, 2);
            this.ToPay = Tofixed._Tofixed(i.ToPay * i.ExchangeRate, 2);

            this.Subtotal_MX = this.Subtotal * i.ExchangeRate;
            this.Subtotal_USD = this.Subtotal;
            this.Total_USD = this.Total;

            if (this.ExchangeRate == 1)
            {
                if (USD_exchange.ExchangeRateHistoric.Any(s => s.Created_Date == i.Created_Date.Date))
                {
                    this.ExchangeRate = USD_exchange.ExchangeRateHistoric.Where(s => s.Created_Date == i.Created_Date.Date).FirstOrDefault().ExchangeRate;
                    this.Subtotal_USD = Subtotal / ExchangeRate;
                    this.Total_USD = Total / ExchangeRate;
                }
            }

            //Utilidad
            this.PU = Tofixed._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.UnitPrice * s.Quantity), 4);
            this.PU_MXN = Tofixed._Tofixed((this.PU * i.ExchangeRate) / 1, 4);
            this.UnitCost = Tofixed._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.AverageCost * s.Quantity), 4);
            this.Utility = Tofixed._Tofixed(PU_MXN - UnitCost, 4);

            if (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3)
            {
                this.Total *= -1;
                this.ToPay = 0;
                this.PU_MXN *= -1;
                this.UnitCost *= -1;
                this.Utility *= -1;
                this.Subtotal *= -1;
                this.IVA *= -1;
                this.IVA_MX *= -1;
                this.Subtotal_MX *= -1;
                this.Subtotal_USD *= -1;
            } 
        }

        public InvoiceReportVM(CFDI_Invoice i, Currency USD_exchange, DateTime? Endate)
        {
            this.Invoice = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio);

            this.StatusID = i.InvoiceStatusId_FK;
            if (i.SAT_TypeDocument.Code == "E")
                this.Invoice = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixCreditNote, i.Folio);
            this.DateInvoice = i.Created_Date;
            this.TypeOperarion = i.Cat_TypeInvoiceId_FK;
            this.InvoiceId = i.Id;
            decimal Expense = 0;
            decimal POQty = 0;
            decimal InvQty = 0;
            string PurchaseOrder = "";
            if (i.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
            {
                this.Order = string.Format("{0}{1}-{2}", i.Company.CompanyStartFolio.PrefixSale, i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Folio, i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Index);
                this.SaleItemRequiredDate = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.RequiredDate;
                this.SaleId = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.SA_SaleId_FK;
            }
            else
            {
                if (i.Cat_TypeInvoiceId_FK == 4)
                    this.Order = Resource.Advance;
                else
                    this.Order = Resource.Service;
            }

            if (i.Cat_TypeInvoiceId_FK == 1)
            {
                if (i.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                {
                    Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                    if (i.CFDI_InvoiceItem.Count > 0)
                        foreach (var it in i.CFDI_InvoiceItem)
                        {
                            InvQty += it.Quantity;
                            if (it.PickingListItem != null)
                            {
                                if (it.PickingListItem.PickingListItemLot.Count != 0)
                                {
                                    LotItemParent = Utilities.GetLotItemParent(it.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                                    if (LotItemParent.ReceptionItem.Count > 0)
                                    {
                                        string folio = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixPurchaseOrder, LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);
                                        if (!PurchaseOrder.Contains(folio))
                                        {
                                            if (LotItemParent.ReceptionItem.Count != 0)
                                            {
                                                POQty += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PurchaseOrderItem.Sum(s => s.Quantity * (s.UnitOfMeasureConversion == null ? 1 : s.UnitOfMeasureConversion.Equivalent));
                                                Expense += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.CreditNote == false).Sum(s => s.Expense_Amount);
                                                PurchaseOrder += " " + folio;
                                            }
                                        }
                                    }
                                }
                            } 
                        }
                }
            }

            this.Quantity = InvQty;

            if (POQty > 0)
            {
                Direct_POR = (InvQty * 100) / POQty;
            }

            this.TypeInvoiceId = i.Cat_TypeInvoiceId_FK.Value;
            this.Seller = i.User.FullName;
            this.SellerImagen = i.User.UserImagenPath;
            this.SellerId = i.User.Id;
            if (i.CFDI_InvoiceItem.Any(a => a.SaleItem != null))
            {
                this.Seller = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller.FullName;
                this.SellerImagen = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller.UserImagenPath;
                this.SellerId = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.SellerId_FK.Value;
            }
            this.CustomerId = i.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", i.Customer.Code, i.Customer.Name);
            this.Currency = string.Format("{0}", i.Currency.Code);
            this.ExchangeRate = i.ExchangeRate;
            this.Subtotal = Tofixed._Tofixed(i.SubTotal, 2);

            #region obtenemos el IVA
            bool WithIVA = false;
            if (i.Cat_SAT_TypeDocumentId_FK == 2 && (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3))
            {
                if (i.SubTotal < i.Total)
                    WithIVA = true;

                this.Seller = i.Customer.User?.FullName;
                this.SellerImagen = i.Customer.User?.UserImagenPath;
                this.SellerId = i.Customer.User==null?1: i.Customer.User.Id;
            }
            else
            {

                if (i.CustomerShipTo != null)
                {
                    this.ShipTo = i.CustomerShipTo.Name;

                    if (!i.Customer.Foreign)
                    {
                        if (i.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else if (i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem != null)
                {
                    this.ShipTo = i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.Name;

                    if (!i.Customer.Foreign)
                    {
                        if (i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else
                {
                    if (!i.Customer.Foreign)
                    {
                        if (i.Customer.CustomerShipTo.Any(a => a.TypeOperationId != 1))
                            WithIVA = true;
                    }
                }
            }

            if (WithIVA)
            {
                if (i.Cat_SAT_TypeDocumentId_FK == 2 && (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3))
                    this.IVA = Tofixed._Tofixed(i.IVA, 2);
                else
                    this.IVA = Tofixed._Tofixed(((this.Subtotal * i.IVA) / 100), 2);
            }

            this.IVA_MX = this.IVA != 0 ? Tofixed._Tofixed((this.IVA * i.ExchangeRate), 2) : 0;
            #endregion

            this.Total = Tofixed._Tofixed(i.Total * i.ExchangeRate, 2);
            this.ToPay = Tofixed._Tofixed(i.ToPay * i.ExchangeRate, 2);

            this.Subtotal_MX = this.Subtotal * i.ExchangeRate;
            this.Subtotal_USD = this.Subtotal;

            if (this.ExchangeRate == 1)
            {
                if (USD_exchange.ExchangeRateHistoric.Any(s => s.Created_Date == i.Created_Date.Date))
                {
                    this.ExchangeRate = USD_exchange.ExchangeRateHistoric.Where(s => s.Created_Date == i.Created_Date.Date).FirstOrDefault().ExchangeRate;
                    this.Subtotal_USD = Subtotal / ExchangeRate;
                }
            }

            //Utilidad
            this.PU = Tofixed._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.UnitPrice * s.Quantity), 4);
            this.PU_MXN = Tofixed._Tofixed((this.PU * i.ExchangeRate) / 1, 4);

            if (i.SAT_TypeDocument.Code != "E")
                this.UnitCost = Tofixed._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.AverageCost * s.Quantity), 4);
            this.Utility = Tofixed._Tofixed(PU_MXN - UnitCost, 4);

            Margen = new List<CommitionItemVM>();
            foreach (var item in i.CFDI_InvoiceItem)
            {
                if (item.PickingListItem != null)
                {
                    foreach (var pic in item.PickingListItem.PickingListItemLot)
                    {
                        Margen.Add(new CommitionItemVM(item, pic, Endate.Value, Expense));
                    }
                }
                else if (i.SAT_TypeDocument.Code == "E")
                {
                    if (i.Cat_TypeInvoiceId_FK != 2)
                    {

                        if (i.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.Where(w => w.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().PickingListItem != null)
                        {
                            var picking = i.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.Where(w => w.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().PickingListItem.PickingListItemLot;

                            Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                            LotItemParent = Utilities.GetLotItemParent(picking.FirstOrDefault().Warehouse_LotItem);
                            if (LotItemParent.ReceptionItem.Count > 0)
                            {
                                string folio = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixPurchaseOrder, LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);
                                if (!PurchaseOrder.Contains(folio))
                                { 
                                    Expense += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.CreditNote == false).Sum(s => s.Expense_Amount);
                                    PurchaseOrder += " " + folio;
                                }
                            }

                            foreach (var pic in picking)
                            {
                                Margen.Add(new CommitionItemVM(item, pic, Endate.Value, Expense)); 
                                    break;
                            }
                        }
                    }
                    else
                        Margen.Add(new CommitionItemVM(item, Endate.Value, Expense));
                }
                else
                {
                    Margen.Add(new CommitionItemVM(item, Endate.Value, Expense));
                }

            }
            if (i.SAT_TypeDocument.Code != "E")
                if (Margen.Sum(s => s.CostFinal) != 0)
                this.UnitCost = Margen.Sum(s => s.CostFinal);
            this.Utility = Margen.Sum(s => s.Utility);

            if (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3)
            {
                if (this.Total > 0)
                this.Total *= -1;
                this.ToPay = 0;
                this.PU_MXN *= -1;
                this.UnitCost *= -1;
                if(this.Utility>0)
                this.Utility *= -1;
                this.Subtotal *= -1;
                this.IVA *= -1;
                this.IVA_MX *= -1;
                this.Subtotal_MX *= -1;
                this.Subtotal_USD *= -1;
            }
            #region
            NewClient = false;
            int TotalInvoice = i.Customer.CFDI_Invoice.Where(s => s.Created_Date <= Endate).Count();
            int TotalMount = i.Customer.CFDI_Invoice.Where(s => s.Created_Date.Month == Endate.Value.Month && s.Created_Date.Year == Endate.Value.Year).Count();

            if (TotalInvoice == TotalMount)
                NewClient = true;
            #endregion
        }

        public InvoiceReportVM(CFDI_InvoiceItem i, Currency USD_exchange, Warehouse_Historical _Historical =null, DateTime? Endate=null)
        {
         
                this.StatusID = i.Invoice.InvoiceStatusId_FK;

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
            this.Seller = i.Invoice.Customer.User?.FullName;
            this.SellerId = i.Invoice.User.Id;
            if (i.SaleItem != null)
            {
                if (i.SaleItem.Sale.User_Seller != null)
                {
                    this.Seller = i.SaleItem.Sale.User_Seller.FullName;
                    this.SellerId = i.SaleItem.Sale.SellerId_FK.Value;
                }
                this.WarehouseSale =string.Format("{0} || {1}", i.SaleItem.Sale.Warehouse.Code, i.SaleItem.Sale.Warehouse.Name);
            }
            this.CustomerId = i.Invoice.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", i.Invoice.Customer.Code, i.Invoice.Customer.Name);
            this.Code = i.Article.Code;
            this.ArticleId = i.Cat_ArticleId_FK;
            this.Article = i.Article.Name;
            this.Brand = string.Format("{0} || {1}", i.Article?.Cat_Brand?.Code, i.Article?.Cat_Brand?.Name);
            this.Group = string.Format("{0} || {1}", i.Article?.SubGroup?.Group.Code, i.Article?.SubGroup?.Group.Name); ;
            this.SubGroup= string.Format("{0} || {1}", i.Article?.SubGroup.Code, i.Article?.SubGroup?.Name); ;
            this.Class = string.Format("{0} || {1}", i.Article?.Class.Code, i.Article?.Class.Name);
            this.Buyer = string.Format("{0} || {1}", i.Article?.Cat_Brand?.Buyers?.Code, i.Article?.Cat_Brand?.Buyers?.Name);
            

            if (i.Article.Code == "CI")
                this.Code = i.Invoice.Observations;

            this.UM = i.Article.UnitOfMeasure.Code;
            this.CodeProd = string.Format("{0} | {1}", i.Article.Description, i.Article.UnitOfMeasure.Code);
            this.Currency = string.Format("{0}", i.Invoice.Currency.Code); 
            this.ExchangeRate = i.Invoice.WinLostHistoryItem.Count() != 0 ? i.Invoice.WinLostHistoryItem.OrderByDescending(o => o.Created_Date).FirstOrDefault().ExchangeRate_OR : i.Invoice.ExchangeRate;


            List<InvoiceReportItemLotVM> lst = new List<InvoiceReportItemLotVM>();

            decimal Expense = 0, InvQty = 0, POQty=0;
            string PurchaseOrder = "";



            if (i.Invoice.Cat_TypeInvoiceId_FK == 1)
            {
                if (i.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                {
                    Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                    if (i.Invoice.CFDI_InvoiceItem.Count > 0)
                        foreach (var it in i.Invoice.CFDI_InvoiceItem)
                        {
                            InvQty += it.Quantity;
                            if (it.PickingListItem != null)
                            {
                                LotItemParent = Utilities.GetLotItemParent(it.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                                if (LotItemParent.ReceptionItem.Count > 0)
                                {
                                    string folio = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixPurchaseOrder, LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);
                                    if (!PurchaseOrder.Contains(folio))
                                    {
                                        if (LotItemParent.ReceptionItem.Count != 0)
                                        {
                                            POQty += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PurchaseOrderItem.Sum(s => s.Quantity * (s.UnitOfMeasureConversion == null ? 1 : s.UnitOfMeasureConversion.Equivalent));
                                            //Expense += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.CreditNote == false).Sum(s => s.Expense_Amount);
                                            PurchaseOrder += " " + folio;
                                        }
                                    }
                                }
                            }
                        }
                }
            }

            this.Quantity = InvQty;

            if (POQty > 0)
            {
                Direct_POR = (InvQty * 100) / POQty;
            }

            if (i.PickingListItem != null)
            {
                foreach (var lot in i.PickingListItem.PickingListItemLot
                    .Where(x => x.Pil_PickingListItemId_FK == i.PickingListItem.Id))
                {
                    ITNS.ERP.Data.ERPContext eRPContext = new Data.ERPContext();

                    var lotReal = eRPContext.PickingListItemLot
                        .Where(x => x.Id == lot.Id)
                        .Select(x => new
                        {
                            x.Id,
                            x.Quantity
                        })
                        .FirstOrDefault();

                    if (lotReal != null)
                    {
                        lot.Quantity = lotReal.Quantity;
                    }

                    var dev = new InvoiceReportItemLotVM(lot, USD_exchange);

                    Expense += dev.OtherCost;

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
                    foreach(var item in i.Invoice.InvoiceRelationNC)
                    {
                        CFDI_Invoice Invoice_AP = new CFDI_Invoice();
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
                            NC_InvoiceAP nc=new NC_InvoiceAP() { Id = item.Id, Folio = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixInvoice, Invoice_AP.Folio) };
                             
                            if (_Historical != null)
                            {
                                var LotParent = Helpers.Utilities.GetLotItemParent(_Historical.Warehouse_LotItem);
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
                    this.PaymentDays = i.SaleItem != null ? i.SaleItem.Sale.PaymentTerms.Days : i.Invoice.Customer.PaymentTerms!=null? i.Invoice.Customer.PaymentTerms.Days:0;
                    if (i.PickingListItem != null)
                    {
                        if (i.PickingListItem.PickingList.Transit != null)
                        {
                            var d = i.PickingListItem.PickingList.Transit.Name;
                            if (d != null && d != "")
                            {
                                this.PaymentDays += Convert.ToInt32(d);
                            }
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
            this.ExchangeRate = i.Invoice.ExchangeRate;
            this.Subtotal = decimal.Round(i.UnitPrice * i.Quantity, 2); //Tofixed._Tofixed(i.Invoice.SubTotal, 2);

            #region obtenemos el IVA
            bool WithIVA = false;
            if (i.Invoice.Cat_SAT_TypeDocumentId_FK == 2 && (i.Invoice.Cat_TypeInvoiceId_FK == 2 || i.Invoice.Cat_TypeInvoiceId_FK == 3))
            {
                if (i.Invoice.SubTotal < i.Invoice.Total)
                    WithIVA = true;

                this.Seller = i.Invoice.Customer.User.FullName;
                this.SellerImagen = i.Invoice.Customer.User.UserImagenPath;
                this.SellerId = i.Invoice.Customer.User.Id;
            }
            else
            {

                if (i.Invoice.CustomerShipTo != null)
                {
                    this.ShipTo = i.Invoice.CustomerShipTo.Name;

                    if (!i.Invoice.Customer.Foreign)
                    {
                        if (i.Invoice.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else if (i.Invoice.CFDI_InvoiceItem.FirstOrDefault().PickingListItem != null)
                {
                    this.ShipTo = i.Invoice.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.Name;

                    if (!i.Invoice.Customer.Foreign)
                    {
                        if (i.Invoice.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else
                {
                    if (!i.Invoice.Customer.Foreign)
                    {
                        if (i.Invoice.Customer.CustomerShipTo.Any(a => a.TypeOperationId != 1))
                            WithIVA = true;
                    }
                }
            }

            if (WithIVA)
            {
                if (i.Invoice.Cat_SAT_TypeDocumentId_FK == 2 && (i.Invoice.Cat_TypeInvoiceId_FK == 2 || i.Invoice.Cat_TypeInvoiceId_FK == 3))
                    this.IVA = Tofixed._Tofixed(i.IVA, 2);
                else
                    this.IVA = Tofixed._Tofixed(((this.Subtotal * i.IVA) / 100), 2);
            }

            this.IVA_MX = this.IVA != 0 ? Tofixed._Tofixed((this.IVA * i.Invoice.ExchangeRate), 2) : 0;
            #endregion

            this.Total = decimal.Round((i.Quantity * i.UnitPrice)*i.Invoice.ExchangeRate, 2); //Tofixed._Tofixed(i.Invoice.Total * i.Invoice.ExchangeRate, 2);
            this.ToPay = decimal.Round(Total * i.Invoice.ExchangeRate, 2);//Tofixed._Tofixed(i.Invoice.ToPay * i.Invoice.ExchangeRate, 2);

            this.Subtotal_MX = this.Subtotal * i.Invoice.ExchangeRate;
            this.Subtotal_USD = this.Subtotal;

            if (this.ExchangeRate == 1)
            {
                if (USD_exchange.ExchangeRateHistoric.Any(s => s.Created_Date == i.Created_Date.Date))
                {
                    this.ExchangeRate = USD_exchange.ExchangeRateHistoric.Where(s => s.Created_Date == i.Created_Date.Date).FirstOrDefault().ExchangeRate;
                    this.Subtotal_USD = Subtotal / ExchangeRate;
                }
            }

            //Utilidad
            this.PU =decimal.Round(i.UnitPrice* i.Quantity, 4);
            this.PU_MXN = Tofixed._Tofixed((this.PU * i.Invoice.ExchangeRate) / 1, 4);

            if (i.Invoice.SAT_TypeDocument.Code != "E")
                this.UnitCost =decimal.Round(i.AverageCost*i.Quantity, 4);
            this.Utility = Tofixed._Tofixed(PU_MXN - UnitCost, 4);

            Margen = new List<CommitionItemVM>();
            foreach (var item in i.Invoice.CFDI_InvoiceItem)
            {
                if (item.PickingListItem != null)
                {
                    foreach (var pic in item.PickingListItem.PickingListItemLot)
                    {
                        Margen.Add(new CommitionItemVM(item, pic, Endate, Expense, Endate!=null));
                    }
                }
                else if (i.Invoice.SAT_TypeDocument.Code == "E")
                {
                    if (i.Invoice.Cat_TypeInvoiceId_FK != 2)
                    {

                        if (i.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.Where(w => w.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().PickingListItem != null)
                        {
                            var picking = i.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.Where(w => w.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().PickingListItem.PickingListItemLot;

                            Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                            LotItemParent = Utilities.GetLotItemParent(picking.FirstOrDefault().Warehouse_LotItem);
                            if (LotItemParent.ReceptionItem.Count > 0)
                            {
                                string folio = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixPurchaseOrder, LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);
                                PurchaseOrder += " " + folio;
                                if (!PurchaseOrder.Contains(folio))
                                {
                                    //Expense += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.CreditNote == false).Sum(s => s.Expense_Amount);
                                    PurchaseOrder += " " + folio;
                                }
                            }

                            foreach (var pic in picking)
                            {
                                Margen.Add(new CommitionItemVM(item, pic, Endate, Expense, Endate != null));
                                break;
                            }
                        }
                    }
                    else
                        Margen.Add(new CommitionItemVM(item, Endate, Expense));
                }
                else
                {
                    Margen.Add(new CommitionItemVM(item, Endate, Expense));
                }

            }
            if (i.Invoice.SAT_TypeDocument.Code != "E")
                if (Margen.Sum(s => s.CostFinal) != 0)
                    this.UnitCost = Margen.Sum(s => s.CostFinal);
            this.Utility = Margen.Sum(s => s.Utility);

            NewClient = false;
            int TotalInvoice = i.Invoice.Customer.CFDI_Invoice.Where(s => s.Created_Date <= Endate).Count();
            int TotalMount = Endate.HasValue? i.Invoice.Customer.CFDI_Invoice.Where(s => s.Created_Date.Month == Endate.Value.Month && s.Created_Date.Year == Endate.Value.Year).Count(): 0; 

            if (TotalInvoice == TotalMount)
                NewClient = true;

        }
         
        public InvoiceReportVM(CFDI_Invoice i)
        {
            this.StatusID = i.InvoiceStatusId_FK;
            this.Invoice = string.Format("{0}{1}", "", i.Folio);
            this.Customer = i.Customer.Name;
            this.DateInvoice = i.Created_Date;
            this.TypeOperarion = i.Cat_TypeInvoiceId_FK;
            this.TypeInvoice = i.TypeInvoice.Name;
            this.InvoiceId = i.Id;
            this.UUID = i.UUID;
            this.UserCreate = i.User.FullName;
            this.Currency = i.Currency.Code;
            this.Total = i.Total;

       
            decimal rate = (i.ExchangeRate == 0 ? 1 : i.ExchangeRate);
            this.ExchangeRate = rate;

          
            this.Subtotal_USD = (this.Currency == "USD") ? i.SubTotal : i.SubTotal / rate;
            this.Subtotal_MX = (this.Currency == "USD") ? i.SubTotal * rate : i.SubTotal;

            decimal ivaCalc = (i.SubTotal < i.Total) ? (i.Total - i.SubTotal) : 0;
            this.IVA = (this.Currency == "USD") ? ivaCalc : ivaCalc / rate;
            this.IVA_MX = (this.Currency == "USD") ? ivaCalc * rate : ivaCalc;

            this.Total_USD = this.Subtotal_USD + this.IVA;
            this.Total_MX = this.Subtotal_MX + this.IVA_MX;
            this.Total = this.Total_MX;

    
            decimal ret = (decimal)(i.RetentionAmount ?? 0);
            this.Retention_USD = (this.Currency == "USD") ? ret : ret / rate;
            this.Retention_MX = (this.Currency == "USD") ? ret * rate : ret;

            this.StatusText = GetStatusText(this.StatusID);
        }
         
        public InvoiceReportVM() { }

        private void Fill_standard_Real(Warehouse_LotItem LotItem, decimal AverageCost)
        {


            DetailCostSaleVM_Helper Helper = new DetailCostSaleVM_Helper(LotItem, AverageCost);
  

            this.Real_UnitCost_Material = Helper.Real_UnitCost_Material;
            this.Real_UnitCost_MO = Helper.Real_UnitCost_MO;
            this.Real_UnitCost_GIF = Helper.Real_UnitCost_GIF;

   

            this.Real_UnitCost = this.Real_UnitCost_Material + this.Real_UnitCost_MO + this.Real_UnitCost_GIF;
            this.Real_Total_Material = this.Quantity * this.Real_UnitCost_Material;
            this.Real_Total_MO = this.Quantity * this.Real_UnitCost_MO;
            this.Real_Total_GIF = this.Quantity * this.Real_UnitCost_GIF;
            this.Real_Total = this.Real_Total_Material + this.Real_Total_MO + this.Real_Total_GIF;



        }
         
        public class DetailCostSaleVM_Helper
        {
            public int PlanningHeadId { get; set; }
            public string Planning { get; set; }
            public DateTime Planning_Date { get; set; }
            public decimal Planning_Quantity { get; set; }
            public decimal Standar_UnitCost_Material { get; set; }
            public decimal Standar_UnitCost_MO { get; set; }
            public decimal Standar_UnitCost_GIF { get; set; }
            public decimal Real_UnitCost_Material { get; set; }
            public decimal Real_UnitCost_MO { get; set; }
            public decimal Real_UnitCost_GIF { get; set; }


            public DetailCostSaleVM_Helper(Warehouse_LotItem LotItem, decimal AverageCost)
            {
                if (LotItem.WHS_WarehouseLotItem_ParentId_FK == null)
                {
                    if (LotItem.PlanningFinishedProduct.Any())
                    {
                        var PC = LotItem.PlanningFinishedProduct.FirstOrDefault().PlanningHead.PlanningClose.FirstOrDefault();

                        this.PlanningHeadId = PC.Pln_PlanningHeadId_FK;
                        this.Planning = string.Format("{0}{1}"
                            , PC.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                            , PC.PlanningHead.Folio
                        );
                        this.Planning_Date = PC.Created_Date;
                        this.Planning_Quantity = PC.PlanningHead.SaleItem.Quantity;
                        this.Standar_UnitCost_Material = PC.TotalMaterial / PC.Quantity;
                        this.Standar_UnitCost_MO = PC.TotalMan / PC.Quantity;
                        this.Standar_UnitCost_GIF = PC.TotalMachine / PC.Quantity;

                        if (PC.RealTotal != null)
                        {
                            this.Real_UnitCost_Material = PC.RealTotalMaterial.Value / PC.Quantity;
                            this.Real_UnitCost_MO = PC.RealTotalMan.Value / PC.Quantity;
                            this.Real_UnitCost_GIF = PC.RealTotalMachine.Value / PC.Quantity;
                        }
                    }
                    else
                    {
                        this.Standar_UnitCost_Material = AverageCost;
                        this.Standar_UnitCost_MO = 0;
                        this.Standar_UnitCost_GIF = 0;

                        this.Real_UnitCost_Material = AverageCost;
                        this.Real_UnitCost_MO = 0;
                        this.Real_UnitCost_GIF = 0;
                    }
                }
                else
                {
                    var _LotItem = new DetailCostSaleVM_Helper(LotItem.Warehouse_LotItem_Parent, AverageCost);

                    this.PlanningHeadId = _LotItem.PlanningHeadId;
                    this.Planning = _LotItem.Planning;
                    this.Planning_Date = _LotItem.Planning_Date;
                    this.Planning_Quantity = _LotItem.Planning_Quantity;

                    this.Standar_UnitCost_Material = _LotItem.Standar_UnitCost_Material;
                    this.Standar_UnitCost_MO = _LotItem.Standar_UnitCost_MO;
                    this.Standar_UnitCost_GIF = _LotItem.Standar_UnitCost_GIF;

                    this.Real_UnitCost_Material = _LotItem.Real_UnitCost_Material;
                    this.Real_UnitCost_MO = _LotItem.Real_UnitCost_MO;
                    this.Real_UnitCost_GIF = _LotItem.Real_UnitCost_GIF;
                }
            }
        }

        public class NC_InvoiceAP
        {
            public int Id { get; set; }
            public string Folio { get; set; }
            
            public List<NC_InvoiceAP> POs { get; set; }

            public NC_InvoiceAP() { }
        }

        private string GetStatusText(int statusId)
        {
            string text = "";

            switch (statusId)
            {
                case 1: text = Resource.Pending2; break;
                case 2: text = Resource.Received; break;
                case 3: text = Resource.InvoiceWithCN; break;
                case 4: text = Resource.Programmed; break;
                case 5: text = Resource.Paidout; break;
                case 6: text = Resource.Partial; break;
                case 7: text = Resource.Applied; break;
                case 8: text = Resource.PreCancel; break;
                case 9: text = Resource.Cancelled; break;
                case 10: text = Resource.CanceledWithErrors; break;
                case 15: text = Resource.UnauthorizedCancellation; break;
            }

            return text;
        }



    }
}