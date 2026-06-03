using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Sales.POS
{
   public enum PayJoyBalanceStatus
    {
        [Display(Name ="Creado")]
        Creado=1,
        [Display(Name = "Conciliando")]
        Conciliando =2,
        [Display(Name = "Conciliado")]
        Conciliado =3,
        [Display(Name = "Factura Parcial")]
        FacturadoParcial =4,
        [Display(Name = "Facturado")]
        Facturado = 5,

    }
}
