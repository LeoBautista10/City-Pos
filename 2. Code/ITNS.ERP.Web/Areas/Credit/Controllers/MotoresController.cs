using ITNS.ERP.Web.Helpers.Credit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class MotoresController : Controller
    { 
        [HttpGet]
        public FileResult GetPDFEstadocuenta(int ID)
        {
            CreEstadoCuentaVM result = new CreEstadoCuentaVM();
            try
            {
                result = Helpers.Credit.CreditHelpers.EstadosCuenta(ID, true, this, "PDFEstadoCuenta"); 
                ViewBag.CompanyLogo = result.logoPath;  

                string PersonalProofFolder = result.FilePath;
                Directory.CreateDirectory(Server.MapPath(PersonalProofFolder + "EstadoDeCuenta/"));  

                string FilePath = PersonalProofFolder +"/EstadoDeCuenta/" + result.numCredito + ".pdf";
                string fullPath = Server.MapPath(FilePath); 
                CopyStream(result.PDFResult.GetPdfStream(), fullPath); 

                string FilePathFull = PersonalProofFolder + "/EstadoDeCuenta/FULL_" + result.numCredito + ".pdf";
                string fullPathFull = Server.MapPath(FilePathFull);

                CopyStream(result.PDFResultFull.GetPdfStream(), fullPathFull);

                Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                Response.Headers["Pragma"] = "no-cache";
                Response.Headers["Expires"] = "0";

            }
            catch (Exception e)
            { }

            return File(result.PDFResult.GetPdfStream(), System.Net.Mime.MediaTypeNames.Application.Octet, result.numCredito+".pdf");
        }

        [HttpGet]
        public FileResult GetReciboPagoConekta(int ID)
        {
            CreReciboPagoConektaVM result = new CreReciboPagoConektaVM();
            try
            {
                result = Helpers.Credit.CreditHelpers.ReciboPagoConekta(ID, true, this, "ReciboPagoConekta");
                ViewBag.CodigoBarras = result.CodigoBarrasBase64;
                string PersonalProofFolder = result.FilePath;
                Directory.CreateDirectory(Server.MapPath(PersonalProofFolder + "ReciboPagoConekta/"));

                string FilePath = PersonalProofFolder + "/ReciboPagoConekta/" + result.NumCredito + ".pdf";
                string fullPath = Server.MapPath(FilePath);

                CopyStream(result.PDFResult.GetPdfStream(), fullPath);

                Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                Response.Headers["Pragma"] = "no-cache";
                Response.Headers["Expires"] = "0";
            }
            catch (Exception ex)
            {
            }

            return File(result.PDFResult.GetPdfStream(), System.Net.Mime.MediaTypeNames.Application.Octet, ID + ".pdf");
        }
        public ActionResult GetPDFEstadocuentaView(int ID)
        {
            CreEstadoCuentaVM result = new CreEstadoCuentaVM();
            try
            {
                result = Helpers.Credit.CreditHelpers.EstadosCuenta(ID, true, this, "PDFEstadoCuenta");
                ViewBag.CompanyLogo = result.logoPath;
            }
            catch (Exception e)
            { }

            return result.PDFResult.GetPdf();
        }

        public ActionResult GetPDFEstadocuentaViewFull(int ID)
        {
            CreEstadoCuentaVM result = new CreEstadoCuentaVM();
            try
            {
                result = Helpers.Credit.CreditHelpers.EstadosCuenta(ID, true, this, "PDFEstadoCuenta");
                ViewBag.CompanyLogo = result.logoPath;
            }
            catch (Exception e)
            { }

            return result.PDFResultFull.GetPdf();
        }

        public void CopyStream(Stream stream, string destPath)
        {
            using (var fileStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
            {
                stream.CopyTo(fileStream);
            }
        }
       
    }
}