using ITNS.ERP.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/HeyBank")]
    public class HeyBankController : BaseAPIController
    {
        public HeyBankController(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        [HttpPost]
        [Route("callback-api/v1.0/notifications")]
        public HttpResponseMessage PruebasR()
        {
            return Request.CreateResponse(HttpStatusCode.OK);
        }

    }
}
