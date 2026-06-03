using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class ReservedVM
    {
        public int WarehouseLotItemId { get; set; }
        public string Warehouse { get; set; }
        public string Article { get; set; }
        public string UnitOfMeasure { get; set; }
        public int LotItemFolio { get; set; }
        public int Lot { get; set; }
        public decimal Quantity { get; set; }
        public string Serie { get; set; }
        public DateTime Date { get; set; }


        public ReservedVM(Warehouse_Reserved wr)
        {
            this.WarehouseLotItemId = wr.WHS_WarehouseLotItemId_FK;
            this.Warehouse = string.Format("{0} | {1}"
                ,wr.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code
                ,wr.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name
                );
            this.Article = string.Format("{0} | {1}"
                ,wr.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                ,wr.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );
            this.UnitOfMeasure = string.Format("{0} | {1}"
                ,wr.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code
                ,wr.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Name
                );
            this.LotItemFolio = wr.Warehouse_LotItem.Folio;
            this.Lot = wr.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.Quantity = wr.Quantity;
            this.Serie = wr.Warehouse_LotItem.NoSerie;
            this.Date = wr.Warehouse_LotItem.Created_Date;
        }

        public ReservedVM() { }
    }
}