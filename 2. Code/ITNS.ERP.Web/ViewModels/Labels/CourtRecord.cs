using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Labels
{
    public class CourtRecord
    {
        public DateTime Date { get; set; }
        public string MttoLinear { get; set; }
        public string M2 { get; set; }
        public string Operator { get; set; }
        public string M2Remaining { get; set; }

        public CourtRecord() { }

    }
}