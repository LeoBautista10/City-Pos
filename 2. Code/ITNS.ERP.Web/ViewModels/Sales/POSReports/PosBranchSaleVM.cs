using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POSReports
{
    public class PosBranchSaleVM
    {
        public PosBranchSaleVM() { }
        public string Branch { get; set; }
        public string Artcile { get; set; }
        public int BranchId { get; set; }
        public int ArtcileId { get; set; }
        public decimal SaleCount { get; set; }
        public decimal StockCount { get; set; }
        public string CodeArtcile { get; set; }
        public string NameArtcile { get; set; }
        public string Descrption { get; set; }
        public string DescriptionArticlePOS { get; set; }
    }
     
}