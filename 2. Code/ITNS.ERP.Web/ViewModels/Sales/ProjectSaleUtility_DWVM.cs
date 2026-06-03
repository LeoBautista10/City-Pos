using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class ProjectSaleUtility_DWVM
    {
        public string DocumentWarehouse { get; set; }
        public string Article { get; set; }
        public string UnitOfMeasure { get; set; }
        public int Lot { get; set; }
        public int LotItemFolio { get; set; }
        public decimal Requested { get; set; }
        public decimal Delivered { get; set; }
        public decimal Returned { get; set; }
        public decimal Used { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Subtotal { get; set; }


        public ProjectSaleUtility_DWVM(DocumentWarehouseItemLot dwil)
        {
            this.Article = string.Format("{0} | {1}"
                ,dwil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                ,dwil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );
            this.UnitOfMeasure = dwil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.Lot = dwil.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = dwil.Warehouse_LotItem.Folio;
            this.DocumentWarehouse = string.Format("{0}{1}"
                ,dwil.DocumentWarehouseItem.DocumentWarehouse.Company.CompanyStartFolio.PrefixDocumentWarehouse
                ,dwil.DocumentWarehouseItem.DocumentWarehouse.Folio
                );
            this.Requested = dwil.DocumentWarehouseItem.Quantity;
            this.Delivered = dwil.Quantity;
            this.Returned = dwil.ReturnDocumentWarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum();
            this.Used = this.Delivered - this.Returned;
            //this.AverageCost = dwil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;
            this.UnitCost = dwil.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            this.Subtotal = this.UnitCost * this.Used;
        }

        public ProjectSaleUtility_DWVM() { }
    }
}