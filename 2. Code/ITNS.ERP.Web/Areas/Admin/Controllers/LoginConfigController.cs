using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class LoginConfigController : BaseController
    {
        #region Constructor
        public LoginConfigController(
            IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
        }
        #endregion

        public ActionResult Index()
        {

            ViewBag.ActionMenuUrl = "/Admin/LoginConfig/Index";
            ViewBag.ActionMenuOperation = "Detail";

            string defaultLogo = "/Content/img/logo.png";
            string defaultBackImage = "";


            DirectoryInfo di = new DirectoryInfo(CurrentPathFiles + "Admin/LoginConfig/Logo/");
            string Logo = "";
            if (di.Exists)
                Logo = di.GetFiles().Select(fi => fi.Name).FirstOrDefault(name => name != "Thumbs.db");


            di = new DirectoryInfo(CurrentPathFiles + "Admin/LoginConfig/Back");
            string Back = "";
            if (di.Exists)
                Back = di.GetFiles().Select(fi => fi.Name).FirstOrDefault(name => name != "Thumbs.db");


            if (Logo == "" || Logo == null)
                ViewBag.logo = defaultLogo;
            else
                ViewBag.logo = Utilities.ConvertImageToBase64( CurrentPathFiles + "Admin/LoginConfig/Logo/" + Logo);

            if (Back == "" || Back == null)
                ViewBag.back = defaultBackImage;
            else
                ViewBag.back = Utilities.ConvertImageToBase64(CurrentPathFiles + "Admin/LoginConfig/Back/" + Back);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadFile(HttpPostedFileBase[] files)
        {
            Directory.CreateDirectory(CurrentPathFiles + "Admin/LoginConfig/Logo");
            Directory.CreateDirectory(CurrentPathFiles + "Admin/LoginConfig/Back");


            if (ModelState.IsValid)
            {
                string Destiny = "";
                if (files != null)
                {

                    Destiny = "Logo";
                    HttpPostedFileBase File = Request.Files[Destiny];
                    if (File != null)
                    {
                        var InputFileName = Path.GetFileName(File.FileName);
                        if (InputFileName.Length > 0)
                        {
                            var ServerSavePath = Path.Combine(CurrentPathFiles + "Admin/LoginConfig/" + Destiny + "/" + InputFileName);
                            DirectoryInfo di = new DirectoryInfo(CurrentPathFiles + "Admin/LoginConfig/" + Destiny + "/");
                            foreach (FileInfo f in di.GetFiles())
                            {
                                f.Delete();
                            }
                            File.SaveAs(ServerSavePath);
                        }
                    }

                    Destiny = "Back";
                    File = Request.Files[Destiny];
                    if (File != null)
                    {
                        var InputFileName = Path.GetFileName(File.FileName);
                        if (InputFileName.Length > 0)
                        {
                            var ServerSavePath = Path.Combine(CurrentPathFiles + "Admin/LoginConfig/" + Destiny + "/" + InputFileName);
                            DirectoryInfo di = new DirectoryInfo(CurrentPathFiles + "Admin/LoginConfig/" + Destiny + "/");
                            foreach (FileInfo f in di.GetFiles())
                            {
                                f.Delete();
                            }
                            File.SaveAs(ServerSavePath);
                        }
                    }
                }

            }
            return RedirectToAction("Index", "LoginConfig", new { area = "Admin" });
            //return new EmptyResult();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetImages(string defaultValues)
        {
            Directory.CreateDirectory(CurrentPathFiles + "Admin/LoginConfig/Logo");
            Directory.CreateDirectory(CurrentPathFiles + "Admin/LoginConfig/Back");

            if (ModelState.IsValid)
            {
                if (defaultValues != null && defaultValues == "reset")
                {
                    DirectoryInfo di = new DirectoryInfo(CurrentPathFiles + "Admin/LoginConfig/Logo/");
                    foreach (FileInfo f in di.GetFiles())
                    {
                        f.Delete();
                    }
                    di = new DirectoryInfo(CurrentPathFiles + "Admin/LoginConfig/Back/");
                    foreach (FileInfo f in di.GetFiles())
                    {
                        f.Delete();
                    }
                }
            }
            return RedirectToAction("Index", "LoginConfig", new { area = "Admin" });
        }
    }
}