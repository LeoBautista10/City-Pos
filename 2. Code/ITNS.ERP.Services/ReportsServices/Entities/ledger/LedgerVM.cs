using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.ledger
{
   public class LedgerVM: MonitoringReportPOEXVM
    {
        public List<LegderItemVM> LegderItemVMs { get; set; }
        public string Incoterm { get; set; }
        public string PayTerms { get; set; }
        public string CustomsBroker { get; set; }
        public decimal Amount_Warehouse { get; set; }
        public decimal PendingReceivable { get; set; }
        public decimal Profit { get; set; }

        public int? PO_ExternalId { get; set; }
        public int CurrencyId { get; set; }
        public bool ThisContractIsClosed { get; set; }
        public DateTime CreateDate { get; set; }
        public bool IsReadyToClose { get; set; }
        public int StatusLedger { get; set; }
        //100.- en Operacion,
        //101.- vendido
        //102.-Listo para cerrar
        //103.- Autorizado(Listo para cerrar),
        //104 utoizacion denegada
        //105.-Cerrado
        /*
            1.	Operación
            2.	Vendido (candado de Zero inventario y todas las facturas de venta pagadas)
            3.	Listo para cerrar (candado de Zero inventario, todas las facturas de venta pagadas, factura de compra pagada, un mes de antigüedad)
            4.	Autorizado (Vendido y listo para cerrar tienen botón para convertirlo a este estatus)
            5.	Cerrado

         */

        public decimal RemainingInventory { get; set; }
        public decimal ProfitPertsentage { get; set; }
        public decimal ProfitKG { get; set; }
        public decimal QuantitySold { get; set; }
        public bool IsAuthorizedToClose { get; set; }

        public string CommentsReject { get; set; }
        public bool AnyCommentsReject { get; set; } = false;
        public decimal EstimatedProfit { get; set; }
        public DateTime? DateClosePO { get; set; }

        public decimal ExchangeRatePO { get; set; }
        public decimal ExchangeRateInvoicePP { get; set; }
        public LedgerVM(Model.PurchaseOrder po, decimal UM_ConversionVal, int? ArticleId, string CurrentPortalPURL, bool CheckIfItsToReadyClose = false)
        {
            this.PO_ExternalId = po.PurchaseOrderExternalId_FK;
            this.Id = po.Id;
            this.Folio = po.Folio;
            this.PrefixFolio = string.Format("{0}", po.Folio);
            this.RequiredDate = po.RequiredDate;
            this.DeliveryDate = po.RequiredDate;
            this.CreateDate = po.Created_Date;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.CurrencyId = po.Quotation.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0}", po.Quotation.Currency.Code);

            this.ThisContractIsClosed = (po.PO_External && po.PurchaseOrderExternal.Sys_StatusId_FK == 105);//(po.PO_External && po.PurchaseOrderExternal.SummaryClosedContracts.Any());

            if (this.ThisContractIsClosed)
                this.DateClosePO = po.PurchaseOrderExternal.SummaryClosedContracts.FirstOrDefault().Created_Date;

            this.CommentsReject = po.PurchaseOrderExternal.CommentsReject_ClosePO; //(po.PO_External && po.PurchaseOrderExternal.Sys_StatusId_FK == 104?po.PurchaseOrderExternal.CommentsReject_ClosePO:"");
            this.AnyCommentsReject = !string.IsNullOrWhiteSpace(this.CommentsReject);
            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK))
            {

                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.ExchangeRate;

            this.ExchangeRatePO = po.ExchangeRate;

            this.IVA = Convert.ToInt32(po.IVA);
            this.TotalIVA = po.TotalIVA;
            this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;


            Subtotal = (po.RetentionAmount == null ? po.Total : po.RetentionAmount.Value + po.Total);
            this.Subtotal -= TotalIVA;
            this.SubtotalMXN = this.Subtotal * this.ExchangeRate;


            this.Total = po.Total;
            this.TotalMXN = (po.Total * po.ExchangeRate);
            this.Total *= -1;
            this.TotalIVA *= -1;
            this.TotalIVA_MXN *= -1;

            this.Subtotal *= -1;
            this.TotalMXN *= -1;
            this.SubtotalMXN *= -1;

            this.Warehouse = po.Warehouse == null ? "" : string.Format("{0}", po.Warehouse.Name);
            this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
            //this.UnitValue = po.PurchaseOrderItem.FirstOrDefault().UnitCost;



            //this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate) / UM_ConversionVal;

            this.Incoterm = po.Incoterm != null ? po.Incoterm.Name : "";
            this.PayTerms = po.PaymentTerms != null ? po.PaymentTerms.Name : "";
            this.CustomsBroker = po.Provider_CB == null ? "" : po.Provider_CB.Name;


            List<LegderItemVM> lstByItem = new List<LegderItemVM>();




            if (po.PurchaseOrderItem != null)
            {
                if (ArticleId == null)
                {
                    foreach (var POItem in po.PurchaseOrderItem)
                    {
                        lstByItem.Add(new LegderItemVM(POItem, UM_ConversionVal, this.ExchangeRate, CurrentPortalPURL));
                        this.Article += string.Format("{0} | {1}, ", POItem.Article.Code, POItem.Article.Name);
                    }
                }
                else
                {
                    foreach (var POItem in po.PurchaseOrderItem.Where(a => a.Cat_ArticleId_FK == ArticleId))
                    {
                        lstByItem.Add(new LegderItemVM(POItem, UM_ConversionVal, this.ExchangeRate, CurrentPortalPURL));
                        this.Article += string.Format("{0} | {1}, ", POItem.Article.Code, POItem.Article.Name);
                    }
                }
            }

            this.LegderItemVMs = lstByItem;
            decimal AmountWSH = (this.LegderItemVMs.Sum(a => a.AmountWarehouse) == 0 ? 1 : this.LegderItemVMs.Sum(a => a.AmountWarehouse));

            this.EstimatedProfit = (po.EstimatedProfit == 0 || po.EstimatedProfit == null ? 1 : po.EstimatedProfit.Value * this.ExchangeRate) / AmountWSH;
            this.IsAuthorizedToClose = po.PurchaseOrderExternal == null ? false : po.PurchaseOrderExternal.IsAuthorizedToClose;

            List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };
            this.IsReadyToClose = true;
            // foreach (var PoItem in this.LegderItemVMs.AsParallel())
            foreach (var PoItem in this.LegderItemVMs.AsParallel())
            {
                PoItem.EstimatedProfit = this.EstimatedProfit * PoItem.AmountWarehouse;

                if (PoItem.Items != null)
                {
                    var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP) && a.TypeOperationOP != 14);

                    var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 13);

                    var cfdiAdvance = PoItem.Items.Where(a => a.TypeOperationOP == 13).Sum(a => a.TotalMNX);

                    this.RemainingInventory = PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse);
                    this.PendingReceivable = Cfdis.Sum(a => a.Charged);

                    this.Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (PoItem.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) + PoItem.FinancingCost + PoItem.Total_MarineInsurance + PoItem.ValuePOExchangeCoverage);
                    Profit = Cfdis.Sum(a => a.SubTotal_MXN) == 0 ? 0 : Profit;
                    this.ProfitPertsentage = (Profit / (Cfdis.Sum(a => a.TotalMNX) == 0 ? 1 : Cfdis.Sum(a => a.TotalMNX)));

                    this.ProfitKG = (Profit / (PoItem.AmountWarehouse == 0 ? 1 : PoItem.AmountWarehouse));

                    this.QuantitySold = PoItem.AmountWarehouse - (PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse));

                    //if (po.PurchaseOrderExternal != null)
                    //    switch (po.PurchaseOrderExternal.Sys_StatusId_FK)
                    //    {
                    //        case 100:
                    //        case 103:
                    //        case 104:
                    //        case 105:
                    //            this.StatusLedger = po.PurchaseOrderExternal.Sys_StatusId_FK.Value;
                    //            break;
                    //        default:
                    //            if (ThisContractIsClosed)
                    //                this.StatusLedger = 105;
                    //            else
                    //            if (RemainingInventory <= 0 && PendingReceivable <= 0 && cfdiAdvance == 0 && QuantitySold > 0 && PoItem.FechaPagoProveedor != null && (PoItem.FechaUltimaVenta.AddMonths(1) < DateTime.Now && po.PurchaseOrderExternal.IsAuthorizedToClose != true))
                    //                this.StatusLedger = 102;
                    //            else if (RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && !po.PurchaseOrderExternal.IsAuthorizedToClose)
                    //                this.StatusLedger = 101;
                    //            else if (po.PurchaseOrderExternal.IsAuthorizedToClose)
                    //                this.StatusLedger = 103;
                    //            else
                    //                this.StatusLedger = 100;
                    //            break;
                    //    }
                }
            }

            if (po.PurchaseOrderExternal != null)
            {
                switch (po.PurchaseOrderExternal.Sys_StatusId_FK)
                {
                    case 100:
                    case 103:
                    case 104:
                    case 105:
                        this.StatusLedger = po.PurchaseOrderExternal.Sys_StatusId_FK.Value;
                        break;
                    default:
                        if (this.LegderItemVMs.Select(a => a.StatusLedger).Distinct().Count() == 1)
                            this.StatusLedger = this.LegderItemVMs.First().StatusLedger;
                        else
                            this.StatusLedger = this.LegderItemVMs.Select(a => a.StatusLedger).Min();

                        break;

                }
            }

        }

        public LedgerVM(Model.PurchaseOrder po, decimal UM_ConversionVal, int? ArticleId, string CurrentPortalPURL)
        {


            this.PO_ExternalId = po.PurchaseOrderExternalId_FK;
            this.Id = po.Id;
            this.Folio = po.Folio;
            this.PrefixFolio = string.Format("{0}", po.Folio);
            this.RequiredDate = po.RequiredDate;
            this.DeliveryDate = po.RequiredDate;
            this.CreateDate = po.Created_Date;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.CurrencyId = po.Quotation.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0}", po.Quotation.Currency.Code);
            this.ThisContractIsClosed = (po.PO_External && po.PurchaseOrderExternal.Sys_StatusId_FK == 105);//(po.PO_External && po.PurchaseOrderExternal.SummaryClosedContracts.Any());

            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.ExchangeRate;

            this.IVA = Convert.ToInt32(po.IVA);
            this.TotalIVA = po.TotalIVA;
            this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;

            Subtotal = (po.RetentionAmount == null ? po.Total : po.RetentionAmount.Value + po.Total);
            this.Subtotal -= TotalIVA;
            this.SubtotalMXN = this.Subtotal * this.ExchangeRate;

            this.Total = po.Total;
            this.TotalMXN = (po.Total * po.ExchangeRate);
            this.Total *= -1;
            this.TotalIVA *= -1;
            this.TotalIVA_MXN *= -1;

            this.Subtotal *= -1;
            this.TotalMXN *= -1;
            this.SubtotalMXN *= -1;

            this.Warehouse = po.Warehouse == null ? "" : string.Format("{0}", po.Warehouse.Name);
            this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
            this.Incoterm = po.Incoterm != null ? po.Incoterm.Name : "";
            this.PayTerms = po.PaymentTerms != null ? po.PaymentTerms.Name : "";
            this.CustomsBroker = po.Provider_CB == null ? "" : po.Provider_CB.Name;

            List<LegderItemVM> lstByItem = new List<LegderItemVM>();

            if (po.PurchaseOrderItem != null)
            {
                if (ArticleId == null)
                {
                    foreach (var POItem in po.PurchaseOrderItem)
                    {
                        lstByItem.Add(new LegderItemVM(POItem, UM_ConversionVal, this.ExchangeRate, CurrentPortalPURL));
                        this.Article += string.Format("{0} | {1}, ", POItem.Article.Code, POItem.Article.Name);
                    }
                }
                else
                {
                    foreach (var POItem in po.PurchaseOrderItem.Where(a => a.Cat_ArticleId_FK == ArticleId))
                    {
                        lstByItem.Add(new LegderItemVM(POItem, UM_ConversionVal, this.ExchangeRate, CurrentPortalPURL));
                        this.Article += string.Format("{0} | {1}, ", POItem.Article.Code, POItem.Article.Name);
                    }
                }
            }

            this.LegderItemVMs = lstByItem;
            decimal AmountWSH = (this.LegderItemVMs.Sum(a => a.AmountWarehouse) == 0 ? 1 : this.LegderItemVMs.Sum(a => a.AmountWarehouse));

            this.EstimatedProfit = (po.EstimatedProfit == 0 || po.EstimatedProfit == null ? 1 : po.EstimatedProfit.Value * this.ExchangeRate) / AmountWSH;
            this.IsAuthorizedToClose = po.PurchaseOrderExternal != null && po.PurchaseOrderExternal.IsAuthorizedToClose;

            List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };
            this.IsReadyToClose = false;
            // foreach (var PoItem in this.LegderItemVMs.AsParallel())


            foreach (var PoItem in this.LegderItemVMs.AsParallel())
            {
                PoItem.EstimatedProfit = this.EstimatedProfit * PoItem.AmountWarehouse;

                if (PoItem.Items != null)
                {
                    var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP) && a.TypeOperationOP != 14);

                    var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 13);

                    var cfdiAdvance = PoItem.Items.Where(a => a.TypeOperationOP == 13).Sum(a => a.TotalMNX);

                    this.RemainingInventory = PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse);
                    this.PendingReceivable = Cfdis.Sum(a => a.Charged);

                    this.Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (PoItem.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) + PoItem.FinancingCost + PoItem.Total_MarineInsurance + PoItem.ValuePOExchangeCoverage);
                    Profit = Cfdis.Sum(a => a.SubTotal_MXN) == 0 ? 0 : Profit;
                    this.ProfitPertsentage = (Profit / (Cfdis.Sum(a => a.TotalMNX) == 0 ? 1 : Cfdis.Sum(a => a.TotalMNX)));

                    this.ProfitKG = (Profit / (PoItem.AmountWarehouse == 0 ? 1 : PoItem.AmountWarehouse));

                    this.QuantitySold = PoItem.AmountWarehouse - (PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse));

                    //if(po.PurchaseOrderExternal!=null)
                    //switch (po.PurchaseOrderExternal.Sys_StatusId_FK)
                    //{
                    //    case 100:
                    //    case 103:
                    //    case 104:
                    //    case 105:
                    //            if (po.PurchaseOrderExternal == null)
                    //                this.StatusLedger = 105;
                    //            else
                    //                this.StatusLedger = po.PurchaseOrderExternal.Sys_StatusId_FK.Value;
                    //        break;
                    //    default:
                    //        if (ThisContractIsClosed)
                    //            this.StatusLedger = 105;
                    //        else
                    //        if (RemainingInventory <= 0 && PendingReceivable <= 0 && cfdiAdvance == 0 && QuantitySold > 0 && PoItem.FechaPagoProveedor != null && (PoItem.FechaUltimaVenta.AddMonths(1) < DateTime.Now && po.PurchaseOrderExternal.IsAuthorizedToClose!=true))
                    //            {
                    //                this.StatusLedger = 102;
                    //                this.IsReadyToClose = true;
                    //            }
                    //        else if (RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && !po.PurchaseOrderExternal.IsAuthorizedToClose)
                    //            this.StatusLedger = 101;
                    //        else if (po.PurchaseOrderExternal.IsAuthorizedToClose)
                    //            this.StatusLedger = 103;
                    //        else
                    //            this.StatusLedger = 100;
                    //        break;
                    //}



                }
            }

            if (po.PurchaseOrderExternal != null)
            {
                switch (po.PurchaseOrderExternal.Sys_StatusId_FK)
                {
                    case 100:
                    case 103:
                    case 104:
                    case 105:
                        this.StatusLedger = po.PurchaseOrderExternal.Sys_StatusId_FK.Value;
                        break;
                    default:
                        if (this.LegderItemVMs.Select(a => a.StatusLedger).Distinct().Count() == 1)
                            this.StatusLedger = this.LegderItemVMs.First().StatusLedger;
                        else
                            this.StatusLedger = this.LegderItemVMs.Select(a => a.StatusLedger).Min();

                        break;

                }
            }
            //if (this.LegderItemVMs.Select(a => a.StatusLedger).Distinct().Count() == 1)
            //{
            //    this.StatusLedger = this.LegderItemVMs.First().StatusLedger;
            //}
            //else
            //{
            //    this.StatusLedger=  this.LegderItemVMs.Select(a => a.StatusLedger).Min();
            //}

        }

        public LedgerVM(Model.PurchaseOrder po, decimal UM_ConversionVal, int? ArticleId, string CurrentPortalPURL, ConfigurationLedgerLMXVM ConfigLedger)
        {


            this.PO_ExternalId = po.PurchaseOrderExternalId_FK;
            this.Id = po.Id;
            this.Folio = po.Folio;
            this.PrefixFolio = string.Format("{0}", po.Folio);
            this.RequiredDate = po.RequiredDate;
            this.DeliveryDate = po.RequiredDate;
            this.CreateDate = po.Created_Date;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.CurrencyId = po.Quotation.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0}", po.Quotation.Currency.Code);
            this.ThisContractIsClosed = (po.PO_External && po.PurchaseOrderExternal.Sys_StatusId_FK == 105);//(po.PO_External && po.PurchaseOrderExternal.SummaryClosedContracts.Any());

            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.Cat_CurrencyId_FK == po.Quotation.Cat_CurrencyId_FK).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.ExchangeRate;

            this.ExchangeRatePO = po.ExchangeRate;


            this.IVA = Convert.ToInt32(po.IVA);
            this.TotalIVA = po.TotalIVA;
            this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;

            Subtotal = (po.RetentionAmount == null ? po.Total : po.RetentionAmount.Value + po.Total);
            this.Subtotal -= TotalIVA;
            this.SubtotalMXN = this.Subtotal * this.ExchangeRate;

            this.Total = po.Total;
            this.TotalMXN = (po.Total * po.ExchangeRate);
            this.Total *= -1;
            this.TotalIVA *= -1;
            this.TotalIVA_MXN *= -1;

            this.Subtotal *= -1;
            this.TotalMXN *= -1;
            this.SubtotalMXN *= -1;

            this.Warehouse = po.Warehouse == null ? "" : string.Format("{0}", po.Warehouse.Name);
            this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
            this.Incoterm = po.Incoterm != null ? po.Incoterm.Name : "";
            this.PayTerms = po.PaymentTerms != null ? po.PaymentTerms.Name : "";
            this.CustomsBroker = po.Provider_CB == null ? "" : po.Provider_CB.Name;

            List<LegderItemVM> lstByItem = new List<LegderItemVM>();

            if (po.PurchaseOrderItem != null)
            {
                if (ArticleId == null)
                {
                    foreach (var POItem in po.PurchaseOrderItem)
                    {
                        lstByItem.Add(new LegderItemVM(POItem, UM_ConversionVal, this.ExchangeRate, CurrentPortalPURL, ConfigLedger));
                        this.Article += string.Format("{0} | {1}, ", POItem.Article.Code, POItem.Article.Name);
                    }
                }
                else
                {
                    foreach (var POItem in po.PurchaseOrderItem.Where(a => a.Cat_ArticleId_FK == ArticleId))
                    {
                        lstByItem.Add(new LegderItemVM(POItem, UM_ConversionVal, this.ExchangeRate, CurrentPortalPURL, ConfigLedger));
                        this.Article += string.Format("{0} | {1}, ", POItem.Article.Code, POItem.Article.Name);
                    }
                }
            }

            this.LegderItemVMs = lstByItem;
            decimal AmountWSH = (this.LegderItemVMs.Sum(a => a.AmountWarehouse) == 0 ? 1 : this.LegderItemVMs.Sum(a => a.AmountWarehouse));

            this.EstimatedProfit = (po.EstimatedProfit == 0 || po.EstimatedProfit == null ? 1 : po.EstimatedProfit.Value * this.ExchangeRate) / AmountWSH;
            this.IsAuthorizedToClose = po.PurchaseOrderExternal != null && po.PurchaseOrderExternal.IsAuthorizedToClose;

            List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };
            this.IsReadyToClose = false;
            // foreach (var PoItem in this.LegderItemVMs.AsParallel())


            foreach (var PoItem in this.LegderItemVMs.AsParallel())
            {
                PoItem.EstimatedProfit = this.EstimatedProfit * PoItem.AmountWarehouse;

                if (PoItem.Items != null)
                {
                    var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP) && a.TypeOperationOP != 14);

                    var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 13);

                    var cfdiAdvance = PoItem.Items.Where(a => a.TypeOperationOP == 13).Sum(a => a.TotalMNX);

                    this.RemainingInventory = PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse);
                    this.PendingReceivable = Cfdis.Sum(a => a.Charged);

                    this.Profit = Cfdis.Sum(a => a.SubTotal_MXN) +
                        (PoItem.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) +
                        PoItem.FinancingCost + PoItem.Total_MarineInsurance +
                        PoItem.ValuePOExchangeCoverage + PoItem.DistributionCost);

                    Profit = Cfdis.Sum(a => a.SubTotal_MXN) == 0 ? 0 : Profit;
                    this.ProfitPertsentage = (Profit / (Cfdis.Sum(a => a.TotalMNX) == 0 ? 1 : Cfdis.Sum(a => a.TotalMNX)));

                    this.ProfitKG = (Profit / (PoItem.AmountWarehouse == 0 ? 1 : PoItem.AmountWarehouse));

                    this.QuantitySold = PoItem.AmountWarehouse - (PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse));



                }
            }

            if (po.PurchaseOrderExternal != null)
            {
                switch (po.PurchaseOrderExternal.Sys_StatusId_FK)
                {
                    case 100:
                    case 103:
                    case 104:
                    case 105:
                        this.StatusLedger = po.PurchaseOrderExternal.Sys_StatusId_FK.Value;
                        break;
                    default:
                        if (this.LegderItemVMs.Select(a => a.StatusLedger).Distinct().Count() == 1)
                            this.StatusLedger = this.LegderItemVMs.First().StatusLedger;
                        else
                            this.StatusLedger = this.LegderItemVMs.Select(a => a.StatusLedger).Min();

                        break;

                }
            }


        }

        public LedgerVM() { }
        ~LedgerVM() { }
    }
}
