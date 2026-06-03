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
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Services.Credit.Services;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class PagoController : BaseController
    {
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IPagoServices _PagoServices;
        private readonly ICreditInfoService _CreditInfoService;
        private readonly ICreditInvoiceService _CreditInvoiceService;

        public PagoController(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IPagoServices PagoServices
            , ICreditInfoService CreditInfoService
            , ICreditInvoiceService CreditInvoiceService
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _PagoServices = PagoServices;
            _CreditInfoService = CreditInfoService;
            _CreditInvoiceService = CreditInvoiceService;
        }

        public ActionResult Index(string Id = "")
        {
            ViewBag.Id = Id;
            ViewBag.Error = string.Empty;
            CreEstadoCuentaVM EstadoCuenta = null;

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
                if (credito != null)
                {
                    vm = new CreCreditoVM(credito);
                    ICreditInfoService CreditInfo = new CreditInfoService();
                    if (CreditInfo.CantidadMaximoPagoExcedida(_Id))
                    {
                        ViewBag.Error = "Este crédito ha llegado al máximo de pagos permitidos en un día.";
                    } else
                    {
                        var PagoPendiente = CreditInfo.SiguienteAmortizacionPendiente(_Id);
                        if (PagoPendiente != null)
                        {
                            vm.PagoPendienteCantidad = (PagoPendiente.SaldoPendienteCapital + PagoPendiente.SaldoPendienteIntereses).NoDecimals();
                            vm.PagoPendienteSemana = (int)PagoPendiente.Idx;
                        }
                        if (!credito.Activo)
                        {
                            ViewBag.Error = "El crédito está inactivo. No se pueden recibir pagos.";
                        }
                        else
                        {
                            switch (credito.Estatus)
                            {
                                case EstatusCredito.ActivoEnTiempo:
                                case EstatusCredito.ActivoRetraso:
                                    EstadoCuenta = CreditHelpers.EstadosCuenta(vm.Id, false, null, string.Empty);

                                    break;
                                default:
                                    ViewBag.Error = "El crédito tiene estatus " + credito.Estatus.ToString() + ". No se pueden recibir pagos.";
                                    break;
                            }

                        }

                    }

                } else
                {
                    ViewBag.Error = "Crédito no encontrado.";
                }
            }
            ViewBag.EstadoCuenta = EstadoCuenta;

            return View(vm);
        }

        [HttpPost]
        public ActionResult Registrar(FormCollection form)
        {


            //if (form["credito"] == null || form["cantidad"] == null || form["CanalPago"] == null)
            if (form["credito"] == null || form["cantidad"] == null)
                return RedirectToAction("Index");

            ViewBag.PagoRegistrado = false;

            try
            {
                //if (form["credito"] != null && form["cantidad"] != null && form["CanalPago"] != null)
                if (form["credito"] != null && form["cantidad"] != null)
                {
                    int Credito = Convert.ToInt32(form["credito"].ToString());
                    decimal Cantidad = Convert.ToDecimal(form["cantidad"].ToString());
                    //int CanalPago = Convert.ToInt32(form["CanalPago"].ToString());
                    var PagoId = _PagoServices.RegistrarPago(Credito, Cantidad, Model.CanalPago.Financiera_M, CurrentUserId);
                    ViewBag.PagoRegistrado = PagoId != 0;
                    CT_RegisterPayTransaction(Credito, _CreditInfoService.IdVentaAsociada(Credito), Cantidad, PagoId);
                }
            }
            catch
            {
                ViewBag.PagoRegistrado = false;
            }
            return View();
        }

        private bool CT_RegisterPayTransaction(int CreditId_FK, int SA_POSId_FK, decimal Monto, int PagoId)
        {
            bool result = true;

            if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
            {
                try
                {
                    var ServiceResponse = _CreditInvoiceService.GenerarTransaccionPagoManual(CreditId_FK, SA_POSId_FK, Monto, CanalPago.Financiera_M, CurrentUserId, PagoId);
                    result = ServiceResponse.Success;
                    if (!result)
                    {
                        Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "NC.PagoController.CT_RegisterPayTransaction");
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Helpers.Credit.CreditPOSHelper.LogError(ex.Message + ", " + ex.StackTrace, CurrentUserId, CurrentCompanyId, "NC.PagoController.CT_RegisterPayTransaction");
                }
            }

            return result;
        }

    }
}