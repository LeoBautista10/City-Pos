using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.STP
{
    public class STPResponseConciliacionVM
    {
        public string estado { get; set; }
        public string mensaje { get; set; }
        public List<STPDatoVM> datos { get; set; } = new List<STPDatoVM>();
        public int total { get; set; }
    }
    public class STPDatoVM
    {
        public long idEF { get; set; }
        public string claveRastreo { get; set; } = null;
        public string claveRastreoDevolucion { get; set; } = null;
        public string conceptoPago { get; set; } = null;
        public string cuentaBeneficiario { get; set; } = null;
        public string cuentaOrdenante { get; set; } = null;
        public int Prioridad { get; set; } 
        public string empresa { get; set; } = null;
        public string estado { get; set; } = null;
        public string fechaOperacion { get; set; } = null;
        public int institucionContraparte { get; set; }
        public int institucionOperante { get; set; }
        public int medioEntrega { get; set; } 
        public decimal monto { get; set; }
        public string nombreBeneficiario { get; set; } = null;
        public string nombreOrdenante { get; set; } = null;
        public string nombreCep { get; set; } = null;
        public string rfcCep { get; set; } = null;
        public string sello { get; set; } = null;
        public string rfcCurpBeneficiario { get; set; } = null;
        public int referenciaNumerica { get; set; }
        public string rfcCurpOrdenante { get; set; } = null;
        public int tipoCuentaBeneficiario { get; set; }
        public int tipoCuentaOrdenante { get; set; } 
        public int tipoPago { get; set; } 
        public long tsCaptura { get; set; } 
        public long tsLiquidacion { get; set; } 
        public string causaDevolucion { get; set; } = null;
        public string urlCEP { get; set; } = null;
        public STPDatoVM(){ }
        public STPDatoVM(STPDatoVM STPDato)
        {
            this.idEF = STPDato.idEF;
            this.claveRastreo = STPDato.claveRastreo;
            this.claveRastreoDevolucion = STPDato.claveRastreoDevolucion;
            this.conceptoPago = STPDato.conceptoPago;
            this.cuentaBeneficiario = STPDato.cuentaBeneficiario;
            this.cuentaOrdenante = STPDato.cuentaOrdenante;
            this.Prioridad = STPDato.Prioridad;
            this.empresa = STPDato.empresa;
            this.estado = STPDato.estado;
            this.fechaOperacion = STPDato.fechaOperacion;
            this.institucionContraparte = STPDato.institucionContraparte;
            this.institucionOperante = STPDato.institucionOperante;
            this.medioEntrega = STPDato.medioEntrega;
            this.monto = STPDato.monto;
            this.nombreBeneficiario = STPDato.nombreBeneficiario;
            this.nombreOrdenante = STPDato.nombreOrdenante;
            this.nombreCep = STPDato.nombreCep;
            this.rfcCep = STPDato.rfcCep;
            this.sello = STPDato.sello;
            this.rfcCurpBeneficiario = STPDato.rfcCurpBeneficiario;
            this.referenciaNumerica = STPDato.referenciaNumerica;
            this.rfcCurpOrdenante = STPDato.rfcCurpOrdenante;
            this.tipoCuentaBeneficiario = STPDato.tipoCuentaBeneficiario;
            this.tipoCuentaOrdenante = STPDato.tipoCuentaOrdenante;
            this.tipoPago = STPDato.tipoPago;
            this.tsCaptura = STPDato.tsCaptura;
            this.tsLiquidacion = STPDato.tsLiquidacion;
            this.causaDevolucion = STPDato.causaDevolucion;
            this.urlCEP = STPDato.urlCEP;
        }
    }

}
