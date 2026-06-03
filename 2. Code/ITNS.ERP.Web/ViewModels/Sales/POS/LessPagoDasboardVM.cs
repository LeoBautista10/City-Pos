using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class LessPagoDasboardVM
    {
        public int RowNumber { get; set; }
        public DateTime FechaPedido{ get; set; }
        public string IMEI { get; set; }
        public string NombreTienda { get; set; }
        public decimal Costo { get; set; }
        public int? BrandId { get; set; }
        public bool EsPOS { get; set; }
        public string MarcaExcel { get; set; }
    }
}