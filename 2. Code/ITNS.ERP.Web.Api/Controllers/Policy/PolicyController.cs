using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Catalog;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Catalogs;
using ITNS.ERP.Web.Api.ViewModels.Sale;
using ITNS.ERP.Web.Api.ViewModels.Sale.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers
{
    [Authorize]
    [RoutePrefix("api/policy")]
    public class PolicyController : BaseAPIController
    {
        #region Propierties
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;  
        private readonly IEntityBaseRepository<vw_SyncPOL> _vw_SyncPOLRepository; 
        private readonly Sqids.SqidsEncoder _sqids;
        #endregion

        #region Constructor
        public PolicyController(
              IEntityBaseRepository<SyncPOL> SyncPOLRepository, 
              IEntityBaseRepository<vw_SyncPOL> vw_SyncPOLRepository,
              Sqids.SqidsEncoder sqids, 
              IUnitOfWork unitOfWork
          ) : base(unitOfWork)
        {
            _SyncPOLRepository = SyncPOLRepository; 
            _vw_SyncPOLRepository = vw_SyncPOLRepository;
            _sqids = sqids;
        }
        #endregion


        #region Actions

        // POST: api/newsale
        /// <summary>
        /// Crea un nuevo objeto en la BD.
        /// </summary>
        /// <remarks>
        ///Crea una venta en la base de datos del cliente que se le indique
        /// </remarks>
        /// <param name="sale">Objeto a crear en la BD.</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="201">Created. Objeto correctamente creado en la BD.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>

        [ActionName("getpolicy")]
        [HttpGet]
        public HttpResponseMessage policy()
        {
            try
            {
                Dictionary<string, object> Parameters = new Dictionary<string, object>();
                var Lista = _vw_SyncPOLRepository.ExecuteSqlCommandList("SELECT * FROM[dbo].[vw_SyncPOL]", Parameters);

                List<int> ItemsToUpdateStatus = Lista.Select(s => s.ENCIDPOLIZA).ToList();

                string QueryUpdateSql = string.Format("UPDATE Tb_Pol_SyncPOL SET Status =200, Sys_SyncPOLStatusId_FK = 200  WHERE Id IN ({0})", string.Join(", ", ItemsToUpdateStatus));
                Dictionary<string, object> Parameters2 = new Dictionary<string, object>();
                                    
                int ItemsToUpdated = _SyncPOLRepository.ExecuteSqlCommand(QueryUpdateSql, Parameters2);

                return Request.CreateResponse(HttpStatusCode.Created, Lista);
            }
            catch (Exception e)
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

            return Request.CreateResponse(HttpStatusCode.Created, 1);
        }

        [ActionName("setpolicy")]
        [HttpPost]
        public HttpResponseMessage setpolicy(List<ResultPolVM> vm)
        {
            try
            {
                foreach (var pol in vm)
                {
                    int Cat_CompanyId_FK = pol.idempresa;
                    int SyncPOLId = pol.iddocumento; 
                    int Status = pol.estado; 
                    string resultado = pol.mensaje;   
                    DateTime fecha = pol.fecha;
                    SyncPOL record = _SyncPOLRepository.GetSingle(a => a.Id == SyncPOLId );
                    if (record != null)
                    {
                        record.Status = Status;
                        record.SyncPOLResult = resultado;
                        record.Sys_SyncPOLStatusId_FK = Status;
                        record.Modified_Date = fecha;
                        record.Modified_User = 1; 
                    }
                }
                _unitOfWork.Commit();
                
                return Request.CreateResponse(HttpStatusCode.Created, vm);
            }
            catch (Exception e)
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

            return Request.CreateResponse(HttpStatusCode.Created, 1);
        }
        #endregion

    }
}