using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public class InventoryArticleVM
    {

        public int? Id { get; set; }
        public int InventoryId { get; set; }
        public string Warehouse { get; set; }
        public DateTime Date { get; set; }
        public int ArticleId { get; set; }
        public string Code { get; set; }
        public string Article { get; set; }
        public string ArticleDescription { get; set; }
        public string UM { get; set; }
        public int Lot { get; set; }
        public string Shelf { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal CurrentQuantity { get; set; }

        public int? LotItemFolio { get; set; }
        public int LotItemFolio_Parent { get; set; }
        public DateTime? ExpireDate { get; set; }
        public decimal? Height { get; set; }
        public decimal? HeightRemaining { get; set; }

        public string LineProduct { get; set; }
        public string LineProduct2 { get; set; }
        public string LineProduct3 { get; set; }
        public decimal UltimatePrice { get; set; }
        public string Serie { get; set; }

        public bool? BitAudit { get; set; }

      

        public int GroupId { get; set; }
        public string Group { get; set; }
        public bool GroupAudit { get; set; }
        public int SubgroupId { get; set; }
        public string Subgroup { get; set; }
        public bool SubGroupAudit { get; set; }

        public decimal? Count { get; set; }


        public decimal? Missing { get; set; }
        public decimal? Spare { get; set; }
        public decimal? MissingMoney { get; set; } = 0;
        public decimal? SpareMoney { get; set; } = 0;
        public int TrafficLightCount { get; set; }
        public int? Group3Id { get; set; }
        public int? WarehouseItemId { get; set; }
        public bool IsSerie { get; set; }
        public bool GroupPreInventory { get; set; }
        public bool SubGroupPreInventory { get; set; }
        public int?  DayGroupId { get; set; }
        public int? DaySubGroupId { get; set; }
        public string DayNameGroup { get; set; }
        public string DayNameSubGroup { get; set; }
        public int? Warehouse_LotItem_Id{ get; set; }
        public string ArticleName { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal Merma { get; set; }
        public decimal MissingCKT { get; set; }
        public decimal QuantityReport { get; set; }
        public bool? SeriesFoundInAnotherWarehouse { get; set; }


        public InventoryArticleVM(InventoryItem ii)
        {
            this.Id = ii.Id;
            this.InventoryId = ii.Inv_InventoryId_FK;
            this.Warehouse = ii.Inventory.Warehouse.Name;
            this.Date = ii.Created_Date;
            this.SeriesFoundInAnotherWarehouse = ii.SeriesFoundInAnotherWarehouse;
            if (ii.WarehouseItem == null)
            {
                this.Warehouse_LotItem_Id = ii.WHS_WarehouseLotItem_OriginalId_FK;
                this.IsSerie = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Serialized;
                this.ArticleId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
                this.Article = string.Format("{0} | {1}"
                    , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Code
                    , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Name
                    );
                ArticleName = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Name;
                this.Code = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Code;
                this.ArticleDescription = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Description;
                this.UM = string.Format("{0} | {1}"
                    , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code
                    , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Name
                    );
                this.Brand = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Cat_Brand?.Name;
                this.Model = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Classification_2?.Name;
                this.Lot = ii.Warehouse_LotItem_Parent.Warehouse_Lot.Lot;
                this.Shelf = ii.Warehouse_LotItem_Parent.Shelf;
                this.UnitPrice = ii.Warehouse_LotItem_Parent.Warehouse_Lot.UnitCost;
                this.Quantity = ii.Warehouse_LotItem_Parent.Quantity;

                var LotItems = Utilities.GetLotItemChildrens(ii.Warehouse_LotItem_Parent, ii.Inventory.WHS_WarehouseId_FK);
                this.CurrentQuantity = LotItems.Sum(a => a.CurrentQuantity + (a.Warehouse_Reserved == null ? 0 : a.Warehouse_Reserved.Quantity));
                //this.CurrentQuantity = ii.CurrentQuantity;

                this.LotItemFolio = ii.Warehouse_LotItem_Parent.Folio;
                this.LotItemFolio_Parent = ii.Warehouse_LotItem_Parent.Folio;
                this.ExpireDate = ii.Warehouse_LotItem_Parent.ExpireDate;

                this.LineProduct = string.Format("{0}", ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Name);

                this.LineProduct2 = string.Format("{0}", ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Name);

                this.LineProduct3 = string.Format("{0}", ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.ThirdGroup?.Name);

                //this.UltimatePrice = ii.Warehouse_LotItem_Parent?.ReceptionItem.FirstOrDefault()?.PurchaseOrderItem?.UnitCost ?? 0;

                //this.UltimatePrice = ii.WarehouseItem.Warehouse.PriceList.PriceListItems.Where(a => a.Cat_ItemId_FK == ii.WarehouseItem.Cat_ArticleId_FK).FirstOrDefault()?.Price ?? ii.WarehouseItem.Article.AverageCost??0;


                int? PriceListId = ii.Inventory.Warehouse.Cat_PriceListId_FK;

                var priceListItem = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.PriceListItems.FirstOrDefault(pli => pli.Cat_PriceListId_FK == PriceListId);



                //this.UltimatePrice = priceListItem != null? priceListItem.Price: (ii.Warehouse_LotItem_Parent?.ReceptionItem
                //    .OrderByDescending(item => item.Created_Date)
                //    .FirstOrDefault()?.PurchaseOrderItem?.UnitCost?? ii.WarehouseItem.Article.AverageCost);
                this.UltimatePrice = priceListItem != null
                 ? priceListItem.Price
                 : (ii.Warehouse_LotItem_Parent?.ReceptionItem
                 .OrderByDescending(reception => reception.Created_Date)
                 .FirstOrDefault()?.PurchaseOrderItem?.UnitCost
                 ?? ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.AverageCost);




                this.Serie = ii.Warehouse_LotItem_Original.NoSerie;

                this.BitAudit = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Auditoria;

                WarehouseItemId = ii.WHS_WarehouseItemId_FK;
                this.GroupPreInventory = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.PreInventory;
                this.DayGroupId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.GroupDays?.Id;
                this.SubGroupPreInventory = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.PreInventory;
                this.DaySubGroupId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.GroupDays?.Id;
                this.DayNameGroup = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.GroupDays?.Name;
                this.DayNameSubGroup= ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.GroupDays?.Name;

            }
            else
            {
                this.ArticleId =ii.WarehouseItem.Cat_ArticleId_FK;
                this.IsSerie = ii.WarehouseItem.Article.Serialized;
                this.Code = ii.WarehouseItem.Article.Code;
                this.Article = string.Format("{0} | {1}"
                    , ii.WarehouseItem.Article.Code
                    , ii.WarehouseItem.Article.Name
                    );
                this.ArticleName = ii.WarehouseItem.Article.Name;
                this.ArticleDescription = ii.WarehouseItem.Article.Description;
                this.UM = string.Format("{0} | {1}"
                    , ii.WarehouseItem.Article.UnitOfMeasure.Code
                    , ii.WarehouseItem.Article.UnitOfMeasure.Name
                    );
                this.Brand = ii.WarehouseItem.Article.Cat_Brand?.Name;
                this.Model = ii.WarehouseItem.Article.Classification_2?.Name;
                this.UnitPrice = ii.WarehouseItem.Article.AverageCost;
                this.Quantity = ii.WarehouseItem.Quantity;

                //var LotItems = Utilities.GetLotItemChildrens(ii.Warehouse_LotItem_Parent, ii.Inventory.WHS_WarehouseId_FK);
                this.CurrentQuantity = ii.WarehouseItem.Quantity; ;//LotItems.Sum(a => a.CurrentQuantity + (a.Warehouse_Reserved == null ? 0 : a.Warehouse_Reserved.Quantity));

                if (this.IsSerie && !ii.IsAddSerie)
                {
                    //this.CurrentQuantity = ii.Warehouse_LotItem_Original.CurrentQuantity;
                    //this.Serie = ii.Warehouse_LotItem_Original.NoSerie;
                    if (ii.Warehouse_LotItem_Original != null)
                    {
                        this.CurrentQuantity = ii.Warehouse_LotItem_Original.CurrentQuantity;
                        this.Serie = ii.Warehouse_LotItem_Original.NoSerie;
                        this.Count = ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK && a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_OriginalId_FK).FirstOrDefault()?.Count1 ?? null;
                        this.Merma = ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK && a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_OriginalId_FK).FirstOrDefault()?.Amount_DefectiveItem ?? 0;
                        this.Warehouse_LotItem_Id = ii.WHS_WarehouseLotItem_OriginalId_FK;

                        this.UltimatePrice = ii.Inventory.InventoryCount
                                   .FirstOrDefault(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK
                                   && a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_OriginalId_FK)
                                   ?.Price ?? 0;
                    }

                }

                //this.LotItemFolio = ii.Warehouse_LotItem_Parent.Folio;
                //this.LotItemFolio_Parent = ii.Warehouse_LotItem_Parent.Folio;
                //this.ExpireDate = ii.Warehouse_LotItem_Parent.ExpireDate;

                this.LineProduct = string.Format("{0}", ii.WarehouseItem.Article.SubGroup.Group.Name);

                this.LineProduct2 = string.Format("{0}", ii.WarehouseItem.Article.SubGroup.Name);

                this.LineProduct3 = string.Format("{0}", ii.WarehouseItem?.Article?.ThirdGroup?.Name);

                int? PriceListId = ii.Inventory.Warehouse.Cat_PriceListId_FK;

                var priceListItem = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.PriceListItems.FirstOrDefault(pli => pli.Cat_PriceListId_FK == PriceListId);

                this.UltimatePrice = priceListItem != null
                                ? priceListItem.Price
                                : (ii.Warehouse_LotItem_Parent?.ReceptionItem
                                .OrderByDescending(reception => reception.Created_Date)
                                .FirstOrDefault()?.PurchaseOrderItem?.UnitCost
                                 ?? ii.WarehouseItem.Article.AverageCost);


                //this.Serie = ii.Warehouse_LotItem_Parent.NoSerie;

                this.BitAudit = ii.WarehouseItem.Article.SubGroup.Auditoria;

                this.WarehouseItemId = ii.WHS_WarehouseItemId_FK;

                this.GroupPreInventory = ii.WarehouseItem.Article.SubGroup.Group.PreInventory;
                this.DayGroupId = ii.WarehouseItem.Article.SubGroup.Group.GroupDays?.Id;
                this.SubGroupPreInventory = ii.WarehouseItem.Article.SubGroup.PreInventory;
                this.DaySubGroupId = ii.WarehouseItem.Article.SubGroup.GroupDays?.Id;

                this.DayNameGroup = ii.WarehouseItem.Article.SubGroup.Group.GroupDays?.Name;
                this.DayNameSubGroup = ii.WarehouseItem.Article.SubGroup.GroupDays?.Name;
            
                  
                if(this.IsSerie && string.IsNullOrEmpty(this.Serie))
                    this.Serie = ii.NoSerie;

                if (this.IsSerie)
                    this.CurrentQuantity = 1;

                
            } 
        }


        public InventoryArticleVM(InventoryItem ii, bool ItsCunt)
        {
            this.Id = ii.Id;
            this.InventoryId = ii.Inv_InventoryId_FK;
            this.Warehouse = ii.Inventory.Warehouse.Name;
            this.Date = ii.Created_Date;
            this.SeriesFoundInAnotherWarehouse = ii.SeriesFoundInAnotherWarehouse;

            if (ii.WarehouseItem == null)
            {
                this.Warehouse_LotItem_Id = ii.WHS_WarehouseLotItem_OriginalId_FK;
                this.IsSerie = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Serialized;
                WarehouseItemId = ii.WHS_WarehouseItemId_FK;
                this.ArticleId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
                this.Code = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Code;
                this.Article = string.Format("{0} | {1}"
                    , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Code
                    , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Name
                    );
                this.Brand = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Cat_Brand?.Name;
                this.ArticleName = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Name;
                this.ArticleDescription = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Description;
                this.UM = string.Format("{0} | {1}"
                    , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code
                    , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Name
                    );

                this.Brand = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Cat_Brand?.Name;
                this.Model = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Classification_2?.Name;

                this.Lot = ii.Warehouse_LotItem_Parent.Warehouse_Lot.Lot;
                this.Shelf = ii.Warehouse_LotItem_Parent.Shelf;
                this.UnitPrice = ii.Warehouse_LotItem_Parent.Warehouse_Lot.UnitCost;
                this.Quantity = ii.Warehouse_LotItem_Parent.Quantity;
                //var LotItems = Utilities.GetLotItemChildrens(ii.Warehouse_LotItem_Parent, ii.Inventory.WHS_WarehouseId_FK);
                //this.CurrentQuantity = LotItems.Sum(a => a.CurrentQuantity + (a.Warehouse_Reserved == null ? 0 : a.Warehouse_Reserved.Quantity));
                this.CurrentQuantity = ii.CurrentQuantity;
                this.LotItemFolio = ii.Warehouse_LotItem_Parent.Folio;
                this.LotItemFolio_Parent = ii.Warehouse_LotItem_Parent.Folio;
                this.ExpireDate = ii.Warehouse_LotItem_Parent.ExpireDate;

                this.GroupId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK;
                this.LineProduct = string.Format("{0}", ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Name);
                this.GroupAudit = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Auditoria;

                this.SubgroupId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK;
                this.SubGroupAudit = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Auditoria;
                this.LineProduct2 = string.Format("{0}", ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Name);
                this.LineProduct3 = string.Format("{0}", ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.ThirdGroup?.Name);
                this.Group3Id = ii.Warehouse_LotItem_Parent?.Warehouse_Lot.WarehouseItem?.Article?.Cat_ThirdGroupId_FK;
                //this.UltimatePrice = ii.Warehouse_LotItem_Parent?.ReceptionItem.FirstOrDefault()?.PurchaseOrderItem?.UnitCost ?? 0;


                int? PriceListId = ii.Inventory.Warehouse.Cat_PriceListId_FK;

                var priceListItem = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.PriceListItems.FirstOrDefault(pli => pli.Cat_PriceListId_FK == PriceListId);

                this.UltimatePrice = priceListItem?.Price
                    ?? (ii.Warehouse_LotItem_Parent?.ReceptionItem
                        .OrderByDescending(item => item.Created_Date)
                        .FirstOrDefault()?.PurchaseOrderItem?.UnitCost
                        ?? ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.AverageCost
                        ?? 0);


                //this.UltimatePrice = ii.WarehouseItem.Warehouse.PriceList.PriceListItems.Where(a => a.Cat_ItemId_FK == ii.WarehouseItem.Cat_ArticleId_FK).FirstOrDefault()?.Price ?? ii.WarehouseItem.Article.AverageCost;

                this.Serie = ii.Warehouse_LotItem_Original.NoSerie;
                this.BitAudit = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Auditoria;

              this.Count=  ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_ParentId_FK).FirstOrDefault()?.Count1??null;
               
                this.Missing = 0;
                this.Spare = 0;
                var Difernnce = (this.Count==null?0: this.Count )- CurrentQuantity;

                if (Difernnce > 0)
                {
                    this.Spare = Difernnce;
                    this.SpareMoney = Spare * Math.Round((decimal)this.UltimatePrice, 2, MidpointRounding.AwayFromZero);
                }
                else if (Difernnce < 0)
                {
                    this.Missing = -1 * Difernnce;
                    this.MissingMoney = Missing * Math.Round((decimal)this.UltimatePrice, 2, MidpointRounding.AwayFromZero);
                }



                var _TrafficLightCount = TrafficLightCounts(this.Count, this.CurrentQuantity);//_Quantity
                this.TrafficLightCount = _TrafficLightCount.Count;

                this.GroupPreInventory = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.PreInventory;
                this.DayGroupId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.GroupDays?.Id;
                this.SubGroupPreInventory = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.PreInventory;
                this.DaySubGroupId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.GroupDays?.Id;

                this.DayNameGroup = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.GroupDays?.Name;
                this.DayNameSubGroup = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.GroupDays?.Name;


            }
            else
            {
                this.ArticleId = ii.WarehouseItem.Cat_ArticleId_FK;
                this.IsSerie = ii.WarehouseItem.Article.Serialized;
                this.Code = ii.WarehouseItem.Article.Code;
                this.Article = string.Format("{0} | {1}"
                    , ii.WarehouseItem.Article.Code
                    , ii.WarehouseItem.Article.Name
                    );
                this.ArticleName = ii.WarehouseItem.Article.Name;
                this.ArticleDescription = ii.WarehouseItem.Article.Description;
                this.UM = string.Format("{0} | {1}"
                    , ii.WarehouseItem.Article.UnitOfMeasure.Code
                    , ii.WarehouseItem.Article.UnitOfMeasure.Name
                    );
                this.Brand = ii.WarehouseItem.Article.Cat_Brand?.Name;
                this.Model = ii.WarehouseItem.Article.Classification_2?.Name;
                this.UnitPrice = ii.WarehouseItem.Article.AverageCost;
                this.Quantity = ii.WarehouseItem.Quantity;

                //var LotItems = Utilities.GetLotItemChildrens(ii.Warehouse_LotItem_Parent, ii.Inventory.WHS_WarehouseId_FK);
                this.CurrentQuantity = ii.CurrentQuantity; ;//LotItems.Sum(a => a.CurrentQuantity + (a.Warehouse_Reserved == null ? 0 : a.Warehouse_Reserved.Quantity));

                this.Brand = ii.WarehouseItem.Article.Cat_Brand?.Name;
                //this.LotItemFolio = ii.Warehouse_LotItem_Parent.Folio;
                //this.LotItemFolio_Parent = ii.Warehouse_LotItem_Parent.Folio;
                //this.ExpireDate = ii.Warehouse_LotItem_Parent.ExpireDate;

                this.GroupId = ii.WarehouseItem.Article.SubGroup.Cat_GroupId_FK;
                this.GroupAudit = ii.WarehouseItem.Article.SubGroup.Group.Auditoria;

                this.LineProduct = string.Format("{0}", ii.WarehouseItem.Article.SubGroup.Group.Name);
                this.SubgroupId = ii.WarehouseItem.Article.Cat_SubgroupId_FK;
                this.LineProduct2 = string.Format("{0}", ii.WarehouseItem.Article.SubGroup.Name);
                this.SubGroupAudit = ii.WarehouseItem.Article.SubGroup.Auditoria;
               
                this.LineProduct3 = string.Format("{0}", ii.WarehouseItem?.Article?.ThirdGroup?.Name);
                this.Group3Id = ii.WarehouseItem.Article.Cat_ThirdGroupId_FK;

                int? PriceListId = ii.Inventory.Warehouse.Cat_PriceListId_FK;

                var priceListItem = ii.WarehouseItem?.Article?.PriceListItems.FirstOrDefault(pli => pli.Cat_PriceListId_FK == PriceListId);

                this.UltimatePrice = priceListItem != null
                    ? priceListItem.Price
                    : (ii.Warehouse_LotItem_Parent?.ReceptionItem
                    .OrderByDescending(reception => reception.Created_Date)
                    .FirstOrDefault()?.PurchaseOrderItem?.UnitCost
                    ?? ii.WarehouseItem.Article.AverageCost);


                //this.UltimatePrice = ii.WarehouseItem.Warehouse.PriceList.PriceListItems.Where(a => a.Cat_ItemId_FK == ii.WarehouseItem.Cat_ArticleId_FK).FirstOrDefault()?.Price ?? ii.WarehouseItem.Article.AverageCost;




                //this.Serie = ii.Warehouse_LotItem_Parent.NoSerie;

                this.Serie = ii.NoSerie;

                this.BitAudit = ii.WarehouseItem.Article.SubGroup.Auditoria;
                this.Count = ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK).FirstOrDefault()?.Count1 ?? null;
                this.Merma= ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK).FirstOrDefault()?.Amount_DefectiveItem ?? 0;
                if (this.IsSerie && !ii.IsAddSerie)
                {
                    if (ii.Warehouse_LotItem_Original!=null)
                    {
                        this.CurrentQuantity = ii.CurrentQuantity;
                        this.Serie = ii.Warehouse_LotItem_Original.NoSerie;
                        this.Count = ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK && a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_OriginalId_FK).FirstOrDefault()?.Count1 ?? null;
                        this.Merma = ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK && a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_OriginalId_FK).FirstOrDefault()?.Amount_DefectiveItem ?? 0;
                        this.Warehouse_LotItem_Id = ii.WHS_WarehouseLotItem_OriginalId_FK;
                       

                    }

                }
                var conteo = ii.Inventory.InventoryCount
                    .FirstOrDefault(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK
                      && a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_OriginalId_FK);

                if (conteo != null && conteo.Price!=null)
                    this.UltimatePrice = (decimal)conteo.Price;
                
                this.Missing = 0;
                this.Spare = 0;
                var Difernnce = (this.Count == null ? 0 : this.Count) - CurrentQuantity;

                if (Difernnce > 0)
                {
                    this.Spare = Difernnce;
                    this.SpareMoney = Spare * Math.Round((decimal)this.UltimatePrice, 2, MidpointRounding.AwayFromZero);
                }
                else if (Difernnce < 0)
                {
                    this.Missing = -1 * Difernnce;
                    this.MissingMoney = Missing * Math.Round((decimal)this.UltimatePrice, 2, MidpointRounding.AwayFromZero);
                }

                this.MissingCKT = Math.Max(0, (decimal)this.Missing - this.Merma);


                var _TrafficLightCount = TrafficLightCounts(this.Count, this.CurrentQuantity);//_Quantity
                this.TrafficLightCount = _TrafficLightCount.Count;

                this.WarehouseItemId = ii.WHS_WarehouseItemId_FK;

                this.GroupPreInventory = ii.WarehouseItem.Article.SubGroup.Group.PreInventory;
                this.DayGroupId = ii.WarehouseItem.Article.SubGroup.Group.GroupDays?.Id;
                this.SubGroupPreInventory = ii.WarehouseItem.Article.SubGroup.PreInventory;
                this.DaySubGroupId = ii.WarehouseItem.Article.SubGroup.GroupDays?.Id;


                this.DayNameGroup = ii.WarehouseItem.Article.SubGroup.Group.GroupDays?.Name;
                this.DayNameSubGroup = ii.WarehouseItem.Article.SubGroup.GroupDays?.Name;
            }

            
        }

        /// <summary>
        /// Solo se usa para sacar diferencias en CKT
        /// </summary>
       public InventoryArticleVM(InventoryItem ii, string CKT)
        {
            this.Id = ii.Id;
            this.InventoryId = ii.Inv_InventoryId_FK;
            this.Date = ii.Created_Date;
            
                this.ArticleId =ii.WarehouseItem.Cat_ArticleId_FK;
                this.IsSerie = ii.WarehouseItem.Article.Serialized;
                this.Code = ii.WarehouseItem.Article.Code;
                this.ArticleName = ii.WarehouseItem.Article.Name;
                this.ArticleDescription = ii.WarehouseItem.Article.Description;
                this.UM = string.Format("{0} | {1}"
                    , ii.WarehouseItem.Article.UnitOfMeasure.Code
                    , ii.WarehouseItem.Article.UnitOfMeasure.Name
                    );
                this.Brand = ii.WarehouseItem.Article.Cat_Brand?.Name;
                this.Model = ii.WarehouseItem.Article.Classification_2?.Name;
                this.UnitPrice = ii.WarehouseItem.Article.AverageCost;
                this.Quantity = ii.WarehouseItem.Quantity;

                
                this.CurrentQuantity = ii.WarehouseItem.Quantity; ;//LotItems.Sum(a => a.CurrentQuantity + (a.Warehouse_Reserved == null ? 0 : a.Warehouse_Reserved.Quantity));

            
            this.Merma = ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK).FirstOrDefault()?.Amount_DefectiveItem ?? 0;

            if (this.IsSerie )
                {
                this.CurrentQuantity = 1;
                if (!ii.IsAddSerie && ii.Warehouse_LotItem_Original != null)
                    {
                    
                        this.Serie = ii.Warehouse_LotItem_Original.NoSerie;
                        this.Count = ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK && a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_OriginalId_FK).FirstOrDefault()?.Count1 ?? null;
                        this.Merma = ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK && a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_OriginalId_FK).FirstOrDefault()?.Amount_DefectiveItem ?? 0;
                    }

            }
            else
            {
                this.Count = ii.Inventory.InventoryCount.Where(a => a.WHS_WarehouseItemId_FK == ii.WHS_WarehouseItemId_FK).FirstOrDefault()?.Count1 ?? null;
            }

               

                int? PriceListId = ii.Inventory.Warehouse.Cat_PriceListId_FK;

                var priceListItem = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.PriceListItems.FirstOrDefault(pli => pli.Cat_PriceListId_FK == PriceListId);

                this.UltimatePrice = priceListItem != null
                                ? priceListItem.Price
                                : (ii.Warehouse_LotItem_Parent?.ReceptionItem
                                .OrderByDescending(reception => reception.Created_Date)
                                .FirstOrDefault()?.PurchaseOrderItem?.UnitCost
                                 ?? ii.WarehouseItem.Article.AverageCost);


                //this.Serie = ii.Warehouse_LotItem_Parent.NoSerie;

                this.BitAudit = ii.WarehouseItem.Article.SubGroup.Auditoria;

                this.WarehouseItemId = ii.WHS_WarehouseItemId_FK;
            this.Warehouse_LotItem_Id = ii.WHS_WarehouseLotItem_OriginalId_FK;

                this.GroupPreInventory = ii.WarehouseItem.Article.SubGroup.Group.PreInventory;
                this.DayGroupId = ii.WarehouseItem.Article.SubGroup.Group.GroupDays?.Id;
                this.SubGroupPreInventory = ii.WarehouseItem.Article.SubGroup.PreInventory;
                this.DaySubGroupId = ii.WarehouseItem.Article.SubGroup.GroupDays?.Id;

                this.DayNameGroup = ii.WarehouseItem.Article.SubGroup.Group.GroupDays?.Name;
                this.DayNameSubGroup = ii.WarehouseItem.Article.SubGroup.GroupDays?.Name;
            
                  
                if(this.IsSerie && string.IsNullOrEmpty(this.Serie))
                    this.Serie = ii.NoSerie;

            

                
            
        }
        public InventoryArticleVM() { }

        #region Helpert TrafficLight

        private _TrafficLight TrafficLightCounts(decimal? a, decimal Quantity)
        {
            _TrafficLight _TrafficLight = new _TrafficLight();
            if (a != null)
            {

                if (Quantity < a)
                {
                    _TrafficLight.Count = 0;
                    _TrafficLight.Inv = 0;
                    return _TrafficLight;
                }

                if (Quantity == a)
                {
                    _TrafficLight.Count = 1;
                    _TrafficLight.Inv = 1;
                }
                else
                {
                    _TrafficLight.Count = 2;
                    _TrafficLight.Inv = 2;
                }

                return _TrafficLight;
            }

            _TrafficLight.Count = 2;
            _TrafficLight.Inv = 2;

            return _TrafficLight;
        }

        private class _TrafficLight
        {
            public int Count { get; set; }
            public int Inv { get; set; }
        }

        #endregion

    }
}