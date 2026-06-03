using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RCollectionVM
    {
        public string Ciudad { get; set; }
        public string Sucursal { get; set; }
        public string NombreCliente { get; set; }
        public string CURPCliente { get; set; }

        public string GeneroCliente { get; set; }
        public int EdadCliente { get; set; }
        public string TelefonoCliente { get; set; }
        public string DireccionCliente { get; set; }

        public string ClientePrimeraReferenciaNombre { get; set; }
        public string ClientePrimeraReferenciaTelefono { get; set; }
        public string ClientePrimeraReferenciaDireccion { get; set; }

        public string ClienteSegundaReferenciaNombre { get; set; }
        public string ClienteSegundaReferenciaTelefono { get; set; }
        public string ClienteSegundaReferenciaDireccion { get; set; }
        public int NumCredito { get; set; }
        public string ClabeSTP { get; set; }
        public string Fecha_Activacion_Credito { get; set; }
        public string Estatus_Credito { get; set; }
        public int Plazo { get; set; }
        public string MarcaDispositivo { get; set; }
        public string ModeloDispositivo { get; set; }
        public string ArticuloDispositivo { get; set; }
        public string Pago_Inicial { get; set; }

        public string TotalCredito { get; set; }
        public string Pago_Semanal { get; set; }
        public string TotalPagado { get; set; }
        public decimal TotalPendiente { get; set; }

        public string Total_Importe_Vencido { get; set; }
        public int PLazos_Pagados { get; set; }
        public int Plazos_Pendientes { get; set; }
        public int PlazosAtrasados { get; set; }
        public string FechaUltimoPago { get; set; }
        public string FechaSiguentePago { get; set; }


        public RCollectionVM(CreCredito Credito)
        {
            ICreditInfoService CreditInfo = new CreditInfoService();

            var clienteReferencias = Credito.Cliente?.Referencias?.OrderByDescending(x => x.Created_Date);
            var CapitalPendiente = Credito.TotalCapital - Credito.CapitalPagado;
            var InteresesPendientes = Credito.TotalIntereses - Credito.InteresPagado;
            var PlazosAtrasados = Credito.Amortizaciones?.Where(x => x.Activo && x.FechaVencim.Date < DateTime.Today);
            var CapitalVencido = PlazosAtrasados.Sum(x => x.SaldoPendienteCapital);
            var InteresVencidos = PlazosAtrasados.Sum(x => x.SaldoPendienteIntereses);
            CreAmortizacion creSigAmortizacion = CreditInfo.SiguienteAmortizacionPendiente(Credito.Id);

            var TotalImporteVencido = CapitalVencido + InteresVencidos;
            DateTime? ultimaFechaPago = Credito.Amortizaciones?.Where(x => !x.Activo).Max(x => x.FechaPago);

            CreReferencias clientePrimeraReferencia = clienteReferencias.FirstOrDefault();
            CreReferencias clienteSegundaReferencia = clienteReferencias.Skip(1).FirstOrDefault();
            var DispositivoOriginal = Credito.Dispositivos?.FirstOrDefault();

            string MarcaDispositivo = string.Empty;
            string ModeloDispositivo = string.Empty;
            if (DispositivoOriginal != null)
            {
                MarcaDispositivo = string.IsNullOrEmpty(DispositivoOriginal.CelMarca) ? string.Empty : DispositivoOriginal.CelMarca;
                ModeloDispositivo = string.IsNullOrEmpty(DispositivoOriginal.CelModelo) ? string.Empty : DispositivoOriginal.CelModelo;
            }

            decimal totalPendiente = CapitalPendiente + InteresesPendientes;
            decimal totalPorVencer = totalPendiente - TotalImporteVencido;

            this.Ciudad = Credito.Warehouse.City.Name ?? Resource.NA;
            this.Sucursal = Credito.Warehouse.Name ?? Resource.NA;
            this.NombreCliente = Credito.Cliente.NombreCompleto;
            this.CURPCliente = Credito.Cliente.CURP ?? string.Empty;
            this.TelefonoCliente = Credito.Cliente.Telefono ?? string.Empty;
            this.GeneroCliente = Credito?.Cliente?.Genero ?? string.Empty;
            this.EdadCliente = (DateTime.Today.Year - Credito.Cliente.FechaNacimiento.Year) - (DateTime.Today < Credito.Cliente.FechaNacimiento.AddYears(DateTime.Today.Year - Credito.Cliente.FechaNacimiento.Year) ? 1 : 0);
            this.DireccionCliente = Credito.Cliente.DireccionCompleta ?? string.Empty;

            this.ClientePrimeraReferenciaNombre = string.Format("{0} {1} {2}", clientePrimeraReferencia?.Nombre, clientePrimeraReferencia?.ApPaterno, clientePrimeraReferencia?.ApMaterno) ?? string.Empty;
            this.ClientePrimeraReferenciaTelefono = clientePrimeraReferencia?.Telefono ?? string.Empty;
            this.ClientePrimeraReferenciaDireccion = string.Format("{0} {1} {2} {3} {4} {5} {6} {7}", clientePrimeraReferencia?.Calle, clientePrimeraReferencia?.Colonia
                                                                                                       , clientePrimeraReferencia?.NumeroExterior, clientePrimeraReferencia?.NumeroInterior
                                                                                                       , clientePrimeraReferencia?.CalleReferencia, clientePrimeraReferencia?.CodigoPostal
                                                                                                       , clientePrimeraReferencia?.City?.State?.Name, clientePrimeraReferencia?.City?.Name) ?? string.Empty;


            this.ClienteSegundaReferenciaNombre = string.Format("{0} {1} {2}", clienteSegundaReferencia?.Nombre, clienteSegundaReferencia?.ApPaterno, clienteSegundaReferencia?.ApMaterno) ?? string.Empty;
            this.ClienteSegundaReferenciaTelefono = clienteSegundaReferencia?.Telefono ?? string.Empty;
            this.ClienteSegundaReferenciaDireccion = string.Format("{0} {1} {2} {3} {4} {5} {6} {7}", clienteSegundaReferencia?.Calle, clienteSegundaReferencia?.Colonia
                                                                                                       , clienteSegundaReferencia?.NumeroExterior, clienteSegundaReferencia?.NumeroInterior
                                                                                                       , clienteSegundaReferencia?.CalleReferencia, clienteSegundaReferencia?.CodigoPostal
                                                                                                       , clienteSegundaReferencia?.City?.State?.Name, clienteSegundaReferencia?.City?.Name) ?? string.Empty;
            this.NumCredito = Credito.Id;
            this.ClabeSTP = Credito.stpClabe ?? string.Empty;
            this.Fecha_Activacion_Credito = Credito.FechaActivacionCredito != null ? FormatearFecha(Credito.FechaActivacionCredito.Value) : string.Empty;
            this.Estatus_Credito = FormatearEstatusCredito(Credito.Estatus);

            this.Plazo = Credito.Amortizaciones.Count();
            this.MarcaDispositivo = MarcaDispositivo;
            this.ModeloDispositivo = ModeloDispositivo;
            this.ArticuloDispositivo = DispositivoOriginal?.CelArticulo ?? string.Empty;

            this.Pago_Inicial = Credito.MontoPagoInicial != null ? Credito.MontoPagoInicial.Value.ToString("C") : string.Empty;
            this.TotalCredito = Credito.TotalCredito.ToString("C") ?? string.Empty;
            this.Pago_Semanal = Credito.Amortizaciones?.FirstOrDefault()?.MontoTotal.ToString("C") ?? string.Empty;
            this.TotalPagado = Credito.Pagos?.Sum(x => x.MontoPago).ToString("C") ?? string.Empty;
            this.TotalPendiente = totalPendiente;
            this.Total_Importe_Vencido = TotalImporteVencido != null ? TotalImporteVencido.ToString("C") : string.Empty;

            this.PLazos_Pagados = Credito.Amortizaciones.Where(x => !x.Activo).Count();
            this.Plazos_Pendientes = Credito.Amortizaciones.Where(x => x.Activo).Count();
            this.PlazosAtrasados = PlazosAtrasados.Count();
            this.FechaUltimoPago = ultimaFechaPago.HasValue ? FormatearFecha(ultimaFechaPago.Value) : string.Empty;
            this.FechaSiguentePago = creSigAmortizacion != null ? FormatearFecha(creSigAmortizacion.FechaVencim) : string.Empty;

        }
        private string FormatearFecha(DateTime Fecha)
        {
            CultureInfo culturaMX = new CultureInfo("es-MX");
            string FechaFormateada = Fecha.ToString("yyyy-MM-dd", culturaMX);
            FechaFormateada = FechaFormateada.Replace(".", "");
            return FechaFormateada;
        }
        private string FormatearEstatusCredito(EstatusCredito estatus)
        {
            var EstatusString = Regex.Replace(estatus.ToString() ?? "", "([A-Z])", " $1").Trim();

            return EstatusString;
        }

    }

}
