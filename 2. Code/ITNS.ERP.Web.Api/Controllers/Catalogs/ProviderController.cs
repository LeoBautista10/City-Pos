using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Catalogs
{
    //[Authorize]
    [RoutePrefix("api/provider")]
    public class ProviderController : BaseAPIController
    {
        #region Propierties
        
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        
        private readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public ProviderController(
              
             IEntityBaseRepository<Provider> ProviderRepository
           
        , IComboBox IComboBox
        , IUnitOfWork unitOfWork
  ) : base(unitOfWork)
        {
           
            _IComboBox = IComboBox;
            
            _ProviderRepository = ProviderRepository;
            
        }
        #endregion

        #region Actions

        [ActionName("providers")]
        [HttpGet]
        public HttpResponseMessage GetProviders()
        {
            try
            {
                //var Provider = _ProviderRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

               // var DataJson = JsonConvert.SerializeObject(Provider.Select(a => new { a.Id, a.Name, a.Code }),Formatting.Indented);
           

                

                var DataJson = JsonConvert.SerializeObject(_IComboBox.GetProvider(CurrentCompanyId, true), Formatting.Indented);
                return Request.CreateResponse(HttpStatusCode.OK, DataJson);
                
            }
            catch
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }
        #endregion
    }
}
