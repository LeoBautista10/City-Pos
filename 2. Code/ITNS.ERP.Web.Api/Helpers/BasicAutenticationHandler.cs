using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Filters;
using System.Web.Http.Results;

namespace ITNS.ERP.Web.Api.Helpers
{
    public class BasicAuthenticationAttribute : Attribute, IAuthenticationFilter
    {
        public bool AllowMultiple => false;

        public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
        {
            var request = context.Request;

            // 1. SI TIENE [AllowAnonymous], IGNORAR VALIDACIÓN
            if (context.ActionContext.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any() ||
                context.ActionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any())
            {
                return;
            }

            // 2. BYPASS: API Key o JWT (Si existen, este filtro no interviene)
            if (request.Headers.Contains("X-API-Key") || request.Headers.Contains("x-api-key") ||
                (request.Headers.Authorization != null && request.Headers.Authorization.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }

            // 3. VALIDAR PRESENCIA DE HEADER AUTHORIZATION
            var authHeader = request.Headers.Authorization;
            if (authHeader == null || !authHeader.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase))
            {
                // No devolvemos error aquí para permitir que otros filtros intenten autenticar
                return;
            }

            try
            {
                // 4. DECODIFICAR CREDENCIALES
                if (string.IsNullOrWhiteSpace(authHeader.Parameter))
                {
                    context.ErrorResult = new UnauthorizedResult(request);
                    //context.ErrorResult = new System.Web.Http.Results.UnauthorizedResult(new System.Net.Http.Headers.AuthenticationHeaderValue("Basic"), request);
                    return;
                }

                string credentials = Encoding.UTF8.GetString(Convert.FromBase64String(authHeader.Parameter));
                string[] parts = credentials.Split(':');

                if (parts.Length != 2)
                {
                    context.ErrorResult = new UnauthorizedResult(request);
                    
                    return;
                }

                string username = parts[0];
                string password = parts[1];

                // 5. VALIDACIÓN CON EL HELPER
                BasicAuthenticationHelper helper = new BasicAuthenticationHelper();
                var loginResult = await helper.LoginAsync(username, password);

                if (loginResult == null || loginResult.Id == 0)
                {
                    context.ErrorResult = new UnauthorizedResult(request);
                    //context.ErrorResult = new System.Web.Http.Results.UnauthorizedResult(new System.Net.Http.Headers.AuthenticationHeaderValue("Basic"), request);
                    return;
                }

                // 6. CONFIGURAR IDENTIDAD
                var identity = new ClaimsIdentity("Basic");
                identity.AddClaim(new Claim("UserId", loginResult.Id.ToString()));
                identity.AddClaim(new Claim("CompanyId", loginResult.CompanyId.ToString()));

                var principal = new GenericPrincipal(identity, null);

                // Establecer en el contexto de Web API
                context.Principal = principal;

                // Compatibilidad legacy
                Thread.CurrentPrincipal = principal;
                if (HttpContext.Current != null) HttpContext.Current.User = principal;
            }
            catch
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
