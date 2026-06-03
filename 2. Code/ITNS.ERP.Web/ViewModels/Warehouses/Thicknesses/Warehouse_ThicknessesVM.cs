using ITNS.ERP.Model;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Thicknesses
{
    public class Warehouse_ThicknessesVM
    {
        public int Lot { get; set; }
        public int LotItemFolio { get; set; }
        public int DocumentWarehouseId { get; set; }
        public string DocumentWarehouse { get; set; }
        public int Plates { get; set; }
        public int PlatesToRead { get; set; }
        public string Article { get; set; }
        public decimal ToleranceA { get; set; }
        public decimal ToleranceB { get; set; }
        public string MachineName { get; set; }
        public List<Warehouse_Thicknesses_ItemVM> Item { get; set; }
        public List<Warehouse_Thicknesses_ItemVM> Historical { get; set; }


        public Warehouse_ThicknessesVM(Warehouse_Thicknesses wt)
        {
            var LotParent = Helpers.Utilities.GetLotItemParent(wt.Warehouse_LotItem);

            this.Lot = wt.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = LotParent.Folio; //wt.Warehouse_LotItem.Folio;
            this.DocumentWarehouseId = wt.DcW_DocumentWarehouseId_FK;
            this.DocumentWarehouse = string.Format("{0}{1}"
                ,wt.DocumentWarehouse.Company.CompanyStartFolio.PrefixDocumentWarehouse
                ,wt.DocumentWarehouse.Folio
                );
            this.Plates = wt.Plates;
            this.PlatesToRead = wt.PlatesToRead;
            this.Article = string.Format("{0}|{1}"
                ,wt.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                ,wt.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );
            this.ToleranceA = wt.ToleranceA;
            this.ToleranceB = wt.ToleranceB;

            List<Warehouse_Thicknesses_ItemVM> Item = new List<Warehouse_Thicknesses_ItemVM>();
            if (wt.Warehouse_ThicknessesItem != null)
                foreach (var item in wt.Warehouse_ThicknessesItem)
                    Item.Add(new Warehouse_Thicknesses_ItemVM(item));
            this.Item = Item;

            List<Warehouse_Thicknesses_ItemVM> Historical = new List<Warehouse_Thicknesses_ItemVM>();
            if (wt.Warehouse_Thicknesses_Historical != null)
                foreach (var item in wt.Warehouse_Thicknesses_Historical)
                    Historical.Add(new Warehouse_Thicknesses_ItemVM(item));
            this.Historical = Historical;
            this.MachineName = wt.MachineName;
        }

        public Warehouse_ThicknessesVM() { }
    }
}