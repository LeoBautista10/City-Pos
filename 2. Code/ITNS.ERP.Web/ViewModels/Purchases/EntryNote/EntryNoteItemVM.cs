using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.EntryNote
{
    public class EntryNoteItemVM
    {
        public int? Id { get; set; }
        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public int? UnitOfMeasureConversionId { get; set; }
        public string UnitOfMeasureConversion { get; set; }
        public string Observations { get; set; }

        public decimal? NetWeight { get; set; }
        public decimal? Tara { get; set; }
        public decimal? TotalWeight { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? SubTotal { get; set; }
        public int? RE_ReceptionItemId { get; set; }
        public int? Index { get; set; }

        public decimal? PosibleToReturn { get; set; }
        public decimal? ToReturn { get; set; }
        
        public List<EntryNoteItemItemsVM> Lst_EntryNoteItemItems { get; set; }

        public bool? Completed { get; set; }
        public bool? ItsAlreadyHasACost { get; set; }
        public bool? IsItPaidInCash { get; set; }
    
        public EntryNoteItemVM(Model.ReceptionItem ri)
        {
            
            this.Id = ri.Id;
            this.ArticleId = ri.PurchaseOrderItem.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0} | {1}", ri.PurchaseOrderItem.Article.Code, ri.PurchaseOrderItem.Article.Name);
            this.Observations = ri.Observations;
            this.UnitOfMeasureConversionId = ri.UnitOfMeasureConversionId_FK;
            this.UnitOfMeasureConversion = ri.UnitOfMeasureConversion == null ? ri.PurchaseOrderItem.Article.UnitOfMeasure.Code : ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.TotalWeight = ri.ToReceive;
            //this.UnitCost = ri.PurchaseOrderItem.UnitCost;


            if (ri.ReceptionItemItems != null)
            {
                this.Tara = ri. ReceptionItemItems.Sum(a => a.Tara);
                this.NetWeight = ri.ReceptionItemItems.Sum(a => a.NetWeight);

                List<EntryNoteItemItemsVM> LstNoteItemItems = new List<EntryNoteItemItemsVM>();
                foreach (var item in ri.ReceptionItemItems)
                    LstNoteItemItems.Add(new EntryNoteItemItemsVM(item));
                
                this.UnitCost =(LstNoteItemItems==null || LstNoteItemItems.Count==0)?0: LstNoteItemItems.FirstOrDefault().UnitCost;

                this.Lst_EntryNoteItemItems = LstNoteItemItems;
                this.Completed = LstNoteItemItems.All(a => a.Completed);
                this.ItsAlreadyHasACost = LstNoteItemItems.All(a => a.UnitCost > 0);
                this.IsItPaidInCash = LstNoteItemItems.FirstOrDefault().IsItPaidInCash;
            }

            this.SubTotal = ((this.UnitCost == null ? 0:this.UnitCost.Value) * (this.TotalWeight==null?0:this.TotalWeight.Value));

            this.PosibleToReturn =( ri.Warehouse_LotItem?.CurrentQuantity>ri.ToReceive?ri.ToReceive: ri.Warehouse_LotItem?.CurrentQuantity);

            if (this.PosibleToReturn > 0)
                this.PosibleToReturn -= (ri.Return==null?0:ri.Return.Value);

            if (this.PosibleToReturn < 0)
                this.PosibleToReturn = 0;


        }

        public EntryNoteItemVM(Model.ReceptionItemItems i)
        {

            
            this.ArticleId = i.ReceptionItem.PurchaseOrderItem.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0} | {1}", i.ReceptionItem.PurchaseOrderItem.Article.Code, i.ReceptionItem.PurchaseOrderItem.Article.Name);
            this.Observations = i.ReceptionItem.Observations;
            this.UnitOfMeasureConversionId = i.ReceptionItem.UnitOfMeasureConversionId_FK;
            this.UnitOfMeasureConversion = i.ReceptionItem.UnitOfMeasureConversion == null ? i.ReceptionItem.PurchaseOrderItem.Article.UnitOfMeasure.Code : i.ReceptionItem.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.TotalWeight = i.ReceptionItem.ToReceive;


            this.Id = i.Id;
            this.RE_ReceptionItemId = i.RE_ReceptionItemId_FK;
            this.Index = i.Index;
            this.NetWeight = i.NetWeight;
            this.Tara = i.Tara == null ? 0 : i.Tara.Value;
            this.TotalWeight = i.TotalWeight == null ? 0 : i.TotalWeight.Value;
            this.Completed = i.Completed;
            this.UnitCost = i.UnitCost;
        }
        public EntryNoteItemVM() { }
    }
}