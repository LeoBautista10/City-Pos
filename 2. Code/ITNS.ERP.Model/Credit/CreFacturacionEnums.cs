using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{

    public enum CreFacturacionEmpresa
    {
        SOSA = 1,
        LesPago = 2
    }

    public enum CreFacturacionEstatus
    {
        [Display(Name = @"Solicitada")]
        Solicitado = 1,
        [Display(Name = @"En proceso")]
        Enproceso = 2,
        [Display(Name = @"Generada")]
        Generado = 3,
        [Display(Name = @"Error")]
        Error = 4,
        [Display(Name = @"Cancelada")]
        Cancelado = 5,
        [Display(Name = "Referencia de factura pendiente")]
        ReferenciaFacturaPendiente = 6
    }

    public enum CreEstatusFacturacion
    {
        [Display(Name = @"Sin facturar")]
        SinFacturar = 0,
        [Display(Name = @"Pendientes")]
        Pendientes = 1,
        [Display(Name = @"Facturadas")]
        Facturadas = 2,
    }

}
