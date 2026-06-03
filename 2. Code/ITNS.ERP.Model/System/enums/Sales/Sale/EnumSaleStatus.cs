using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Sales.Sale
{public enum EnumSaleStatus
    {
        PreCreado_Proyecto = 0,
        Creado = 1,
        Autorizado = 2,
        Rechazado = 3,
        PickingParcial = 4,
        PickingFinalizado = 5,
        Cerrado = 6,
        Cancelado = 7
    }
}
