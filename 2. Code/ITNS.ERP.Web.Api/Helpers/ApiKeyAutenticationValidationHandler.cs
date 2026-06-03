using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Principal;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Filters;
using System.Web.Http.Results;


namespace ITNS.ERP.Web.Api.Helpers
{
    public class ApiKeyAuthenticationAttribute : Attribute, IAuthenticationFilter
    {
        public bool AllowMultiple => false;

        public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
        {
            var request = context.Request;

            
            if (context.ActionContext.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any() ||
                context.ActionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any())
            {
                return;
            }

           
            var apiKeyHeader = request.Headers.FirstOrDefault(h =>
                h.Key.Equals("X-API-Key", StringComparison.OrdinalIgnoreCase));

            // Si no existe el header, no intentamos autenticar por este medio (Bypass para JWT o Basic)
            if (string.IsNullOrEmpty(apiKeyHeader.Key))
            {
                return;
            }

            string apiKey = apiKeyHeader.Value?.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                context.ErrorResult = new System.Web.Http.Results.UnauthorizedResult(new System.Net.Http.Headers.AuthenticationHeaderValue[0], request);
                return;
            }

            try
            {
              
                var helper = new ApiKeyAuthencationHelper();
                var loginResult = await helper.LoginAsync(apiKey);

                if (loginResult == null || loginResult.Id == 0 || loginResult.CompanyId == 0)
                {
                    context.ErrorResult = new ResponseMessageResult(request.CreateResponse(HttpStatusCode.Forbidden));
                    return;
                }

                var identity = new ClaimsIdentity("ApiKey");
                identity.AddClaim(new Claim("UserId", loginResult.Id.ToString()));
                identity.AddClaim(new Claim("UserWarehouseId", loginResult.WHS_WarehouseId_FK.ToString()));
                identity.AddClaim(new Claim("CompanyId", loginResult.CompanyId.ToString()));

                var principal = new GenericPrincipal(identity, null);

              
                context.Principal = principal;

               
                Thread.CurrentPrincipal = principal;
                if (HttpContext.Current != null)
                {
                    HttpContext.Current.User = principal;
                }
            }
            catch (Exception)
            {
                context.ErrorResult = new InternalServerErrorResult(request);
            }
        }

        public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
        {
            return Task.FromResult(0);
        }
    }
}
