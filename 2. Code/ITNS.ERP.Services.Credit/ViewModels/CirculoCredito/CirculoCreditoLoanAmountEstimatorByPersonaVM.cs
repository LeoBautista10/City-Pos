using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CirculoCredito
{
    public class CirculoCreditoLoanAmountEstimatorByPersonaVM
    {
        public string folioOtorgante { get; set; }
        public string segmento { get; set; }
        public LoanAmountEstimatorPersonaVM persona { get; set; }
    }

    public class LoanAmountEstimatorDomicilioVM
    {
        public string direccion { get; set; }
        public string colonia { get; set; }
        public string municipio { get; set; }
        public string ciudad { get; set; }
        public string estado { get; set; }
        public string CP { get; set; }
    }
    public class LoanAmountEstimatorPersonaVM
    {
        public string primerNombre { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string fechaNacimiento { get; set; }
        public string RFC { get; set; }
        public LoanAmountEstimatorDomicilioVM domicilio { get; set; }
    }
}
