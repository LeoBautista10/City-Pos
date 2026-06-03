using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Report
{
    public class InventoryLotVM
    {
        public int Lot { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public int POId { get; set; }
        public string POFolio { get; set; }
        public int ProviderId { get; set; }
        public string ProviderName { get; set; }
        public int ReceptionId { get; set; }
        public string ReceptionFolio { get; set; }
        public int? UMId { get; set; }
        public string UM { get; set; }
        public decimal? Quantity { get; set; }
        public DateTime ReceptionDate { get; set; }
        public DateTime? LastBillDate { get; set; }
        public string PalletDescription { get; set; }

        public InventoryLotVM(Warehouse_LotItem wli)
        {
            var LotItemParent = GetLotItemParent(wli);

            this.Lot = wli.Warehouse_Lot.Lot;
            this.WarehouseId = wli.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
            this.WarehouseName = string.Format("{0} | {1}", 
                wli.Warehouse_Lot.WarehouseItem.Warehouse.Code, 
                wli.Warehouse_Lot.WarehouseItem.Warehouse.Name
                );
            if (LotItemParent.ReceptionItem.Any())
            {
                this.POId = LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PO_PurchaseOrderId_FK;
                this.POFolio = string.Format("{0}{1}"
                    ,LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                    ,LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio
                );

                this.ReceptionId = LotItemParent.ReceptionItem.FirstOrDefault().Reception.Id;
                this.ReceptionFolio = string.Format("{0}{1}"
                    , LotItemParent.ReceptionItem.FirstOrDefault().Reception.Company.CompanyStartFolio.PrefixReception
                    , LotItemParent.ReceptionItem.FirstOrDefault().Reception.Folio
                );
                this.ReceptionDate = LotItemParent.ReceptionItem.FirstOrDefault().Reception.Created_Date;

                if ( LotItemParent.Warehouse_Lot.Warehouse_LotPallet != null)
                {
                    this.UM = string.Format("{0} | {1}"
                        ,LotItemParent.Warehouse_Lot.Warehouse_LotPallet.UnitOfMeasure.Code
                        , LotItemParent.Warehouse_Lot.Warehouse_LotPallet.UnitOfMeasure.Name
                    );
                    this.LastBillDate = LotItemParent.Warehouse_Lot.Warehouse_LotPallet.InvoiceDate;
                    this.Quantity = LotItemParent.Warehouse_Lot.Warehouse_LotPallet.Quantity;
                }

                this.ProviderId = LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Cat_ProviderId_FK;
                this.ProviderName = string.Format("{0} | {1}"
                    , LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Provider.Code
                    , LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Provider.Name
                );

                this.PalletDescription = wli.Warehouse_Lot.Warehouse_LotPallet == null ? "" : wli.Warehouse_Lot.Warehouse_LotPallet.Description;
            }
        }
        public InventoryLotVM() { }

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