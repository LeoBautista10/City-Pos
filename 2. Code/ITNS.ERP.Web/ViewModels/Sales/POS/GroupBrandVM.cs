using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class GroupBrandVM
    {
        public decimal PadlockValue { get; set; }
        public List<int> BrandIds { get; set; }
    }
}