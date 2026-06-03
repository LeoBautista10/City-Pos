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
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.ViewModels.Credit.LesPago;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;


namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize(Roles = "Admin, CRE_Admin, Cre_Facturacion")]
    public class LesPagoController : BaseController
    {

        private readonly IEntityBaseRepository<TypeInvoice> _TypeInvoiceRepository;
        private readonly IEntityBaseRepository<SAT_TypeDocument> _SAT_TypeDocumentRepository;

        private readonly IEntityBaseRepository<CreLesPagoCarga> _CreLesPagoCargaRepository;
        private readonly IEntityBaseRepository<CreLesPagoCargaDetalle> _CreLesPagoCargaDetalleRepository;

        private readonly IEntityBaseRepository<CreFacturacionSolicitud> _CreFacturacionSolicitudRepository;
        private readonly IEntityBaseRepository<CreFacturacionDetalleVenta> _CreFacturacionDetalleVentaRepository;

        private readonly ICreditInvoiceService _CreditInvoiceService;
        private readonly IValidacionColumnaService _ValidacionColumnaService;

        private const int BatchSize = 500;
        private readonly string TablaDestino = "Cre_LesPagoCargaDetalle";
        private readonly string SinArchivo = "No se recibió ningún archivo para procesar.";
        private readonly string FormatoInvalido = "El archivo a procesar debe ser en formato Excel.";

        public LesPagoController(IUnitOfWork unitOfWork
            , IEntityBaseRepository<TypeInvoice> TypeInvoiceRepository
            , IEntityBaseRepository<SAT_TypeDocument> SAT_TypeDocumentRepository

            , IEntityBaseRepository<CreLesPagoCarga> CreLesPagoCargaRepository
            , IEntityBaseRepository<CreLesPagoCargaDetalle> CreLesPagoCargaDetalleRepository

            , IEntityBaseRepository<CreFacturacionSolicitud> CreFacturacionSolicitudRepository
            , IEntityBaseRepository<CreFacturacionDetalleVenta> CreFacturacionDetalleVentaRepository

            , ICreditInvoiceService CreditInvoiceService
            , IValidacionColumnaService ValidacionColumnaService
            ) : base(unitOfWork)
        {
            _TypeInvoiceRepository = TypeInvoiceRepository;
            _SAT_TypeDocumentRepository = SAT_TypeDocumentRepository;

            _CreLesPagoCargaRepository = CreLesPagoCargaRepository;
            _CreLesPagoCargaDetalleRepository = CreLesPagoCargaDetalleRepository;

            _CreFacturacionSolicitudRepository = CreFacturacionSolicitudRepository;
            _CreFacturacionDetalleVentaRepository = CreFacturacionDetalleVentaRepository;

            _CreditInvoiceService = CreditInvoiceService;
            _ValidacionColumnaService = ValidacionColumnaService;

        }

        public ActionResult Index(DateTime? fi, DateTime? ff, int? Estatus)
        {
            RevisarFacturasPendientes();

            List<CreLesPagoCargaVM> vm = new List<CreLesPagoCargaVM>();
            List<CreLesPagoCarga> cargas = new List<CreLesPagoCarga>();

            if (fi == null & ff == null)
            {
                var _fi = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().OrderBy(a => a.TiempoPedido).FirstOrDefault();
                if (_fi == null)
                {
                    DateTime dt = DateTime.Now;
                    fi = new DateTime(dt.Year, dt.Month, dt.Day); 
                    ff = fi; ff = ff.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                }
                else
                {
                    _fi = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().OrderBy(a => a.TiempoPedido).FirstOrDefault();
                    var _ff = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().OrderByDescending(a => a.TiempoPedido).FirstOrDefault();

                    fi = new DateTime(_fi.TiempoPedido.Year, _fi.TiempoPedido.Month, _fi.TiempoPedido.Day);
                    ff = new DateTime(_ff.TiempoPedido.Year, _ff.TiempoPedido.Month, _ff.TiempoPedido.Day);

                    ff = ff.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                }
            }
            else
            {
                fi = Convert.ToDateTime(fi);
                ff = Convert.ToDateTime(ff);
                ff = ff.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            ViewBag.FechaInicial = fi.Value.ToString("yyyy-MM-dd");
            ViewBag.FechaFinal = ff.Value.ToString("yyyy-MM-dd");
            ViewBag.Estatus = Estatus;

            cargas = ConsultaCargas(fi.Value, ff.Value, Estatus); vm = CargasVM(cargas);

            return View(vm);
        }

        public List<CreLesPagoCarga> ConsultaCargas(DateTime fi, DateTime ff, int? Status)
        {
            List<CreLesPagoCarga> cargas = new List<CreLesPagoCarga>();
            var detalle = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.TiempoPedido >= fi && a.TiempoPedido <= ff).Select(a => a.CreLesPagoCargaId_FK).Distinct().ToList();
            if (Status == null)
                return _CreLesPagoCargaRepository.All.AsNoTracking().Where(a => detalle.Contains(a.Id)).OrderByDescending(a => a.Id).ToList();

            var _Status = EstatusCarga(Status.Value);
            return _CreLesPagoCargaRepository.All.AsNoTracking().Where(a => detalle.Contains(a.Id) && a.Estatus == _Status).OrderByDescending(a => a.Id).ToList();
        }

        private LesPagoEstatus EstatusCarga(int Status)
        {
            return (LesPagoEstatus)Enum.Parse(typeof(LesPagoEstatus), Status.ToString());
        }

        public List<CreLesPagoCargaVM> CargasVM(List<CreLesPagoCarga> cargas)
        {
            List<CreLesPagoCargaVM> vm = new List<CreLesPagoCargaVM>();
            foreach (var carga in cargas)
            {
                decimal porcentaje = 0;
                var procesados = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == carga.Id && a.ResultadoProcesoFacturacion != null).ToList().Count();
                if (carga.RegistrosTotales == procesados)
                {
                    carga.Estatus = LesPagoEstatus.Procesado;
                }
                else
                {
                    porcentaje = procesados / Convert.ToDecimal(carga.RegistrosTotales);
                }
                DateTime _FechaInicial = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == carga.Id).OrderBy(a => a.TiempoPedido).FirstOrDefault().TiempoPedido;
                DateTime _FechaFinal = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == carga.Id).OrderByDescending(a => a.TiempoPedido).FirstOrDefault().TiempoPedido;
                CreLesPagoCargaVM LesPagoCarga = new CreLesPagoCargaVM(carga);
                LesPagoCarga.Avance = string.Empty;
                LesPagoCarga.Procesada = LesPagoCarga.Estatus == LesPagoEstatus.Procesado;
                if (!LesPagoCarga.Procesada)
                {
                    LesPagoCarga.Avance = porcentaje.ToString("P0");
                }
                LesPagoCarga.FechaFinal = _FechaFinal;
                LesPagoCarga.FechaInicial = _FechaInicial;
                vm.Add(LesPagoCarga);
            }
            return vm;
        }

        [HttpPost]
        public ActionResult AvanceCarga(int Id)
        {
            var UUID = _CreFacturacionSolicitudRepository.All.AsNoTracking().Where(a => a.CargaId_FK == Id && a.UUID != null).Select(a => a.UUID).ToList();
            _CreditInvoiceService.ActualizarRegistros(UUID);

            decimal porcentaje = 0;
            var result = new { id = Id, estatus = LesPagoEstatus.SolicitudEnviada.ToString(), avance = porcentaje.ToString("P0") };
            var carga = _CreLesPagoCargaRepository.All.Where(a => a.Id == Id).FirstOrDefault();
            if (carga != null)
            {
                var procesados = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == Id && a.ResultadoProcesoFacturacion != null).ToList().Count();
                if (procesados > 0)
                {
                    if (carga.RegistrosTotales == procesados)
                    {
                        porcentaje = 1;
                        carga.Estatus = LesPagoEstatus.Procesado;
                    }
                    else
                    {
                        porcentaje = procesados / Convert.ToDecimal(carga.RegistrosTotales);
                        carga.Estatus = LesPagoEstatus.EnProceso;
                    }
                }
                result = new { id = Id, estatus = carga.Estatus.ToString(), avance = porcentaje.ToString("P0") };
            }
            return Json(result);
        }

        public ActionResult Detalle(int? Id)
        {
            if (Id == null)
                return RedirectToAction("Index");

            var carga = _CreLesPagoCargaRepository.GetSingle(a => a.Id == Id.Value);
            if (carga == null)
                return RedirectToAction("Index");


            List<CreLesPagoCargaDetalleVM> vm = new List<CreLesPagoCargaDetalleVM>();

            bool ActualizarRepositorioDetalle = false;
            foreach (var detalle in _CreLesPagoCargaDetalleRepository.All.Where(a => a.CreLesPagoCargaId_FK == Id.Value))
            {
                var LesPagoDetalle = new CreLesPagoCargaDetalleVM(detalle);
                vm.Add(LesPagoDetalle);
            }

            ViewBag.Carga = new CreLesPagoCargaVM(carga);

            if (ActualizarRepositorioDetalle)
            {
                _unitOfWork.Commit();
            }


            return View(vm);
            
        }

        [HttpPost]
        public ActionResult Cancelar(int? Id)
        {
            if (Id != null)
            {
                var carga = _CreLesPagoCargaRepository.GetSingle(a => a.Id == Id.Value);
                if (carga != null)
                {
                    carga.Activo = false;
                    _unitOfWork.Commit();
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Facturar(int? Id)
        {
            bool result = true;

            if (Id != null)
            {
                try
                {
                    result = _CreditInvoiceService.GenerarSolicitudFacturaLesPago(Id.Value, CurrentUserId).Success;
                }
                catch
                {
                    result = false;
                }
            }

            return View(result);
        }

        [HttpPost]
        public ActionResult ReFacturar(string Id)
        {
            bool result = false;

            if (string.IsNullOrEmpty(Id))
                return Json(result);

            try
            {
                var arr = Id.Split(',');
                List<int> ListaIds = new List<int>();
                foreach (var item in arr)
                {
                    ListaIds.Add(Convert.ToInt32(item));
                }
                result = _CreditInvoiceService.ReprocesarSolicitudFacturaLesPago(ListaIds, CurrentUserId).Success;
            }
            catch
            {
                return Json(0);
            }
            return Json(result);
        }

        public ActionResult Facturas()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Facturas(string Id)
        {
            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("Facturas");

            ViewBag.Id = Id;
            var ServiceResponse = _CreditInvoiceService.CFDIsLesPago(Id);
            if (ServiceResponse.Success)
            {
            }

            return View(ServiceResponse.Value);
        }

        public ActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UploadedFile(HttpPostedFileBase ArchivoExcel, int TipoOperacion)
        {

            LesPagoTipoOperacion _TipoOperacion = (LesPagoTipoOperacion)Enum.ToObject(typeof(LesPagoTipoOperacion), TipoOperacion);
            var tempPath = string.Empty;

            CreLesPagoValidarCargaVM result = new CreLesPagoValidarCargaVM();

            if (ArchivoExcel is null || Path.GetFileName(ArchivoExcel.FileName).Length == 0)
            {
                result.Success = false;
                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                {
                    ErrorLine = 0,
                    RawData = SinArchivo
                });
            }

            var NombreArchivo = Path.GetFileName(ArchivoExcel.FileName);

            if (!ExtensionesValidas(NombreArchivo))
            {
                result.Success = false;
                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                {
                    ErrorLine = 0,
                    RawData = FormatoInvalido
                });
            }


            if (result.Success)
            {
                tempPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
                ArchivoExcel.SaveAs(tempPath);

                result = ValidarArchivoExcel(tempPath, _TipoOperacion);

                if (result.Success)
                {

                    if (_TipoOperacion == LesPagoTipoOperacion.Pagos)
                    {
                        result = ValidarVentasExistentes(tempPath);
                    }

                    if (result.Success)
                    {

                        CreLesPagoCarga carga = new CreLesPagoCarga();
                        List<CreLesPagoCargaDetalle> detalleCarga = new List<CreLesPagoCargaDetalle>();

                        DateTime dt = DateTime.Now;

                        carga.Activo = true;
                        carga.Created_Date = dt;
                        carga.Created_User = CurrentUserId;
                        carga.Estatus = LesPagoEstatus.Pendiente;
                        carga.TipoOperacion = _TipoOperacion;


                        detalleCarga = LeerDetalleCarga(tempPath, _TipoOperacion);
                        foreach (var detalle in detalleCarga)
                        {
                            detalle.Created_Date = dt;
                            detalle.Created_User = CurrentUserId;
                            detalle.CreLesPagoCargaId_FK = carga.Id;
                        }
                        carga.RegistrosTotales = detalleCarga.Count;

                        _CreLesPagoCargaRepository.Add(carga);
                        _CreLesPagoCargaDetalleRepository.AddRange(detalleCarga);
                        _unitOfWork.Commit();

                        return RedirectToAction("Index");

                    }

                }

            }
            return View(result);

        }

        [HttpPost]
        public ActionResult UploadedFileV2(HttpPostedFileBase ArchivoExcel, int TipoOperacion)
        {

            LesPagoTipoOperacion _TipoOperacion = (LesPagoTipoOperacion)Enum.ToObject(typeof(LesPagoTipoOperacion), TipoOperacion);
            var tempPath = string.Empty;

            CreLesPagoValidarCargaVM result = new CreLesPagoValidarCargaVM();

            if (ArchivoExcel is null || Path.GetFileName(ArchivoExcel.FileName).Length == 0)
            {
                result.Success = false;
                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                {
                    ErrorLine = 0,
                    RawData = SinArchivo
                });
            }

            var NombreArchivo = Path.GetFileName(ArchivoExcel.FileName);

            if (!ExtensionesValidas(NombreArchivo))
            {
                result.Success = false;
                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                {
                    ErrorLine = 0,
                    RawData = FormatoInvalido
                });
            }


            if (result.Success)
            {
                tempPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
                ArchivoExcel.SaveAs(tempPath);

                result = ValidarDatosV2(tempPath, _TipoOperacion);

                if (result.Success)
                {
                    if (_TipoOperacion == LesPagoTipoOperacion.Pagos)
                    {
                        result = ValidarExistaVentaPrevia(tempPath);
                    }

                    if (result.Success)
                    {

                        CreLesPagoCarga carga = new CreLesPagoCarga();
                        List<CreLesPagoCargaDetalle> detalleCarga = new List<CreLesPagoCargaDetalle>();

                        DateTime dt = DateTime.Now;

                        carga.Activo = true;
                        carga.Created_Date = dt;
                        carga.Created_User = CurrentUserId;
                        carga.Estatus = LesPagoEstatus.Pendiente;
                        carga.TipoOperacion = _TipoOperacion;


                        detalleCarga = LeerDetalleCargaV2(tempPath, _TipoOperacion);
                        foreach (var detalle in detalleCarga)
                        {
                            detalle.Created_Date = dt;
                            detalle.Created_User = CurrentUserId;
                            detalle.CreLesPagoCargaId_FK = carga.Id;
                        }
                        carga.RegistrosTotales = detalleCarga.Count;

                        _CreLesPagoCargaRepository.Add(carga);
                        _CreLesPagoCargaDetalleRepository.AddRange(detalleCarga);
                        _unitOfWork.Commit();

                        return RedirectToAction("Index");

                    }

                }


            }
            return View("UploadedFile", result);

        }

        public List<CreLesPagoCargaDetalle> LeerDetalleCarga(string xlFile)
        {
            ISheet sheet;
            List<CreLesPagoCargaDetalle> result = new List<CreLesPagoCargaDetalle>();
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    CreLesPagoCargaDetalle detalle = new CreLesPagoCargaDetalle();

                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {
                        
                        if (row.GetCell(j) != null)
                        {
                            string CellValue = ValidateText(row.GetCell(j));

                            switch (j)
                            {
                                case 0:
                                    detalle.NumeroPedido = CellValue;
                                    break;
                                case 1:
                                    detalle.TiempoPedido = ValidateDate(row.GetCell(j));
                                    break;
                                case 2:
                                    detalle.NombreCliente = CellValue;
                                    break;
                                case 3:
                                    detalle.Estado = CellValue;
                                    break;
                                case 4:
                                    detalle.Ciudad = CellValue;
                                    break;
                                case 5:
                                    detalle.Colonia = CellValue;
                                    break;
                                case 6:
                                    detalle.CodigoPostal = CellValue;
                                    break;
                                case 7:
                                    detalle.DiasRetraso = Convert.ToInt32(row.GetCell(j).NumericCellValue);
                                    break;
                                case 8:
                                    detalle.Imei = CellValue;
                                    break;
                                case 9:
                                    detalle.IdDispositivo = CellValue;
                                    break;
                                case 10:
                                    detalle.CantidadVencida = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 11:
                                    detalle.PlazosPagados = Convert.ToInt32(row.GetCell(j).NumericCellValue);
                                    break;
                                case 12:
                                    detalle.MontoPagado = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 13:
                                    detalle.ImporteDeuda = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 14:
                                    detalle.DeudaPendiente = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 15:
                                    detalle.NumeroTelefonoAntiguo = CellValue;
                                    break;
                                case 16:
                                    detalle.NumeroTelefonoActual = CellValue;
                                    break;
                                case 17:
                                    detalle.SegundoContacto = CellValue;
                                    break;
                                case 18:
                                    detalle.NumeroTelefonoSegundoContacto = CellValue;
                                    break;
                                case 19:
                                    detalle.MarcaCelular = CellValue;
                                    break;
                                case 20:
                                    detalle.ModeloCelular = CellValue;
                                    break;
                                case 21:
                                    detalle.PrecioConIva = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 22:
                                    detalle.PrimerPagoCelular = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 23:
                                    detalle.MontoFinanciado = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 24:
                                    detalle.PlanDePagoMontoAdeudado = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 25:
                                    detalle.MontoAdeudado = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 26:
                                    detalle.NombreTienda = CellValue;
                                    break;
                                case 27:
                                    detalle.EmpleadoVentas = CellValue;
                                    break;
                                case 28:
                                    detalle.CorreoCliente = CellValue;
                                    break;
                            }

                        }
                    }

                    result.Add(detalle);
                }
            }
            return result;

        }

        public List<CreLesPagoCargaDetalle> LeerDetalleCarga(string xlFile, LesPagoTipoOperacion TipoOperacion)
        {
            List<CreLesPagoCargaDetalle> result = new List<CreLesPagoCargaDetalle>();
            switch (TipoOperacion)
            {
                case LesPagoTipoOperacion.Venta:
                    result = LeerDetalleCargaVenta(xlFile);
                    break;
                case LesPagoTipoOperacion.Pagos:
                    result = LeerDetalleCargaPagos(xlFile);
                    break;
            }
            return result;

        }

        public List<CreLesPagoCargaDetalle> LeerDetalleCargaV2(string xlFile, LesPagoTipoOperacion TipoOperacion)
        {
            List<CreLesPagoCargaDetalle> result = new List<CreLesPagoCargaDetalle>();
            switch (TipoOperacion)
            {
                case LesPagoTipoOperacion.Venta:
                    result = LeerDetalleV2(xlFile, TipoOperacion);
                    break;
                case LesPagoTipoOperacion.Pagos:
                    result = LeerDetalleCargaPagos(xlFile);
                    break;
            }
            return result;

        }

        public List<CreLesPagoCargaDetalle> LeerDetalleCargaVenta(string xlFile)
        {
            ISheet sheet;
            List<CreLesPagoCargaDetalle> result = new List<CreLesPagoCargaDetalle>();
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    CreLesPagoCargaDetalle detalle = new CreLesPagoCargaDetalle();
                    detalle.Estado = string.Empty;
                    detalle.Ciudad = string.Empty;
                    detalle.Colonia = string.Empty;
                    detalle.CodigoPostal = string.Empty;
                    detalle.CantidadVencida = 0;
                    detalle.DiasRetraso = 0;
                    detalle.CantidadVencida = 0;
                    detalle.PlazosPagados = 0 ;
                    detalle.CantidadVencida = 0;
                    detalle.SegundoContacto = string.Empty;
                    detalle.NumeroTelefonoSegundoContacto = string.Empty;
                    detalle.MarcaCelular = string.Empty;
                    detalle.CorreoCliente = string.Empty;


                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {

                        if (row.GetCell(j) != null)
                        {
                            string CellValue = ValidateText(row.GetCell(j));

                            switch (j)
                            {
                                case 2:
                                    detalle.NumeroPedido = CellValue;
                                    break;
                                case 17:
                                    detalle.TiempoPedido = ValidateDate(row.GetCell(j));
                                    break;
                                case 1:
                                    detalle.NombreCliente = CellValue;
                                    break;
                                case 18:
                                    detalle.Imei = CellValue;
                                    break;
                                case 5:
                                    detalle.IdDispositivo = CellValue;
                                    break;
                                case 11:
                                    detalle.MontoPagado = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 12:
                                    detalle.DeudaPendiente = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 3:
                                    detalle.NumeroTelefonoAntiguo = CellValue;
                                    break;
                                case 4:
                                    detalle.NumeroTelefonoActual = CellValue;
                                    break;
                                case 6:
                                    detalle.ModeloCelular = CellValue;
                                    break;
                                case 7:
                                    detalle.PrecioConIva = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 8:
                                    detalle.PrimerPagoCelular = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 9:
                                    detalle.MontoFinanciado = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 14:
                                    detalle.PlanDePagoMontoAdeudado = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 13:
                                    detalle.ImporteDeuda = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    detalle.MontoAdeudado = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 19:
                                    detalle.NombreTienda = CellValue;
                                    break;
                                case 20:
                                    detalle.EmpleadoVentas = CellValue;
                                    break;
                            }

                        }
                    }

                    result.Add(detalle);
                }
            }
            return result;

        }

        public List<CreLesPagoCargaDetalle> LeerDetalleV2(string xlFile, LesPagoTipoOperacion TipoOperacion)
        {
            ISheet sheet;
            var config = Helpers.Credit.CreditParams.ParamValueString("FacturacionLesPago", TipoOperacion.ToString());
            var validacionesVM = JsonConvert.DeserializeObject<List<PropertyMapVM>>(config);

            List<CreLesPagoCargaDetalle> result = new List<CreLesPagoCargaDetalle>();
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    CreLesPagoCargaDetalle detalle = new CreLesPagoCargaDetalle();

                    foreach (var validacion in validacionesVM.Where(a => a.Source != null).ToList())
                    {
                        var _name = validacion.Name;
                        var _type = validacion.Type;

                        var property = detalle.GetType().GetProperty(_name);
                        if (property != null)
                        {
                            string CellValue = string.Empty;

                            int ColumnnIndex = GetColumnIndexFromLetter(validacion.Source);
                            if (row.GetCell(ColumnnIndex) != null)
                            {
                                CellValue = ValidateText(row.GetCell(ColumnnIndex));
                                switch (_type)
                                {
                                    case "DateTime":
                                        DateTime TiempPedido = ValidateDate(row.GetCell(ColumnnIndex));
                                        property.SetValue(detalle, TiempPedido, null);
                                        break;
                                    case "Int32":
                                        property.SetValue(detalle, Convert.ToInt32(CellValue), null);
                                        break;
                                    case "Decimal":
                                        property.SetValue(detalle, Convert.ToDecimal(CellValue), null);
                                        break;
                                    case "Double":
                                        property.SetValue(detalle, Convert.ToDouble(CellValue), null);
                                        break;
                                    default:
                                        property.SetValue(detalle, CellValue, null);
                                        break;
                                }
                            }

                        }

                    }

                    result.Add(detalle);
                }
            }
            return result;

        }

        public List<CreLesPagoCargaDetalle> LeerDetalleCargaVentaV2(string xlFile)
        {
            ISheet sheet;
            var config = Helpers.Credit.CreditParams.ParamValueString("FacturacionLesPago", LesPagoTipoOperacion.Venta.ToString());
            var validacionesVM = JsonConvert.DeserializeObject<List<PropertyMapVM>>(config);

            List<CreLesPagoCargaDetalle> result = new List<CreLesPagoCargaDetalle>();
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    CreLesPagoCargaDetalle detalle = new CreLesPagoCargaDetalle();

                    foreach (var validacion in validacionesVM.Where(a=>a.Source != null).ToList())
                    {
                        var _name = validacion.Name;
                        var _type = validacion.Type;

                        var property = detalle.GetType().GetProperty(_name);
                        if (property != null)
                        {
                            string CellValue = string.Empty;

                            int ColumnnIndex = GetColumnIndexFromLetter(validacion.Source);
                            if (row.GetCell(ColumnnIndex) != null)
                            {
                                CellValue = ValidateText(row.GetCell(ColumnnIndex));
                                switch (_type)
                                {
                                    case "DateTime":
                                        DateTime TiempPedido = ValidateDate(row.GetCell(ColumnnIndex));
                                        property.SetValue(detalle, TiempPedido, null);
                                        break;
                                    case "Int32":
                                        property.SetValue(detalle, Convert.ToInt32(CellValue), null);
                                        break;
                                    case "Decimal":
                                        property.SetValue(detalle, Convert.ToDecimal(CellValue), null);
                                        break;
                                    case "Double":
                                        property.SetValue(detalle, Convert.ToDouble(CellValue), null);
                                        break;
                                    default:
                                        property.SetValue(detalle, CellValue, null);
                                        break;
                                }
                            }

                        }

                    }

                    result.Add(detalle);
                }
            }
            return result;

        }

        public List<CreLesPagoCargaDetalle> LeerDetalleCargaPagos(string xlFile)
        {
            ISheet sheet;
            List<CreLesPagoCargaDetalle> result = new List<CreLesPagoCargaDetalle>();
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    CreLesPagoCargaDetalle detalle = new CreLesPagoCargaDetalle();
                    detalle.Estado = string.Empty;
                    detalle.Ciudad = string.Empty;
                    detalle.Colonia = string.Empty;
                    detalle.CodigoPostal = string.Empty;
                    detalle.CantidadVencida = 0;
                    detalle.DiasRetraso = 0;
                    detalle.CantidadVencida = 0;
                    detalle.PlazosPagados = 0;
                    detalle.CantidadVencida = 0;
                    detalle.SegundoContacto = string.Empty;
                    detalle.NumeroTelefonoSegundoContacto = string.Empty;
                    detalle.MarcaCelular = string.Empty;
                    detalle.CorreoCliente = string.Empty;
                    detalle.IdDispositivo = string.Empty;
                    detalle.DeudaPendiente = 0;
                    detalle.ModeloCelular = string.Empty;
                    detalle.PrecioConIva = 0;
                    detalle.PrimerPagoCelular = 0;
                    detalle.MontoFinanciado = 0;
                    detalle.PlanDePagoMontoAdeudado = 0;
                    detalle.ImporteDeuda = 0;
                    detalle.MontoAdeudado = 0;

                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {

                        if (row.GetCell(j) != null)
                        {
                            string CellValue = ValidateText(row.GetCell(j));

                            switch (j)
                            {
                                case 0:
                                    detalle.NumeroPedido = CellValue;
                                    break;
                                case 3:
                                    detalle.TiempoPedido = ValidateDate(row.GetCell(j));
                                    break;
                                case 5:
                                    detalle.NombreCliente = CellValue;
                                    break;
                                case 1:
                                    detalle.Imei = CellValue;
                                    break;
                                case 4:
                                    detalle.MontoPagado = Convert.ToDecimal(row.GetCell(j).NumericCellValue);
                                    break;
                                case 11:
                                    detalle.NombreTienda = CellValue;
                                    break;
                                case 12:
                                    detalle.EmpleadoVentas = CellValue;
                                    break;
                            }

                        }
                    }

                    result.Add(detalle);
                }
            }
            return result;

        }

        public CreLesPagoValidarCargaVM ValidarArchivoExcel(string xlFile, LesPagoTipoOperacion TipoOperacion)
        {

            CreLesPagoValidarCargaVM result = new CreLesPagoValidarCargaVM { Success = true, FileName = xlFile };

            DataTable dtTable = new DataTable(TablaDestino);
            var validaciones = Validaciones(TipoOperacion);

            ISheet sheet;
            List<string> rowList = new List<string>();
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int j = 0; j < cellCount; j++)
                {
                    ICell cell = headerRow.GetCell(j);
                    if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                    {
                        string ColumnName = cell.ToString();
                        ColumnName = ColumnName.ToLower();
                        ColumnName = ColumnName.Replace("/", "_");
                        ColumnName = ColumnName.Replace("á", "a");
                        ColumnName = ColumnName.Replace("é", "e");
                        ColumnName = ColumnName.Replace("í", "i");
                        ColumnName = ColumnName.Replace("ó", "o");
                        ColumnName = ColumnName.Replace("ú", "u");
                        ColumnName = ColumnName.Replace("ñ", "n");
                        ColumnName = ColumnName.Replace(" ", string.Empty);

                        dtTable.Columns.Add(ColumnName);
                    }
                }
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;
                    bool ok = true;
                    if (TipoOperacion == LesPagoTipoOperacion.Venta)
                    {
                        if (YaExisteRegistroVenta(row.GetCell(2).ToString())) // Columna C del layout (NumeroPedido)
                        {
                            ok = false;
                            result.Success = false;
                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                            {
                                ErrorLine = (i + 1),
                                ErrorColumn = "C",
                                DataType = "ValorRepetido",
                                RawData = row.GetCell(0).ToString()
                            });
                            result.TotalLines = result.ErrorLines.Count();
                        }
                    }

                    if (TipoOperacion == LesPagoTipoOperacion.Pagos)
                    {
                        if (YaExisteRegistroPago(row.GetCell(0).ToString(), row.GetCell(3).ToString())) // Columna A (NumeroPedido) y D (TiempoPedido) del layout
                        {
                            ok = false;
                            result.Success = false;
                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                            {
                                ErrorLine = (i + 1),
                                ErrorColumn = "A, D",
                                DataType = "ValorRepetido",
                                RawData = row.GetCell(0).ToString() + ", " + row.GetCell(1).ToString()
                            });
                            result.TotalLines = result.ErrorLines.Count();
                        }
                    }

                    var ValidacionColumna = ParametroValidacion("LesPago" + TipoOperacion.ToString() + "IMEI");
                    if (ValidacionColumna != null)
                    {
                        int ColumnaIMEI = ValidacionColumna.Idx;

                        if (!ValidarIMEI(row.GetCell(ColumnaIMEI).ToString()))
                        {
                            ok = false;
                            result.Success = false;
                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                            {
                                ErrorLine = (i + 1),
                                ErrorColumn = ValidacionColumna.Columna,
                                DataType = "LongitudIMEI",
                                RawData = row.GetCell(ColumnaIMEI).ToString()
                            });
                            result.TotalLines = result.ErrorLines.Count();
                        }


                    }


                    if (!ok) continue;

                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {
                        if (row.GetCell(j) != null)
                        {
                            string TestValue = row.GetCell(j).ToString();
                            var validacion = validaciones.FirstOrDefault(a => a.Idx == j);
                            if (validacion != null)
                            {
                                ok = true;
                                switch (validacion.TipoValidacion)
                                {
                                    case ValidacionTipoColumna.NoVacio:
                                        ok = !string.IsNullOrEmpty(TestValue);
                                        break;
                                    case ValidacionTipoColumna.Entero:
                                        ok = int.TryParse(TestValue, out int IntResult);
                                        break;
                                    case ValidacionTipoColumna.Decimal:
                                        ok = decimal.TryParse(TestValue, out decimal DecimalResult);
                                        break;
                                    case ValidacionTipoColumna.Fecha:
                                        ok = DateTime.TryParse(TestValue, out DateTime DateTimeResult);
                                        break;
                                    default:
                                        ok = true;
                                        break;
                                }
                                if (ok)
                                {
                                    rowList.Add(TestValue);
                                }
                                else
                                {
                                    result.Success = false;
                                    result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                    {
                                        ErrorLine = (i + 1),
                                        ErrorColumn = validacion.Columna,
                                        DataType = validacion.TipoValidacion.ToString(),
                                        RawData = TestValue.Length == 0 ? "Valor Vacío" : TestValue
                                    });
                                    result.TotalLines = result.ErrorLines.Count();
                                }
                            }
                            else
                            {
                                rowList.Add(TestValue);
                            }

                        }
                    }

                    if (rowList.Count > 0)
                        dtTable.Rows.Add(rowList.ToArray());

                    rowList.Clear();
                }
            }
            if (result.Success)
            {
                result.DataTable = dtTable;
                result.TotalLines = dtTable.Rows.Count;
            }
            return result;

        }

        public CreLesPagoValidarCargaVM ValidarDatos(string xlFile, LesPagoTipoOperacion TipoOperacion)
        {

            CreLesPagoValidarCargaVM result = new CreLesPagoValidarCargaVM { Success = true, FileName = xlFile };

            DataTable dtTable = new DataTable(TablaDestino);

            var config = Helpers.Credit.CreditParams.ParamValueString("FacturacionLesPago", TipoOperacion.ToString());
            var Mapper = JsonConvert.DeserializeObject<List<PropertyMapVM>>(config);


            ISheet sheet;
            List<string> rowList = new List<string>();
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int j = 0; j < cellCount; j++)
                {
                    ICell cell = headerRow.GetCell(j);
                    if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                    {
                        string ColumnName = cell.ToString();
                        ColumnName = ColumnName.ToLower();
                        ColumnName = ColumnName.Replace("/", "_");
                        ColumnName = ColumnName.Replace("á", "a");
                        ColumnName = ColumnName.Replace("é", "e");
                        ColumnName = ColumnName.Replace("í", "i");
                        ColumnName = ColumnName.Replace("ó", "o");
                        ColumnName = ColumnName.Replace("ú", "u");
                        ColumnName = ColumnName.Replace("ñ", "n");
                        ColumnName = ColumnName.Replace(" ", string.Empty);

                        dtTable.Columns.Add(ColumnName);
                    }
                }
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;
                    bool ok = true;

                    string CellValue = string.Empty;

                    foreach (var validacion in Mapper.Where(a => a.Source != null).ToList())
                    {
                        var _name = validacion.Name;
                        var _type = validacion.Type;

                        int ColumnnIndex = GetColumnIndexFromLetter(validacion.Source);

                        if (validacion.Required)
                        {
                            CellValue = ValidateText(row.GetCell(ColumnnIndex));
                            if (string.IsNullOrEmpty(CellValue))
                            {
                                ok = false;
                                result.Success = false;
                                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                {
                                    ErrorLine = (i + 1),
                                    ErrorColumn = validacion.Source,
                                    DataType = "DatoRequerido",
                                    RawData = CellValue
                                });
                                result.TotalLines = result.ErrorLines.Count();
                            } else
                            {
                                switch(validacion.Type)
                                {
                                    case "DateTime":
                                        try
                                        {
                                            DateTime dt = ValidateDate(row.GetCell(ColumnnIndex));
                                        }
                                        catch 
                                        {
                                            ok = false;
                                            result.Success = false;
                                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                            {
                                                ErrorLine = (i + 1),
                                                ErrorColumn = validacion.Source,
                                                DataType = "FormatoFechaInválido",
                                                RawData = CellValue
                                            });
                                            result.TotalLines = result.ErrorLines.Count();
                                        }
                                        break;
                                    case "Int32":
                                        int intTest;
                                        if (string.IsNullOrEmpty(CellValue))
                                        {
                                            ok = false;
                                            result.Success = false;
                                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                            {
                                                ErrorLine = (i + 1),
                                                ErrorColumn = validacion.Source,
                                                DataType = "ValorInválido",
                                                RawData = CellValue
                                            });
                                            result.TotalLines = result.ErrorLines.Count();
                                        }
                                        if (ok)
                                        {
                                            if (!Int32.TryParse(CellValue, out intTest))
                                            {
                                                ok = false;
                                                result.Success = false;
                                                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                                {
                                                    ErrorLine = (i + 1),
                                                    ErrorColumn = validacion.Source,
                                                    DataType = "ValorInválido",
                                                    RawData = CellValue
                                                });
                                                result.TotalLines = result.ErrorLines.Count();

                                            }
                                        }
                                        break;
                                    case "Decimal":
                                        decimal decTest;
                                        if (string.IsNullOrEmpty(CellValue))
                                        {
                                            ok = false;
                                            result.Success = false;
                                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                            {
                                                ErrorLine = (i + 1),
                                                ErrorColumn = validacion.Source,
                                                DataType = "ValorInválido",
                                                RawData = CellValue
                                            });
                                            result.TotalLines = result.ErrorLines.Count();
                                        }
                                        if (ok)
                                        {
                                            if (!Decimal.TryParse(CellValue, out decTest))
                                            {
                                                ok = false;
                                                result.Success = false;
                                                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                                {
                                                    ErrorLine = (i + 1),
                                                    ErrorColumn = validacion.Source,
                                                    DataType = "ValorInválido",
                                                    RawData = CellValue
                                                });
                                                result.TotalLines = result.ErrorLines.Count();
                                            }
                                        }
                                        break;
                                    case "Double":
                                        double dblTest;
                                        if (string.IsNullOrEmpty(CellValue))
                                        {
                                            ok = false;
                                            result.Success = false;
                                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                            {
                                                ErrorLine = (i + 1),
                                                ErrorColumn = validacion.Source,
                                                DataType = "ValorInválido",
                                                RawData = CellValue
                                            });
                                            result.TotalLines = result.ErrorLines.Count();
                                        }
                                        if (ok)
                                        {
                                            if (!Double.TryParse(CellValue, out dblTest))
                                            {
                                                ok = false;
                                                result.Success = false;
                                                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                                {
                                                    ErrorLine = (i + 1),
                                                    ErrorColumn = validacion.Source,
                                                    DataType = "ValorInválido",
                                                    RawData = CellValue
                                                });
                                                result.TotalLines = result.ErrorLines.Count();
                                            }
                                        }
                                        break;
                                    default:
                                        break;

                                }
                            }

                        }

                    }

                    if (!ok) continue;

                    if (TipoOperacion == LesPagoTipoOperacion.Venta)
                    {
                        var ParametroValidacion = Mapper.Where(a => a.DefaultValue == "ValorUnico").FirstOrDefault();
                        if (ParametroValidacion != null)
                        {
                            if (YaExisteRegistroVenta(row.GetCell(GetColumnIndexFromLetter(ParametroValidacion.Source)).ToString()))
                            {
                                ok = false;
                                result.Success = false;
                                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                {
                                    ErrorLine = (i + 1),
                                    ErrorColumn = ParametroValidacion.Source,
                                    DataType = "ValorRepetido",
                                    RawData = row.GetCell(0).ToString()
                                });
                                result.TotalLines = result.ErrorLines.Count();
                            }

                        }

                    }

                    if (TipoOperacion == LesPagoTipoOperacion.Pagos)
                    {
                        var ParametroValidacion = Mapper.Where(a => a.DefaultValue == "RegistroVentaPrevia").FirstOrDefault();

                        if (YaExisteRegistroPago(row.GetCell(GetColumnIndexFromLetter(ParametroValidacion.Source)).ToString(), row.GetCell(GetColumnIndexFromLetter(ParametroValidacion.Min)).ToString()))
                        {
                            ok = false;
                            result.Success = false;
                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                            {
                                ErrorLine = (i + 1),
                                ErrorColumn = $"{ParametroValidacion.Source}, {ParametroValidacion.Min}",
                                DataType = "ValorRepetido",
                                RawData = row.GetCell(0).ToString() + ", " + row.GetCell(1).ToString()
                            });
                            result.TotalLines = result.ErrorLines.Count();
                        }
                    }

                    var ValidacionColumna = Mapper.Where(a => a.Name.ToUpper() == "IMEI").FirstOrDefault();

                    if (ValidacionColumna != null)
                    {
                        int ColumnaIMEI = GetColumnIndexFromLetter(ValidacionColumna.Source);
                        string IMEI = row.GetCell(ColumnaIMEI).ToString();

                        int minimo = Convert.ToInt32(ValidacionColumna.Min);
                        int maximo = Convert.ToInt32(ValidacionColumna.Max);
                        bool IMEIValido = IMEI.Length >= minimo && IMEI.Length <= maximo;

                        if (!IMEIValido)
                        {
                            ok = false;
                            result.Success = false;
                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                            {
                                ErrorLine = (i + 1),
                                ErrorColumn = ValidacionColumna.Source,
                                DataType = "LongitudIMEI",
                                RawData = row.GetCell(ColumnaIMEI).ToString()
                            });
                            result.TotalLines = result.ErrorLines.Count();
                        }


                    }

                    if (!ok) continue;

                    if (ok)
                    {
                        rowList.Add(CellValue);
                    }


                    if (rowList.Count > 0)
                        dtTable.Rows.Add(rowList.ToArray());

                    rowList.Clear();
                }
            }
            if (result.Success)
            {
                result.DataTable = dtTable;
                result.TotalLines = dtTable.Rows.Count;
            }
            return result;

        }

        public CreLesPagoValidarCargaVM ValidarDatosV2(string xlFile, LesPagoTipoOperacion TipoOperacion)
        {

            CreLesPagoValidarCargaVM result = new CreLesPagoValidarCargaVM { DataTable = null, Success = true, FileName = xlFile, TotalLines = 0 };

            var config = Helpers.Credit.CreditParams.ParamValueString("FacturacionLesPago", TipoOperacion.ToString());
            var Mapper = JsonConvert.DeserializeObject<List<PropertyMapVM>>(config);

            ISheet sheet;

            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);

                    if (row == null) continue;

                    var ValidacionLinea = ValidarLinea(row, i, Mapper);

                    if (!ValidacionLinea.Success)
                    {
                        result.Success = false;
                        foreach (var error in ValidacionLinea.ErrorLines)
                            result.ErrorLines.Add(error);

                    }

                    bool ok = ValidacionLinea.Success;

                    if (!ok) continue;

                    string CellValue = string.Empty;

                    if (TipoOperacion == LesPagoTipoOperacion.Venta)
                    {
                        var ParametroValidacion = Mapper.Where(a => a.DefaultValue == "ValorUnico").FirstOrDefault();
                        if (ParametroValidacion != null)
                        {
                            int ColumnIndex = GetColumnIndexFromLetter(ParametroValidacion.Source);
                            if (YaExisteRegistroVenta(row.GetCell(ColumnIndex).ToString()))
                            {
                                ok = false;
                                result.Success = false;
                                result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                {
                                    ErrorLine = (i + 1),
                                    ErrorColumn = ParametroValidacion.Source,
                                    DataType = "ValorRepetido",
                                    RawData = row.GetCell(ColumnIndex).ToString()
                                });
                                result.TotalLines = result.ErrorLines.Count();
                            }

                        }

                    }

                    if (TipoOperacion == LesPagoTipoOperacion.Pagos)
                    {
                        var ParametroValidacion = Mapper.Where(a => a.DefaultValue == "RegistroVentaPrevia").FirstOrDefault();
                        int ColumnIndex1 = GetColumnIndexFromLetter(ParametroValidacion.Source);
                        int ColumnIndex2 = GetColumnIndexFromLetter(ParametroValidacion.Min);
                        if (YaExisteRegistroPago(row.GetCell(ColumnIndex1).ToString(), row.GetCell(ColumnIndex2).ToString()))
                        {
                            ok = false;
                            result.Success = false;
                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                            {
                                ErrorLine = (i + 1),
                                ErrorColumn = $"{ParametroValidacion.Source}, {ParametroValidacion.Min}",
                                DataType = "ValorRepetido",
                                RawData = row.GetCell(ColumnIndex1).ToString() + ", " + row.GetCell(ColumnIndex2).ToString()
                            });
                            result.TotalLines = result.ErrorLines.Count();
                        }
                    }

                    var ValidacionColumna = Mapper.Where(a => a.Name.ToUpper() == "IMEI").FirstOrDefault();

                    if (ValidacionColumna != null)
                    {
                        int ColumnaIMEI = GetColumnIndexFromLetter(ValidacionColumna.Source);
                        string IMEI = row.GetCell(ColumnaIMEI).ToString();

                        int minimo = Convert.ToInt32(ValidacionColumna.Min);
                        int maximo = Convert.ToInt32(ValidacionColumna.Max);
                        bool IMEIValido = IMEI.Length >= minimo && IMEI.Length <= maximo;

                        if (!IMEIValido)
                        {
                            ok = false;
                            result.Success = false;
                            result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                            {
                                ErrorLine = (i + 1),
                                ErrorColumn = ValidacionColumna.Source,
                                DataType = "LongitudIMEI",
                                RawData = row.GetCell(ColumnaIMEI).ToString()
                            });
                            result.TotalLines = result.ErrorLines.Count();
                        }
                    }

                    if (!ok) continue;

                    if (ok)
                    {
                        result.TotalLines++;
                    }

                }
            }
            return result;

        }

        public CreLesPagoValidarCargaVM ValidarVentasExistentes(string xlFile)
        {
            ISheet sheet;
            CreLesPagoValidarCargaVM result = new CreLesPagoValidarCargaVM { Success = true, FileName = xlFile };
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    if (!VentaFacturada(row.GetCell(0).ToString()))
                    {
                        result.Success = false;
                        result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                        {
                            ErrorLine = (i + 1),
                            ErrorColumn = "A",
                            DataType = "FacturaVentaNoExiste",
                            RawData = row.GetCell(0).ToString()
                        });
                        result.TotalLines = result.ErrorLines.Count();
                    }

                }
            }

            return result;
        }

        public CreLesPagoValidarCargaVM ValidarExistaVentaPrevia(string xlFile)
        {
            ISheet sheet;
            var config = Helpers.Credit.CreditParams.ParamValueString("FacturacionLesPago", LesPagoTipoOperacion.Pagos.ToString());
            var validacionesVM = JsonConvert.DeserializeObject<List<PropertyMapVM>>(config);
            var ParametroVentaPrevia = validacionesVM.Where(a => a.DefaultValue == "RegistroVentaPrevia").FirstOrDefault();
            CreLesPagoValidarCargaVM result = new CreLesPagoValidarCargaVM { Success = true, FileName = xlFile };
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    if (!VentaFacturada(row.GetCell(GetColumnIndexFromLetter(ParametroVentaPrevia.Source)).ToString()))
                    {
                        result.Success = false;
                        result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                        {
                            ErrorLine = (i + 1),
                            ErrorColumn = ParametroVentaPrevia.Source,
                            DataType = "FacturaVentaNoExiste",
                            RawData = row.GetCell(0).ToString()
                        });
                        result.TotalLines = result.ErrorLines.Count();
                    }

                }
            }

            return result;
        }

        public string ReadExcel(string xlFile)
        {

            if (string.IsNullOrEmpty(xlFile))
                return string.Empty;

            DataTable dtTable = new DataTable();
            List<string> rowList = new List<string>();
            ISheet sheet;
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int j = 0; j < cellCount; j++)
                {
                    ICell cell = headerRow.GetCell(j);
                    if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                    {
                        dtTable.Columns.Add(cell.ToString());
                    }
                }
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;
                    if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;
                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {
                        if (row.GetCell(j) != null)
                        {
                            if (!string.IsNullOrEmpty(row.GetCell(j).ToString()) && !string.IsNullOrWhiteSpace(row.GetCell(j).ToString()))
                            {
                                rowList.Add(row.GetCell(j).ToString());
                            }
                        }
                    }
                    if (rowList.Count > 0)
                        dtTable.Rows.Add(rowList.ToArray());
                    rowList.Clear();
                }
            }
            return JsonConvert.SerializeObject(dtTable);
        }

        public ActionResult Invoices()
        {
            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.AreaName = "Credit";
            ViewBag.ActionName = "Invoices";
            ViewBag.ControllerName = "LesPago";

            return View(_CreditInvoiceService.GetInvoices(DateStart, DateEnd, CreCompanyInvoice.LesPago));

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Invoices(DateTime? DateStart, DateTime? DateEnd)
        {
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(_CreditInvoiceService.GetInvoices(DateStart.Value, DateEnd.Value, CreCompanyInvoice.LesPago));

        }

        public ActionResult Config(LesPagoTipoOperacion? TipoOperacion)
        {
            List<PropertyMapVM> vm = null;

            if (TipoOperacion != null)
            {
                var config = Helpers.Credit.CreditParams.ParamValueString("FacturacionLesPago", TipoOperacion.ToString());

                if (string.IsNullOrEmpty(config) || config=="null")
                {
                    vm = new List<PropertyMapVM>();

                    CreLesPagoCargaDetalle data = new CreLesPagoCargaDetalle();

                    foreach (var ClassProperty in data.GetType().GetProperties())
                    {
                        string DefaultValue = string.Empty;
                        switch (ClassProperty.PropertyType.Name)
                        {
                            case "Int32":
                            case "Double":
                            case "Decimal":
                                DefaultValue = "0";
                                break;
                            case "DateTime":
                                DateTime dt = DateTime.Now;
                                DefaultValue = dt.ToString("yyyy-MM-dd");
                                break;
                        }
                        var property = new PropertyMapVM
                        {
                            Name = ClassProperty.Name,
                            Type = ClassProperty.PropertyType.Name,
                            DefaultValue = DefaultValue,
                        };
                        vm.Add(property);
                    }
                } else
                {
                    vm = JsonConvert.DeserializeObject<List<PropertyMapVM>>(config);
                }
            }

            ViewBag.TipoOperacion = TipoOperacion;

            return View(vm);

        }

        [HttpPost]
        public ActionResult Config(LesPagoTipoOperacion TipoOperacion, HttpPostedFileBase ArchivoExcel)
        {
            ViewBag.Error = string.Empty;
            ViewBag.NombreArchivo = string.Empty;
            var columns = new List<ExcelColumnVM>();
            List<PropertyMapVM> vm = GetProperties(TipoOperacion);

            try
            {
                CreLesPagoValidarCargaVM result = new CreLesPagoValidarCargaVM();

                if (ArchivoExcel is null || Path.GetFileName(ArchivoExcel.FileName).Length == 0)
                {
                    result.Success = false;
                    result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                    {
                        ErrorLine = 0,
                        RawData = SinArchivo
                    });
                }

                var NombreArchivo = Path.GetFileName(ArchivoExcel.FileName);

                if (!ExtensionesValidas(NombreArchivo))
                {
                    result.Success = false;
                    result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                    {
                        ErrorLine = 0,
                        RawData = FormatoInvalido
                    });
                }

                ViewBag.NombreArchivo = NombreArchivo;

                var xlFile = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
                ArchivoExcel.SaveAs(xlFile);

                ISheet sheet;
                List<string> rowList = new List<string>();
                using (var stream = new FileStream(xlFile, FileMode.Open))
                {
                    stream.Position = 0;
                    XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                    sheet = xssWorkbook.GetSheetAt(0);
                    IRow headerRow = sheet.GetRow(0);

                    int r = sheet.FirstRowNum;
                    int cellCount = headerRow.LastCellNum;

                    IRow row = sheet.GetRow(r);
                    if (row != null)
                    {
                        for (int c = row.FirstCellNum; c < cellCount; c++)
                        {
                            if (row.GetCell(c) == null)
                                break;

                            var i = c + 65;
                            char charValue = (char)i;

                            columns.Add(new ExcelColumnVM { Id = c, Column = charValue.ToString(), Value = row.GetCell(c).ToString() });
                        }
                    }
                }
                ViewBag.NombreArchivo = NombreArchivo;

            }
            catch(Exception ex) { ViewBag.Error = ex.Message; vm = null; }

            ViewBag.Columns = columns;
            ViewBag.TipoOperacion = TipoOperacion;

            return View(vm);

        }

        public ActionResult SaveConfig(List<PropertyMapVM> vm, string TipoOperacion)
        {
            LesPagoTipoOperacion e = (LesPagoTipoOperacion)Enum.Parse(typeof(LesPagoTipoOperacion), TipoOperacion.ToString());
            ViewBag.TipoOperacion = e; var json = JsonConvert.SerializeObject(vm);
            if (Helpers.Credit.CreditParams.SetParam("FacturacionLesPago", e.ToString(), json))
                return RedirectToAction("Config");

            return View("Config", vm);
        }

        private List<PropertyMapVM> GetProperties(LesPagoTipoOperacion TipoOperacion)
        {
            List<PropertyMapVM> vm = null;

            var config = Helpers.Credit.CreditParams.ParamValueString("FacturacionLesPago", TipoOperacion.ToString());

            if (string.IsNullOrEmpty(config) || config == "null")
            {
                vm = new List<PropertyMapVM>();

                CreLesPagoCargaDetalle data = new CreLesPagoCargaDetalle();

                foreach (var ClassProperty in data.GetType().GetProperties())
                {
                    string DefaultValue = string.Empty;
                    switch (ClassProperty.PropertyType.Name)
                    {
                        case "Int32":
                        case "Double":
                        case "Decimal":
                            DefaultValue = "0";
                            break;
                        case "DateTime":
                            DateTime dt = DateTime.Now;
                            DefaultValue = dt.ToString("yyyy-MM-dd");
                            break;
                    }
                    var property = new PropertyMapVM
                    {
                        Name = ClassProperty.Name,
                        Type = ClassProperty.PropertyType.Name,
                        DefaultValue = DefaultValue,
                    };
                    vm.Add(property);
                }
            }
            else
            {
                vm = JsonConvert.DeserializeObject<List<PropertyMapVM>>(config);
            }

            return vm;
        }

        private void RevisarFacturasPendientes()
        {
            var Id = _CreLesPagoCargaRepository.All.AsNoTracking().Where(a => a.Estatus == LesPagoEstatus.SolicitudEnviada).Select(a => a.Id).ToList();
            var UUID = _CreFacturacionSolicitudRepository.All.AsNoTracking().Where(a => Id.Contains(a.CargaId_FK.Value) && a.UUID != null).Select(a => a.UUID).ToList();
            _CreditInvoiceService.ActualizarRegistros(UUID);
        }

        private List<CreValidacionColumnaVM> Validaciones()
        {
            List<CreValidacionColumnaVM> validaciones = new List<CreValidacionColumnaVM>();
            var Columnas = _ValidacionColumnaService.LeerValidaciones("LesPago");
            foreach (var columna in Columnas)
            {
                CreValidacionColumnaVM CreValidacionColumna = new CreValidacionColumnaVM(columna);
                CreValidacionColumna.Idx = GetColumnIndexFromLetter(CreValidacionColumna.Columna);
                validaciones.Add(CreValidacionColumna);
            }
            return validaciones;
        }

        private List<CreValidacionColumnaVM> Validaciones(LesPagoTipoOperacion TipoOperacion)
        {
            List<CreValidacionColumnaVM> validaciones = new List<CreValidacionColumnaVM>();
            var Columnas = _ValidacionColumnaService.LeerValidaciones($"LesPago{TipoOperacion}");
            foreach (var columna in Columnas)
            {
                CreValidacionColumnaVM CreValidacionColumna = new CreValidacionColumnaVM(columna);
                CreValidacionColumna.Idx = GetColumnIndexFromLetter(CreValidacionColumna.Columna);
                validaciones.Add(CreValidacionColumna);
            }
            return validaciones;
        }

        private CreValidacionColumnaVM ParametroValidacion(string Contexto)
        {
            var columna = _ValidacionColumnaService.LeerValidacionPorContexto(Contexto);
            if (columna != null)
            {
                CreValidacionColumnaVM vm = new CreValidacionColumnaVM(columna);
                vm.Idx = GetColumnIndexFromLetter(vm.Columna);
                return vm;
            }

            return null;

        }

        private int GetColumnIndexFromLetter(string columnLetter)
        {
            int columnIndex = 0;
            for (int i = 0; i < columnLetter.Length; i++)
            {
                columnIndex *= 26;
                columnIndex += (columnLetter[i] - 'A' + 1);
            }
            return columnIndex - 1; // Restamos 1 para que sea índice basado en 0
        }

        private bool ExtensionesValidas(string xlFileName)
        {
            List<string> extensiones = new List<string>();
            extensiones.Add(".xls");
            extensiones.Add(".xlsx");

            foreach (var item in extensiones)
            {
                if (xlFileName.ToLower().IndexOf(item) != -1)
                {
                    return true;
                }
            }


            return false;
        }

        private string GenerateInsertSQL(DataTable table)
        {
            StringBuilder sqlBuilder = new StringBuilder();

            foreach (DataRow row in table.Rows)
            {
                StringBuilder columns = new StringBuilder();
                StringBuilder values = new StringBuilder();

                foreach (DataColumn column in table.Columns)
                {
                    columns.Append($"[{column.ColumnName}], ");
                    values.Append($"'{row[column].ToString().Replace("'", "''")}', ");
                }

                // Remove trailing commas
                columns.Length -= 2;
                values.Length -= 2;

                sqlBuilder.AppendLine($"INSERT INTO {table.TableName} ({columns}) VALUES ({values});");
            }

            return sqlBuilder.ToString();
        }

        private List<SQLInsertStatements> InsertQueriesA(DataTable table, int BlockSize = 1000)
        {
            List<SQLInsertStatements> result = new List<SQLInsertStatements>();

            StringBuilder sqlBuilder = new StringBuilder();

            StringBuilder columns = new StringBuilder();
            foreach (DataColumn column in table.Columns)
            {
                columns.Append($"[{column.ColumnName}], ");
            }
            columns.Length -= 2;

            var SQL = new SQLInsertStatements
            {
                InsertHeader = $"INSERT INTO {table.TableName} ({columns}) VALUES "
            };
            //$"INSERT INTO {table.TableName} ({columns}) VALUES ({values});"

            int r = 0;
            StringBuilder values = new StringBuilder();
            foreach (DataRow row in table.Rows)
            {
                r++;
                values = new StringBuilder();
                foreach (DataColumn column in table.Columns)
                {
                    values.Append($"'{row[column].ToString().Replace("'", "''")}', ");
                }
                values.Length -= 2;
                if (SQL.InsertStatements.Count < BlockSize)
                {
                    SQL.InsertStatements.Add(new SQLStatement { SQL = $"({ values}) " });
                }
                if (r == BlockSize)
                {
                    r = 0;
                    values = new StringBuilder();
                    SQL = new SQLInsertStatements
                    {
                        InsertHeader = $"INSERT INTO {table.TableName} ({columns}) VALUES "
                    };
                }
            }

            return result;
        }

        private int CreateHeader(int RegistrosTotales, int TipoOperacion)
        {
            int Id = 0;
            string dt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            int CurrentUserId = 5;
            using (SqlConnection connection = new SqlConnection(ConnectionString()))
            {
                connection.Open();
                string sql = $"INSERT INTO Cre_LessPagoCarga (TipoOperacion, Estatus, RegistrosTotales, Created_Date, Created_User) VALUES ({TipoOperacion}, {(int)LesPagoEstatus.Pendiente}, {RegistrosTotales}, '{dt}', {CurrentUserId});SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    Id = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            return Id;
        }

        private void CreateDetail(List<SQLInsertStatements> Queries)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString()))
            {
                connection.Open();

                foreach (var item in Queries)
                {
                    var i = 0;
                    var itemsCount = item.InsertStatements.Count;

                    StringBuilder sqlBuilder = new StringBuilder(item.InsertHeader);
                    foreach (var sqlInsert in item.InsertStatements)
                    {
                        i++;
                        string statement = sqlInsert.SQL;
                        if (i < itemsCount)
                        {
                            statement += ", ";
                        }
                        else
                        {
                            statement += "; ";
                        }

                        sqlBuilder.Append(statement);
                    }
                    string sql = sqlBuilder.ToString().TrimEnd(',');
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }

        }

        private List<SQLInsertStatements> InsertQueries(int CargaId, DataTable table, int BatchSize = 5)
        {
            List<SQLInsertStatements> result = new List<SQLInsertStatements>();

            StringBuilder columns = new StringBuilder();
            columns.Append("idcarga, ");
            foreach (DataColumn column in table.Columns)
            {
                columns.Append($"[{column.ColumnName}], ");
            }
            columns.Length -= 2;


            for (int i = 0; i < table.Rows.Count; i += BatchSize)
            {
                var batch = table.AsEnumerable().Skip(i).Take(BatchSize);
                StringBuilder sqlBuilder = new StringBuilder($"INSERT INTO {table.TableName} ({columns}) VALUES ");
                var SQL = new SQLInsertStatements
                {
                    InsertHeader = $"INSERT INTO {table.TableName} ({columns}) VALUES "
                };


                foreach (var row in batch)
                {

                    StringBuilder values = new StringBuilder();
                    values.Append($"{CargaId},");
                    foreach (DataColumn column in table.Columns)
                    {
                        values.Append($"'{row[column].ToString().Replace("'", "''")}',");
                    }

                    string sql = values.ToString().TrimEnd(',');

                    SQL.InsertStatements.Add(new SQLStatement { SQL = $"({ sql }) " });
                }


                result.Add(SQL);
            }

            return result;
        }

        private void UpdateDetail(List<SQLInsertStatements> Queries)
        {
            string connectionString = "Data Source=DESKTOP-U2FP1FG\\SQLSTD; Initial Catalog=LesPago;Trusted_Connection = True ; MultipleActiveResultSets=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                foreach(var item in Queries)
                {
                    var i = 0;
                    var itemsCount = item.InsertStatements.Count;

                    StringBuilder sqlBuilder = new StringBuilder(item.InsertHeader);
                    foreach(var sqlInsert in item.InsertStatements)
                    {
                        i++;
                        string statement = sqlInsert.SQL;
                        if (i < itemsCount)
                        {
                            statement += ", ";
                        }
                        else
                        {
                            statement += "; ";
                        }

                        sqlBuilder.Append(statement);
                    }
                    string sql = sqlBuilder.ToString().TrimEnd(',');
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }

        }

        private string ValidateText(ICell Value)
        {
            string result = string.Empty;

            if (Value == null)
                return result;

            if (Value.CellType == CellType.Numeric)
                result = Value.NumericCellValue.ToString().Trim();
            else
                result = Value.StringCellValue.Trim();

            return result;
        }

        private DateTime ValidateDate(ICell Value)
        {

            switch(Value.CellType)
            {
                case CellType.String:
                    return Convert.ToDateTime(Value.StringCellValue);
                case CellType.Numeric:
                    return DateTime.FromOADate(Value.NumericCellValue);
            }
            return new DateTime(1970, 1, 1, 0, 0, 0);
        }

        private List<SQLInsertStatements> InsertQueries(DataTable table, int CargaId_FK, int BatchSize = BatchSize)
        {
            List<SQLInsertStatements> result = new List<SQLInsertStatements>();

            StringBuilder columns = new StringBuilder();
            foreach (DataColumn column in table.Columns)
            {
                columns.Append($"[{column.ColumnName}], ");
            }
            columns.Append("idcarga, ");
            columns.Length -= 2;


            for (int i = 0; i < table.Rows.Count; i += BatchSize)
            {
                var batch = table.AsEnumerable().Skip(i).Take(BatchSize);
                var SQL = new SQLInsertStatements
                {
                    InsertHeader = $"INSERT INTO {table.TableName} ({columns}) VALUES "
                };


                foreach (var row in batch)
                {

                    StringBuilder values = new StringBuilder();
                    foreach (DataColumn column in table.Columns)
                    {
                        values.Append($"'{row[column].ToString().Replace("'", "''")}',");
                    }
                    values.Append($"'{CargaId_FK}',");

                    string sql = values.ToString().TrimEnd(',');

                    SQL.InsertStatements.Add(new SQLStatement { SQL = $"({ sql }) " });
                }


                result.Add(SQL);
            }

            return result;
        }

        private string ConnectionString()
        {
            return System.Configuration.ConfigurationManager.ConnectionStrings["ERPConnection"].ConnectionString;
        }

        private bool YaExisteRegistroVenta(string NumeroPedido)
        {
            return _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.NumeroPedido == NumeroPedido && a.LesPagoCarga.TipoOperacion == LesPagoTipoOperacion.Venta).FirstOrDefault() != null;
        }

        private bool YaExisteRegistroPago(string NumeroPedido, string TiempoPedido)
        {
            bool result = true;
            DateTime dt = Convert.ToDateTime(TiempoPedido);
            var record = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.NumeroPedido == NumeroPedido && a.TiempoPedido == dt && a.LesPagoCarga.TipoOperacion == LesPagoTipoOperacion.Pagos).FirstOrDefault();
            if (record == null)
                return false;

            result = (dt == record.TiempoPedido);

            return result;
        }

        private bool ValidarIMEI(string IMEI)
        {
            bool result = false;
            var ParametroIMEI = Helpers.Credit.CreditParams.GetRecord("Validacion", "IMEI");
            if (ParametroIMEI != null)
            {
                int minimo = Convert.ToInt32(ParametroIMEI.ValorMinimo);
                int maximo = Convert.ToInt32(ParametroIMEI.ValorMaximo);
                result = IMEI.Length >= minimo && IMEI.Length <= maximo;
            }
            return result;
        }

        private bool VentaFacturada(string NumeroPedido)
        {

            var TypeInvoice = _TypeInvoiceRepository.All.AsNoTracking().ToList();
            var SAT_TypeDocument = _SAT_TypeDocumentRepository.All.AsNoTracking().ToList();

            int TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "SE").Id;
            int SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "I").Id;

            return _CreFacturacionSolicitudRepository.All.AsNoTracking()
                .Where(a => a.CreditoId == NumeroPedido
                            && a.TypeInvoiceId_FK == TypeInvoiceId_FK
                            && a.SAT_TypeDocumentId_FK == SAT_TypeDocumentId_FK
                            && a.Estatus == CreFacturacionEstatus.Generado)
                .FirstOrDefault() != null;
        }

        private CreLesPagoValidarCargaVM ValidarLinea(IRow row, int i, List<PropertyMapVM> Mapper)
        {

            string CellValue = string.Empty;

            CreLesPagoValidarCargaVM result = new CreLesPagoValidarCargaVM { Success = true };

            foreach (var validacion in Mapper.Where(a => a.Source != null).ToList())
            {
                var _name = validacion.Name;
                var _type = validacion.Type;

                int ColumnnIndex = GetColumnIndexFromLetter(validacion.Source);

                if (validacion.Required)
                {
                    CellValue = ValidateText(row.GetCell(ColumnnIndex));
                    if (string.IsNullOrEmpty(CellValue))
                    {
                        result.Success = false;
                        result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                        {
                            ErrorLine = (i + 1),
                            ErrorColumn = validacion.Source,
                            DataType = "DatoRequerido",
                            RawData = CellValue
                        });
                        result.TotalLines = result.ErrorLines.Count();
                    }
                    else
                    {
                        switch (validacion.Type)
                        {
                            case "DateTime":
                                try
                                {
                                    DateTime dt = ValidateDate(row.GetCell(ColumnnIndex));
                                    if (!ValorEnRangoValido(dt, validacion))
                                    {
                                        result.Success = false;
                                        result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                        {
                                            ErrorLine = (i + 1),
                                            ErrorColumn = validacion.Source,
                                            DataType = "FechaFueraDeRango",
                                            RawData = CellValue
                                        });
                                        result.TotalLines = result.ErrorLines.Count();
                                    }
                                }
                                catch
                                {
                                    result.Success = false;
                                    result.ErrorLines.Add(new CreLesPagoErrorLineaVM
                                    {
                                        ErrorLine = (i + 1),
                                        ErrorColumn = validacion.Source,
                                        DataType = "FormatoFechaInválido",
                                        RawData = CellValue
                                    });
                                    result.TotalLines = result.ErrorLines.Count();
                                }
                                break;
                            case "Int32":
                                var ResultadoValidacionInt32 = ValidarInt32(CellValue, validacion);
                                if (ResultadoValidacionInt32.ErrorLine != 0)
                                {
                                    result.Success = false;
                                    ResultadoValidacionInt32.ErrorLine = (i + 1);
                                    ResultadoValidacionInt32.ErrorColumn = validacion.Source;
                                    result.ErrorLines.Add(ResultadoValidacionInt32);
                                    result.TotalLines = result.ErrorLines.Count();
                                }
                                break;
                            case "Decimal":
                                var ResultadoValidacionDecimal = ValidarDecimal(CellValue, validacion);
                                if (ResultadoValidacionDecimal.ErrorLine != 0)
                                {
                                    result.Success = false;
                                    ResultadoValidacionDecimal.ErrorLine = (i + 1);
                                    ResultadoValidacionDecimal.ErrorColumn = validacion.Source;
                                    result.ErrorLines.Add(ResultadoValidacionDecimal);
                                    result.TotalLines = result.ErrorLines.Count();
                                }
                                break;
                            case "Double":
                                var ResultadoValidacionDouble = ValidarDouble(CellValue, validacion);
                                if (ResultadoValidacionDouble.ErrorLine != 0)
                                {
                                    result.Success = false;
                                    ResultadoValidacionDouble.ErrorLine = (i + 1);
                                    ResultadoValidacionDouble.ErrorColumn = validacion.Source;
                                    result.ErrorLines.Add(ResultadoValidacionDouble);
                                    result.TotalLines = result.ErrorLines.Count();
                                }
                                break;
                            default:
                                break;

                        }
                    }

                }

            }

            return result;
        }

        private CreLesPagoErrorLineaVM ValidarInt32(string CellValue, PropertyMapVM Property)
        {
            CreLesPagoErrorLineaVM result = new CreLesPagoErrorLineaVM {
                RawData = CellValue,
                ErrorLine = 0,
            };

            if (string.IsNullOrEmpty(CellValue))
            {
                result.ErrorLine = -1;
                result.DataType = "TipoDatoVacío";
                return result;
            }

            int Valor;
            if (!Int32.TryParse(CellValue, out Valor))
            {
                result.ErrorLine = -1;
                result.DataType = "TipoDatoNoCorresponde";
                return result;
            }

            if (!ValorEnRangoValido(Valor, Property))
            {
                result.ErrorLine = -1;
                result.DataType = "ValorFueraDeRango";
                return result;
            }
            return result;
        }

        private CreLesPagoErrorLineaVM ValidarDecimal(string CellValue, PropertyMapVM Property)
        {
            CreLesPagoErrorLineaVM result = new CreLesPagoErrorLineaVM
            {
                RawData = CellValue,
                ErrorLine = 0,
            };

            if (string.IsNullOrEmpty(CellValue))
            {
                result.ErrorLine = -1;
                result.DataType = "TipoDatoVacío";
                return result;
            }

            decimal Valor;
            if (!Decimal.TryParse(CellValue, out Valor))
            {
                result.ErrorLine = -1;
                result.DataType = "TipoDatoNoCorresponde";
                return result;
            }

            if (!ValorEnRangoValido(Valor, Property))
            {
                result.ErrorLine = -1;
                result.DataType = "ValorFueraDeRango";
                return result;
            }
            return result;
        }

        private CreLesPagoErrorLineaVM ValidarDouble(string CellValue, PropertyMapVM Property)
        {
            CreLesPagoErrorLineaVM result = new CreLesPagoErrorLineaVM
            {
                RawData = CellValue,
                ErrorLine = 0,
            };

            if (string.IsNullOrEmpty(CellValue))
            {
                result.ErrorLine = -1;
                result.DataType = "TipoDatoVacío";
                return result;
            }

            double Valor;
            if (!Double.TryParse(CellValue, out Valor))
            {
                result.ErrorLine = -1;
                result.DataType = "TipoDatoNoCorresponde";
                return result;
            }

            if (!ValorEnRangoValido(Valor, Property))
            {
                result.ErrorLine = -1;
                result.DataType = "ValorFueraDeRango";
                return result;
            }
            return result;
        }

        private CreLesPagoErrorLineaVM ValidarDateTime(string CellValue, PropertyMapVM Property)
        {
            CreLesPagoErrorLineaVM result = new CreLesPagoErrorLineaVM
            {
                RawData = CellValue,
                ErrorLine = 0,
            };

            if (string.IsNullOrEmpty(CellValue))
            {
                result.ErrorLine = -1;
                result.DataType = "TipoDatoVacío";
                return result;
            }

            DateTime Valor;
            if (!DateTime.TryParse(CellValue, out Valor))
            {
                result.ErrorLine = -1;
                result.DataType = "TipoDatoNoCorresponde";
                return result;
            }

            if (!ValorEnRangoValido(Valor, Property))
            {
                result.ErrorLine = -1;
                result.DataType = "ValorFueraDeRango";
                return result;
            }
            return result;
        }

        private bool ValorEnRangoValido(int Valor, PropertyMapVM Property) {

            if (Property.Min == null && Property.Max == null)
                return true;

            try
            {
                if (Property.Min != null && Property.Max == null)
                    return Valor >= Convert.ToInt32(Property.Min);

                if (Property.Min == null && Property.Max != null)
                    return Valor <= Convert.ToInt32(Property.Max);

                return Valor >= Convert.ToInt32(Property.Min) && Valor <= Convert.ToInt32(Property.Max);

            }
            catch { return false; }

        }

        private bool ValorEnRangoValido(decimal Valor, PropertyMapVM Property)
        {
            if (Property.Min == null && Property.Max == null)
                return true;

            try
            {
                if (Property.Min != null && Property.Max == null)
                    return Valor >= Convert.ToDecimal(Property.Min);

                if (Property.Min == null && Property.Max != null)
                    return Valor <= Convert.ToDecimal(Property.Max);

                return Valor >= Convert.ToDecimal(Property.Min) && Valor <= Convert.ToDecimal(Property.Max);

            }
            catch { return false; }
        }

        private bool ValorEnRangoValido(double Valor, PropertyMapVM Property)
        {

            if (Property.Min == null && Property.Max == null)
                return true;

            try
            {
                if (Property.Min != null && Property.Max == null)
                    return Valor >= Convert.ToDouble(Property.Min);

                if (Property.Min == null && Property.Max != null)
                    return Valor <= Convert.ToDouble(Property.Max);

                return Valor >= Convert.ToDouble(Property.Min) && Valor <= Convert.ToDouble(Property.Max);
            }
            catch { return false; }

        }

        private bool ValorEnRangoValido(DateTime Valor, PropertyMapVM Property)
        {
            if (string.IsNullOrEmpty(Property.Min) && string.IsNullOrEmpty(Property.Max))
                return true;

            try
            {
                if (Property.Min != null && Property.Max == null)
                    return Valor >= Convert.ToDateTime(Property.Min);

                if (Property.Min == null && Property.Max != null)
                    return Valor <= Convert.ToDateTime(Property.Max);

                return Valor >= Convert.ToDateTime(Property.Min) && Valor <= Convert.ToDateTime(Property.Max);

            }
            catch { return false; }
        }

    }

    public class SQLInsertStatements
    {
        public string InsertHeader { get; set; }
        public List<SQLStatement> InsertStatements { get; set; }
        public SQLInsertStatements()
        {
            InsertStatements = new List<SQLStatement>();
        }
    }

    public class SQLStatement
    {
        public string SQL { get; set; }
    }

    public class ValidacionArchivo
    {
        public bool Success { get; set; }
        public int Line { get; set; }
        public string Column { get; set; }
        public string RawData { get; set; }
    }

    public class ExcelColumnVM
    {
        public int Id { get; set; }
        public string Column { get; set; }
        public string Value { get; set; }
    }




}