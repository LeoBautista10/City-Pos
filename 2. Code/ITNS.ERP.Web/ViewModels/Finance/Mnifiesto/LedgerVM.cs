using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;  //needed for Display annotation
using System.ComponentModel;  

namespace ITNS.ERP.Web.ViewModels.Finance.Mnifiesto
{
    public enum OperationManifiestoLedger
    {
        OC = 1,
        FacturaProveedor_Producto = 2,
        FacturaProveedor_Gasto = 3,
        Venta = 4,
        Factura = 5,
        FacturaPagoParcial = 6,
        FacturaPagada = 7,
        DescuentoPorCliente = 8,
        vale = 9,
        NotaCredito_Cliente=10,

        NotaCredito_Proveedor=11,
        Ajuste=12,
        Flete=13
    } 
  
    public class ManifiestoLedgerVM
    {
        public string FolioPO { get; set; }
        public int PurchaseOrderId { get; set; }
        public DateTime CreateDate { get; set; }
        public string Provider { get; set; }
        public decimal PO_Total { get; set; }
        public decimal Total_SaleWithoutInvoice { get; set; }
        public decimal Total_SaleInvoiced { get; set; }

        public List<LedgerItemVM> Items { get; set; }

   

    }
    public class LedgerItemVM
    {
        public string ItemCode { get; set; }
        public int ItemId { get; set; }
        public string Item { get; set; }
        public DateTime DateOperation { get; set; }
        public int OperationId { get; set; }
        public string FolioOperation { get; set; }
        public decimal QuantitySale { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public string UM { get; set; }
        public decimal Total { get; set; }
        public OperationManifiestoLedger TypeOperation { get; set; }
        public string TypeOperationTxt { get; set; }
        public int CustomerProviderId { get; set; }
        public string Customer { get; set; }
        public string ShipTo { get; set; }
        public int GroupId { get; set; }
        public int SubGroupId { get; set; }
        public string SubGroup { get; set; }
        public int? ThirdGroupId { get; set; }
        public decimal Profit { get; set; }
        public decimal ProfitPersentage { get; set; }
        public decimal ProfitPackage { get; set; }
        public decimal PercentageCost { get; set; }
        public decimal Paid { get; set; }
        public int LotItemId { get; set; }
        public bool PaidManual { get; set; }
        public bool Percentage { get; set; }
        public bool FromConversion { get; set; }
        public List<LedgerItemVM> Discounts { get; set; } = new List<LedgerItemVM>();
        public Model.System.enums.Vale.StatusVale? ValeStatus { get; set; }
        public int OriginId { get; set; }
        public decimal QuantityInWarehouse { get; set; }
        public bool CreditNoteFinancial_Provision { get; set; } = false;
    }

    public class BuilderManifiestoLedger
    {
        private readonly ManifiestoLedgerVM _Ledger = new ManifiestoLedgerVM();

        public BuilderManifiestoLedger(Model.PurchaseOrder po)
        {
            _Ledger.Items = new List<LedgerItemVM>();
         

            _Ledger.FolioPO = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            _Ledger.PurchaseOrderId = po.Id;
            _Ledger.CreateDate = po.Created_Date;
            _Ledger.PO_Total = po.Total;
            _Ledger.Provider = po.Provider.Name;

        }

        public BuilderManifiestoLedger() {
            _Ledger.Items = new List<LedgerItemVM>();
        }

        public BuilderManifiestoLedger AddItemPos(Model.PurchaseOrderItem item, string PrefixPO, decimal TotalPackage)
        {
            var total = TotalPackage == 0 ? 1 : TotalPackage;
            LedgerItemVM _item = new LedgerItemVM
            {
                ItemCode = item.Article.Code,
                ItemId = item.Cat_ArticleId_FK.Value,
                Item = item.Article.Name,
                DateOperation = item.PurchaseOrder.Created_Date,
                OperationId = item.PO_PurchaseOrderId_FK,
                FolioOperation = string.Format("{0}{1}", PrefixPO, item.PurchaseOrder.Folio),
                UnitCost = item.UnitCost,
                TotalCost= item.UnitCost*item.Quantity,

                Total =( item.SubTotal*-1),
                Quantity = item.Quantity-(item.ReceptionItem.Sum(a=>a.Return)??0),
                UM = item.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code,
                TypeOperation = OperationManifiestoLedger.OC,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.OC),
                CustomerProviderId = item.PurchaseOrder.Cat_ProviderId_FK,
                Customer =string.Format("{0} | {1}", item.PurchaseOrder.Provider.Code,item.PurchaseOrder.Provider.Name),
                ShipTo = item.PurchaseOrder.Warehouse.Name,
                GroupId = item.Article.SubGroup.Cat_GroupId_FK,
                SubGroupId = item.Article.Cat_SubgroupId_FK,
                SubGroup=item.Article.SubGroup.Name,
                PercentageCost = (item.Quantity * 100) / total

            };
           var items= item.ReceptionItem.Select(a => a.Warehouse_LotItem);
            foreach(var lot in items)
            {
               var LotData= Helpers.Utilities.GetLotItemChildrens(lot, null);
                if (LotData != null)
                    _item.QuantityInWarehouse += LotData.Sum(a => a.CurrentQuantity);
            }
            
            
            _Ledger.Items.Add(_item);
            return this;
        }

        public BuilderManifiestoLedger AddAdjust(Model.Adjust adjust, string PrefixAdjust, decimal UnitCost)
        {
            LedgerItemVM _item = new LedgerItemVM
            {
                ItemCode = adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code,
                ItemId = adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK,
                Item = adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name,
                DateOperation = adjust.Created_Date,
                OperationId =adjust.Id,
                FolioOperation = string.Format("{0}{1}", PrefixAdjust, adjust.Folio),
                UnitCost = UnitCost,
                Quantity = adjust.CurrentQuantity- adjust.NewQuantity,
                TotalCost = UnitCost * (adjust.CurrentQuantity - adjust.NewQuantity),

                Total = 0,
           
                UM = adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code,
                TypeOperation = OperationManifiestoLedger.Ajuste,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.Ajuste),
                CustomerProviderId = -1,
                Customer = "",
                ShipTo = adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name,
                GroupId = adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK,
                SubGroupId = adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK,
                SubGroup = adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Name,
                

            };
            _Ledger.Items.Add(_item);
            return this;
        }

        public BuilderManifiestoLedger AddInvoiceItem(Model.PickingListItemLot PL, string PrefixInvoice, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO,out string Invoice,out int InvoiceId )
        {
            
         
            var _item = PickinLotToProcess(PL, 0, UnitCost, UMOriginalPO);
            _item.TypeOperation = OperationManifiestoLedger.Factura;
            _item.TypeOperationTxt = GetStatusText(OperationManifiestoLedger.Factura);
            _item.OperationId = PL.PickingListItem.CFDI_InvoiceItem.First().InvoiceId_FK;
            _item.FolioOperation = string.Format("{0}{1}", PrefixInvoice, PL.PickingListItem.CFDI_InvoiceItem.First().Invoice.Folio);


            _Ledger.Items.Add(_item);
            Invoice = _item.FolioOperation;

        
            InvoiceId = _item.OperationId;
            return this;
        }
        //Lot From material conversion
        public BuilderManifiestoLedger AddInvoiceItem(Model.PickingListItemLot PL, string PrefixInvoice, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO, Model.Warehouse_LotItem OriginalLot)
        {


            var _item = PickinLotToProcess(PL, UnitCost, UMOriginalPO,OriginalLot);
            _item.TypeOperation = OperationManifiestoLedger.Factura;
            _item.TypeOperationTxt = GetStatusText(OperationManifiestoLedger.Factura);
            _item.OperationId = PL.PickingListItem.CFDI_InvoiceItem.First().InvoiceId_FK;
            _item.FolioOperation = string.Format("{0}{1}", PrefixInvoice, PL.PickingListItem.CFDI_InvoiceItem.First().Invoice.Folio);
            _item.FromConversion = true;

            _Ledger.Items.Add(_item);
            


            
            return this;
        }
        public BuilderManifiestoLedger AddInvoiceItemPaId(Model.PickingListItemLot PL, string PrefixInvoice, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO, decimal OriginalBoxWeight)
        {

         

            var _item = PickinLotToProcess(PL, OriginalBoxWeight, UnitCost, UMOriginalPO);
            _item.TypeOperation = OperationManifiestoLedger.FacturaPagada;
            _item.TypeOperationTxt = GetStatusText(OperationManifiestoLedger.FacturaPagada);

            _item.OperationId = PL.PickingListItem.CFDI_InvoiceItem.First().InvoiceId_FK;
            _item.FolioOperation = string.Format("{0}{1}", PrefixInvoice, PL.PickingListItem.CFDI_InvoiceItem.First().Invoice.Folio);



            _Ledger.Items.Add(_item);
            return this;

          
        }

        //factura pagada, los lotes provenien de una conversion de meterial
        public BuilderManifiestoLedger AddInvoiceItemPaId(Model.PickingListItemLot PL, string PrefixInvoice, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO, decimal OriginalBoxWeight, Model.Warehouse_LotItem OriginalLot)
        {
            var OperationId = PL.PickingListItem.CFDI_InvoiceItem.First().InvoiceId_FK;
            var FolioOperation = string.Format("{0}{1}", PrefixInvoice, PL.PickingListItem.CFDI_InvoiceItem.First().Invoice.Folio);


            var _item = PickinLotToProcess(PL, UnitCost, UMOriginalPO, OriginalLot);
            _item.TypeOperation = OperationManifiestoLedger.FacturaPagada;
            _item.TypeOperationTxt = GetStatusText(OperationManifiestoLedger.FacturaPagada);

            _item.OperationId = PL.PickingListItem.CFDI_InvoiceItem.First().InvoiceId_FK;
            _item.FolioOperation = string.Format("{0}{1}", PrefixInvoice, PL.PickingListItem.CFDI_InvoiceItem.First().Invoice.Folio);

            _item.FromConversion = true;

            _Ledger.Items.Add(_item);
            return this;


        }

        public BuilderManifiestoLedger AddPickingPaidManual(Model.PickingListItemLot PL, string PrefixPickingList, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO)
        {

            var _item = PickinLotToProcess(PL, 0, UnitCost, UMOriginalPO);
            _item.TypeOperation = OperationManifiestoLedger.FacturaPagada;
            _item.TypeOperationTxt = GetStatusText(OperationManifiestoLedger.FacturaPagada);
            _item.PaidManual = true;
            _item.OperationId = PL.PickingListItem.Pil_PickingListId_FK;
            _item.FolioOperation = string.Format("{0}{1}", PrefixPickingList, PL.PickingListItem.PickingList.Folio);



            _Ledger.Items.Add(_item);
            return this;

          
        }
        //Lot From material conversion
        public BuilderManifiestoLedger AddPickingPaidManual(Model.PickingListItemLot PL, string PrefixPickingList, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO, Model.Warehouse_LotItem OriginalLot)
        {

            var _item = PickinLotToProcess(PL, UnitCost, UMOriginalPO,OriginalLot);
            _item.TypeOperation = OperationManifiestoLedger.FacturaPagada;
            _item.TypeOperationTxt = GetStatusText(OperationManifiestoLedger.FacturaPagada);
            _item.PaidManual = true;
            _item.OperationId = PL.PickingListItem.Pil_PickingListId_FK;
            _item.FolioOperation = string.Format("{0}{1}", PrefixPickingList, PL.PickingListItem.PickingList.Folio);

            _item.FromConversion = true;

            _Ledger.Items.Add(_item);
            return this;


        }

        public BuilderManifiestoLedger AddInvoiceItemPartialPaId(Model.CFDI_InvoiceItem invoiceItem, string PrefixInvoice)
        {
            decimal PendignToPay = invoiceItem.Invoice.ToPay;

                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        
            LedgerItemVM _item = new LedgerItemVM
            {
                ItemCode = invoiceItem.Article.Code,
                ItemId = invoiceItem.Cat_ArticleId_FK,
                Item = invoiceItem.Article.Name,
                DateOperation = invoiceItem.Created_Date,
                OperationId = invoiceItem.InvoiceId_FK,
                FolioOperation = string.Format("{0}{1}", PrefixInvoice, invoiceItem.Invoice.Folio),
                Quantity = invoiceItem.Quantity,
                UM = invoiceItem.Article.UnitOfMeasure.Code,
                Total = invoiceItem.Quantity * invoiceItem.UnitPrice,
                TypeOperation = OperationManifiestoLedger.FacturaPagoParcial,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.FacturaPagoParcial),
                CustomerProviderId = invoiceItem.Invoice.Cat_CustomerId_FK,
                Customer = string.Format("{0} | {1}", invoiceItem.Invoice.Customer.Code, invoiceItem.Invoice.Customer.Name),
                ShipTo = invoiceItem.SaleItem.Sale.CustomerShipTo.Name,
                GroupId = invoiceItem.Article.SubGroup.Cat_GroupId_FK,
                SubGroupId = invoiceItem.Article.Cat_SubgroupId_FK,
                ThirdGroupId = invoiceItem.Article.Cat_ThirdGroupId_FK,
                
            };
            _Ledger.Items.Add(_item);
            return this;
        }

        public BuilderManifiestoLedger AddPicking(Model.PickingListItemLot PL, string PrefixPicking, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO)
        {
            var _item = PickinLotToProcess(PL, 0, UnitCost, UMOriginalPO);
            _item.TypeOperation = OperationManifiestoLedger.Venta;
            _item.TypeOperationTxt = GetStatusText(OperationManifiestoLedger.Venta);

            _item.OperationId = PL.PickingListItem.Pil_PickingListId_FK;
            _item.FolioOperation = string.Format("{0}{1}", PrefixPicking, PL.PickingListItem.PickingList.Sale.Folio);
            _Ledger.Items.Add(_item);
            return this;
        }
        //Lot From material conversion
        public BuilderManifiestoLedger AddPicking(Model.PickingListItemLot PL, string PrefixPicking, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO, Model.Warehouse_LotItem OriginalLot)
        {
            var _item = PickinLotToProcess(PL, UnitCost, UMOriginalPO,OriginalLot);
            _item.TypeOperation = OperationManifiestoLedger.Venta;
            _item.TypeOperationTxt = GetStatusText(OperationManifiestoLedger.Venta);

            _item.OperationId = PL.PickingListItem.Pil_PickingListId_FK;
            _item.FolioOperation = string.Format("{0}{1}", PrefixPicking, PL.PickingListItem.PickingList.Sale.Folio);
            _item.FromConversion = true;
            _Ledger.Items.Add(_item);
            return this;
        }
        public BuilderManifiestoLedger AddInvoiceProviderByPO(Model.PPInvoiceOC invoice, Model.PurchaseOrderItem PI, out decimal UnitCost)
        {
            //decimal TotalTaxes = invoice.PPInvoice.PPTaxs?.Sum(a => a.Total) ?? 0;
            
            LedgerItemVM _item = new LedgerItemVM
            {
                ItemCode = PI.Article.Code,
                ItemId = PI.Cat_ArticleId_FK.Value,
                Item = PI.Article.Name,
                GroupId = PI.Article.SubGroup.Cat_GroupId_FK,
                SubGroupId = PI.Article.Cat_SubgroupId_FK,
                SubGroup = PI.Article.SubGroup.Name,

                FolioOperation = invoice.PPInvoice.InvoiceFolio,
                OperationId = invoice.PPInvoice.Id,
                DateOperation = invoice.PPInvoice.Created_Date,
                UnitCost = 0,
                TotalCost = 0,
                Total =0, ///( invoice.PPInvoice.AmountMXN-TotalTaxes),
                Quantity = 1,
                UM = "$",
                //CustomerProviderId = invoice.provi.PurchaseOrder.Cat_ProviderId_FK,
                Customer = invoice.PPInvoice.ProviderName,
                ShipTo = "",
                PercentageCost = 0,
                PaidManual = invoice.PPInvoice.PP_InvoiceStatusID_FK == 5
            };

            

            if (invoice.PPInvoice.CreditNote)
                _item.TypeOperation = OperationManifiestoLedger.NotaCredito_Proveedor;

            if (invoice.PPInvoice.CreditNote == false && invoice.PPInvoice.Complement == false)
                _item.TypeOperation = OperationManifiestoLedger.FacturaProveedor_Producto;

            if (invoice.PPInvoice.Complement)
                _item.TypeOperation = OperationManifiestoLedger.FacturaProveedor_Gasto;

            _item.TypeOperationTxt = GetStatusText(_item.TypeOperation);

       
         

            
            if (invoice.PPInvoice.PPInvoiceOC.Count > 1)
            {
                decimal TotalPos = invoice.PPInvoice.PPInvoiceOC.Sum(a => a.PurchaseOrder.Total);
                decimal TotalPo = invoice.PurchaseOrder.Total;
                decimal TotalInvoice = invoice.PPInvoice.AmountMXN;
                _item.Total = ((TotalPo * TotalInvoice) / TotalPos);
            }
            else
            {
                _item.Total = invoice.PPInvoice.PPInvoiceOC.First().Amount;
            }

            if (PI.PurchaseOrder.PurchaseOrderItem.Where(a=>a.Hidden).Count() > 1)
            {
                decimal TotalCajas = PI.PurchaseOrder.PurchaseOrderItem.Where(a => a.Hidden).Sum(a => a.Quantity);
                _item.Total = ((PI.Quantity/TotalCajas) * _item.Total);
            }
            _item.UnitCost = _item.Total / PI.Quantity;
            _item.Total *= -1;

            _Ledger.Items.Add(_item);
            UnitCost = _item.UnitCost;
            return this;
        }

        public BuilderManifiestoLedger AddValeByPOItem(Model.Vales vale, Model.PurchaseOrderItem PI, out decimal UnitCost)
        {
            string ProviderCustomer;
            if (vale.PurchaseOrder != null)
                ProviderCustomer = string.Format("{0} | {1}", vale.PurchaseOrder.Provider.Code, vale.PurchaseOrder.Provider.Name);
            else
                ProviderCustomer = string.Format("{0} | {1}", vale.PickingList.Sale.Customer.Code, vale.PickingList.Sale.Customer.Name);


            LedgerItemVM _item = new LedgerItemVM
            {
                ItemCode = PI.Article.Code,
                ItemId = PI.Cat_ArticleId_FK.Value,
                Item = PI.Article.Name,
                GroupId = PI.Article.SubGroup.Cat_GroupId_FK,
                SubGroupId = PI.Article.Cat_SubgroupId_FK,
                SubGroup = PI.Article.SubGroup.Name,
                TypeOperation = OperationManifiestoLedger.vale,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.vale),
                FolioOperation = string.Format("{0}-{1}", vale.Folio.ToString("D4"),vale.ClassificationVale?.Name),
                OperationId = vale.Id,
                DateOperation = vale.Created_Date,
                Total = vale.Ammount,
                UnitCost = 0,
                TotalCost = 0,
                //Total = (item.SubTotal * -1),
                Quantity = 1,
                UM = "$",
                //CustomerProviderId = invoice.provi.PurchaseOrder.Cat_ProviderId_FK,
                Customer = string.Format("{0}-{1}", ProviderCustomer, vale.Comments),
                ShipTo = "",
                PercentageCost = 0,
                ValeStatus = vale.Status
            };

            if (PI.PurchaseOrder.PurchaseOrderItem.Where(a => a.Hidden).Count() > 1)
            {
                decimal TotalCajas = PI.PurchaseOrder.PurchaseOrderItem.Where(a => a.Hidden).Sum(a => a.Quantity);
                _item.Total = ((PI.Quantity / TotalCajas) * _item.Total);
            }
            _item.UnitCost = _item.Total / PI.Quantity;
            _item.Total *= -1;

            _Ledger.Items.Add(_item);
            UnitCost = _item.UnitCost;
            return this;
        }


        public BuilderManifiestoLedger AddPO_link_PO(Model.PurchaseOrder LinkedPO, Model.PurchaseOrderItem PI, string PrefixPO, out decimal UnitCost)
        {
            decimal TotalTaxes = LinkedPO.TotalIVA;

            LedgerItemVM _item = new LedgerItemVM
            {
                ItemCode = PI.Article.Code,
                ItemId = PI.Cat_ArticleId_FK.Value,
                Item = PI.Article.Name,
                GroupId = PI.Article.SubGroup.Cat_GroupId_FK,
                SubGroupId = PI.Article.Cat_SubgroupId_FK,
                SubGroup = PI.Article.SubGroup.Name,

                FolioOperation = string.Format("{0}{1}**", PrefixPO, LinkedPO.Folio),
                OperationId =LinkedPO.Id,
                DateOperation = LinkedPO.Created_Date,
                UnitCost = 0,
                TotalCost = 0,
                Total = (LinkedPO.Total - TotalTaxes),
                Quantity = 1,
                UM = "$",
                //CustomerProviderId = invoice.provi.PurchaseOrder.Cat_ProviderId_FK,
                Customer =LinkedPO.Provider.Name,
                ShipTo = "",
                PercentageCost = 0,
                //PaidManual = 
            };

        
                _item.TypeOperation = OperationManifiestoLedger.FacturaProveedor_Gasto;

            _item.TypeOperationTxt = GetStatusText(_item.TypeOperation);


            if (LinkedPO.PPInvoiceOC.Any())
            {
                _item.FolioOperation = LinkedPO.PPInvoiceOC.First().PPInvoice.InvoiceFolio;
                
                    _item.Total = LinkedPO.PPInvoiceOC.First().PPInvoice.AmountMXN;
                
            }



            //if (invoice.PPInvoice.PPInvoiceOC.Count > 1)
            //{
            //    decimal TotalPos = invoice.PPInvoice.PPInvoiceOC.Sum(a => a.PurchaseOrder.Total);
            //    decimal TotalPo = invoice.PurchaseOrder.Total;
            //    decimal TotalInvoice = invoice.PPInvoice.AmountMXN;
            //    _item.Total = ((TotalPo * TotalInvoice) / TotalPos);
            //}

            if (PI.PurchaseOrder.PurchaseOrderItem.Where(a => a.Hidden).Count() > 1)
            {
                decimal TotalCajas = PI.PurchaseOrder.PurchaseOrderItem.Where(a => a.Hidden).Sum(a => a.Quantity);
                _item.Total = ((PI.Quantity / TotalCajas) * _item.Total);
            }
            _item.UnitCost = _item.Total / PI.Quantity;
            _item.Total *= -1;

            _Ledger.Items.Add(_item);
            UnitCost = _item.UnitCost;
            return this;
        }



        public BuilderManifiestoLedger AddValeFromPicking2(Model.Vales vale, Model.PickingListItemLot PL)
        {

            LedgerItemVM _item = new LedgerItemVM
            {
                OperationId = vale.Id,
                FolioOperation = string.Format("{0}-{1}", vale.Folio.ToString("D4"), vale.ClassificationVale?.Name),
                TypeOperation = OperationManifiestoLedger.vale,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.vale),
                Customer = vale.Comments,
                DateOperation = vale.Created_Date,
                Quantity = 1,
                Percentage = false,
                UnitPrice = vale.Ammount * 1,
                SubGroupId = PL.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK,
                Total = vale.Ammount * -1,
                PaidManual = (vale.Status == Model.System.enums.Vale.StatusVale.Deposit),
                ValeStatus=vale.Status
            };

            if (PL.PickingListItem.PickingListItemLot.Count > 1)
            {
                decimal TotalLots = PL.PickingListItem.AssortedQuantity ?? 1;
                decimal CurrentLot = PL.Quantity;
                decimal ValeAmount = vale.Ammount;
                _item.Total = ((CurrentLot * ValeAmount) / TotalLots) * -1;
                _item.UnitPrice = _item.Total;
            }

            _Ledger.Items.Add(_item);
            return this;
        }

        public BuilderManifiestoLedger AddCreditNoteReturn(Model.CFDI_InvoiceItem invoiceItem, Model.PickingListItemLot PL, string PrefixCN, Model.Warehouse_Historical Historic, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO, decimal BoxAverangeWeight)
        {
            
            LedgerItemVM _item = new LedgerItemVM
            {
                TypeOperation = OperationManifiestoLedger.NotaCredito_Cliente,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.NotaCredito_Cliente),

                OperationId = invoiceItem.InvoiceId_FK,
                FolioOperation = string.Format("{0}{1}", PrefixCN, invoiceItem.Invoice.Folio),
                Customer=invoiceItem.Invoice.Customer.Name,

                ItemCode =invoiceItem.Article.Code,
                ItemId = invoiceItem.Article.Id,
                Item = invoiceItem.Article.Name,
                DateOperation =invoiceItem.Created_Date,
                

                GroupId = invoiceItem.Article.SubGroup.Cat_GroupId_FK,
                SubGroupId = invoiceItem.Article.Cat_SubgroupId_FK,
                SubGroup = invoiceItem.Article.SubGroup.Name,
                ThirdGroupId = invoiceItem.Article.Cat_ThirdGroupId_FK,

                UM = invoiceItem.Article.UnitOfMeasure.Code,
                UnitPrice = invoiceItem.UnitPrice,
                UnitCost = UnitCost,
                Total =Historic.Movement * invoiceItem.UnitPrice,
                Quantity=Historic.Movement
            };

            if (PL != null)
            {
               _item.UnitCost = PL.Warehouse_LotItem.Warehouse_Lot.UnitCost;
                _item.TotalCost = _item.UnitCost * _item.Quantity;
                _item.UnitCost *= -1;
                _item.TotalCost *=-1;
                
            }
            if (UMOriginalPO.Id != invoiceItem.Article.Cat_UnitOfMeasureId_FK)
            {


                //decimal BoxAverangeWeight = invoiceItem.Quantity / Historic.Movement;
                

                _item.UnitPrice = BoxAverangeWeight * invoiceItem.UnitPrice; //PL.PickingListItemManifiesto.BoxAverangeWeight * PL.PickingListItem.SaleItem.UnitPrice;
                _item.Total = _item.Quantity * _item.UnitPrice;
                _item.UM = UMOriginalPO.Code;
            }



            _item.Total *= -1;
            if (PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount != null &&
                                PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems.Any())
            {

                foreach (var Disccount in PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems)
                    _item.Discounts.Add(ProcessDiscountBySale(Disccount, _item.Total,true));
               

            }
          
            _Ledger.Items.Add(_item);
            return this;
        }
        private LedgerItemVM AddCreditNoteFinancial(Model.CFDI_Invoice CreditNote, Model.PickingListItemLot PL)
        {

            if (CreditNote.Id == 3491)
            {
                Console.WriteLine("lets go");

            }

            LedgerItemVM _item = new LedgerItemVM
            {
                OperationId = CreditNote.Id,
                FolioOperation = string.Format("{0}{1}", CreditNote.Company.CompanyStartFolio.PrefixCreditNote, CreditNote.Folio),
                TypeOperation = OperationManifiestoLedger.NotaCredito_Cliente,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.NotaCredito_Cliente),
                Customer = CreditNote.Customer.Name,
                DateOperation = CreditNote.Created_Date,
                Quantity = 1,
                Percentage = false,
                UnitPrice = CreditNote.Total,
                SubGroupId = PL.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK,
                Total = CreditNote.Total,
                PaidManual=true,
                CreditNoteFinancial_Provision= CreditNote.ApplyToProvision??false,
            };

            if (CreditNote.ApplyToProvision == true && PL.PickingListItem.PickingListItemLot.Count > 1)
            {
               
                    decimal TotalLots = PL.PickingListItem.AssortedQuantity ?? 1;
                    decimal CurrentLot = PL.Quantity;
                    decimal ValeAmount = CreditNote.Total;
                _item.Total = ((CurrentLot * ValeAmount) / TotalLots);// * -1;
                    _item.UnitPrice = _item.Total;
                                 
            }
            _item.UnitPrice *= -1;
            _item.Total *= -1;

            if (PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount != null &&
                                PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems.Any())
            {

                foreach (var Disccount in PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems)
                    _item.Discounts.Add(ProcessDiscountBySale(Disccount, _item.Total, true));


            }
            //_item.Total *= -1;
            return _item;
        }

        
        

        public ManifiestoLedgerVM Build()
        {
            return _Ledger;
        }

        private string GetStatusText(OperationManifiestoLedger Op)
        {
            
            switch (Op)
            {
                case OperationManifiestoLedger.OC:
                    return Resource.PurchaseOrder;
                case OperationManifiestoLedger.FacturaProveedor_Producto:
                    return   Resource.Invoice;
                case OperationManifiestoLedger.FacturaProveedor_Gasto:
                    return Resource.Expenses;
                case OperationManifiestoLedger.Venta:
                    return Resource.Sale;
                case OperationManifiestoLedger.Factura:
                    return Resource.Invoice;
                case OperationManifiestoLedger.FacturaPagada:
                    return "Factura pagada";
                case OperationManifiestoLedger.FacturaPagoParcial:
                    return "Factura pago parcial";
                case OperationManifiestoLedger.DescuentoPorCliente:
                    return Resource.Discount;
                case OperationManifiestoLedger.vale:
                    return "Vale";
                case OperationManifiestoLedger.NotaCredito_Cliente:
                case OperationManifiestoLedger.NotaCredito_Proveedor:
                    return Resource.CreditNote;
                case OperationManifiestoLedger.Ajuste:
                    return Resource.Adjustment;
                case OperationManifiestoLedger.Flete:
                    return "Flete"; ;
                default:
                    return "N/A";
            }
            
            }

        private LedgerItemVM PickinLotToProcess(Model.PickingListItemLot PL, decimal OriginalBoxWeight, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO)
        {
            LedgerItemVM _item = new LedgerItemVM
            {
                ItemCode = PL.PickingListItem.SaleItem.Article.Code,
                ItemId = PL.PickingListItem.SaleItem.Cat_ArticleId_FK,
                Item = PL.PickingListItem.SaleItem.Article.Name,
                DateOperation = PL.Created_Date,


                GroupId = PL.PickingListItem.SaleItem.Article.SubGroup.Cat_GroupId_FK,
                SubGroupId = PL.PickingListItem.SaleItem.Article.Cat_SubgroupId_FK,
                SubGroup = PL.PickingListItem.SaleItem.Article.SubGroup.Name,
                ThirdGroupId = PL.PickingListItem.SaleItem.Article.Cat_ThirdGroupId_FK,

                UM = PL.PickingListItem.SaleItem.Article.UnitOfMeasure.Code,
                UnitPrice = PL.PickingListItem.SaleItem.UnitPrice,
                //picking.PickingListItemLot.First().Warehouse_LotItem.Warehouse_Lot.UnitCost;
                UnitCost = UnitCost,
                Total = PL.Quantity * PL.PickingListItem.SaleItem.UnitPrice,
                QuantitySale = PL.Quantity
                //QuantitySale = PL.PickingListItem.SaleItem.Quantity

            };

            //if (PL.Warehouse_LotItem?.Warehouse_Lot?.UnitCost != null)
            //{
            //    _item.UnitCost = PL.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            //    UnitCost = _item.UnitCost;
            //}

            

            _item.Quantity = PL.Quantity;
            if (UMOriginalPO.Id != PL.PickingListItem.SaleItem.Cat_UnitOfMeasureId_FK)
            {
                _item.UM = UMOriginalPO.Code;
                    _item.UnitPrice = PL.PickingListItemManifiesto.BoxAverangeWeight * PL.PickingListItem.SaleItem.UnitPrice;
                    _item.Total = _item.Quantity * _item.UnitPrice;
                    
            }


            

            _item.TotalCost =_item.UnitCost * _item.Quantity;

            _item.CustomerProviderId = PL.PickingListItem.SaleItem.Sale.Cat_CustomerId_FK;
            
            _item.Customer = string.Format("{0} | {1}", PL.PickingListItem.SaleItem.Sale.Customer.Code, PL.PickingListItem.SaleItem.Sale.Customer.Name);
            _item.ShipTo = PL.PickingListItem.SaleItem.Sale.CustomerShipTo.Name;
            _item.LotItemId = PL.WHS_WarehouseLotItemId_FK;

            bool AddDiscountsByCustomer = PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount != null &&
                                PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems.Any();





            if (AddDiscountsByCustomer)
            {

                foreach (var Disccount in PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems)
                    _item.Discounts.Add(ProcessDiscountBySale(Disccount, _item.Total));
                    //_item.Discounts.Add(ProcessDiscountBySale(Disccount, PL, UnitCost, UMOriginalPO));
                    
                

            }

            if (PL.PickingListItem.CFDI_InvoiceItem!=null && PL.PickingListItem.CFDI_InvoiceItem.Count>0)
            {
                if(PL.PickingListItem.CFDI_InvoiceItem.First().Invoice != null)
                {
                    ITNS.ERP.Data.ERPContext dbCOntext = new Data.ERPContext();

                    foreach (var item in PL.PickingListItem.CFDI_InvoiceItem.First().Invoice.InvoiceRelationAP)
                    {
                          var CreditNote=  dbCOntext.CFDI_Invoice.Where(a => a.Id == item.InvoiceId_NC && 
                                                                             a.InvoiceStatusId_FK!=8 && 
                                                                             a.InvoiceStatusId_FK!=9 && 
                                                                             a.Cat_TypeInvoiceId_FK==2).FirstOrDefault();
                        if (CreditNote == null)
                            continue;

                     //Nota de credito financiera
                            _item.Discounts.Add(AddCreditNoteFinancial(CreditNote, PL));

                        
                    }
                }
                
                //
            }

            var Fletes = PL.PickingListItem.PickingList.PPInvoicePIK.Where(a => a.PPInvoice.PP_InvoiceStatusID_FK != 9);

            if (Fletes != null)
            {
                foreach(var flete in Fletes)
                    _item.Discounts.Add(ProcessFleteByPicking(flete,PL));
                
            }

           

            if (PL.PickingListItem.PickingList.Vales.Any())
            {
                foreach (var vale in PL.PickingListItem.PickingList.Vales.Where(a => a.Status != Model.System.enums.Vale.StatusVale.Rejected && a.Status != Model.System.enums.Vale.StatusVale.Canceled))
                    _item.Discounts.Add(ProcesValeByPLL(vale, PL));
            }


            return _item;
        }

        ///Lot from material conversion
        private LedgerItemVM PickinLotToProcess(Model.PickingListItemLot PL, decimal UnitCost, Model.UnitOfMeasure UMOriginalPO, Model.Warehouse_LotItem OriginalLot)
        {
            LedgerItemVM _item = new LedgerItemVM
            {
                ItemCode = OriginalLot.Warehouse_Lot.WarehouseItem.Article.Code,
                ItemId = OriginalLot.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK,
                Item = OriginalLot.Warehouse_Lot.WarehouseItem.Article.Name,
                DateOperation = PL.Created_Date,
                GroupId = OriginalLot.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK,
                SubGroupId = OriginalLot.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK,
                SubGroup = OriginalLot.Warehouse_Lot.WarehouseItem.Article.SubGroup.Name,
                ThirdGroupId = OriginalLot.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK,
                UM = OriginalLot.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code,
                UnitPrice = PL.PickingListItem.SaleItem.UnitPrice,
                UnitCost = UnitCost,//picking.PickingListItemLot.First().Warehouse_LotItem.Warehouse_Lot.UnitCost;
                Total = PL.Quantity * PL.PickingListItem.SaleItem.UnitPrice,
                QuantitySale = PL.PickingListItem.SaleItem.Quantity
            };


            //if (PL.Warehouse_LotItem?.Warehouse_Lot?.UnitCost != null)
            //{
            //    _item.UnitCost = PL.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            //    UnitCost = _item.UnitCost;
            //}

            

            _item.Quantity = PL.Quantity;

            if (UMOriginalPO.Id == PL.PickingListItem.SaleItem.Cat_UnitOfMeasureId_FK)
            {
                
                var ConversionData = PL.Warehouse_LotItem.TransformationMaterialItemLot
                          .SelectMany(a => a.TransformationMaterialItem.TransformationMaterial.TransformationMaterialItem);

                decimal TotalMP = ConversionData.Where(a => a.ItIsMaterialRaw == true).Sum(a => a.Quantity);
                decimal TotalPT = ConversionData.Where(a => a.ItIsMaterialRaw == false).Sum(a => a.Quantity);
                decimal Equivalencia = 1;
                decimal QtyLotMPConverted = OriginalLot.TransformationMaterialItemLot.Sum(a => a.Quantity);

                if (ConversionData.Where(a => a.ItIsMaterialRaw == true).Count() > 1)
                {
                    Equivalencia = QtyLotMPConverted / TotalMP;
                    _item.Quantity = Math.Round(PL.Quantity * Equivalencia);
                    _item.Total = _item.Quantity * PL.PickingListItem.SaleItem.UnitPrice;
                    _item.Quantity = QtyLotMPConverted;
                }
                else
                {
                    Equivalencia = TotalMP / TotalPT;
                    _item.Quantity = Math.Round(PL.Quantity * Equivalencia);
                    //_item.Total = _item.Quantity * PL.PickingListItem.SaleItem.UnitPrice;
                }


                

                _item.UnitPrice = _item.Total / QtyLotMPConverted;
               
            }
            else
            {

               
                    _item.UnitPrice = PL.PickingListItemManifiesto.BoxAverangeWeight * PL.PickingListItem.SaleItem.UnitPrice;
                    _item.Total = _item.Quantity * _item.UnitPrice;
            }

            _item.TotalCost = UnitCost * _item.Quantity;
            _item.CustomerProviderId = PL.PickingListItem.SaleItem.Sale.Cat_CustomerId_FK;
            _item.Customer = string.Format("{0} | {1}", PL.PickingListItem.SaleItem.Sale.Customer.Code, PL.PickingListItem.SaleItem.Sale.Customer.Name);
            _item.ShipTo = PL.PickingListItem.SaleItem.Sale.CustomerShipTo.Name;
            _item.LotItemId = PL.WHS_WarehouseLotItemId_FK;

            if (PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount != null &&
                                PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems.Any())
            {

                foreach (var Disccount in PL.PickingListItem.SaleItem.Sale.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems)
                    _item.Discounts.Add(ProcessDiscountBySale(Disccount, _item.Total));
                //_item.Discounts.Add(ProcessDiscountBySale(Disccount, PL, UnitCost, UMOriginalPO));
            }

            if (PL.PickingListItem.CFDI_InvoiceItem != null && PL.PickingListItem.CFDI_InvoiceItem.Count > 0)
            {
                if (PL.PickingListItem.CFDI_InvoiceItem.First().Invoice != null)
                {
                    ITNS.ERP.Data.ERPContext dbCOntext = new Data.ERPContext();
                    foreach (var item in PL.PickingListItem.CFDI_InvoiceItem.First().Invoice.InvoiceRelationAP)
                    {
                        //var CreditNote = dbCOntext.CFDI_Invoice.Where(a => a.Id == item.InvoiceId_NC).FirstOrDefault();
                        var CreditNote = dbCOntext.CFDI_Invoice.Where(a => a.Id == item.InvoiceId_NC &&
                                                                           a.InvoiceStatusId_FK != 8 &&
                                                                           a.InvoiceStatusId_FK != 9 &&
                                                                           a.Cat_TypeInvoiceId_FK == 2).FirstOrDefault();
                        if (CreditNote == null)
                            continue;

                        //Nota de credito financiera
                        //_item.Discounts.Add(AddCreditNoteFinancial(CreditNote, PL));
                        //Nota de credito financiera
                        _item.Discounts.Add(AddCreditNoteFinancial(CreditNote, PL));

                    }
                }

                //
            }

            var Fletes = PL.PickingListItem.PickingList.PPInvoicePIK.Where(a => a.PPInvoice.PP_InvoiceStatusID_FK != 9);

            if (Fletes != null)
            {
                foreach (var flete in Fletes)
                    _item.Discounts.Add(ProcessFleteByPicking(flete,PL));

            }

            if (PL.PickingListItem.PickingList.Vales.Any())
            {
                foreach (var vale in PL.PickingListItem.PickingList.Vales.Where(a => a.Status != Model.System.enums.Vale.StatusVale.Rejected && a.Status != Model.System.enums.Vale.StatusVale.Canceled))
                    _item.Discounts.Add(ProcesValeByPLL(vale, PL));
            }

            return _item;
        }
        private LedgerItemVM ProcessDiscountBySale(Model.Sale_ManifiestoDiscountItems disccount, decimal TotalInvoice, bool FromCreditNote=false)
        {
            LedgerItemVM _item = new LedgerItemVM
            {
                OperationId=disccount.Cat_DiscountId_FK,
                TypeOperation = OperationManifiestoLedger.DescuentoPorCliente,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.DescuentoPorCliente),
                Customer = disccount.Discounts.Name,
                DateOperation = disccount.Created_Date,
                Quantity = disccount.Value,
                Percentage = disccount.Percentage,
                UnitPrice = disccount.Value,
                ThirdGroupId = disccount.Sale_ManifiestoDiscount.SA_SaleId_FK,//PL.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK
            };

            decimal TotalItemFromPL = TotalInvoice;

            //TotalItemFromPL = PL.Quantity * PL.PickingListItem.SaleItem.UnitPrice;


            if (_item.Percentage)
                _item.Total = ((disccount.Value / 100) * TotalItemFromPL);
            else
                _item.Total = 000;

            
            if (FromCreditNote == true || TotalInvoice>0)//se usara para pasarlo a positivo
                _item.Total *= -1;



            return _item;

        }
        private LedgerItemVM ProcessFleteByPicking(Model.PPInvoicePIK Flete, Model.PickingListItemLot PL)
        {
            decimal TotalTaxes = Flete.PPInvoice.PPTaxs
                                                  ?.Sum(a => a.Total) ?? 0;
            decimal TotalInvoice = Flete.PPInvoice.Amount - TotalTaxes;

            LedgerItemVM _item = new LedgerItemVM
            {
                OperationId = Flete.PP_InvoiceId_FK,
                FolioOperation = Flete.PPInvoice.InvoiceFolio,
                TypeOperation = OperationManifiestoLedger.Flete,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.Flete),
                PaidManual = (Flete.PPInvoice.PP_InvoiceStatusID_FK == 5),
                Customer = Flete.PPInvoice.ProviderName,
                DateOperation = Flete.PPInvoice.Created_Date,
                Quantity = 1,
                Percentage = false,
                UnitPrice = 1,
                Total = TotalInvoice / Flete.PPInvoice.PPInvoicePIK.Count(),
                ThirdGroupId = Flete.PP_InvoiceId_FK,
            };
            
         

            var Pickinlists = Flete.PPInvoice.PPInvoicePIK.Select(a => a.PickingList);

            var Items = Pickinlists.SelectMany(a => a.PickingListItem);
            var TotalKg = Items.Sum(a => a.PickingListItemManifiesto.Sum(b => b.NetWeight));

            decimal Totalcjas = Items.Sum(a => a.AssortedQuantity)??0;

            var KgPromedio = TotalKg / Totalcjas;

            decimal _TotalCajas = PL.Quantity * KgPromedio;
            decimal PorcentajeCosto = _TotalCajas / TotalKg;
            _item.Total = TotalInvoice * PorcentajeCosto; //Flete.PPInvoice.Amount * PorcentajeCosto;



            // decimal CostoUnitarioF = Flete.PPInvoice.Amount / (TotalKg==0?1:TotalKg);
            //var QtyLot= PL.PickingListItem.PickingListItemLot.Sum(a => a.Quantity);
            //decimal PercentageBox = PL.Quantity / QtyLot;

            // decimal KgEquivalentes = PL.PickingListItemManifiesto.NetWeight * PercentageBox;
            // _item.Total = KgEquivalentes * CostoUnitarioF;





            _item.Total *= -1;
           
            return _item;

        }

        private LedgerItemVM ProcesValeByPLL(Model.Vales vale, Model.PickingListItemLot PL)
        {

            //LedgerItemVM _item = new LedgerItemVM
            //{
            //    OperationId = vale.Id,
            //    FolioOperation = vale.Folio.ToString("D4"),
            //    TypeOperation = OperationManifiestoLedger.vale,
            //    TypeOperationTxt = GetStatusText(OperationManifiestoLedger.vale),
            //    Customer = vale.Comments,
            //    DateOperation = vale.Created_Date,
            //    Quantity = 1,
            //    Percentage = false,
            //    UnitPrice = vale.Ammount,
            //    SubGroupId = PL.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK,
            //    Total = vale.Ammount,
            //    PaidManual = (vale.Status == Model.System.enums.Vale.StatusVale.Deposit)
            //};

            //if (PL.PickingListItem.PickingListItemLot.Count > 1)
            //{
            //    decimal TotalLots = PL.PickingListItem.AssortedQuantity ?? 1;
            //    decimal CurrentLot = PL.Quantity;
            //    decimal ValeAmount = vale.Ammount;
            //    _item.Total = ((CurrentLot * ValeAmount) / TotalLots) * -1;
            //    _item.UnitPrice = _item.Total;
            //}
            //else
            //{
            //    _item.UnitPrice *= -1;
            //    _item.Total *= -1;
            //}


            //decimal TotalItemFromPL;

            //TotalItemFromPL = PL.Quantity * PL.PickingListItem.SaleItem.UnitPrice;


            LedgerItemVM _item = new LedgerItemVM
            {
                OperationId = vale.Id,
                FolioOperation = string.Format("{0}-{1}", vale.Folio.ToString("D4"), vale.ClassificationVale?.Name),
                TypeOperation = OperationManifiestoLedger.vale,
                TypeOperationTxt = GetStatusText(OperationManifiestoLedger.vale),
                Customer = vale.Comments,
                DateOperation = vale.Created_Date,
                Quantity = 1,
                Percentage = false,
                UnitPrice = vale.Ammount * 1,
                SubGroupId = PL.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK,
                Total = vale.Ammount * -1,
                PaidManual = (vale.Status == Model.System.enums.Vale.StatusVale.Deposit),
                ValeStatus = vale.Status
            };

            if (PL.PickingListItem.PickingListItemLot.Count > 1)
            {
                decimal TotalLots = PL.PickingListItem.AssortedQuantity ?? 1;
                decimal CurrentLot = PL.Quantity;
                decimal ValeAmount = vale.Ammount;
                _item.Total = ((CurrentLot * ValeAmount) / TotalLots) * -1;
                _item.UnitPrice = _item.Total;
            }




            return _item;

        }
    }
}