using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Purchase.EntryNotes
{
    public class EntryNoteItemItemsVM
    {
        public int? RE_ReceptionItemId { get; set; }
        public int? Index { get; set; }
        public decimal? NetWeight { get; set; }
        public decimal? Tara { get; set; }
        public decimal? TotalWeight { get; set; }
        public bool Completed { get; set; }

        public EntryNoteItemItemsVM()
        {

        }
    }
}