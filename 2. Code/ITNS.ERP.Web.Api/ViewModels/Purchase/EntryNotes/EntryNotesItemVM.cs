using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Purchase.EntryNotes
{
    public class EntryNotesItemVM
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
        public bool Completed { get; set; }
        public List<EntryNoteItemItemsVM> Lst_EntryNoteItemItems { get; set; }


        public EntryNotesItemVM()
        {

        }
    }
}