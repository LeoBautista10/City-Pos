using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Services.Credit.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class PreAuthController : BaseController
    {

        private readonly ICreditoService _CreditoService;
        public PreAuthController(
            IUnitOfWork unitOfWork
            , ICreditoService CreditoService
            ) : base (unitOfWork) 
        {
            _CreditoService = CreditoService;
        }

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult BuscarCliente(string CURP = "", int? ClienteId = null)
        {
            return Json(_CreditoService.DatosUltimoCredito(CURP, ClienteId));
        }

    }
}