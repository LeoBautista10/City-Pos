using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Credit.Pago;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class CancelacionController : BaseController
    {
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IPagoServices _PagoService;
        public CancelacionController(
             IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IPagoServices PagoService
            ,IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _PagoService = PagoService;
        }

        public ActionResult Index(string Id = "")
        {
            ViewBag.Id = Id;
            ViewBag.Error = string.Empty;
            CreCreditoVM vm = new CreCreditoVM();
            vm.Id = 0;
            vm.NombreCliente = string.Empty;
            vm.TelefonoCliente = string.Empty;
            vm.DireccionCliente = string.Empty;
            vm.PagoPendienteCantidad = 0;
            vm.PagoPendienteSemana = 0;
            if (!string.IsNullOrEmpty(Id))
            {
                int _Id = Convert.ToInt32(Id);
                var credito = _CreCreditoRepository.FindBy(a => a.Id == _Id).FirstOrDefault();
                if (credito == null)
                {
                    SetError("Crédito no encontrado.");
                }
                else
                {
                    ICreditInfoService CreditInfo = new CreditInfoService();
                    if (!CreditInfo.PuedeCancelarse(credito.Id))
                    {
                        SetError("El crédito no puede ser cancelado.");
                    }
                    if (!credito.Activo)
                    {
                        SetError("El crédito está inactivo.");
                    }
                    vm = new CreCreditoVM(credito);
                }
            }
            return View(vm);
        }

        public ActionResult Registrar(FormCollection form)
        {


            if (form["credito"] == null || form["cantidad"] == null || form["CanalPago"] == null)
                return RedirectToAction("Index");

            ViewBag.PagoRegistrado = false;

            try
            {
                if (form["credito"] != null && form["cantidad"] != null && form["CanalPago"] != null)
                {
                    int Credito = Convert.ToInt32(form["credito"].ToString());
                    decimal Cantidad = Convert.ToDecimal(form["cantidad"].ToString());
                    int CanalPago = Convert.ToInt32(form["CanalPago"].ToString());
                    _PagoService.RegistrarPago(Credito, Cantidad, CanalPago, CurrentUserId);
                    ViewBag.PagoRegistrado = true;
                }
            }
            catch
            {
                ViewBag.PagoRegistrado = false;
            }
            return View();
        }

        private void SetError(string error)
        {
            if (string.IsNullOrEmpty(ViewBag.Error))
                ViewBag.Error = "El crédito no puede ser cancelado.";

        }
    }
}