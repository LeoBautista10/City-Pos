using Hangfire;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ITNS.ERP.Web.Startup))]
namespace ITNS.ERP.Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            Bootstrapper.Run(app);
            ConfigureAuth(app);
            ConfigureHanfire(app);
            app.MapSignalR();           
        }
    }
}