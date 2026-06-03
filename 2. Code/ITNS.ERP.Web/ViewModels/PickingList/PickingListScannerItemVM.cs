using ITNS.ERP.Web.Helpers;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PickingListScannerItemVM
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string ArticleShort { get; set; }
        public string UM { get; set; }
        public DateTime DateRequired { get; set; }
        public int LotItemFolio { get; set; }
        public int Lot { get; set; }
        public decimal Requested { get; set; }
        public decimal Quantity { get; set; }
        public string Observations { get; set; }
        public string Serie { get; set; }
        public bool ThisProductHasSeries { get; set; }
        public DateTime? Dateexpired { get; set; }
        public string Ubication { get; set; }
        public string Warehouse { get; set; }
        public decimal? QuantityBaseInventory { get; set; }
        public PickingListScannerItemVM(Model.PickingListItemLot plil,decimal UM_Equivalent)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(plil.Warehouse_LotItem);

            this.Id = plil.Id;
            this.Article = string.Format("{0} | {1}"
                ,plil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                ,plil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );

            this.ArticleShort = plil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code;

            this.UM = plil.PickingListItem.SaleItem.UnitOfMeasure.Code;
            this.DateRequired = plil.PickingListItem.SaleItem.RequiredDate;
            this.LotItemFolio = LotItemOriginal.Folio;// plil.Warehouse_LotItem.Folio;
            this.Lot = plil.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.Requested = plil.Quantity;


            if ( plil.Warehouse_LotItem.BoxAverangeWeight>0&& plil.Warehouse_LotItem.BoxAverangeWeight!=null && plil.PickingListItem.SaleItem.UnitOfMeasure.CodeSat != "LBR")
            {
               
                    this.Requested = (int)decimal.Round(this.Requested / (decimal)plil.Warehouse_LotItem.BoxAverangeWeight, 0, MidpointRounding.AwayFromZero);
                
              
                
            }
            else
            {
                if (UM_Equivalent != 1)
                    this.Requested = (int)decimal.Round(this.Requested * UM_Equivalent, 0, MidpointRounding.AwayFromZero);
            }

           




            if (plil.PickingListItem.AssortedQuantity != 0 && plil.PickingListItem.AssortedQuantity !=null)
            {
                this.Quantity = this.Requested< plil.PickingListItem.AssortedQuantity ? this.Requested: plil.PickingListItem.AssortedQuantity.Value;
            } 
            this.Observations =  plil.PickingListItem.Observations;

            this.Dateexpired = LotItemOriginal.ExpireDate;
            this.Warehouse = plil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code+" | "+ plil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.Ubication = plil.Warehouse_LotItem.Warehouse_Ubication == null ? "" : (
                plil.Warehouse_LotItem.Warehouse_Ubication.Warehouse.Code +
                plil.Warehouse_LotItem.Warehouse_Ubication.Ubication_X+ 
                plil.Warehouse_LotItem.Warehouse_Ubication.Ubication_Y+ 
                plil.Warehouse_LotItem.Warehouse_Ubication.Ubication_Z);

                //if (LotItemOriginal.ReceptionItem.Any())
                //{
                //    this.ThisProductHasSeries = !string.IsNullOrEmpty(LotItemOriginal.ReceptionItem.FirstOrDefault().NoSerialized);
                //    this.Serie = this.ThisProductHasSeries ? LotItemOriginal.ReceptionItem.FirstOrDefault().NoSerialized : "";
                //}

            this.ThisProductHasSeries = plil.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Serialized;
            this.Serie = LotItemOriginal.NoSerie;
        }

        public PickingListScannerItemVM() { }
    }
}