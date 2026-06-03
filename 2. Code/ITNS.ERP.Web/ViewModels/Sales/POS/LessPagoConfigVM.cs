using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class LessPagoConfigVM
    {
        public decimal Porcentaje { get; set; }
        public decimal Otros { get; set; }

        public int NumberOfLevels { get; set; }

        public List<GroupBrandVM> Groups { get; set; } 

        public HttpPostedFileBase fileToUpload { get; set; }

        public List<SelectListItem> BrandList { get; set; }
    }

}