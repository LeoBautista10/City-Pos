using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public static class ConvertModel2
    {
        public static InventoryRe2VM InventoryRe2VMModel(Warehouse_LotItem wli)
        {
            return new InventoryRe2VM(wli);
        }
    }

    public class InventoryRe2VM
    {
        public int Folio { get; set; }
        public int LotItemId { get; set; }
        public int WarehouseId { get; set; }
        public string CodeWarehouse { get; set; }
        public string WarehouseName { get; set; }
        public string Warehouse { get; set; }
        public int ArticleId { get; set; }
        public string CodeArticle { get; set; }
        public string NameArticle { get; set; }
        public string Description { get; set; }
        public string FullNameArticlePOS { get; set; }
        public string Article { get; set; }
        public string Brand { get; set; }
        public string Group1 { get; set; }
        public string Group2 { get; set; }
        public string Group3 { get; set; }
        public string UnitOfMeasure { get; set; }
        public string Id { get; set; }
        public int Lot { get; set; }
        public string ReceptionDate { get; set; }
        public int? DaysPassed { get; set; }
        public string NoDays { get; set; }
        public decimal Quantity { get; set; }
        public decimal CurrentQuantity { get; set; }
        public decimal Reserved { get; set; }
        public decimal TotalCurrentQuantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Subtotal { get; set; }
        public string NoSerie { get; set; }
        public string Shelf { get; set; }
        public List<int> Lst_LotItemId { get; set; }
        public string Json_Lst_LotItemId { get; set; }
        public bool IsSerial { get; set; }
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Plaza { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string ItemDescriptionAnalisis { get; set; }
        public int DaysInWarehouse { get; set; }
        public string DateCreated { get; set; }

        public InventoryRe2VM(Warehouse_LotItem wli)
        {
            var LotItemParent = GetLotItemParent(wli);



            this.Shelf = wli.Shelf;
            this.Folio = LotItemParent.Folio;
            this.LotItemId = wli.Id;
            Lst_LotItemId = new List<int>() { wli.Id };
            Json_Lst_LotItemId = JsonConvert.SerializeObject(this.Lst_LotItemId);

            this.WarehouseId = wli.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
            this.CodeWarehouse = wli.Warehouse_Lot.WarehouseItem.Warehouse.Code;
            this.WarehouseName = wli.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.Warehouse = string.Format("{0} | {1}"
                , wli.Warehouse_Lot.WarehouseItem.Warehouse.Code
                , wli.Warehouse_Lot.WarehouseItem.Warehouse.Name
                );

            var ArticleData = wli.Warehouse_Lot.WarehouseItem.Article;
            this.Article = string.Format(
                "{0} | {1}"
                , ArticleData.Code
                , ArticleData.Name.Replace(@"""", @"\""").Replace("'", "\'")
                );
            this.CodeArticle = ArticleData.Code;
            this.NameArticle = ArticleData.Name;
            this.Description = ArticleData.Description;
            this.FullNameArticlePOS = ArticleData.GetFullName_POS;

            this.ItemDescriptionAnalisis = string.Format("{0}/", ArticleData.GetFullName_POSAnalisis);///para analisis de ventas para no afectar lo que ya esta 


            this.IsSerial = ArticleData.Serialized;
            this.ArticleId = ArticleData.Id;
            this.Brand = (ArticleData.Cat_Brand != null ? ArticleData.Cat_Brand.Name : "");
            this.Group1 = (ArticleData.SubGroup.Group != null ? ArticleData.SubGroup.Group.Name : "");
            this.Group2 = (ArticleData.SubGroup != null ? ArticleData.SubGroup.Name : "");
            this.Group3 = (ArticleData.ThirdGroup != null ? ArticleData.ThirdGroup.Name : "");

            this.UnitOfMeasure = string.Format(
                "{0} | {1}"
                , ArticleData.UnitOfMeasure.Code
                , ArticleData.UnitOfMeasure.Name
                );
            this.Lot = wli.Warehouse_Lot.Lot;


            this.NoSerie = wli.NoSerie;
            //PO
            if (LotItemParent.ReceptionItem.Any())
            {

                this.ReceptionDate = LotItemParent.ReceptionItem.FirstOrDefault().Reception.Created_Date.ToShortDateString();
                DateTime Recepd = LotItemParent.ReceptionItem.FirstOrDefault().Reception.Created_Date;
                this.DaysPassed = (DateTime.Now - Recepd).Days;
                ///this.NoSerie = LotItemParent.ReceptionItem.FirstOrDefault().NoSerialized; 
            }


            this.Quantity = wli.Quantity;
            this.CurrentQuantity = wli.CurrentQuantity;
            this.Reserved = wli.Warehouse_Reserved == null ? 0 : wli.Warehouse_Reserved.Quantity;
            //if (wli.Warehouse_Lot.UnitCost == 0)
            //    this.TotalCurrentQuantity = 0;
            //else
                this.TotalCurrentQuantity = this.CurrentQuantity + this.Reserved;
            this.UnitCost = wli.Warehouse_Lot.UnitCost;
            this.AverageCost = ArticleData.AverageCost;
            this.Subtotal = ArticleData.AverageCost * TotalCurrentQuantity;


            this.Division = wli.Warehouse_Lot.WarehouseItem.Warehouse.Division?.Name;
            this.Zona = wli.Warehouse_Lot.WarehouseItem.Warehouse.Zone?.Name;
            this.Plaza = wli.Warehouse_Lot.WarehouseItem.Warehouse.Plaza?.Name;
            this.Estado = wli.Warehouse_Lot.WarehouseItem.Warehouse.City?.State?.Name;
            this.Ciudad = wli.Warehouse_Lot.WarehouseItem.Warehouse.City?.Name;
            //this.DaysInWarehouse = (DateTime.Now - wli.Created_Date).Days;
            this.DaysInWarehouse = (DateTime.Now.Date - wli.Created_Date.Date).Days;
            this.DateCreated = wli.Created_Date.ToShortDateString();
        }
        public Warehouse_LotItem GetLotItemParent(Warehouse_LotItem wli)
        {
            if (wli.Warehouse_LotItem_Parent != null)
            {
                var Parent = GetLotItemParent(wli.Warehouse_LotItem_Parent);
                return Parent;
            }
            else
                return wli;
        }
    }
}