using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.Complementos
{
    public class ComercioExteriorVM
    {
        public string OperationType { get; set; }
        public string IncotermCode { get; set; }
        public bool CertificateOfOrigin { get; set; }
        public decimal ExchangeRate_USD { get; set; }
        public decimal Total { get; set; }
        public bool SUbdivision { get; set; }

        public ComercioExteriorVM() { }

    }
}