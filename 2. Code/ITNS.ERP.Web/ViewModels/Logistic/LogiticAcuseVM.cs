using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Logistic
{
    public class LogiticAcuseVM
    {
        public int Id { get; set; }
        public DateTime DateOfReceipt { get; set; }
        public string PurcharseOrder { get; set; }
        public decimal? Box { get; set; }
        public decimal? Kg { get; set; }
        public decimal UnitCost { get; set; }
        public decimal? Cost { get; set; }
        public int? Folio { get; set; }
        public HttpPostedFileBase Files { get; set; }
    }
}