using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Warehouse
{
    public class Warehouse_ThicknessesItemVM
    {
        public int? WHS_ThicknessesId { get; set; }
        public int? Plate { get; set; }
        public int? Index { get; set; }
        public decimal? Reading_A { get; set; }
        public decimal? Reading_B { get; set; }
        public decimal? Reading_C { get; set; }

        public Warehouse_ThicknessesItemVM() { }

    }
}