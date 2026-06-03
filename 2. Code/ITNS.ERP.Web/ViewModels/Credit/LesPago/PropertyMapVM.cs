using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.LesPago
{
    public class PropertyMapVM
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Source { get; set; }
        public bool Required { get; set; }
        public string Min { get; set; }
        public string Max { get; set; }
        public string DefaultValue { get; set; }

    }
}