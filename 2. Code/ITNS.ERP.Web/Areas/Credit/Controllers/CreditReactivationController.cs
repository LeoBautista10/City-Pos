using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.ViewModels.Credit.CreditReactivation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static ITNS.ERP.Services.Credit.Services.ConvenioComisionesService;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class CreditReactivationController : BaseController
    {
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly ICreditReactivationService _CreditReactivationService;

        public CreditReactivationController(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository

            , ICreditReactivationService CreditReactivationService

            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;

            _CreditReactivationService = CreditReactivationService;
        }
        // GET: Credit/CreditReactivation
        public ActionResult Index()
        {
            ViewBag.CreditoId = 0;
            ViewBag.Reactivate = false;
            return View(new CreditReactivationVM());
        }
        [HttpPost]
        public ActionResult Index(int? CreditoId)
        {
            ViewBag.CreditoId = CreditoId??0;

            if (CreditoId ==null)
            {
                TempData["ErrorMessage"] = $"{Resource.Credit} {Resource.CannotBeEmpty}";
                return View(new CreditReactivationVM());
            }
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Estatus == EstatusCredito.TerminadoFraude);

            if (Credito == null)
            {
                TempData["ErrorMessage"] = $"{Resource.TheCreditDoesNotMeetThePoliciesToBeReactivated}";
                return View(new CreditReactivationVM());

            }
            ViewBag.CreditoId = CreditoId;
            ViewBag.Reactivate = true;

            return View(new CreditReactivationVM(Credito, DataDeviceByCredit(CreditoId.Value)));
        }

        public ActionResult Reactivate(int Id)
        {
            JsonResultVM result = new JsonResultVM();
            ViewBag.CreditoId = Id;

            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == Id && x.Estatus == EstatusCredito.TerminadoFraude);
            if (Credito == null)
            {
                result.Estatus = false;
                result.Error = $"{Resource.TheCreditDoesNotMeetThePoliciesToBeReactivated}";
                return Json(result);
            }
            var Reactivate = _CreditReactivationService.CreditReactivation(Id);
            if (!Reactivate.Success)
            {
                result.Estatus = false;
                result.Error = $"{Resource.Error} {Resource.CreditReactivation}: {Reactivate.Message}";
                return Json(result);
            }
            ViewBag.Reactivate = true;

            result.Estatus = true;
            result.Error = "";

            return Json(result);
        }

        private DataDeviceVM DataDeviceByCredit(int Credit_Id)
        {
            string Marca = null;
            string Modelo = null;
            string IMEI = null;
            try
            {
                var device = _CreDispositivoRepository.FindBy(a => a.CreditoId_FK == Credit_Id && a.Estatus != EstatusDispositivo.Inactivo)
                    .OrderByDescending(a => a.Created_Date)
                    .FirstOrDefault();

                Marca = device.CelMarca;
                Modelo = device.CelModelo;
                if (device != null)
                {
                    IMEI = device.IMEI1.Trim();
                    if (IMEI.Contains(','))
                    {
                        IMEI = IMEI.Split(',')[0].Trim();
                    }
                }

            }
            catch (Exception ex) { return null; }
            return new DataDeviceVM { Marca = Marca, Modelo = Modelo, IMEI = IMEI };
        }

    }
}