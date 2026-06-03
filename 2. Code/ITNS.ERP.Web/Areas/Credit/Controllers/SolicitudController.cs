using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services;
using System.Web;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Data;
using System.Transactions;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Localization;
using System.IO;
using System.Threading.Tasks;
using ITNS.ERP.Services.Credit.Services;
using System.Net;
using Newtonsoft.Json;
using ITNS.ERP.Services.Credit.STP;
using System.Drawing;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class SolicitudController : BaseController
    {

        private readonly IEntityBaseRepository<Model.User> _UserRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreSolicitud> _CreSolicitudRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly IEntityBaseRepository<City> _CatCityRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly ICirculoCreditoService _CirculoCreditoService;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly ISTPService _STPService;
        private readonly ICodigoPostalService _CodigoPostalService;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;





        public SolicitudController(IUnitOfWork unitOfWork
            , IEntityBaseRepository<Model.User> UserRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreSolicitud> CreSolicitudRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreProducto> CreProductoRepository
            , IEntityBaseRepository<City> CatCityRepository
            , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , ICirculoCreditoService CirculoCreditoService
            , IComboBox ComboBoxExtensions
            , Sqids.SqidsEncoder sqids
            , ISTPService STPService
            , ICodigoPostalService CodigoPostalService
            , IEntityBaseRepository<Warehouse> WarehouseRepository

            ) : base(unitOfWork)
        {
            _UserRepository = UserRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreSolicitudRepository = CreSolicitudRepository;
            _CreClienteRepository = CreClienteRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CreProductoRepository = CreProductoRepository;
            _CatCityRepository = CatCityRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CirculoCreditoService = CirculoCreditoService;
            _STPService = STPService;
            _sqids = sqids;
            _CodigoPostalService = CodigoPostalService;
            _WarehouseRepository = WarehouseRepository;
        }

        public ActionResult Index() {
            List<CreSolicitudVM> vm = new List<CreSolicitudVM>();

            foreach (var item in _CreSolicitudRepository.All.OrderByDescending(a => a.Created_Date))
            {
                if (item.CreditoId_FK != null)
                {
                    item.Credito = _CreCreditoRepository.All.Where(a => a.Id == item.CreditoId_FK).FirstOrDefault();
                }
                var solicitud = new CreSolicitudVM(item);
                solicitud.sqid = _sqids.Encode(solicitud.Id);
                var user = _UserRepository.All.Where(a => a.Id == solicitud.Created_User).FirstOrDefault();
                if (user != null) {
                    solicitud.UserName = user.FullName;
                }

                vm.Add(solicitud);
            }

            if (!UserIsMesaCreditos())
                vm = vm.Where(a => a.WarehouseId_FK == CurrentUserWarehouseId).ToList();

            return View(vm);
        }

        public ActionResult Create(string Id)
        {
            ViewBag.ComboTipoCredito = TiposCredito(0);
            ViewBag.ComboTipoProducto = TiposProducto(0, 0);

            ViewBag.Action = "Create";
            ViewBag.Controller = "Solicitud";
            ViewBag.ExitController = "Eval";
            ViewBag.CURP_Duplicado = false;

            CreClienteMVM vm = new CreClienteMVM(); vm.CURP = Id;
            vm.FechaNacimiento = DateTime.Now;
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult Create(CreClienteMVM vm, HttpPostedFileBase[] ArchivoComprobante, HttpPostedFileBase INEFront, HttpPostedFileBase selfie, int[] TipoComprobante, DateTime[] FechaEmisionComprobante, string ExitController = "", string INEFrontBase64 = "", string SelfieBase64 = "")
        {

            ViewBag.Error = false;

            ViewBag.Action = "CreateM";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;

            vm.Activo = true;

            vm.INEFrontBase64 = INEFrontBase64;
            ViewBag.INEFrontBase64 = INEFrontBase64;

            vm.SelfieBase64 = SelfieBase64;
            ViewBag.SelfieBase64 = SelfieBase64;

            ViewBag.ExitController = ExitController;


            bool DataOK = ValidarDatos(vm);

            //if (string.IsNullOrEmpty(INEFrontBase64) && INEFront is null)
            if (string.IsNullOrEmpty(INEFrontBase64))
            {
                ModelState.AddModelError("INEFrontBase64", Resource.Required);
                DataOK = false;
            }

            //if (string.IsNullOrEmpty(SelfieBase64) && selfie is null)
            if (string.IsNullOrEmpty(SelfieBase64))
            {
                ModelState.AddModelError("SelfieBase64", Resource.Required);
                DataOK = false;
            }

            if (DataOK)
            {
                try
                {
                    var city = _CatCityRepository.GetSingle(a => a.Id == vm.Cat_CityId);
                    if (city != null)
                    {
                        vm.DirCiudad = city.Name;
                        vm.DirEstado = city.State.Name;
                    }
                    vm.Cat_CompanyId = CurrentCompanyId;
                    CreCliente cliente = new CreCliente();
                    cliente.SetData(vm, CurrentUserId, true);
                    _CreClienteRepository.Add(cliente);
                    _unitOfWork.Commit();

                    int ClienteId = cliente.Id;

                    bool ine = ImagenINE(INEFrontBase64, cliente.Id);

                    if (!ine)
                    {
                        _CreClienteRepository.DeleteWhere(a => a.Id == ClienteId);
                        _unitOfWork.Commit();
                        goto _HasError;
                    }

                    ImagenINE(SelfieBase64, cliente.Id);


                    CreSolicitud solicitud = new CreSolicitud();
                    solicitud.ClienteId_FK = cliente.Id;
                    solicitud.ProductoId_FK = Convert.ToInt32(vm.CreProductoId_FK);
                    solicitud.CompanyId_FK = CurrentCompanyId;
                    solicitud.VendedorId_FK = CurrentUserId;
                    solicitud.WarehouseId_FK = CurrentUserWarehouseId;
                    solicitud.Created_Date = DateTime.Now;
                    solicitud.Created_User = CurrentUserId;
                    solicitud.Estatus = EstatusSolicitudCredito.Pendiente;

                    _CreSolicitudRepository.Add(solicitud);
                    _unitOfWork.Commit();

                    return RedirectToAction("CustomerMCreated", new { Id = _sqids.Encode(solicitud.Id) });


                }
                catch (Exception ex) { CreditPOSHelper.LogError("Customer/CreateM :" + ex.Message, CurrentUserId, CurrentCompanyId); }
            }

            _HasError:

            ViewBag.Error = true;
            ViewBag.ComboTipoCredito = TiposCredito(Convert.ToInt32(vm.TipoCredito));
            ViewBag.ComboTipoProducto = TiposProducto(Convert.ToInt32(vm.TipoCredito), Convert.ToInt32(vm.CreProductoId_FK));

            ViewBag.ComboColonias = null;

            if (!string.IsNullOrEmpty(vm.CodigoPostal))
            {
                var ubicacion = _CodigoPostalService.UbicacionPorCodigoPostal(Convert.ToInt32(vm.CodigoPostal));
                if (ubicacion != null)
                {
                    if (ubicacion.CodigoPostalExiste)
                    {
                        vm.Cat_CountryId = 1;
                        vm.CodigoPostal = ubicacion.CodigoPostal.ToString();
                        vm.DirCiudad = ubicacion.Cat_City_Name;
                        vm.DirEstado = ubicacion.Cat_State_Name;
                        vm.Cat_CityId = ubicacion.Cat_CityId_FK;
                        vm.Cat_StateId = ubicacion.Cat_StateId_FK;
                        ViewBag.ComboColonias = ComboColonias(ubicacion.Colonias.Select(a => a.ColoniaNombre).ToList(), vm.DirCol);
                    }
                }
            }



            return View(vm);
        }


        public ActionResult CustomerMCreated(string Id)
        {
            ViewBag.Id = _sqids.Decode(Id)[0];
            return View();
        }

        public ActionResult Detalle(string Id)
        {

            if (string.IsNullOrEmpty(Id))
            {
                return RedirectToAction("Index");
            }

            int _Id = _sqids.Decode(Id)[0];

            var solicitud = _CreSolicitudRepository.All.Where(a => a.Id == _Id).FirstOrDefault();
            if (solicitud == null)
                return RedirectToAction("Index");

            if (!UserIsMesaCreditos())
                if (solicitud.WarehouseId_FK != CurrentUserWarehouseId)
                    return RedirectToAction("Index");


            var cliente = _CreClienteRepository.All.Where(a => a.Id == solicitud.ClienteId_FK).FirstOrDefault();
            CreClienteMVM vm = new CreClienteMVM(cliente);
            var comprobantes = _ComprobanteRepository.All.Where(a => a.ClienteId_FK == cliente.Id);
            if (comprobantes != null)
            {
                if (vm.Comprobantes == null)
                {
                    vm.Comprobantes = new List<CreComprobantesVM>();
                }
                foreach (var comprobante in comprobantes)
                    if (comprobante != null)
                        vm.Comprobantes.Add(new CreComprobantesVM(comprobante));
            }
            vm.sqid = _sqids.Encode(solicitud.Id);
            vm.ProductoCredito = solicitud.Producto.DescripcionProducto;
            vm.ProductoMontoMaximo = solicitud.Producto.MontoMaximoCredito.ToString("C");
            vm.CreProductoId_FK = solicitud.ProductoId_FK;
            vm.SolicitudCreditoId = solicitud.Id;
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.PersonalProofPath = RutaImagenes(cliente.Id, "Identificacion");
            ViewBag.ProofOfAddress = RutaImagenes(cliente.Id, "Direccion");
            ViewBag.ComboTipoCredito = TiposCredito(Convert.ToInt32(vm.TipoCredito));
            ViewBag.ComboTipoProducto = TiposProducto(Convert.ToInt32(vm.TipoCredito), Convert.ToInt32(vm.CreProductoId_FK));
            return View(vm);
        }

        public async Task<ActionResult> Evaluar(FormCollection form)
        {

            var Id = string.Empty;
            var comentarios = string.Empty;
            var aprobacion = string.Empty;

            if (!UserIsMesaCreditos())
                    return RedirectToAction("Index");


            if (form["Id"] != null)
                Id = form["Id"].ToString();

            if (form["comentarios"] != null)
                comentarios = form["comentarios"].ToString();

            if (form["aprobacion"] != null)
                aprobacion = form["aprobacion"].ToString();


            if (string.IsNullOrEmpty(Id))
            {
                return RedirectToAction("Index");
            }

            int _Id = _sqids.Decode(Id)[0];

            int? CirculoCreditoId = null;
            double CalifCirculoCredito = 0;

            ViewBag.CreditoAutorizado = -1;

            var solicitud = _CreSolicitudRepository.All.Where(a => a.Id == _Id).FirstOrDefault();


            if (solicitud == null)
                return RedirectToAction("Index");

            if (Convert.ToInt32(aprobacion) == 0)
            {
                if (comentarios.Length > 500)
                {
                    comentarios = comentarios.Substring(0, 500);
                }
                solicitud.Resultado = comentarios;
                solicitud.Modified_Date = DateTime.Now;
                solicitud.Modified_User = CurrentUserId;
                solicitud.Estatus = EstatusSolicitudCredito.RechazadaMesa;
                _CreSolicitudRepository.Edit(solicitud);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }

            var Cliente = _CreClienteRepository.GetSingle(a => a.Id == solicitud.ClienteId_FK);

            var CirculoCredito = await ConsultaCirculoCredito(solicitud.ClienteId_FK);

            if (CirculoCredito != null)
            {
                CirculoCreditoId = CirculoCredito.Id;
                CalifCirculoCredito = CirculoCredito.Score;
            }

            var Respuesta = await CreditHelpers.CapCredit(solicitud.ClienteId_FK,
                                                          solicitud.ProductoId_FK,
                                                          new List<decimal>(),
                                                          CalifCirculoCredito,
                                                          CirculoCreditoId,
                                                          CurrentUserId,
                                                          CurrentUserWarehouseId
                                                          );

            var CreMontoCreditoPreAutorizado = Respuesta.CreditoaOtorgar.NoDecimals();
            var CreCalifBuro = Respuesta.califBuro;
            var CreCalifBuroCredito = Respuesta.califBuroCredito;
            var CreCalifCirculoCredito = Respuesta.CalifCirculoCredito;


            CreNewCreditVM vm = new CreNewCreditVM();
            vm.NombreCliente = Cliente.NombreCompleto;

            if (CreMontoCreditoPreAutorizado <=0)
            {
                Respuesta.Error.Add("La calificación obtenida está por debajo del rango mínimo para permitir otorgar un crédito.");
            }

            if (Respuesta.Error.Count() == 0)
            {

                DateTime dt = DateTime.Now;
                DateTime Vigencia = DateTime.Now.AddDays(CreditParams.ParamValueInteger("ParametrosGenerales", "DiasVigenciaCreditoAutorizado"));
                var ProductoCredito = _CreProductoRepository.GetSingle(a => a.Id == solicitud.ProductoId_FK);
                vm.FechaAprobacion = dt.ToString("dd/MM/yyyy");
                vm.FechaVigencia = Vigencia.ToString("dd/MM/yyyy");
                vm.TipoCredito = ProductoCredito.TipoCredito.ToString() + " (" + ProductoCredito.NombreProducto + ")";
                vm.MontoPreAutorizado = CreMontoCreditoPreAutorizado.ToString("C");
                vm.NombreCliente = string.Format("{0} {1} {2}", Cliente.Nombre?.ToString(), Cliente.ApPaterno?.ToString(), Cliente.ApMaterno?.ToString());
                vm.Correo = Cliente.Email?.ToString();

                ViewBag.CreditoAutorizado = CreMontoCreditoPreAutorizado > 0;

                bool SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana;

                try
                {
                    CreCredito credito = new CreCredito();
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        decimal MontoCreditoPreAutorizado = Convert.ToDecimal(CreMontoCreditoPreAutorizado).NoDecimals();

                        decimal CalifBuroCredito = Convert.ToDecimal(CreCalifBuroCredito).NoDecimals();
                        decimal CalifBuro = Convert.ToDecimal(CreCalifBuro).NoDecimals();

                        CreProducto producto = _CreProductoRepository.GetSingle(a => a.Id == solicitud.ProductoId_FK);
                        if (producto != null)
                        {

                            credito.FillProduct(producto);

                            credito.Activo = true;
                            credito.PathFotoEntrega = " ";
                            credito.ClienteId_FK = solicitud.ClienteId_FK;
                            credito.Cliente = Cliente;
                            credito.Created_Date = DateTime.Now;
                            credito.Created_User = CurrentUserId;
                            credito.ProductoId_FK = solicitud.ProductoId_FK;
                            credito.VendedorId_FK = solicitud.VendedorId_FK;
                            credito.CompanyId_FK = solicitud.CompanyId_FK;
                            credito.Estatus = EstatusCredito.PreAutorizado;
                            credito.WarehouseId_FK = solicitud.WarehouseId_FK;
                            credito.MontoPreAutorizado = MontoCreditoPreAutorizado;
                            credito.MontoMaximoCredito = MontoCreditoPreAutorizado;
                            credito.Tipo = TipoAdquisicion.EquipoPropio;
                            credito.FehaVigenciaPre = DateTime.Now.AddDays(CreditParams.ParamValueInteger("ParametrosGenerales", "DiasVigenciaCreditoAutorizado"));
                            credito.CalifBuroCredito = CalifBuroCredito;
                            credito.CalifBuro = CalifBuro;
                            credito.CalifiCirculoCredito = CreCalifCirculoCredito;
                            credito.ModoOperacion = ModoOperacion.Manual;
                            if (SalesWithin_Soriana)
                            {
                                credito.RetailTypeSaleId_FK = CreditParams.ParamValueInteger("ParametrosGenerales", "TipoVentaSoriana");
                            }
                            else
                            {
                                credito.RetailTypeSaleId_FK = CreditParams.ParamValueInteger("TipoVenta", credito.Tipo.ToString());
                            }

                            _CreCreditoRepository.Add(credito);

                            _unitOfWork.Commit();

                            foreach (var comision in producto.Comisiones)
                            {
                                CreComisiones item = new CreComisiones();
                                item.Costo = comision.Costo;
                                item.CreditoId_FK = credito.Id;
                                item.Nombre = comision.Nombre;
                                item.Created_User = CurrentUserId;
                                item.Created_Date = DateTime.Now;
                                credito.CreComisiones.Add(item);
                            }

                            foreach (var plazo in producto.Plazos.Where(a => a.Activo))
                            {
                                CrePlazos item = new CrePlazos();
                                item.SemanasPlazo = plazo.SemanasPlazo;
                                item.CreditoId_FK = credito.Id;
                                item.Created_User = CurrentUserId;
                                item.Created_Date = DateTime.Now;
                                item.InteresOrdinarioAnual = plazo.InteresOrdinarioAnual;
                                credito.CrePlazos.Add(item);
                            }

                            _unitOfWork.Commit();

                            solicitud.CreditoId_FK = credito.Id;
                            solicitud.EvaluacionHistoricoId_FK = Respuesta.EvaluacionHistorico_Id;
                            solicitud.Resultado = "Crédito Autorizado";
                            solicitud.Estatus = EstatusSolicitudCredito.Aprobada;
                            solicitud.Modified_Date = DateTime.Now;
                            solicitud.Modified_User = CurrentUserId;
                            _CreSolicitudRepository.Edit(solicitud);

                            _unitOfWork.Commit();

                        }


                        scope.Complete();
                    }

                    if (credito != null)
                    {
                        var response = await _STPService.GetCuentaClave(credito.Id, CurrentUserId, CurrentCompanyId);
                        if (response != null)
                        {
                            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                            {
                                var CLABE = await response.Content.ReadAsStringAsync();
                                CLABE = CLABE.Replace("\"", "");
                                credito.stpClabe = CLABE;
                                _CreCreditoRepository.Edit(credito);
                                _unitOfWork.Commit();
                            }
                            else
                            {
                                CreditPOSHelper.LogError("Clave STP no recibida.", CurrentUserId, CurrentCompanyId);
                            }
                        }


                        var template = _CreParametrosRepository.GetSingle(a => a.Nombre == "CreditoAutorizado").Valor;

                        template = template.Replace("[Folio]", credito.Id.ToString("D8"));
                        template = template.Replace("[NombreCliente]", vm.NombreCliente);
                        template = template.Replace("[TipoCredito]", vm.TipoCredito);
                        template = template.Replace("[TipoAdquisicion]", vm.TipoAdquisicion);
                        template = template.Replace("[FechaAprobacion]", vm.FechaAprobacion);
                        template = template.Replace("[FechaVigencia]", vm.FechaVigencia);
                        template = template.Replace("[MontoPreAutorizado]", vm.MontoPreAutorizado);

                        ViewBag.Id = vm.Id;
                        ViewBag.Correo = vm.Correo;
                        ViewBag.DetalleCredito = template.ToString();


                    }
                    return View(vm);
                }
                catch (Exception ex) { ViewBag.Error = ex.Message + " | " + ex.InnerException?.ToString(); CreditPOSHelper.LogError(ex.Message + " | " + ex.InnerException?.ToString(), CurrentUserId, CurrentCompanyId); }

            } else
            {
                foreach (var item in Respuesta.Error)
                {
                    vm.Errores += item + ", ";
                }

                string Resultado = vm.Errores;
                if (vm.Errores.Length > 500) {
                    Resultado = vm.Errores.Substring(0, 500);
                }
                solicitud.Resultado = Resultado;
                solicitud.Modified_Date = DateTime.Now;
                solicitud.Modified_User = CurrentUserId;
                solicitud.Estatus = EstatusSolicitudCredito.RechazadaProceso;
                _CreSolicitudRepository.Edit(solicitud);
                _unitOfWork.Commit();
            }

            return View(vm);


        }

        public IEnumerable<SelectListItem> TiposCredito(int TipoCredito)
        {
            foreach (var item in Enum.GetValues(typeof(ITNS.ERP.Model.TipoCredito)))
            {
                yield return new SelectListItem
                {
                    Text = item.ToString()
                    ,
                    Value = Convert.ToInt32(item).ToString()
                    ,
                    Selected = TipoCredito == Convert.ToInt32(item)
                };
            }
        }

        public ActionResult ProductosCredito(int TipoCredito=0)
        {
            return Json(TiposProducto(TipoCredito).ToList());
        }

        public IEnumerable<SelectListItem> TiposProducto(int TipoCredito, int ProductoId = 0)
        {


            var items = _CreProductoRepository.FindBy(a => (a.Activo == true) && (a.Plazos.Count() > 0)
                                                   && ((int)a.TipoCredito == TipoCredito && a.CompanyId_FK == CurrentCompanyId));

            foreach (var item in items)
            {
                if (item.Plazos.Where(a => a.Activo).Any())
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0}-{1}", item.Id.ToString(), item.NombreProducto)
                        ,
                        Value = item.Id.ToString()
                        ,
                        Selected = ProductoId == item.Id
                    };
                }
            }



        }

        private string RutaImagenes(int ClienteId, string Tipo)
        {
            string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCliente" + Tipo);
            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
            Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
            Folder = Folder.Replace("~", "");
            return Folder + "/";
        }

        private bool ExisteDireccionM(CreClienteMVM vm)
        {
            bool result = false;

            try
            {
                var direccion = _CreClienteRepository.FindBy(
                    a => (a.DirCalle.Trim().ToUpper() == vm.DirCalle.Trim().ToUpper())
                    && (a.DirCol.Trim().ToUpper() == vm.DirCol.Trim().ToUpper())
                    && (a.DirCiudad.Trim().ToUpper() == vm.DirCiudad.Trim().ToUpper())
                    && (a.CodigoPostal.Trim().ToUpper() == vm.CodigoPostal.Trim().ToUpper())
                    && (a.DirEstado.Trim().ToUpper() == vm.DirEstado.Trim().ToUpper())
                    );
                if (direccion != null)
                {
                    if (direccion.Count() >= 2)
                    {
                        result = true;
                    }
                }
            }
            catch { result = false; }
            return result;
        }

        private bool _CheckIfExists(string Param, string Value)
        {
            bool _exists = false;
            try
            {
                switch (Param.ToUpper())
                {
                    case "CURP":
                        _exists = _CreClienteRepository.GetSingle(a => a.CURP == Value) != null;
                        break;
                    case "INE":
                        _exists = _CreClienteRepository.GetSingle(a => a.INE == Value) != null;
                        break;
                    case "TELEFONO":
                        _exists = _CreClienteRepository.GetSingle(a => a.Telefono == Value) != null;
                        break;
                }
            }
            catch { _exists = true; }
            return _exists;

        }

        private void ImagenINE(HttpPostedFileBase Archivo, int ClienteId)
        {
            if (Archivo is null) return;

            var NombreArchivo = Path.GetFileName(Archivo.FileName);
            if (NombreArchivo.Length > 0)
            {
                try
                {
                    if (GuardarArchivoCliente(Archivo, ClienteId, "Identificacion"))
                    {

                        // Desactivar archivos anteriores
                        foreach (var comprobante in _ComprobanteRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobante.INE))
                        {
                            comprobante.Activo = false;
                        }
                        _unitOfWork.Commit();

                        CreComprobantes Comprobante = new CreComprobantes();
                        Comprobante.Activo = true;
                        Comprobante.ClienteId_FK = ClienteId;
                        Comprobante.ImagePath = NombreArchivo;
                        Comprobante.Tipo = TipoComprobante.INE;
                        Comprobante.Vigencia = DateTime.Now.AddMonths(MesesVigencia(Comprobante.Tipo));
                        Comprobante.Created_User = CurrentUserId;
                        Comprobante.Created_Date = DateTime.Now;
                        _ComprobanteRepository.Add(Comprobante);
                    }
                }
                catch { }
            }

        }

        private bool ImagenINE(string Archivo, int ClienteId)
        {
            if (Archivo is null) return false;

            bool result = true;

            string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosClienteIdentificacion");
            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
            Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
            Folder = Folder.Replace("~", "");
            Directory.CreateDirectory(Server.MapPath(Folder));


            var NombreArchivo = GuardarImagenBase64(Archivo, Folder);
            if (NombreArchivo.Length > 0)
            {
                try
                {
                    //// Desactivar archivos anteriores
                    //foreach (var comprobante in _ComprobanteRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobante.INE))
                    //{
                    //    comprobante.Activo = false;
                    //}
                    //_unitOfWork.Commit();

                    CreComprobantes Comprobante = new CreComprobantes();
                    Comprobante.Activo = true;
                    Comprobante.ClienteId_FK = ClienteId;
                    Comprobante.ImagePath = NombreArchivo;
                    Comprobante.Tipo = TipoComprobante.INE;
                    Comprobante.Vigencia = DateTime.Now.AddMonths(MesesVigencia(Comprobante.Tipo));
                    Comprobante.Created_User = CurrentUserId;
                    Comprobante.Created_Date = DateTime.Now;
                    _ComprobanteRepository.Add(Comprobante);
                    _unitOfWork.Commit();
                }
                catch { result = false; }
            } else
            {
                result = false;
            }
            return result;
        }

        private int MesesVigencia(TipoComprobante Tipo)
        {
            switch (Tipo)
            {
                case TipoComprobante.INE:
                    return ValorParametroGeneral("ParametrosGenerales", "MesesVigenciaINE");
                default:
                    return ValorParametroGeneral("ParametrosGenerales", "MesesAntiguedadComprobante");
            }
        }

        private bool GuardarArchivoCliente(HttpPostedFileBase Archivo, int ClienteId, string Tipo)
        {
            bool result = true;
            try
            {
                string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCliente" + Tipo);
                Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
                Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
                Folder = Folder.Replace("~", "");
                Directory.CreateDirectory(Server.MapPath(Folder));
                string FilePath = Folder + "/" + Archivo.FileName;
                string fullPath = Server.MapPath(FilePath);
                Archivo.SaveAs(fullPath);
            }
            catch { result = false; }

            return result;
        }

        private string ValorParametro(string Categoria, string NombreParametro)
        {
            string result = string.Empty;
            try
            {
                var CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Categoria == Categoria);
                if (CreParametro != null)
                {
                    result = CreParametro.Valor;
                }
            }
            catch { }
            return result;

        }

        private int ValorParametroGeneral(string Categoria, string NombreParametro)
        {
            int result = 0;
            try
            {
                string valor = ValorParametro(Categoria, NombreParametro);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToInt32(valor);
                }
            }
            catch { }
            return result;
        }



        private async Task<DatosCirculoCredito> ConsultaCirculoCredito(int ClienteId)
        {
            DatosCirculoCredito result = null;
            try
            {
                var response = _CirculoCreditoService.GetReporteCreditoConsolidadoFicoPLDCheckScore(ClienteId, CurrentUserId, CurrentCompanyId);
                var contentString = await response.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    dynamic scoreResponse = JsonConvert.DeserializeObject<dynamic>(contentString);
                    var Score = (string)scoreResponse.Score;
                    var CirculoCreditoId = (string)scoreResponse.CirculoCreditoId;
                    result = new DatosCirculoCredito
                    {
                        Id = Convert.ToInt32(CirculoCreditoId),
                        Score = Convert.ToDouble(Score)
                    };
                }
                else
                {
                    CreditPOSHelper.LogError("_CirculoCreditoService.HttpStatusCode: " + response.StatusCode.ToString(), CurrentUserId, CurrentCompanyId);
                }
            }
            catch (Exception ex) { result = null; CreditPOSHelper.LogError("_CirculoCreditoService.Exception: " + ex.Message, CurrentUserId, CurrentCompanyId); }
            return result;
        }

        private bool UserIsMesaCreditos()
        {
            bool result = false;
            if (User.IsInRole("CRE_Admin") || User.IsInRole("CRE_MesaCreditos") || User.IsInRole("POS_MesaPajJoy"))
            {
                result = true;
            }
            return result;
        }


        private bool ValidarDatos(CreClienteMVM vm)
        {
            bool result = true;
            if (string.IsNullOrEmpty(vm.Nombre))
            {
                result = false;
                ModelState.AddModelError("Nombre", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.Genero))
            {
                result = false;
                ModelState.AddModelError("Genero", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.ApPaterno))
            {
                result = false;
                ModelState.AddModelError("ApPaterno", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.ApMaterno))
            {
                //result = false;
                //ModelState.AddModelError("ApMaterno", Resource.Required);
                vm.ApMaterno = string.Empty;
            }

            if (string.IsNullOrEmpty(vm.CURP))
            {
                result = false;
                ModelState.AddModelError("CURP", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.INE))
            {
                result = false;
                ModelState.AddModelError("INE", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.INEFrontBase64))
            {
                result = false;
                ModelState.AddModelError("INEFrontBase64", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.SelfieBase64))
            {
                result = false;
                ModelState.AddModelError("SelfieBase64", Resource.Required);
            }

            if (vm.Cat_CountryId == null)
            {
                result = false;
                ModelState.AddModelError("Cat_CountryId", Resource.Required);
            }

            if (vm.Cat_StateId == null)
            {
                result = false;
                ModelState.AddModelError("Cat_StateId", Resource.Required);
            }

            if (vm.Cat_CityId == null)
            {
                result = false;
                ModelState.AddModelError("Cat_CityId", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.DirCol))
            {
                result = false;
                ModelState.AddModelError("DirCol", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.DirCalle))
            {
                result = false;
                ModelState.AddModelError("DirCalle", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.NumeroExterior))
            {
                result = false;
                ModelState.AddModelError("NumeroExterior", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.CodigoPostal))
            {
                result = false;
                ModelState.AddModelError("CodigoPostal", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.Telefono))
            {
                result = false;
                ModelState.AddModelError("Telefono", Resource.Required);
            }

            if (_CheckIfExists("INE", vm.INE))
            {
                result = false;
                ModelState.AddModelError("INE", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
            }

            if (_CheckIfExists("CURP", vm.CURP))
            {
                result = false;
                ModelState.AddModelError("CURP", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
            }

            if (_CheckIfExists("Telefono", vm.Telefono))
            {
                result = false;
                ModelState.AddModelError("Telefono", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
            }

            if (ExisteDireccionM(vm))
            {
                result = false;
                ModelState.AddModelError("DirColonia", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
            }

            if (vm.CreProductoId_FK == null)
            {
                result = false;
                ModelState.AddModelError("CreProductoId_FK", Resource.Required);
            }

            if (vm.TipoCredito == null)
            {
                result = false;
                ModelState.AddModelError("TipoCredito", Resource.Required);
            }

            var dt = DateTime.Now;
            if (dt.Year - vm.FechaNacimiento.Year < 17)
            {
                result = false;
                ModelState.AddModelError("FechaNacimiento", "Verifique la fecha de nacimiento");
            }


            return result;

        }

        private IEnumerable<SelectListItem> ComboColonias(List<string> colonias, string Current="")
        {
            foreach (var item in colonias.OrderBy(a => a))
            {
                yield return new SelectListItem
                {
                    Text = item
                    ,
                    Value = item
                    ,
                    Selected = item == Current
                };
            }
        }

        private string GuardarImagenBase64(string ImageSrc, string Folder)
        {
            string NombreArchivo = string.Empty;
            try
            {
                NombreArchivo = Guid.NewGuid().ToString() + ".jpg";
                string FilePath = Folder + "/" + NombreArchivo;
                string fullPath = Server.MapPath(FilePath);

                var bytes = Convert.FromBase64String(ImageSrc);
                using (var imageFile = new FileStream(fullPath, FileMode.Create))
                {
                    imageFile.Write(bytes, 0, bytes.Length);
                    imageFile.Flush();
                }


                //var img = Base64ToImage(ImageSrc);
                //NombreArchivo = Guid.NewGuid().ToString() + ".jpg";
                //string FilePath = Folder + "/" + NombreArchivo;
                //string fullPath = FilePath;
                //img.Save(fullPath);
            }
            catch (Exception ex) { NombreArchivo = string.Empty; }
            return NombreArchivo;

        }


        private Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            ms.Write(imageBytes, 0, imageBytes.Length);
            return Image.FromStream(ms, true);
        }

    }
}