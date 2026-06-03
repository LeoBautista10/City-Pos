using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreEstatusClienteVM
    {
        public string BuroInterno { get; set; } = "SI";
        public string INE { get; set; } = "Vencido";
        public string ComprobanteDomicilio { get; set; } = "Vencido";
        public string BuroCredito { get; set; } = "Vencido";
        public decimal CreditoPreAutorizado { get; set; }
        public string Estatus { get; set; } = "warning";
        public CreCpacidadCrediticiaVM CapacidadCreditica { get; set; }

        public CreEstatusClienteVM() { 
            CapacidadCreditica = new CreCpacidadCrediticiaVM { 
                califBuroCredito = 0,
                CreditoaOtorgar = 0
            }; 
        }

    }
}
