using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Purchases.PurchaseOrders
{
    public class MonitoringReportPOEXByItemVM
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public string PrefixFolio { get; set; }
        public DateTime RequiredDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string Provider { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public int? UnitMeasurement_Id { get; set; }
        public string UM { get; set; }
        public string UM_Warehouse { get; set; }
        public decimal UnitValue { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountKG { get; set; }
        public decimal AmountWarehouse { get; set; }
        public decimal AmountTransfer { get; set; }
        public decimal IVA { get; set; }
        public decimal TotalIVA { get; set; }
        public decimal TotalIVA_MXN { get; set; }
        public decimal Subtotal { get; set; }
        public decimal SubtotalMXN { get; set; }
        public decimal Total { get; set; }
        public decimal TotalMXN { get; set; }
        public string Warehouse { get; set; }
        public string Group { get; set; }
        public string Brand { get; set; }
        public string OrderReference { get; set; }
        public decimal PendingInvoice { get; set; }
        public decimal PendingInvoiceMXN { get; set; }
        public decimal Invoiced { get; set; }
        public decimal InvoicedMXN { get; set; }
        public decimal SoldInvoice { get; set; }
        public decimal SoldInvoiceMXN { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public string Lot { get; set; }
        public List<MonitoringReportPOEXItemVM> Items { get; set; }
        public decimal UnitCostMNXKG { get; set; }
        public string Comments { get; set; }

        public string BuyerInitials { get; set; }


        public MonitoringReportPOEXByItemVM(Model.PurchaseOrderItem PI, decimal UM_ConversionVal)
        {
            this.UM = PI.UnitOfMeasureConversion == null ? PI.Article.UnitOfMeasure.Code : PI.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.UnitMeasurement_Id = PI.UnitOfMeasureConversionId_FK;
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
            this.SubtotalMXN = PI.PurchaseOrder.ExchangeRate * PI.SubTotal;
            this.TotalIVA_MXN = this.TotalIVA * PI.PurchaseOrder.ExchangeRate;
            this.TotalMXN = this.SubtotalMXN + this.TotalIVA_MXN;

            //this.Amount *= -1;
            this.Subtotal *= -1;
            this.TotalIVA *= -1;
            this.Total *= -1;
            this.SubtotalMXN *= -1;
            this.TotalIVA_MXN *= -1;
            this.TotalMXN *= -1;
            this.UnitValue = PI.UnitCost;
            this.UM_Warehouse = PI.Article.UnitOfMeasure.Code;
            this.ExchangeRate = PI.PurchaseOrder.ExchangeRate;
            this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate) / UM_ConversionVal;

            foreach (var ReceptionItem in PI.ReceptionItem.Where(a => !a.Reception.Cancel))
            {

                this.AmountWarehouse += ReceptionItem.ReceivedInCurrentUnitOfMeasure == null ? 0 : ReceptionItem.ReceivedInCurrentUnitOfMeasure.Value;
                this.Lot += ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot + " ";
                this.Comments += string.Format("{0}, ", ReceptionItem.Observations);


                ///NC de proveedor(Regreso de material)
                if (ReceptionItem.Warehouse_LotItem.PPInvoice_ReturnItemLot != null)
                {
                    foreach (var LOt_NCP in ReceptionItem.Warehouse_LotItem.PPInvoice_ReturnItemLot)//.Where(a=>a.PPInvoice_ReturnItem.PPInvoice_Return.PPInvoice.PP_InvoiceStatusID_FK))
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
                foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5 && a.WHS_WarehouseLotItemId_FK == ReceptionItem.WHS_WarehouseLotItemId_FK))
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
                }


                ///Tranfencias

                var LotParent = GetLotItemParent(ReceptionItem.Warehouse_LotItem);
                var lotCHild = GetLotItemChildrens(ReceptionItem.Warehouse_LotItem, null);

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
                        var ParentPinkingWitoutInvoice = GetLotItemParent(lot_transfer.Warehouse_LotItem);
                        if (ParentPinkingWitoutInvoice.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                            lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 1, UnitCostMNXKG));
                    }



                    // Picking facturado
                    foreach (var lot_transfer in itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && (a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1 || a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 3)))
                    {
                        var ParentPinkingWithInvoice = GetLotItemParent(lot_transfer.Warehouse_LotItem);
                        if (ParentPinkingWithInvoice.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                            lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 2, UnitCostMNXKG));
                    }


                    //  pagada parcial
                    foreach (var lot_transfer in itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6))
                    {
                        var ParentPinkingWithInvoicePartialPaid = GetLotItemParent(lot_transfer.Warehouse_LotItem);
                        if (ParentPinkingWithInvoicePartialPaid.WHS_WarehouseLotId_FK == ReceptionItem.Warehouse_LotItem.WHS_WarehouseLotId_FK)
                            lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 4, UnitCostMNXKG));
                    }

                    //  pagada

                    var InvoicePay = itemLotTransfered.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5);
                    foreach (var lot_transfer in InvoicePay)
                    {
                        var ParentPinkingWithInvoicePaid = GetLotItemParent(lot_transfer.Warehouse_LotItem);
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

                        var NCAplicadas = Transfer_PickingList_ItemLot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP;

                        foreach (var nc in NCAplicadas)
                        {
                            Data.ERPContext erp_contex = new Data.ERPContext();
                            CFDI_Invoice data_NC = null;
                            data_NC = erp_contex.CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);


                            if (data_NC.InvoiceStatusId_FK == 9 || data_NC.InvoiceStatusId_FK == 10)
                                continue;

                            var InvoicewithNC = nc.Invoice_AP.CFDI_InvoiceItem;


                            string UM = data_NC.Cat_TypeInvoiceId_FK == 3 ?
                                                nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code :
                                                nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
                            string Lote = ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
                            string WSH = data_NC.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name : "";




                            if (data_NC.Cat_TypeInvoiceId_FK == 3)
                            {
                                //PICKingList
                                //var PICKingList = nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault()
                                //                    .PickingListItem.PickingListItemLot
                                //                    .Where(a => a.PickingListItem.SaleItem.Cat_ArticleId_FK == ReceptionItem.PurchaseOrderItem.Cat_ArticleId_FK
                                //                    && a.Id== Transfer_PickingList_ItemLot.Id
                                //                    );//.FirstOrDefault();
                                var PickingListLot = erp_contex.PickingListItemLot.Where(a => a.Id == Transfer_PickingList_ItemLot.Id &&
                                a.PickingListItem.SaleItem.Cat_ArticleId_FK == ReceptionItem.PurchaseOrderItem.Cat_ArticleId_FK
                                                                                       );



                                foreach (PickingListItemLot PickingListItemLot in PickingListLot)
                                {
                                    var parentLocal = GetLotItemParent(PickingListItemLot.Warehouse_LotItem);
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
                                var xxx = nc.Invoice_AP.CFDI_InvoiceItem.Where(a => a.PickingListItem.PickingListItemLot.Any(b => b.Warehouse_LotItem.Warehouse_Lot.Lot == ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Lot));
                                lst.Add(new MonitoringReportPOEXItemVM(data_NC, UM, Lote, WSH, UnitCostMNXKG, nc.Invoice_AP.CFDI_InvoiceItem.ToList()));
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
            this.Items = lst;
            //this.AmountWarehouse *= -1;
        }

        public MonitoringReportPOEXByItemVM() { }

        public static Warehouse_LotItem GetLotItemParent(Warehouse_LotItem LotItem)
        {
            if (LotItem.Warehouse_LotItem_Parent != null)
            {
                var LotItemParent = GetLotItemParent(LotItem.Warehouse_LotItem_Parent);
                return LotItemParent;
            }
            else
                return LotItem;
        }
        public static List<Warehouse_LotItem> GetLotItemChildrens(Warehouse_LotItem LotItem, int? WarehouseId)
        {
            List<Warehouse_LotItem> Result = new List<Warehouse_LotItem>();
            if (LotItem.Warehouse_LotItem_Children != null && LotItem.Warehouse_LotItem_Children.Any())
            {
                Result.Add(LotItem);
                foreach (var item in LotItem.Warehouse_LotItem_Children)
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
            }
            else
                Result.Add(LotItem);

            return Result.Where(a => WarehouseId == null || a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).ToList();
        }

        private static List<Warehouse_LotItem> GetChildrens(ICollection<Warehouse_LotItem> LotItems)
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

    }
}
