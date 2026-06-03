using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Sales.POS
{
    public enum BalanceStatus
    {
        [Display(Name = "Creado")]
        Creado = 1,
        [Display(Name = "Conciliando")]
        Conciliando = 2,
        [Display(Name = "Conciliado")]
        Conciliado = 3,
    }
}
