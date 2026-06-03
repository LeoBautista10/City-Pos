using ITNS.ERP.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.HeyBank
{
    [RoutePrefix("api/HeyBank/daas")]

    public class DAASController : BaseAPIController
    {
        // GET: DAAS
        public DAASController(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        [HttpPost]
        [Route("callback-api/v1.0/notifications")]
        public async Task<HttpResponseMessage> Notifications()
        {
            string requestBody = await Request.Content.ReadAsStringAsync();
            var headers = Request.Headers;

            var logBuilder = new StringBuilder();
            logBuilder.AppendLine("==== DAAS Notifications ====");
            logBuilder.AppendLine();

            logBuilder.AppendLine("Headers:");
            foreach (var header in headers)
            {
                logBuilder.AppendLine($"{header.Key}: {string.Join(", ", header.Value)}");
            }

            logBuilder.AppendLine();
            logBuilder.AppendLine("Request:");
            logBuilder.AppendLine(requestBody);

            var responseContent = new
            {
                message = "OK",
            };

            string responseBody = System.Text.Json.JsonSerializer.Serialize(responseContent);

            logBuilder.AppendLine();
            logBuilder.AppendLine("Response:");
            logBuilder.AppendLine(responseBody);
            logBuilder.AppendLine("=========================");

            Services._Utils._Utilities.AddLog2(logBuilder.ToString());

            return Request.CreateResponse(HttpStatusCode.OK, responseContent);
        }
        [HttpPost]
        [Route("callback-api/v1.0/authorization")]
        public async Task<HttpResponseMessage> Authorization()
        {
            string requestBody = await Request.Content.ReadAsStringAsync();
            var headers = Request.Headers;

            var logBuilder = new StringBuilder();
            logBuilder.AppendLine("==== DAAS Authorization ====");
            logBuilder.AppendLine();

            logBuilder.AppendLine("Headers:");
            foreach (var header in headers)
            {
                logBuilder.AppendLine($"{header.Key}: {string.Join(", ", header.Value)}");
            }

            logBuilder.AppendLine();
            logBuilder.AppendLine("Request:");
            logBuilder.AppendLine(requestBody);

            var responseContent = new
            {
                message = "OK",
            };

            string responseBody = System.Text.Json.JsonSerializer.Serialize(responseContent);

            logBuilder.AppendLine();
            logBuilder.AppendLine("Response:");
            logBuilder.AppendLine(responseBody);
            logBuilder.AppendLine("=========================");

            Services._Utils._Utilities.AddLog2(logBuilder.ToString());

            return Request.CreateResponse(HttpStatusCode.OK, responseContent);
        }
    }
}