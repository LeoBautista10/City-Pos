using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.ViewModels.HubSpot
{
   public class SaleOrderItemVM
    {
        public string CodigoAtrticulo { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public SaleOrderItemVM(SaleItem cr)
        {

            this.CodigoAtrticulo = cr.Article.Code;
            this.Cantidad = cr.Quantity;
            this.PrecioUnitario = cr.UnitPrice;
        }
    }
}
