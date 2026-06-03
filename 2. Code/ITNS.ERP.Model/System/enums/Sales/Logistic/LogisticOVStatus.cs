using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Sales.Logistic
{
  public  enum LogisticOVStatus
    {
        SinCita=-1,
        Programada = 1,
        Cargada = 2,
        Enviada = 3,
        Rechazo = 4,
        Recibido = 5,
        ReProgramada = 6
    }
}