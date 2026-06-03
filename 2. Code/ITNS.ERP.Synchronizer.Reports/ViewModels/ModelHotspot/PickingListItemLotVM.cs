using ITNS.ERP.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    public class PickingListItemLotVM
    {
        [JsonIgnore]
        public int? Pil_PickingListItemId { get; set; }
        [JsonIgnore]    
        public int? WHS_WarehouseLotItemId    { get; set; }
        [JsonIgnore]
        public decimal? Quantity { get; set; }
        [JsonIgnore]
        public decimal? QuantitySupplied { get; set; }
        [JsonIgnore]

        public string Lot { get; set; }
        [JsonIgnore]
        public int? LotId { get; set; }
        [JsonIgnore]
        public decimal? Existence { get; set; }
        [JsonIgnore]
        public int LotItemFolio { get; set; }
        [JsonIgnore]
        public string OrderSale { get; set; }
        public string PO { get; set; }
        [JsonIgnore]
        public string Serie { get; set; }
        [JsonIgnore]
        public bool? ThisProductHasSeries { get; set; }
        [JsonIgnore]
        public bool? IsItChecked { get; set; }
        public PickingListItemLotVM(Warehouse_LotItem l, int lot)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(l);

            this.WHS_WarehouseLotItemId = l.WHS_WarehouseLotId_FK;
            this.LotId = l.Id;
            this.Lot = string.Format("{0}", lot);
            this.Quantity = l.CurrentQuantity;
            this.Existence = l.CurrentQuantity;
            this.LotItemFolio = LotItemOriginal.Folio;

            

            if (LotItemOriginal.PlanningFinishedProduct != null && LotItemOriginal.PlanningFinishedProduct.Count > 0)
            {
                this.OrderSale = string.Format("{0}{1}"
                    ,LotItemOriginal.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                    ,LotItemOriginal.PlanningFinishedProduct.FirstOrDefault().PlanningHead.SaleItem.Sale.Folio
                );
            }

            if (LotItemOriginal.ReceptionItem.Any())
            {
                this.PO = string.Format("{0}{1}", LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder,
                    LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Folio
                    );


                this.ThisProductHasSeries = !string.IsNullOrEmpty(LotItemOriginal.ReceptionItem.FirstOrDefault().NoSerialized);
                this.Serie = this.ThisProductHasSeries==true ? LotItemOriginal.ReceptionItem.FirstOrDefault().NoSerialized : "";
            }

            this.QuantitySupplied = 0;
        }

        public PickingListItemLotVM(PickingListItemLot l)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(l.Warehouse_LotItem);

            this.Lot = string.Format("{0}", l.Warehouse_LotItem.Warehouse_Lot.Lot);
            this.Pil_PickingListItemId = l.Pil_PickingListItemId_FK;
            this.WHS_WarehouseLotItemId = l.WHS_WarehouseLotItemId_FK;
            this.QuantitySupplied = l.Quantity;
            this.LotId = l.WHS_WarehouseLotItemId_FK;
            this.Quantity = l.Quantity;
            this.Existence = l.Warehouse_LotItem.CurrentQuantity;
            this.LotItemFolio = LotItemOriginal.Folio;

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
                    this.PO = string.Format("{0}{1}", LotItemOriginal.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder,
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