using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Motores;
using ITNSPDF;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{

    public class MotoresController : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IMotoresCreditosService _MotoresCreditosService;
        private readonly IConektaService _ConektaService;
        private readonly IOXXOPayService _OXXOPayService;


        #endregion

        #region Constructor
        public MotoresController(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IMotoresCreditosService MotoresCreditosService
            , IConektaService ConektaService
            , IOXXOPayService OXXOPayService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _MotoresCreditosService = MotoresCreditosService;
            _ConektaService = ConektaService;
            _OXXOPayService = OXXOPayService;
        }
        #endregion

        [HttpPost]
        [Route("AddCreParametros")]
        public async Task<HttpResponseMessage> AddBirdConfig(string Nombre,string Descripcion, string Valor,string Categoria,string Tipo)
        {
            try
            {

                CreParametros Config = new CreParametros
                {
                    Nombre = Nombre,
                    Descripcion = Descripcion,
                    Valor = Valor,
                    Activo = true,
                    Categoria = Categoria,
                    Tipo = Tipo,
                    CantidadDecimales = 0,
                    Created_Date = DateTime.Now,
                    Created_User = 1,

                };
                _CreParametrosRepository.Add(Config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"{ex.Message}");
            }
        }

        [HttpDelete]
        [Route("DeleteCreParametro")]
        public async Task<HttpResponseMessage> DeleteConfig(int ConfigId)
        {
            try
            {
                var config = _CreParametrosRepository.GetSingle(x => x.Id == ConfigId);

                _CreParametrosRepository.Delete(config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"{ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetCreParametro")]
        public async Task<HttpResponseMessage> GetBirdConfig()
        {
            try
            {
                var config = _CreParametrosRepository.All.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, config);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"{ex.Message}");
            }
        }
        [HttpGet]
        [Route("api/Creditos/Motores/GetEstadoCuenta")]
        public HttpResponseMessage GetEstadoCuenta(int CreditId)
        {
            try
            {
                CreEstadoCuentaVM Result = EstadosCuenta(CreditId);
                var DataJson = JsonConvert.SerializeObject(Result);
                return Request.CreateResponse(HttpStatusCode.OK, DataJson);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }
        [HttpGet]
        [Route("api/Creditos/Motores/ReciboPagoConekta")]
        public async Task<HttpResponseMessage> GetReciboPagosConekta(int CreditId)
        {
            try
            {
                CreReciboPagoConektaVM Result = await ReciboPagoConekta(CreditId, CurrentUserId);
                var DataJson = JsonConvert.SerializeObject(Result);
                return Request.CreateResponse(HttpStatusCode.OK, DataJson);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }


        [HttpGet]
        [Route("api/Creditos/Motores/GetEstadoCuentaPrueba")]
        public HttpResponseMessage GetEstadoCuentaPrueba(int CreditId)
        {
            try
            {
                var Result = _MotoresCreditosService.EstadosCuenta(CreditId, CurrentCompanyId);
                var DataJson = JsonConvert.SerializeObject(Result);
                return Request.CreateResponse(HttpStatusCode.OK, DataJson);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }
        [HttpGet]
        [Route("api/Creditos/Motores/ReciboPagoConektaPrueba")]
        public async Task<HttpResponseMessage> ReciboPagoConektaPrueba(int CreditId)
        {
            try
            {
                var Result = await _MotoresCreditosService.ReciboPagoConekta(CreditId, CurrentUserId, CurrentCompanyId);
                var DataJson = JsonConvert.SerializeObject(Result);
                return Request.CreateResponse(HttpStatusCode.OK, DataJson);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        public CreEstadoCuentaVM EstadosCuenta(int IdCredito)
        {

            var Credito = _CreCreditoRepository.GetSingle(s => s.Id == IdCredito && s.CompanyId_FK == CurrentCompanyId);

            CreEstadoCuentaVM Resultado = new CreEstadoCuentaVM();

            Resultado.nombrCliente = Credito.Cliente.NombreCompleto;
            Resultado.montoCredito = Credito.TotalCredito;
            Resultado.pendientePago = Credito.TotalCredito - (Credito.CapitalPagado + Credito.InteresPagado);
            Resultado.fechaCredito = Credito.Created_Date;
            Resultado.numCredito = Credito.Id.ToString("D8");
            Resultado.banco = "STP";
            Resultado.clabe = Credito.stpClabe;

            Resultado.amortizaciones = new List<CreECAmortizacionesVM>();
            int index = 1;
            foreach (var am in Credito.Amortizaciones)
            {
                CreECAmortizacionesVM item = new CreECAmortizacionesVM();
                item.numPago = index;
                item.fechaVencimiento = am.FechaVencim;
                item.Pendiente = am.PagosAmortizacion.Count() == 0 ? true : false;
                item.Estatus = am.PagosAmortizacion.Count() == 0 ? Resource.Pending2 : "Pagado";
                item.montoAPagar = am.MontoTotal;

                if (item.Pendiente == false)
                {
                    item.montoPagado = am.PagosAmortizacion.Sum(s => s.MontoPago);
                    item.fechaPago = am.PagosAmortizacion.Max(s => s.FechaPago);
                }
                Resultado.amortizaciones.Add(item);
                index++;
            }

            string FilePath = _ParameterRepository.GetSingle(w => w.Name == "ProofOfAddress" && w.Category == "Credit").Value + "/" + Credito.CompanyId_FK + "/";
            string BaseApi = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "APIBaseAddress").Valor;


            Resultado.respPDF = BaseApi + FilePath.Remove(0, 1) + "/EstadoDeCuenta/" + Resultado.numCredito + ".pdf";
            Resultado.respPDF_FULL = BaseApi + FilePath.Remove(0, 1) + "/EstadoDeCuenta/FULL_" + Resultado.numCredito + ".pdf";

            var webRequest = WebRequest.Create(BaseApi + "credit/Motores/GetPDFEstadocuenta/" + Credito.Id);

            using (var response = webRequest.GetResponse())
            {
            }

            return Resultado;


        }

        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<CreReciboPagoConektaVM> ReciboPagoConekta(int IdCredito, int? UserId)
        {
            string NumReferencia = null;
            string FechaExpira = null;
            string MontoPagar = null;
            CreReciboPagoConektaVM Resultado = new CreReciboPagoConektaVM();

            var Credito = _CreCreditoRepository.GetSingle(s => s.Id == IdCredito && s.CompanyId_FK == CurrentCompanyId);


            ICreditInfoService CreditInfoService = new CreditInfoService();

            decimal MontoaPagar = CreditInfoService.MontoPendientePago(IdCredito);


            var responseOrderPayment = _OXXOPayService.GetReferenceOXXO(IdCredito, UserId.Value);

            if (!responseOrderPayment.Success)
            {
                return Resultado;
            }

            NumReferencia = responseOrderPayment.Value.Referencia;
            FechaExpira = responseOrderPayment.Value.Referencia.ToString();
            MontoPagar = MontoaPagar.ToString();


            Resultado.NumCredito = Credito.Id.ToString("D8");
            Resultado.NombreCliente = Credito.Cliente.NombreCompleto;
            Resultado.NumReferencia = NumReferencia;
            Resultado.MontoPagar = MontoPagar;
            Resultado.FechaVencimiento = FechaExpira;


            string FilePath = _ParameterRepository.GetSingle(w => w.Name == "ProofOfAddress" && w.Category == "Credit").Value + "/" + Credito.CompanyId_FK + "/";
            string BaseApi = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "APIBaseAddress").Valor;

            Resultado.respPDF = BaseApi + FilePath.Remove(0, 1) + "/ReciboPagoConekta/" + Resultado.NumCredito + ".pdf";

            var webRequest = WebRequest.Create(BaseApi + "credit/Motores/GetReciboPagoConekta/" + Credito.Id);

            using (var response = webRequest.GetResponse())
            {
            }

            return Resultado;
        }

    }
}