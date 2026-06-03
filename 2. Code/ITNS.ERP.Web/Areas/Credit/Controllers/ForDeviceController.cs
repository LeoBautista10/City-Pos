using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Model;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers.Credit;
using System.IO;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Net.Http;
using System.Transactions;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.Info;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class ForDeviceController : BaseController
    {
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        IBuroCreditoService _BuroCreditoService;
        INotificationServices _notificationServices;
        ISTPService _STPService;
        private readonly Sqids.SqidsEncoder _sqids;


        public ForDeviceController(
            IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CreProducto> CreProductoRepository
            , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IBuroCreditoService BuroCreditoService
            , IUnitOfWork unitOfWork
            , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , INotificationServices notificationServices
            , ISTPService STPService
            , Sqids.SqidsEncoder sqids


        ) : base(unitOfWork)
        {
            //_ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreClienteRepository = CreClienteRepository;
            //_CustomerRepository = CustomerRepository;
            //_ComboBoxExtensions = ComboBoxExtensions;
            //_CompanyRepository = CompanyRepository;
            //_ReferenciasRepository = ReferenciasRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _CreProductoRepository = CreProductoRepository;
            _CreCreditoRepository = CreCreditoRepository;
            //_notificationServices = notificationServices;
            _BuroCreditoService = BuroCreditoService;
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _CompanyRepository = CompanyRepository;
            _notificationServices = notificationServices;
            _STPService = STPService;
            _sqids = sqids;
        }

        public ActionResult Index(string Id)
        {
            List<CreClienteVM> clientes = new List<CreClienteVM>();
            foreach (var customer in _CreClienteRepository.GetAll())
            {
                CreClienteVM creClienteVM = new CreClienteVM(customer);
                creClienteVM.TieneCreditos = ClienteTieneCreditos(customer);
                ICreditInfoService CreditInfo = new CreditInfoService();
                creClienteVM.EnBuroInterno = CreditInfo.ClienteEnBuroInterno(customer.Id);

                var CreditoAutorizado = CreditInfo.CreditoPreAutorizadoId(customer.Id);
                if (CreditoAutorizado != null)
                {
                    creClienteVM.CreditoPreAutorizadoId = CreditoAutorizado.CreditoId;
                    if (CreditoAutorizado.SucursalId == CurrentUserWarehouseId)
                    {
                        creClienteVM.CreditoSqid = _sqids.Encode(CreditoAutorizado.CreditoId);
                    }
                    creClienteVM.CreditoSucursal = CreditoAutorizado.SucursalId;
                    creClienteVM.CreditoSucursalNombre = CreditoAutorizado.SucursalNombre;
                }

                clientes.Add(creClienteVM);
            }
            ViewBag.ClienteId = string.IsNullOrWhiteSpace(Id) ? 0 : Convert.ToInt32(Id);
            return View(clientes);
        }

        public ActionResult CreditType(string Id)
        {
            CreDatosClienteVM vm = null;
            if (!string.IsNullOrEmpty(Id))
            {
                var cliente = _CreClienteRepository.GetSingle(a => a.CURP == Id);
                if (cliente != null)
                {
                    vm = new CreDatosClienteVM(cliente);
                }
            }
            return View(vm);
        }

        [HttpPost]
        public ActionResult EstatusCliente(int ClienteId, int ProductoId) {

            CreEstatusClienteVM vm = new CreEstatusClienteVM();
            DateTime dt = DateTime.Now;
            var INE = _ComprobanteRepository.GetAll().Where(a => a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobante.INE).FirstOrDefault();
            if (INE != null) {
                if (dt < INE.Vigencia)
                {
                    vm.INE = "Vigente";
                }
            }
            var ComprobanteDomicilio = _ComprobanteRepository.GetAll().Where(a => a.ClienteId_FK == ClienteId && a.Tipo != TipoComprobante.INE).OrderByDescending(a=>a.Vigencia).FirstOrDefault();
            if (ComprobanteDomicilio != null)
            {
                if (dt < ComprobanteDomicilio.Vigencia)
                {
                    vm.INE = "Vigente";
                }
            }
            //vm.CreditoPreAutorizado = ValorParametroGeneral("ParametrosGenerales", "MontoPreAutorización").ToString("C");
            vm.CreditoPreAutorizado = _CreProductoRepository.GetSingle(a => a.Id == ProductoId).MontoMaximoCredito;

            if (
                vm.BuroCredito == "Vigente" &&
                vm.BuroInterno == "NO" &&
                vm.ComprobanteDomicilio == "Vigente" &&
                vm.INE == "Vigente"
            ) { vm.Estatus = "success"; }

            return Json(vm);
        }

        public ActionResult ProductosCredito(int? TipoProductoCredito) {
            return Json(_ProductosCredito(TipoProductoCredito));
        }

        public async Task<ActionResult> RequestApproval(DatosSolicitud Solicitud)
        {

            int ClienteId = Convert.ToInt32(Solicitud.ClienteId);

            var Cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);
            if (ClienteTieneCreditos(Cliente)) {
                ViewBag.Error = " Verificar el historial de créditos asignados de este cliente.";
                return View("CreditGenericError");
            }

            int ProductoId = Convert.ToInt32(Solicitud.ProductoId);

            var Respuesta = await CreditHelpers.CapCredit(ClienteId, ProductoId, Solicitud.PorcReduccion);

            var CreMontoCreditoPreAutorizado = Respuesta.CreditoaOtorgar.NoDecimals();

            if (Respuesta.Error.Count() == 0)
            {



                CreNewCreditVM vm = new CreNewCreditVM();

                DateTime dt = DateTime.Now;
                DateTime Vigencia = DateTime.Now.AddDays(CreditParams.ParamValueInteger("ParametrosGenerales", "DiasVigenciaCreditoAutorizado"));
                var ProductoCredito = _CreProductoRepository.GetSingle(a => a.Id == ProductoId);

                vm.FechaAprobacion = dt.ToString("dd/MM/yyyy");
                vm.FechaVigencia = Vigencia.ToString("dd/MM/yyyy");
                vm.TipoCredito = ProductoCredito.TipoCredito.ToString();
                vm.MontoPreAutorizado = CreMontoCreditoPreAutorizado.ToString("C");
                vm.NombreCliente = string.Format("{0} {1} {2}", Cliente.Nombre?.ToString(), Cliente.ApPaterno?.ToString(), Cliente.ApMaterno?.ToString());
                vm.Correo = Cliente.Email?.ToString();

                vm.TipoAdquisicion = "Equipo";

                var template = _CreParametrosRepository.GetSingle(a => a.Nombre == "CreditoAutorizado").Valor;

                template = template.Replace("[Folio]", "PENDIENTE");
                template = template.Replace("[NombreCliente]", vm.NombreCliente);
                template = template.Replace("[TipoCredito]", vm.TipoCredito);
                template = template.Replace("[TipoAdquisicion]", vm.TipoAdquisicion);
                template = template.Replace("[FechaAprobacion]", vm.FechaAprobacion);
                template = template.Replace("[FechaVigencia]", vm.FechaVigencia);
                template = template.Replace("[MontoPreAutorizado]", vm.MontoPreAutorizado);

                ViewBag.Id = vm.Id;
                ViewBag.Correo = vm.Correo;
                ViewBag.DetalleCredito = template.ToString();

                ViewBag.CreClienteId = ClienteId;
                ViewBag.CreProductoId = ProductoId;
                ViewBag.CreMontoCreditoPreAutorizado = CreMontoCreditoPreAutorizado;


                return View();


            }

            return View("CreditError", Respuesta.Error);
        }

        [HttpPost]
        public async Task<ActionResult> CreditoAsignado(string CreProductoId, string CreClienteId, string CreMontoCreditoPreAutorizado)
        {

            CreCredito credito = new CreCredito();

            try
            {

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    int ProductoId = Convert.ToInt32(CreProductoId);
                    int ClienteId = Convert.ToInt32(CreClienteId);
                    decimal MontoCreditoPreAutorizado = Convert.ToDecimal(CreMontoCreditoPreAutorizado).NoDecimals();

                    var producto = _CreProductoRepository.GetSingle(a => a.Id == ProductoId);
                    if (producto != null)
                    {

                        var Cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);


                        credito.FillProduct(producto);

                        credito.Activo = true;
                        credito.PathFotoEntrega = " ";
                        credito.ClienteId_FK = ClienteId;
                        credito.Cliente = Cliente;
                        credito.Created_Date = DateTime.Now;
                        credito.Created_User = CurrentUserId;
                        credito.ProductoId_FK = ProductoId;
                        credito.VendedorId_FK = CurrentUserId;
                        credito.CompanyId_FK = CurrentCompanyId;
                        credito.Estatus = EstatusCredito.PreAutorizado;
                        credito.WarehouseId_FK = CurrentUserWarehouseId;
                        credito.MontoPreAutorizado = MontoCreditoPreAutorizado;
                        credito.MontoMaximoCredito = MontoCreditoPreAutorizado;
                        credito.Tipo = TipoAdquisicion.EquipoPropio;
                        credito.FehaVigenciaPre = DateTime.Now.AddDays(CreditParams.ParamValueInteger("ParametrosGenerales", "DiasVigenciaCreditoAutorizado"));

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

                        foreach (var plazo in producto.Plazos)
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

                        CreNewCreditVM vm = new CreNewCreditVM(credito);
                        vm.TipoAdquisicion = "Equipo";

                        var template = _CreParametrosRepository.GetSingle(a => a.Nombre == "CreditoAutorizado").Valor;
                        template = template.Replace("[Folio]", vm.Id.ToString("D8"));
                        template = template.Replace("[NombreCliente]", vm.NombreCliente);
                        template = template.Replace("[TipoCredito]", vm.TipoCredito);
                        template = template.Replace("[TipoAdquisicion]", vm.TipoAdquisicion);
                        template = template.Replace("[FechaAprobacion]", vm.FechaAprobacion);
                        template = template.Replace("[FechaVigencia]", vm.FechaVigencia);
                        template = template.Replace("[MontoPreAutorizado]", vm.MontoPreAutorizado);

                        ViewBag.Id = vm.Id;
                        ViewBag.Correo = vm.Correo;
                        ViewBag.DetalleCredito = template.ToString();

                        // Enviar solamente notificación de crédito asignado
                        _notificationServices.SendCreditAgreement(credito.Cliente.Email, "Crédito " + credito.Id.ToString("D8") + " para adquisición de equipo", template, null);

                        ////string EncriptedId = EncryptionService.Encrypt(credito.Id.ToString());
                        //string EncriptedId = credito.Id.ToString();

                        //return RedirectToAction("CreditoAsignado", new { Id = EncriptedId });

                    }


                    scope.Complete();
                }

                if (credito !=null)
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
                    }
                }


                return View();



            }
            catch (Exception ex) { ViewBag.Error = ex.Message + " | " + ex.InnerException?.ToString(); CreditPOSHelper.LogError(ex.Message + " | " + ex.InnerException?.ToString(), CurrentUserId, CurrentCompanyId); }

            

            return View("CreditGenericError");


        }

        public ActionResult CreditoAsignado(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id)) {
                return View("Empty");
            }
            //string stringId = EncryptionService.Decrypt(Id);
            int intId = Convert.ToInt32(Id);
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == intId);
            if (credito == null) {
                return View("Empty");
            }
            CreNewCreditVM vm = new CreNewCreditVM(credito);
            vm.TipoAdquisicion = "Equipo";

            var template = _CreParametrosRepository.GetSingle(a => a.Nombre == "CreditoAutorizado").Valor;
            template = template.Replace("[Folio]", vm.Id.ToString());
            template = template.Replace("[NombreCliente]", vm.NombreCliente);
            template = template.Replace("[TipoCredito]", vm.TipoCredito);
            template = template.Replace("[TipoAdquisicion]", vm.TipoAdquisicion);
            template = template.Replace("[FechaAprobacion]", vm.FechaAprobacion);
            template = template.Replace("[FechaVigencia]", vm.FechaVigencia);
            template = template.Replace("[MontoPreAutorizado]", vm.MontoPreAutorizado);

            ViewBag.Id = vm.Id;
            ViewBag.Correo = vm.Correo;
            ViewBag.DetalleCredito = template.ToString();

            return View();

        }

        private IEnumerable<SelectListItem> _ProductosCredito(int? TipoProductoCredito)
        {
            foreach (var item in _CreProductoRepository.FindBy(a => (a.Activo == true)
                                                              && ((int)a.TipoCredito == TipoProductoCredito && a.CompanyId_FK == CurrentCompanyId)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Id.ToString(), item.NombreProducto)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        private int MesesVigencia(TipoComprobante Tipo)
        {
            switch (Tipo)
            {
                case TipoComprobante.INE:
                    return CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaINE");
                default:
                    return CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");
            }
        }

        private bool ClienteTieneCreditos(CreCliente customer)
        {
            return customer.Creditos.Any(
                    a => a.Estatus == EstatusCredito.PreAutorizado
                    || a.Estatus == EstatusCredito.ActivoEnTiempo
                    || a.Estatus == EstatusCredito.ActivoRetraso
                    || a.Estatus == EstatusCredito.Fraude
                    || a.Estatus == EstatusCredito.TerminadoFraude
                    );
        }

        private async Task<decimal> CalificacionBuroCredito(int ClienteId)
        {
            decimal result = 0;
            try
            {
                HttpResponseMessage response = null;
                response = await _BuroCreditoService.ScoreCrediticio(ClienteId, CurrentUserId,CurrentCompanyId);

                //response = await new CreditApiHelper().ScoreCrediticioNuevo
                //(
                //    new CreditApiHelper.ScoreCrediticioNuevoData
                //    {
                //        ClienteId = ClienteId.ToString()
                //    }
                //);
                if (response != null)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        result = Convert.ToDecimal(content.Replace("\"", ""));
                    }
                }
            }
            catch { }
            return await Task.FromResult(result);
        }

        private async Task<string> CuentaCLABE(int CreditoId)
        {
            string result = string.Empty;
            try
            {
                HttpResponseMessage response = null;

                response = await _STPService.GetCuentaClave(CreditoId, CurrentUserId, CurrentCompanyId);

                //response = await new CreditApiHelper().GetCuentaClave
                //(
                //    new CreditApiHelper.BirdParamCreditoId
                //    {
                //        CreditoId = CreditoId.ToString()
                //    }
                //);
                if (response != null)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        result = content.Replace("\"", "");
                    }
                }
            }
            catch { }
            return await Task.FromResult(result);
        }


        public class DatosSolicitud
        {
            public string ClienteId { get; set; }
            public string ProductoId { get; set; }
            public string Reduccion { get; set; }
            public string Marca { get; set; }
            public string Modelo { get; set; }
            public string IMEI { get; set; }
            public string TipoCelular { get; set; }
            public List<decimal> PorcReduccion { get; set; }

            public DatosSolicitud()
            {
                PorcReduccion = new List<decimal>();
            }
        }

        


    }
}