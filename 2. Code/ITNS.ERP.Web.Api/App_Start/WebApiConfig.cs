using FluentValidation.WebApi;
using ITNS.ERP.Web.Api.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Cors;

namespace ITNS.ERP.Web.Api
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {

            var cors = new EnableCorsAttribute("*", "*", "*");
            config.EnableCors(cors);

            // ELIMINAMOS EL FORMATEADOR DE RESPUESTAS XML
            config.Formatters.XmlFormatter.SupportedMediaTypes.Clear();
            // HABILITAMOS EL FORMATEADOR DE RESPUESTAS JSON
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/json"));

            // AÑADE EL HANDLER DE VALIDACIÓN DE TOKENS
            //config.MessageHandlers.Add(new ApiKeyAutenticationValidationHandler());
            // config.MessageHandlers.Add(new TokenValidationHandler());
            config.Filters.Add(new ApiKeyAuthenticationAttribute());
            config.Filters.Add(new JwtAuthenticationAttribute());
            config.Filters.Add(new BasicAuthenticationAttribute());
            //config.MessageHandlers.Add(new BasicAutenticationHandler());
       

            // Rutas de API web
            config.MapHttpAttributeRoutes();


            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );


          

            //FluentApi 
            FluentValidationModelValidatorProvider.Configure(config);
        }
    }
}
