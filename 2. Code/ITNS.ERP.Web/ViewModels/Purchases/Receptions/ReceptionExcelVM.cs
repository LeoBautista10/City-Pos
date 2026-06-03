using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Receptions
{
    public class ReceptionExcelVM
    {
        public ReceptionExcelVM() { }

        public string CodigoArticulo { get; set; }
        public string OrdenCompra { get; set; }
        public string NumeroSerie { get; set; }
        public string Cantidad { get; set; }
        public bool Error { get; set; }
    }
}