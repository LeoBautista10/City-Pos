using ITNS.ERP.Model;
using System.Linq;
using System;

namespace ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses
{
    public class DocumentWarehouseItemLotVM
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string Article { get; set; }
        public int Lot { get; set; }
        public int LotItemFolio { get; set; }
        public decimal Quantity { get; set; }
        public decimal Assortment { get; set; }
        public decimal Returned { get; set; }
        public decimal Used { get; set; }
        public string Observations { get; set; }
        public decimal? ToleranceA { get; set; }
        public decimal? ToleranceB { get; set; }



        public DocumentWarehouseItemLotVM(DocumentWarehouseItemLot dwil)
        {
            var LotParent=Helpers.Utilities.GetLotItemParent(dwil.Warehouse_LotItem);
            this.Id = dwil.Id;
            this.ItemId = dwil.DcW_DocumentWarehouseItemId_FK;
            this.Article = string.Format("{0} | {1} | {2}"
                ,dwil.DocumentWarehouseItem.Article.Code
                ,dwil.DocumentWarehouseItem.Article.Name
                ,dwil.DocumentWarehouseItem.Article.UnitOfMeasure.Code
                );
            this.Lot = dwil.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = LotParent.Folio; //dwil.Warehouse_LotItem.Folio;
            this.Quantity = dwil.DocumentWarehouseItem.Quantity;
            this.Assortment = dwil.Quantity;
            this.Returned = dwil.ReturnDocumentWarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum();
            this.Used = this.Assortment - this.Returned;
            this.Observations = dwil.DocumentWarehouseItem.Observations;
            this.ToleranceA = dwil.DocumentWarehouseItem.ToleranceA;
            this.ToleranceB = dwil.DocumentWarehouseItem.ToleranceB;
        }

        public DocumentWarehouseItemLotVM() { }
    }
}