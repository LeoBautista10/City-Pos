using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Report
{
    public class HistoricWarehouseVM
    {
        public DateTime Date { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string UM { get; set; }
        public decimal Quantity { get; set; }
        public decimal Reserved { get; set; }
        public decimal Total { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Amount { get; set; }
        public int? ID_Lot { get; set; }
        public int? Lot { get; set; }
        public decimal? SpecificCost { get; set; }
        public decimal? Subtotal { get; set; }
        public int? PurchaseOrderId { get; set; }
        public bool DirectPurchase { get; set; }
        public string PO_Folio { get; set; }
        public bool HistoricGeneral { get; set; }
        public string Brand { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public DateTime? ReceptionDate { get; set; }
        public int? DaysPassed { get; set; }

        public string Provider { get; set; }
        public string TypeProduct { get; set; }
        public decimal Cost { get; set; }
        public string Country { get; set; }

        public HistoricWarehouseVM(WarehouseItem_Historical wh)
        {
            this.Date = new DateTime(wh.Year, wh.Month, wh.Day);
            this.WarehouseId = wh.WarehouseItem.WHS_WarehouseId_FK;
            this.Brand = wh.WarehouseItem.Article.Cat_Brand ==null?"": wh.WarehouseItem.Article.Cat_Brand.Name;
            this.Group = wh.WarehouseItem.Article.SubGroup.Group.Name;
            this.SubGroup = wh.WarehouseItem.Article.SubGroup.Name;

            this.Warehouse = string.Format("{0} | {1}"
                ,wh.WarehouseItem.Warehouse.Code
                ,wh.WarehouseItem.Warehouse.Name
                );
            this.ArticleCode = wh.WarehouseItem.Article.Code;
            this.ArticleName = wh.WarehouseItem.Article.Name;
            this.UM = wh.WarehouseItem.Article.UnitOfMeasure.Code;
            this.Quantity = wh.Quantity;
            this.Reserved = wh.Reserved;
            this.Total = wh.Total;
            this.AverageCost = wh.AverageCost;
            this.Amount = wh.Total * wh.AverageCost;

            this.ID_Lot = wh.ID_Lot;
            this.Lot = wh.Lot;
            this.SpecificCost = wh.SpecificCost;
            this.Subtotal = wh.Total * wh.SpecificCost;
            this.PurchaseOrderId = wh.PurchaseOrderId_FK;

            if (wh.PurchaseOrder != null) {
                this.PO_Folio = wh.PurchaseOrder.Folio.ToString();
                this.DirectPurchase = wh.PurchaseOrder.DirectPurchase;
            }
            this.HistoricGeneral = wh.HistoricGeneral;

            if (wh.PurchaseOrder != null)
            {
                if (wh.PurchaseOrder.Reception.Where(w => w.Cancel != true).Count() != 0)
                {
                    this.ReceptionDate = wh.PurchaseOrder.Reception.Where(w => w.Cancel != true).FirstOrDefault().Created_Date;
                    this.DaysPassed = (wh.Created_Date - this.ReceptionDate.Value).Days;
                }
                this.Provider = wh.PurchaseOrder.Provider.Name;
                this.TypeProduct = wh.WarehouseItem.Article.SubGroup.Group.Name;
                this.Country = wh.WarehouseItem.Article.SubGroup.Name;
                this.Cost = wh.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Complement == true).Sum(s => s.Expense_Amount);
                 
                if (wh.WarehouseItem.Warehouse_Lot.Any(w => w.Lot == this.Lot))
                {
                    var wli = wh.WarehouseItem.Warehouse_Lot.Where(w => w.Lot == this.Lot).FirstOrDefault().Warehouse_LotItem.FirstOrDefault();

                    var LotItemParent = GetLotItemParent(wli);


                    if (wli.TransformationMaterialItemLot.Count() != 0 && LotItemParent.ReceptionItem.Count == 0)
                    {
                        var WITEM = wli.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                        var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;

                        this.ReceptionDate = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == false).FirstOrDefault().ReceptionDate;
                        this.DaysPassed = (wh.Created_Date.AddDays(-1) - this.ReceptionDate.Value).Days;
                    }


                    if (LotItemParent.TransformationMaterialItemLot.Count() != 0 && LotItemParent.ReceptionItem.Count == 0)
                    {
                        var WITEM = LotItemParent.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                        var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;

                        this.ReceptionDate = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == false).FirstOrDefault().ReceptionDate;
                        this.DaysPassed = (wh.Created_Date.AddDays(-1) - this.ReceptionDate.Value).Days;
                    }
                }
            }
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
        public HistoricWarehouseVM() { }
    }
}