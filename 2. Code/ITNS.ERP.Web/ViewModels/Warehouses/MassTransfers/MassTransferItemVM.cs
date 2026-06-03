using ITNS.ERP.Model;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers
{
    public class MassTransferItemVM
    {
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public int? LotParentItemId { get; set; }
        public int? WarehouseItemId { get; set; }
        public int? _LotItemId { get; set; }
        public string LotItemId { get; set; }
        public string EndLotItemId { get; set; }
        public List<int> lst_LotItemId { get; set; }
        public int? LotItemFolio { get; set; }
        public int? LotId { get; set; }
        public int? Lot { get; set; }
        public string Article { get; set; }
        public int? ArticleId { get; set; }

        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string ArticleFullName { get; set; }
        public decimal? CurrentQuantity { get; set; }
        public string SCurrentQuantity { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? ToReceive { get; set; }
        public bool? Action { get; set; }
        public decimal? Received { get; set; }
        public decimal? Difference { get; set; }
        public int? ReasonId { get; set; }
        public string Comments { get; set; }
        public List<Ids_OP> LST_Ids_OPs { get; set; } 
        public string Ids_OP { get; set; } 
        public string Shelf { get; set; }
        public string Series { get; set; }
        public string LstSeries { get; set; }
        public int? TPId { get; set; }
        public string TPName { get; set; }
        public int? ItemId { get; set; }
        
        public decimal? Existence { get; set; }
        public decimal? Sale { get; set; }
        public decimal? Reorder { get; set; }
        public decimal? MaxArt { get; set; }
        public bool Serialized { get; set; }
        public string Message { get; set; }
        public string ArticleFullNamePDF { get; set; }
        public List<MassTransferItemLotsVM> Lst_MassTransferItemLots { get; set; }
        public List<MassTranferReceptionLotsVM> Lst_MassTranferReceptionLots { get; set; } = new List<MassTranferReceptionLotsVM>();
        public MassTransferItemVM(MassTransferItem mti, bool ToEdit=false)
        {
            var LotParent = Helpers.Utilities.GetLotItemParent(mti.Warehouse_LotItem_Start);
            this.Id = mti.Id;

            this.LST_Ids_OPs = new List<Ids_OP>();

            LST_Ids_OPs.Add(new Ids_OP() { Id_Item = mti.Id, LotItemId = mti.WHS_Start_WarehouseLotItemId_FK });
            this.Ids_OP=JsonConvert.SerializeObject(this.LST_Ids_OPs);
             

            this.StatusId = mti.MassTransfer.Sys_MassTransferStatusId_FK; 
            this.Shelf = "A1";
            this.LotItemId = mti.WHS_Start_WarehouseLotItemId_FK.ToString(); 
            this.EndLotItemId = mti.WHS_End_WarehouseLotItemId_FK.ToString(); 
            this.LotItemFolio = LotParent.Folio;
            this.lst_LotItemId = new List<int>() { mti.WHS_Start_WarehouseLotItemId_FK };
            this.LotId = mti.Warehouse_LotItem_Start.Warehouse_Lot.Id;
            this.Lot = mti.Warehouse_LotItem_Start.Warehouse_Lot.Lot;
            this.Article = mti.Warehouse_LotItem_Start.ArticleFullName;
            this.ArticleId = mti.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;

            this.ArticleCode = mti.Warehouse_LotItem_Start.ArticleCode;
            this.ArticleFullName = mti.Warehouse_LotItem_Start.ArticleFullName;
            this.ArticleFullNamePDF = mti.Warehouse_LotItem_Start.ArticleFullNamePDF;
            this.ArticleName = mti.Warehouse_LotItem_Start.ArticleName;

            this.Quantity = mti.Quantity;
            this.Received = mti.RealQuantity;
            this.Difference = mti.Quantity - mti.RealQuantity;
            this.Series = LotParent.NoSerie;
            this.Serialized = mti.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Serialized;
            this._LotItemId = mti.WHS_Start_WarehouseLotItemId_FK;

            if (ToEdit)
            {

                this.CurrentQuantity = mti.Quantity;
                this.CurrentQuantity += mti.Warehouse_LotItem_Start.CurrentQuantity;
                this.SCurrentQuantity = string.Format("{0:0.00}", this.CurrentQuantity);
            }
    }

        public MassTransferItemVM( )
        {  
        }
        public MassTransferItemVM(MassTransferItemResult l) 
        {
            this.Lot = l.LotFolio;
            this.LotItemFolio = l.Id;
            this.LotItemId = l.LotItemId.ToString();
            this.Article = l.Name;
            this.ArticleFullName = l.Name;
            this.CurrentQuantity = l.Existence;
            this.SCurrentQuantity = string.Format("{0:n0}", l.Existence);
            this.Quantity = 1;
            this.Series = l.Series;

        }
    }

    public class MassTransferItemLotsVM
    {
        public int WHS_WarehouseItemId { get; set; }
        public int WHS_LotItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal AverageCost { get; set; }
        public bool ItsASerial { get; set; }
        public MassTransferItemLotsVM() { }
    }
    public class MassTransferSolVM
    {
        public MassTransferSolVM() { }
        public int Id { get; set; }
        public int MassTransferId { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public string ArticleFullName { get; set; }
        public string ArticleCode { get; set; }
        public int TypeProductMassTransferId { get; set; }
        public string TypeProductMassTransfer { get; set; }
        public decimal Quantity { get; set; }
        public decimal Stock { get; set; }
        public decimal Pending { get; set; }
        public decimal Supplied { get; set; }
        public bool Serialized { get; set; }
        public string ArticleName { get; set; }
        public MassTransferSolVM(MassTransferItemSol mti)
        {
            this.Id = mti.Id;
            this.Quantity = mti.Quantity;
            this.Cat_ArticleId_FK = mti.Cat_ArticleId_FK;
            this.MassTransferId = mti.Tran_MassTransferId_FK;
            this.TypeProductMassTransferId = mti.Sys_TypeProductMassTransferId_FK;
            this.TypeProductMassTransfer = mti.TypeProductMassTransfer.Name;
            this.ArticleCode = mti.Article.Code;
            this.Supplied = mti.MassTransfer.MassTransferItem.Where(w => w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == mti.Cat_ArticleId_FK).Sum(s => s.Quantity);
            this.Pending = this.Quantity - this.Supplied;

            this.ArticleName = mti.Article.Name;

            this.ArticleFullName =  mti.Article.GetFullName_POS;
            this.Serialized = mti.Article.Serialized;

        }
    }
    public class Ids_OP { 
         public int Id_Item { get; set; }
        public int LotItemId { get; set; }

        public Ids_OP() { }
    }

    public class MassTranferReceptionLotsVM
    {
        public decimal Quantity { get; set; }
        public int WarehouseLotItemId { get; set; }

        public MassTranferReceptionLotsVM() { }
    }
}