using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Warehouse
{
    public class WarehouseLotVM
    {
        public int Folio { get; set; }
        public int LotItemId { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public int? ParentFolio { get; set; }
        public string Shelf { get; set; }
        public int ArticleId { get; set; }
        public string ItemCode { get; set; }
        public string Article { get; set; }
        public string Brand { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string UnitOfMeasure { get; set; }
        public int Lot { get; set; }
        public int POId { get; set; }
        public string PO { get; set; }
        public int ReceptionId { get; set; }
        public string Reception { get; set; }
        public DateTime? ReceptionDate { get; set; }
        public int? DaysPassed { get; set; }
        public string Order { get; set; }
        public string Planning { get; set; }
        public bool IntegratedCost { get; set; }
        public bool TemporaryImport { get; set; }
        public decimal UnitCost { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Quantity { get; set; }
        public decimal CurrentQuantity { get; set; }
        public decimal Reserved { get; set; }
        public decimal TotalCurrentQuantity { get; set; }
        public List<int> TypeArticle { get; set; }
        public int? ConsolidatedFolio { get; set; }

        public string Serial { get; set; }
        public DateTime? ExpireDate { get; set; }
        public bool Expires { get; set; }
        public int ProviderId { get; set; }
        public string ProviderName { get; set; }

        public List<int> Lst_LotItemId { get; set; }
        //  public string Json_Lst_LotItemId { get; set; }

        public string PalletDescription { get; set; }

        public int? RotationPTDays { get; set; }
        public DateTime? LastMovementDay { get; set; }
        public int? PlanningId { get; set; }
        public DateTime? PlanningDate { get; set; }
        public int? PlanningDay { get; set; }
        public int? OrderId { get; set; }
        public string NoSerie { get; set; }
        public string Class { get; set; }
        public DateTime? PackingDate { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? SubTotalUnitCost { get; set; }
        public int WarehouseItemId { get; set; }
        public WarehouseLotVM(Warehouse_LotItem wli)
        {
            var LotItemParent = GetLotItemParent(wli);

            this.Folio = LotItemParent.Folio;
            this.LotItemId = wli.Id;
            Lst_LotItemId = new List<int>() { wli.Id };
            //Json_Lst_LotItemId = JsonConvert.SerializeObject(this.Lst_LotItemId);
            this.WarehouseItemId = wli.Warehouse_Lot.WHS_WarehouseItemId_FK;
            if (wli.Warehouse_LotItem_Parent != null)
            {
                this.ParentFolio = GetFolioParent(wli);
                //this.ParentFolio = wli.Warehouse_LotItem_Parent.Folio;
            }

            this.WarehouseId = wli.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}"
                , wli.Warehouse_Lot.WarehouseItem.Warehouse.Code
                , wli.Warehouse_Lot.WarehouseItem.Warehouse.Name
                );
            this.Shelf = wli.Shelf;

            this.ItemCode = wli.Warehouse_Lot.WarehouseItem.Article.Code;
            this.Article = wli.Warehouse_Lot.WarehouseItem.Article.Name.Replace(@"""", @"\""").Replace("'", "\'");

            this.TypeArticle = new List<int>();
            this.TypeArticle = wli.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Select(s => s.Sys_TypeProductId_FK).ToList();

            this.ArticleId = wli.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
            this.Brand = (wli.Warehouse_Lot.WarehouseItem.Article.Cat_Brand != null ? wli.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name : "");
            this.Group = (wli.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group != null ? wli.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Name : "");
            this.SubGroup = (wli.Warehouse_Lot.WarehouseItem.Article.SubGroup != null ? wli.Warehouse_Lot.WarehouseItem.Article.SubGroup.Name : "");
            this.Class = (wli.Warehouse_Lot.WarehouseItem.Article.Class != null ? wli.Warehouse_Lot.WarehouseItem.Article.Class.Name : "");

            this.UnitOfMeasure = string.Format(
                "{0} | {1}"
                , wli.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code
                , wli.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Name
                );
            this.Lot = wli.Warehouse_Lot.Lot;

            if (wli.Consolidated == true)
            {
                var ConsolidatedItem = wli.ConsolidatedItem.FirstOrDefault(a => a.Consolidated.Active == true);
                if (ConsolidatedItem != null)
                    this.ConsolidatedFolio = ConsolidatedItem.Consolidated.Folio;
            }

            #region References

            //PO
            if (LotItemParent.ReceptionItem.Any())
            {
                this.POId = LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PO_PurchaseOrderId_FK;
                this.PO = string.Format("{0}{1}"
                    , LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                    , LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio
                );
                this.ReceptionId = LotItemParent.ReceptionItem.FirstOrDefault().Reception.Id;
                this.Reception = string.Format("{0}{1}"
                    , LotItemParent.ReceptionItem.FirstOrDefault().Reception.Company.CompanyStartFolio.PrefixReception
                    , LotItemParent.ReceptionItem.FirstOrDefault().Reception.Folio
                );
                this.ProviderId = LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Cat_ProviderId_FK;
                this.ProviderName = string.Format("{0} | {1}"
                    , LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Provider.Code
                    , LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Provider.Name
                );

                this.ReceptionDate = LotItemParent.ReceptionItem.FirstOrDefault().Reception.Created_Date;
                this.PackingDate = LotItemParent.PackingDate;
                this.DaysPassed = (DateTime.Now - this.ReceptionDate.Value).Days;
                this.NoSerie = LotItemParent.ReceptionItem.FirstOrDefault().NoSerialized;

                if (LotItemParent.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Quotation.RequisitionItem.FirstOrDefault()?.Requisition?.Sale != null)
                {
                    var Sale_Rel = LotItemParent.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Quotation.RequisitionItem.FirstOrDefault().Requisition.Sale;
                    this.OrderId = Sale_Rel.Id;

                    this.Order = string.Format("{0}{1}"
                        , Sale_Rel.Company.CompanyStartFolio.PrefixSale
                        , Sale_Rel.Folio
                    );
                }

            }
            if (wli.TransformationMaterialItemLot.Count() != 0 && LotItemParent.ReceptionItem.Count == 0)
            {
                var WITEM = wli.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                var LotItemOriginal2 = GetLotItemParent(WI);
                this.PO = string.Format("{0}{1}"
                   , wli.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixPurchaseOrder
                   , (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio.ToString() : "")
               );
                this.POId = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                this.ReceptionDate = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == false).FirstOrDefault().ReceptionDate;
                this.DaysPassed = (DateTime.Now - this.ReceptionDate.Value).Days;
            }
            else
                        if (LotItemParent.TransformationMaterialItemLot.Count() != 0)
            {
                var WITEM = LotItemParent.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                var LotItemOriginal2 = GetLotItemParent(WI);
                this.PO = string.Format("{0}{1}"
                   , wli.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanyStartFolio.PrefixPurchaseOrder
                   , (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio.ToString() : "")
               );
                this.POId = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                this.ReceptionDate = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == false).FirstOrDefault().ReceptionDate;
                this.DaysPassed = (DateTime.Now - this.ReceptionDate.Value).Days;
            }

            //ORDER
            if (LotItemParent.PlanningFinishedProduct.Any())
            {
                this.OrderId = LotItemParent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.SA_SaleId_FK;
                this.Order = string.Format("{0}{1}-{2}"
                    , LotItemParent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                    , LotItemParent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Folio
                    , LotItemParent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Index
                );
                this.PlanningId = LotItemParent.PlanningFinishedProduct.FirstOrDefault().Pln_PlanningHeadId_FK;
                this.Planning = string.Format("{0}{1}"
                    , LotItemParent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                    , LotItemParent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.Folio
                );
                this.PlanningDate = LotItemParent.PlanningFinishedProduct.FirstOrDefault().Created_Date;
                TimeSpan Difference = DateTime.Now - this.PlanningDate.Value;
                this.PlanningDay = Convert.ToInt32(Difference.TotalDays);
            }

            if (wli.Warehouse_Lot.Modified_Date != null)
            {
                this.LastMovementDay = wli.Warehouse_Lot.Modified_Date;
                TimeSpan Difference = DateTime.Now - wli.Warehouse_Lot.Modified_Date.Value;
                this.RotationPTDays = Convert.ToInt32(Difference.TotalDays);
            }
            else
            {
                this.LastMovementDay = wli.Warehouse_Lot.Created_Date;
                TimeSpan Difference = DateTime.Now - wli.Warehouse_Lot.Created_Date;
                this.RotationPTDays = Convert.ToInt32(Difference.TotalDays);
            }
            #endregion

            this.TemporaryImport = wli.Warehouse_Lot.TemporaryImport;
            this.IntegratedCost = wli.Warehouse_Lot.IntegratedCost;
            this.Quantity = wli.Quantity;
            this.CurrentQuantity = wli.CurrentQuantity;
            this.Reserved = wli.Warehouse_Reserved == null ? 0 : wli.Warehouse_Reserved.Quantity;
            if (wli.Warehouse_Lot.UnitCost == 0)
                this.TotalCurrentQuantity = 0;
            else
                this.TotalCurrentQuantity = this.CurrentQuantity + this.Reserved;
            this.UnitCost = wli.Warehouse_Lot.UnitCost;
            this.AverageCost = wli.Warehouse_Lot.WarehouseItem.Article.AverageCost;
            this.Subtotal = wli.Warehouse_Lot.WarehouseItem.Article.AverageCost * TotalCurrentQuantity;

            this.Serial = wli.Serial;
            this.Expires = wli.Warehouse_Lot.WarehouseItem.Article.Expire;
            if (wli.Warehouse_Lot.WarehouseItem.Article.Expire)
                this.ExpireDate = wli.ExpireDate;

            this.PalletDescription = wli.Warehouse_Lot.Warehouse_LotPallet == null ? "" : wli.Warehouse_Lot.Warehouse_LotPallet.Description;


            this.SubTotal= this.AverageCost * this.TotalCurrentQuantity;
            this.SubTotalUnitCost = this.UnitCost * this.TotalCurrentQuantity;


        }

        public WarehouseLotVM() { }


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

        public static int GetFolioParent(Warehouse_LotItem LotItem)
        {
            if (LotItem.Warehouse_LotItem_Parent != null)
            {
                var FolioParent = GetFolioParent(LotItem.Warehouse_LotItem_Parent);
                return FolioParent;
            }
            else
                return LotItem.Folio;
        }

    }
}
