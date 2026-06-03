using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.STP
{
    public class STPReponseConsultaOrdenes
    {
        public int estado { get; set; }
        public string mensaje { get; set; }
        public List<STPReponseConsultaOrdenesDatos> datos { get; set; }
    }
    public class STPReponseConsultaOrdenesDatos
    {
        public int id { get; set; }
        public int idEF { get; set; }
        public string claveRastreo { get; set; }
        public string conceptoPago { get; set; }
        public string cuentaBeneficiario { get; set; }
        public string cuentaOrdenante { get; set; }
        public string empresa { get; set; }
        public string estado { get; set; }
        public int fechaOperacion { get; set; }
        public int institucionContraparte { get; set; }
        public int institucionOperante { get; set; }
        public int medioEntrega { get; set; }
        public decimal monto { get; set; }
        public string nombreBeneficiario { get; set; }
        public string nombreOrdenante { get; set; }
        public object nombreCep { get; set; }
        public string rfcCep { get; set; }
        public object sello { get; set; }
        public object rfcCurpBeneficiario { get; set; }
        public int referenciaNumerica { get; set; }
        public string rfcCurpOrdenante { get; set; }
        public int tipoCuentaBeneficiario { get; set; }
        public int tipoCuentaOrdenante { get; set; }
        public int tipoPago { get; set; }
        public long tsCaptura { get; set; }
        public long tsLiquidacion { get; set; }
        public object causaDevolucion { get; set; }
        public string urlCEP { get; set; }
    }
}
