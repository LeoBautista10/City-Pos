using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class PivotCxCVM
    {
        public string FolioInvoice { get; set; }
        public string Company { get; set; }
        public string Custumer { get; set; }
        public string Date { get; set; }
        public string Date2 { get; set; }
        public decimal? OriginalValue { get; set; }
        public decimal? Slot0 { get; set; }
        public decimal? Slot1 { get; set; }
        public decimal? Slot2 { get; set; }
        public decimal? Slot3 { get; set; }
        public decimal? Slot4 { get; set; }

        public decimal? Slot_0 { get; set; }
        public decimal? Slot_1 { get; set; }
        public decimal? Slot_2 { get; set; }
        public decimal? Slot_3 { get; set; }
        public decimal? Slot_4 { get; set; }
    }
}