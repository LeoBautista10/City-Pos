using System;
using System.Threading.Tasks;
using Microsoft.Owin;
using Owin;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security.OAuth;
using ITNS.ERP.Web.Api.Models;
using System.Collections.Generic;
using System.Security.Claims;
using FluentValidation.WebApi;
using System.Web.Http;
using ITNS.ERP.Web.Api.Helpers;


[assembly: OwinStartup(typeof(ITNS.ERP.Web.Api.Startup))]
namespace ITNS.ERP.Web.Api
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            
            ConfigureOAuth(app);
        }

        private void ConfigureOAuth(IAppBuilder app)
        {

       
            app.UseOAuthBearerAuthentication(new OAuthBearerAuthenticationOptions());

            //Only config fluentValidation
            var config = new HttpConfiguration();
            FluentValidationModelValidatorProvider.Configure(config);

            //App_Start.Bootstrapper.Run();

            App_Start.SwaggerConfig.Register();
            ////
        }

      

    }
}
