using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Maintenances
{
    public class MaintenanceDWVM
    {
        public string DocumentWarehouse { get; set; }
        public string Article { get; set; }
        public int Lot { get; set; }
        public int LotItemFolio { get; set; }
        public decimal Quantity { get; set; }
        public decimal Assortment { get; set; }
        public decimal Returned { get; set; }
        public decimal Used { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Cost { get; set; }
        public string User { get; set; }

        public MaintenanceDWVM(DocumentWarehouseItemLot dwil)
        {
            this.DocumentWarehouse = string.Format("{0}{1}"
                ,dwil.DocumentWarehouseItem.DocumentWarehouse.Company.CompanyStartFolio.PrefixDocumentWarehouse
                ,dwil.DocumentWarehouseItem.DocumentWarehouse.Folio
                );
            this.Article = string.Format("{0} | {1} | {2}"
                ,dwil.DocumentWarehouseItem.Article.Code
                ,dwil.DocumentWarehouseItem.Article.Name
                ,dwil.DocumentWarehouseItem.Article.UnitOfMeasure.Code
                );
            this.Lot = dwil.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = dwil.Warehouse_LotItem.Folio;
            this.Quantity = dwil.DocumentWarehouseItem.Quantity;
            this.Assortment = dwil.Quantity;
            this.Returned = dwil.ReturnDocumentWarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum();
            this.Used = this.Assortment - this.Returned;
            this.AverageCost = dwil.AverageCost;
            this.Cost = this.Used * dwil.AverageCost;
            this.User = dwil.DocumentWarehouseItem.DocumentWarehouse.User.FullName;
        }

        public MaintenanceDWVM() { }
    }
}