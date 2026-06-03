using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PickingListItemLotVM
    {
        public int? Pil_PickingListItemId { get; set; }
        public int? WHS_WarehouseLotItemId    { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantitySupplied { get; set; }

        public string Lot { get; set; }
        public int? LotId { get; set; } 
        public decimal? Existence { get; set; }
        public int LotItemFolio { get; set; }
        public string OrderSale { get; set; }
        public string PurchaseOrder { get; set; }
        public string Ubication { get; set; }
        public string ExpirationDate { get; set; }
        public string Warehouse { get; set; }
        public string WarehouseCode { get; set; }
        public DateTime? Date_Expiration { get; set; }
        public string Serie { get; set; }
        public bool? ThisProductHasSeries { get; set; }
        public bool? IsItChecked { get; set; }
        public string Article { get; set; }
        public string UnitOfMeasure { get; set; }
        public DateTime RequiredDate { get; set; }
        public decimal? QuantityBaseInventory { get; set; }
        public string CodeSat { get; set; }
        public decimal? Cases { get; set; }
        public decimal? CaseAvgWeight { get; set; }
        public int UnitOfMeasureId { get; set; }
        public PickingListItemLotVM(Warehouse_LotItem l, int lot)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(l);

            this.Warehouse = l.Warehouse_Lot.WarehouseItem.Warehouse.Code + " | " + l.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.WarehouseCode = l.Warehouse_Lot.WarehouseItem.Warehouse.Code;
            this.WHS_WarehouseLotItemId = l.WHS_WarehouseLotId_FK;
            this.LotId = l.Id;
            this.Lot = string.Format("{0}", lot);
            this.Quantity = l.CurrentQuantity;
            this.Existence = l.CurrentQuantity;
            this.LotItemFolio = LotItemOriginal.Folio;
            this.Ubication = l.Warehouse_Ubication == null ? "" : (
                l.Warehouse_Ubication.Warehouse.Code +
                l.Warehouse_Ubication.Ubication_X +
                l.Warehouse_Ubication.Ubication_Y +
                l.Warehouse_Ubication.Ubication_Z);

            this.ExpirationDate = l.ExpireDate == null ? "" : l.ExpireDate.Value.ToShortDateString();
            this.Date_Expiration = l.ExpireDate;

            if (LotItemOriginal.PlanningFinishedProduct != null && LotItemOriginal.PlanningFinishedProduct.Count > 0)
            {
                this.OrderSale = string.Format("{0}{1}"
                    , LotItemOriginal.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                    , LotItemOriginal.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Folio
                );
            }

            if (LotItemOriginal.ReceptionItem.Any())
            {
                this.PurchaseOrder = string.Format("{0}{1}", LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder,
                    LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio
                    );
            }
            this.ThisProductHasSeries = (!string.IsNullOrEmpty(LotItemOriginal.NoSerie) && l.Warehouse_Lot.WarehouseItem.Article.Serialized);

            List<string> Noserie = this.ThisProductHasSeries == true ? LotItemOriginal.NoSerie.Split(',').ToList() : new List<string>();

            if (Noserie.Count == 0)
                this.Serie = this.ThisProductHasSeries == true ? LotItemOriginal.NoSerie : "";//.ReceptionItem.FirstOrDefault().NoSerialized : "";
            else
                this.Serie = Noserie[0];
            this.QuantitySupplied = 0;

            this.CaseAvgWeight = LotItemOriginal.BoxAverangeWeight;
        }

        public PickingListItemLotVM(Warehouse_LotItem l, decimal? UM_Conversion_equivalent, bool CodeUM)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(l);

            this.Warehouse =string.Format("{0} | {1}", l.Warehouse_Lot.WarehouseItem.Warehouse.Code , l.Warehouse_Lot.WarehouseItem.Warehouse.Name);
            this.WarehouseCode = l.Warehouse_Lot.WarehouseItem.Warehouse.Code;
            this.WHS_WarehouseLotItemId = l.WHS_WarehouseLotId_FK;
            this.LotId = l.Id;
            this.Lot = string.Format("{0}", l.Warehouse_Lot.Lot);
            this.Quantity = l.CurrentQuantity;
            this.Existence = l.CurrentQuantity;
            this.LotItemFolio = LotItemOriginal.Folio;
            this.Ubication = l.Warehouse_Ubication == null ? "" : string.Format("{0}{1}{2}{3}", l.Warehouse_Ubication.Warehouse.Code,
                                                                                                l.Warehouse_Ubication.Ubication_X,
                                                                                                l.Warehouse_Ubication.Ubication_Y,
                                                                                                l.Warehouse_Ubication.Ubication_Z);
            
            
            
            this.ExpirationDate = "";
            if (l.Warehouse_Lot.WarehouseItem.Article.Expire && l.ExpireDate != null)
            {
                this.ExpirationDate = l.ExpireDate == null ? "" : l.ExpireDate.Value.ToShortDateString();
                this.Date_Expiration = l.ExpireDate;
            }
            this.UnitOfMeasureId = l.Warehouse_Lot.WarehouseItem.Article.Cat_UnitOfMeasureId_FK;

            if (LotItemOriginal.PlanningFinishedProduct != null && LotItemOriginal.PlanningFinishedProduct.Count > 0)
            {
                this.OrderSale = string.Format("{0}{1}"
                    , LotItemOriginal.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                    , LotItemOriginal.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Folio
                );
            }

            if (LotItemOriginal.ReceptionItem.Any())
            {
                this.PurchaseOrder = string.Format("{0}{1}", LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder,
                    LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio
                    );
            }

            this.ThisProductHasSeries = (!string.IsNullOrEmpty(LotItemOriginal.NoSerie) && l.Warehouse_Lot.WarehouseItem.Article.Serialized);

            List<string> Noserie = this.ThisProductHasSeries == true ? LotItemOriginal.NoSerie.Split(',').ToList() : new List<string>();

            if (Noserie.Count == 0)
                this.Serie = this.ThisProductHasSeries == true ? LotItemOriginal.NoSerie : "";
            else
                this.Serie = Noserie[0];
            this.QuantitySupplied = 0;

            if (LotItemOriginal.BoxAverangeWeight!=null && LotItemOriginal.BoxAverangeWeight>0 && !CodeUM)
            {
                this.Quantity = (int)decimal.Round(this.Quantity.Value / (decimal)LotItemOriginal.BoxAverangeWeight, 0, MidpointRounding.AwayFromZero);
            }
            else
            {
                if (UM_Conversion_equivalent != null && UM_Conversion_equivalent != 1)
                {

                    this.Quantity = (int)decimal.Round(this.Quantity.Value * UM_Conversion_equivalent.Value, 0, MidpointRounding.AwayFromZero);
                    this.Existence = this.Quantity;

                }
            }

            this.CaseAvgWeight = LotItemOriginal.BoxAverangeWeight;

            if (LotItemOriginal.BoxAverangeWeight != null && LotItemOriginal.BoxAverangeWeight > 0)
            {
                this.Cases= (int)decimal.Round(this.Quantity.Value / (decimal)LotItemOriginal.BoxAverangeWeight, 0, MidpointRounding.AwayFromZero);
            }
            
        }

        public PickingListItemLotVM(PickingListItemLot l)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(l.Warehouse_LotItem);

            this.WarehouseCode = l.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code;
            this.Warehouse = l.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code + " | " + l.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;

            this.Ubication = l.Warehouse_LotItem.Warehouse_Ubication == null ? "" : (
                l.Warehouse_LotItem.Warehouse_Ubication.Warehouse.Code +
                l.Warehouse_LotItem.Warehouse_Ubication.Ubication_X +
                l.Warehouse_LotItem.Warehouse_Ubication.Ubication_Y +
                l.Warehouse_LotItem.Warehouse_Ubication.Ubication_Z);

            this.ExpirationDate = l.Warehouse_LotItem.ExpireDate == null ? "" : l.Warehouse_LotItem.ExpireDate.Value.ToShortDateString();
            this.Date_Expiration = l.Warehouse_LotItem.ExpireDate;

            this.Lot = string.Format("{0}", l.Warehouse_LotItem.Warehouse_Lot.Lot);
            this.Pil_PickingListItemId = l.Pil_PickingListItemId_FK;
            this.WHS_WarehouseLotItemId = l.WHS_WarehouseLotItemId_FK;
            this.QuantitySupplied = l.Quantity;
            this.LotId = l.WHS_WarehouseLotItemId_FK;
            this.Quantity = l.Quantity;
            this.Existence = l.Warehouse_LotItem.CurrentQuantity;
            this.LotItemFolio = LotItemOriginal.Folio;
            this.Serie = LotItemOriginal.NoSerie;
            try
            {
                if (LotItemOriginal.PlanningFinishedProduct != null && LotItemOriginal.PlanningFinishedProduct.Count > 0)
                {
                    this.OrderSale = string.Format("{0}{1}"
                        ,LotItemOriginal.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                        ,LotItemOriginal.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Folio
                    );
                }
            }
            catch { }

            try
            {
                if (LotItemOriginal.ReceptionItem.Any())
                {
                    this.PurchaseOrder = string.Format("{0}{1}", LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder,
                        LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio
                        );


                    this.ThisProductHasSeries = !string.IsNullOrEmpty(LotItemOriginal.ReceptionItem.FirstOrDefault().NoSerialized);
                    this.Serie = this.ThisProductHasSeries==true ? LotItemOriginal.ReceptionItem.FirstOrDefault().NoSerialized : "";
                }

            }
            catch 
            {

                
            }
        }

        public PickingListItemLotVM(PickingListItemLot l, string index)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(l.Warehouse_LotItem);

            this.WarehouseCode = l.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code;
            this.Lot = string.Format("{0}", l.Warehouse_LotItem.Warehouse_Lot.Lot);
            this.Pil_PickingListItemId = l.Pil_PickingListItemId_FK;
            this.WHS_WarehouseLotItemId = l.WHS_WarehouseLotItemId_FK;
            this.QuantitySupplied = l.Quantity;
            this.LotId = l.WHS_WarehouseLotItemId_FK;
            this.Quantity = l.Quantity;
            this.Existence = l.Warehouse_LotItem.CurrentQuantity;
            this.LotItemFolio = LotItemOriginal.Folio;
        }


        public PickingListItemLotVM() { }

    }
}