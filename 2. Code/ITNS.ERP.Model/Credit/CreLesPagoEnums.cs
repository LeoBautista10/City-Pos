using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{

    public enum LesPagoTipoOperacion
    {
        Venta = 1,
        Pagos = 2
    }

    public enum LesPagoEstatus
    {
        [Display(Name = @"Pendiente")] Pendiente = 1,
        [Display(Name = @"Procesado")] Procesado = 2,
        [Display(Name = @"Cancelado")] Cancelado = 3,
        [Display(Name = @"Solicitud Enviada")] SolicitudEnviada = 4,
        [Display(Name = @"En Proceso")] EnProceso = 5,

        [Display(Name = @"En Proceso con Errores")] EnProcesoConErrores = 20,
        [Display(Name = @"Procesado con Errores")] ProcesadoConErrores = 21,
    }

    public enum LesPagoTipoColumnaExcel
    {
        NoVacio = 0,
        Entero = 1,
        Decimal = 2,
        Fecha = 4
    }

}
