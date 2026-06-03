using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class WarehouseKPIVM
    {
        public string Warehouse { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string UM { get; set; }
        public int LotItemFolio { get; set; }
        public int Lot { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Total { get; set; }
        public decimal OpeningQuantity { get; set; }
        public decimal FinalQuantity { get; set; }
        public bool CorrectCount { get; set; }



        public WarehouseKPIVM(InventoryCount ic) 
        {
            this.Warehouse = string.Format("{0} | {1}"
                ,ic.Inventory.Warehouse.Code
                ,ic.Inventory.Warehouse.Name
                );
            this.ArticleCode = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
            this.ArticleName = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
            this.UM = ic.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.LotItemFolio = ic.Warehouse_LotItem.Folio;
            this.Lot = ic.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.AverageCost = ic.AverageCost.Value;
            this.Total = ic.AverageCost.Value * ic.CountFinal.Value;
            this.OpeningQuantity = ic.Inventory.InventoryItem.Where(a => a.WHS_WarehouseLotItem_ParentId_FK == ic.WHS_WarehouseLotItemId_FK).Sum(a => a.CurrentQuantity);
            this.FinalQuantity = ic.CountFinal.Value;
            this.CorrectCount = true;
            if (ic.CurrentQuantity != ic.CountFinal)
                this.CorrectCount = false;
        }

        public WarehouseKPIVM() { }
    }
}