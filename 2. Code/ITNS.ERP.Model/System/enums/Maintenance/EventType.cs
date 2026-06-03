using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums
{
    public enum EventType
    {
        START = 1,        // Inicio de trabajo
        PAUSE = 2,        // Pausa del trabajo
        RESUME = 3,       // Reanudar trabajo
        CLOSE = 4,        // Cierre técnico (fin de trabajo)
        COMMENT = 5,      // Comentario normal (no afecta tiempo)
        CHANGE_TECH = 6,   // Cambio o reasignación de técnico
        Revision = 7  ,
        Aprobado =8,
        Finalizado=9
    }
}
