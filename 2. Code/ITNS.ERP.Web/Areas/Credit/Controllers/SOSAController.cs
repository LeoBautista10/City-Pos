using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.ViewModels.Credit;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;


namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SOSAController : BaseController
    {

        private readonly ICreditInvoiceService _CreditInvoiceService;


        public SOSAController(IUnitOfWork unitOfWork
            , ICreditInvoiceService CreditInvoiceService
            ) : base(unitOfWork)
        {
            _CreditInvoiceService = CreditInvoiceService;

        }

        public ActionResult Index()
        {
            return View();
        }

        public new ActionResult Request()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Transactions(string fi, string ff)
        {
            try
            {
                DateTime FechaInicial = Convert.ToDateTime(fi);
                DateTime FechaFinal = Convert.ToDateTime(ff);
                var result = _CreditInvoiceService.GenerarTransaccionVentaCT(FechaInicial, FechaFinal, CurrentUserId);
                ViewBag.Error = result.Message;
                ViewBag.FechaInicial = FechaInicial.ToString("dd/MM/yyyy");
                ViewBag.FechaFinal = FechaFinal.ToString("dd/MM/yyyy");
            }
            catch (Exception ex) { ViewBag.Error = ex.Message; }
            return View();
        }


        public ActionResult CreatePaymentInvoice()
        {
            DateTime dt = DateTime.Now;
            ViewBag.FechaInicial = dt.ToString("dd/MM/yyyy");
            ViewBag.FechaFinal = dt.ToString("dd/MM/yyyy");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePaymentInvoice(string fi, string ff, string UsarFechaPagoOriginal = "True")
        {
            try
            {
                DateTime FechaInicial = Convert.ToDateTime(fi);
                DateTime FechaFinal = Convert.ToDateTime(ff);
                FechaFinal = FechaFinal.AddHours(23).AddMinutes(59).AddSeconds(59);
                var result = _CreditInvoiceService.GenerarTransaccionPagoCT(FechaInicial, FechaFinal, CurrentUserId, UsarFechaPagoOriginal == "True");
                if (result.Success)
                {
                    ViewBag.Message = result.Message;
                }
                else
                {
                    ViewBag.Error = result.Message;
                }
                ViewBag.FechaInicial = FechaInicial.ToString("dd/MM/yyyy");
                ViewBag.FechaFinal = FechaFinal.ToString("dd/MM/yyyy");
            }
            catch (Exception ex) { ViewBag.Error = ex.Message; }
            ViewBag.ExitUrl = "/Credit/SOSA/CreatePaymentInvoice";
            return View("Result");
        }


        public ActionResult CreateSaleInvoice()
        {
            DateTime dt = DateTime.Now;
            ViewBag.FechaInicial = dt.ToString("dd/MM/yyyy");
            ViewBag.FechaFinal = dt.ToString("dd/MM/yyyy");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSaleInvoice(string fi, string ff, string UsarFechaActivacion = "True")
        {
            try
            {
                DateTime FechaInicial = Convert.ToDateTime(fi);
                DateTime FechaFinal = Convert.ToDateTime(ff);
                FechaFinal = FechaFinal.AddHours(23).AddMinutes(59).AddSeconds(59);
                var result = _CreditInvoiceService.GenerarTransaccionVentaCT(FechaInicial, FechaFinal, CurrentUserId, UsarFechaActivacion == "True");
                if (result.Success)
                {
                    ViewBag.Message = result.Message;
                } else
                {
                    ViewBag.Error = result.Message;
                }
                ViewBag.FechaInicial = FechaInicial.ToString("dd/MM/yyyy");
                ViewBag.FechaFinal = FechaFinal.ToString("dd/MM/yyyy");
            }
            catch (Exception ex) { ViewBag.Error = ex.Message; }
            ViewBag.ExitUrl = "/Credit/SOSA/CreateSaleInvoice";
            return View("Result");
        }




        public ActionResult Invoices()
        {
            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.AreaName = "Credit";
            ViewBag.ActionName = "Invoices";
            ViewBag.ControllerName = "SOSA";

            return View(_CreditInvoiceService.GetInvoices(DateStart, DateEnd, CreCompanyInvoice.CreditoTotal));

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Invoices(DateTime? DateStart, DateTime? DateEnd)
        {
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(_CreditInvoiceService.GetInvoices(DateStart.Value, DateEnd.Value, CreCompanyInvoice.CreditoTotal));

        }


        public ActionResult GetPaymentComplement(string UUID)
        {
            var PaymentComplement = _CreditInvoiceService.GetPaymentComplement(UUID);
            if (PaymentComplement != null && PaymentComplement.Count() >= 1)
            {
                var Total = PaymentComplement.Sum(x => x.Total).ToString("C");
                ViewBag.TitleOverrun = Resource.PaymentComplements + " / Crédito " + PaymentComplement.FirstOrDefault().CreditoId + " / " + Resource.TotalAmount + ": " + Total;
            }
            ViewBag.Layout = "_Citycell";
            return View(PaymentComplement);
        }

    }




}