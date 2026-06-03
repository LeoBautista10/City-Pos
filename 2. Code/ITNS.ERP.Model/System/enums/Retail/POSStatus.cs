using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Retail
{
    public enum POSStatus
    {
        Ticket = 1,
        CapturandoDatosFactura = 2,
        CapturandoDatosAuditoria = 3,
        VentaCerrada = 4,
        Facturado = 5,
        CanceladoParcial = 6,
        Cancelado = 7,
        CapturandoProspecto = 8,//solo funciona para apartado
        Apartado = 9,
        VentaTerminada=10,
        RecargaProceso=11,
        EsperandoPago=12,
        ProcessandoPago=13,
        VentaNoProcesada=14,
        RecoleccionPendiente=15




    }
}
