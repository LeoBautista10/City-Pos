using ITNS.ERP.Model;
using ITNS.ERP.Synchronizer.Reports.ViewModels.ledger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.Invoices.Reports
{
    public class InvoiceReportItemLotVM
    {
        public string ShipTo { get; set; }

        public decimal Amount { get; set; }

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
        public decimal CostTotal { get; set; }
        public decimal? Utility { get; set; }
        public decimal? UtilityPercentage { get; set; }
        public int TypeInvoiceId { get; set; }
        public decimal SpecificCost { get; set; }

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

        public decimal? Real_Total_Material { get; set; }
        public decimal? Real_Total_MO { get; set; }
        public decimal? Real_Total_GIF { get; set; }
        public decimal? Real_Total { get; set; }
        public decimal? Quantity { get; set; }
        public decimal AverageCostSale { get; set; }
        public decimal CostSaleAverage { get; set; }

        public string FolioPO { get; set; }
        public DateTime? DatePaid_PO { get; set; }
        public int Id_PO { get; set; }
        public List<string> FolioInvoiceProvider { get; set; }
        public decimal FollioInvoiceTotalP { get; set; }
        public string Comments { get; set; }
        public string Lot { get; set; }
        public decimal OtherCost { get; set; }

        public string WarehousePO { get; set; }
        public string ProviderPO { get; set; }
        public string Lst_NC_InvociceAP { get; set; }
        public decimal PO_Amount_Item { get; set; }
        public DateTime? FechaCobroFactura { get; set; }
        public DateTime? LimitPaymentDate { get; set; }
        public int PaymentDays { get; set; }
        public InvoiceReportItemLotVM(PickingListItemLot i, Currency USD_exchange)
        {
            this.Amount = Utilities._Tofixed(i.Quantity, 2);
            this.Quantity = Utilities._Tofixed(i.Quantity, 2);

            this.PU = Utilities._Tofixed(i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().UnitPrice, 4);
            this.Subtotal = Utilities._Tofixed(i.Quantity * this.PU, 2);

            bool WithIVA = false;

            if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_SAT_TypeDocumentId_FK == 1)//Factura
            {
                if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.TransactionInvoice.Any())
                {
                    this.FechaCobroFactura = i.PickingListItem.CFDI_InvoiceItem.First().Invoice?.TransactionInvoice?.Max(s => s.BankTransaction?.Date_Bank);
                }
                if (i.PickingListItem.CFDI_InvoiceItem.First().Invoice != null)
                {
                    this.PaymentDays = i.PickingListItem.SaleItem != null ? i.PickingListItem.SaleItem.Sale.PaymentTerms.Days : i.PickingListItem.CFDI_InvoiceItem.First().Invoice.Customer.PaymentTerms.Days;
                    if (i.PickingListItem.PickingList.Transit != null)
                    {
                        var d = i.PickingListItem.PickingList.Transit.Name;
                        if (d != null && d != "")
                        {
                            this.PaymentDays += Convert.ToInt32(d);
                        }
                    }
                    this.LimitPaymentDate = i.PickingListItem.CFDI_InvoiceItem.First().Invoice.Created_Date.AddDays(this.PaymentDays);
                }
            }

            if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_SAT_TypeDocumentId_FK == 2 && (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_TypeInvoiceId_FK == 2 || i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_TypeInvoiceId_FK == 3))
            {
                if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.SubTotal < i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Total)
                    WithIVA = true;
            }
            else
            {

                if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.CustomerShipTo != null)
                {
                    this.ShipTo = i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.CustomerShipTo.Name;

                    if (!i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Customer.Foreign)
                    {
                        if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else if (i.PickingListItem != null)
                {
                    this.ShipTo = i.PickingListItem.PickingList.Sale.CustomerShipTo.Name;

                    if (!i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Customer.Foreign)
                    {
                        if (i.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else
                {
                    if (!i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Customer.Foreign)
                    {
                        if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Customer.CustomerShipTo.Any(a => a.TypeOperationId != 1))
                            WithIVA = true;
                    }
                }
            }

            if (WithIVA)
            {
                if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_SAT_TypeDocumentId_FK == 2 && (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_TypeInvoiceId_FK == 2 || i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_TypeInvoiceId_FK == 3))
                    this.IVA = Utilities._Tofixed(i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.IVA, 2);
                else
                    this.IVA = Utilities._Tofixed(((this.Subtotal * i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.IVA) / 100), 2);
            }
            this.ExchangeRate = i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.WinLostHistoryItem.Count() != 0 ? i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.WinLostHistoryItem.OrderByDescending(o => o.Created_Date).FirstOrDefault().ExchangeRate_OR : i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ExchangeRate;


            this.IVA_MX = this.IVA != 0 ? Utilities._Tofixed((this.IVA * this.ExchangeRate), 2) : 0;

            this.PU_MXN = Utilities._Tofixed((this.PU * this.ExchangeRate) / 1, 4);

            this.Total = Utilities._Tofixed(Subtotal + IVA, 2);
            this.UnitCost = Utilities._Tofixed(i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().AverageCost, 4);
            this.ToPay = i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ToPay * this.ExchangeRate;

            this.Subtotal_MX = this.Subtotal * this.ExchangeRate;
            this.Subtotal_USD = this.Subtotal;

            // i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_CurrencyId_FK;

            if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_CurrencyId_FK == 1)
            {
                if (USD_exchange.ExchangeRateHistoric.Any(s => s.Created_Date == i.Created_Date.Date))
                {
                    this.ExchangeRate = USD_exchange.ExchangeRateHistoric.Where(s => s.Created_Date == i.Created_Date.Date).FirstOrDefault().ExchangeRate;
                    this.Subtotal_USD = Subtotal / ExchangeRate;
                }
            }

            if (i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Cat_SAT_TypeDocumentId_FK == 2)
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

            if (i.PickingListItem != null)
            {
                if (i.PickingListItem.PickingListItemLot.Any())
                {
                    var Warehouse_LotItem = Utilities.GetLotItemParent(i.Warehouse_LotItem);

                    if (Warehouse_LotItem.ReceptionItem.Any())
                    {
                        var PO_data = Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder;
                        this.FolioPO = string.Format("{0}{1}", PO_data.Company.CompanyStartFolio.PrefixPurchaseOrder, PO_data.Folio);

                        if (PO_data?.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false).Count() > 0)
                        {
                           var lastPaidData= PO_data.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false)
                                                .Select(s => s.PPInvoice)
                                                .LastOrDefault();

                            if (lastPaidData != null)
                            {
                                if (lastPaidData.PrograminDate != null)
                                    this.DatePaid_PO = lastPaidData.PrograminDate;
                                if (lastPaidData.PPTransactionInvoice.Count > 0)
                                    this.DatePaid_PO = lastPaidData.PPTransactionInvoice.Max(s => s.BankTransaction.Date_Bank);
                            }
                                                
                        }
                       
                        this.Id_PO = PO_data.Id;//Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                        this.Lot = Warehouse_LotItem.Warehouse_Lot.Lot.ToString(); ;
                        this.WarehousePO = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;
                        this.ProviderPO = PO_data.Provider.Name;// Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Provider.Name;
                        decimal ExchangeRate_PO = 1;
                        if (PO_data.PPInvoiceOC.Count > 0 && PO_data.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK))
                        {
                            if (PO_data.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                                ExchangeRate_PO = PO_data.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.Rate;
                            else
                                ExchangeRate_PO = PO_data.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
                        }
                        else
                            ExchangeRate_PO = PO_data.ExchangeRate;

                        decimal UM_COnversionData = 1;
                        int UM_base = PO_data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK;
                        int UM_Convert = PO_data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK; ;

                        using (var db = new Data.ERPContext())
                        {
                            UM_COnversionData= db.UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_base && a.UM_Convert_UnitOfMeasureId_FK == UM_Convert).FirstOrDefault().Equivalent;
                        }


                        //Data.ERPContext erp_contex = new Data.ERPContext();
                            

                        if (PO_data.PO_External)
                        {
                            try
                            {

                                LedgerVM ProviderDataInvoices = new LedgerVM(PO_data, UM_COnversionData, i.PickingListItem.SaleItem.Cat_ArticleId_FK, "");

                                this.Utility = ProviderDataInvoices.LegderItems.FirstOrDefault().ProfitKG;
                                this.UtilityPercentage = ProviderDataInvoices.LegderItems.FirstOrDefault().ProfitPertsentage;


                                var CfdisP = ProviderDataInvoices.LegderItems.FirstOrDefault().Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9).ToList();
                                this.OtherCost = CfdisP.Sum(a => a.TotalMNX); PO_data.PPInvoiceOC.Where(w => w.PPInvoice.CreditNote == false).Sum(s => s.Expense_Amount); /*CfdisP.Sum(a => a.TotalMNX);*/
                                this.OtherCost *= -1;
                                this.OtherCost /= ProviderDataInvoices.LegderItems.FirstOrDefault().AmountKG;

                                this.FollioInvoiceTotalP = CfdisP.Sum(a => a.TotalMNX);

                                List<string> InvoiceP = new List<string>();
                                var InvoicePList = ProviderDataInvoices.LegderItems.FirstOrDefault().Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9).ToList();
                                foreach (var _invoiceP in InvoicePList)
                                    InvoiceP.Add(_invoiceP.FolioOperation);

                                this.FolioInvoiceProvider = InvoiceP;

                                this.SpecificCost = ProviderDataInvoices.LegderItems.FirstOrDefault().UnitCostMNXKG;
                                this.CostTotal = PO_data.Total * ExchangeRate_PO;//this.Amount * (this.SpecificCost - this.OtherCost);
                                this.PO_Amount_Item = ProviderDataInvoices.LegderItems.FirstOrDefault().Amount;

                            }
                            catch (Exception e)
                            {

                                Console.WriteLine(e.Message);
                            }
                        }                        
                        else
                        {
                            List<string> InvoiceP = new List<string>();

                            var PPInvoiceOC = Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Where(a => a.PPInvoice.Complement && a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10);

                            decimal TotalPPinvoice = 0;

                            foreach (var ppinvoice in PPInvoiceOC.Where(a => a.PPInvoice.Cat_TypeInvoiceId_FK != 26))
                            {
                                TotalPPinvoice += ppinvoice.Amount;
                            }

                            var PPAnticipoMercancias = PPInvoiceOC.Where(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 26).Select(a => a.PPInvoice.INV_PPInvoice).ToList();

                            List<int> NC_PP_PPAnticipoMercancias = new List<int>();

                            if (PPAnticipoMercancias.Any())
                            {

                                PPAnticipoMercancias.ForEach(a =>
                                {
                                    NC_PP_PPAnticipoMercancias.Add(a.Select(b => b.PP_CN_InvoiceId_FK).FirstOrDefault());
                                });//.Select(a => a.).ToList();
                            }

                            this.OtherCost = TotalPPinvoice == 0 ? 0 : (TotalPPinvoice / Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.Quantity);
                            var InvoicePP = Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Where(a => a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10).ToList();

                            foreach (var Invoiceprovider in InvoicePP.Where(a => a.PPInvoice != null && a.PPInvoice.Cat_TypeInvoiceId_FK != 26))
                            {
                                if (!NC_PP_PPAnticipoMercancias.Contains(Invoiceprovider.PP_CN_InvoiceId_FK))
                                {
                                    InvoiceP.Add(Invoiceprovider.PPInvoice.InvoiceFolio);
                                    this.FollioInvoiceTotalP += Invoiceprovider.PPInvoice.AmountMXN;
                                }


                            }

                            this.FolioInvoiceProvider = InvoiceP;
                            this.SpecificCost = (PO_data.Total * ExchangeRate_PO); // Warehouse_LotItem;

                            //this.SpecificCost = i.Warehouse_LotItem.Warehouse_Lot.UnitCost;
                            //this.CostTotal = this.Amount * (this.SpecificCost - this.OtherCost);
                        }



                    }
                     
                    if (Warehouse_LotItem.TransformationMaterialItemLot.Count() != 0 && Warehouse_LotItem.ReceptionItem.Count == 0)
                    {
                        var WITEM = Warehouse_LotItem.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                        var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                        var LotItemOriginal2 = Utilities.GetLotItemParent(WI);

                        var PO_data = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder : null);
                        var Cat_ArticleId_FK = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().PurchaseOrderItem.Cat_ArticleId_FK : 0);

                        this.FolioPO = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixPurchaseOrder + (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio.ToString() : "");
                        this.Id_PO = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                        
                        if (PO_data != null)
                        {
                            this.ProviderPO = PO_data.Provider.Name;// Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Provider.Name;
                            decimal ExchangeRate_PO = 1;
                            if (PO_data.PPInvoiceOC.Count > 0 && PO_data.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK))
                            {
                                if (PO_data.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                                    ExchangeRate_PO = PO_data.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.Rate;
                                else
                                    ExchangeRate_PO = PO_data.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
                            }
                            else
                                ExchangeRate_PO = PO_data.ExchangeRate;

                            //Data.ERPContext erp_contex = new Data.ERPContext();
                            //int UM_base = PO_data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK;
                            //int UM_Convert = PO_data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK; ;
                            //var UM_COnversionData = erp_contex.UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_base && a.UM_Convert_UnitOfMeasureId_FK == UM_Convert).FirstOrDefault().Equivalent;

                            decimal UM_COnversionData = 1;
                            int UM_base = PO_data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK;
                            int UM_Convert = PO_data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK; ;

                            using (var db = new Data.ERPContext())
                            {
                                UM_COnversionData = db.UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_base && a.UM_Convert_UnitOfMeasureId_FK == UM_Convert).FirstOrDefault().Equivalent;
                            }



                            LedgerVM ProviderDataInvoices = new LedgerVM(PO_data, UM_COnversionData, Cat_ArticleId_FK, "");

                            this.Utility = ProviderDataInvoices.LegderItems.FirstOrDefault().ProfitKG;
                            this.UtilityPercentage = ProviderDataInvoices.LegderItems.FirstOrDefault().ProfitPertsentage;


                            var CfdisP = ProviderDataInvoices.LegderItems.FirstOrDefault().Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9).ToList();
                            this.OtherCost = CfdisP.Sum(a => a.TotalMNX); PO_data.PPInvoiceOC.Where(w => w.PPInvoice.CreditNote == false).Sum(s => s.Expense_Amount); /*CfdisP.Sum(a => a.TotalMNX);*/
                            this.OtherCost *= -1;
                            this.OtherCost /= ProviderDataInvoices.LegderItems.FirstOrDefault().AmountKG;

                            this.FollioInvoiceTotalP = CfdisP.Sum(a => a.TotalMNX);

                            List<string> InvoiceP = new List<string>();
                            var InvoicePList = ProviderDataInvoices.LegderItems.FirstOrDefault().Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9).ToList();
                            foreach (var _invoiceP in InvoicePList)
                                InvoiceP.Add(_invoiceP.FolioOperation);

                            this.FolioInvoiceProvider = InvoiceP;
                            this.SpecificCost = ProviderDataInvoices.LegderItems.FirstOrDefault().UnitCostMNXKG;
                            this.CostTotal = PO_data.Total * ExchangeRate_PO;//this.Amount * (this.SpecificCost - this.OtherCost);
                            this.PO_Amount_Item = ProviderDataInvoices.LegderItems.FirstOrDefault().Amount;
                        }
                    }
                }


               
                Fill_standard_Real(i.Warehouse_LotItem, i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().AverageCost);

            }




            this.AverageCostSale = i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().AverageCost;
            this.CostSaleAverage = this.AverageCostSale * i.Quantity;

            decimal diference = 0, Real_UnitCost = 0;
            Real_UnitCost = this.Real_Total == null ? 0 : this.Real_Total.Value;
            diference = Real_UnitCost - this.CostSaleAverage;

            this.CostReal = diference;

            this.Comments = i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.CFDI_InvoiceItem.FirstOrDefault().Observations;
            //this.costa
            this.CostFinal = (this.UnitCost * this.Amount) + this.CostReal;
            //   this.Utility = this.Subtotal_MX - this.CostFinal;//Utilities._Tofixed(this.PU_MXN - this.UnitCost, 4);
            //  this.UtilityPercentage = (this.Utility / this.Subtotal_MX);

            //this.Utility = this.PU_MXN - (this.SpecificCost + this.OtherCost);
            ////////this.Utility = decimal.Round(this.PU_MXN, 4) - (decimal.Round(this.SpecificCost, 4)+decimal.Round( this.OtherCost,4));
            //////this.UtilityPercentage = (Utility / (PU_MXN == 0 ? 1 : PU_MXN));

          
                this.MXN_TotalCost = i.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().AverageCost * i.Quantity;
                this.Utility_NetSalesProduct = this.Subtotal_MX - this.MXN_TotalCost;
                this.UtilityPercentage_NetSalesProduct = this.Utility_NetSalesProduct / (this.Subtotal_MX==0?1:this.Subtotal_MX);
                this.TotalUtility_ReportForCustomer = this.Subtotal_MX - this.MXN_TotalCost;
                this.UtilityPercentage_ReportForCustomer =  this.TotalUtility_ReportForCustomer /( this.Subtotal_MX==0?1:this.Subtotal_MX) * 100;

        }

        public InvoiceReportItemLotVM(CFDI_InvoiceItem i, Currency USD_exchange)
        {

            this.TypeInvoiceId = i.Invoice.Cat_TypeInvoiceId_FK.Value;
            this.Amount = Utilities._Tofixed(i.Quantity, 2);
            this.Quantity = Utilities._Tofixed(i.Quantity, 2);

            this.ExchangeRate = i.Invoice.ExchangeRate;
            this.PU = Utilities._Tofixed(i.UnitPrice, 4);
            this.Subtotal = Utilities._Tofixed(i.Amount, 2);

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
                    this.IVA = Utilities._Tofixed(i.IVA, 2);
                else
                    this.IVA = Utilities._Tofixed(((this.Subtotal * i.Invoice.IVA) / 100), 2);
            }

            this.IVA_MX = this.IVA != 0 ? Utilities._Tofixed((this.IVA * i.Invoice.ExchangeRate), 2) : 0;

            this.PU_MXN = Utilities._Tofixed((this.PU * i.Invoice.ExchangeRate) / 1, 4);

            this.Total = Utilities._Tofixed(Subtotal + IVA, 2);
            this.UnitCost = Utilities._Tofixed(i.AverageCost, 4);
            this.ToPay = i.Invoice.ToPay * i.Invoice.ExchangeRate;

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

            if (i.Invoice.Cat_SAT_TypeDocumentId_FK != 1)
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

            if (i.PickingListItem != null)
            {
                this.SpecificCost = i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.UnitCost;



                if (i.PickingListItem.PickingListItemLot.Any())
                {
                    var Warehouse_LotItem = Utilities.GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);

                    if (Warehouse_LotItem.ReceptionItem.Any())
                    {
                        var PO_data = Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder;
                        this.FolioPO = string.Format("{0}{1}", PO_data.Company.CompanyStartFolio.PrefixPurchaseOrder, PO_data.Folio);
                        this.Id_PO = PO_data.Id;//Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                        this.Lot = Warehouse_LotItem.Warehouse_Lot.Lot.ToString(); ;
                        this.WarehousePO = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;
                        this.ProviderPO = PO_data.Provider.Name;// Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Provider.Name;
                        decimal ExchangeRate_PO = 1;
                        if (PO_data.PPInvoiceOC.Count > 0 && PO_data.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK))
                        {
                            if (PO_data.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                                ExchangeRate_PO = PO_data.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.Rate;
                            else
                                ExchangeRate_PO = PO_data.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == PO_data.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
                        }
                        else
                            ExchangeRate_PO = PO_data.ExchangeRate;


                        Data.ERPContext erp_contex = new Data.ERPContext();
                        int UM_base = PO_data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK;
                        int UM_Convert = PO_data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK; ;
                        var UM_COnversionData = erp_contex.UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_base && a.UM_Convert_UnitOfMeasureId_FK == UM_Convert).FirstOrDefault().Equivalent;

                        LedgerVM ProviderDataInvoices = new LedgerVM(PO_data, UM_COnversionData, i.PickingListItem.SaleItem.Cat_ArticleId_FK, "");

                        this.Utility = ProviderDataInvoices.LegderItems.FirstOrDefault().ProfitKG;
                        this.UtilityPercentage = ProviderDataInvoices.LegderItems.FirstOrDefault().ProfitPertsentage;


                        var CfdisP = ProviderDataInvoices.LegderItems.FirstOrDefault().Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9).ToList();
                        this.OtherCost = CfdisP.Sum(a => a.TotalMNX); PO_data.PPInvoiceOC.Where(w=> w.PPInvoice.CreditNote==false).Sum(s => s.Expense_Amount); /*CfdisP.Sum(a => a.TotalMNX);*/
                        this.OtherCost *= -1; 
                        this.OtherCost /= ProviderDataInvoices.LegderItems.FirstOrDefault().AmountKG;

                        this.FollioInvoiceTotalP = CfdisP.Sum(a => a.TotalMNX);

                        List<string> InvoiceP = new List<string>();
                        var InvoicePList = ProviderDataInvoices.LegderItems.FirstOrDefault().Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9).ToList();
                        foreach (var _invoiceP in InvoicePList)
                            InvoiceP.Add(_invoiceP.FolioOperation);

                        this.FolioInvoiceProvider = InvoiceP;

                        this.SpecificCost = (PO_data.Total * ExchangeRate_PO) / ProviderDataInvoices.LegderItems.FirstOrDefault().Amount;
                        this.CostTotal = PO_data.Total * ExchangeRate_PO;//this.Amount * (this.SpecificCost - this.OtherCost);
                        this.PO_Amount_Item = ProviderDataInvoices.LegderItems.FirstOrDefault().Amount;
                    }



                    if (Warehouse_LotItem.TransformationMaterialItemLot.Count() != 0 && Warehouse_LotItem.ReceptionItem.Count == 0)
                    {
                        var WITEM = Warehouse_LotItem.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                        var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                        var LotItemOriginal2 = Utilities.GetLotItemParent(WI);

                        this.FolioPO = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixPurchaseOrder + (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio.ToString() : "");
                        this.Id_PO = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                    }
                    /*
                    if (Warehouse_LotItem.ReceptionItem.Any())
                    {
                        this.FolioPO = string.Format("{0}{1}", Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.Company.CompanyStartFolio.PrefixPurchaseOrder, Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio);


                        this.Id_PO = Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                        List<string> InvoiceP = new List<string>();
                        foreach (var Invoiceprovider in Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC)
                        {
                            InvoiceP.Add(Invoiceprovider.PPInvoice.InvoiceFolio);
                            this.FollioInvoiceTotalP += Invoiceprovider.PPInvoice.AmountMXN;
                        }

                        this.FolioInvoiceProvider = InvoiceP;
                    }
                    */
                }

                Fill_standard_Real(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem, i.AverageCost);
            }




            this.AverageCostSale = i.AverageCost;
            this.CostSaleAverage = this.AverageCostSale * i.Quantity;

            decimal diference = 0, Real_UnitCost = 0;
            Real_UnitCost = this.Real_Total == null ? 0 : this.Real_Total.Value;
            diference = Real_UnitCost - this.CostSaleAverage;

            this.CostReal = diference;

            this.Comments = i.Invoice.CFDI_InvoiceItem.FirstOrDefault().Observations;
            //this.costa
            this.CostFinal = (this.UnitCost * this.Amount) + this.CostReal;
            //this.Utility = this.Subtotal_MX - this.CostFinal;//Utilities._Tofixed(this.PU_MXN - this.UnitCost, 4);
            //this.UtilityPercentage = (this.Utility / this.Subtotal_MX);

            //this.Utility = this.PU_MXN - this.SpecificCost;
            //this.UtilityPercentage = (Utility / (PU_MXN == 0 ? 1 : PU_MXN));

            this.MXN_TotalCost = i.AverageCost * i.Quantity;
            this.Utility_NetSalesProduct = this.Subtotal_MX - this.MXN_TotalCost;
            this.UtilityPercentage_NetSalesProduct = this.Utility_NetSalesProduct / this.Subtotal_MX;
            this.TotalUtility_ReportForCustomer = this.Subtotal_MX - this.MXN_TotalCost;
            this.UtilityPercentage_ReportForCustomer = (this.TotalUtility_ReportForCustomer / this.Subtotal_MX) * 100;

            if (i.Invoice.InvoiceRelationNC != null)
            {
                foreach (var item in i.Invoice.InvoiceRelationNC)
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
                        Lst_NC_InvociceAP += string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixInvoice, Invoice_AP.Folio);
                    }
                }
            }
        }


        public InvoiceReportItemLotVM(CFDI_InvoiceItem i_AppliedNC, Currency USD_exchange, Warehouse_Historical _Historical)
        {

            this.TypeInvoiceId = i_AppliedNC.Invoice.Cat_TypeInvoiceId_FK.Value;
            this.Amount = Utilities._Tofixed(_Historical.Movement, 2);
            this.Quantity = Utilities._Tofixed(_Historical.Movement, 2);
            var LotParent = Utilities.GetLotItemParent(_Historical.Warehouse_LotItem);
            this.Lot = LotParent.Warehouse_Lot.Lot.ToString();



            this.ExchangeRate = i_AppliedNC.Invoice.ExchangeRate;
            this.PU = Utilities._Tofixed(i_AppliedNC.UnitPrice, 4);
            this.Subtotal = this.Amount * i_AppliedNC.UnitPrice; //Utilities._Tofixed(i_AppliedNC.Amount, 2);

            bool WithIVA = false;

            if (i_AppliedNC.Invoice.Cat_SAT_TypeDocumentId_FK == 2 && (i_AppliedNC.Invoice.Cat_TypeInvoiceId_FK == 2 || i_AppliedNC.Invoice.Cat_TypeInvoiceId_FK == 3))
            {
                if (i_AppliedNC.Invoice.SubTotal < i_AppliedNC.Invoice.Total)
                    WithIVA = true;
            }
            else
            {

                if (i_AppliedNC.Invoice.CustomerShipTo != null)
                {
                    this.ShipTo = i_AppliedNC.Invoice.CustomerShipTo.Name;

                    if (!i_AppliedNC.Invoice.Customer.Foreign)
                    {
                        if (i_AppliedNC.Invoice.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else if (i_AppliedNC.PickingListItem != null)
                {
                    this.ShipTo = i_AppliedNC.PickingListItem.PickingList.Sale.CustomerShipTo.Name;

                    if (!i_AppliedNC.Invoice.Customer.Foreign)
                    {
                        if (i_AppliedNC.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else
                {
                    if (!i_AppliedNC.Invoice.Customer.Foreign)
                    {
                        if (i_AppliedNC.Invoice.Customer.CustomerShipTo.Any(a => a.TypeOperationId != 1))
                            WithIVA = true;
                    }
                }
            }

            if (WithIVA)
            {
                if (i_AppliedNC.Invoice.Cat_SAT_TypeDocumentId_FK == 2 && (i_AppliedNC.Invoice.Cat_TypeInvoiceId_FK == 2 || i_AppliedNC.Invoice.Cat_TypeInvoiceId_FK == 3))
                    this.IVA = Utilities._Tofixed(i_AppliedNC.IVA, 2);
                else
                    this.IVA = Utilities._Tofixed(((this.Subtotal * i_AppliedNC.Invoice.IVA) / 100), 2);
            }

            this.IVA_MX = this.IVA != 0 ? Utilities._Tofixed((this.IVA * i_AppliedNC.Invoice.ExchangeRate), 2) : 0;

            this.PU_MXN = Utilities._Tofixed((this.PU * i_AppliedNC.Invoice.ExchangeRate) / 1, 4);

            this.Total = Utilities._Tofixed(Subtotal + IVA, 2);
            this.UnitCost = Utilities._Tofixed(i_AppliedNC.AverageCost, 4);
            this.ToPay = i_AppliedNC.Invoice.ToPay * i_AppliedNC.Invoice.ExchangeRate;

            this.Subtotal_MX = this.Subtotal * i_AppliedNC.Invoice.ExchangeRate;
            this.Subtotal_USD = this.Subtotal;


            if (this.ExchangeRate == 1)
            {
                if (USD_exchange.ExchangeRateHistoric.Any(s => s.Created_Date == i_AppliedNC.Created_Date.Date))
                {
                    this.ExchangeRate = USD_exchange.ExchangeRateHistoric.Where(s => s.Created_Date == i_AppliedNC.Created_Date.Date).FirstOrDefault().ExchangeRate;
                    this.Subtotal_USD = Subtotal / ExchangeRate;
                }
            }


            this.CostTotalStandar = this.UnitCost * this.Amount;
            this.SpecificCost = _Historical.Warehouse_LotItem.Warehouse_Lot.UnitCost;


            if (i_AppliedNC.PickingListItem != null)
            {

                Fill_standard_Real(i_AppliedNC.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem, i_AppliedNC.AverageCost);

                if (i_AppliedNC.PickingListItem.PickingListItemLot.Any())
                {
                    var Warehouse_LotItem = Utilities.GetLotItemParent(i_AppliedNC.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);

                    if (Warehouse_LotItem.ReceptionItem.Any())
                    {
                        this.FolioPO = string.Format("{0}{1}", Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.Company.CompanyStartFolio.PrefixPurchaseOrder, Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio);
                        this.Id_PO = Warehouse_LotItem.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                        List<string> InvoiceP = new List<string>();

                        foreach (var Invoiceprovider in Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC)
                        {
                            InvoiceP.Add(Invoiceprovider.PPInvoice.InvoiceFolio);
                            this.FollioInvoiceTotalP += Invoiceprovider.PPInvoice.AmountMXN;
                        }

                        this.FolioInvoiceProvider = InvoiceP;
                    }


                    if (Warehouse_LotItem.TransformationMaterialItemLot.Count() != 0 && Warehouse_LotItem.ReceptionItem.Count == 0)
                    {
                        var WITEM = Warehouse_LotItem.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                        var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                        var LotItemOriginal2 = Utilities.GetLotItemParent(WI);

                        this.FolioPO = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixPurchaseOrder + (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio.ToString() : "");
                        this.Id_PO = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                    }
                }
            }





            this.AverageCostSale = i_AppliedNC.AverageCost;
            this.CostSaleAverage = this.AverageCostSale * i_AppliedNC.Quantity;

            decimal diference = 0, Real_UnitCost = 0;
            Real_UnitCost = this.Real_Total == null ? 0 : this.Real_Total.Value;
            diference = Real_UnitCost - this.CostSaleAverage;

            this.CostReal = diference;

            this.Comments = i_AppliedNC.Invoice.CFDI_InvoiceItem.FirstOrDefault().Observations;
            //this.costa
            this.CostFinal = (this.UnitCost * this.Amount) + this.CostReal;
            //this.Utility = this.Subtotal_MX - this.CostFinal;//Utilities._Tofixed(this.PU_MXN - this.UnitCost, 4);
            //this.UtilityPercentage = (this.Utility / this.Subtotal_MX);

            this.Utility = this.PU_MXN - this.SpecificCost;
            this.UtilityPercentage = (Utility / (PU_MXN == 0 ? 1 : PU_MXN));

            this.Utility *= -1;
            this.UtilityPercentage *= -1;
            this.SpecificCost *= -1;

            this.MXN_TotalCost = i_AppliedNC.AverageCost * i_AppliedNC.Quantity;
            this.Utility_NetSalesProduct = this.Subtotal_MX - this.MXN_TotalCost;
            this.UtilityPercentage_NetSalesProduct = this.Utility_NetSalesProduct / this.Subtotal_MX;
            this.TotalUtility_ReportForCustomer = this.Subtotal_MX - this.MXN_TotalCost;
            this.UtilityPercentage_ReportForCustomer = (this.TotalUtility_ReportForCustomer / this.Subtotal_MX) * 100;


            if (i_AppliedNC.Invoice.Cat_SAT_TypeDocumentId_FK != 1)
            {
                this.Total *= -1;
                this.ToPay = 0;
                this.Subtotal *= -1;
                this.IVA *= -1;
                this.IVA_MX *= -1;
                this.Subtotal_MX *= -1;
                this.Subtotal_USD *= -1;
                this.Amount *= -1;
            }

            if (i_AppliedNC.Invoice.InvoiceRelationNC != null)
            {
                foreach (var item in i_AppliedNC.Invoice.InvoiceRelationNC)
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
                        Lst_NC_InvociceAP += string.Format("{0}{1}", i_AppliedNC.Invoice.Company.CompanyStartFolio.PrefixInvoice, Invoice_AP.Folio);
                    }
                }
            }
        }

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

    }
}
