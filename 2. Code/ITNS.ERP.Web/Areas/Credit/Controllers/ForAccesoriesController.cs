using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Data.Extensions;
using System.IO;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.Credit;
using System.Threading.Tasks;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class ForAccesoriesController : BaseController
    {
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreCelFotos> _CreCelFotosRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CreReferencias> _ReferenciasRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CreCelularEvaluacion> _CreCelularEvaluacionRepository;
        private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;

        private readonly IComboBox _ComboBoxExtensions;

        public ForAccesoriesController(
            IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreCelFotos> CreCelFotosRepository
            , IEntityBaseRepository<CreProducto> CreProductoRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreReferencias> ReferenciasRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CreCelularEvaluacion> CreCelularEvaluacionRepository
            , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , IUnitOfWork unitOfWork
            , IComboBox ComboBoxExtensions
        ) : base(unitOfWork)
        {
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreClienteRepository = CreClienteRepository;
            _CustomerRepository = CustomerRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyRepository = CompanyRepository;
            _ReferenciasRepository = ReferenciasRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _CreProductoRepository = CreProductoRepository;
            _CreCelularEvaluacionRepository = CreCelularEvaluacionRepository;
            _CreCelFotosRepository = CreCelFotosRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
        }

        public ActionResult Index()
        {
            List<CreClienteVM> clientes = new List<CreClienteVM>();
            foreach (var customer in _CreClienteRepository.GetAll())
            {
                CreClienteVM creClienteVM = new CreClienteVM(customer);
                creClienteVM.TieneCreditos = customer.Creditos.Any();
                clientes.Add(creClienteVM);
            }
            List<CreCelularEvaluacionVM> preguntas = new List<CreCelularEvaluacionVM>();
            foreach (var item in _CreCelularEvaluacionRepository.All.Where(a => a.Activo)) {

                //var evaluacion = new CreCelularEvaluacionVM();
                //evaluacion.Id = item.Id;
                //evaluacion.Pregunta = item.;
                //evaluacion.Reduccion = Convert.ToDecimal(item.Valor);
                //evaluacion.Evaluacion = true;
                preguntas.Add(new CreCelularEvaluacionVM(item));
            }
            ViewBag.Preguntas = preguntas;
            return View(clientes);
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

        public async Task<ActionResult> RequestApproval(DatosSolicitud Solicitud, HttpPostedFileBase[] Imagenes)
        {

            Solicitud.Status = "error";

            var result = new {
                status = "error",
                content = string.Empty,
                CreClienteId = string.Empty,
                CreProductoId = string.Empty,
                CreMontoCreditoPreAutorizado = string.Empty,
                IMEI = string.Empty,
                Reduccion = string.Empty
            };

            int ClienteId = Convert.ToInt32(Solicitud.ClienteId);

            var Cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);
            //if (Cliente.Creditos.Any())
            //{
            //    ViewBag.Error = " Verificar el historial de créditos asignados de este cliente.";
            //    return View("CreditGenericError");
            //}


            int ProductoId = Convert.ToInt32(Solicitud.ProductoId);

            List<decimal> PorcReduccion = new List<decimal>();

            string[] red = Solicitud.Reduccion.Split('|');
            for (var i = 0; i < red.Count(); i++) {
                if(!string.IsNullOrWhiteSpace(red[i]))
                {
                    PorcReduccion.Add(Convert.ToDecimal(red[i]));
                }
            }

            Solicitud.PorcReduccion = PorcReduccion;

            //decimal Reduccion = Convert.ToDecimal(Solicitud.Reduccion);

            var Respuesta = await CreditHelpers .CapCredit(ClienteId, ProductoId, Solicitud.PorcReduccion);

            var CreMontoCreditoPreAutorizado = Respuesta.CreditoaOtorgar;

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

                vm.TipoAdquisicion = "Accesorios";

                var template = _NotificationTemplateRepository.GetSingle(a => a.TemplateName == "NewCredit").Body;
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


                result = new { 
                    status = "success", 
                    content = template,

                    CreClienteId = ClienteId.ToString(),
                    CreProductoId = ProductoId.ToString(),
                    CreMontoCreditoPreAutorizado = CreMontoCreditoPreAutorizado.ToString(),
                    IMEI = Solicitud.IMEI,
                    Reduccion = Solicitud.Reduccion.ToString()
                };

                Solicitud.MontoCreditoPreAutorizado = CreMontoCreditoPreAutorizado;
                Solicitud.Respuesta = template;
                Solicitud.Status = "success";

            }

            return Json(Solicitud);
        }

        public async Task<ActionResult> RequestApprovalA(DatosSolicitud Solicitud, HttpPostedFileBase[] Imagenes) {

            int ClienteId = Convert.ToInt32(Solicitud.ClienteId);

            var Cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);
            if (Cliente.Creditos.Any())
            {
                ViewBag.Error = " Verificar el historial de créditos asignados de este cliente.";
                return View("CreditGenericError");
            }


            int ProductoId = Convert.ToInt32(Solicitud.ProductoId);

            decimal Reduccion = Convert.ToDecimal(Solicitud.Reduccion);

            var Respuesta = await CreditHelpers.CapCredit(ClienteId, ProductoId, Solicitud.PorcReduccion);

            var CreMontoCreditoPreAutorizado = Respuesta.CreditoaOtorgar;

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

                vm.TipoAdquisicion = "Accesorios";

                var template = _NotificationTemplateRepository.GetSingle(a => a.TemplateName == "NewCredit").Body;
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
        public ActionResult CreditoAsignado(DatosSolicitud Solicitud, HttpPostedFileBase[] imagenes) {

            CreCredito credito = new CreCredito();


            try
            {
                int ProductoId = Convert.ToInt32(Solicitud.ProductoId);
                int ClienteId = Convert.ToInt32(Solicitud.ClienteId);
                decimal MontoCreditoPreAutorizado = Convert.ToDecimal(Solicitud.MontoCreditoPreAutorizado);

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
                    credito.Tipo = TipoAdquisicion.Accesorios;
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

                    CreDispositivo creDispositivo = new CreDispositivo { 
                        CelMarca = Solicitud.Marca,
                        CelModelo = Solicitud.Modelo,
                        TipoCel = (TipoCel)Enum.ToObject(typeof(TipoCel), Convert.ToInt32(Solicitud.TipoCelular)),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        CreditoId_FK = credito.Id,
                        Estatus = EstatusDispositivo.Activo,
                        EstatusBloqueo = EstatusBloqueo.Desbloqueado,
                        IMEI1 = Solicitud.IMEI,
                        IMEI2 = Solicitud.IMEI,
                        NumSerie = Solicitud.IMEI,
                        InventarioId_FK = 0,
                        Propiedad = PropiedadDispositivo.Cliente
                    };
                    _CreDispositivoRepository.Add(creDispositivo);
                    _unitOfWork.Commit();

                    ImagenesTelefono(imagenes, creDispositivo.Id, credito.Id, ClienteId);


                    CreNewCreditVM vm = new CreNewCreditVM(credito);
                    vm.TipoAdquisicion = "Accesorios";

                    var template = _NotificationTemplateRepository.GetSingle(a => a.TemplateName == "NewCredit").Body;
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



                    ////string EncriptedId = EncryptionService.Encrypt(credito.Id.ToString());
                    //string EncriptedId = credito.Id.ToString();

                    //return RedirectToAction("CreditoAsignado", new { Id = EncriptedId });

                }

            }
            catch { }

            return View("Empty");


        }

        public ActionResult CreditoAsignado(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return View("Empty");
            }
            //string stringId = EncryptionService.Decrypt(Id);
            int intId = Convert.ToInt32(Id);
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == intId);
            if (credito == null)
            {
                return View("Empty");
            }
            CreNewCreditVM vm = new CreNewCreditVM(credito);
            vm.TipoAdquisicion = "Equipo";

            var template = _NotificationTemplateRepository.GetSingle(a => a.TemplateName == "NewCredit").Body;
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

        private void ImagenesTelefono(HttpPostedFileBase[] Imagenes, int DispositivoId, int CreditoId, int ClienteId)
        {

            int i = 0;
            foreach (var Archivo in Imagenes)
            {
                if (Archivo != null)
                {
                    var NombreArchivo = Path.GetFileName(Archivo.FileName);
                    if (NombreArchivo.Length > 0)
                    {
                        try
                        {
                            //  ~/Files/[CompanyId]/Credit/Customer/[CustomerId]/Credit/ForAccesories/[CreditId]
                            string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCreditoAccesorios");
                            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
                            Folder = Folder.Replace("[CreditId]", CreditoId.ToString());
                            Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
                            Folder = Folder.Replace("~", "");
                            Directory.CreateDirectory(Server.MapPath(Folder));
                            string FilePath = Folder + "/" + Archivo.FileName;
                            string fullPath = Server.MapPath(FilePath);
                            Archivo.SaveAs(fullPath);

                            DateTime dt = DateTime.Now;

                            CreCelFotos creCelFotos = new CreCelFotos
                            { 
                                Created_Date = dt,
                                Created_User = CurrentUserId,
                                DispositivoId_FK = DispositivoId,
                                Activo = true,
                                FechaAlta = dt,
                                Nombre = Archivo.FileName,
                                FotoPath = Folder
                            };
                            _CreCelFotosRepository.Add(creCelFotos);
                            _unitOfWork.Commit();
                        }
                        catch { }
                    }
                }
                i++;
            }
        }

        private bool GuardarArchivoCredito(HttpPostedFileBase Archivo, int CreditoId, string Tipo)
        {
            bool result = true;
            try
            {
                string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCredito" + Tipo);
                Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
                Folder = Folder.Replace("[CreditId]", CreditoId.ToString());
                Folder = Folder.Replace("~", "");
                Directory.CreateDirectory(Server.MapPath(Folder));
                string FilePath = Folder + "/" + Archivo.FileName;
                string fullPath = Server.MapPath(FilePath);
                Archivo.SaveAs(fullPath);
            }
            catch { result = false; }

            return result;
        }

        private string RutaImagenes(int CreditId, string Tipo)
        {
            string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCredito" + Tipo);
            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
            Folder = Folder.Replace("[CreditId]", CreditId.ToString());
            Folder = Folder.Replace("~", "");
            return Folder + "/";
        }


        public class DatosSolicitud { 
            public string ClienteId { get; set; }
            public string ProductoId { get; set; }
            public string Reduccion { get; set; }
            public string Marca { get; set; }
            public string Modelo{ get; set; }
            public string IMEI { get; set; }
            public string TipoCelular { get; set; }
            public decimal MontoCreditoPreAutorizado { get; set; }
            public string Respuesta { get; set; }
            public string Status { get; set; }
            public List<decimal> PorcReduccion { get; set; }
        }



    }
}