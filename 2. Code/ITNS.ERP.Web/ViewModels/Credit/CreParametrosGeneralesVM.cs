using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreParametrosGeneralesVM
    {
        public int MontoPreAutorizacion { get; set; }
        public int DiasVigenciaCreditoAutorizado { get; set; }
        public int DiasVigenciaConsultaBuroCredito { get; set; }
        public int MesesVigenciaINE { get; set; }
        public int MesesVigenciaComprobanteDomicilio { get; set; }
        public int HorasVigenciaCodigoBarrasPago { get; set; }
        public int DiasPermitirCancelacionCredito { get; set; }
        public decimal PorcentajeReduccionClienteSinBuroCredito { get; set; }

        public CreParametrosGeneralesVM() { }

    }
}