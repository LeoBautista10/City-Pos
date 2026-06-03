using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice
{
    public class CancellationInvoiceItemsVM
    {
        public int? Id { get; set; }
        public string Article { get; set; }
        public string Code_SAT { get; set; }
        public decimal? UnitPrice { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal? QuantityToBeSupplied { get; set; }
        public decimal? Impuesto { get; set; }
        public decimal? Importe { get; set; }

        public string ObservationInSale { get; set; }

        public List<string> Lots { get; set; }
        public string Description { get; set; }
        public string NameArticle { get; set; }
        public CancellationInvoiceItemsVM() { }


    }
}