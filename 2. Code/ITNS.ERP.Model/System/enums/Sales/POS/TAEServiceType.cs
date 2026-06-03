using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Sales.POS
{
    public enum TAEServiceType
    {
     
            [Display(Name = "Recarga")]
            Recargas = 1,
            [Display(Name = "Servicio")]
            Servicios = 2,
            [Display(Name = "Paquete")]
            Paquetes = 3,
            [Display(Name = "Pin")]
            Pin = 4,

    }
}
