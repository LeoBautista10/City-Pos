using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ITNS.ERP.Model;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Localization;
using RestSharp;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Text;
using Newtonsoft.Json;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Data;
using ITNS.ERP.Services;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/BuroCredito")]
    public class BuroCreditoController : BaseAPIController
    {
        #region Properties
        private readonly IBuroCreditoService _BuroCreditoService;
        private readonly IEntityBaseRepository<Cre_BuroCreditoConfig> _CreBuroCreditoConfigRepository;
        #endregion

        #region Constructor
        public BuroCreditoController(
              IBuroCreditoService BuroCreditoService
            , IEntityBaseRepository<Cre_BuroCreditoConfig> CreBuroCreditoConfigRepository
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreBuroCreditoConfigRepository = CreBuroCreditoConfigRepository;
            _BuroCreditoService = BuroCreditoService;
        }
        #endregion


        #region Actions

        #region Config

        [HttpGet]
        [Route("GetConfig")]
        public async Task<HttpResponseMessage> GetCreParametros()
        {
            try
            {
                var DataConfig = _CreBuroCreditoConfigRepository.All.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, DataConfig);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpPost]
        [Route("AddConfig")]
        public async Task<HttpResponseMessage> AddConfig(string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                Cre_BuroCreditoConfig Config = new Cre_BuroCreditoConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreBuroCreditoConfigRepository.Add(Config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPut]
        [Route("EditConfig")]
        public async Task<HttpResponseMessage> EditConfig(int ConfigId, string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                var DataConfig = _CreBuroCreditoConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;
                DataConfig.Modified_User = CurrentUserId;
                DataConfig.Modified_Date = DateTime.Now;

                _CreBuroCreditoConfigRepository.Edit(DataConfig);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpDelete]
        [Route("DeleteConfig")]
        public async Task<HttpResponseMessage> DeleteConfig(int ConfigId)
        {
            try
            {
                var config = _CreBuroCreditoConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreBuroCreditoConfigRepository.Delete(config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion


        [HttpPost]
        [Route("AddBuroCreditoConfig")]
        public async Task<HttpResponseMessage> AddBuroCreditoConfig(string Nombre, string Valor)
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    Cre_BuroCreditoConfig Config = new Cre_BuroCreditoConfig
                    {
                        Nombre = Nombre,
                        Valor = Valor,
                        Created_Date = DateTime.Now,
                        Created_User = 1,

                    };
                    _context.CreBuroCreditoConfig.Add(Config);
                    _context.SaveChanges();

                    return Request.CreateResponse(HttpStatusCode.OK);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"{ex.Message}");
            }
        }

        [HttpDelete]
        [Route("DeleteBuroCreditoConfig")]
        public async Task<HttpResponseMessage> DeleteBuroCreditoConfig(int ConfigId)
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var config = _context.CreBuroCreditoConfig.FirstOrDefault(x => x.Id == ConfigId);

                    _context.CreBuroCreditoConfig.Remove(config);
                    _context.SaveChanges();

                    return Request.CreateResponse(HttpStatusCode.OK);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"{ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetBuroCreditoConfig")]
        public async Task<HttpResponseMessage> GetBuroCreditoConfig()
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    var config = _context.CreBuroCreditoConfig.ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, config);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"{ex.Message}");
            }
        }


        /// <summary>
        ///  Obtiene y almacena el score crediticio de un cliente. Si el cliente ya tiene un score vigente, devuelve el score existente.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ScoreCrediticio")]
        public async Task<HttpResponseMessage> ScoreCrediticioNuevo(int ClienteId)
        {
            try
            {
                var response = _BuroCreditoService.ScoreCrediticio(ClienteId, CurrentUserId,CurrentCompanyId);
                var contentString = await response.Result.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');

                if (response.Result.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        /// <summary>
        /// Obtines el informe de crédito de un cliente.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ReportCrediticio")]
        public async Task<HttpResponseMessage> ReportCrediticio(int ClienteId)
        {
            try
            {
                var response = _BuroCreditoService.ReportCrediticio(ClienteId, CurrentUserId,CurrentCompanyId);
                var contentString = await response.Result.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');

                if (response.Result.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (HttpRequestException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}:{ex.Message}");

            }
        }
        #endregion

    }

}