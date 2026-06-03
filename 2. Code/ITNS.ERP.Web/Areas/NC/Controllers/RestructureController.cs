using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System.Data.Entity;
using System.Threading.Tasks;
using ITNS.ERP.Services.Credit.Services;
using Newtonsoft.Json;
using ITNS.ERP.Services.Credit.ViewModels.Reestructura;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class RestructureController : BaseController
    {
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly ICreditInfoService _CreditInfo;
        private readonly IReestructuraService _ReestructuraService;


        public RestructureController(IUnitOfWork unitOfWork
            ,IEntityBaseRepository<CreCredito> CreCreditoRepository
            ,IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
            , ICreditInfoService CreditInfo
            ,IReestructuraService ReestructuraService

        ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CreditInfo = CreditInfo;
            _ReestructuraService = ReestructuraService;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DatosCredito(string Id)
        {
            if (int.TryParse(Id, out int _Id))
            {
                return Json(_ReestructuraService.DatosSolicitud(_Id));
            }
            return null;
        }

        public ActionResult Detail(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("Index");

            ViewBag.Action = "Detail";
            return View("Detail");

        }

        [HttpPost]
        public ActionResult CambioMonto(string NuevoMonto, string Credito)
        {
            return Json(new { plan_pagos = _ReestructuraService.CalcularCambioMonto(Convert.ToDouble(NuevoMonto), Convert.ToInt32(Credito)) });
        }

        [HttpPost]
        public ActionResult CambioPlazo(string NuevoPlazo, string Credito)
        {
            return Json(new { plan_pagos = _ReestructuraService.CalcularCambioPlazo(Convert.ToInt32(NuevoPlazo), Convert.ToInt32(Credito)) });
        }

        [HttpPost]
        public ActionResult RegistrarSolicitud(string Valor, int CreditoId, int TipoReestructura, string ImagenBase64)
        {
            return Json(new { response = _ReestructuraService.RegistrarSolicitud(Valor, CreditoId, TipoReestructura, ImagenBase64) });
        }

    }


}