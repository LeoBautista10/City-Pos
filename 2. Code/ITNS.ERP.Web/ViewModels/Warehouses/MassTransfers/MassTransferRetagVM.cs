using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers
{
    public class MassTransferRetagVM
    {
        public int LotItemId { get; set; }
        public int LotItemFolio { get; set; }
        public int Lot { get; set; }
        public int ParentLotItemFolio { get; set; }
        public string Article { get; set; }
        public decimal Quantity { get; set; }
        public bool PT { get; set; }
        public decimal CurrentQuantity { get; set; }
        //PT
        public int Standard { get; set; }

        //Raw Material
        public decimal? Width { get; set; }
        public decimal? Long { get; set; }
        public decimal? M2 { get; set; }
        public string Weight { get; set; }
        public string Thickness { get; set; }
        public string DZA { get; set; }
        public decimal RWQuantity { get; set; }
        public DateTime? Adhesive1 { get; set; }
        public DateTime? Adhesive2 { get; set; }
        public DateTime Reception { get; set; }


        public MassTransferRetagVM(MassTransferItem mti) 
        {

            var parentFOlio = Helpers.Utilities.GetLotItemParent(mti.Warehouse_LotItem_End);



            this.LotItemId = parentFOlio.Folio; //mti.WHS_End_WarehouseLotItemId_FK.Value;
            this.LotItemFolio = mti.Warehouse_LotItem_End.Folio;
            this.Lot = parentFOlio.Warehouse_Lot.Lot;///mti.Warehouse_LotItem_End.Warehouse_Lot.Lot;
            this.Article = string.Format("{0} | {1} | {2}"
                ,mti.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Article.Code
                ,mti.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Article.Name
                ,mti.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code
                );
            this.ParentLotItemFolio = mti.Warehouse_LotItem_End.Warehouse_LotItem_Parent==null?0: mti.Warehouse_LotItem_End.Warehouse_LotItem_Parent.Folio;
            this.Quantity = mti.RealQuantity;
            this.CurrentQuantity = mti.Warehouse_LotItem_End.CurrentQuantity;
            this.PT = mti.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 2);
            this.Reception = mti.Warehouse_LotItem_End.Created_Date;

            if (PT)
            {
                var ProductionData = mti.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Article.ProductionData.FirstOrDefault();
                if (ProductionData != null)
                    this.Standard = ProductionData.StandardPack;
            }
        }

        public MassTransferRetagVM() { }
    }
}