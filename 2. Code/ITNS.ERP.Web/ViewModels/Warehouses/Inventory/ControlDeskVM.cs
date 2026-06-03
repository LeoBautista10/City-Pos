using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Validations.Warehouses.Inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public class ControlDeskVM : IValidatableObject
    {
        public int? InventoryId { get; set; }
        public int? LoteItemId { get; set; }
        public int CountId { get; set; }
        public string Warehouse { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public string ArticleDescription { get; set; }
        public string UM { get; set; }
        public string Shelf { get; set; }
        public int Lot { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal OpeningQuantity { get; set; }
        public decimal CurrentQuantity { get; set; }
        public int LotItemFolio { get; set; }
        public DateTime? ExpireDate { get; set; }
        public bool New { get; set; }


        public decimal? Count1 { get; set; } = 0;
        public string User_Count1 { get; set; }
        public DateTime? Date_Count1 { get; set; }

        public decimal? Count2 { get; set; }
        public string User_Count2 { get; set; }
        public DateTime? Date_Count2 { get; set; }

        public decimal? Count3 { get; set; }
        public string User_Count3 { get; set; }
        public DateTime? Date_Count3 { get; set; }

        public decimal? CountFinal { get; set; }
        public string User_CountFinal { get; set; }
        public DateTime? Date_CountFinal { get; set; }


        public int TrafficLightCount { get; set; }
        public int TrafficLightInv { get; set; }


        public string Serie { get; set; }
        public string LineProduct { get; set; }
        public decimal? UltimatePrice { get; set; }
        public string LineProduct2 { get; set; }
        public string LineProduct3 { get; set; }

        public int? GroupId { get; set; }
        public int? SubGroupId { get; set; }
        public int? ThirdGroupId { get; set; }

        public int? GroupNameId { get; set; }

        public decimal? Missing { get; set; }
        public decimal? Spare { get; set; }
        public decimal? MissingMoney { get; set; } = 0;
        public decimal? SpareMoney { get; set; } = 0;

        public bool? BitAuditGroup { get; set; }
        public bool? BitAuditSubGroup { get; set; }
        public bool? BitAuditThirdGroup { get; set; } 
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public int TypeInventory { get; set; }
        public bool? bitPreInventoryGroup { get; set; }
        public bool? bitPreInventorySubGroup { get; set; }
        public bool? bitPreInventoryThirdGroup { get; set; }
        public string DayNameGroup { get; set; }
        public string DayNameSubGroup { get; set; }
        public int? DayId { get; set; }

        public bool IsSerializer { get; set; }
        public int Count { get; set; }

        public DateTime DayCreation { get; set; }

        public ControlDeskVM(InventoryItem ii)
        {
            this.DayCreation = ii.Inventory.Created_Date;
            this.TypeInventory = ii.Inventory.Sys_TypeInventoryId_FK;
            this.GroupNameId = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.PreInventory == true
                && ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem.Article?.SubGroup?.Cat_SysGroupDaysId_FK != null ?

                ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.GroupDays?.Id : 
                ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.Group?.GroupDays?.Id;

            this.Id = ii.Id;
            this.WarehouseId = ii.Inventory.Warehouse.Id;
            this.BitAuditGroup = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Auditoria;
            this.BitAuditSubGroup = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Auditoria;
            this.BitAuditThirdGroup = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.ThirdGroup?.Auditoria??false;



            var ast = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK;
            this.InventoryId = ii.Inv_InventoryId_FK;
            this.LoteItemId = ii.WHS_WarehouseLotItem_ParentId_FK;
            this.CountId = 0;

            var Count = ii.Inventory.InventoryCount.FirstOrDefault(a => a.WHS_WarehouseLotItemId_FK == ii.WHS_WarehouseLotItem_ParentId_FK);
            if (Count != null)
                this.CountId = Count.Id;

            this.Warehouse = ii.Inventory.Warehouse.Name;
            //this.WarehouseId = ii.Inventory.Warehouse.Id;
            this.ArticleId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}"
                , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Code
                , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Name
                );
            this.ArticleDescription = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Description;
            this.UM = string.Format("{0} | {1}"
                , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code
                , ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Name
                );
            this.Lot = ii.Warehouse_LotItem_Parent.Warehouse_Lot.Lot;
            this.Shelf = ii.Warehouse_LotItem_Parent.Shelf;
            this.UnitPrice = ii.Warehouse_LotItem_Parent.Warehouse_Lot.UnitCost;
            this.Quantity = ii.Warehouse_LotItem_Parent.Quantity;

            var OpeningReading = ii.Inventory.InventoryItem.Where(a => a.WHS_WarehouseLotItem_ParentId_FK == ii.WHS_WarehouseLotItem_ParentId_FK);
            if (OpeningReading == null || !OpeningReading.Any())
                this.OpeningQuantity = 0;
            else
                this.OpeningQuantity = OpeningReading.Sum(a => a.CurrentQuantity);

            var LotItems = Utilities.GetLotItemChildrens(ii.Warehouse_LotItem_Parent, ii.Inventory.WHS_WarehouseId_FK);
            this.CurrentQuantity = LotItems.Sum(a => a.CurrentQuantity + (a.Warehouse_Reserved==null? 0 : a.Warehouse_Reserved.Quantity));

            this.LotItemFolio = ii.Warehouse_LotItem_Parent.Folio;
            this.ExpireDate = ii.Warehouse_LotItem_Parent.ExpireDate;


            this.LineProduct = string.Format("{0}",


                ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Name
               );



            int? PriceListId = ii.Inventory.Warehouse.Cat_PriceListId_FK;

            var priceListItem = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.PriceListItems.FirstOrDefault(pli => pli.Cat_PriceListId_FK == PriceListId);

            this.UltimatePrice = ii.Warehouse_LotItem_Parent?.ReceptionItem.FirstOrDefault()?.PurchaseOrderItem?.UnitCost
                ?? (priceListItem != null ? priceListItem.Price : ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.AverageCost);




            this.Serie = ii.Warehouse_LotItem_Original.NoSerie;



            this.LineProduct2 = string.Format("{0}", ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Name);

            this.LineProduct3 = string.Format("{0}", ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.ThirdGroup?.Name);


            this.GroupId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK;
            this.SubGroupId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK;
            this.ThirdGroupId = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.Cat_ThirdGroupId_FK;
            this.Missing = 0;
            this.Spare = 0;
            var Difernnce = this.Count1 - CurrentQuantity;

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



            this.bitPreInventoryGroup = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.Group.PreInventory;
            this.bitPreInventorySubGroup = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.PreInventory;
            this.bitPreInventoryThirdGroup = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.ThirdGroup?.PreInventory ?? false;



            this.DayNameSubGroup = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.GroupDays?.Name;
            this.DayNameGroup = ii.Warehouse_LotItem_Parent?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.Group?.GroupDays?.Name;

            this.IsSerializer = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Serialized;

            this.DayId = ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.GroupDays?.Id == null ?
                ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.GroupDays?.Id :
                ii.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.GroupDays?.Id;

        }

        public ControlDeskVM(InventoryCount ic)
        {

            this.DayCreation = ic.Inventory.Created_Date;

            this.GroupNameId = ic.Warehouse_LotItem.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.PreInventory == true
                && ic.Warehouse_LotItem.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.Cat_SysGroupDaysId_FK != null ?

                ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.GroupDays?.Id :
                ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.Group?.GroupDays?.Id;

            this.Id = ic.Id;
            this.WarehouseId = ic.Inventory.Warehouse.Id;
            this.LoteItemId = ic.WHS_WarehouseLotItemId_FK;
            this.InventoryId = ic.Inv_InventoryId_FK;
            this.CountId = ic.Id;
            this.Warehouse = ic.Inventory.Warehouse.Name;
            //this.WarehouseId = ic.Inventory.Warehouse.Id;
            this.ArticleId = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}"
                , ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                , ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );
            this.ArticleDescription = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Description;
            this.UM = string.Format("{0} | {1}", ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code, ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Name);
            this.Lot = ic.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.Shelf = ic.Shelf;
            this.UnitPrice = ic.Warehouse_LotItem.Warehouse_Lot.UnitCost;

            var OpeningReading = ic.Inventory.InventoryItem.Where(a => a.WHS_WarehouseLotItem_ParentId_FK == ic.WHS_WarehouseLotItemId_FK);
            if (OpeningReading == null || !OpeningReading.Any())
                this.OpeningQuantity = 0;
            else
                this.OpeningQuantity = OpeningReading.Sum(a => a.CurrentQuantity);

            if (ic.Shelf != ic.Warehouse_LotItem.Shelf)
            {
                this.Quantity = 0;
                this.OpeningQuantity = 0;
                this.CurrentQuantity = 0;
            }
            else
            {
                this.Quantity = ic.Warehouse_LotItem.Quantity;
                var LotItems = Utilities.GetLotItemChildrens(ic.Warehouse_LotItem, ic.Inventory.WHS_WarehouseId_FK);

                if (ic.CurrentQuantity != null)
                    this.CurrentQuantity = ic.CurrentQuantity.Value;
                else
                    this.CurrentQuantity = LotItems.Sum(a => a.CurrentQuantity+ (a.Warehouse_Reserved == null ? 0 : a.Warehouse_Reserved.Quantity));

            }

            this.LotItemFolio = ic.Warehouse_LotItem.Folio;
            this.ExpireDate = ic.Warehouse_LotItem.ExpireDate;

            this.Count1 = ic.Count1;
            if (ic.UserId_FK_Count1 != null)
            {
                this.User_Count1 = ic.User_Count1.FullName;
                this.Date_Count1 = ic.Date_Count1;
            }

            this.Count2 = ic.Count2;
            if (ic.UserId_FK_Count2 != null)
            {
                this.User_Count2 = ic.User_Count2.FullName;
                this.Date_Count2 = ic.Date_Count2;
            }

            this.Count3 = ic.Count3;
            if (ic.UserId_FK_Count3 != null)
            {
                this.User_Count3 = ic.User_Count3.FullName;
                this.Date_Count3 = ic.Date_Count3;
            }

            if (ic.CountFinal == null)
            {
                if (ic.Count3 != null)
                    this.CountFinal = ic.Count3;
                else if (ic.Count2 != null)
                    this.CountFinal = ic.Count2;
                else
                    this.CountFinal = ic.Count1;
            }
            else
            {
                this.CountFinal = ic.CountFinal;
                this.User_CountFinal = ic.User_CountFinal.FullName;
                this.Date_CountFinal = ic.Date_CountFinal;
            }


            //var _Quantity = ic.Warehouse_LotItem.CurrentQuantity;
            var _TrafficLightCount = TrafficLightCounts(this.Count1, this.Count2, this.Count3, this.CurrentQuantity);//_Quantity
            this.TrafficLightCount = _TrafficLightCount.Count;
            this.TrafficLightInv = _TrafficLightCount.Inv;

            this.LineProduct = string.Format("{0}",


              ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.Group?.Name
             );
            //this.UltimatePrice = ic.Warehouse_LotItem?.ReceptionItem?.FirstOrDefault().PurchaseOrderItem?.UnitCost;

            //this.UltimatePrice = ic.Warehouse_LotItem?.ReceptionItem.FirstOrDefault()?.PurchaseOrderItem?.UnitCost ?? ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;




            int? PriceListId = ic.Inventory.Warehouse.Cat_PriceListId_FK;

            var priceListItem = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.PriceListItems.FirstOrDefault(pli => pli.Cat_PriceListId_FK == PriceListId);

            this.UltimatePrice = ic.Warehouse_LotItem?.ReceptionItem.FirstOrDefault()?.PurchaseOrderItem?.UnitCost
                ?? (priceListItem != null ? priceListItem.Price : ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost);


            //this.Serie = ic.Warehouse_LotItem?.Warehouse_LotItem_Parent?.NoSerie;

            this.Serie = ic.Warehouse_LotItem.NoSerie;

            this.LineProduct2 = string.Format("{0}", ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.Name);

            this.LineProduct3 = string.Format("{0}", ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.ThirdGroup?.Name);

            this.GroupId = ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup.Cat_GroupId_FK;
            this.SubGroupId = ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.Cat_SubgroupId_FK;
            this.ThirdGroupId = ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.ThirdGroup?.Id;

            this.Missing = 0;
            this.Spare = 0;
            var Difernnce = this.Count1 - CurrentQuantity;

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


            //this.BitAudit = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Auditoria;

            this.BitAuditGroup = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Auditoria;
            this.BitAuditSubGroup = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Auditoria;
            this.BitAuditThirdGroup = ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.ThirdGroup?.Auditoria ?? false;


            //this.bitPreInventory = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.PreInventory;

            this.bitPreInventoryGroup = ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.Group.PreInventory;
            this.bitPreInventorySubGroup = ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.PreInventory;
            this.bitPreInventoryThirdGroup = ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.ThirdGroup?.PreInventory ?? false;







            this.DayNameSubGroup = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.GroupDays?.Name;
            this.DayNameGroup = ic.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Article?.SubGroup?.Group?.GroupDays?.Name;

            this.IsSerializer = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Serialized;

            this.DayId = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.GroupDays?.Id == null ?
                ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.GroupDays?.Id :
                ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.GroupDays?.Id;
        }




        public ControlDeskVM(InventoryWHS_Item iW)
        {
            this.DayCreation = iW.Inventory.Created_Date;
            this.TypeInventory = iW.Inventory.Sys_TypeInventoryId_FK;
            this.GroupNameId = iW.WarehouseItem.Article?.SubGroup?.PreInventory == true
                && iW.WarehouseItem.Article?.SubGroup?.Cat_SysGroupDaysId_FK != null ?

                iW.WarehouseItem.Article?.SubGroup?.GroupDays?.Id :
                iW.WarehouseItem.Article?.SubGroup?.Group?.GroupDays?.Id;

            this.Id = iW.Id;
            this.WarehouseId = iW.Inventory.Warehouse.Id;
            this.BitAuditGroup = iW.WarehouseItem.Article.SubGroup.Group.Auditoria;
            this.BitAuditSubGroup = iW.WarehouseItem.Article.SubGroup.Auditoria;
            this.BitAuditThirdGroup = iW.WarehouseItem.Article?.ThirdGroup?.Auditoria ?? false;



            var ast = iW.WarehouseItem.Article.SubGroup.Cat_GroupId_FK;
            this.InventoryId = iW.Inv_InventoryId_FK;
            this.LoteItemId = 1;
            this.CountId = 0;

         

            this.Warehouse = iW.Inventory.Warehouse.Name;
    
            this.ArticleId = iW.WarehouseItem.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}"
                , iW.WarehouseItem.Article.Code
                , iW.WarehouseItem.Article.Name
                );
            this.ArticleDescription = iW.WarehouseItem.Article.Description;
            this.UM = string.Format("{0} | {1}"
                , iW.WarehouseItem.Article.UnitOfMeasure.Code
                , iW.WarehouseItem.Article.UnitOfMeasure.Name
                );
            this.Lot = 1;
            this.Shelf = "";
            this.UnitPrice = 1;
            this.Quantity = 1;

           
            this.CurrentQuantity = iW.CurrentQuantity;

 

            this.LotItemFolio = 1;
            this.ExpireDate = iW.Created_Date;


            this.LineProduct = string.Format("{0}",


                iW.WarehouseItem.Article.SubGroup.Group.Name
               );



            int? PriceListId = iW.Inventory.Warehouse.Cat_PriceListId_FK;

            var priceListItem = iW.WarehouseItem.Article.PriceListItems.FirstOrDefault(pli => pli.Cat_PriceListId_FK == PriceListId);

            this.UltimatePrice = priceListItem != null ? priceListItem.Price : iW.WarehouseItem.Article.AverageCost;




            //this.Serie = iW.WarehouseItem.Warehouse_Lot.First().Warehouse_LotItem.First().NoSerie;


            var series = iW.WarehouseItem
                              .Warehouse_Lot
                              .SelectMany(whLot => whLot.Warehouse_LotItem)
                              .Select(whLotItem => whLotItem.NoSerie);


            this.Serie = iW.WarehouseItem.Article.Serialized? string.Join(", ", series):"";




            this.LineProduct2 = string.Format("{0}", iW.WarehouseItem.Article.SubGroup.Name);

            this.LineProduct3 = string.Format("{0}", iW.WarehouseItem?.Article?.ThirdGroup?.Name);


            this.GroupId = iW.WarehouseItem.Article.SubGroup.Cat_GroupId_FK;
            this.SubGroupId = iW.WarehouseItem.Article.Cat_SubgroupId_FK;
            this.ThirdGroupId = iW.WarehouseItem?.Article?.Cat_ThirdGroupId_FK;
            this.Missing = 0;
            this.Spare = 0;
            var Difernnce = this.Count1 - CurrentQuantity;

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



            this.bitPreInventoryGroup = iW.WarehouseItem?.Article?.SubGroup?.Group.PreInventory;
            this.bitPreInventorySubGroup = iW.WarehouseItem?.Article?.SubGroup?.PreInventory;
            this.bitPreInventoryThirdGroup = iW.WarehouseItem?.Article?.ThirdGroup?.PreInventory ?? false;



            this.DayNameSubGroup = iW.WarehouseItem?.Article?.SubGroup?.GroupDays?.Name;
            this.DayNameGroup = iW.WarehouseItem?.Article?.SubGroup?.Group?.GroupDays?.Name;

            this.IsSerializer = iW.WarehouseItem.Article.Serialized;

            this.DayId = iW.WarehouseItem.Article.SubGroup.GroupDays?.Id == null ?
                iW.WarehouseItem.Article.SubGroup.Group.GroupDays?.Id :
                iW.WarehouseItem.Article.SubGroup.GroupDays?.Id;

        }



        public ControlDeskVM() { }


        #region Helpert TrafficLight

        private _TrafficLight TrafficLightCounts(decimal? a, decimal? b, decimal? c, decimal Quantity)
        {
            _TrafficLight _TrafficLight = new _TrafficLight();

            if (c != null)
            {
                if (b == c)
                    _TrafficLight.Count = 1;
                else if (c == a)
                    _TrafficLight.Count = 0;
                else
                    _TrafficLight.Count = 2;

                if (Quantity != c)
                    _TrafficLight.Inv = 2;
                else
                    _TrafficLight.Inv = 1;

                return _TrafficLight;
            }

            if (b != null)
            {
                if (b == a)
                    _TrafficLight.Count = 1;
                else
                    _TrafficLight.Count = 2;

                if (Quantity != b)
                    _TrafficLight.Inv = 2;
                else
                    _TrafficLight.Inv = 1;

                return _TrafficLight;
            }

            if (a != null)
            {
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

            _TrafficLight.Count = 0;
            _TrafficLight.Inv = 0;

            return _TrafficLight;
        }

        private class _TrafficLight
        {
            public int Count { get; set; }
            public int Inv { get; set; }
        }

        #endregion


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ControlDeskVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}