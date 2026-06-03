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
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.Credit;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ITNS.ERP.Services.Credit.Services;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class OpController : BaseController
    {
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        public readonly IEntityBaseRepository<CreCancelacionCredito> _CreCancelacionCreditoRepository;
        public readonly IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository;
        public readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;


        public readonly IMultiCandadoService _MultiCandadoService;

        public OpController(
            IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreCancelacionCredito> CreCancelacionCreditoRepository
            , IEntityBaseRepository<CreFoliosAutorizacion> CreFoliosAutorizacionRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IMultiCandadoService MultiCandadoService
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreCancelacionCreditoRepository = CreCancelacionCreditoRepository;
            _CreFoliosAutorizacionRepository = CreFoliosAutorizacionRepository;
            _MultiCandadoService = MultiCandadoService;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Cancel()
        {
            ViewBag.Error = string.Empty;
            ViewBag.IMEI = string.Empty;
            ViewBag.CreditoId = string.Empty;
            ViewBag.CreditoConIMEI = false;
            ViewBag.Action = "Cancel";
            return View("Check");
        }

        [HttpPost]
        public ActionResult Cancel(DatosConsulta data)
        {
            CreCreditoVM vm = null;
            ViewBag.IMEI = data.IMEI;
            ViewBag.Error = string.Empty;
            ViewBag.CreditoConIMEI = false;
            ViewBag.CreditoId = data.CreditoId;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == data.CreditoId);
            if (credito != null)
            {
                var FolioAutorizacion = CreditInfo.FolioAutorizacion(credito.Id);
                if (FolioAutorizacion != null)
                {
                    ViewBag.Error = "Este crédito está en revisión en mesa de control. Folio " + FolioAutorizacion.Id + ".";
                }
                else
                {
                    if (VerificarOperacionSobreCredito(data))
                    {
                        vm = new CreCreditoVM(credito);
                        var equipo = _CreDispositivoRepository.FindBy(a => a.NumSerie == data.IMEI).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                        ViewBag.CreditoConIMEI = equipo != null;
                    }
                }
            }
            else
            {
                ViewBag.Error = "Crédito inexistente.";
            }
            ViewBag.Action = data.Action;
            return View("Datos", vm);
        }

        public ActionResult Check(string Id)
        {
            ViewBag.Error = string.Empty;
            ViewBag.IMEI = string.Empty;
            ViewBag.CreditoId = string.Empty;
            ViewBag.CreditoConIMEI = false;
            ViewBag.Action = Id;
            ViewBag.Motivo = string.Empty;
            return View();
        }

        [HttpPost]
        public ActionResult Check(DatosConsulta data)
        {
            CreCreditoVM vm = null;
            ViewBag.IMEI = data.IMEI;
            ViewBag.Action = data.Action;
            ViewBag.Error = string.Empty;
            ViewBag.Motivo = data.Motivo;
            ViewBag.CreditoConIMEI = false;
            ViewBag.CreditoId = data.CreditoId;
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == data.CreditoId);
            if (credito != null)
            {
                if (VerificarOperacionSobreCredito(data))
                {
                    vm = new CreCreditoVM(credito);
                    var equipo = _CreDispositivoRepository.FindBy(a => a.CreditoId_FK == data.CreditoId).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                    ViewBag.CreditoConIMEI = equipo != null;
                }
            }
            else
            {
                ViewBag.Error = "Crédito inexistente.";
            }
            return View(vm);
        }

        public ActionResult Return()
        {
            ViewBag.Error = string.Empty;
            ViewBag.IMEI = string.Empty;
            ViewBag.CreditoId = string.Empty;
            ViewBag.CreditoConIMEI = false;
            ViewBag.Action = "Return";
            ViewBag.Title = "Devolcuión de Crédito";
            return View("Datos");
        }

        [HttpPost]
        public ActionResult Return(DatosConsulta data)
        {
            CreCreditoVM vm = null;
            ViewBag.IMEI = data.IMEI;
            ViewBag.Error = string.Empty;
            ViewBag.CreditoConIMEI = false;
            ViewBag.CreditoId = data.CreditoId;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == data.CreditoId);
            if (credito != null)
            {
                var FolioAutorizacion = CreditInfo.FolioAutorizacion(credito.Id);
                if (FolioAutorizacion != null)
                {
                    ViewBag.Error = "Este crédito está en revisión en mesa de control. Folio " + FolioAutorizacion.Id + ".";
                }
                else
                {
                    if (CreditInfo.PuedeDevolverse(credito.Id))
                    {
                        var equipo = _CreDispositivoRepository.FindBy(a => a.NumSerie == data.IMEI).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                        ViewBag.CreditoConIMEI = equipo != null;
                        vm = new CreCreditoVM(credito);
                    }
                    else
                    {
                        ViewBag.Error = "Este crédito no puede devolverse.";
                    }
                }
            }
            else
            {
                ViewBag.Error = "Crédito inexistente.";
            }
            ViewBag.Action = "Cancel";
            ViewBag.Title = "Cancelación de Crédito";
            return View("Datos", vm);
        }

        [HttpPost]
        public async Task<ActionResult> Folio(DatosConsulta data)
        {

            ViewBag.Error = null;
            ViewBag.FolioAutorizacionId = null;
            CreFoliosAutorizacion folio = null;


            try
            {

                //  http://localhost:59785/Credit/Cancel/CreditA/66
                //  IMEI puede ser nulo. Es el caso de créditos que no se han activado (sin registro relacionado en POS)
                var IMEI = data.IMEI;
                var IMEI2 = data.IMEI2;
                var Action = data.Action;
                var CreditoId = data.CreditoId;

                bool DatosValidos = true;

                switch(Action)
                {
                    case "Cancel":
                    case "Devolucion":
                        DatosValidos = VerificarIMEI(data);
                        if (!DatosValidos)
                        {
                            ViewBag.Error = "Verifique que el IMEI proporcionado esté correcto.";
                        }
                        break;
                    case "Swap":
                        bool _VerificarIMEI = VerificarIMEI(data);
                        bool _IMEIregistrado = await IMEIRegistrado(data);
                        if (!_VerificarIMEI)
                        {
                            ViewBag.Error = "Verifique que el IMEI proporcionado esté correcto.";
                        }
                        if (!_IMEIregistrado)
                        {
                            //ViewBag.Error = "No se encontró el IMEI proporcionado en la plataforma de bloqueo.";
                        }
                        DatosValidos =  _VerificarIMEI && _IMEIregistrado;
                        break;
                }

                if (DatosValidos)
                {

                    CreCancelacionCredito cancelacion = null;

                    if (CreditPOSHelper.ExisteFolioAutorizacionPendiente(CreditoId))
                    {
                        folio = _CreFoliosAutorizacionRepository.GetSingle(a => a.CancelacionCredito.CreditoId_FK == CreditoId);
                    }
                    else
                    {

                        string MotivoCancelacion = data.Motivo;
                        if (data.Action == "Swap") {
                            MotivoCancelacion += " | Nuevo IMEI: " + data.IMEI2;
                        } 

                        cancelacion = new CreCancelacionCredito
                        {
                            IMEI = IMEI == null ? string.Empty : IMEI,
                            CreditoId_FK = CreditoId,
                            Selfie = string.Empty,
                            INEBack = string.Empty,
                            Created_Date = DateTime.Now,
                            INEFront = string.Empty,
                            Created_User = CurrentUserId,
                            MotivoCancelacion = MotivoCancelacion
                        };

                        _CreCancelacionCreditoRepository.Add(cancelacion);
                        _unitOfWork.Commit();

                        TipoFolioAutorizacion tipoFolioAutorizacion = TipoFolioAutorizacion.CancelacionCredito;
                        switch (data.Action)
                        {
                            case "Cancel":
                                tipoFolioAutorizacion = TipoFolioAutorizacion.CancelacionCredito;
                                break;
                            case "Devolucion":
                                tipoFolioAutorizacion = TipoFolioAutorizacion.DevolucionCredito;
                                break;
                            case "Swap":
                                tipoFolioAutorizacion = TipoFolioAutorizacion.Swap;
                                break;
                        }

                        folio = new CreFoliosAutorizacion
                        {
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId,
                            SolicitanteId_FK = CurrentUserId,
                            SolicitudId_FK = cancelacion.Id,
                            EstatusAprobacion = EstatusFolioAutorizacion.Pendiente,
                            Tipo = tipoFolioAutorizacion
                        };

                        _CreFoliosAutorizacionRepository.Add(folio);
                        _unitOfWork.Commit();


                    }

                }



            }
            catch (Exception ex) { ViewBag.Error = ex.Message; CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId); }

            if (folio != null)
            {
                ViewBag.FolioAutorizacionId = folio.Id.ToString();
            }

            return View("FolioAutorizacion");
        }

        private bool VerificarOperacionSobreCredito(DatosConsulta data)
        {
            bool result = true;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var FolioAutorizacion = CreditInfo.FolioAutorizacion(Convert.ToInt32(data.CreditoId));
            if (FolioAutorizacion != null)
            {
                if (FolioAutorizacion.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente) {
                    result = false;
                    ViewBag.Error = "Este crédito está en revisión en mesa de control. Folio " + FolioAutorizacion.Id + ".";
                }
            }
            if (result)
            {
                switch (data.Action)
                {
                    case "Cancel":
                        if (!CreditInfo.PuedeCancelarse(Convert.ToInt32(data.CreditoId)))
                        {
                            result = false;
                            ViewBag.Error = "Este crédito no puede cancelarse.";
                        }
                        break;
                    case "Return":
                        if (!CreditInfo.PuedeDevolverse(Convert.ToInt32(data.CreditoId)))
                        {
                            result = false;
                            ViewBag.Error = "Este crédito no puede devolverse.";
                        }
                        break;
                    case "Swap":
                        if (!CreditInfo.PuedeCambiarse(Convert.ToInt32(data.CreditoId)))
                        {
                            result = false;
                            ViewBag.Error = "Este crédito no puede hacer cambio de equipo.";
                        }
                        break;
                }
            }
            return result;
        }

        private bool VerificarIMEI(DatosConsulta data)
        {
            bool result = true;
            try
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                result &= CreditInfo.IMEIValido(data.IMEI, data.CreditoId);
            }
            catch { result = false; }
            return result;
        }

        private async Task<bool> IMEIRegistrado(DatosConsulta data)
        {
            bool result = true;
            try
            {
                if (!string.IsNullOrEmpty(data.IMEI2))
                {
                    int CandadoId_FK = ObtenerCandadoId(data.IMEI2);
                    if (CandadoId_FK == 0)
                    {
                        ViewBag.Error = "El equipo con el IMEI " + data.IMEI2 + " no tiene un candado asignado.";
                    } else
                    {
                        HttpResponseMessage response = await _MultiCandadoService.SearchForEnroll(data.IMEI2, data.CreditoId, CurrentUserId, CandadoId_FK);
                        if (response != null)
                        {
                            result &= response.StatusCode == System.Net.HttpStatusCode.OK;

                            SearchDeviceMessage message = new SearchDeviceMessage();
                            var content = await response.Content.ReadAsStringAsync();
                            switch (response.StatusCode)
                            {
                                case System.Net.HttpStatusCode.OK:
                                    break;
                                case System.Net.HttpStatusCode.NotFound:
                                    ViewBag.Error = JsonConvert.DeserializeObject<SearchDeviceMessage>(content).Message;
                                    break;
                                case System.Net.HttpStatusCode.BadRequest:
                                    ViewBag.Error = JsonConvert.DeserializeObject<SearchDeviceMessage>(content).Message;
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }
            }
            catch { result = false; }
            return result;
        }

        private int ObtenerCandadoId(string IMEI)
        {
            int result = 0;
            Warehouse_LotItem warehouse_LotItem = _Warehouse_LotItemRepository.All.Where(a => a.NoSerie == IMEI).FirstOrDefault();
            if (warehouse_LotItem != null)
            {
                result = warehouse_LotItem.Warehouse_Lot.WarehouseItem?.Article?.CreArticulo?.CandadoId_FK ?? 0;

            }
            return result;
        }

        public class DatosConsulta
        {
            public int CreditoId { get; set; }
            public string IMEI { get; set; }
            public string IMEI2 { get; set; }
            public string Motivo { get; set; }
            public string Action { get; set; }
        }

        public class SearchDeviceMessage
        {
            public string Message { get; set; }
        }

    }
}