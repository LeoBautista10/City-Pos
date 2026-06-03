using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Warehouse
{
    public class HistoricWarehouseVM
    {
        public DateTime Date { get; set; }
        public string Warehouse { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string Brand { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string UM { get; set; }
        public decimal Quantity { get; set; }
        public decimal Reserved { get; set; }

        public decimal Total { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Amount { get; set; }
        public int? ID_Lot { get; set; }
        public int? Lot { get; set; }
        public decimal? SpecificCost { get; set; }
        public string PO_Folio { get; set; }
        public DateTime? ReceptionDate { get; set; }
        public int? DaysPassed { get; set; }
        public string Provider { get; set; }
        public string TypeProduct { get; set; }
        public string Country { get; set; }
        public decimal Cost { get; set; }
        public decimal? TotalXSpecificCost { get; set; }
        public HistoricWarehouseVM() { }
        public HistoricWarehouseVM(WarehouseItem_Historical wh)
        {
            this.Date = new DateTime(wh.Year, wh.Month, wh.Day);
            this.Warehouse = string.Format("{0} | {1}"
                , wh.WarehouseItem.Warehouse.Code
                , wh.WarehouseItem.Warehouse.Name
                );
            this.ArticleCode = wh.WarehouseItem.Article.Code;
            this.ArticleName = wh.WarehouseItem.Article.Name;
            this.Brand = wh.WarehouseItem.Article.Cat_Brand == null ? "" : wh.WarehouseItem.Article.Cat_Brand.Name;
            this.Group = wh.WarehouseItem.Article.SubGroup.Group.Name;
            this.SubGroup = wh.WarehouseItem.Article.SubGroup.Name;
            this.UM = wh.WarehouseItem.Article.UnitOfMeasure.Code;
            this.Quantity = wh.Quantity;
            this.Reserved = wh.Reserved;
            this.Total = wh.Total;
            this.AverageCost = wh.AverageCost;
            this.Amount = wh.Total * wh.AverageCost;

            this.ID_Lot = wh.ID_Lot;
            this.Lot = wh.Lot;
            this.SpecificCost = wh.SpecificCost;
            if (wh.PurchaseOrder != null)
            {
                this.PO_Folio = wh.PurchaseOrder.Folio.ToString();
            }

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
            this.TotalXSpecificCost =Total * SpecificCost;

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

    }
}
