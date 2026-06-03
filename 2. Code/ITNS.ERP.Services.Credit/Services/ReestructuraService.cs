using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Services.Credit.ViewModels.Reestructura;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITNS.ERP.Model;
using System.Data.Entity;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Data.Infrastructure;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IReestructuraService
    {
        CreSolicitudReestructuraVM DatosSolicitud(int CreditoId);
        List<CreResultadoReestructuraVM> CalcularCambioMonto(CreSolicitudReestructuraVM CreditoEstadoActual);
        List<CreResultadoReestructuraVM> CalcularCambioMonto(string json);
        List<CreResultadoReestructuraVM> CalcularCambioMonto(double NuevoMonto, int CrditoId);
        List<CreResultadoReestructuraVM> CalcularCambioPlazo(int NuevoPlazo, int CrditoId);
        bool PermitirReestructura(int CreditoId);
        CreSolicitudReestructuraVM RegistrarSolicitud(string Valor, int? CreditoId, int? TipoReestructura, string ImagenBase64 = "");
    }

    public class ReestructuraService : IReestructuraService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICreditInfoService _CreditInfo;
        public readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        public readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;

        //  Datos de crédito a reestructurar
        private readonly string Error_CreditoNoExiste = "El crédito {0} no existe.";
        private readonly string Error_CreditoEstatus = "El estatus del crédito {0} es: {1}. No es válido para realizar esta operación.";
        private readonly string Error_Inesperado = "Se presentó un error inesperado.";
        private readonly string Error_LimiteReestructura = "El crédito {0} ya tiene el limite de reestructuras permitidas.";

        //  Registro de solicitud
        private readonly string Error_DatoCredito = "Se requiere el número de contrato del crédito.";
        private readonly string Error_NuevoValor = "Se requiere el valor para el tipo de reestructura.";
        private readonly string Error_TipoReestructura = "Se requiere el tipo de reestructura.";
        private readonly string Error_Imagen = "Se requiere la imagen del cliente.";


        private string Error = string.Empty;

        public ReestructuraService(
            IUnitOfWork unitOfWork, 
            ICreditInfoService CreditInfo, 
            IEntityBaseRepository<CreCredito> CreCreditoRepository,
            IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository)
        {
            _unitOfWork = unitOfWork;
            _CreditInfo = CreditInfo;
            _CreCreditoRepository = CreCreditoRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;

        }

        public bool PermitirReestructura(int CreditoId)
        {

            CreCredito Credito = _CreCreditoRepository.All.AsNoTracking()
                                                          .Where(a => a.Id == CreditoId)
                                                          .FirstOrDefault();

            if (Credito == null)
                return false;

            int cantidad = Credito.CreReestructuras.Count();
            int limite = _CreditInfo.ParamValueInteger("ParametrosGenerales", "LimiteReestructuracionesCredito");
            if (cantidad >= limite)
            {
                return false;
            }

            return true;
        }

        private bool CreditoCumplePoliticas(int CreditoId, CreCredito Credito)
        {

            if (Credito == null)
            {
                Error = Error_CreditoNoExiste.Replace("{0}", CreditoId.ToString());
                return false;
            }

            if (Credito.Estatus != EstatusCredito.ActivoEnTiempo || Credito.Estatus != EstatusCredito.ActivoRetraso)
            {
                Error = Error_CreditoEstatus.Replace("{0}", Credito.Id.ToString()).Replace("{1}", Credito.Estatus.ToString());
                return false;
            }

            if (!PermitirReestructura(CreditoId))
            {
                Error = Error_LimiteReestructura.Replace("{0}", Credito.Id.ToString());
                return false;
            }


            return true;
        }

        public CreSolicitudReestructuraVM DatosSolicitud(int CreditoId)
        {
            CreSolicitudReestructuraVM vm = new CreSolicitudReestructuraVM();


            try
            {
                CreCredito credito = _CreCreditoRepository.All.AsNoTracking()
                                                              .Where(a => a.Id == CreditoId)
                                                              .FirstOrDefault();


                if (!CreditoCumplePoliticas(CreditoId, credito))
                {
                    vm.Error = Error;
                }
                else
                {

                    CrePagos UltimoPago = null;
                    if (credito.Pagos.Any())
                    {
                        UltimoPago = credito.Pagos.OrderByDescending(a => a.Created_Date).FirstOrDefault();
                    }

                    var SemanasPagadas = credito.Amortizaciones.Where(a => !a.Activo).ToList().Count();
                    var SemanasPendientes = credito.Amortizaciones.Where(a => a.Activo).ToList().Count();
                    var PagoSemanal = credito.Amortizaciones.FirstOrDefault()?.MontoTotal ?? 0;
                    var MontoPendientePago = _CreditInfo.SaldoPendiente(credito.Id);

                    vm = new CreSolicitudReestructuraVM();

                    vm.CreditoId_FK = credito.Id;
                    vm.Plazos = credito.SemanasPlazo;
                    vm.MontoPendientePago = Convert.ToDouble(MontoPendientePago);
                    vm.SemanasPagadas = SemanasPagadas;
                    vm.SemanasPendientes = SemanasPendientes;
                    vm.PagoSemanal = Convert.ToDouble(PagoSemanal);
                    vm.ClienteId_FK = credito.ClienteId_FK;
                    vm.Cliente_Nombre = credito.Cliente.NombreCompleto;
                    vm.FechaCredito = credito.Created_Date.ToString("dd/MM/yyyy");
                    vm.FechaActivacionCredito = string.Empty;
                    if (credito.FechaActivacionCredito != null)
                    {
                        vm.FechaActivacionCredito = credito.FechaActivacionCredito.Value.ToString("dd/MM/yyyy");
                    }
                    vm.EstatusCredito = credito.Estatus.ToString();
                    vm.FechaUltimoPago = string.Empty;
                    if (UltimoPago != null)
                    {
                        vm.FechaUltimoPago = UltimoPago.Created_Date.ToString("dd/MM/yyyy");
                    }

                    //
                    // Parámetros para modificar monto de pago
                    //
                    vm.MontoMinimoIncremento = Convert.ToDouble(PagoSemanal) + 1;
                    vm.MontoMaximoIncremento = Convert.ToDouble(credito.TotalCapital) + Convert.ToDouble(credito.TotalIntereses);

                    var _pagoSemanal = Convert.ToDouble(PagoSemanal) * .50;
                    var _interesSemanal = Convert.ToDouble(credito.Amortizaciones.FirstOrDefault()?.Intereses ?? 0);
                    _interesSemanal += 1;

                    vm.MontoMinimoDecremento = _interesSemanal > _pagoSemanal ? _interesSemanal : _pagoSemanal;
                    vm.MontoMaximoDecremento = Convert.ToDouble(PagoSemanal) - 1;

                    vm.PuedeAumentarMonto = PermitirAumentarMonto();
                    vm.PuedeReducirMonto = PermitirReducirMonto();

                    //
                    // Parámetros para modificar plazos
                    //
                    vm.PuedeReducirPlazo = PermitirReducirPlazo(SemanasPendientes);
                    vm.PuedeAumentarPlazo = PermitirAumentarPlazo(SemanasPagadas);
                    vm.PuedeModificarPlazos = vm.PuedeAumentarPlazo || vm.PuedeReducirPlazo;
                    vm.PlazoMaximoIncremento = SemanasPagadas;
                    vm.PlazoMaximoDecremento = SemanasPendientes - 1;


                    vm.InteresAnual = Convert.ToDouble(credito.InteresOrdinarioAnual);
                    vm.TotalCapitalPendiente = Convert.ToDouble(credito.TotalCapital - credito.CapitalPagado);
                    vm.TotalInteresesPendientes = Convert.ToDouble(credito.TotalIntereses - credito.InteresPagado);

                    var am = credito.Amortizaciones.FirstOrDefault();

                    vm.CapitalSemanal = Convert.ToDouble(am.Capital);
                    vm.InteresSemanal = Convert.ToDouble(am.Intereses);
                    vm.CapitalPendiente = vm.TotalCapitalPendiente;
                    vm.InteresPendiente = vm.TotalInteresesPendientes;
                    vm.PagoSemanal = Convert.ToDouble(am.MontoTotal);
                    vm.AmortizacionMontoTotal = Convert.ToDouble(am.MontoTotal);
                    vm.AmortizacionCapital = Convert.ToDouble(am.Capital);
                    vm.AmortizacionIntereses = Convert.ToDouble(am.Intereses);


                }

            }
            catch
            {
                vm.Error = Error_Inesperado;
            }

            vm = DatosPrueba(CreditoId);

            return vm;
        }

        public List<CreResultadoReestructuraVM> CalcularCambioMonto(double NuevoMonto, int CreditoId)
        {
            CreSolicitudReestructuraVM CreditoEstadoActual = DatosSolicitud(CreditoId);// new CreSolicitudReestructuraVM();
            List<CreResultadoReestructuraVM> vm = new List<CreResultadoReestructuraVM>();

            try
            {

                double InteresAnual = CreditoEstadoActual.InteresAnual;

                double TotalCapitalPendiente = CreditoEstadoActual.TotalCapitalPendiente;
                double TotalInteresesPendientes = CreditoEstadoActual.TotalInteresesPendientes;

                double InteresSemanalActual = CreditoEstadoActual.InteresSemanal;


                double PagoSemanal = CreditoEstadoActual.PagoSemanal;

                double InteresSemanal = (InteresAnual / 365) * 7;
                int PlazosPagados = CreditoEstadoActual.SemanasPagadas;


                // Cálculos

                double AmortizacionMontoTotal = CreditoEstadoActual.AmortizacionMontoTotal;
                double AmortizacionCapital = CreditoEstadoActual.AmortizacionCapital;
                double AmortizacionIntereses = CreditoEstadoActual.AmortizacionIntereses;


                double CalculoNuevosIntereses = InteresSemanalActual;
                double CalculoCapitalPendiente = TotalCapitalPendiente;

                double NuevoCapitalSemanal = NuevoMonto - InteresSemanalActual;
                double NuevoInteresSemanal = CalculoNuevosIntereses;
                double NuevaSemanalidad = NuevoCapitalSemanal + NuevoInteresSemanal;

                double PlazosAPagarCapital = Math.Ceiling(CalculoCapitalPendiente / NuevoCapitalSemanal);
                int TotalNuevosPlazosCredito = PlazosPagados + Convert.ToInt32(PlazosAPagarCapital);


                double CapitalPendiente = NuevoCapitalSemanal * PlazosAPagarCapital;
                double InteresesPendientes = NuevoInteresSemanal * PlazosAPagarCapital;
                double NuevoTotalPendiente = CapitalPendiente + InteresesPendientes;

                double AhorroDelCliente = (NuevoInteresSemanal * PlazosAPagarCapital) - TotalInteresesPendientes;



                int i = 0;

                for (i = 1; i <= PlazosPagados; i++)
                {
                    vm.Add(new CreResultadoReestructuraVM
                    {
                        Semana = i,
                        TotalPago = AmortizacionMontoTotal,
                        Capital = AmortizacionCapital,
                        Intereses = AmortizacionIntereses,
                        CapitalPendiente = 0,
                        InteresesPendientes = 0,
                        PagoActual = "Pagado",
                        AhorroDelCliente = 0,
                    }
                    );
                }

                //i = 0;
                //int inicio = PlazosPagados + 1;

                //for (i = inicio; i <= TotalNuevosPlazosCredito; i++)
                //{
                //    vm.Add(new CreResultadoReestructuraVM
                //    {
                //        Semana = i,
                //        TotalPago = NuevaSemanalidad,
                //        Capital = NuevoCapitalSemanal,
                //        Intereses = NuevoInteresSemanal,
                //        CapitalPendiente = NuevoCapitalSemanal,
                //        InteresesPendientes = NuevoInteresSemanal,
                //        PagoActual = PagoSemanal.ToString("C"),
                //        PagoNuevo = NuevaSemanalidad,
                //        AhorroDelCliente = Math.Round(AhorroDelCliente, 2),
                //    }
                //    );
                //}

                int Idx = PlazosPagados;

                //  Verificar si hay una última amortización pagada pero de forma parcial
                //CreAmortizacion am = _CreAmortizacionRepository.All.AsNoTracking()
                //                                                   .Where(a => (a.FechaPago != null && a.SaldoPendienteCapital > 0) || a.SaldoPendienteIntereses > 0)
                //                                                   .OrderBy(a => a.Idx)
                //                                                   .FirstOrDefault();
                //if (am != null)
                //{
                //    CapitalPendiente = CapitalPendiente - Convert.ToDouble(am.SaldoPendienteCapital);
                //    Idx = am.Idx.Value;
                //}

                var vmPagos = Pagos(CapitalPendiente, NuevoCapitalSemanal, NuevoInteresSemanal, InteresSemanalActual, Idx);

                vm.AddRange(vmPagos);



            }
            catch { vm = new List<CreResultadoReestructuraVM>(); }



            return vm;


        }

        public List<CreResultadoReestructuraVM> CalcularCambioPlazo(int NuevoPlazo, int CreditoId)
        {
            CreSolicitudReestructuraVM CreditoEstadoActual = DatosSolicitud(CreditoId);// new CreSolicitudReestructuraVM();
            List<CreResultadoReestructuraVM> vm = new List<CreResultadoReestructuraVM>();

            try
            {

                double InteresAnual = CreditoEstadoActual.InteresAnual;

                double TotalCapitalPendiente = CreditoEstadoActual.TotalCapitalPendiente;
                double TotalInteresesPendientes = CreditoEstadoActual.TotalInteresesPendientes;

                double InteresSemanalActual = CreditoEstadoActual.InteresSemanal;


                double PagoSemanal = CreditoEstadoActual.PagoSemanal;

                double InteresSemanal = (InteresAnual / 365) * 7;
                int PlazosPagados = CreditoEstadoActual.SemanasPagadas;


                // Cálculos

                double AmortizacionMontoTotal = CreditoEstadoActual.AmortizacionMontoTotal;
                double AmortizacionCapital = CreditoEstadoActual.AmortizacionCapital;
                double AmortizacionIntereses = CreditoEstadoActual.AmortizacionIntereses;


                double CalculoNuevosIntereses = InteresSemanalActual;
                double CalculoCapitalPendiente = TotalCapitalPendiente;


                double PlazosAPagarCapital =  Convert.ToDouble( Math.Ceiling(Convert.ToDecimal ( NuevoPlazo) + Convert.ToDecimal(CreditoEstadoActual.SemanasPendientes)));
                int TotalNuevosPlazosCredito = PlazosPagados + Convert.ToInt32(PlazosAPagarCapital);


                double NuevoCapitalSemanal = CalculoCapitalPendiente / PlazosAPagarCapital;
                double NuevoInteresSemanal = CalculoNuevosIntereses;
                double NuevaSemanalidad = NuevoCapitalSemanal + NuevoInteresSemanal;


                double CapitalPendiente = NuevoCapitalSemanal * PlazosAPagarCapital;
                double InteresesPendientes = NuevoInteresSemanal * PlazosAPagarCapital;
                double NuevoTotalPendiente = CapitalPendiente + InteresesPendientes;

                double AhorroDelCliente = (NuevoInteresSemanal * PlazosAPagarCapital) - TotalInteresesPendientes;



                int i = 0;

                for (i = 1; i <= PlazosPagados; i++)
                {
                    vm.Add(new CreResultadoReestructuraVM
                    {
                        Semana = i,
                        TotalPago = AmortizacionMontoTotal,
                        Capital = AmortizacionCapital,
                        Intereses = AmortizacionIntereses,
                        CapitalPendiente = 0,
                        InteresesPendientes = 0,
                        PagoActual = "Pagado",
                        AhorroDelCliente = 0,
                    }
                    );
                }

                i = 0;
                int inicio = PlazosPagados + 1;

                for (i = inicio; i <= TotalNuevosPlazosCredito; i++)
                {
                    vm.Add(new CreResultadoReestructuraVM
                    {
                        Semana = i,
                        TotalPago = NuevaSemanalidad,
                        Capital = NuevoCapitalSemanal,
                        Intereses = NuevoInteresSemanal,
                        CapitalPendiente = NuevoCapitalSemanal,
                        InteresesPendientes = NuevoInteresSemanal,
                        PagoActual = PagoSemanal.ToString("C"),
                        PagoNuevo = NuevaSemanalidad,
                        AhorroDelCliente = Math.Round(AhorroDelCliente, 2),
                    }
                    );
                }

            }
            catch { vm = new List<CreResultadoReestructuraVM>(); }



            return vm;


        }

        public CreSolicitudReestructuraVM RegistrarSolicitud(string Valor, int? CreditoId, int? TipoReestructura, string ImagenBase64 = "")
        {

            CreSolicitudReestructuraVM Solicitud = new CreSolicitudReestructuraVM();

            VerificarParametrosParaRegistro(Valor, CreditoId, TipoReestructura, ImagenBase64);

            try
            {

                Solicitud.Error = Error;

                if (string.IsNullOrEmpty(Solicitud.Error))
                {

                    List<CreResultadoReestructuraVM> PlanPagos = new List<CreResultadoReestructuraVM>();
                    TipoReestructuraCredito _TipoReestructura = (TipoReestructuraCredito)Enum.ToObject(typeof(TipoReestructuraCredito), TipoReestructura.Value);

                    switch (_TipoReestructura)
                    {
                        case TipoReestructuraCredito.CambioMontoSemanal:
                            PlanPagos = CalcularCambioMonto(Convert.ToDouble(Valor), CreditoId.Value);
                            break;
                        case TipoReestructuraCredito.CambioMontoPlazo:
                            PlanPagos = CalcularCambioPlazo(Convert.ToInt32(Valor), CreditoId.Value);
                            break;
                    }

                    Solicitud.Pagos = PlanPagos;
                }

            }
            catch(Exception ex) {
                Error = ex.Message;
                Solicitud = new CreSolicitudReestructuraVM();
                Solicitud.FolioAutorizacionId_FK = 0;
                Solicitud.Error = Error;
            }


            return Solicitud;


        }

        public List<CreResultadoReestructuraVM> CalcularCambioMonto(string json)
        {
            CreSolicitudReestructuraVM CreditoEstadoActual = JsonConvert.DeserializeObject<CreSolicitudReestructuraVM>(json);
            List<CreResultadoReestructuraVM> vm = new List<CreResultadoReestructuraVM>();

            try
            {

                double NuevoMonto = CreditoEstadoActual.NuevoMonto;
                double InteresAnual = CreditoEstadoActual.InteresAnual;

                double TotalCapitalPendiente = CreditoEstadoActual.TotalCapitalPendiente;
                double TotalInteresesPendientes = CreditoEstadoActual.TotalInteresesPendientes;

                double InteresSemanalActual = CreditoEstadoActual.InteresSemanal;


                double PagoSemanal = CreditoEstadoActual.PagoSemanal;

                double InteresSemanal = (InteresAnual / 365) * 7;
                int PlazosPagados = CreditoEstadoActual.SemanasPagadas;


                // Cálculos

                double AmortizacionMontoTotal = CreditoEstadoActual.AmortizacionMontoTotal;
                double AmortizacionCapital = CreditoEstadoActual.AmortizacionCapital;
                double AmortizacionIntereses = CreditoEstadoActual.AmortizacionIntereses;


                double CalculoNuevosIntereses = InteresSemanalActual;
                double CalculoCapitalPendiente = TotalCapitalPendiente;

                double NuevoCapitalSemanal = NuevoMonto - InteresSemanalActual;
                double NuevoInteresSemanal = CalculoNuevosIntereses;
                double NuevaSemanalidad = NuevoCapitalSemanal + NuevoInteresSemanal;

                double PlazosAPagarCapital = Math.Ceiling(CalculoCapitalPendiente / NuevoCapitalSemanal);
                int TotalNuevosPlazosCredito = PlazosPagados + Convert.ToInt32(PlazosAPagarCapital);


                double CapitalPendiente = NuevoCapitalSemanal * PlazosAPagarCapital;
                double InteresesPendientes = NuevoInteresSemanal * PlazosAPagarCapital;
                double NuevoTotalPendiente = CapitalPendiente + InteresesPendientes;

                double AhorroDelCliente = (NuevoInteresSemanal * PlazosAPagarCapital) - TotalInteresesPendientes;



                int i = 0;

                for (i = 1; i <= PlazosPagados; i++)
                {
                    vm.Add(new CreResultadoReestructuraVM
                    {
                        Semana = i,
                        TotalPago = AmortizacionMontoTotal,
                        Capital = AmortizacionCapital,
                        Intereses = AmortizacionIntereses,
                        CapitalPendiente = 0,
                        InteresesPendientes = 0,
                        PagoActual = "Pagado",
                        AhorroDelCliente = 0,
                    }
                    );
                }

                i = 0;
                int inicio = PlazosPagados + 1;

                for (i = inicio; i <= TotalNuevosPlazosCredito; i++)
                {
                    vm.Add(new CreResultadoReestructuraVM
                    {
                        Semana = i,
                        TotalPago = NuevaSemanalidad,
                        Capital = NuevoCapitalSemanal,
                        Intereses = NuevoInteresSemanal,
                        CapitalPendiente = NuevoCapitalSemanal,
                        InteresesPendientes = NuevoInteresSemanal,
                        PagoActual = PagoSemanal.ToString("C"),
                        PagoNuevo = NuevaSemanalidad,
                        AhorroDelCliente = Math.Round(AhorroDelCliente, 2),
                    }
                    );
                }

            }
            catch { vm = new List<CreResultadoReestructuraVM>(); }



            return vm;


        }

        public List<CreResultadoReestructuraVM> CalcularCambioMonto(CreSolicitudReestructuraVM CreditoEstadoActual)
        {
            List<CreResultadoReestructuraVM> vm = new List<CreResultadoReestructuraVM>();

            try
            {


                double NuevoMonto = CreditoEstadoActual.NuevoMonto;
                double InteresAnual = CreditoEstadoActual.InteresAnual;

                double TotalCapitalPendiente = CreditoEstadoActual.TotalCapitalPendiente;
                double TotalInteresesPendientes = CreditoEstadoActual.TotalInteresesPendientes;

                double InteresSemanalActual = CreditoEstadoActual.InteresSemanal;

                double PagoSemanal = CreditoEstadoActual.PagoSemanal;

                double InteresSemanal = (InteresAnual / 365) * 7;
                int PlazosPagados = CreditoEstadoActual.SemanasPagadas;


                // Cálculos

                double AmortizacionMontoTotal = CreditoEstadoActual.AmortizacionMontoTotal;
                double AmortizacionCapital = CreditoEstadoActual.AmortizacionCapital;
                double AmortizacionIntereses = CreditoEstadoActual.AmortizacionIntereses;


                double CalculoNuevosIntereses = InteresSemanalActual;
                double CalculoCapitalPendiente = TotalCapitalPendiente;

                double NuevoCapitalSemanal = NuevoMonto - InteresSemanalActual;
                double NuevoInteresSemanal = CalculoNuevosIntereses;
                double NuevaSemanalidad = NuevoCapitalSemanal + NuevoInteresSemanal;

                double PlazosAPagarCapital = Math.Ceiling(CalculoCapitalPendiente / NuevoCapitalSemanal);
                int TotalNuevosPlazosCredito = PlazosPagados + Convert.ToInt32(PlazosAPagarCapital);


                double CapitalPendiente = NuevoCapitalSemanal * PlazosAPagarCapital;
                double InteresesPendientes = NuevoInteresSemanal * PlazosAPagarCapital;
                double NuevoTotalPendiente = CapitalPendiente + InteresesPendientes;

                double AhorroDelCliente = (NuevoInteresSemanal * PlazosAPagarCapital) - TotalInteresesPendientes;



                int i = 0;

                for (i = 1; i <= PlazosPagados; i++)
                {
                    vm.Add(new CreResultadoReestructuraVM
                    {
                        Semana = i,
                        TotalPago = AmortizacionMontoTotal,
                        Capital = AmortizacionCapital,
                        Intereses = AmortizacionIntereses,
                        CapitalPendiente = 0,
                        InteresesPendientes = 0,
                        PagoActual = "Pagado",
                        AhorroDelCliente = 0,
                    }
                    );
                }

                i = 0;
                int inicio = PlazosPagados + 1;

                for (i = inicio; i <= TotalNuevosPlazosCredito; i++)
                {
                    vm.Add(new CreResultadoReestructuraVM
                    {
                        Semana = i,
                        TotalPago = NuevaSemanalidad,
                        Capital = NuevoCapitalSemanal,
                        Intereses = NuevoInteresSemanal,
                        CapitalPendiente = NuevoCapitalSemanal,
                        InteresesPendientes = NuevoInteresSemanal,
                        PagoActual = PagoSemanal.ToString("C"),
                        PagoNuevo = NuevaSemanalidad,
                        AhorroDelCliente = Math.Round(AhorroDelCliente, 2),
                    }
                    );
                }

            }
            catch { vm = new List<CreResultadoReestructuraVM>(); }



            return vm;


        }

        private List<CreResultadoReestructuraVM> Pagos(double CapitalPendiente = 900, double NuevoCapitalSemanal = 160.11, double NuevoInteresSemanal = 38.89, double InteresSemanalOriginal = 38.89, int Idx = 0)
        {
            double NuevoCapitalPagado = NuevoCapitalSemanal;
            List<CreResultadoReestructuraVM> vm = new List<CreResultadoReestructuraVM>();

            while (CapitalPendiente > 0)
            {
                if (NuevoCapitalPagado > CapitalPendiente)
                {
                    Idx++;
                    vm.Add(new CreResultadoReestructuraVM {
                        Semana = Idx,
                        Capital = NuevoCapitalSemanal,
                        Intereses = NuevoInteresSemanal,
                        CapitalPendiente = NuevoCapitalSemanal,
                        InteresesPendientes = NuevoInteresSemanal,
                        TotalPago = NuevoCapitalSemanal + NuevoInteresSemanal,
                    });
                    CapitalPendiente = CapitalPendiente - NuevoCapitalPagado;
                    if (CapitalPendiente <=0)
                    {
                        break;
                    }
                }
                else
                {
                    Idx++;
                    var ProporcionInteres = NuevoCapitalSemanal / CapitalPendiente;
                    var UltimoInteres = InteresSemanalOriginal * ProporcionInteres;
                    vm.Add(new CreResultadoReestructuraVM
                    {
                        Semana = Idx,
                        Capital = CapitalPendiente,
                        Intereses = NuevoInteresSemanal,
                        CapitalPendiente = CapitalPendiente,
                        InteresesPendientes = NuevoInteresSemanal * ProporcionInteres,
                        TotalPago = NuevoCapitalSemanal + NuevoInteresSemanal,
                    });
                }
            }

            return vm;
        }

        private bool PermitirAumentarPlazo(int SemanasPagadas)
        {
            // 6)	Solicitudes CambioPlazo
            //  -	Incrementar el plazo de crédito
            // o	Si un cliente lleva 0 semanalidades pagadas, no se le permitirá incrementar el plazo.

            return SemanasPagadas > 0;

        }

        private bool PermitirReducirPlazo(int SemanasPendientes)
        {
            // Se pueden reducir las semanalidades hasta #total de Semanas pendientes de pago - 1
            return SemanasPendientes -1 > 0;
        }

        private bool PermitirAumentarMonto()
        {
            // No hay regla de negocio definida.
            // Se regresa true
            return true;
        }

        private bool PermitirReducirMonto()
        {
            // No hay regla de negocio definida.
            // Se regresa true
            return true;
        }

        private CreSolicitudReestructuraVM DatosPrueba(int CreditoId)
        {

            CreSolicitudReestructuraVM CreditoEstadoActual = new CreSolicitudReestructuraVM();

            CreditoEstadoActual.CreditoId_FK = CreditoId;
            CreditoEstadoActual.InteresAnual = 160;
            CreditoEstadoActual.TotalCapitalPendiente = 900;
            CreditoEstadoActual.TotalInteresesPendientes = 359.01;
            CreditoEstadoActual.CapitalSemanal = 100;
            CreditoEstadoActual.InteresSemanal = 39.89;
            CreditoEstadoActual.Plazos = 13;
            CreditoEstadoActual.CapitalPendiente = 900;
            CreditoEstadoActual.InteresPendiente = 359.01;
            CreditoEstadoActual.PagoSemanal = 139.89;
            CreditoEstadoActual.SemanasPagadas = 4;
            CreditoEstadoActual.SemanasPendientes = 9;
            CreditoEstadoActual.EstatusCredito = EstatusCredito.ActivoEnTiempo.ToString();
            CreditoEstadoActual.FechaUltimoPago = DateTime.Now.ToString("dd/MM/yyyy");
            CreditoEstadoActual.FechaCredito = DateTime.Now.ToString("dd/MM/yyyy");
            CreditoEstadoActual.FechaActivacionCredito = DateTime.Now.ToString("dd/MM/yyyy");
            CreditoEstadoActual.TotalPendiente = CreditoEstadoActual.CapitalPendiente + CreditoEstadoActual.InteresPendiente;
            CreditoEstadoActual.AmortizacionMontoTotal = 139.89;
            CreditoEstadoActual.AmortizacionCapital = 100;
            CreditoEstadoActual.AmortizacionIntereses = 39.89;

            CreditoEstadoActual.MontoPendientePago = 1259;

            //
            // Parámetros para modificar monto de pago
            //
            CreditoEstadoActual.MontoMinimoIncremento = Convert.ToDouble(CreditoEstadoActual.PagoSemanal) + 1;
            CreditoEstadoActual.MontoMaximoIncremento = 25000;

            var _pagoSemanal = Convert.ToDouble(CreditoEstadoActual.PagoSemanal) * .50;
            var _interesSemanal = Convert.ToDouble(CreditoEstadoActual.AmortizacionIntereses);
            _interesSemanal += 1;

            CreditoEstadoActual.MontoMinimoDecremento = _interesSemanal > _pagoSemanal ? _interesSemanal : _pagoSemanal;
            CreditoEstadoActual.MontoMaximoDecremento = Convert.ToDouble(CreditoEstadoActual.PagoSemanal) - 1;

            CreditoEstadoActual.PuedeAumentarMonto = PermitirAumentarMonto();
            CreditoEstadoActual.PuedeReducirMonto = PermitirReducirMonto();

            //
            // Parámetros para modificar plazos
            //
            CreditoEstadoActual.PuedeReducirPlazo = PermitirReducirPlazo(CreditoEstadoActual.SemanasPendientes);
            CreditoEstadoActual.PuedeAumentarPlazo = PermitirAumentarPlazo(CreditoEstadoActual.SemanasPagadas);
            CreditoEstadoActual.PuedeModificarPlazos = CreditoEstadoActual.PuedeAumentarPlazo || CreditoEstadoActual.PuedeReducirPlazo;
            CreditoEstadoActual.PlazoMaximoIncremento = CreditoEstadoActual.SemanasPagadas;
            CreditoEstadoActual.PlazoMaximoDecremento = CreditoEstadoActual.SemanasPendientes - 1;


            return CreditoEstadoActual;

        }

        private void VerificarParametrosParaRegistro(string Valor, int? CreditoId, int? TipoReestructura, string ImagenBase64 = "")
        {
            if (CreditoId == null)
            {
                Error = Error_DatoCredito;
                return;
            }

            if (TipoReestructura == null)
            {
                Error = Error_TipoReestructura;
                return;
            }

            if (string.IsNullOrEmpty(Valor))
            {
                Error = Error_NuevoValor;
                return;
            }

            if (string.IsNullOrEmpty(ImagenBase64))
            {
                Error = Error_Imagen;
                return;
            }
        }
    }
}
