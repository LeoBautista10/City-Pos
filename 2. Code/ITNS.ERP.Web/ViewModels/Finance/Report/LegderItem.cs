using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.Report
{
    public class LegderItem : MonitoringReportPOEXByItemVM
    {
        public decimal SubTotal_MarineInsurance { get; set; }
        public decimal Total_MarineInsurance { get; set; }
        public decimal FinancingCost { get; set; }

        public decimal SubTotal_CreditInsure { get; set; }
        public decimal Total_CreditInsure { get; set; }

        public DateTime? FechaPagoProveedor { get; set; }
        public DateTime? FechaPagoCliente { get; set; }
        public DateTime FechaUltimaVenta { get; set; }

        public decimal ExchangeCoverage { get; set; }
        public decimal ValuePOExchangeCoverage { get; set; }
        public decimal ExchangeCoverageParameter { get; set; }
        public decimal SubTotalOtherExpenses { get; set; }
        public decimal TotalOtherExpenses { get; set; }
        public decimal MarineInsuranceParameter { get; set; }
        public decimal FinancingCostParameter { get; set; }
        public decimal CreditInsureParameter { get; set; }
        public int TotalSalesMade { get; set; }
        public int TotalSalesPaidFull { get; set; }
        public int NumberPaidSales { get; set; }
        public DateTime DateLastPaidSale { get; set; }
        public decimal TotalInvoice_USD { get; set; }
        public decimal TotalInvoice_USD_Weighted { get; set; }
        public decimal TotalInvoice_EUR { get; set; }
        public decimal TotalInvoice_EUR_Weighted { get; set; }
        public decimal Total_NC_MXN { get; set; }
        public decimal AveragePayDays { get; set; }
        public decimal Total_AdjustmentInventory { get; set; }

        public decimal CreditInsuranse_SalesSubTotal_MXN { get; set; }
        public decimal CreditInsurance_SalesTotal_MXN { get; set; }
        public bool IsReadyToClose { get; set; }
        public bool ThisContractIsClosed { get; set; }
        public int StatusLedger { get; set; }

        public decimal RemainingInventory { get; set; }
        public decimal PendingReceivable { get; set; }
        public decimal Profit { get; set; }
        public decimal ProfitPertsentage { get; set; }
        public decimal ProfitKG { get; set; }
        public decimal QuantitySold { get; set; }
        public decimal EstimatedProfit { get; set; }
        public decimal?  TotalSalesMXN { get; set; }
        public bool DistributionCostEnabled { get; set; }
        public decimal SubtotalDistributionCost { get; set; } = 0;
        public decimal DistributionCost { get; set; } = 0;
        public decimal DistributionCostParameter { get; set; }
        public bool EnableFinanceCost { get; set; } = false;
        public decimal FinanceCostIn { get; set; } = 0;
        public decimal FinanceCostOut { get; set; } = 0;

        public LegderItem(Model.PurchaseOrderItem PI, 
            decimal UM_ConversionVal, 
            decimal ExchangeRate, 
            string CurrentPortalPURL)
        {

            try
            {
                this.MarineInsuranceParameter = (PI.PurchaseOrder.Company.CompanySystemAlteration.MarineInsurance ? PI.PurchaseOrder.Company.CompanySystemAlteration.Percentage_MarineInsurance.Value : 0.0917m);
                this.FinancingCostParameter = (PI.PurchaseOrder.Company.CompanySystemAlteration.CostFinancing ? PI.PurchaseOrder.Company.CompanySystemAlteration.Percentage_CostFinancing.Value : 5m);
                if (PI.PurchaseOrder.Company.CompanySystemAlteration.CreditInsurance)
                    this.CreditInsureParameter = (PI.PurchaseOrder.Company.CompanySystemAlteration.CreditInsurance ? PI.PurchaseOrder.Company.CompanySystemAlteration.Percentage_CreditInsurance.Value : 0.28m);
                else
                    this.CreditInsureParameter = 0;

                this.ExchangeCoverageParameter= (PI.PurchaseOrder.Company.CompanySystemAlteration.ProfitSplitAdjustment ? PI.PurchaseOrder.Company.CompanySystemAlteration.Persentage_ProfitSplitAdjustment.Value : 1.15m);
                //this.FinancingCostParameter =PI.PurchaseOrder.Company.CompanySystemAlteration. 5m;

                this.ExchangeRate = ExchangeRate;// PI.PurchaseOrder.ExchangeRate;
                this.UnitMeasurement_Id = PI.UnitOfMeasureConversionId_FK.Value;
                this.UM = PI.UnitOfMeasureConversion == null ? PI.Article.UnitOfMeasure.Code : PI.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
                this.ArticleId = PI.Cat_ArticleId_FK.Value;
                this.Article = string.Format("{0} | {1} | {2}", PI.Article.Code, (PI.PurchaseOrder.ArticleService == false ? PI.DescriptionService : PI.Article.Name), PI.Article.UnitOfMeasure.Code);
                this.Brand = PI.Article.Cat_Brand?.Name;
                this.Group = PI.Article.SubGroup?.Group?.Name;
                this.BuyerInitials = PI.Buyers?.Name;

                List<MonitoringReportPOEXItemVM> lst = new List<MonitoringReportPOEXItemVM>();

                this.Amount = PI.Quantity;
                this.AmountKG = PI.Quantity * UM_ConversionVal;
                this.Subtotal = PI.SubTotal;
                this.TotalIVA = PI.PurchaseOrder.IVA > 0 ? (PI.SubTotal + ((PI.SubTotal * PI.PurchaseOrder.IVA) / 100)) : 0;
                this.Total = this.Subtotal + this.TotalIVA; 
                this.SubtotalMXN = this.ExchangeRate * PI.SubTotal;
                this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;
                this.TotalMXN = this.SubtotalMXN + this.TotalIVA_MXN;
                this.UM_Warehouse = PI.Article.UnitOfMeasure.Code;
                this.UnitValue = PI.UnitCost;

                if (PI.ReceptionItem.Where(a => !a.Reception.Cancel).Any())
                    this.ExchangeRate = PI.ReceptionItem.Where(a => !a.Reception.Cancel).FirstOrDefault().Reception.ExchangeRate;

                this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate) / (UM_ConversionVal == 0 ? 1 : UM_ConversionVal);

                foreach (var ReceptionItem in PI.ReceptionItem.Where(a => !a.Reception.Cancel))
                {
                    this.ExchangeRate = ReceptionItem.Reception.ExchangeRate;

                    this.AmountWarehouse += ReceptionItem.ReceivedInCurrentUnitOfMeasure == null ? 0 : ReceptionItem.ReceivedInCurrentUnitOfMeasure.Value;
                    this.Lot += ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot + " ";
                    this.Comments += string.Format("{0}, ", ReceptionItem.Observations);


                    #region Conversion de materiales
                    if (ReceptionItem.Warehouse_LotItem.Warehouse_LotItem_Children.Any())
                        foreach (var R in ReceptionItem.Warehouse_LotItem.Warehouse_LotItem_Children)
                        {
                            if (R.TransformationMaterialItemLot.Any())
                            { 
                                foreach (var AdjustLot in R.TransformationMaterialItemLot.Where(w => w.TransformationMaterialItem.ItIsMaterialRaw == true))
                                {
                                    lst.Add(new MonitoringReportPOEXItemVM(AdjustLot));
                                }
                                foreach (var TM in R.TransformationMaterialItemLot.Where(w => w.TransformationMaterialItem.ItIsMaterialRaw == true))
                                {
                                    decimal QtyCMP = 0;
                                    QtyCMP = TM.Quantity;
                                    var LOT_LISTCMP = TM.TransformationMaterialItem.TransformationMaterial.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == false).SelectMany(s => s.TransformationMaterialItemLot).ToList();
                                    foreach (var AdjustLot in LOT_LISTCMP)
                                    {

                                        //Picking sin factura
                                        foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a =>
                                                                                                                a.PickingListItem.Invoiced == null &&
                                                                                                                a.PickingListItem.Accepted &&
                                                                                                                a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                                a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                                a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                                                                                                ))
                                            lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG));


                                        // Picking facturado
                                        foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                                            && a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                        {
                                            var F = new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG);
                                            if (!lst.Any(a => a.Lote == F.Lote))
                                                lst.Add(F);


                                            foreach (var nc in lot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP)
                                            {
                                                Data.ERPContext erp_contex = new Data.ERPContext();
                                                CFDI_Invoice data_NC = null;
                                                data_NC = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);

                                                var InvoicewithNC = nc.Invoice_AP.CFDI_InvoiceItem;
                                                string UM = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                                                string Lote = ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
                                                string WSH = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";
                                                //decimal Lot_Qty = ReceptionItem.Warehouse_LotItem.Quantity;

                                                if (data_NC.Cat_TypeInvoiceId_FK == 3)
                                                {
                                                    var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                                a.Folio == data_NC.Folio &&
                                                                                                a.WHS_WarehouseLotItemId_FK == lot.WHS_WarehouseLotItemId_FK &&//. ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                                a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                                ).FirstOrDefault();
                                                    if (_Historical != null)
                                                        lst.Add(new MonitoringReportPOEXItemVM(_Historical, data_NC, UM, Lote, WSH, UnitCostMNXKG));

                                                }
                                                else
                                                {
                                                    lst.Add(new MonitoringReportPOEXItemVM(data_NC, UM, Lote, WSH, UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                                                }
                                            }
                                        }

                                        //  pagada Parcial
                                        foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                        {

                                            var F = new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG);
                                            if (!lst.Any(a => a.Lote == F.Lote))
                                                lst.Add(F);
                                        }

                                        //  pagada
                                        var Fact_Pagada_sin_transferCMP = AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true
                                        && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5
                                        && (a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                        || a.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                        ));
                                        foreach (var lot in Fact_Pagada_sin_transferCMP)
                                        {
                                            if (lot.PickingListItem.PickingListItemLot.Count() == 1)
                                            {
                                                var F = new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG);
                                                if (!lst.Any(a => a.Lote == F.Lote))
                                                    lst.Add(F);
                                            }
                                            else
                                            {
                                                foreach (var lotL in lot.PickingListItem.PickingListItemLot.Where(w => w.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                                || w.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                                {
                                                    var F = new MonitoringReportPOEXItemVM(lotL, 3, UnitCostMNXKG);
                                                    if (!lst.Any(a => a.FolioOperation == F.FolioOperation && a.Amount == F.Amount))
                                                        lst.Add(F);
                                                }
                                            }
                                        }


                                        foreach (var AdjustLotC in AdjustLot.Warehouse_LotItem.Warehouse_LotItem_Children)
                                        {
                                            //Picking sin factura
                                            foreach (var lot in AdjustLotC.PickingListItemLot.Where(a =>
                                                                                                                    a.PickingListItem.Invoiced == null &&
                                                                                                                    a.PickingListItem.Accepted &&
                                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                                    a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id
                                                                                                                    ))
                                                lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG));


                                            // Picking facturado
                                            foreach (var lot in AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                                                && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id))
                                            {
                                                var F = new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG);
                                                if (!lst.Any(a => a.Lote == F.Lote && a.FolioOperation == F.FolioOperation))
                                                    lst.Add(F);

                                                foreach (var nc in lot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP)
                                                {
                                                    Data.ERPContext erp_contex = new Data.ERPContext();
                                                    CFDI_Invoice data_NC = null;
                                                    data_NC = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);

                                                    var InvoicewithNC = nc.Invoice_AP.CFDI_InvoiceItem;
                                                    string UM = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                                                    string Lote = ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
                                                    string WSH = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";
                                                    //decimal Lot_Qty = ReceptionItem.Warehouse_LotItem.Quantity;

                                                    if (data_NC.Cat_TypeInvoiceId_FK == 3)
                                                    {
                                                        var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                                    a.Folio == data_NC.Folio &&
                                                                                                    a.WHS_WarehouseLotItemId_FK == lot.WHS_WarehouseLotItemId_FK &&//. ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                                    a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                                    ).FirstOrDefault();
                                                        if (_Historical != null)
                                                            lst.Add(new MonitoringReportPOEXItemVM(_Historical, data_NC, UM, Lote, WSH, UnitCostMNXKG));

                                                    }
                                                    else
                                                    {
                                                        lst.Add(new MonitoringReportPOEXItemVM(data_NC, UM, Lote, WSH, UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                                                    }
                                                }
                                            }

                                            //  pagada Parcial
                                            foreach (var lot in AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id))
                                            {

                                                var F = new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG);
                                                if (!lst.Any(a => a.Lote == F.Lote))
                                                    lst.Add(F);
                                            }

                                            //  pagada
                                            var Fact_Pagada_sin_transferCMPC = AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5 && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id);
                                            foreach (var lot in Fact_Pagada_sin_transferCMPC)
                                            {

                                                var F = new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG);
                                                if (!lst.Any(a => a.Lote == F.Lote))
                                                    lst.Add(F); 
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    else
                    {
                        var R = ReceptionItem.Warehouse_LotItem;
                        if (R.TransformationMaterialItemLot.Any())
                        {
                            foreach (var AdjustLot in R.TransformationMaterialItemLot.Where(w => w.TransformationMaterialItem.ItIsMaterialRaw == true))
                            {
                                lst.Add(new MonitoringReportPOEXItemVM(AdjustLot));
                            }
                            foreach (var TM in R.TransformationMaterialItemLot.Where(w => w.TransformationMaterialItem.ItIsMaterialRaw == true))
                            {
                                decimal QtyCMP = 0; 
                                QtyCMP = TM.Quantity;   
                                    

                                foreach (var AdjustLot in TM.TransformationMaterialItem.TransformationMaterial
                                    .TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == false)
                                    .SelectMany(s => s.TransformationMaterialItemLot))
                                {
                                     
                                    //Picking sin factura
                                    foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a =>
                                                                                                            a.PickingListItem.Invoiced == null &&
                                                                                                            a.PickingListItem.Accepted &&
                                                                                                            a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                            a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                            a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                                                                                            ))
                                        lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG));


                                    // Picking facturado
                                    foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                                        && a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                    {
                                        if (QtyCMP != 0  )
                                        {
                                            lot.Quantity = QtyCMP;
                                        }
                                        var F = new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG);
                                        if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                            lst.Add(F);

                                        foreach (var nc in lot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP)
                                        {
                                            Data.ERPContext erp_contex = new Data.ERPContext();
                                            CFDI_Invoice data_NC = null;
                                            data_NC = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);

                                            var InvoicewithNC = nc.Invoice_AP.CFDI_InvoiceItem;
                                            string UM = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                                            string Lote = ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
                                            string WSH = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";
                                            //decimal Lot_Qty = ReceptionItem.Warehouse_LotItem.Quantity;

                                            if (data_NC.Cat_TypeInvoiceId_FK == 3)
                                            {
                                                var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                            a.Folio == data_NC.Folio &&
                                                                                            a.WHS_WarehouseLotItemId_FK == lot.WHS_WarehouseLotItemId_FK &&//. ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                            a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                            ).FirstOrDefault();
                                                if (_Historical != null)
                                                    lst.Add(new MonitoringReportPOEXItemVM(_Historical, data_NC, UM, Lote, WSH, UnitCostMNXKG));

                                            }
                                            else
                                            {
                                                lst.Add(new MonitoringReportPOEXItemVM(data_NC, UM, Lote, WSH, UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                                            }
                                        }
                                    }

                                    //  pagada Parcial
                                    foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                    {
                                        if (QtyCMP != 0)
                                        {
                                            lot.Quantity = QtyCMP;
                                        }
                                        var F = new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG);
                                        if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                            lst.Add(F);
                                    }

                                    //  pagada
                                    var Fact_Pagada_sin_transferCMP = AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true
                                    && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5
                                    && (a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                    || a.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                    ));
                                    foreach (var lot in Fact_Pagada_sin_transferCMP)
                                    {
                                        if (lot.PickingListItem.PickingListItemLot.Count() == 1)
                                        {
                                            if (QtyCMP != 0)
                                            {
                                                lot.Quantity = QtyCMP;
                                            }
                                            var F = new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG);
                                            if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                                lst.Add(F);
                                        }
                                        else
                                        {
                                            foreach (var lotL in lot.PickingListItem.PickingListItemLot.Where(w => w.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                            || w.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                            {
                                                if (QtyCMP != 0)
                                                {
                                                    lot.Quantity = QtyCMP;
                                                }
                                                var F = new MonitoringReportPOEXItemVM(lotL, 3, UnitCostMNXKG);
                                                if (!lst.Any(a => a.FolioOperation == F.FolioOperation && a.Amount == F.Amount))
                                                    lst.Add(F);
                                            }
                                        }
                                    }


                                    foreach (var AdjustLotC in AdjustLot.Warehouse_LotItem.Warehouse_LotItem_Children)
                                    {
                                        //Picking sin factura
                                        foreach (var lot in AdjustLotC.PickingListItemLot.Where(a =>
                                                                                                                a.PickingListItem.Invoiced == null &&
                                                                                                                a.PickingListItem.Accepted &&
                                                                                                                a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                                a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                                a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id
                                                                                                                ))
                                            lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG));


                                        // Picking facturado
                                        foreach (var lot in AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                                            && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id))
                                        {
                                            var F = new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG);
                                            if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                                lst.Add(F);
                                        }

                                        //  pagada Parcial
                                        foreach (var lot in AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id))
                                        {

                                            var F = new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG);
                                            if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                                lst.Add(F);
                                        }

                                        //  pagada
                                        var Fact_Pagada_sin_transferCMPC = AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5 && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id);
                                        foreach (var lot in Fact_Pagada_sin_transferCMPC)
                                        {

                                            var F = new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG);
                                            if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                                lst.Add(F);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion

                 


                    ///NC de proveedor(Regreso de material)
                    if (ReceptionItem.Warehouse_LotItem.PPInvoice_ReturnItemLot != null)
                    {
                        foreach (var LOt_NCP in ReceptionItem.Warehouse_LotItem.PPInvoice_ReturnItemLot)
                            lst.Add(new MonitoringReportPOEXItemVM(LOt_NCP));

                    }

                    //Picking sin factura
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a =>
                                                                                                    a.PickingListItem.Invoiced == null &&
                                                                                                    a.PickingListItem.Accepted &&
                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                    a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK
                                                                                                    ))
                        lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG));


                    // Picking facturado
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a =>
                                                                                                        a.PickingListItem.Invoiced == true &&
                                                                                                        (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                        &&
                                                                                                        a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK
                                                                                                        ))
                        lst.Add(new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG));

                    //  pagada Parcial
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK))
                        lst.Add(new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG));

                    //  pagada
                    var Fact_Pagada_sin_transfer = ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5 && a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK);

                    foreach (var lot in Fact_Pagada_sin_transfer)
                        lst.Add(new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG));

                    //  NC
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.Any(b => b.Invoice.InvoiceRelationAP.Any())))// .FirstOrDefault().Invoice.InvoiceRelationAP.Any()))
                    {
                        foreach (var nc in lot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP)///checar lote 
                        {

                            Data.ERPContext erp_contex = new Data.ERPContext();
                            CFDI_Invoice data = null;
                            data = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);

                            string UM = data.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                            string Lote = data.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Lot.ToString() : "";
                            string WSH = data.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";


                            if (data.Cat_TypeInvoiceId_FK == 3)
                            {



                                var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                        a.Folio == data.Folio &&
                                                                                        a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                        a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                        ).FirstOrDefault();
                                if (_Historical != null)
                                    lst.Add(new MonitoringReportPOEXItemVM(_Historical, data, UM, Lote, WSH, this.UnitCostMNXKG));

                            }
                            else
                                lst.Add(new MonitoringReportPOEXItemVM(data, UM, Lote, WSH, this.UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                        }

                        foreach (var PPInvoice in lot.PickingListItem.PickingList.PPInvoicePIK.Where(a => a.PPInvoice.Complement && a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10))
                            lst.Add(new MonitoringReportPOEXItemVM(PPInvoice, 0, lot.PickingListItem.PickingList.PickingListItem.Sum(s => s.Quantity), CurrentPortalPURL));
                    }
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.Warehouse_LotItem_Children.SelectMany(s => s.PickingListItemLot))// .FirstOrDefault().Invoice.InvoiceRelationAP.Any()))
                    {
                        foreach (var PPInvoice in lot.PickingListItem.PickingList.PPInvoicePIK.Where(a => a.PPInvoice.Complement && a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10))
                        {
                            lst.Add(new MonitoringReportPOEXItemVM(PPInvoice, PPInvoice.PPInvoice.PPInvoicePIK.Sum(s => s.PickingList.PickingListItem.Sum(s2 => s2.Quantity)), lot.Quantity, CurrentPortalPURL));
                        }
                    }
                    ///Tranfencias
                    var LotParent = Helpers.Utilities.GetLotItemParent(ReceptionItem.Warehouse_LotItem);
                    var lotCHild = Helpers.Utilities.GetLotItemChildrens(ReceptionItem.Warehouse_LotItem, null);

                    foreach (var ItemAdjuts in lotCHild.Where(a => a.Adjust.Any()))
                        foreach (var Adjust in ItemAdjuts.Adjust)
                            lst.Add(new MonitoringReportPOEXItemVM(Adjust, this.Lot, UnitCostMNXKG));

                    foreach (var itemLotTransfered in lotCHild.Where(a => a.Warehouse_Lot.Warehouse_LotItem.Any(b => b.Folio < 0)))
                    {

                        ///NC de proveedor(Regreso de material)
                        if (itemLotTransfered.PPInvoice_ReturnItemLot != null)
                        {
                            foreach (var LOt_NCP in itemLotTransfered.PPInvoice_ReturnItemLot)
                                lst.Add(new MonitoringReportPOEXItemVM(LOt_NCP));

                        }

                        //Picking sin factura
                        var PickingWhitOutInvoice = itemLotTransfered.PickingListItemLot.Where(a =>
                                                                                                    a.PickingListItem.Invoiced == null &&
                                                                                                    a.PickingListItem.Accepted &&
                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 130
                                                                                                );
                        foreach (var lot_transfer in PickingWhitOutInvoice)
                        {
                            var ParentPinkingWitoutInvoice = Helpers.Utilities.GetLotItemParent(lot_transfer.Warehouse_LotItem);
                            if (ParentPinkingWitoutInvoice.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 1, UnitCostMNXKG));
                        }

                        // Picking facturado
                        foreach (var lot_transfer in itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3)))
                        {
                            var ParentPinkingWithInvoice = Helpers.Utilities.GetLotItemParent(lot_transfer.Warehouse_LotItem);
                            if (ParentPinkingWithInvoice.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 2, UnitCostMNXKG));
                        }

                        //  pagada parcial
                        foreach (var lot_transfer in itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6))
                        {
                            var ParentPinkingWithInvoicePartialPaid = Helpers.Utilities.GetLotItemParent(lot_transfer.Warehouse_LotItem);
                            if (ParentPinkingWithInvoicePartialPaid.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 4, UnitCostMNXKG));
                        }

                        //  pagada 
                        var InvoicePay = itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5);

                        foreach (var lot_transfer in InvoicePay)
                        {
                            var ParentPinkingWithInvoicePaid = Helpers.Utilities.GetLotItemParent(lot_transfer.Warehouse_LotItem);
                            if (ParentPinkingWithInvoicePaid.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 3, UnitCostMNXKG));
                        }

                        var FactWithNC = itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.Any(b => b.Invoice.InvoiceRelationAP.Any()));
                    }

                    var LotsTransfer = lotCHild.Where(a => a.Warehouse_Lot.Warehouse_LotItem.Any(b => b.Folio < 0) && a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ReceptionItem.PurchaseOrderItem.Cat_ArticleId_FK);

                    foreach (var itemLotTransfered in LotsTransfer)
                    {
                        var FactWithNC = itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.Any(b => b.Invoice.InvoiceRelationAP.Any()));

                        foreach (var Transfer_PickingList_ItemLot in FactWithNC)
                        {
                            ///Notas de credito

                            var NCAplicadas = Transfer_PickingList_ItemLot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP;

                            foreach (var nc in NCAplicadas)
                            {
                                Data.ERPContext erp_contex = new Data.ERPContext();
                                CFDI_Invoice data_NC = null;
                                data_NC = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);
                                if (data_NC.InvoiceStatusId_FK != 9)
                                {
                                    var InvoicewithNC = nc.Invoice_AP.CFDI_InvoiceItem;
                                    string UM = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                                    string Lote = ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
                                    string WSH = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";
                                    //decimal Lot_Qty = ReceptionItem.Warehouse_LotItem.Quantity;

                                    if (data_NC.Cat_TypeInvoiceId_FK == 3)
                                    {

                                        var PickingListLot = erp_contex.PickingListItemLot.Where(a => a.Id == Transfer_PickingList_ItemLot.Id &&
                                                                        a.PickingListItem.SaleItem.Cat_ArticleId_FK == ReceptionItem.PurchaseOrderItem.Cat_ArticleId_FK
                                                                        );

                                        foreach (PickingListItemLot PickingListItemLot in PickingListLot)
                                        {
                                            var parentLocal = Helpers.Utilities.GetLotItemParent(PickingListItemLot.Warehouse_LotItem);
                                            if (parentLocal.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                            {
                                                var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                            a.Folio == data_NC.Folio &&
                                                                                            a.WHS_WarehouseLotItemId_FK == PickingListItemLot.WHS_WarehouseLotItemId_FK &&//. ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                            a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                            ).FirstOrDefault();
                                                if (_Historical != null)
                                                    lst.Add(new MonitoringReportPOEXItemVM(_Historical, data_NC, UM, Lote, WSH, UnitCostMNXKG));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        lst.Add(new MonitoringReportPOEXItemVM(data_NC, UM, Lote, WSH, UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                                    }
                                }
                            }
                        }
                    }
                }

                if (PI.PurchaseOrder.PO_Children.Any())
                {
                    foreach (var PO_Children in PI.PurchaseOrder.PO_Children.Where(a => a.Sys_PurchaseStatusId_FK == 24))
                        lst.Add(new MonitoringReportPOEXItemVM(PO_Children));

                }

                List<MonitoringReportPOEXItemVM> PagosProved = new List<MonitoringReportPOEXItemVM>();

                //FActuras de proveedor
                if (PI.PurchaseOrder.PPInvoiceOC.Any())
                {
                    decimal QuantityTotalPO = PI.PurchaseOrder.PurchaseOrderItem.Sum(a => a.Quantity);
                    decimal QuantityTotalPOKG = PI.PurchaseOrder.PurchaseOrderItem.Sum(a => a.Quantity / a.UnitOfMeasureConversion.Equivalent);

                    foreach (var PPInvoice in PI.PurchaseOrder.PPInvoiceOC.Where(a => a.PPInvoice.Complement && !a.PPInvoice.CreditNote && a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10))
                    {
                        if (!(PPInvoice.PPInvoice.Cat_TypeInvoiceId_FK == 26 && PPInvoice.PPInvoice.INV_PPInvoice.Count() >= 1))
                            lst.Add(new MonitoringReportPOEXItemVM(PPInvoice, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL));

                    }
                    
                    var InvoicePO_prove = PI.PurchaseOrder.PPInvoiceOC.Where(a => !a.PPInvoice.Complement);/// && a.PPInvoice.CN_PPInvoice.Count != 0);
                    if (InvoicePO_prove != null)
                    {
                        foreach (var PPInvoice in InvoicePO_prove)
                        {
                            if (!(PPInvoice.PPInvoice.CreditNote == true && PPInvoice.PPInvoice.CN_PPInvoice.Where(a=> a.PPInvoice.Cat_TypeInvoiceId_FK==26).Count() >= 1))
                                PagosProved.Add(new MonitoringReportPOEXItemVM(PPInvoice, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL));
                        }
                    }
                    var CreditNoteProvider = PI.PurchaseOrder.PPInvoiceOC.Where(a => 
                    a.PPInvoice.CreditNote 
                    && a.PPInvoice.PP_InvoiceStatusID_FK != 9 
                    && a.PPInvoice.PP_InvoiceStatusID_FK != 10
                    && (a.PPInvoice.CN_PPInvoice.Any(an=> an.PPInvoice.Cat_TypeInvoiceId_FK!=26) || a.PPInvoice.CN_PPInvoice.Count==0)
                    );

                    if (CreditNoteProvider != null)
                    {
                        foreach (var CNP in CreditNoteProvider)
                        {
                            if (!(CNP.PPInvoice.CreditNote == true && CNP.PPInvoice.CN_PPInvoice.Where(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 26).Count() >= 1))
                            {
                                if (CNP.PPInvoice.Complement)
                                    lst.Add(new MonitoringReportPOEXItemVM(CNP, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL));
                                else
                                    lst.Add(new MonitoringReportPOEXItemVM(CNP, QuantityTotalPOKG, (PI.Quantity / PI.UnitOfMeasureConversion.Equivalent), CNP.PPInvoice.PPInvoiceOC.Count(), CurrentPortalPURL));
                            } 
                        }
                    }
                }

                if (PI.PurchaseOrder.PPInvoiceWAR.Any())
                {
                    decimal QuantityTotalPO = PI.PurchaseOrder.PurchaseOrderItem.Sum(a => a.Quantity);
                    decimal QuantityTotalPOKG = PI.PurchaseOrder.PurchaseOrderItem.Sum(a => a.Quantity / a.UnitOfMeasureConversion.Equivalent);


                    foreach (var PPInvoice in PI.PurchaseOrder.PPInvoiceWAR.Where(a => a.CaT_ArticleId_FK == PI.Cat_ArticleId_FK && a.PPInvoice.Complement && a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10))
                        if (!lst.Any(a => a.FolioOperation == PPInvoice.PPInvoice.InvoiceFolio && a.TypeOperationOP == 11))
                            lst.Add(new MonitoringReportPOEXItemVM(PPInvoice, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL, PI.Cat_ArticleId_FK));

                    var InvoicePO_prove = PI.PurchaseOrder.PPInvoiceWAR.Where(a => !a.PPInvoice.Complement);
                    if (InvoicePO_prove != null)
                    {
                        foreach (var PPInvoice in InvoicePO_prove)
                            PagosProved.Add(new MonitoringReportPOEXItemVM(PPInvoice, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL, PI.Cat_ArticleId_FK));
                    }
                }

                if (PagosProved != null && PagosProved.Count > 0)
                {
                    var DatePayoutsProvider = PagosProved.Where(a => a.TypeOperationOP == 11 && !a.InvoiceP_Complement).OrderByDescending(a => a.ProviderDatePayout);

                    if (DatePayoutsProvider != null && DatePayoutsProvider.Count() > 0)
                    {
                        this.FechaPagoProveedor = DatePayoutsProvider.Where(a => !a.InvoiceP_Complement).FirstOrDefault().ProviderDatePayout;
                    }
                }

                this.Items = lst;

                //seguro maritimo 
                
                var dataOtherExpenses = lst.Where(a => a.TypeOperationOP == 11);

                if (dataOtherExpenses != null && dataOtherExpenses.Count() > 0)
                {
                    this.SubTotalOtherExpenses = dataOtherExpenses.Sum(a => a.SubTotal_MXN);
                    this.TotalOtherExpenses = dataOtherExpenses.Sum(a => a.TotalMNX);
                }

                this.SubTotal_MarineInsurance = ((-SubtotalMXN + SubTotalOtherExpenses) / 100) * this.MarineInsuranceParameter;
                this.Total_MarineInsurance = ((-TotalMXN + TotalOtherExpenses) / 100) * this.MarineInsuranceParameter;

                ///Seguro de credito
                ///
                List<int> TypeOp_creditInsurance = new List<int>()
            {
                1,2,3,4
            };

                var subtotalSalesForcreditInsurance = lst.Where(a => TypeOp_creditInsurance.Contains(a.TypeOperationOP) && (a.CustomerWithCreditLine && a.LineCreditIsGreaterThan_110k));

                if (subtotalSalesForcreditInsurance == null || subtotalSalesForcreditInsurance.Count() <= 0)
                {
                    this.SubTotal_CreditInsure = 0;
                    this.Total_CreditInsure = 0;
                }
                else
                {
                    this.CreditInsuranse_SalesSubTotal_MXN = subtotalSalesForcreditInsurance.Sum(a => a.SubTotal_MXN);
                    this.CreditInsurance_SalesTotal_MXN = subtotalSalesForcreditInsurance.Sum(a => a.TotalMNX);
                    this.SubTotal_CreditInsure = (-subtotalSalesForcreditInsurance.Sum(a => a.SubTotal_MXN) / 100) * this.CreditInsureParameter;
                    this.Total_CreditInsure = (-subtotalSalesForcreditInsurance.Sum(a => a.TotalMNX) / 100) * this.CreditInsureParameter;
                }

                ////this.SubTotal_CreditInsure = ((-SubtotalMXN + SubTotalOtherExpenses) / 100) * this.CreditInsureParameter;
                ////this.Total_CreditInsure = ((-TotalMXN + TotalOtherExpenses) / 100) * this.CreditInsureParameter;

                //Costo de financiamiento
                var DataFPC = lst.Where(a => a.TypeOperationOP == 3).OrderByDescending(a => a.DatePayout);

                if (DataFPC != null && DataFPC.Count() > 0)
                    FechaPagoCliente = DataFPC.FirstOrDefault().DatePayout;

                if (FechaPagoCliente != null && FechaPagoProveedor != null)
                {
                    if (FechaPagoCliente < this.FechaPagoProveedor)
                    {
                        this.FinancingCost = 0;
                    }
                    else
                    {
                        TimeSpan dias = (FechaPagoProveedor.Value - FechaPagoCliente.Value);
                        this.FinancingCost = this.TotalMXN * (dias.Days * ((this.FinancingCostParameter / 100) / 360));
                    }

                }

                //Covertura cmabiaria se reemplaza por Ajuste Profit Split
                //if (PI.PurchaseOrder.PO_External && PI.PurchaseOrder.Quotation.Cat_CurrencyId_FK != 1)//Cat_CurrencyId_FK=1 => MXN
                //{
                //    if (PI.PurchaseOrder.PurchaseOrderExternal.ExchangeCoverage != null)
                //    {
                //        this.ExchangeCoverage = PI.PurchaseOrder.PurchaseOrderExternal.ExchangeCoverage.ExchangeRate;
                //        this.ValuePOExchangeCoverage = (this.ExchangeRate - this.ExchangeCoverage) * this.Subtotal;
                //    }
                //}
                

                //this.Amount *= -1;
                this.Subtotal *= -1;
                this.TotalIVA *= -1;
                this.Total *= -1;
                this.SubtotalMXN *= -1;
                this.TotalIVA_MXN *= -1;
                this.TotalMXN *= -1;


                List<int> Op_Sales = new List<int>() { 2, 3, 4 };//1
                if (this.Items != null)
                {
                    this.TotalSalesMade = this.Items.Where(a => Op_Sales.Contains(a.TypeOperationOP)).GroupBy(a => a.FolioOperation).Count();
                    this.TotalSalesPaidFull = this.Items.Where(a => a.TypeOperationOP == 3).GroupBy(a => a.FolioOperation).Count();
                    this.NumberPaidSales = this.Items.Where(a => a.TypeOperationOP == 3 || a.TypeOperationOP == 4).GroupBy(a => a.FolioOperation).Count();

                    var sales = this.Items.Where(a => Op_Sales.Contains(a.TypeOperationOP));
                    if (sales != null && sales.Count() > 0)
                        this.FechaUltimaVenta = sales.OrderBy(a => a.DateSale).FirstOrDefault().DateSale;

                    //Facturas pagadas
                    var SalesPaid = this.Items.Where(a => a.TypeOperationOP == 3 && a.DatePayout != null);

                    if (SalesPaid != null && SalesPaid.Count() > 0)
                        this.DateLastPaidSale = SalesPaid.OrderBy(a => a.DatePayout).FirstOrDefault().DatePayout.Value;

                    // total ventas USD
                    var TotalSAleUSD = this.Items.Where(a => a.Currency == "USD");

                    if (TotalSAleUSD != null && TotalSAleUSD.Count() > 0)
                    {
                        decimal TotalMXN = TotalSAleUSD.Sum(a => a.TotalMNX);
                        decimal QuantitySale = TotalSAleUSD.Sum(a => a.Amount);
                        this.TotalInvoice_USD = TotalSAleUSD.Sum(a => a.Total);
                        this.TotalInvoice_USD_Weighted = TotalMXN / (QuantitySale == 0 ? 1 : QuantitySale);
                    }

                    // total ventas EUR
                    var TotalSaleEUR = this.Items.Where(a => a.Currency == "EUR");

                    if (TotalSaleEUR != null && TotalSaleEUR.Count() > 0)
                    {
                        decimal TotalMXN = TotalSaleEUR.Sum(a => a.TotalMNX);
                        decimal QuantitySale = TotalSaleEUR.Sum(a => a.Amount);
                        this.TotalInvoice_USD = TotalSaleEUR.Sum(a => a.Total);
                        this.TotalInvoice_EUR_Weighted = TotalMXN / (QuantitySale == 0 ? 1 : QuantitySale);
                    }


                    // total  NC
                    var TotalSaleMXN = this.Items.Where(a => a.TypeOperationOP == 6 || a.TypeOperationOP == 7);


                    if (TotalSaleMXN != null && TotalSaleMXN.Count() > 0)
                        this.Total_NC_MXN = TotalSaleMXN.Sum(a => a.TotalMNX);


                    //promedio de dias de pago

                    if (SalesPaid != null && SalesPaid.Count() > 0)
                        this.AveragePayDays = (SalesPaid.Sum(a => a.DaysBetweenInvoiceAndPayment) / (SalesPaid.Count() == 0 ? 1 : SalesPaid.Count()));



                    //Ajuste en KG
                    var AdjustmentInventory = this.Items.Where(a => a.TypeOperationOP == 9);
                    if (AdjustmentInventory != null && AdjustmentInventory.Count() > 0)
                        this.Total_AdjustmentInventory = AdjustmentInventory.Sum(a => a.Amount);




                }

                List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };
                
                this.IsReadyToClose = true;
                // foreach (var PoItem in this.LegderItems.AsParallel())

                this.ThisContractIsClosed = (PI.PurchaseOrder.PO_External && PI.PurchaseOrder.PurchaseOrderExternal.SummaryClosedContracts.Any());

                var Cfdis = this.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP));

                //var CfdisP = this.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP==12 || a.TypeOperationOP==13);
                var CfdisP = this.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 13 || a.TypeOperationOP == 9);

                var cfdiAdvance = this.Items.Where(a => a.TypeOperationOP == 13).Sum(a => a.TotalMNX);

                this.RemainingInventory = this.AmountWarehouse + this.Items.Sum(a => a.Amount_Warehouse);
                this.PendingReceivable = Cfdis.Sum(a => a.Charged);

                bool IsWarehouse0 = (this.AmountWarehouse == 0);

                this.AmountWarehouse = (this.AmountWarehouse == 0 ? 1 : this.AmountWarehouse);

                this.QuantitySold = this.AmountWarehouse - (this.AmountWarehouse + this.Items.Where(w => w.TypeOperationOP != 14).Sum(a => a.Amount_Warehouse));

                this.AmountWarehouse = (IsWarehouse0 ? 0 : this.AmountWarehouse);

                int? statusPoExternal = null;//105;
                if (PI.PurchaseOrder.PurchaseOrderExternal == null && PI.PurchaseOrder.PO_External)
                {
                    ERPContext _Context = new ERPContext();
                    statusPoExternal = _Context.PurchaseOrderExternal.Where(a => a.Id == PI.PurchaseOrder.PurchaseOrderExternalId_FK).FirstOrDefault().Sys_StatusId_FK;
                }

                if (PI.PurchaseOrder.PO_External)
                {
                    switch (statusPoExternal)
                    {
                        case 100:
                        case 103:
                        case 104:
                        case 105:
                            if (PI.PurchaseOrder == null || PI.PurchaseOrder.PurchaseOrderExternal == null)
                            {
                                this.StatusLedger = 105;
                            }
                            else
                                this.StatusLedger = PI.PurchaseOrder.PurchaseOrderExternal.Sys_StatusId_FK.Value;
                            break;
                        default:
                            if (ThisContractIsClosed)//cerrado
                                this.StatusLedger = 105;
                            else
                            if (RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && cfdiAdvance == 0 && this.FechaPagoProveedor != null && (this.FechaUltimaVenta.AddMonths(1) < DateTime.Now && !PI.PurchaseOrder.PurchaseOrderExternal.IsAuthorizedToClose))
                                this.StatusLedger = 102;
                            else if (RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && !PI.PurchaseOrder.PurchaseOrderExternal.IsAuthorizedToClose)
                                this.StatusLedger = 101;
                            else if (PI.PurchaseOrder.PurchaseOrderExternal.IsAuthorizedToClose)
                                this.StatusLedger = 103;
                            else
                                this.StatusLedger = 100;
                            break;
                    }
                    
                }
                this.TotalSalesMXN = Cfdis.Sum(a => a.TotalMNX);
                this.ValuePOExchangeCoverage = (-this.TotalSalesMXN.Value * this.ExchangeCoverageParameter) / 100;

                if (this.StatusLedger >= 102)
                {
                    this.Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (this.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) + this.FinancingCost + this.Total_MarineInsurance + this.ValuePOExchangeCoverage + this.Total_CreditInsure+this.DistributionCost);
                }
                else
                {
                    this.Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (this.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN));
                }
                
                this.ProfitPertsentage = (Profit / (this.TotalSalesMXN.Value == 0 ? 1 : this.TotalSalesMXN.Value));

                this.ProfitKG = (Profit / (this.AmountWarehouse==0?1: this.AmountWarehouse));

                ////
                
                
            }
            catch (Exception e)
            {


            }
        }


        public LegderItem(Model.PurchaseOrderItem PI,
            decimal UM_ConversionVal,
            decimal ExchangeRate,
            string CurrentPortalPURL, 
            ConfigurationLedgerLMXVM ConfigLedger)
        {

            try
            {
                this.MarineInsuranceParameter = (PI.PurchaseOrder.Company.CompanySystemAlteration.MarineInsurance ? PI.PurchaseOrder.Company.CompanySystemAlteration.Percentage_MarineInsurance.Value : 0.0917m);
                this.FinancingCostParameter = (PI.PurchaseOrder.Company.CompanySystemAlteration.CostFinancing ? PI.PurchaseOrder.Company.CompanySystemAlteration.Percentage_CostFinancing.Value : 5m);
                if (PI.PurchaseOrder.Company.CompanySystemAlteration.CreditInsurance)
                    this.CreditInsureParameter = (PI.PurchaseOrder.Company.CompanySystemAlteration.CreditInsurance ? PI.PurchaseOrder.Company.CompanySystemAlteration.Percentage_CreditInsurance.Value : 0.28m);
                else
                    this.CreditInsureParameter = 0;

                this.ExchangeCoverageParameter = (PI.PurchaseOrder.Company.CompanySystemAlteration.ProfitSplitAdjustment ? PI.PurchaseOrder.Company.CompanySystemAlteration.Persentage_ProfitSplitAdjustment.Value : 1.15m);
                //this.FinancingCostParameter =PI.PurchaseOrder.Company.CompanySystemAlteration. 5m;



                this.ExchangeRate = ExchangeRate;// PI.PurchaseOrder.ExchangeRate;
                this.UnitMeasurement_Id = PI.UnitOfMeasureConversionId_FK.Value;
                this.UM = PI.UnitOfMeasureConversion == null ? PI.Article.UnitOfMeasure.Code : PI.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
                this.ArticleId = PI.Cat_ArticleId_FK.Value;
                this.Article = string.Format("{0} | {1} | {2}", PI.Article.Code, (PI.PurchaseOrder.ArticleService == false ? PI.DescriptionService : PI.Article.Name), PI.Article.UnitOfMeasure.Code);
                this.Brand = PI.Article.Cat_Brand?.Name;
                this.Group = PI.Article.SubGroup?.Group?.Name;
                this.BuyerInitials = PI.Buyers?.Name;

                List<MonitoringReportPOEXItemVM> lst = new List<MonitoringReportPOEXItemVM>();

                this.Amount = PI.Quantity;
                this.AmountKG = PI.Quantity * UM_ConversionVal;
                this.Subtotal = PI.SubTotal;
                this.TotalIVA = PI.PurchaseOrder.IVA > 0 ? (PI.SubTotal + ((PI.SubTotal * PI.PurchaseOrder.IVA) / 100)) : 0;
                this.Total = this.Subtotal + this.TotalIVA;
                this.SubtotalMXN = this.ExchangeRate * PI.SubTotal;
                this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;
                this.TotalMXN = this.SubtotalMXN + this.TotalIVA_MXN;
                this.UM_Warehouse = PI.Article.UnitOfMeasure.Code;
                this.UnitValue = PI.UnitCost;

                if (PI.ReceptionItem.Where(a => !a.Reception.Cancel).Any())
                    this.ExchangeRate = PI.ReceptionItem.Where(a => !a.Reception.Cancel).FirstOrDefault().Reception.ExchangeRate;

                this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate) / (UM_ConversionVal == 0 ? 1 : UM_ConversionVal);

                foreach (var ReceptionItem in PI.ReceptionItem.Where(a => !a.Reception.Cancel))
                {
                    this.ExchangeRate = ReceptionItem.Reception.ExchangeRate;

                    this.AmountWarehouse += ReceptionItem.ReceivedInCurrentUnitOfMeasure == null ? 0 : ReceptionItem.ReceivedInCurrentUnitOfMeasure.Value;
                    this.Lot += ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot + " ";
                    this.Comments += string.Format("{0}, ", ReceptionItem.Observations);

                    #region Conversion de materiales
                    if (ReceptionItem.Warehouse_LotItem.Warehouse_LotItem_Children.Any())
                        foreach (var R in ReceptionItem.Warehouse_LotItem.Warehouse_LotItem_Children)
                        {
                            if (R.TransformationMaterialItemLot.Any())
                            {
                                foreach (var AdjustLot in R.TransformationMaterialItemLot.Where(w => w.TransformationMaterialItem.ItIsMaterialRaw == true))
                                {
                                    lst.Add(new MonitoringReportPOEXItemVM(AdjustLot));
                                }
                                foreach (var TM in R.TransformationMaterialItemLot.Where(w => w.TransformationMaterialItem.ItIsMaterialRaw == true))
                                {
                                    decimal QtyCMP = 0;
                                    QtyCMP = TM.Quantity;
                                    var LOT_LISTCMP = TM.TransformationMaterialItem.TransformationMaterial.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == false).SelectMany(s => s.TransformationMaterialItemLot).ToList();
                                    foreach (var AdjustLot in LOT_LISTCMP)
                                    {

                                        //Picking sin factura
                                        foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a =>
                                                                                                                a.PickingListItem.Invoiced == null &&
                                                                                                                a.PickingListItem.Accepted &&
                                                                                                                a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                                a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                                a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                                                                                                ))
                                            lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG));


                                        // Picking facturado
                                        foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                                            && a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                        {
                                            var F = new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG);
                                            if (!lst.Any(a => a.Lote == F.Lote))
                                                lst.Add(F);


                                            foreach (var nc in lot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP)
                                            {
                                                Data.ERPContext erp_contex = new Data.ERPContext();
                                                CFDI_Invoice data_NC = null;
                                                data_NC = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);

                                                var InvoicewithNC = nc.Invoice_AP.CFDI_InvoiceItem;
                                                string UM = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                                                string Lote = ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
                                                string WSH = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";
                                                //decimal Lot_Qty = ReceptionItem.Warehouse_LotItem.Quantity;

                                                if (data_NC.Cat_TypeInvoiceId_FK == 3)
                                                {
                                                    var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                                a.Folio == data_NC.Folio &&
                                                                                                a.WHS_WarehouseLotItemId_FK == lot.WHS_WarehouseLotItemId_FK &&//. ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                                a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                                ).FirstOrDefault();
                                                    if (_Historical != null)
                                                        lst.Add(new MonitoringReportPOEXItemVM(_Historical, data_NC, UM, Lote, WSH, UnitCostMNXKG));

                                                }
                                                else
                                                {
                                                    lst.Add(new MonitoringReportPOEXItemVM(data_NC, UM, Lote, WSH, UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                                                }
                                            }
                                        }

                                        //  pagada Parcial
                                        foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                        {

                                            var F = new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG);
                                            if (!lst.Any(a => a.Lote == F.Lote))
                                                lst.Add(F);
                                        }

                                        //  pagada
                                        var Fact_Pagada_sin_transferCMP = AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true
                                        && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5
                                        && (a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                        || a.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                        ));
                                        foreach (var lot in Fact_Pagada_sin_transferCMP)
                                        {
                                            if (lot.PickingListItem.PickingListItemLot.Count() == 1)
                                            {
                                                var F = new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG);
                                                if (!lst.Any(a => a.Lote == F.Lote))
                                                    lst.Add(F);
                                            }
                                            else
                                            {
                                                foreach (var lotL in lot.PickingListItem.PickingListItemLot.Where(w => w.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                                || w.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                                {
                                                    var F = new MonitoringReportPOEXItemVM(lotL, 3, UnitCostMNXKG);
                                                    if (!lst.Any(a => a.FolioOperation == F.FolioOperation && a.Amount == F.Amount))
                                                        lst.Add(F);
                                                }
                                            }
                                        }


                                        foreach (var AdjustLotC in AdjustLot.Warehouse_LotItem.Warehouse_LotItem_Children)
                                        {
                                            //Picking sin factura
                                            foreach (var lot in AdjustLotC.PickingListItemLot.Where(a =>
                                                                                                                    a.PickingListItem.Invoiced == null &&
                                                                                                                    a.PickingListItem.Accepted &&
                                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                                    a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id
                                                                                                                    ))
                                                lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG));


                                            // Picking facturado
                                            foreach (var lot in AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                                                && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id))
                                            {
                                                var F = new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG);
                                                if (!lst.Any(a => a.Lote == F.Lote && a.FolioOperation == F.FolioOperation))
                                                    lst.Add(F);

                                                foreach (var nc in lot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP)
                                                {
                                                    Data.ERPContext erp_contex = new Data.ERPContext();
                                                    CFDI_Invoice data_NC = null;
                                                    data_NC = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);

                                                    var InvoicewithNC = nc.Invoice_AP.CFDI_InvoiceItem;
                                                    string UM = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                                                    string Lote = ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
                                                    string WSH = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";
                                                    //decimal Lot_Qty = ReceptionItem.Warehouse_LotItem.Quantity;

                                                    if (data_NC.Cat_TypeInvoiceId_FK == 3)
                                                    {
                                                        var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                                    a.Folio == data_NC.Folio &&
                                                                                                    a.WHS_WarehouseLotItemId_FK == lot.WHS_WarehouseLotItemId_FK &&//. ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                                    a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                                    ).FirstOrDefault();
                                                        if (_Historical != null)
                                                            lst.Add(new MonitoringReportPOEXItemVM(_Historical, data_NC, UM, Lote, WSH, UnitCostMNXKG));

                                                    }
                                                    else
                                                    {
                                                        lst.Add(new MonitoringReportPOEXItemVM(data_NC, UM, Lote, WSH, UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                                                    }
                                                }
                                            }

                                            //  pagada Parcial
                                            foreach (var lot in AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id))
                                            {

                                                var F = new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG);
                                                if (!lst.Any(a => a.Lote == F.Lote))
                                                    lst.Add(F);
                                            }

                                            //  pagada
                                            var Fact_Pagada_sin_transferCMPC = AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5 && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id);
                                            foreach (var lot in Fact_Pagada_sin_transferCMPC)
                                            {

                                                var F = new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG);
                                                if (!lst.Any(a => a.Lote == F.Lote))
                                                    lst.Add(F);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    else
                    {
                        var R = ReceptionItem.Warehouse_LotItem;
                        if (R.TransformationMaterialItemLot.Any())
                        {
                            foreach (var AdjustLot in R.TransformationMaterialItemLot.Where(w => w.TransformationMaterialItem.ItIsMaterialRaw == true))
                            {
                                lst.Add(new MonitoringReportPOEXItemVM(AdjustLot));
                            }
                            foreach (var TM in R.TransformationMaterialItemLot.Where(w => w.TransformationMaterialItem.ItIsMaterialRaw == true))
                            {
                                decimal QtyCMP = 0;
                                QtyCMP = TM.Quantity;


                                foreach (var AdjustLot in TM.TransformationMaterialItem.TransformationMaterial
                                    .TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == false)
                                    .SelectMany(s => s.TransformationMaterialItemLot))
                                {

                                    //Picking sin factura
                                    foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a =>
                                                                                                            a.PickingListItem.Invoiced == null &&
                                                                                                            a.PickingListItem.Accepted &&
                                                                                                            a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                            a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                            a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                                                                                            ))
                                        lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG));


                                    // Picking facturado
                                    foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                                        && a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                    {
                                        if (QtyCMP != 0)
                                        {
                                            lot.Quantity = QtyCMP;
                                        }
                                        var F = new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG);
                                        if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                            lst.Add(F);

                                        foreach (var nc in lot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP)
                                        {
                                            Data.ERPContext erp_contex = new Data.ERPContext();
                                            CFDI_Invoice data_NC = null;
                                            data_NC = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);

                                            var InvoicewithNC = nc.Invoice_AP.CFDI_InvoiceItem;
                                            string UM = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                                            string Lote = ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
                                            string WSH = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";
                                            //decimal Lot_Qty = ReceptionItem.Warehouse_LotItem.Quantity;

                                            if (data_NC.Cat_TypeInvoiceId_FK == 3)
                                            {
                                                var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                            a.Folio == data_NC.Folio &&
                                                                                            a.WHS_WarehouseLotItemId_FK == lot.WHS_WarehouseLotItemId_FK &&//. ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                            a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                            ).FirstOrDefault();
                                                if (_Historical != null)
                                                    lst.Add(new MonitoringReportPOEXItemVM(_Historical, data_NC, UM, Lote, WSH, UnitCostMNXKG));

                                            }
                                            else
                                            {
                                                lst.Add(new MonitoringReportPOEXItemVM(data_NC, UM, Lote, WSH, UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                                            }
                                        }
                                    }

                                    //  pagada Parcial
                                    foreach (var lot in AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                    {
                                        if (QtyCMP != 0)
                                        {
                                            lot.Quantity = QtyCMP;
                                        }
                                        var F = new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG);
                                        if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                            lst.Add(F);
                                    }

                                    //  pagada
                                    var Fact_Pagada_sin_transferCMP = AdjustLot.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true
                                    && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5
                                    && (a.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                    || a.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                    ));
                                    foreach (var lot in Fact_Pagada_sin_transferCMP)
                                    {
                                        if (lot.PickingListItem.PickingListItemLot.Count() == 1)
                                        {
                                            if (QtyCMP != 0)
                                            {
                                                lot.Quantity = QtyCMP;
                                            }
                                            var F = new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG);
                                            if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                                lst.Add(F);
                                        }
                                        else
                                        {
                                            foreach (var lotL in lot.PickingListItem.PickingListItemLot.Where(w => w.WHS_WarehouseLotItemId_FK == AdjustLot.WHS_WarehouseLotItemId_FK
                                            || w.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == AdjustLot.WHS_WarehouseLotItemId_FK))
                                            {
                                                if (QtyCMP != 0)
                                                {
                                                    lot.Quantity = QtyCMP;
                                                }
                                                var F = new MonitoringReportPOEXItemVM(lotL, 3, UnitCostMNXKG);
                                                if (!lst.Any(a => a.FolioOperation == F.FolioOperation && a.Amount == F.Amount))
                                                    lst.Add(F);
                                            }
                                        }
                                    }


                                    foreach (var AdjustLotC in AdjustLot.Warehouse_LotItem.Warehouse_LotItem_Children)
                                    {
                                        //Picking sin factura
                                        foreach (var lot in AdjustLotC.PickingListItemLot.Where(a =>
                                                                                                                a.PickingListItem.Invoiced == null &&
                                                                                                                a.PickingListItem.Accepted &&
                                                                                                                a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                                a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                                a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id
                                                                                                                ))
                                            lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG));


                                        // Picking facturado
                                        foreach (var lot in AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                                            && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id))
                                        {
                                            var F = new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG);
                                            if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                                lst.Add(F);
                                        }

                                        //  pagada Parcial
                                        foreach (var lot in AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id))
                                        {

                                            var F = new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG);
                                            if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                                lst.Add(F);
                                        }

                                        //  pagada
                                        var Fact_Pagada_sin_transferCMPC = AdjustLotC.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5 && a.WHS_WarehouseLotItemId_FK == AdjustLotC.Id);
                                        foreach (var lot in Fact_Pagada_sin_transferCMPC)
                                        {

                                            var F = new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG);
                                            if (!lst.Any(a => a.FolioOperation == F.FolioOperation))
                                                lst.Add(F);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion

                    ///NC de proveedor(Regreso de material)
                    if (ReceptionItem.Warehouse_LotItem.PPInvoice_ReturnItemLot != null)
                    {
                        foreach (var LOt_NCP in ReceptionItem.Warehouse_LotItem.PPInvoice_ReturnItemLot)
                            lst.Add(new MonitoringReportPOEXItemVM(LOt_NCP));

                    }

                    //Picking sin factura
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a =>
                                                                                                    a.PickingListItem.Invoiced == null &&
                                                                                                    a.PickingListItem.Accepted &&
                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 130 &&
                                                                                                    a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK
                                                                                                    ))
                        lst.Add(new MonitoringReportPOEXItemVM(lot, 1, UnitCostMNXKG, ConfigLedger));


                    // Picking facturado
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a =>
                                                                                                        a.PickingListItem.Invoiced == true &&
                                                                                                        (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault() != null && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3))
                                                                                                        &&
                                                                                                        a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK
                                                                                                        ))
                        lst.Add(new MonitoringReportPOEXItemVM(lot, 2, UnitCostMNXKG, ConfigLedger));

                    //  pagada Parcial
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6 && a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK))
                        lst.Add(new MonitoringReportPOEXItemVM(lot, 4, UnitCostMNXKG, ConfigLedger));

                    //  pagada
                    var Fact_Pagada_sin_transfer = ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5 && a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK);

                    foreach (var lot in Fact_Pagada_sin_transfer)
                        lst.Add(new MonitoringReportPOEXItemVM(lot, 3, UnitCostMNXKG, ConfigLedger));

                    //  NC
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.Any(b => b.Invoice.InvoiceRelationAP.Any())))// .FirstOrDefault().Invoice.InvoiceRelationAP.Any()))
                    {
                        foreach (var nc in lot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP)///checar lote 
                        {

                            Data.ERPContext erp_contex = new Data.ERPContext();
                            CFDI_Invoice data = null;
                            data = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);

                            string UM = data.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                            string Lote = data.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Lot.ToString() : "";
                            string WSH = data.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";


                            if (data.Cat_TypeInvoiceId_FK == 3)
                            {



                                var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                        a.Folio == data.Folio &&
                                                                                        a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                        a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                        ).FirstOrDefault();
                                if (_Historical != null)
                                    lst.Add(new MonitoringReportPOEXItemVM(_Historical, data, UM, Lote, WSH, this.UnitCostMNXKG));

                            }
                            else
                                lst.Add(new MonitoringReportPOEXItemVM(data, UM, Lote, WSH, this.UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                        }

                        foreach (var PPInvoice in lot.PickingListItem.PickingList.PPInvoicePIK.Where(a => a.PPInvoice.Complement && a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10))
                            lst.Add(new MonitoringReportPOEXItemVM(PPInvoice, 0, lot.PickingListItem.PickingList.PickingListItem.Sum(s => s.Quantity), CurrentPortalPURL));
                    }
                    foreach (var lot in ReceptionItem.Warehouse_LotItem.Warehouse_LotItem_Children.SelectMany(s => s.PickingListItemLot))// .FirstOrDefault().Invoice.InvoiceRelationAP.Any()))
                    {
                        foreach (var PPInvoice in lot.PickingListItem.PickingList.PPInvoicePIK.Where(a => a.PPInvoice.Complement && a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10))
                        {
                            lst.Add(new MonitoringReportPOEXItemVM(PPInvoice, PPInvoice.PPInvoice.PPInvoicePIK.Sum(s => s.PickingList.PickingListItem.Sum(s2 => s2.Quantity)), lot.Quantity, CurrentPortalPURL));
                        }
                    }
                    ///Tranfencias
                    var LotParent = Helpers.Utilities.GetLotItemParent(ReceptionItem.Warehouse_LotItem);
                    var lotCHild = Helpers.Utilities.GetLotItemChildrens(ReceptionItem.Warehouse_LotItem, null);

                    foreach (var ItemAdjuts in lotCHild.Where(a => a.Adjust.Any()))
                        foreach (var Adjust in ItemAdjuts.Adjust)
                            lst.Add(new MonitoringReportPOEXItemVM(Adjust, this.Lot, UnitCostMNXKG));

                    foreach (var itemLotTransfered in lotCHild.Where(a => a.Warehouse_Lot.Warehouse_LotItem.Any(b => b.Folio < 0)))
                    {

                        ///NC de proveedor(Regreso de material)
                        if (itemLotTransfered.PPInvoice_ReturnItemLot != null)
                        {
                            foreach (var LOt_NCP in itemLotTransfered.PPInvoice_ReturnItemLot)
                                lst.Add(new MonitoringReportPOEXItemVM(LOt_NCP));

                        }

                        //Picking sin factura
                        var PickingWhitOutInvoice = itemLotTransfered.PickingListItemLot.Where(a =>
                                                                                                    a.PickingListItem.Invoiced == null &&
                                                                                                    a.PickingListItem.Accepted &&
                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 120 &&
                                                                                                    a.PickingListItem.PickingList.SA_StatusId_FK != 130
                                                                                                );
                        foreach (var lot_transfer in PickingWhitOutInvoice)
                        {
                            var ParentPinkingWitoutInvoice = Helpers.Utilities.GetLotItemParent(lot_transfer.Warehouse_LotItem);
                            if (ParentPinkingWitoutInvoice.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 1, UnitCostMNXKG, ConfigLedger));
                        }

                        // Picking facturado
                        foreach (var lot_transfer in itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3)))
                        {
                            var ParentPinkingWithInvoice = Helpers.Utilities.GetLotItemParent(lot_transfer.Warehouse_LotItem);
                            if (ParentPinkingWithInvoice.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 2, UnitCostMNXKG, ConfigLedger));
                        }

                        //  pagada parcial
                        foreach (var lot_transfer in itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6))
                        {
                            var ParentPinkingWithInvoicePartialPaid = Helpers.Utilities.GetLotItemParent(lot_transfer.Warehouse_LotItem);
                            if (ParentPinkingWithInvoicePartialPaid.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 4, UnitCostMNXKG, ConfigLedger));
                        }

                        //  pagada 
                        var InvoicePay = itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5);

                        foreach (var lot_transfer in InvoicePay)
                        {
                            var ParentPinkingWithInvoicePaid = Helpers.Utilities.GetLotItemParent(lot_transfer.Warehouse_LotItem);
                            if (ParentPinkingWithInvoicePaid.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 3, UnitCostMNXKG, ConfigLedger));
                        }

                        var FactWithNC = itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.Any(b => b.Invoice.InvoiceRelationAP.Any()));
                    }

                    var LotsTransfer = lotCHild.Where(a => a.Warehouse_Lot.Warehouse_LotItem.Any(b => b.Folio < 0) && a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ReceptionItem.PurchaseOrderItem.Cat_ArticleId_FK);

                    foreach (var itemLotTransfered in LotsTransfer)
                    {
                        var FactWithNC = itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.Any(b => b.Invoice.InvoiceRelationAP.Any()));

                        foreach (var Transfer_PickingList_ItemLot in FactWithNC)
                        {
                            ///Notas de credito

                            var NCAplicadas = Transfer_PickingList_ItemLot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP;

                            foreach (var nc in NCAplicadas)
                            {
                                Data.ERPContext erp_contex = new Data.ERPContext();
                                CFDI_Invoice data_NC = null;
                                data_NC = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);
                                if (data_NC.InvoiceStatusId_FK != 9)
                                {
                                    var InvoicewithNC = nc.Invoice_AP.CFDI_InvoiceItem;
                                    string UM = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                                    string Lote = ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
                                    string WSH = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";
                                    //decimal Lot_Qty = ReceptionItem.Warehouse_LotItem.Quantity;

                                    if (data_NC.Cat_TypeInvoiceId_FK == 3)
                                    {

                                        var PickingListLot = erp_contex.PickingListItemLot.Where(a => a.Id == Transfer_PickingList_ItemLot.Id &&
                                                                        a.PickingListItem.SaleItem.Cat_ArticleId_FK == ReceptionItem.PurchaseOrderItem.Cat_ArticleId_FK
                                                                        );

                                        foreach (PickingListItemLot PickingListItemLot in PickingListLot)
                                        {
                                            var parentLocal = Helpers.Utilities.GetLotItemParent(PickingListItemLot.Warehouse_LotItem);
                                            if (parentLocal.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                                            {
                                                var _Historical = erp_contex.Warehouse_Historical.Where(a =>
                                                                                            a.Folio == data_NC.Folio &&
                                                                                            a.WHS_WarehouseLotItemId_FK == PickingListItemLot.WHS_WarehouseLotItemId_FK &&//. ReceptionItem.WHS_WarehouseLotItemId_FK &&
                                                                                            a.Sys_HistoricalTypeMovementId_FK == 11
                                                                                            ).FirstOrDefault();
                                                if (_Historical != null)
                                                    lst.Add(new MonitoringReportPOEXItemVM(_Historical, data_NC, UM, Lote, WSH, UnitCostMNXKG));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        lst.Add(new MonitoringReportPOEXItemVM(data_NC, UM, Lote, WSH, UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
                                    }
                                }
                            }
                        }
                    }
                }

                if (PI.PurchaseOrder.PO_Children.Any())
                {
                    foreach (var PO_Children in PI.PurchaseOrder.PO_Children.Where(a => a.Sys_PurchaseStatusId_FK == 24))
                        lst.Add(new MonitoringReportPOEXItemVM(PO_Children));

                }

                List<MonitoringReportPOEXItemVM> PagosProved = new List<MonitoringReportPOEXItemVM>();

                //FActuras de proveedor
                if (PI.PurchaseOrder.PPInvoiceOC.Any())
                {
                    decimal QuantityTotalPO = PI.PurchaseOrder.PurchaseOrderItem.Sum(a => a.Quantity);
                    decimal QuantityTotalPOKG = PI.PurchaseOrder.PurchaseOrderItem.Sum(a => a.Quantity / a.UnitOfMeasureConversion.Equivalent);

                    foreach (var PPInvoice in PI.PurchaseOrder.PPInvoiceOC.Where(a => a.PPInvoice.Complement && !a.PPInvoice.CreditNote && a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10))
                    {
                        if (!(PPInvoice.PPInvoice.Cat_TypeInvoiceId_FK == 26 && PPInvoice.PPInvoice.INV_PPInvoice.Count() >= 1))
                            lst.Add(new MonitoringReportPOEXItemVM(PPInvoice, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL));

                    }

                    var InvoicePO_prove = PI.PurchaseOrder.PPInvoiceOC.Where(a => !a.PPInvoice.Complement);/// && a.PPInvoice.CN_PPInvoice.Count != 0);
                    if (InvoicePO_prove != null)
                    {
                        foreach (var PPInvoice in InvoicePO_prove)
                        {
                            if (!(PPInvoice.PPInvoice.CreditNote == true && PPInvoice.PPInvoice.CN_PPInvoice.Where(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 26).Count() >= 1))
                                PagosProved.Add(new MonitoringReportPOEXItemVM(PPInvoice, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL));
                        }
                    }
                    var CreditNoteProvider = PI.PurchaseOrder.PPInvoiceOC.Where(a =>
                    a.PPInvoice.CreditNote
                    && a.PPInvoice.PP_InvoiceStatusID_FK != 9
                    && a.PPInvoice.PP_InvoiceStatusID_FK != 10
                    && (a.PPInvoice.CN_PPInvoice.Any(an => an.PPInvoice.Cat_TypeInvoiceId_FK != 26) || a.PPInvoice.CN_PPInvoice.Count == 0)
                    );

                    if (CreditNoteProvider != null)
                    {
                        foreach (var CNP in CreditNoteProvider)
                        {
                            if (!(CNP.PPInvoice.CreditNote == true && CNP.PPInvoice.CN_PPInvoice.Where(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 26).Count() >= 1))
                            {
                                if (CNP.PPInvoice.Complement)
                                    lst.Add(new MonitoringReportPOEXItemVM(CNP, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL));
                                else
                                    lst.Add(new MonitoringReportPOEXItemVM(CNP, QuantityTotalPOKG, (PI.Quantity / PI.UnitOfMeasureConversion.Equivalent), CNP.PPInvoice.PPInvoiceOC.Count(), CurrentPortalPURL));
                            }
                        }
                    }
                }

                if (PI.PurchaseOrder.PPInvoiceWAR.Any())
                {
                    decimal QuantityTotalPO = PI.PurchaseOrder.PurchaseOrderItem.Sum(a => a.Quantity);
                    decimal QuantityTotalPOKG = PI.PurchaseOrder.PurchaseOrderItem.Sum(a => a.Quantity / a.UnitOfMeasureConversion.Equivalent);


                    foreach (var PPInvoice in PI.PurchaseOrder.PPInvoiceWAR.Where(a => a.CaT_ArticleId_FK == PI.Cat_ArticleId_FK && a.PPInvoice.Complement && a.PPInvoice.PP_InvoiceStatusID_FK != 9 && a.PPInvoice.PP_InvoiceStatusID_FK != 10))
                        if (!lst.Any(a => a.FolioOperation == PPInvoice.PPInvoice.InvoiceFolio && a.TypeOperationOP == 11))
                            lst.Add(new MonitoringReportPOEXItemVM(PPInvoice, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL, PI.Cat_ArticleId_FK));

                    var InvoicePO_prove = PI.PurchaseOrder.PPInvoiceWAR.Where(a => !a.PPInvoice.Complement);
                    if (InvoicePO_prove != null)
                    {
                        foreach (var PPInvoice in InvoicePO_prove)
                            PagosProved.Add(new MonitoringReportPOEXItemVM(PPInvoice, QuantityTotalPOKG, PI.Quantity / PI.UnitOfMeasureConversion.Equivalent, CurrentPortalPURL, PI.Cat_ArticleId_FK));
                    }
                }

                if (PagosProved != null && PagosProved.Count > 0)
                {
                    var DatePayoutsProvider = PagosProved.Where(a => a.TypeOperationOP == 11 && !a.InvoiceP_Complement).OrderByDescending(a => a.ProviderDatePayout);

                    if (DatePayoutsProvider != null && DatePayoutsProvider.Count() > 0)
                    {
                        this.FechaPagoProveedor = DatePayoutsProvider.Where(a => !a.InvoiceP_Complement).FirstOrDefault().ProviderDatePayout;
                    }
                }

                this.Items = lst;

                ///-------------------------------------------------
                //seguro maritimo 
                ///-------------------------------------------------
                var dataOtherExpenses = lst.Where(a => a.TypeOperationOP == 11);

                if (dataOtherExpenses != null && dataOtherExpenses.Count() > 0)
                {
                    this.SubTotalOtherExpenses = dataOtherExpenses.Sum(a => a.SubTotal_MXN);
                    this.TotalOtherExpenses = dataOtherExpenses.Sum(a => a.TotalMNX);
                }

                this.SubTotal_MarineInsurance = ((-SubtotalMXN + SubTotalOtherExpenses) / 100) * this.MarineInsuranceParameter;
                this.Total_MarineInsurance = ((-TotalMXN + TotalOtherExpenses) / 100) * this.MarineInsuranceParameter;

                ///-------------------------------------------------
                ///Seguro de credito
                ///-------------------------------------------------
                List<int> TypeOp_creditInsurance = new List<int>()
            {
                1,2,3,4
            };

                var subtotalSalesForcreditInsurance = lst.Where(a => TypeOp_creditInsurance.Contains(a.TypeOperationOP) && (a.CustomerWithCreditLine && a.LineCreditIsGreaterThan_110k));

                if (subtotalSalesForcreditInsurance == null || subtotalSalesForcreditInsurance.Count() <= 0)
                {
                    this.SubTotal_CreditInsure = 0;
                    this.Total_CreditInsure = 0;
                }
                else
                {
                    this.CreditInsuranse_SalesSubTotal_MXN = subtotalSalesForcreditInsurance.Sum(a => a.SubTotal_MXN);
                    this.CreditInsurance_SalesTotal_MXN = subtotalSalesForcreditInsurance.Sum(a => a.TotalMNX);
                    this.SubTotal_CreditInsure = (-subtotalSalesForcreditInsurance.Sum(a => a.SubTotal_MXN) / 100) * this.CreditInsureParameter;
                    this.Total_CreditInsure = (-subtotalSalesForcreditInsurance.Sum(a => a.TotalMNX) / 100) * this.CreditInsureParameter;
                }

                ////this.SubTotal_CreditInsure = ((-SubtotalMXN + SubTotalOtherExpenses) / 100) * this.CreditInsureParameter;
                ////this.Total_CreditInsure = ((-TotalMXN + TotalOtherExpenses) / 100) * this.CreditInsureParameter;

                ///-------------------------------------------------
                //Costo de financiamiento
                ///-------------------------------------------------
                this.EnableFinanceCost = ConfigLedger.EnableFinanceCost;
                if (ConfigLedger.EnableFinanceCost == true)
                {
                    this.FinanceCostIn = ConfigLedger.FinanceCostIn;
                    this.FinanceCostOut = ConfigLedger.FinanceCostOut;

                    var SalesPayout = lst.Where(a => a.TypeOperationOP == 3 && a.DatePayout!=null);

                    foreach(var item in SalesPayout)
                    {

                        int TotalDias = 0;
                        if(item.DatePayout!=null    &&  FechaPagoProveedor!=null)
                        {
                            TimeSpan dias = (item.DatePayout.Value - FechaPagoProveedor.Value);
                            TotalDias = dias.Days;
                        }

                        
                        if(TotalDias > 0)
                        {
                            this.FinancingCost -= item.TotalMNX * (TotalDias * ((ConfigLedger.FinanceCostOut / 100) / 360));

                        }
                        else
                        {
                            this.FinancingCost += item.TotalMNX * ((TotalDias * -1) * ((ConfigLedger.FinanceCostIn / 100) / 360));

                        }


                    }
                }
                else
                {
                    var DataFPC = lst.Where(a => a.TypeOperationOP == 3).OrderByDescending(a => a.DatePayout);

                    if (DataFPC != null && DataFPC.Count() > 0)
                        FechaPagoCliente = DataFPC.FirstOrDefault().DatePayout;

                    if (FechaPagoCliente != null && FechaPagoProveedor != null)
                    {
                        if (FechaPagoCliente < this.FechaPagoProveedor)
                        {
                            this.FinancingCost = 0;
                        }
                        else
                        {
                            TimeSpan dias = (FechaPagoProveedor.Value - FechaPagoCliente.Value);
                            this.FinancingCost = this.TotalMXN * (dias.Days * ((this.FinancingCostParameter / 100) / 360));
                        }

                    }

                }
               
                ///-------------------------------------------------
                ///Costo de distribucion
                ///-------------------------------------------------
                this.DistributionCostEnabled = ConfigLedger.EnableDistributionCost;
                 if (ConfigLedger.EnableDistributionCost)
                {
                   
                    this.SubtotalDistributionCost = this.Items.Where(a => a.DistributionCost > 0).Sum(a => a.SubTotal_MXN);
                    this.DistributionCostParameter = ConfigLedger.DistributionCost;
                    this.DistributionCost = this.Items.Sum(a => a.DistributionCost);
                    this.DistributionCost *= -1;
                }

                //this.Amount *= -1;
                this.Subtotal *= -1;
                this.TotalIVA *= -1;
                this.Total *= -1;
                this.SubtotalMXN *= -1;
                this.TotalIVA_MXN *= -1;
                this.TotalMXN *= -1;


                List<int> Op_Sales = new List<int>() { 2, 3, 4 };//1
                if (this.Items != null)
                {
                    this.TotalSalesMade = this.Items.Where(a => Op_Sales.Contains(a.TypeOperationOP)).GroupBy(a => a.FolioOperation).Count();
                    this.TotalSalesPaidFull = this.Items.Where(a => a.TypeOperationOP == 3).GroupBy(a => a.FolioOperation).Count();
                    this.NumberPaidSales = this.Items.Where(a => a.TypeOperationOP == 3 || a.TypeOperationOP == 4).GroupBy(a => a.FolioOperation).Count();

                    var sales = this.Items.Where(a => Op_Sales.Contains(a.TypeOperationOP));
                    if (sales != null && sales.Count() > 0)
                        this.FechaUltimaVenta = sales.OrderBy(a => a.DateSale).FirstOrDefault().DateSale;

                    //Facturas pagadas
                    var SalesPaid = this.Items.Where(a => a.TypeOperationOP == 3 && a.DatePayout != null);

                    if (SalesPaid != null && SalesPaid.Count() > 0)
                        this.DateLastPaidSale = SalesPaid.OrderBy(a => a.DatePayout).FirstOrDefault().DatePayout.Value;

                    // total ventas USD
                    var TotalSAleUSD = this.Items.Where(a => a.Currency == "USD");

                    if (TotalSAleUSD != null && TotalSAleUSD.Count() > 0)
                    {
                        decimal TotalMXN = TotalSAleUSD.Sum(a => a.TotalMNX);
                        decimal QuantitySale = TotalSAleUSD.Sum(a => a.Amount);
                        this.TotalInvoice_USD = TotalSAleUSD.Sum(a => a.Total);
                        this.TotalInvoice_USD_Weighted = TotalMXN / (QuantitySale == 0 ? 1 : QuantitySale);
                    }

                    // total ventas EUR
                    var TotalSaleEUR = this.Items.Where(a => a.Currency == "EUR");

                    if (TotalSaleEUR != null && TotalSaleEUR.Count() > 0)
                    {
                        decimal TotalMXN = TotalSaleEUR.Sum(a => a.TotalMNX);
                        decimal QuantitySale = TotalSaleEUR.Sum(a => a.Amount);
                        this.TotalInvoice_USD = TotalSaleEUR.Sum(a => a.Total);
                        this.TotalInvoice_EUR_Weighted = TotalMXN / (QuantitySale == 0 ? 1 : QuantitySale);
                    }


                    // total  NC
                    var TotalSaleMXN = this.Items.Where(a => a.TypeOperationOP == 6 || a.TypeOperationOP == 7);


                    if (TotalSaleMXN != null && TotalSaleMXN.Count() > 0)
                        this.Total_NC_MXN = TotalSaleMXN.Sum(a => a.TotalMNX);


                    //promedio de dias de pago

                    if (SalesPaid != null && SalesPaid.Count() > 0)
                        this.AveragePayDays = (SalesPaid.Sum(a => a.DaysBetweenInvoiceAndPayment) / (SalesPaid.Count() == 0 ? 1 : SalesPaid.Count()));



                    //Ajuste en KG
                    var AdjustmentInventory = this.Items.Where(a => a.TypeOperationOP == 9);
                    if (AdjustmentInventory != null && AdjustmentInventory.Count() > 0)
                        this.Total_AdjustmentInventory = AdjustmentInventory.Sum(a => a.Amount);




                }

                List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };

                this.IsReadyToClose = true;
                // foreach (var PoItem in this.LegderItems.AsParallel())

                this.ThisContractIsClosed = (PI.PurchaseOrder.PO_External && PI.PurchaseOrder.PurchaseOrderExternal.SummaryClosedContracts.Any());

                var Cfdis = this.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP));

                //var CfdisP = this.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP==12 || a.TypeOperationOP==13);
                var CfdisP = this.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 13 || a.TypeOperationOP == 9);

                var cfdiAdvance = this.Items.Where(a => a.TypeOperationOP == 13).Sum(a => a.TotalMNX);

                this.RemainingInventory = this.AmountWarehouse + this.Items.Sum(a => a.Amount_Warehouse);
                this.PendingReceivable = Cfdis.Sum(a => a.Charged);

                bool IsWarehouse0 = (this.AmountWarehouse == 0);

                this.AmountWarehouse = (this.AmountWarehouse == 0 ? 1 : this.AmountWarehouse);

                this.QuantitySold = this.AmountWarehouse - (this.AmountWarehouse + this.Items.Where(w => w.TypeOperationOP != 14).Sum(a => a.Amount_Warehouse));

                this.AmountWarehouse = (IsWarehouse0 ? 0 : this.AmountWarehouse);

                int? statusPoExternal = null;//105;
                if (PI.PurchaseOrder.PurchaseOrderExternal == null && PI.PurchaseOrder.PO_External)
                {
                    ERPContext _Context = new ERPContext();
                    statusPoExternal = _Context.PurchaseOrderExternal.Where(a => a.Id == PI.PurchaseOrder.PurchaseOrderExternalId_FK).FirstOrDefault().Sys_StatusId_FK;
                }

                if (PI.PurchaseOrder.PO_External)
                {
                    switch (statusPoExternal)
                    {
                        case 100:
                        case 103:
                        case 104:
                        case 105:
                            if (PI.PurchaseOrder == null || PI.PurchaseOrder.PurchaseOrderExternal == null)
                            {
                                this.StatusLedger = 105;
                            }
                            else
                                this.StatusLedger = PI.PurchaseOrder.PurchaseOrderExternal.Sys_StatusId_FK.Value;
                            break;
                        default:
                            if (ThisContractIsClosed)//cerrado
                                this.StatusLedger = 105;
                            else
                            if (RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && cfdiAdvance == 0 && this.FechaPagoProveedor != null && (this.FechaUltimaVenta.AddMonths(1) < DateTime.Now && !PI.PurchaseOrder.PurchaseOrderExternal.IsAuthorizedToClose))
                                this.StatusLedger = 102;
                            else if (RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && !PI.PurchaseOrder.PurchaseOrderExternal.IsAuthorizedToClose)
                                this.StatusLedger = 101;
                            else if (PI.PurchaseOrder.PurchaseOrderExternal.IsAuthorizedToClose)
                                this.StatusLedger = 103;
                            else
                                this.StatusLedger = 100;
                            break;
                    }

                }
                this.TotalSalesMXN = Cfdis.Sum(a => a.TotalMNX);
                this.ValuePOExchangeCoverage = (-this.TotalSalesMXN.Value * this.ExchangeCoverageParameter) / 100;

                if (this.StatusLedger >= 102)
                {
                    this.Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (this.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) + this.FinancingCost + this.Total_MarineInsurance + this.ValuePOExchangeCoverage + this.Total_CreditInsure);
                    if (this.DistributionCostEnabled)
                        this.Profit += this.DistributionCost;
                    
                }
                else
                {
                    this.Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (this.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN));
                }

                this.ProfitPertsentage = (Profit / (this.TotalSalesMXN.Value == 0 ? 1 : this.TotalSalesMXN.Value));

                this.ProfitKG = (Profit / (this.AmountWarehouse == 0 ? 1 : this.AmountWarehouse));

                ////


            }
            catch (Exception e)
            {


            }
        }

        //private List<MonitoringReportPOEXItemVM> ProcessLot(Warehouse_LotItem lotItem, 
        //    decimal UM_ConversionVal,
        //    decimal ExchangeRate,
        //    string CurrentPortalPURL,
        //    ConfigurationLedgerLMXVM ConfigLedger)
        //{

        //}
        
        public LegderItem() { }
    }
}