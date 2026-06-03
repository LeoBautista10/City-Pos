using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CirculoCredito
{
    public class Response_CC_ReportCrediticioFicoPLDCheckVM
    {
        public int folioConsulta { get; set; }
        public string folioConsultaOtorgante { get; set; }
        public int claveOtorgante { get; set; }
        public string declaracionesConsumidor { get; set; } = null;
        public CC_ReportePersona persona { get; set; }
        public List<CC_ReporteConsulta> consultas { get; set; }
        public List<CC_ReporteCredito> creditos { get; set; }
        public List<CC_ReporteDomicilio> domicilios { get; set; }
        public List<CC_ReporteEmpleo> empleos { get; set; }
        public List<CC_Score> scores { get; set; }
    }
    public class CC_ReportePersona
    {
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string nombres { get; set; }
        public string fechaNacimiento { get; set; }
        public string RFC { get; set; }
        public string nacionalidad { get; set; }
        public string residencia { get; set; }
        public string estadoCivil { get; set; }
        public string sexo { get; set; }
        public int numeroDependientes { get; set; }
    }
    public class CC_ReporteConsulta
    {
        public string fechaConsulta { get; set; }
        public string nombreOtorgante { get; set; }
        public string telefonoOtorgante { get; set; }
        public string tipoCredito { get; set; }
        public string claveUnidadMonetaria { get; set; }
        public int importeCredito { get; set; }
        public string tipoResponsabilidad { get; set; }
    }
    public class CC_ReporteCredito
    {
        public string fechaActualizacion { get; set; }
        public int registroImpugnado { get; set; }
        public string nombreOtorgante { get; set; }
        public string cuentaActual { get; set; }
        public string tipoResponsabilidad { get; set; }
        public string tipoCuenta { get; set; }
        public string tipoCredito { get; set; }
        public string claveUnidadMonetaria { get; set; }
        public int valorActivoValuacion { get; set; }
        public int numeroPagos { get; set; }
        public string frecuenciaPagos { get; set; }
        public int montoPagar { get; set; }
        public string fechaAperturaCuenta { get; set; }
        public string fechaUltimoPago { get; set; }
        public string fechaUltimaCompra { get; set; }
        public string fechaReporte { get; set; }
        public int creditoMaximo { get; set; }
        public int saldoActual { get; set; }
        public int limiteCredito { get; set; }
        public int saldoVencido { get; set; }
        public int numeroPagosVencidos { get; set; }
        public string pagoActual { get; set; }
        public string historicoPagos { get; set; }
        public int totalPagosReportados { get; set; }
        public int peorAtraso { get; set; }
        public string fechaPeorAtraso { get; set; }
        public decimal saldoVencidoPeorAtraso { get; set; }
        public CC_ReporteCAN CAN { get; set; }
        public string clavePrevencion { get; set; }
        public string fechaCierreCuenta { get; set; }
    }
    public class CC_ReporteDomicilio
    {
        public string direccion { get; set; }
        public string coloniaPoblacion { get; set; }
        public string delegacionMunicipio { get; set; }
        public string ciudad { get; set; }
        public string estado { get; set; }
        public string CP { get; set; }
        public string fechaResidencia { get; set; }
        public string fechaRegistroDomicilio { get; set; }
        public string numeroTelefono { get; set; }
        public string tipoDomicilio { get; set; }
        public string tipoAsentamiento { get; set; }
    }
    public class CC_ReporteEmpleo
    {
        public string nombreEmpresa { get; set; }
        public string direccion { get; set; }
        public string coloniaPoblacion { get; set; }
        public string delegacionMunicipio { get; set; }
        public string ciudad { get; set; }
        public string estado { get; set; }
        public string CP { get; set; }
        public string numeroTelefono { get; set; }
        public string extension { get; set; }
        public string fax { get; set; }
        public string puesto { get; set; }
        public string fechaContratacion { get; set; }
        public string claveMoneda { get; set; }
        public int salarioMensual { get; set; }
        public string fechaUltimoDiaEmpleo { get; set; }
        public string fechaVerificacionEmpleo { get; set; }
    }
    public class CC_ReporteCAN
    {
        public string identificadorCAN { get; set; }
        public int prelacionOrigen { get; set; }
        public int prelacionActual { get; set; }
        public string fechaAperturaCAN { get; set; }
        public string fechaCancelacionCAN { get; set; }
        public string historicoCAN { get; set; }
        public string fechaMACAN { get; set; }
    }

}
