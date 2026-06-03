using ITNS.ERP.Model;

using ITNS.ERP.Web.ViewModels.Purchases.EntryNote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.ReceptionsManifiesto
{
    public class ReceptionsManifiestoItemVM 
    {
        public int? Id { get; set; }
        public int? ArticleId { get; set; }
        public int? NumberPallet { get; set; }
        public int? NumberBox { get; set; }
        public decimal? GrossWeigth { get; set; }
        public decimal? NetWeigth { get; set; }
        public decimal? PalletWeigth { get; set; }
        public decimal? BoxAverageWeigth { get; set; }
        public List<ReceptionsManifiestoItemItemsVM> LstItemsItems { get; set; }

        public int? UnitOfMeasureConversionId { get; set; }
        public string UnitOfMeasureConversion { get; set; }
        public string Observations { get; set; }
        public decimal? TotalWeight { get; set; }

        public decimal Quantity { get; set; }
        public decimal ToDeliver { get; set; }
        public decimal Delivered { get; set; }
        public decimal? ToReceive { get; set; }
        public string Article { get; set; }
        public int POItemId { get; set; }
        public decimal? UnitCost { get; set; }
        public string NoSerie { get; set; }
        public string Shelf { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; }

        public ReceptionsManifiestoItemVM(ReceptionItem ri)
        {
            this.Id = ri.Id;
            this.ArticleId = ri.PurchaseOrderItem.Cat_ArticleId_FK.Value;
            this.Article = ri.PurchaseOrderItem.Article.Name;
            this.Observations = ri.Observations;
            this.UnitOfMeasureConversionId = ri.UnitOfMeasureConversionId_FK;
            this.UnitOfMeasureConversion = ri.UnitOfMeasureConversion == null ? ri.PurchaseOrderItem.Article.UnitOfMeasure.Code : ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.TotalWeight = ri.ToReceive;

            this.Quantity = ri.PurchaseOrderItem.Quantity;
            this.ToDeliver = ri.PurchaseOrderItem.CurrentQuantity;
            this.Delivered = ri.PurchaseOrderItem.Quantity - ri.PurchaseOrderItem.CurrentQuantity;

            if (ri.ReceptionItemManifiesto != null)
            {
                this.PalletWeigth = ri.ReceptionItemManifiesto.Sum(a => a.PalletWeight);
                this.NetWeigth = ri.ReceptionItemManifiesto.Sum(a => a.NetWeight);

                List<ReceptionsManifiestoItemItemsVM> LstItemItems = new List<ReceptionsManifiestoItemItemsVM>();
                foreach (var item in ri.ReceptionItemManifiesto)
                    LstItemItems.Add(new ReceptionsManifiestoItemItemsVM(item));

                

                this.LstItemsItems = LstItemItems;
                //this.Completed = LstNoteItemItems.All(a => a.Completed);
                //this.ItsAlreadyHasACost = LstNoteItemItems.All(a => a.UnitCost > 0);
                //this.IsItPaidInCash = LstNoteItemItems.FirstOrDefault().IsItPaidInCash;

                
            }
            this.POItemId = ri.PO_PurchaseOrderItemId_FK;
        }
        public ReceptionsManifiestoItemVM(ReceptionItemManifiesto rim)
        {
            this.Id = rim.Id;

            this.Article = rim.Article.Name;
            this.ArticleId = rim.CatArticle_ItemId_FK;
            this.NumberPallet = rim.NumberPallet;
            this.NumberBox = rim.NumberBox;
            this.GrossWeigth = rim.GrossWeight;
            this.NetWeigth = rim.NetWeight;
            this.PalletWeigth = rim.PalletWeight;
            this.BoxAverageWeigth = rim.BoxAverangeWeight;
            this.POItemId = rim.ReceptionItem.PO_PurchaseOrderItemId_FK;
            this.GroupId = rim.Article.SubGroup.Cat_GroupId_FK;
            this.GroupName= rim.Article.SubGroup.Name;
        }

        public ReceptionsManifiestoItemVM() { }
        
    }
}