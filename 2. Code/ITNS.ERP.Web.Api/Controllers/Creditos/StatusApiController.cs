using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/StatusApi")]
    public class StatusApiController : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        #endregion

        #region Constructor
        public StatusApiController(
              IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreParametrosRepository = CreParametrosRepository;
        }
        #endregion

        #region Actions
        [HttpGet]
        [AllowAnonymous]
        [Route("GetStatus")]
        public async Task<HttpResponseMessage> GetStatusService()
        {
            string ApiStatusServer = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "StatusApi").Valor;
            return Request.CreateResponse(HttpStatusCode.OK);
        }
        [HttpGet]
        [Route("GetCreParametros")]
        public async Task<HttpResponseMessage> GetCreParametros()
        {
            try
            {
                var DataPametros = _CreParametrosRepository.All.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, DataPametros);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpPost]
        [Route("AddCreParametros")]
        public async Task<HttpResponseMessage> AddCreParametros(string Nombre, string Descripcion, string Valor, string Categoria, string Tipo,bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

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
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPut]
        [Route("EditCreParametros")]
        public async Task<HttpResponseMessage> EditCreParametros(int Id,string Nombre, string Descripcion, string Valor, string Categoria, string Tipo, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                var Parametro = _CreParametrosRepository.GetSingle(x => x.Id == Id);
                Parametro.Nombre = Nombre;
                Parametro.Descripcion = Descripcion;
                Parametro.Valor = Valor;
                Parametro.Categoria = Categoria;
                Parametro.Tipo = Tipo;
                Parametro.Modified_Date = DateTime.Now;
                Parametro.Modified_User = CurrentUserId;

                _CreParametrosRepository.Edit(Parametro);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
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
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        #endregion
    }
}