using ITNS.ERP.Web.Identity;
using Microsoft.Ajax.Utilities;
using System;
using System.Configuration;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Controllers
{
    public class ErrorController : Controller
    {
        // GET: Error
        public ActionResult Index()
        {
            ViewBag.DefaultHeaderBackGroundColor = "#757574";
            ViewBag.DefaultOptionsBackGroundColor = "#012a73";
            ViewBag.DefaultBodyBackGroundColor = "#ecf0f5";

            return View("Error");
        }
        public ActionResult UnauthorizedAccess()
        {
            ViewBag.DefaultHeaderBackGroundColor = "#757574";
            ViewBag.DefaultOptionsBackGroundColor = "#012a73";
            ViewBag.DefaultBodyBackGroundColor = "#ecf0f5";

            return View("UnauthorizedAccess");
        }
        public ActionResult FileNotFound()
        {
            ViewBag.DefaultHeaderBackGroundColor = "#757574";
            ViewBag.DefaultOptionsBackGroundColor = "#012a73";
            ViewBag.DefaultBodyBackGroundColor = "#ecf0f5";

            return View("FileNotFound");
        }
        public ActionResult Working()
        {
            ViewBag.DefaultHeaderBackGroundColor = "#757574";
            ViewBag.DefaultOptionsBackGroundColor = "#012a73";
            ViewBag.DefaultBodyBackGroundColor = "#ecf0f5";

            return View("Working");
        }
        public ActionResult ServerConection()
        {
            ViewBag.DefaultHeaderBackGroundColor = "#757574";
            ViewBag.DefaultOptionsBackGroundColor = "#012a73";
            ViewBag.DefaultBodyBackGroundColor = "#ecf0f5";



            string FullUserName = "", Email="";


            try
            {

           

                 FullUserName = HttpContext.User.Identity.GetFullName();
                int Id =int.Parse( HttpContext.User.Identity.GetUserId().ToString());
                Data.ERPContext eRP = new Data.ERPContext();
                 Email = eRP.User.Where(a => a.Id == Id).FirstOrDefault().Email;

            }
            catch (System.Exception e)
            {

                throw;
            }
            

            ViewBag.FullUserName = FullUserName;
            string SupportURL = ConfigurationManager.AppSettings["SupportURL"];
            
                

            ViewBag.SuppotURL = SupportURL + "&UserName=" + FullUserName + "&UserEmail=" + Email;

            return View("ServerConection");
        }

        public ActionResult AntiForgeryError()
        {
            ViewBag.DefaultHeaderBackGroundColor = "#757574";
            ViewBag.DefaultOptionsBackGroundColor = "#012a73";
            ViewBag.DefaultBodyBackGroundColor = "#ecf0f5";

            return View("AntiForgeryError");
        }

        public ActionResult ErrorGotoLogin()
        {

            ViewBag.DefaultHeaderBackGroundColor = "#757574";
            ViewBag.DefaultOptionsBackGroundColor = "#012a73";
            ViewBag.DefaultBodyBackGroundColor = "#ecf0f5";

            return View("ErrorGotoLogin");

        }

    }
}