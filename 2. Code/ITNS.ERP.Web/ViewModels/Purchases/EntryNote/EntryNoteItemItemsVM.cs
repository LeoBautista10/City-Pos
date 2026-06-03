using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.EntryNote
{
    public class EntryNoteItemItemsVM
    {
        public int? Id { get; set; }
        public int? RE_ReceptionItemId { get; set; }
        public int? Index { get; set; }
        public decimal? NetWeight { get; set; }
        public decimal? Tara { get; set; }
        public decimal? TotalWeight { get; set; }
        public decimal? UnitCost { get; set; }
        public bool Completed { get; set; }

        public bool IsItPaidInCash { get; set; }


        public EntryNoteItemItemsVM(Model.ReceptionItemItems i)
        {
            this.Id = i.Id;
            this.RE_ReceptionItemId = i.RE_ReceptionItemId_FK;
            this.Index = i.Index;
            this.NetWeight = i.NetWeight;
            this.Tara = i.Tara==null?0:i.Tara.Value;
            this.TotalWeight = i.TotalWeight==null?0:i.TotalWeight.Value;
            this.Completed = i.Completed;
            this.UnitCost = i.UnitCost;
            this.IsItPaidInCash = (i.Completed && i.UnitCost > 0) && i.IsItPaidInCash;

        }
        public EntryNoteItemItemsVM() 
        {
        
        }

    }
}