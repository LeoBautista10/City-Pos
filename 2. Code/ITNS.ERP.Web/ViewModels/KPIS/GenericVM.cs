using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class GenericVM
    {
        public decimal Eficiencia { get; set; }
        public decimal Eficacia { get; set; }
        public decimal PromedioDias { get; set; }

        public GenericVM() { }

    }
}