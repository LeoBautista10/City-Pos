using ITNS.ERP.Model.Credit;
using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreCirculoCreditoIndexVM
    {
        public int Id { get; set; }
        public string FechaConsulta { get; set; }
        public string NombreCliente { get; set; }
        public string RFC { get; set; }
        public string EstadoCivil { get; set; }
        public string Sexo { get; set; }
        public CreCirculoCreditoIndexVM(CreCirculoCredito creCirculoCredito)
        {
            this.Id = creCirculoCredito.Id;
            this.FechaConsulta = creCirculoCredito.Created_Date.ToString("yyyy-MM-dd");
            this.NombreCliente = $"{creCirculoCredito.CC_Persona.Nombres}" +
                $" {creCirculoCredito.CC_Persona.ApellidoPaterno} {creCirculoCredito.CC_Persona.ApellidoMaterno}";
            this.RFC = DefaultValues.GetStringOrDefault(creCirculoCredito.CC_Persona?.RFC);
            this.EstadoCivil = creCirculoCredito.CC_Persona.CC_EstadoCivil != null
                ? $"{creCirculoCredito.CC_Persona.CC_EstadoCivil.Clave}: {creCirculoCredito.CC_Persona.CC_EstadoCivil.Descripcion}"
                : DefaultValues.NotAvailable;
            this.Sexo = DefaultValues.GetStringOrDefault(creCirculoCredito.CC_Persona?.Sexo.ToString());
        }
        public CreCirculoCreditoIndexVM() { }

    }
    public class CreCirculoCreditoVM
    {
        public int Id { get; set; }
        public int FolioConsulta { get; set; }
        public string FolioConsultaOtorgante { get; set; }
        public int ClaveOtorgante { get; set; }
        public string DeclaracionesConsumidor { get; set; }
        public CC_CreCirculoCreditoPersonaVM CC_Persona { get; set; }
        public List<CreCirculoCreditoConsultaVM> CC_Consultas { get; set; }
        public List<Cre_CirculoCreditoCreditosVM> CC_Creditos { get; set; }
        public List<CreCirculoCreditoEmpleosVM> CC_Empleos { get; set; }
        public List<CreCirculoCreditoDomiciliosVM> CC_Domicilios { get; set; }
        public List<CreCirculoCreditoScoreVM> CC_Score { get; set; }

        public CreCirculoCreditoVM(CreCirculoCredito creCirculoCredito)
        {
            this.Id = creCirculoCredito.Id;
            this.FolioConsulta = creCirculoCredito.FolioConsulta;
            this.FolioConsultaOtorgante = creCirculoCredito.FolioConsultaOtorgante;
            this.ClaveOtorgante = creCirculoCredito.ClaveOtorgante;
            this.DeclaracionesConsumidor = DefaultValues.GetStringOrDefault(creCirculoCredito.DeclaracionesConsumidor);
            this.CC_Persona = new CC_CreCirculoCreditoPersonaVM(creCirculoCredito.CC_Persona);
            this.CC_Consultas = creCirculoCredito.CC_Consultas?.Select(x => new CreCirculoCreditoConsultaVM(x)).ToList() ?? new List<CreCirculoCreditoConsultaVM>();
            this.CC_Creditos = creCirculoCredito.CC_Creditos?.Select(x => new Cre_CirculoCreditoCreditosVM(x)).ToList() ?? new List<Cre_CirculoCreditoCreditosVM>();
            this.CC_Domicilios = creCirculoCredito.CC_Domicilios?.Select(x => new CreCirculoCreditoDomiciliosVM(x)).ToList() ?? new List<CreCirculoCreditoDomiciliosVM>();
            this.CC_Empleos = creCirculoCredito.CC_Empleos?.Select(x => new CreCirculoCreditoEmpleosVM(x)).ToList() ?? new List<CreCirculoCreditoEmpleosVM>();
            this.CC_Score = creCirculoCredito.CC_Score?.Select(x => new CreCirculoCreditoScoreVM(x)).ToList() ?? new List<CreCirculoCreditoScoreVM>();
        }
        public CreCirculoCreditoVM() { }

    }
    public static class DefaultValues
    {
        public static string NotAvailable => "N/A";
        public static string GetStringOrDefault(string value) => string.IsNullOrEmpty(value) ? NotAvailable : value;
        public static string GetDateOrDefault(DateTime? date) => date?.ToString("yyyy-MM-dd") ?? NotAvailable;
        public static string GetDateAndHourOrDefault(DateTime? date) => date?.ToString("yyyy-MM-dd H:mm:ss") ?? NotAvailable;

        public static string GetFloatOrDefault(float? value) => value?.ToString() ?? NotAvailable;
        public static string GetDecimalOrDefault(decimal? value) => value?.ToString("F2") ?? NotAvailable;

        public static string GetIntOrDefault(int? value) => value?.ToString() ?? NotAvailable;
        public static string GetEnumOrDefault<TEnum>(TEnum? value) where TEnum : struct, Enum
        {
            return value?.ToString() ?? NotAvailable;
        }


    }
    public class CC_CreCirculoCreditoPersonaVM
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string ApPaterno { get; set; }
        public string ApMaterno { get; set; }
        public string FechaNacimiento { get; set; }
        public string RFC { get; set; }
        public string Nacionalidad { get; set; }
        public string Residencia { get; set; }
        public string EstadoCivil { get; set; }
        public string Sexo { get; set; }
        public string NumeroDependientes { get; set; }
        public CC_CreCirculoCreditoPersonaVM(CreCirculoCreditoPersona CC_Persona)
        {
            this.Id = CC_Persona.Id;
            this.Nombres = DefaultValues.GetStringOrDefault(CC_Persona.Nombres);
            this.ApPaterno = DefaultValues.GetStringOrDefault(CC_Persona.ApellidoPaterno);
            this.ApMaterno = DefaultValues.GetStringOrDefault(CC_Persona.ApellidoMaterno);
            this.FechaNacimiento = DefaultValues.GetDateOrDefault(CC_Persona.FechaNacimiento);
            this.RFC = DefaultValues.GetStringOrDefault(CC_Persona.RFC);
            this.Nacionalidad = DefaultValues.GetStringOrDefault(CC_Persona.Nacionalidad);
            this.Residencia = CC_Persona.CC_Residencia != null
                ? $"{CC_Persona.CC_Residencia.Clave}: {CC_Persona.CC_Residencia.Descripcion}"
                : DefaultValues.NotAvailable;
            this.EstadoCivil = CC_Persona.CC_EstadoCivil != null
                ? $"{CC_Persona.CC_EstadoCivil.Clave}: {CC_Persona.CC_EstadoCivil.Descripcion}"
                : DefaultValues.NotAvailable;
            this.Sexo = CC_Persona.Sexo?.ToString() ?? DefaultValues.NotAvailable;
            this.NumeroDependientes = DefaultValues.GetStringOrDefault(CC_Persona.NumeroDependientes.ToString());
        }
    }

    public class CreCirculoCreditoConsultaVM
    {
        public int Id { get; set; }
        public string FechaConsulta { get; set; }
        public string NombreOtorgante { get; set; }
        
        public string TelefonoOtorgante { get; set; }
        public string TipoCredito { get; set; }
        public string UnididadMonetaria { get; set; }
        public string ImporteCredito { get; set; }
        public string Responsabilidad { get; set; }
        public CreCirculoCreditoConsultaVM(Cre_CirculoCreditoConsulta CC_Consulta)
        {
            this.Id = CC_Consulta.Id;
            this.FechaConsulta = DefaultValues.GetDateOrDefault(CC_Consulta.FechaConsulta);
            this.NombreOtorgante = DefaultValues.GetStringOrDefault(CC_Consulta.NombreOtorgante);
            this.TelefonoOtorgante = DefaultValues.GetStringOrDefault(CC_Consulta.TelefonoOtorgante);
            this.TipoCredito = DefaultValues.GetStringOrDefault(CC_Consulta.TipoCredito);
            this.UnididadMonetaria = CC_Consulta.CC_UnidadMonetaria != null
                ? $"{CC_Consulta.CC_UnidadMonetaria.Valor}: {CC_Consulta.CC_UnidadMonetaria.Moneda}"
                : DefaultValues.NotAvailable; 
            this.ImporteCredito = DefaultValues.GetDecimalOrDefault(CC_Consulta.ImporteCredito);
            this.Responsabilidad = CC_Consulta.CC_TipoResponsabilidad != null
                ? $"{CC_Consulta.CC_TipoResponsabilidad.Clave}: {CC_Consulta.CC_TipoResponsabilidad.Descripcion}"
                : DefaultValues.NotAvailable; 
        }
    }
    public class Cre_CirculoCreditoCreditosVM
    {
        public int Id { get; set; }
        public string FechaActualizacion { get; set; }
        public string RegistroImpugnado { get; set; }
        public string NombreOtorgante { get; set; }
        public string CuentaActual { get; set; }
        public string Responsabilidad { get; set; }
        public string TipoCuenta { get; set; }
        public string TipoCredito { get; set; }
        public string ValorActivoValuacion { get; set; }
        public string NumeroPagos { get; set; }
        public string FrecuenciaPagos { get; set; }
        public string MontoPagar { get; set; }
        public string FechaAperturaCuenta { get; set; }
        public string FechaUltimoPago { get; set; }
        public string FechaUltimaCompra { get; set; }
        public string FechaReporte { get; set; }
        public string CreditoMaximo { get; set; }
        public string SaldoActual { get; set; }
        public string LimiteCredito { get; set; }
        public string SaldoVencido { get; set; }
        public string NumeroPagosVencidos { get; set; }
        public string PagoActual { get; set; }
        public string HistoricoPagos { get; set; }
        public string TotalPagosReportados { get; set; }
        public string PeorAtraso { get; set; }
        public string FechaPeorAtraso { get; set; }
        public string SaldoVencidoPeorAtraso { get; set; }
        public string Prevencion { get; set; }
        public string FechaCierreCuenta { get; set; }
        public string UnidadMonetaria { get; set; }

        // CAN
        public string IdentificadorCAN { get; set; }
        public string PrelacionOrigen { get; set; }
        public string PrelacionActual { get; set; }
        public string FechaAperturaCAN { get; set; }
        public string FechaCancelacionCAN { get; set; }
        public string HistoricoCAN { get; set; }
        public string FechaMACAN { get; set;}

        public Cre_CirculoCreditoCreditosVM(Cre_CirculoCreditoCreditos CC_Creditos)
        {
            this.Id = CC_Creditos.Id;
            this.FechaActualizacion = DefaultValues.GetDateOrDefault(CC_Creditos.FechaActualizacion);
            this.RegistroImpugnado = DefaultValues.GetIntOrDefault(CC_Creditos.RegistroImpugnado);
            this.NombreOtorgante = DefaultValues.GetStringOrDefault(CC_Creditos.NombreOtorgante);
            this.CuentaActual = DefaultValues.GetStringOrDefault(CC_Creditos.CuentaActual);
            this.NumeroPagos = DefaultValues.GetIntOrDefault(CC_Creditos.NumeroPagos);
            this.Responsabilidad = CC_Creditos.CC_TipoResponsabilidad != null
                ? $"{CC_Creditos.CC_TipoResponsabilidad.Clave}: {CC_Creditos.CC_TipoResponsabilidad.Descripcion}"
                : DefaultValues.NotAvailable;

            this.TipoCuenta = CC_Creditos.CC_TipoCuenta != null
                ? $"{CC_Creditos.CC_TipoCuenta.Clave}: {CC_Creditos.CC_TipoCuenta.Descripcion}"
                : DefaultValues.NotAvailable;

            this.TipoCredito = CC_Creditos.CC_TipoCredito != null
                ? $"{CC_Creditos.CC_TipoCredito.Clave}: {CC_Creditos.CC_TipoCredito.Descripcion}"
                : DefaultValues.NotAvailable;

            this.UnidadMonetaria = CC_Creditos.CC_UnidadMonetaria != null
                ? $"{CC_Creditos.CC_UnidadMonetaria.Valor}: {CC_Creditos.CC_UnidadMonetaria.Moneda}"
                : DefaultValues.NotAvailable;

            this.ValorActivoValuacion = DefaultValues.GetIntOrDefault(CC_Creditos.ValorActivoValuacion);

            this.FrecuenciaPagos = CC_Creditos.CC_FrecuenciaPagos != null
                ? $"{CC_Creditos.CC_FrecuenciaPagos.Clave}: {CC_Creditos.CC_FrecuenciaPagos.Descripcion}"
                : DefaultValues.NotAvailable;

            this.MontoPagar = DefaultValues.GetDecimalOrDefault(CC_Creditos.MontoPagar);
            this.FechaAperturaCuenta = DefaultValues.GetDateOrDefault(CC_Creditos.FechaAperturaCuenta);
            this.FechaUltimoPago = DefaultValues.GetDateOrDefault(CC_Creditos.FechaUltimoPago);
            this.FechaUltimaCompra = DefaultValues.GetDateOrDefault(CC_Creditos.FechaUltimaCompra);
            this.FechaReporte = DefaultValues.GetDateOrDefault(CC_Creditos.FechaReporte);
            this.CreditoMaximo = DefaultValues.GetDecimalOrDefault(CC_Creditos.CreditoMaximo);
            this.SaldoActual = DefaultValues.GetDecimalOrDefault(CC_Creditos.SaldoActual);
            this.LimiteCredito = DefaultValues.GetDecimalOrDefault(CC_Creditos.LimiteCredito);
            this.SaldoVencido = DefaultValues.GetDecimalOrDefault(CC_Creditos.SaldoVencido);
            this.NumeroPagosVencidos = DefaultValues.GetFloatOrDefault(CC_Creditos.NumeroPagosVencidos);
            this.PagoActual = DefaultValues.GetStringOrDefault(CC_Creditos.PagoActual);
            this.HistoricoPagos = DefaultValues.GetStringOrDefault(CC_Creditos.HistoricoPagos);
            this.TotalPagosReportados = DefaultValues.GetIntOrDefault(CC_Creditos.TotalPagosReportados);
            this.PeorAtraso = DefaultValues.GetIntOrDefault(CC_Creditos.PeorAtraso);
            this.FechaPeorAtraso = DefaultValues.GetDateOrDefault(CC_Creditos.FechaPeorAtraso);
            this.SaldoVencidoPeorAtraso = DefaultValues.GetDecimalOrDefault(CC_Creditos.SaldoVencidoPeorAtraso);
            this.Prevencion = CC_Creditos.CC_Prevencion != null
                ? $"{CC_Creditos.CC_Prevencion.Clave}: {CC_Creditos.CC_Prevencion.Descripcion}"
                : DefaultValues.NotAvailable;

            this.FechaCierreCuenta = DefaultValues.GetDateOrDefault(CC_Creditos.FechaCierreCuenta);

            this.IdentificadorCAN = DefaultValues.GetEnumOrDefault(CC_Creditos.CC_CAN?.IdentificadorCAN);
            this.PrelacionOrigen = DefaultValues.GetIntOrDefault(CC_Creditos.CC_CAN?.PrelacionOrigen);
            this.PrelacionActual = DefaultValues.GetIntOrDefault(CC_Creditos.CC_CAN?.PrelacionActual);
            this.FechaAperturaCAN = DefaultValues.GetDateOrDefault(CC_Creditos.CC_CAN?.FechaAperturaCAN);
            this.FechaCancelacionCAN = DefaultValues.GetDateOrDefault(CC_Creditos.CC_CAN?.FechaCancelacionCAN);
            this.HistoricoCAN = DefaultValues.GetEnumOrDefault(CC_Creditos.CC_CAN?.HistoricoCAN);
            this.FechaMACAN = DefaultValues.GetDateOrDefault(CC_Creditos.CC_CAN?.FechaCancelacionCAN);
        }
    }
    public class CreCirculoCreditoScoreVM
    {
        public int Id { get; set; }
        public string NombreScore { get; set; }
        public int Valor { get; set; }

        public List<string> Razon { get; set; }
        public List<string> Descripcion { get; set; }

        public CreCirculoCreditoScoreVM(Cre_CirculoCreditoScore CC_Score)
        {
            this.Id = CC_Score.Id;
            this.NombreScore = DefaultValues.GetStringOrDefault(CC_Score.NombreScore);
            this.Valor = CC_Score.valor != null?  CC_Score.valor.Value: 0;
            this.Razon = CC_Score.CC_Razones?.Select(x => x?.CC_Razones?.Razon).ToList() ?? new List<string>();
            this.Descripcion = CC_Score.CC_Razones?.Select(x => x?.CC_Razones?.Descripcion).ToList() ?? new List<string>();
        }
    }
    public class CreCirculoCreditoDomiciliosVM
    {
        public int Id { get; set; }
        public string Direccion { get; set; }
        public string ColoniaPoblacion { get; set; }
        public string DelegacionMunicipio { get; set; }
        public string Ciudad { get; set; }
        public string Estado { get; set; }
        public string CP { get; set; }
        public string FechaResidencia { get; set; }
        public string FechaRegistroDomicilio { get; set; }
        public string NumeroTelefono { get; set; }
        public string TipoDomicilio { get; set; }
        public string TipoAsentamiento { get; set; }
        public CreCirculoCreditoDomiciliosVM(Cre_CirculoCreditoDomicilios CC_Domicilios)
        {
            this.Id = CC_Domicilios.Id;
            this.Direccion = DefaultValues.GetStringOrDefault(CC_Domicilios.Direccion);
            this.ColoniaPoblacion = DefaultValues.GetStringOrDefault(CC_Domicilios.ColoniaPoblacion);
            this.DelegacionMunicipio = DefaultValues.GetStringOrDefault(CC_Domicilios.DelegacionMunicipio);
            this.Ciudad = DefaultValues.GetStringOrDefault(CC_Domicilios.Ciudad);
            this.Estado = DefaultValues.GetStringOrDefault(CC_Domicilios.Estado);
            this.CP = DefaultValues.GetStringOrDefault(CC_Domicilios.CP);
            this.FechaResidencia = DefaultValues.GetDateOrDefault(CC_Domicilios.FechaResidencia);
            this.FechaRegistroDomicilio = DefaultValues.GetDateOrDefault(CC_Domicilios.FechaRegistroDomicilio);
            this.NumeroTelefono = DefaultValues.GetStringOrDefault(CC_Domicilios.NumeroTelefono);
            this.TipoDomicilio = CC_Domicilios.CC_TipoDomicilio != null
                ? $"{CC_Domicilios.CC_TipoDomicilio.Clave}: {CC_Domicilios.CC_TipoDomicilio.Descripcion}"
                : DefaultValues.NotAvailable;

            this.TipoAsentamiento = CC_Domicilios.CC_TipoAsentamiento != null
                ? $"{CC_Domicilios.CC_TipoAsentamiento.Clave}: {CC_Domicilios.CC_TipoAsentamiento.Descripcion}"
                : DefaultValues.NotAvailable;

        }
    }
    public class CreCirculoCreditoEmpleosVM
    {
        public string NombreEmpresa { get; set; }
        public string Direccion { get; set; }
        public string ColoniaPoblacion { get; set; }
        public string DelegacionMunicipio { get; set; }
        public string Ciudad { get; set; }
        public string Estado { get; set; }
        public string CP { get; set; }
        public string NumeroTelefono { get; set; }
        public string Extension { get; set; }
        public string Fax { get; set; }
        public string Puesto { get; set; }
        public string FechaContratacion { get; set; }
        public string UnidadMonetaria { get; set; }
        public string SalarioMensual { get; set; }
        public string FechaUltimoDiaEmpleo { get; set; }
        public string FechaVerificacionEmpleo { get; set; }
        public CreCirculoCreditoEmpleosVM(Cre_CirculoCreditoEmpleos CC_Empleos)
        {
            this.NombreEmpresa = DefaultValues.GetStringOrDefault(CC_Empleos.NombreEmpresa);
            this.Direccion = DefaultValues.GetStringOrDefault(CC_Empleos.Direccion);
            this.ColoniaPoblacion = DefaultValues.GetStringOrDefault(CC_Empleos.ColoniaPoblacion);
            this.DelegacionMunicipio = DefaultValues.GetStringOrDefault(CC_Empleos.DelegacionMunicipio);
            this.Ciudad = DefaultValues.GetStringOrDefault(CC_Empleos.Ciudad);
            this.Estado = DefaultValues.GetStringOrDefault(CC_Empleos.Estado);
            this.CP = DefaultValues.GetStringOrDefault(CC_Empleos.CP);
            this.NumeroTelefono = DefaultValues.GetStringOrDefault(CC_Empleos.NumeroTelefono);
            this.Extension = DefaultValues.GetStringOrDefault(CC_Empleos.Extension);
            this.Fax = DefaultValues.GetStringOrDefault(CC_Empleos.Fax);
            this.Puesto = DefaultValues.GetStringOrDefault(CC_Empleos.Puesto);
            this.FechaContratacion = DefaultValues.GetDateOrDefault(CC_Empleos.FechaContratacion);
            this.UnidadMonetaria = CC_Empleos.CC_UnidadMonetaria != null
                ? $"{CC_Empleos.CC_UnidadMonetaria.Valor}: {CC_Empleos.CC_UnidadMonetaria.Moneda}"
                : DefaultValues.NotAvailable;
            this.SalarioMensual = DefaultValues.GetDecimalOrDefault(CC_Empleos.SalarioMensual);
            this.FechaUltimoDiaEmpleo = DefaultValues.GetDateOrDefault(CC_Empleos.FechaUltimoDiaEmpleo);
            this.FechaVerificacionEmpleo = DefaultValues.GetDateOrDefault(CC_Empleos.FechaVerificacionEmpleo);

        }
    }
}