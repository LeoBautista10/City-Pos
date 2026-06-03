using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.ViewModels.NC.CKPaymentCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{
    public class CKPaymentCardController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IConektaTarjetaService _ConektaTarjetaService;

        #endregion

        #region Constructor
        public CKPaymentCardController(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IConektaTarjetaService ConektaTarjetaService
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _ConektaTarjetaService = ConektaTarjetaService;
        }
        #endregion
        // GET: NC/CKPaymentCard
        public ActionResult Index()
        {
            ViewBag.Disabled = false;
            return View();
        }
        [HttpPost]
        public ActionResult Index(int? CreditoId, string CURP, string Telefono,string Redirect)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Redirect))
                    return RedirectToAction("Index");

                if (!CreditoId.HasValue && string.IsNullOrEmpty(CURP) && string.IsNullOrEmpty(Telefono))
                {
                    ViewBag.Error = $"{Resource.YouMustProvideAtLeastOneOfTheFollowingData}: " +
                        $"{Resource.CreditNumber}, {Resource.CURP}, {Resource.Phone}";
                    return View();
                }

                var Credito = _CreCreditoRepository
                    .GetSingle(x => x.Activo
                        && (x.Estatus == EstatusCredito.ActivoEnTiempo
                            || x.Estatus == EstatusCredito.ActivoRetraso)
                        && (!CreditoId.HasValue || x.Id == CreditoId)
                        && (string.IsNullOrEmpty(CURP) || x.Cliente.CURP == CURP)
                        && (string.IsNullOrEmpty(Telefono) || x.Cliente.Telefono == Telefono));

                if (Credito == null){ViewBag.Error = Resource.CreditNotFoundPolicy; return View();}

                var Amortizacion = Credito.Amortizaciones.FirstOrDefault(x => x.Activo);

                var CheckOutId = _ConektaTarjetaService.CreateOrderPayment(Credito.Id
                    , Amortizacion.SaldoPendienteCapital + Amortizacion.SaldoPendienteIntereses, 1);
                if (!CheckOutId.Success) { ViewBag.Error = CheckOutId.Message; return View(); }

                ViewBag.PublicKey = _ConektaTarjetaService.GetPublicKey().Value;
                ViewBag.CheckoutId = CheckOutId.Value;
                ViewBag.Disabled = true;
                return View(new CKPaymentCardVM(Credito));

            }
            catch (Exception)
            {
                {
                    ViewBag.Error = Resource.AnUnexpectedError;
                    return View();
                }
            }
        }
    }
}