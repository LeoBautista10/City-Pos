using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Services.Credit.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/CreditReactivation")]
    public class CreditReactivationController : BaseAPIController
    {
        #region Properties
        private readonly ICreditReactivationService _CreditReactivationService;
        #endregion

        #region Constructors
        public CreditReactivationController(ICreditReactivationService CreditReactivationService
                                          , IUnitOfWork unitOfWork):base(unitOfWork)
        {
            _CreditReactivationService = CreditReactivationService;
        }
        #endregion

        #region Actions

        /// <summary>
        /// Reactiva credito en terminado fraude, restructura las amortizaciones activas del credito, libera buro interno de celular y persona
        /// </summary>
        /// <param name="creditId"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("ReactivateCredit")]
        public async Task<HttpResponseMessage> ReactivateCredit(int creditId)
        {
            try
            {
                var response = _CreditReactivationService.CreditReactivation(creditId);
                if (!response.Success)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, response);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, $"{ex.Message}");
            }
        }

        #endregion
    }
}
