using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreSMSMasivosCodesVM
    {
        public string Telefono { get; set; }
        public string NombreCompleto { get; set; }
        public string CodeSMS { get; set; }
        public string FechaVigencia { get; set; }
        public int CreditoId { get; set; }

        public CreSMSMasivosCodesVM(CreCredito Creditos)
        {
            this.NombreCompleto = Creditos.Cliente.NombreCompleto;
            this.CodeSMS = Creditos.SMSCode;
            this.FechaVigencia = DefaultValues.GetDateAndHourOrDefault(Creditos.VigenciaCodigoSMS);
            this.CreditoId = Creditos.Id;
            this.Telefono = Creditos.Cliente.Telefono;
        }
        public CreSMSMasivosCodesVM() { }

    }


}