using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.ViewModels.Credito;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{

    public interface ICreditEvalService
    {
        Task<dtoCapacidadCrediticia> CapacidadCrediticia(int IdCliente,
                                                        int IdProducto,
                                                        int CurrentCompanyId,
                                                        List<decimal> CalifCelularGarantia,
                                                        double CalifCirculoCredito = 0,
                                                        int? IdCirculoCredito = null,
                                                        int? UserId = null,
                                                        int? WarehouseId = null);
        CreditServiceResponse<dtoEvalData> BuscarCliente(string CURP);

        RangoScoreConValores RangoPorScore(double Score, int ProductoId, int? Rango);
    }
    public class CreditEvalService : ICreditEvalService
    {
        protected readonly IUnitOfWork _unitOfWork;
        private readonly IMoffinService _Moffin;
        private readonly ICreditInfoService _CreditInfo;
        private readonly IModeliasService _ModeliasService;
        private readonly IEntityBaseRepository<ErrorLog> _ErrorLogRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly IEntityBaseRepository<CreEvaluacionHistorico> _CreEvaluacionHistoricoRepository;



        public CreditEvalService(IUnitOfWork unitOfWork
                                , IMoffinService Moffin
                                , ICreditInfoService CreditInfo
                                , IModeliasService ModeliasService
                                , IEntityBaseRepository<ErrorLog> ErrorLogRepository
                                , IEntityBaseRepository<Warehouse> WarehouseRepository
                                , IEntityBaseRepository<CreCliente> CreClienteRepository
                                , IEntityBaseRepository<CreProducto> CreProductoRepository
                                , IEntityBaseRepository<CreEvaluacionHistorico> CreEvaluacionHistoricoRepository
            )
        {
            _unitOfWork = unitOfWork;

            _Moffin = Moffin;
            _CreditInfo = CreditInfo;
            _ModeliasService = ModeliasService;

            _ErrorLogRepository = ErrorLogRepository;
            _WarehouseRepository = WarehouseRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreProductoRepository = CreProductoRepository;
            _CreEvaluacionHistoricoRepository = CreEvaluacionHistoricoRepository;
        }


        // Función generada y modificada para incluir flujo Modelias
        // a partir de ITNS.ERP.Web.Helpers.Credit.CreditHelpers.CapCredit
        public async Task<dtoCapacidadCrediticia> CapacidadCrediticia(int IdCliente,
                                                        int IdProducto,
                                                        int CurrentCompanyId,
                                                        List<decimal> CalifCelularGarantia,
                                                        double CalifCirculoCredito = 0,
                                                        int? IdCirculoCredito = null,
                                                        int? UserId = null,
                                                        int? WarehouseId = null)
        {

            dtoCapacidadCrediticia CapCreditVM = new dtoCapacidadCrediticia();

            const string MENSAJE_RECHAZADO = "El cliente no alcanzó la calificación para proporcionar un crédito.";

            try
            {

                ScoreAndType RespuestaScore = null;
                var DatosProductoCredito = new DatosProductoCredito();

                RangoAsignado rangoAsignado = RangoAsignado.Cero;
                ResultadoAprobacion resultadoAprobacion = ResultadoAprobacion.Aprobado;

                double CalifBuro = 0;
                string ModeliasId = null;

                CapCreditVM.EvaluacionHistorico_Id = 0;

                var cliente = _CreClienteRepository.All.AsNoTracking().Where(a => a.Id == IdCliente).FirstOrDefault();

                TipoScoring tipoScoring = (TipoScoring)Enum.Parse(typeof(TipoScoring), _CreditInfo.ParamValueInteger("Operacion", "FlujoEvaluacion").ToString());
                RangoAsignado? RangObtenido = null;

                switch (tipoScoring)
                {
                    case TipoScoring.Moffin:
                        RangObtenido = null;
                        CapCreditVM.TipoScoring = tipoScoring;
                        CalifBuro = await CalificacionMoffin(cliente.Id);
                        break;
                    case TipoScoring.Modelias:
                        int NumeroAleatorio = 100;
                        RespuestaScore = await ScoreCrediticio(cliente, NumeroAleatorio, UserId);
                        CalifBuro = RespuestaScore.Score;
                        RangObtenido = RespuestaScore.RangoAsignado;
                        CapCreditVM.TipoScoring = RespuestaScore.Tipo;
                        ModeliasId = RespuestaScore.ModeliasId;
                        break;
                }

                CalifBuro = CalifBuro < 0 ? 0 : CalifBuro;

                CapCreditVM.califBuro = Convert.ToDecimal(CalifBuro);

                CalifCirculoCredito = CalifCirculoCredito < 0 ? 0 : CalifCirculoCredito;
                CapCreditVM.CalifCirculoCredito = Convert.ToDecimal(CalifCirculoCredito);

                List<double> Calificaciones = new List<double>();
                Calificaciones.Add(CalifCirculoCredito);
                Calificaciones.Add(CalifBuro);

                var MejorCalificacion = Calificaciones.Max(a => a);

                double PromedioCalificacion = CalifBuro;

                CapCreditVM.califBuroCredito = Convert.ToDecimal(PromedioCalificacion);

                var Producto = _CreProductoRepository.All.AsNoTracking().Where(s => s.Id == IdProducto).FirstOrDefault();
                CapCreditVM.CreditoaOtorgar = Producto.MontoMaximoCredito;
                DatosProductoCredito.DescripcionProducto = Producto.DescripcionProducto;

                var RangoPorScoreResult = RangoPorScore(PromedioCalificacion, Producto, RangObtenido);
                rangoAsignado = RangoPorScoreResult.RangoAsignado;
                DatosProductoCredito.RangoAsignadoValorMinimo = RangoPorScoreResult.RangoValorMinimo;
                DatosProductoCredito.RangoAsignadoValorMaximo = RangoPorScoreResult.RangoValorMaximo;

                CapCreditVM.CreditoaOtorgar = (Producto.MontoMaximoCredito * (RangoPorScoreResult.PorcentajeCredito / 100));

                foreach (var i in CalifCelularGarantia)
                {
                    CapCreditVM.CreditoaOtorgar = CapCreditVM.CreditoaOtorgar - (CapCreditVM.CreditoaOtorgar * (i / 100));
                }

                switch(rangoAsignado)
                {
                    case RangoAsignado.Rechazado:
                        resultadoAprobacion = ResultadoAprobacion.Rechazado;
                        var mensajeRechazado = CapCreditVM.Error.Where(a => a.Contains(MENSAJE_RECHAZADO)).FirstOrDefault();
                        if (mensajeRechazado == null)
                        {
                            CapCreditVM.Error.Add(MENSAJE_RECHAZADO);
                        }
                        break;

                    case RangoAsignado.Error:
                        resultadoAprobacion = ResultadoAprobacion.Rechazado;
                        CapCreditVM.Error.Add(RespuestaScore.Mensaje);
                        break;


                    default:
                        if (PromedioCalificacion == 0)
                        {
                            rangoAsignado = RangoAsignado.Cero;
                            var PorcentajeReduccionClienteSinBuroCredito = _CreditInfo.ParamValueDecimal("ParametrosGenerales", "PorcentajeReduccionClienteSinBuroCredito");
                            CapCreditVM.CreditoaOtorgar = Producto.MontoMaximoCredito - (Producto.MontoMaximoCredito * ((decimal)PorcentajeReduccionClienteSinBuroCredito / 100));
                        }
                        else
                        {
                            var RangoMinimo = Producto.RangoBuro.OrderBy(a => a.CalifMin).FirstOrDefault();

                            if (RangoMinimo != null)
                            {
                                if (PromedioCalificacion >= 0 && PromedioCalificacion < RangoMinimo.CalifMin)
                                {
                                    // NO APROBADO
                                    rangoAsignado = RangoAsignado.Rechazado;
                                    resultadoAprobacion = ResultadoAprobacion.Rechazado;
                                    CapCreditVM.Error.Add(MENSAJE_RECHAZADO);
                                }
                            }
                        }
                        break;

                }









                var ClienteNombre = string.Empty;
                if (!string.IsNullOrEmpty(cliente.Nombre))
                    ClienteNombre += cliente.Nombre + " ";

                if (!string.IsNullOrEmpty(cliente.ApPaterno))
                    ClienteNombre += cliente.ApPaterno + " ";

                if (!string.IsNullOrEmpty(cliente.ApMaterno))
                    ClienteNombre += cliente.ApMaterno;

                int _WarehouseId = 0;
                if (WarehouseId != null)
                {
                    int _w = Convert.ToInt32(WarehouseId);
                    var sucursal = _WarehouseRepository.All.AsNoTracking().Where(a => a.Id == _w).FirstOrDefault();
                    if (sucursal != null)
                    {
                        _WarehouseId = _w;
                    }
                }

                bool BuroInternoPersonas = _CreditInfo.ClienteEnBuroInterno(IdCliente);

                try
                {
                    CreEvaluacionHistorico evaluacion = new CreEvaluacionHistorico
                    {

                        BuroInternoCelulares = false,
                        BuroInternoPersonas = BuroInternoPersonas,
                        CalificacionBuro = Convert.ToDecimal(PromedioCalificacion),
                        ClienteId_FK = IdCliente,
                        MontoAutorizado = CapCreditVM.CreditoaOtorgar,
                        Created_Date = DateTime.Now,
                        Created_User = UserId == null ? 1 : Convert.ToInt32(UserId),

                        EvalBuro = Convert.ToDecimal(CalifBuro),
                        EvalCirculoCredito = Convert.ToDecimal(CalifCirculoCredito),
                        CirculoCreditoId_FK = IdCirculoCredito,
                        DirCalle = cliente.DirCalle,
                        DirCiudad = cliente.DirCiudad,
                        DirCol = cliente.DirCol,
                        DirEstado = cliente.DirEstado,
                        CodigoPostal = cliente.CodigoPostal.Trim(),
                        CalleReferencia = cliente.CalleReferencia,
                        NumeroExterior = cliente.NumeroExterior,
                        NumeroInterior = cliente.NumeroInterior,
                        ClienteNombre = ClienteNombre,

                        RangoAsignado = rangoAsignado,
                        ResultadoAprobacion = resultadoAprobacion,

                        DescripcionProducto = DatosProductoCredito.DescripcionProducto,
                        RangoAsignadoValorMinimo = DatosProductoCredito.RangoAsignadoValorMinimo,
                        RangoAsignadoValorMaximo = DatosProductoCredito.RangoAsignadoValorMaximo,

                        TipoScoring = CapCreditVM.TipoScoring,
                        ModeliasId = ModeliasId,
                    };

                    if (_WarehouseId > 0)
                    {
                        evaluacion.WarehouseId_FK = _WarehouseId;
                    }

                    _CreEvaluacionHistoricoRepository.Add(evaluacion);
                    _unitOfWork.Commit();

                    CapCreditVM.EvaluacionHistorico_Id = evaluacion.Id;
                }
                catch (DbEntityValidationException e)
                {
                    CapCreditVM = null;
                    _ErrorLogRepository.Add(new ErrorLog
                    {
                        ActionName = "CapacidadCrediticia",
                        CompanyId = CurrentCompanyId,
                        AppName = "ERP",
                        ControllerName = "ICreditEvalService",
                        Created_Date = DateTime.Now,
                        Created_User = UserId.Value,
                        ErrorDescription = GetEntityValidationErrors(e),
                    });
                }
                catch (Exception ex) {
                    CapCreditVM = null;
                    _ErrorLogRepository.Add(new ErrorLog
                    {
                        ActionName = "CapacidadCrediticia",
                        CompanyId = CurrentCompanyId,
                        AppName = "ERP",
                        ControllerName = "ICreditEvalService",
                        Created_Date = DateTime.Now,
                        Created_User = UserId.Value,
                        ErrorDescription = ex.Message,
                    });
                }
            }
            catch (Exception ex) {
                CapCreditVM = null;
                _ErrorLogRepository.Add(new ErrorLog
                {
                    ActionName = "CapacidadCrediticia",
                    CompanyId = CurrentCompanyId,
                    AppName = "ERP",
                    ControllerName = "ICreditEvalService",
                    Created_Date = DateTime.Now,
                    Created_User = UserId.Value,
                    ErrorDescription = ex.Message,
                });
            }

            return CapCreditVM;
        }


        public async Task<ScoreAndType> ScoreCrediticio(CreCliente Cliente, int NumeroAleatorio, int? CurrentUserId = 0)
        {
            ScoreAndType result = new ScoreAndType();

            double score = 0;
            if (NumeroAleatorio < 50)
            {
                score = await CalificacionMoffin(Cliente.Id);
                result.Score = score;
                result.Tipo = TipoScoring.Moffin;
                result.RangoAsignado = null;
                if (score < 0)
                {
                    result = CalificacionModelias(Cliente, NumeroAleatorio, CurrentUserId);
                    result.Score = score;
                    result.Tipo = TipoScoring.Modelias;
                    result.RangoAsignado = result.RangoAsignado;
                }
            }
            else
            {
                result = CalificacionModelias(Cliente, NumeroAleatorio, CurrentUserId);
                if (result == null)
                {
                    result = new ScoreAndType();
                    score = await CalificacionMoffin(Cliente.Id);
                    result.Score = score;
                    result.Tipo = TipoScoring.Moffin;
                    result.RangoAsignado = null;
                } else
                {
                    result.Tipo = TipoScoring.Modelias;
                    result.RangoAsignado = result.RangoAsignado;
                }
            }
            return result;
        }

        public async Task<double> CalificacionMoffin(int IdCliente)
        {
            double result = -1;
            HttpResponseMessage response = null;
            response = _Moffin.ScoreCrediticio(IdCliente, 1);
            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK:
                    string calif = await response.Content.ReadAsStringAsync();
                    calif = calif.Replace("\"", "");
                    if (string.IsNullOrEmpty(calif))
                    {
                        result = -1;
                    }
                    else
                    {
                        result = Convert.ToDouble(calif);
                    }
                    break;
                case System.Net.HttpStatusCode.BadRequest:
                    result = -1;
                    break;
                default:
                    result = -1;
                    break;
            }

            return result;

        }

        // ScoreAndType
        public ScoreAndType CalificacionModelias(CreCliente Cliente, int NumeroAleatorio, int? CurrentUserId = 0)
        {
            ScoreAndType result = new ScoreAndType();

            var DatosCliente = new
            {
                CURP = Cliente.CURP,
                Email = Cliente.Email,
                Telefono = Cliente.Telefono,
                CurrentUserId = CurrentUserId
            };

            try
            {
                var RespuestaModelias = _ModeliasService.GetScoreCrediticio(DatosCliente.CURP,
                                                                            DatosCliente.Email,
                                                                            DatosCliente.Telefono,
                                                                            DatosCliente.CurrentUserId);

                if (RespuestaModelias.Success)
                    result.Score = RespuestaModelias.Value.Score;
                else
                    result.Mensaje = RespuestaModelias.Message;

                result.RangoAsignado = RespuestaModelias.Value.RangoAsignado;
                result.ModeliasId = RespuestaModelias.Value.Id;

            }
            catch { result = null; }

            if (result.RangoAsignado == RangoAsignado.SinRespuesta)
                result = null;

            return result;

        }

        public CreditServiceResponse<dtoEvalData> BuscarCliente(string CURP)
        {

            try {

                var cliente = _CreClienteRepository.GetSingle(a => a.CURP == CURP);
                if (cliente == null)
                {
                    return new CreditServiceResponse<dtoEvalData>
                    {
                        Success = false,
                        Message = "100",
                        Data = null
                    };
                }

                dtoEvalData result = new dtoEvalData();

                result.ClienteId_FK = cliente.Id;
                result.Activo = cliente.Activo;
                result.ApMaterno = cliente.ApMaterno;
                result.ApPaterno = cliente.ApPaterno;
                result.CURP = CURP;
                result.FechaNacimiento = cliente.FechaNacimiento;
                result.INE = cliente.INE;
                result.Nombre = cliente.Nombre;
                result.RFC = cliente.RFC;

                int MesesVigenciaINE = _CreditInfo.ParamValueInteger("ParametrosGenerales", "MesesVigenciaINE");
                int MesesAntiguedadComprobante = _CreditInfo.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");

                result.CreditoPreAutorizadoId = 0;

                var CreditoAutorizado = _CreditInfo.CreditoPreAutorizadoId(cliente.Id);
                if (CreditoAutorizado != null)
                {
                    result.CreditoPreAutorizadoId = CreditoAutorizado.CreditoId;
                }

                result.EnBuroInterno = _CreditInfo.ClienteEnBuroInterno(cliente.Id);
                result.TieneCreditoActivo = cliente.Creditos.Where(a => a.Activo && a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso).Count() > 0;

                var ine = cliente.Comprobantes.Where(a => a.Tipo == TipoComprobante.INE).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                DateTime Vigencia = new DateTime(ine.Vigencia.Year, ine.Vigencia.Month, ine.Vigencia.Day, 23, 59, 59);
                result.Vigencia_INE = Vigencia >= DateTime.Now;

                return new CreditServiceResponse<dtoEvalData>
                {
                    Success = true,
                    Message = string.Empty,
                    Data = result
                };

            }
            catch (Exception ex)
            {
                return new CreditServiceResponse<dtoEvalData>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null
                };
            }

        }

        public int GetRandomNumber()
        {
            return _CreditInfo.GetRandomNumber();
        }

        public RangoScoreConValores RangoPorScore(double Score, int ProductoId, int? Rango)
        {
            var Producto = _CreProductoRepository.All.AsNoTracking().Where(a => a.Id == ProductoId).FirstOrDefault();

            if (Rango == null)
                return RangoPorScore(Score, Producto, null);

            return RangoPorScore(Score, Producto, (RangoAsignado)Enum.Parse(typeof(RangoAsignado), Rango.ToString()));

        }

        private RangoScoreConValores RangoPorScore(double Score, CreProducto Producto, RangoAsignado? Rango)
        {
            RangoScoreConValores result = new RangoScoreConValores
            {
                RangoValorMinimo = 0,
                RangoValorMaximo = 0,
                RangoAsignado = RangoAsignado.Cero,
            };

            if (Rango != null) // Modelias
            {
                switch(Rango)
                {
                    case RangoAsignado.Cero:
                    case RangoAsignado.Rechazado:
                    case RangoAsignado.Error:
                        result.RangoAsignado = Rango.Value;
                        break;
                    case RangoAsignado.SinRespuesta:
                        result.RangoAsignado = Rango.Value;
                        // Do nothing
                        break;
             
                    default:
                        foreach (var i in Producto.RangoBuro)
                        {
                            var NombreRango = i.Nombre.ToUpper().Replace("RANGO ", string.Empty);
                            if (NombreRango.ToUpper() == Rango.ToString().ToUpper())
                            {
                                NombreRango = NombreRango.ToLower();
                                NombreRango = NombreRango.Substring(0, 1).ToUpper() + NombreRango.Substring(1).ToLower();

                                result.RangoValorMinimo = i.CalifMin;
                                result.RangoValorMaximo = i.CalifMax;
                                result.PorcentajeCredito = i.MaxCredito;

                                result.RangoAsignado = (RangoAsignado)Enum.Parse(typeof(RangoAsignado), NombreRango);
                            }
                        }
                        break;
                }

            }
            else
            {
                var RangoMinimo = Producto.RangoBuro.Where(a => a.Nombre.ToUpper() == "RANGO BAJO").FirstOrDefault();
                if (Score > 0 && Score < RangoMinimo.CalifMin)
                {
                    result.RangoAsignado = RangoAsignado.Rechazado;
                }
                else
                {
                    foreach (var i in Producto.RangoBuro)
                    {
                        if (Score >= i.CalifMin && Score <= i.CalifMax)
                        {
                            result.RangoValorMinimo = i.CalifMin;
                            result.RangoValorMaximo = i.CalifMax;
                            result.PorcentajeCredito = i.MaxCredito;


                            switch (i.Nombre.ToUpper())
                            {
                                case "RANGO BAJO":
                                    result.RangoAsignado = RangoAsignado.Bajo;
                                    break;
                                case "RANGO MEDIO":
                                    result.RangoAsignado = RangoAsignado.Medio;
                                    break;
                                case "RANGO ALTO":
                                    result.RangoAsignado = RangoAsignado.Alto;
                                    break;

                            }
                        }
                    }

                }
            }

            return result;

        }


        public class ScoreAndType
        {
            public string ModeliasId { get; set; }
            public double Score { get; set; }
            public TipoScoring Tipo { get; set; }
            public RangoAsignado? RangoAsignado { get; set; }
            public string Mensaje { get; set; }
        }

        public class DatosProductoCredito
        {
            public string DescripcionProducto { get; set; } = string.Empty;
            public double RangoAsignadoValorMinimo { get; set; } = 0;
            public double RangoAsignadoValorMaximo { get; set; } = 0;
        }

        private string GetEntityValidationErrors(DbEntityValidationException e)
        {
            var errorMessage = string.Empty;
            foreach (var error in e.EntityValidationErrors)
            {
                foreach (var thisError in error.ValidationErrors)
                {
                    errorMessage += thisError.ErrorMessage + "|";
                }
            }
            return errorMessage;

        }

    }

    public class RangoScoreConValores
    {
        public RangoAsignado RangoAsignado { get; set; }
        public double RangoValorMinimo { get; set; }
        public double RangoValorMaximo { get; set; }
        public decimal PorcentajeCredito { get; set; }
    }


}
