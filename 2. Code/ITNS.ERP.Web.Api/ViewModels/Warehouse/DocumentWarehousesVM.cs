using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Warehouse
{
    public class DocumentWarehousesVM
    {
        public string Article { get; set; }
        public int Lot { get; set; }
        public int ID { get; set; }
       public int DWSH_ID { get; set; }
        public int WHSLotItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal ToleranceA { get; set; }
        public decimal ToleranceB { get; set; }
        public DocumentWarehousesVM(Model.DocumentWarehouseItemLot Dwil, decimal ReturnedQuantity) 
        {


           var Lotparent= Helpers.Utilities.GetLotItemParent(Dwil.Warehouse_LotItem);

            this.Article = string.Format("{0} | {1} | {2}"
                ,Dwil.DocumentWarehouseItem.Article.Code
                ,Dwil.DocumentWarehouseItem.Article.Name
                ,Dwil.DocumentWarehouseItem.Article.UnitOfMeasure.Code
                );
            this.Lot = Lotparent.Warehouse_Lot.Lot;
            this.ID = Lotparent.Folio;
            this.DWSH_ID = Dwil.DocumentWarehouseItem.DcW_DocumentWarehouseId_FK;
            this.WHSLotItemId = Dwil.WHS_WarehouseLotItemId_FK;
            this.Quantity = Dwil.Quantity - ReturnedQuantity;
            this.ToleranceA = Dwil.DocumentWarehouseItem.ToleranceA == null ? 0 : Dwil.DocumentWarehouseItem.ToleranceA.Value;
            this.ToleranceB = Dwil.DocumentWarehouseItem.ToleranceB == null ? 0 : Dwil.DocumentWarehouseItem.ToleranceB.Value;

        }

        public DocumentWarehousesVM() { }
    }
}