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
using ITNS.ERP.Services.Credit.Services;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class SwapController : BaseController
    {
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        public readonly IEntityBaseRepository<CreCancelacionCredito> _CreCancelacionCreditoRepository;
        public readonly IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository;
        public readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<CreCancelacionFotoCel> _CreCancelacionFotoCelRepository;
        public readonly IMultiCandadoService _MultiCandadoService;
        private readonly ICreditInfoService CreditInfo = new CreditInfoService();
        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;



        public SwapController(
            IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreCancelacionFotoCel> CreCancelacionFotoCelRepository
            , IEntityBaseRepository<CreCancelacionCredito> CreCancelacionCreditoRepository
            , IEntityBaseRepository<CreFoliosAutorizacion> CreFoliosAutorizacionRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IMultiCandadoService MultiCandadoService
            , IEntityBaseRepository<CreArticulo> CreArticuloRepository
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreCancelacionCreditoRepository = CreCancelacionCreditoRepository;
            _CreFoliosAutorizacionRepository = CreFoliosAutorizacionRepository;
            _MultiCandadoService = MultiCandadoService;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _CreCancelacionFotoCelRepository = CreCancelacionFotoCelRepository;
            _CreArticuloRepository = CreArticuloRepository;
        }

        public ActionResult Index(string Id)
        {
            ViewBag.Error = string.Empty;
            ViewBag.IMEI = string.Empty;
            ViewBag.CreditoId = Id;
            ViewBag.CreditoConIMEI = false;
            ViewBag.Motivo = string.Empty;
            return View();
        }

        [HttpPost]
        public ActionResult Index(DatosConsulta data)
        {
            CreCreditoVM vm = null;
            ViewBag.IMEI = data.IMEI;
            ViewBag.Action = data.Action;
            ViewBag.Error = string.Empty;
            ViewBag.Motivo = data.Motivo;
            ViewBag.CreditoConIMEI = false;
            ViewBag.CreditoId = data.CreditoId;
            var credito = _CreCreditoRepository.All.Where(a => a.Id == data.CreditoId && a.OrigenCredito == OrigenCredito.Financiero).FirstOrDefault();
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


        [HttpPost]
        public ActionResult Data(DatosConsulta data)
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
                return RedirectToAction("Index");
            }
            return View(vm);
        }


        [HttpPost]
        public ActionResult Folio(FormCollection form, HttpPostedFileBase[] FotoCelular, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, HttpPostedFileBase selfie)
        {
            ViewBag.Error = string.Empty;
            ViewBag.Mensaje = string.Empty;
            ViewBag.FolioAutorizacionId = null;
            CreFoliosAutorizacion folio = null;
            try
            {
                //  http://localhost:59785/Credit/Cancel/CreditA/66
                //  IMEI puede ser nulo. Es el caso de créditos que no se han activado (sin registro relacionado en POS)
                var IMEI = form["IMEI"] == null ? string.Empty : form["IMEI"].ToString();
                var NuevoIMEI = form["NuevoIMEI"] == null ? string.Empty : form["NuevoIMEI"].ToString();
                var IdEquipo = form["IdEquipo"] == null ? string.Empty : form["IdEquipo"].ToString();
                var CreditoId = form["CreditoId"] == null ? 0 : Convert.ToInt32(form["CreditoId"].ToString());
                var MotivoCancelacion = form["motivo_cancelacion"] == null ? string.Empty : form["motivo_cancelacion"].ToString();
                var PrecioVenta = form["PrecioVenta"] == null ? string.Empty : form["PrecioVenta"].ToString();


                CreCancelacionCredito cancelacion = null;

                if (CreditPOSHelper.ExisteFolioAutorizacionPendiente(CreditoId))
                {
                    ViewBag.Error = "Este crédito ya tiene un folio de autorización en mesa de control.";
                }
                else
                {
                    string Folder = CreditFolderPaths.CreditSwapFolder(CurrentCompanyId, CreditoId);
                    string FolderINE = Folder + "/INE";
                    string FolderImagenesCelular = Folder + "/ImagenesCelular";

                    string INEFrontFileName = string.Empty;
                    string INEBackFileName = string.Empty;
                    string selfieFileName = string.Empty;


                    if (form["ine_frontBase64"] != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        INEFrontFileName = GuardarImagenBase64(form["ine_frontBase64"].ToString(), FolderINE);
                    }

                    if (form["ine_backBase64"] != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        INEBackFileName = GuardarImagenBase64(form["ine_backBase64"].ToString(), FolderINE);
                    }

                    if (form["selfieBase64"] != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        selfieFileName = GuardarImagenBase64(form["selfieBase64"].ToString(), FolderINE);
                    }

                    var DatosNuevoEquipo = string.Empty;
                    int EquipoId = Convert.ToInt32(IdEquipo);
                    CreArticulo equipo = _CreArticuloRepository.All.Where(a => a.Id == EquipoId).FirstOrDefault();
                    if (equipo != null)
                    {
                        CreDatosArticuloVM obj = new CreDatosArticuloVM
                        {
                            Id = equipo.Id,
                            Codigo = equipo.Codigo,
                            Marca = equipo.Marca.Nombre,
                            Modelo = equipo.Modelo,
                            SistemaOperativo = equipo.SistemaOperativo.ToString(),
                            PrecioVenta = Convert.ToDecimal(PrecioVenta),
                            Candado = equipo.CandadoAsignado.Descripcion,
                            CandadoId_FK = equipo.CandadoId_FK.Value,
                            MarcaId_FK = equipo.MarcaId_FK,
                            IMEI = NuevoIMEI
                        };

                        //var obj = new
                        //{
                        //    Id = equipo.Id,
                        //    Codigo = equipo.Codigo,
                        //    Marca = equipo.Marca.Nombre,
                        //    Modelo = equipo.Modelo,
                        //    SistemaOperativo = equipo.SistemaOperativo.ToString(),
                        //    PrecioVenta = Convert.ToDecimal(PrecioVenta),
                        //    Candado = equipo.CandadoAsignado.Id.ToString() + " | " + equipo.CandadoAsignado.Descripcion
                        //}; 
                        DatosNuevoEquipo = JsonConvert.SerializeObject(obj);
                    }

                    cancelacion = new CreCancelacionCredito
                    {
                        IMEI = IMEI,
                        CreditoId_FK = CreditoId,
                        Selfie = selfieFileName,
                        INEBack = INEBackFileName,
                        Created_Date = DateTime.Now,
                        INEFront = INEFrontFileName,
                        Created_User = CurrentUserId,
                        MotivoCancelacion = MotivoCancelacion,
                        DatosAdicionales = DatosNuevoEquipo
                    };

                    _CreCancelacionCreditoRepository.Add(cancelacion);
                    _unitOfWork.Commit();

                    if (!string.IsNullOrEmpty(IMEI))
                    {
                        if (CreditInfo.IMEIValido(IMEI, CreditoId))
                        {
                            if (FotoCelular != null)
                            {
                                foreach (var archivo in FotoCelular)
                                {
                                    if (archivo != null)
                                    {

                                        Directory.CreateDirectory(Server.MapPath(FolderImagenesCelular));
                                        string FilePath = FolderImagenesCelular + "/" + archivo.FileName;
                                        string fullPath = Server.MapPath(FilePath);
                                        archivo.SaveAs(fullPath);

                                        CreCancelacionFotoCel foto = new CreCancelacionFotoCel
                                        {
                                            CancelacionCreditoId_FK = cancelacion.Id,
                                            Created_Date = DateTime.Now,
                                            Created_User = CurrentUserId,
                                            Foto = archivo.FileName,
                                        };
                                        _CreCancelacionFotoCelRepository.Add(foto);
                                    }
                                }
                            }
                        }
                    }

                    folio = new CreFoliosAutorizacion
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        SolicitanteId_FK = CurrentUserId,
                        SolicitudId_FK = cancelacion.Id,
                        EstatusAprobacion = EstatusFolioAutorizacion.Pendiente,
                        Tipo = TipoFolioAutorizacion.SwapFinanciera
                    };

                    _CreFoliosAutorizacionRepository.Add(folio);
                    _unitOfWork.Commit();

                    ViewBag.Mensaje = "Se generó el folio " + folio.Id + " para revisión en mesa de control.";

                }



            }
            catch (Exception ex) { ViewBag.Error = "Se presentó un error inesperado."; CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId); }

            if (folio != null)
            {
                ViewBag.FolioAutorizacionId = folio.Id.ToString();
            }


            return View();

        }

        private bool VerificarOperacionSobreCredito(DatosConsulta data)
        {
            bool result = true;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var FolioAutorizacion = CreditInfo.FolioAutorizacion(Convert.ToInt32(data.CreditoId));
            if (FolioAutorizacion != null)
            {
                if (FolioAutorizacion.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente)
                {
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
                    }
                    else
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


        private string GuardarImagenBase64(string ImageSrc, string Folder)
        {
            string NombreArchivo = string.Empty;
            try
            {
                var img = Helpers.Utilities.Base64ToImage(ImageSrc);
                NombreArchivo = Guid.NewGuid().ToString() + ".jpg";
                string FilePath = Folder + "/" + NombreArchivo;
                string fullPath = Server.MapPath(FilePath);
                img.Save(fullPath);
            }
            catch { }
            return NombreArchivo;

        }


        public class CreditoIMEI
        {
            public int CreditoId { get; set; }
            public string IMEI { get; set; }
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