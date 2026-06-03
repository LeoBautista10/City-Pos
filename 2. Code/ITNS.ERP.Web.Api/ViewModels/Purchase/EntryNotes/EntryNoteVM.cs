using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Purchase.EntryNotes
{
    public class EntryNoteVM
    {
        public int? Id { get; set; }
        public string Folio { get; set; }
        public int? ProviderId { get; set; }
        public string Provider { get; set; }
        public string WSH_Warehouse { get; set; }
        public DateTime? CreateDate { get; set; }
        public string UserCreated { get; set; }
        public List<EntryNotesItemVM> Lst_EntryNoteItems { get; set; }
        public string Comments { get; set; }
        public EntryNoteVM()
        {

        }

    }
}