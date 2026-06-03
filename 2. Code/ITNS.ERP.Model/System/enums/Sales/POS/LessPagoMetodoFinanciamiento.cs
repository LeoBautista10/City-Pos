using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Sales.POS
{
   public enum LessPagoMetodoFinanciamiento
    {

        [Display(Name = "Financiado por mi tienda")]
        FinanciadoPorMiTienda = 1,
        [Display(Name = "Financiado por Lespago")]
        FinanciadoPorLessPago = 2,
    }
}
