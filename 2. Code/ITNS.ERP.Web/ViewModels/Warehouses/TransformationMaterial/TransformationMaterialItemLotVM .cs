using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.TransformationMaterial
{
    public class TransformationMaterialItemLotVM
    {
        public int? WHS_WarehouseLotItemId { get; set; }
        public int? TransformationMaterialItemId { get; set; } 
        public string Lot { get; set; }
        public int? LotId { get; set; }
        public int? LotItemFolio { get; set; }
        public decimal? Existence { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? AverageCost { get; set; }
        public string PurchaseOrder { get; set; }
        public decimal? BoxWeight { get; set; }

        public TransformationMaterialItemLotVM(Warehouse_LotItem l, int lot)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(l);
            

            this.WHS_WarehouseLotItemId = l.WHS_WarehouseLotId_FK;
            this.LotId = l.Id;
            this.Lot = LotItemOriginal.Warehouse_Lot.Lot.ToString();//string.Format("{0}", lot);
            this.Quantity = l.CurrentQuantity;
            this.Existence = l.CurrentQuantity;
            this.LotItemFolio = LotItemOriginal.Folio;
            if(l.Warehouse_Lot.WarehouseItem.Warehouse.Company.CompanySystemAlteration.TransformationMaterialMerma==false)
                this.AverageCost = l.Warehouse_Lot.WarehouseItem.Article.AverageCost;
            else
                this.AverageCost = l.Warehouse_Lot.UnitCost;

            this.BoxWeight = LotItemOriginal.BoxAverangeWeight??0;


            var Lot = l;
            if (l.ReceptionItem.Count != 0)
            {
                this.PurchaseOrder = l.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio.ToString();
            }
            while (Lot.WHS_WarehouseLotItem_ParentId_FK != null)
            {
                Lot = Lot.Warehouse_LotItem_Parent;

                if (Lot.ReceptionItem.Count != 0)
                {
                    this.PurchaseOrder = Lot.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio.ToString();
                    break;
                }
            }
        }

        public TransformationMaterialItemLotVM(Model.TransformationMaterialItemLot l)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(l.Warehouse_LotItem);
            this.WHS_WarehouseLotItemId = l.WHS_WarehouseLotItemId_FK;
            this.LotId = l.Warehouse_LotItem.WHS_WarehouseLotId_FK;
            this.LotItemFolio = LotItemOriginal.Folio;
            this.Quantity = l.Quantity;
            this.Lot = LotItemOriginal.Warehouse_Lot.Lot.ToString();
            this.Existence = 0;
            this.TransformationMaterialItemId = l.Id;
            this.AverageCost = LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.AverageCost;
            this.BoxWeight = LotItemOriginal.BoxAverangeWeight ?? 0;


            try
            {
                if (LotItemOriginal.ReceptionItem != null && LotItemOriginal.ReceptionItem.Count>0)
                    this.PurchaseOrder = LotItemOriginal.ReceptionItem.First()?.PurchaseOrderItem.PurchaseOrder.Folio.ToString();

            }
            catch (Exception e)
            {

                throw;
            }  

            

        }
        public TransformationMaterialItemLotVM()
        {

        }

    }
}