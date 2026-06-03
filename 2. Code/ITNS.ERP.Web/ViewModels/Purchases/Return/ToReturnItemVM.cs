using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Return
{
    public class ToReturnItemVM
    {
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string UM { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Quantity { get; set; }
        public decimal Received { get; set; }
        public decimal? ToReturn { get; set; }
        public decimal? Subtotal { get; set; }
        public string JsonLot { get; set; }


        public ToReturnItemVM(PPInvoice_ReturnItem iri)
        {
            this.ArticleCode = iri.Article.Code;
            this.ArticleName = iri.Article.Name;
            this.UM = iri.Article.UnitOfMeasure.Code;
            this.UnitCost = iri.UnitCost;
            this.Quantity = iri.Quantity;
            this.Received = iri.Received;
        }

        public ToReturnItemVM() { }
    }
}