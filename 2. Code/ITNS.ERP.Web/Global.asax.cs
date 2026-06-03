
using ITNS.ERP.Web.App_Start;
using System; 
using System.Globalization; 
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace ITNS.ERP.Web
{
    public class MvcApplication : System.Web.HttpApplication
    { 
    
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            //Bootstrapper.Run(); 


        }

        protected void Application_BeginRequest(Object sender, EventArgs e)
        {
            CultureInfo newCulture = (CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
            newCulture.DateTimeFormat.ShortDatePattern = "yyyy-MM-dd";
            newCulture.DateTimeFormat.DateSeparator = "-";
            Thread.CurrentThread.CurrentCulture = newCulture;

            HttpCookie CookieLanguage = HttpContext.Current.Request.Cookies["Language"];
            if (CookieLanguage != null && CookieLanguage.Value != null)
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(CookieLanguage.Value);
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(CookieLanguage.Value);
            }
            else
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-mx");
                System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("es-mx");
            }
        }

        protected void Application_EndRequest(Object sender, EventArgs e)
        {
            if (Context.Items["AjaxPermissionDenied"] is bool)
            {
                Context.Response.StatusCode = 401;
                Context.Response.End();
            }
        }

        void Application_Error(object sender, EventArgs e)
        {
            // Code that runs when an unhandled error occurs  
            //Server.GetLastError().Message gets detailed error message and we can also  
            //short the error by using Server.ClearError() function to get only  
            //Error message not detailed error mesage  
            Response.Write(Server.GetLastError().Message);
            Exception ex = Server.GetLastError();
            if (ex is HttpAntiForgeryException)
            {
                Response.Clear();
                Server.ClearError(); 
                Response.Redirect("/Error/AntiForgeryError", true);
            }

            
        }
    }
}
 