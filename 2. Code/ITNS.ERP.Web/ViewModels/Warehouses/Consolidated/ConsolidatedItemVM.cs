using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Consolidated
{
    public class ConsolidatedItemVM
    {
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public int LotItemId { get; set; }
        public int LotItemFolio { get; set; }
        public int Lot { get; set; }
        public decimal Quantity { get; set; }


        public ConsolidatedItemVM(ConsolidatedItem ci)
        {
            this.ArticleCode = ci.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
            this.ArticleName = ci.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
            this.LotItemId = ci.Warehouse_LotItem.Id;
            this.LotItemFolio = ci.Warehouse_LotItem.Folio;
            this.Lot = ci.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.Quantity = ci.Warehouse_LotItem.CurrentQuantity;
        }

        public ConsolidatedItemVM(Warehouse_LotItem wli)
        {
            var FolioParent = Helpers.Utilities.GetLotItemParent(wli);

            this.ArticleCode = wli.Warehouse_Lot.WarehouseItem.Article.Code;
            this.ArticleName = wli.Warehouse_Lot.WarehouseItem.Article.Name;
            this.LotItemId = wli.Id;
            this.LotItemFolio = FolioParent.Folio; //wli.Folio;
            this.Lot = wli.Warehouse_Lot.Lot;
            this.Quantity = wli.CurrentQuantity;
            
        }

        public ConsolidatedItemVM() { }
    }
}