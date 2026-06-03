using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses
{
    public class ReturnDocumentWarehouseItemVM
    {
        public int Id { get; set; }
        public int LotItemId { get; set; }
        public int LotItemFolio { get; set; }
        public string Shelf { get; set; }
        public int Lot { get; set; }
        public string Article { get; set; }
        public decimal Quantity { get; set; }
        public decimal Delivered { get; set; }
        public decimal Returned { get; set; }
        public decimal ForReturning { get; set; }
        public decimal? ToReturn { get; set; }


        public ReturnDocumentWarehouseItemVM(DocumentWarehouseItemLot dwil)
        {
            this.Id = dwil.Id;
            this.LotItemId = dwil.WHS_WarehouseLotItemId_FK;
            this.LotItemFolio = dwil.Warehouse_LotItem.Folio;
            this.Shelf = dwil.Warehouse_LotItem.Shelf;
            this.Lot = dwil.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.Article = string.Format("{0} | {1} | {2}"
                ,dwil.DocumentWarehouseItem.Article.Code
                ,dwil.DocumentWarehouseItem.Article.Name
                ,dwil.DocumentWarehouseItem.Article.UnitOfMeasure.Code
                );
            this.Quantity = dwil.DocumentWarehouseItem.Quantity;
            this.Delivered = dwil.Quantity;
            this.Returned = dwil.ReturnDocumentWarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum();
            this.ForReturning = this.Delivered - this.Returned;
        }

        public ReturnDocumentWarehouseItemVM() { }
    }
}