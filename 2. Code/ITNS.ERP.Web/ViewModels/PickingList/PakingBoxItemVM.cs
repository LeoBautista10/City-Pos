using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using Newtonsoft.Json;
using System.Collections.Generic; 

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PakingBoxVM
    {
        public PakingBoxVM()
        { }
        public int Id { get; set; }
        public int Folio { get; set; }
        public string FolioComplet { get; set; }
        public string NoTracking { get; set; }
        public string Status { get; set; }
        public int StatusId { get; set; }
        public int PickingId { get; set; }
        public List<PakingBoxItemVM> box { get; set; }
        public List<PakingBoxItemVM> Picking { get; set; }
        public PackingBoxShipToVM Shipto { get; set; }
        public PackingBoxShipToVM ShiptoCompany { get; set; }
        public string JsonShipto { get; set; } 
        public string CustumerName { get; set; }
        public string OvFolio { get; set; }
        public string PrviderName { get; set; }
        public decimal? Weight { get; set; }

        public PakingBoxVM(PackingBox v)
        {
            this.PickingId = v.PickingListId_FK;
            this.Folio = v.Folio;
            this.FolioComplet = v.PickingList.Sale.Company.CompanyStartFolio.PrefixPickingList + v.PickingList.Folio + " - " + v.Folio;
            this.NoTracking = v.NoTracking;
            this.Status = v.PackingBoxStatus.Name;
            this.StatusId = v.PackingBoxStatusId_FK;
            this.Id = v.Id;
            box = new List<PakingBoxItemVM>();
            foreach (var b in v.PackingBox_WarehouseItem)
            {
                box.Add(new PakingBoxItemVM(b));
            }
            Picking = new List<PakingBoxItemVM>();
            foreach (var b in v.PackingBox_PickingItem)
            {
                Picking.Add(new PakingBoxItemVM(b));
            }

            if (v.PackingBox_ShipTo.Count == 0)
            {
                Shipto = new PackingBoxShipToVM(v.PickingList.Sale.CustomerShipTo);
                Shipto.PackingBoxId = v.Id;
                JsonShipto = JsonConvert.SerializeObject(Shipto);
            }
            else
            {
                foreach (var b in v.PackingBox_ShipTo)
                {
                    Shipto = new PackingBoxShipToVM(b);
                    JsonShipto = JsonConvert.SerializeObject(Shipto);
                }
            }

            this.CustumerName = v.PickingList.Sale.Customer.Name;
            this.OvFolio = v.PickingList.Sale.Company.CompanyStartFolio.PrefixSale+v.PickingList.Sale.Folio;
            this.ShiptoCompany = new PackingBoxShipToVM(v.PickingList.Sale.Company);
            this.PrviderName = v.Provider==null?"": v.Provider.Name;
            this.Weight = v.Weight;
        }

    }
    public class PakingBoxItemVM
    {
        public PakingBoxItemVM() { }
        public PakingBoxItemVM(PackingBox_WarehouseItem b)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(b.Warehouse_LotItem);

            this.Article = b.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code + " | " + b.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
            this.ArticleCode = b.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
            this.Serie = b.Warehouse_LotItem.NoSerie;
            this.Lot = b.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolioBox = LotItemOriginal.Folio;
            this.AddQuantity = b.Quantity;
        } 
        public PakingBoxItemVM(PackingBox_PickingItem b)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(b.PickingListItemLot.Warehouse_LotItem);
            this.Article = b.PickingListItemLot.PickingListItem.SaleItem.Article.Code +" | "+ b.PickingListItemLot.PickingListItem.SaleItem.Article.Name;
            this.ArticleCode = b.PickingListItemLot.PickingListItem.SaleItem.Article.Code;
            this.Serie = b.PickingListItemLot.Warehouse_LotItem.NoSerie;
            this.Lot = b.PickingListItemLot.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolioBox = LotItemOriginal.Folio;
            this.AddQuantity = b.Quantity;
        }
        public string ArticleCode { get; set; }
        public string Article { get; set; }
        public int LotItemFolioBox { get; set; }
        public int Lot { get; set; }
        public string Serie { get; set; }
        public decimal AddQuantity { get; set; } 

    }
}