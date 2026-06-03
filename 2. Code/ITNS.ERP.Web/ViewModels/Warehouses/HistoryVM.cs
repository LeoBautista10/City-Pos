using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class HistoryVM 
    {
        public int? Id { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string TypeMovement { get; set; }
        public int TypeMovementId { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public string UnitOfMeasure { get; set; }
        public int Folio { get; set; }
        public int Lot { get; set; }
        public DateTime Date { get; set; }
        public decimal Inicial { get; set; }
        public decimal Movement { get; set; }
        public decimal Balance { get; set; }
        public decimal GeneralInitial { get; set; }
        public decimal GeneralBalance { get; set; }
        public decimal CurrentAverageCost { get; set; }
        public decimal NewAverageCost { get; set; }
        public decimal SpecificCost { get; set; }
        public string UserThatCreate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UserThatModify { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? PoId { get; set; }
        public string PO { get; set; }
        public int OperationId { get; set; }
        public decimal Total { get; set; }
        public string Group { get; set; }
        public string Subgroup { get; set; }
        public bool HasLotOfItems { get; set; }
        public string Ubication { get; set; }
        public string NoSerie { get; set; }
        public int? Warehouse_HistoricalId { get; set; }
        public DateTime DateAlta { get; set; }
        public string ItemDescriptionAnalisis { get; set; }
        public decimal Saldos { get; set; }
        public decimal SaldosGral { get; set; }
        public string Comments { get; set; }
        public bool IsCounting { get; set; }
        public HistoryVM(Warehouse_Historical wh)
        {

            Company _Company = null;

            this.Warehouse_HistoricalId = wh.Id;
            this.OperationId = wh.OperationId;
            this.Ubication = wh.Ubication;
            this.CreatedDate = wh.Created_Date;//for history/kardex 2
            this.UserThatCreate = wh.User_Create.FullName;

            if (wh.Modified_Date != null)
                this.ModifiedDate = wh.Modified_Date;//for history/kardex 2

            if (wh.Modified_User != null)
                this.UserThatModify = wh.User_Modify.FullName;

            this.Date = wh.Created_Date;
            this.Inicial = wh.Initial;
            this.Movement = wh.Movement;
            this.Balance = wh.Balance;
            
            this.GeneralInitial = wh.GeneralInitial;
            this.GeneralBalance = wh.GeneralBalance;
            this.CurrentAverageCost = wh.CurrentAverageCost;
            this.NewAverageCost = wh.NewAverageCost;
            this.TypeMovementId = wh.Sys_HistoricalTypeMovementId_FK;

            if (wh.Warehouse_LotItem != null)
            {
                var LotItemOriginal = Utilities.GetLotItemParent(wh.Warehouse_LotItem);
                _Company = wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company;

                this.NoSerie = wh.Warehouse_LotItem.NoSerie;
                

                this.Id = wh.WHS_WarehouseLotItemId_FK;
                this.WarehouseId = wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
                this.Warehouse = string.Format("{0} | {1}"
                    , wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code
                    , wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name
                    );
                this.ArticleId = wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
               

                this.Article = string.Format("{0} | {1}"
                    , wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                    , wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                    );

                var ArticleData = wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article;

                this.ItemDescriptionAnalisis = string.Format("{0}-{1}/",ArticleData.Code, ArticleData.GetFullName_POSAnalisis);

                this.HasLotOfItems = wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Lot;
                this.Group = wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Name;
                this.Subgroup = wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Name;


                this.UnitOfMeasure = string.Format("{0} | {1}"
                    , wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code
                    , wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Name);
                this.Folio = LotItemOriginal.Folio;
                this.Lot = LotItemOriginal.Warehouse_Lot.Lot;//wh.Warehouse_LotItem.Warehouse_Lot.Lot;
                
                this.TypeMovement = string.Format("{0}{1}"


                    , wh.HistoricalTypeMovement.Code
                    , wh.Folio
                    );
                this.SpecificCost = wh.Warehouse_LotItem.Warehouse_Lot.UnitCost;
                this.Total = 0;

                this.PO = string.Format("{0}{1}", wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixPurchaseOrder,
                    (LotItemOriginal.ReceptionItem.Count > 0 ? LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio.ToString() : ""));
                this.PoId = (LotItemOriginal.ReceptionItem.Count > 0 ? LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);


                if (TypeMovementId == 3)
                {
                    this.SpecificCost = LotItemOriginal.Warehouse_Lot.UnitCost;
                    /////////(LotItemOriginal.ReceptionItem.Count > 0 ? LotItemOriginal.ReceptionItem.FirstOrDefault().PurchaseOrderItem.UnitCost * LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.ExchangeRate : wh.Warehouse_LotItem.Warehouse_Lot.UnitCost);

                    //int ReceptionId =wh.OperationId wh.Warehouse_LotItem.ReceptionItem.FirstOrDefault().RE_ReceptionId_FK;// LotItemOriginal.ReceptionItem.Count > 0 ? LotItemOriginal.ReceptionItem.FirstOrDefault().RE_ReceptionId_FK:0;
                    //if (wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.SyncPOL.Any(s => s.ReferenceId == ReceptionId && s.Sys_PolicyProcessTypeId_FK == 120))
                    if (wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.SyncPOL.Any(s => s.ReferenceId == wh.OperationId && s.Sys_PolicyProcessTypeId_FK == 120))
                    {
                        this.Total = this.Movement * this.SpecificCost;
                    }
                    if (wh.Warehouse_LotItem.ReceptionItem.Count > 0)
                    {
                        this.PO = string.Format("{0}{1}",
                        wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixPurchaseOrder,
                        wh.Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio
                        );
                        this.PoId = wh.Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PO_PurchaseOrderId_FK;
                    }
                    
                }

                if (TypeMovementId == 9 && wh.Warehouse_LotItem.TransformationMaterialItemLot.Count() != 0 && LotItemOriginal.ReceptionItem.Count == 0)
                {
                    var WITEM = wh.Warehouse_LotItem.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                    var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                    var LotItemOriginal2 = Utilities.GetLotItemParent(WI);
                    //this.PO = wh.Warehouse_LotItem.TransformationMaterialItemLot.FirstOrDefault().TransformationMaterialItem.Comments;

                    this.PO = wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixPurchaseOrder+(LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio.ToString() : "");
                    this.PoId = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                }

            }else
            {
                ///Aqui solo deben entrar los productos de servicio

                if (wh.WarehouseItem != null)
                {
                     _Company = wh.WarehouseItem.Warehouse.Company;

                    this.NoSerie = "";


                    this.Id = wh.WHS_WarehouseItemId_FK;
                    this.WarehouseId = wh.WarehouseItem.WHS_WarehouseId_FK;

                    this.Warehouse = string.Format("{0} | {1}"
                        , wh.WarehouseItem.Warehouse.Code
                        , wh.WarehouseItem.Warehouse.Name
                        );
                    this.ArticleId = wh.WarehouseItem.Cat_ArticleId_FK;
                    this.Article = string.Format("{0} | {1}"
                        , wh.WarehouseItem.Article.Code
                        , wh.WarehouseItem.Article.Name
                        );

                    this.HasLotOfItems = false;
                    this.Group = wh.WarehouseItem.Article.SubGroup.Group.Name;
                    this.Subgroup = wh.WarehouseItem.Article.SubGroup.Name;


                    this.UnitOfMeasure = string.Format("{0} | {1}"
                        , wh.WarehouseItem.Article.UnitOfMeasure.Code
                        , wh.WarehouseItem.Article.UnitOfMeasure.Name);
                    this.Folio =0;
                    this.Lot = 0;

                    this.TypeMovement = string.Format("{0}{1}"


                        , wh.HistoricalTypeMovement.Code
                        , wh.Folio
                        );
                    this.SpecificCost = this.NewAverageCost;
                    this.Total = 0;
                  
                }


            }

            switch (TypeMovementId)
            {
                case 1:
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixPickingList, wh.Folio);
                    this.Comments = wh.ExtraInfo;
                    break;
                case 2:
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixInvoice, wh.Folio);
                    break;
                case 3:                    
                    this.TypeMovement = string.Format("{0}{1}", wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixReception, wh.Folio);
                    if (string.IsNullOrEmpty(this.NoSerie))
                        this.NoSerie = wh.ExtraInfo;
                    
                    break;
                case 4:
                    this.Total = this.Movement * this.NewAverageCost;
                    var ajs = _Company.Adjust.Where(a => a.Id == wh.OperationId).FirstOrDefault();
                    if (ajs == null)
                    {
                        this.TypeMovement = _Company.CompanyStartFolio.PrefixAdjust + (wh.Folio == 0 ? wh.OperationId.ToString() : wh.Folio.ToString());
                        break;
                    }
                    string Folio = (ajs.InventoryCount == null ? (wh.Folio==0?ajs.Folio: wh.Folio ): ajs.InventoryCount.Inventory.Folio).ToString();
                   
                    if (ajs.InventoryCount != null)
                    {

                        if (ajs.InventoryCount.Inventory.Sys_TypeInventoryId_FK == 5)
                        {
                            Folio = "2" + ajs.InventoryCount.Inventory.Warehouse.Code + ajs.InventoryCount.Inventory.Folio.ToString("D6");
                            this.OperationId = ajs.InventoryCount.Inventory.Id; 

                        }
                        else
                        {
                            Folio = "1" + ajs.InventoryCount.Inventory.Warehouse.Code + ajs.InventoryCount.Inventory.Folio.ToString("D6");
                            this.OperationId = ajs.InventoryCount.Inventory.Id;
                        }
                    }
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixAdjust, Folio); 
                    break;
                case 5:
                    this.Total = this.Movement * this.NewAverageCost;
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixTransferWarehouse, wh.Folio);
                    this.Comments = wh.ExtraInfo;
                    break;
                case 6:
                    this.Total = this.Movement * this.NewAverageCost;
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixDocumentWarehouse, wh.Folio);
                    break;
                case 7:
                    this.Total = this.Movement * this.NewAverageCost;
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixReturnDocumentWarehouse, wh.Folio);
                    break;
                case 8:
                    this.Total = this.Movement * this.SpecificCost;
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixFinishedProduct, wh.Folio);
                    break;
                case 9:
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixConvertMP, wh.Folio);
                    break;
                case 11:
                    this.Total = this.Movement * this.NewAverageCost;
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixCreditNote, wh.Folio);
                    if (_Company.CompanySystemAlteration.DefaultLanguaje == Model.System.enums.Languages.en_us)
                    {
                        this.Comments = wh.Warehouse_LotItem?.CFDI_CreditNoteExtraInfo?
                            .Select(x => x?.CFDI_InvoiceItem?.Observations)
                            .FirstOrDefault(x => !string.IsNullOrEmpty(x));
                    }

                    break;
            

                case 17:
                    // this.Total = this.Movement * this.NewAverageCost;
                    this.TypeMovement = string.Format("{0}{1}", _Company.CompanyStartFolio.PrefixMassTransfer, wh.Folio
                    );
                    break;
                case 13:
                    this.Total = this.Movement * this.NewAverageCost;
                    break;

                case 20://Punto de venta
                    this.TypeMovement = string.Format("{0}{1}", "POS", wh.ExtraInfo);
                    break;
            }
            this.Saldos = Balance * NewAverageCost;
            this.SaldosGral = GeneralBalance  *NewAverageCost;
            this.IsCounting = wh.Warehouse_LotItem.Adjust.Any(c => c.Inv_InventoryCountId_Fk!=null);
        }

        public HistoryVM(Warehouse_Reserved_Historical wrh)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(wrh.Warehouse_Reserved.Warehouse_LotItem);

            ////se add rq 28
            this.NoSerie = wrh.Warehouse_Reserved.Warehouse_LotItem.NoSerie;
            this.DateAlta = wrh.Warehouse_Reserved.Warehouse_LotItem.Created_Date;
            ////
            this.Id = wrh.Warehouse_Reserved.WHS_WarehouseLotItemId_FK;
            this.WarehouseId = wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}"
                , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code
                , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name
                );
            this.ArticleId = wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}"
                , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );
            this.UnitOfMeasure = string.Format("{0} | {1}"
                , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code
                , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Name);
            this.Folio = LotItemOriginal.Folio;
            this.Lot = wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.Date = wrh.Created_Date;
            this.Inicial = wrh.Initial;
            this.Movement = wrh.Movement;
            this.Balance = wrh.Balance;
            //this.GeneralInitial = wrh.GeneralInitial;
            //this.GeneralBalance = wrh.GeneralBalance;
            //this.CurrentAverageCost = wrh.CurrentAverageCost;
            //this.NewAverageCost = wrh.NewAverageCost;

            this.TypeMovement = string.Format("{0}{1}"
                , wrh.HistoricalTypeMovement.Code
                , wrh.Folio
                );

            switch (wrh.Sys_HistoricalTypeMovementId_FK)
            {
                case 1:
                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixPickingList
                        , wrh.Folio
                        );
                    break;
                case 2:
                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixInvoice
                        , wrh.Folio
                        );
                    break;
                case 3:
                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixReception
                        , wrh.Folio
                        );
                    break;
                case 4:

                    var ajs = wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.Adjust.Single(a => a.Id == wrh.OperationId);
                    string Folio = ajs.InventoryCount == null ? wrh.Folio : ajs.InventoryCount.Inventory.Folio+""; 
                    if (ajs.InventoryCount != null)
                    {

                        if (ajs.InventoryCount.Inventory.Sys_TypeInventoryId_FK == 5)
                        {
                            Folio = "2" + ajs.InventoryCount.Inventory.Warehouse.Code + ajs.InventoryCount.Inventory.Folio.ToString("D6");
                            this.OperationId = ajs.InventoryCount.Inventory.Id;
                        }
                        else
                        {
                            Folio = "1" + ajs.InventoryCount.Inventory.Warehouse.Code + ajs.InventoryCount.Inventory.Folio.ToString("D6");
                            this.OperationId = ajs.InventoryCount.Inventory.Id;
                        }
                    }

                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixAdjust
                        , Folio
                        );
                    break;
                case 5:
                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixTransferWarehouse
                        , wrh.Folio
                        );
                    break;
                case 6:
                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixDocumentWarehouse
                        , wrh.Folio
                        );
                    break;
                case 7:
                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixReturnDocumentWarehouse
                        , wrh.Folio
                        );
                    break;
                case 8:
                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixFinishedProduct
                        , wrh.Folio
                        );
                    break;
                case 9:
                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixConvertMP
                        , wrh.Folio
                        );
                    break;
                case 11:
                    this.TypeMovement = string.Format("{0}{1}"
                        , wrh.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixCreditNote
                        , wrh.Folio
                        );
                    break;
                case 20://Punto de venta
                    this.TypeMovement = string.Format("{0}{1}", "POS", wrh.Folio);
                    break;
            }
        }


        public HistoryVM(CFDI_InvoiceItem wh)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
            this.OperationId = wh.Id;

            this.Id = wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Id;
            this.WarehouseId = wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}"
                , wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code
                , wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name
                );
            this.ArticleId = wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}"
                , wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                , wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );

            this.CreatedDate = wh.Created_Date;//for history/kardex 2
            this.UserThatCreate = "";// wh.User_Create.FullName;

            if (wh.Modified_Date != null)
                this.ModifiedDate = wh.Modified_Date;//for history/kardex 2

            if (wh.Modified_User != null)
                this.UserThatModify = "";// wh.User_Modify.FullName;

            this.UnitOfMeasure = string.Format("{0} | {1}"
                , wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code
                , wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Name);
            this.Folio = LotItemOriginal.Folio;
            this.Lot = LotItemOriginal.Warehouse_Lot.Lot;//wh.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.NoSerie = LotItemOriginal.NoSerie;
            this.Ubication = LotItemOriginal.Warehouse_Ubication==null?"":(LotItemOriginal.Warehouse_Ubication.Ubication_X+ LotItemOriginal.Warehouse_Ubication.Ubication_Y+ LotItemOriginal.Warehouse_Ubication.Ubication_Z);
            this.Date = wh.Created_Date;
            this.Inicial = 0;// wh.Initial;
            this.Movement = wh.Quantity;


            if (wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.BoxAverangeWeight > 0 && wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.BoxAverangeWeight != null)
            {
                var total = wh.PickingListItem.PickingListItemLot
                                        .Sum(x => x.Quantity);

                this.Movement = total;

            }
            else
            {
                this.Movement = wh.Quantity;
            }


            this.Balance = 0;// wh.Balance;
            this.GeneralInitial = 0;// wh.GeneralInitial;
            this.GeneralBalance = 0;//  wh.GeneralBalance;
            this.CurrentAverageCost = wh.AverageCost;
            this.NewAverageCost = wh.AverageCost;
            this.TypeMovementId = 2;// wh.Sys_HistoricalTypeMovementId_FK;
            this.TypeMovement =   string.Format("{0}{1}"
                , "FAC"
                , wh.Invoice.Folio
                );
            this.OperationId = wh.InvoiceId_FK;
            this.SpecificCost = wh.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.UnitCost;
            this.Total = 0;
            switch (TypeMovementId)
            { 
                case 2:
                    this.Total = this.Movement * this.NewAverageCost *-1;
                    this.TypeMovement = string.Format("{0}{1}"
                        , wh.Invoice.Company.CompanyStartFolio.PrefixInvoice
                        , wh.Invoice.Folio
                        );
                    break;
                
            }

            this.PO = (LotItemOriginal.ReceptionItem.Count > 0 ? LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio.ToString() : "");
            this.PoId = (LotItemOriginal.ReceptionItem.Count > 0 ? LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);

        }

        public HistoryVM() { }
    }
}