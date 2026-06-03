using ITNS.ERP.Data.Extensions.Assets;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.ViewModels.FixedAssets;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.FixedAssets
{
    //[Authorize]
    public class FixedAssetController : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<Assets> _AssetsRepository;
        #endregion
        #region Constructor
        public FixedAssetController(
            IEntityBaseRepository<Assets> AssetsRepository,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _AssetsRepository = AssetsRepository;
        }
        #endregion

        #region Actions

        /// <summary>
        /// Obtiene activos fijos filtrando por deparmtamento
        /// </summary>
        /// <remarks>
        ///Agrega inventario a la base de datos de la compania que se le indique
        /// </remarks>
        /// <param name="DepartmentId">Departamento Id.</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200"></response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>

        [HttpGet]
        public HttpResponseMessage GetFixedAssets(int DepartmentId)
        {
            try
            {
                var AssetsData = _AssetsRepository.FindBy(a => a.Cat_DepartmentId_FK == DepartmentId &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId)

                                                  .Select(a => new FixedAssetsVM()
                                                  {
                                                      Id = a.Id,
                                                      Folio = a.Folio,
                                                      DepartmentId = a.Cat_DepartmentId_FK,
                                                      Department = a.Department.Name,
                                                      Name = a.Name,
                                                      Serie = a.SerieNumber,
                                                      LabelNumber = a.LabelNumber,
                                                      Comments = a.Comment
                                                  }).AsNoTracking()
                                                  .ToList();


                if (AssetsData == null)
                    return Request.CreateErrorResponse(HttpStatusCode.OK,"");

                return Request.CreateResponse(HttpStatusCode.OK, AssetsData);
            }
            catch 
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        [HttpPost]
        [Route("GetAssetDataByListAssets")]
        public HttpResponseMessage GetAssetDataByListAssets(List<string> LstAssets)
        {
            List<FixedAssetsVM> Assets = new List<FixedAssetsVM>();
            try
            {
                if(LstAssets.Count==0)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "LstAssets Required");

                LstAssets = LstAssets.Where(a => !a.Contains(' ') && a.Length >= 14 &&
                                        a.Contains("FEED")

                                  ).Distinct()
                                   .ToList();

                if (LstAssets.Count > 0)
                {
                    var tempcsvData = LstAssets;
                    LstAssets = new List<string>();
                    foreach (string tag in tempcsvData)
                        LstAssets.Add(tag.Substring(0, 14));


                }



                Assets = _AssetsRepository.FindTagsDataByListTags(7,LstAssets).AsNoTracking()
                .Select(a => new FixedAssetsVM() 
                {
                    Id = a.Id,
                    Name = a.Article.Name,
                    LabelNumber = a.LabelNumber,
                    DepartmentId=a.Cat_DepartmentId_FK,
                    Department = a.Department.Name,
                    Location = a.Location.Name,
                    AssetManager = a.UserManager.Name,
                    found = true
                })
                .ToList();

                var TagFounds = Assets.Select(a => a.LabelNumber).ToList();

                var NoFound = LstAssets.Where(a => !TagFounds.Contains(a)).ToList();

                if (NoFound.Count > 0)
                {
                    foreach (var item in NoFound)
                        Assets.Add(new FixedAssetsVM()
                        {
                            Name = Resource.NotFound,
                            LabelNumber = item,
                            found = false
                        });
                }
            }
            catch 
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

            return Request.CreateResponse(HttpStatusCode.OK, Assets);
        }
        #endregion


    }
}
