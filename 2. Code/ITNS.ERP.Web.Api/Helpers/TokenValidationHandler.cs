using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Web.Http;
using System.Web.Http.Results; 
using System.Web.Http.Filters;

namespace ITNS.ERP.Web.Api.Helpers
{
    public class JwtAuthenticationAttribute : Attribute, IAuthenticationFilter
    {
        public bool AllowMultiple => false;

        public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
        {
            var request = context.Request;

            // 1. SI TIENE [AllowAnonymous], IGNORAR VALIDACIÓN
            if (context.ActionContext.ActionDescriptor.GetCustomAttributes<System.Web.Http.AllowAnonymousAttribute>().Any() ||
                context.ActionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<System.Web.Http.AllowAnonymousAttribute>().Any())
            {
                return;
            }

            // 2. BYPASS: API Key (Si tu lógica de API Key sigue en un Handler, esto lo ignora)
            if (request.Headers.Contains("X-API-Key") || request.Headers.Contains("x-api-key"))
                return;

            // 3. INTENTAR OBTENER TOKEN
            if (!TryRetrieveToken(request, out string token))
            {
                context.ErrorResult = new UnauthorizedResult(request);
                return;
            }

            try
            {
                // 4. VALIDAR ESQUEMA BASIC (Si aplica)
                if (request.Headers.Authorization?.Scheme?.ToLower() == "basic")
                    return;

                // 5. CONFIGURACIÓN JWT
                var claveSecreta = ConfigurationManager.AppSettings["JWT_SECRET_KEY"];
                var securityKey = new SymmetricSecurityKey(Encoding.Default.GetBytes(claveSecreta));
                var tokenHandler = new JwtSecurityTokenHandler();

                TokenValidationParameters validationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer=true,
                    ValidateAudience=true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidAudience = ConfigurationManager.AppSettings["JWT_AUDIENCE_TOKEN"],
                    ValidIssuer = ConfigurationManager.AppSettings["JWT_ISSUER_TOKEN"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ConfigurationManager.AppSettings["JWT_SECRET_KEY"])),

                    //IssuerSigningKey = securityKey
                };

                // 6. VALIDAR Y ASIGNAR PRINCIPAL
                SecurityToken securityToken;
                var principal = tokenHandler.ValidateToken(token, validationParameters, out securityToken);

                // Establecer identidad en el contexto de Web API
                context.Principal = principal;
            }
            catch (SecurityTokenValidationException)
            {
                context.ErrorResult = new UnauthorizedResult(request);
            }
            catch (Exception e)
            {
                context.ErrorResult = new InternalServerErrorResult(request);
            }
        }

        public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
        {
            return Task.FromResult(0);
        }

        private static bool TryRetrieveToken(HttpRequestMessage request, out string token)
        {
            token = null;
            var authHeader = request.Headers.Authorization;
            if (authHeader == null || string.IsNullOrWhiteSpace(authHeader.Parameter))
                return false;

            token = authHeader.Parameter;
            return true;
        }
    }

    // Helpers para respuestas rápidas
    public class UnauthorizedResult : IHttpActionResult
    {
        private readonly HttpRequestMessage _request;
        public UnauthorizedResult(HttpRequestMessage request) => _request = request;
        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken ct) =>
            Task.FromResult(_request.CreateResponse(HttpStatusCode.Unauthorized));
    }

    public class InternalServerErrorResult : IHttpActionResult
    {
        private readonly HttpRequestMessage _request;
        public InternalServerErrorResult(HttpRequestMessage request) => _request = request;
        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken ct) =>
            Task.FromResult(_request.CreateResponse(HttpStatusCode.InternalServerError));
    }
}
