using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Catalogs
{
    public class EcommerceArticleImageGropupVM
    {
        public int itemId { get; set; }
        public List<EcommerceArticleImageVM> Images { get; set; }
    }
}