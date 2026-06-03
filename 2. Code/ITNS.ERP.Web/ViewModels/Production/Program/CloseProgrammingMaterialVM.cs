using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.Program
{
    public class CloseProgrammingMaterialVM
    {
        public string Article { get; set; }
        public string UnitOfMeasure { get; set; }
        public int Lot { get; set; }
        public int LotItemId { get; set; }
        public int LotItemFolio  { get; set; }
        public bool TemporaryImport { get; set; }
        public bool IntegratedCost { get; set; }
        public int DocumentWarehouseItemLotId { get; set; }
        public int DocumentWarehouseId { get; set; }
        public string DocumentWarehouse { get; set; }
        public decimal Requested { get; set; }
        public decimal Delivered { get; set; }
        public decimal Returned { get; set; }
        public decimal Used { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Subtotal { get; set; }


        public CloseProgrammingMaterialVM(DocumentWarehouseItemLot dwil)
        {
            this.Article = string.Format("{0} | {1}"
                ,dwil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                ,dwil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );

            ///var lotParent = Helpers.Utilities.GetLotItemParent(dwil.Warehouse_LotItem);

            this.UnitOfMeasure = dwil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.Lot = dwil.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemId = dwil.Warehouse_LotItem.Id;
            this.LotItemFolio = dwil.Warehouse_LotItem.Folio;
            this.TemporaryImport = dwil.Warehouse_LotItem.Warehouse_Lot.TemporaryImport;
            this.IntegratedCost = dwil.Warehouse_LotItem.Warehouse_Lot.IntegratedCost;
            this.DocumentWarehouseItemLotId = dwil.Id;
            this.DocumentWarehouseId = dwil.DocumentWarehouseItem.DcW_DocumentWarehouseId_FK;
            this.DocumentWarehouse = string.Format("{0}{1}"
                ,dwil.DocumentWarehouseItem.DocumentWarehouse.Company.CompanyStartFolio.PrefixDocumentWarehouse
                , dwil.DocumentWarehouseItem.DocumentWarehouse.Folio
                );
            this.Requested = dwil.DocumentWarehouseItem.Quantity;
            this.Delivered = dwil.Quantity;
            this.Returned = dwil.ReturnDocumentWarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum();
            this.Used = this.Delivered - this.Returned;
            this.AverageCost = dwil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;
            this.Subtotal = this.AverageCost * this.Used;
        }

        public CloseProgrammingMaterialVM(PlanningClose_Material pcm)
        {
            this.Article = string.Format("{0} | {1}"
                ,pcm.DocumentWarehouseItemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                ,pcm.DocumentWarehouseItemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );
            this.UnitOfMeasure = pcm.PlanningClose.PlanningHead.SaleItem.Article.UnitOfMeasure.Code;
            this.Lot = pcm.DocumentWarehouseItemLot.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemId = pcm.DocumentWarehouseItemLot.WHS_WarehouseLotItemId_FK;
            this.LotItemFolio = pcm.DocumentWarehouseItemLot.Warehouse_LotItem.Folio;
            this.TemporaryImport = pcm.DocumentWarehouseItemLot.Warehouse_LotItem.Warehouse_Lot.TemporaryImport;
            this.IntegratedCost = pcm.DocumentWarehouseItemLot.Warehouse_LotItem.Warehouse_Lot.IntegratedCost;
            this.DocumentWarehouseItemLotId = pcm.DcW_DocumentWarehouseItemLotId_FK;
            this.DocumentWarehouseId = pcm.DocumentWarehouseItemLot.DocumentWarehouseItem.DcW_DocumentWarehouseId_FK;
            this.DocumentWarehouse = string.Format("{0}{1}"
                ,pcm.DocumentWarehouseItemLot.DocumentWarehouseItem.DocumentWarehouse.Company.CompanyStartFolio.PrefixDocumentWarehouse
                ,pcm.DocumentWarehouseItemLot.DocumentWarehouseItem.DocumentWarehouse.Folio
                );
            this.Requested = pcm.DocumentWarehouseItemLot.DocumentWarehouseItem.Quantity;
            this.Delivered = pcm.Delivered;
            this.Returned = pcm.Returned;
            this.Used = pcm.Used;
            this.AverageCost = pcm.AverageCost;
            this.Subtotal = pcm.Subtotal;
        }

        public CloseProgrammingMaterialVM() { }
    }
}