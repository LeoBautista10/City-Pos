using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class MonitoringReportPOEXVM
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public string PrefixFolio { get; set; }
        public DateTime RequiredDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string Provider { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public string UM { get; set; }
        public string UM_Warehouse { get; set; }
        public decimal UnitValue { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountWarehouse { get; set; }
        public decimal AmountTransfer { get; set; }
        public decimal IVA { get; set; }
        public decimal TotalIVA { get; set; }
        public decimal TotalIVA_MXN { get; set; }
        public decimal Subtotal { get; set; }
        public decimal SubtotalMXN { get; set; }
        public decimal Total { get; set; }
        public decimal TotalMXN { get; set; }
        public int? WarehouseId { get; set; } 
        public string Warehouse { get; set; }
        public string Group { get; set; }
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
        public List<MonitoringReportPOEXByItemVM> ItemsByItem { get; set; }
        public decimal UnitCostMNXKG { get; set; }
        public string Comments { get; set; }
        

        //public MonitoringReportPOEXVM(PurchaseOrder po,decimal UM_ConversionVal)
        //{
        //    this.Id = po.Id;
        //    this.Folio = po.Folio;
        //    this.PrefixFolio = string.Format("{0}", po.Folio);
        //    this.RequiredDate = po.RequiredDate;
        //    this.DeliveryDate = po.RequiredDate;
        //    this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
        //    this.Currency = string.Format("{0}", po.Quotation.Currency.Code);
        //    this.ExchangeRate = po.ExchangeRate;

        //    this.IVA = Convert.ToInt32(po.IVA);
        //    this.TotalIVA = po.TotalIVA;
        //    this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;


        //    Subtotal = (po.RetentionAmount == null ? po.Total : po.RetentionAmount.Value + po.Total);
        //    this.Subtotal -= TotalIVA;
        //    this.SubtotalMXN = this.Subtotal * this.ExchangeRate;


        //    this.Total =po.Total;
        //    this.TotalMXN = (po.Total * po.ExchangeRate);
        //    this.Total *= -1;
        //    this.TotalIVA *= -1;
        //    this.TotalIVA_MXN *= -1;

        //    this.Subtotal *= -1;
        //    this.TotalMXN *= -1;
        //    this.SubtotalMXN *= -1;

        //    this.Warehouse = po.Warehouse == null ? "" : string.Format("{0}",  po.Warehouse.Name);
        //    this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
        //    this.UnitValue = po.PurchaseOrderItem.FirstOrDefault().UnitCost;


        //    this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate) / UM_ConversionVal;
            
            

        //    List<MonitoringReportPOEXItemVM> lst = new List<MonitoringReportPOEXItemVM>();
        //    if (po.PurchaseOrderItem != null)
        //    {
        //        this.UM = po.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion==null? po.PurchaseOrderItem.FirstOrDefault().Article.UnitOfMeasure.Code: po.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
        //        this.Article = string.Format("{0} | {1} | {2}", po.PurchaseOrderItem.FirstOrDefault().Article.Code, (po.ArticleService == false ? po.PurchaseOrderItem.FirstOrDefault().DescriptionService : po.PurchaseOrderItem.FirstOrDefault().Article.Name), po.PurchaseOrderItem.FirstOrDefault().Article.UnitOfMeasure.Code);
                
        //         var _Lot=   po.PurchaseOrderItem.FirstOrDefault().ReceptionItem.Where(a => !a.Reception.Cancel);

        //        if (_Lot != null)
        //            this.Lot=_Lot.Select(a => a.Warehouse_LotItem.Warehouse_Lot.Lot).FirstOrDefault().ToString();
                
                

        //        foreach (var POItem in po.PurchaseOrderItem)
        //        {
                    
        //            this.Amount += POItem.Quantity;
        //            if (POItem.ReceptionItem.Any(a=>!a.Reception.Cancel))
        //            {
        //                foreach (var recepItem in POItem.ReceptionItem)
        //                {
        //                    this.AmountWarehouse += recepItem.ReceivedInCurrentUnitOfMeasure == null ? 0 : recepItem.ReceivedInCurrentUnitOfMeasure.Value;
        //                    this.Comments += string.Format("{0}, ", recepItem.Observations);
        //                }
        //            }
        //            foreach (var ReceptionItem in POItem.ReceptionItem)
        //            {
                

        //                //Picking sin factura
        //                foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == null && a.PickingListItem.Accepted))
        //                    lst.Add(new MonitoringReportPOEXItemVM(lot, 1,this.UnitCostMNXKG));
                        

        //                // Picking facturado
        //                foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1))
        //                    lst.Add(new MonitoringReportPOEXItemVM(lot, 2, this.UnitCostMNXKG));

        //                //  pagada Parcial
        //                foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6))
        //                    lst.Add(new MonitoringReportPOEXItemVM(lot, 4, this.UnitCostMNXKG));

        //                //  pagada
        //                foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5))
        //                    lst.Add(new MonitoringReportPOEXItemVM(lot, 3, this.UnitCostMNXKG));

        //                //  NC
        //                foreach (var lot in ReceptionItem.Warehouse_LotItem.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP.Any()))
        //                {
        //                    foreach(var nc in lot.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceRelationAP)
        //                    {



        //                        CFDI_Invoice data =new Data.ERPContext().CFDI_Invoice.Single(a => a.Id == nc.InvoiceId_NC);
        //                        string UM = data.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.UnitOfMeasure.Code : nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().Article.UnitOfMeasure.Code;
        //                        string Lote = data.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Lot.ToString() : "";
        //                   string WSH =  data.Cat_TypeInvoiceId_FK == 3 ? nc.Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name:"";
        //                        lst.Add(new MonitoringReportPOEXItemVM(data, UM,Lote, WSH, this.UnitCostMNXKG));
        //                    }
        //                      //  lst.Add(new MonitoringReportPOEXItemVM(lot, 6));
        //                }  

        //                ///para lotes con transferencias
        //                foreach (var lot in ReceptionItem.Warehouse_LotItem.Transfer_Start)
        //                {
                        
        //                        MonitoringReportPOEXItemVM Transfer = new MonitoringReportPOEXItemVM(lot);
        //                        //this.AmountWarehouse -= Transfer.Amount;
        //                        lst.Add(Transfer);
                            
                            

        //                    //Picking sin factura
        //                    foreach (var lot_transfer in lot.Warehouse_LotItem_End.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == null && a.PickingListItem.Accepted))
        //                        lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 1, this.UnitCostMNXKG));


        //                    // Picking facturado
        //                    foreach (var lot_transfer in lot.Warehouse_LotItem_End.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 1))
        //                        lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 2, this.UnitCostMNXKG));

        //                    //  pagada parcial
        //                    foreach (var lot_transfer in lot.Warehouse_LotItem_End.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 6))
        //                        lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 4, this.UnitCostMNXKG));

        //                    //  pagada
        //                    foreach (var lot_transfer in lot.Warehouse_LotItem_End.PickingListItemLot.Where(a => a.PickingListItem.Invoiced == true && a.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.InvoiceStatusId_FK == 5))
        //                        lst.Add(new MonitoringReportPOEXItemVM(lot_transfer, 3, this.UnitCostMNXKG));


        //                }

        //            }
        //        }
        //    }

        //    if (po.PO_Children.Any())
        //    {
        //        foreach(var PO_Children in po.PO_Children.Where(a=>a.Sys_PurchaseStatusId_FK==24))
        //            lst.Add(new  MonitoringReportPOEXItemVM(PO_Children));
                
        //    }
        //    this.Items = lst;
        //   // this.AmountWarehouse *= -1;
        //}

        public MonitoringReportPOEXVM(PurchaseOrder po, decimal UM_ConversionVal, int? ArticleId)
        {
            this.Id = po.Id;
            this.Folio = po.Folio;
            this.PrefixFolio = string.Format("{0}", po.Folio);
            this.RequiredDate = po.RequiredDate;
            this.DeliveryDate = po.RequiredDate;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.Currency = string.Format("{0}", po.Quotation.Currency.Code);
            //this.ExchangeRate = po.ExchangeRate;

            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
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

            this.WarehouseId = po.WHS_WarehouseId_FK;
            this.Warehouse = po.Warehouse == null ? "" : string.Format("{0}", po.Warehouse.Name);
            this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
            this.UnitValue = po.PurchaseOrderItem.FirstOrDefault().UnitCost;


            //this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate) / UM_ConversionVal;

         

            List<MonitoringReportPOEXByItemVM> lstByItem = new List<MonitoringReportPOEXByItemVM>();

            if (po.PurchaseOrderItem != null)
            {
                if (ArticleId == null)
                {
                    foreach (var POItem in po.PurchaseOrderItem)
                        lstByItem.Add(new MonitoringReportPOEXByItemVM(POItem, UM_ConversionVal));
                }
                else
                {
                    foreach (var POItem in po.PurchaseOrderItem.Where(a=>a.Cat_ArticleId_FK==ArticleId))
                        lstByItem.Add(new MonitoringReportPOEXByItemVM(POItem, UM_ConversionVal));
                }
                
            }
            this.ItemsByItem = lstByItem;



        }

        public MonitoringReportPOEXVM() { }
    }
}