using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{

    public enum Cre_TransaccionesSTP
    {
        RecepcionPagoSPEI = 21,
        CrearCuentaClave =22
    }

    public enum EstatusConciliacion
    {
        Exitosa = 1,          // Cuando los montos coinciden perfectamente
        MontoFaltante = 2,    // Cuando el monto en STP es menor al esperado
        MontoExcedente = 3,   // Cuando el monto en STP es mayor al esperado
        NoReportado = 4,      // Cuando no se encontró la transacción en STP
        MultipleCoincidencia = 5 // Cuando hay más de una transacción que coincide
    }
}
