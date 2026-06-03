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
using ITNS.ERP.Data.Extensions;
using System.IO;
using System.Globalization;
using System.Threading;
using System.Data.Entity;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class ConfigController : BaseController
    {
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<CreContratos> _ContratosRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CreProducto> _ProductoRepository;
        private readonly IEntityBaseRepository<CreRangoBuro> _RangoBuroRepository;
        private readonly IEntityBaseRepository<CreProdComisiones> _ComisionesRepository;
        private readonly IEntityBaseRepository<CreProdPlazos> _PlazosRepository;
        private readonly IEntityBaseRepository<CreCelularEvaluacion> _CreCelularEvaluacionRepository;

        public ConfigController(
            IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<CreContratos> ContratosRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CreProducto> ProductoRepository
            , IEntityBaseRepository<CreRangoBuro> RangoBuroRepository
            , IEntityBaseRepository<CreProdComisiones> ComisionesRepository
            , IEntityBaseRepository<CreProdPlazos> PlazosRepository
            , IEntityBaseRepository<CreCelularEvaluacion> CreCelularEvaluacionRepository
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _ContratosRepository = ContratosRepository;
            _ProductoRepository = ProductoRepository;
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CompanyRepository = CompanyRepository;
            _RangoBuroRepository = RangoBuroRepository;
            _ComisionesRepository = ComisionesRepository;
            _PlazosRepository = PlazosRepository;
            _CreCelularEvaluacionRepository = CreCelularEvaluacionRepository;
            _UserRepository = UserRepository;
        }


        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {

            List<CreParametrosVM> Operacion = new List<CreParametrosVM>();

            var ModoOperacion = _CreParametrosRepository.All.AsNoTracking().Where(a => a.Categoria == "ParametrosGenerales" && a.Nombre == "ModoOperacion").FirstOrDefault();
            if (ModoOperacion != null)
                Operacion.Add(new CreParametrosVM(ModoOperacion));

            foreach (var item in _CreParametrosRepository.All.AsNoTracking().Where(a => a.Categoria == "Operacion"))
                Operacion.Add(new CreParametrosVM(item));

            ViewBag.Operacion = Operacion;

            return View();
        }

        #region Operacion

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public ActionResult ActualizarParametros(FormCollection form)
        {
            foreach(var key in form.Keys)
            {
                if (key.ToString() == "__RequestVerificationToken") continue;

                var arr = key.ToString().Split('.');

                var Categoria = arr[0].Trim();
                var Nombre = arr[1].Trim();

                var param = _CreParametrosRepository.GetSingle(a => a.Categoria == Categoria && a.Nombre == Nombre);
                if (param != null)
                {
                    var valor = form[key.ToString()].ToString();
                    if(valor== "true,false")
                    {
                        valor = "True";
                    }
                    if (valor == "false")
                    {
                        valor = "False";
                    }
                    param.Valor = valor;
                    _CreParametrosRepository.Edit(param);
                }
            }
            _unitOfWork.Commit();
            return RedirectToAction("Index");
        }

        #endregion

        #region EvaluacionEquipo

        public ActionResult EvaluacionEquipos() {

            ViewBag.CreateAction = "/CrearEvaluacionEquipo";
            ViewBag.ActionMenuUrl = "/Credit/Config/EvaluacionEquipos";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<CreParametrosVM> parameters = new List<CreParametrosVM>();
            ICollection<CreCelularEvaluacionVM> evaluaciones = new List<CreCelularEvaluacionVM>();

            try
            {
                foreach (var item in _CreCelularEvaluacionRepository.GetAll().Where(a => a.Activo))
                    evaluaciones.Add(new CreCelularEvaluacionVM(item));


                foreach (var item in _CreParametrosRepository.GetAll().Where(a=>a.Nombre == "EvaluacionEquipo"))
                    parameters.Add(new CreParametrosVM(item));
            }
            catch { }

            return View("EvaluacionEquipos", evaluaciones);


        }

        public ActionResult CrearEvaluacionEquipo()
        {
            ViewBag.ActionMenuUrl = "/Credit/Config/EvaluacionEquipos";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.New + " " + Resource.Parameter;
            ViewBag.Action = "CrearEvaluacionEquipo";

            //CreParametrosVM vm = new CreParametrosVM();
            CreCelularEvaluacionVM vm = new CreCelularEvaluacionVM();
            vm.Nombre = "EvaluacionEquipo";
            vm.Activo = true;

            return View("EvaluacionEquipo", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CrearEvaluacionEquipo(CreCelularEvaluacionVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    CreCelularEvaluacion evaluacion = new CreCelularEvaluacion();
                    //CreParametros CreParametro = new CreParametros();
                    evaluacion.SetData(vm, CurrentUserId, true);

                    _CreCelularEvaluacionRepository.Add(evaluacion);
                    _unitOfWork.Commit();

                    return RedirectToAction("EvaluacionEquipos");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/Credit/Config/EvaluacionEquipos";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Parameter;
            ViewBag.Action = "CrearEvaluacionEquipo";

            return View("EvaluacionEquipo", vm);
        }

        public ActionResult EditarEvaluacionEquipo(int Id)
        {
            ViewBag.ActionMenuUrl = "/Credit/Config/EvaluacionEquipos";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Catalog + ": " + Resource.New + " " + Resource.Parameter;
            ViewBag.Action = "EditarEvaluacionEquipo";

            CreCelularEvaluacionVM vm = new CreCelularEvaluacionVM();
            try
            {
                var Parameter = _CreCelularEvaluacionRepository.GetSingle(a => a.Id == Id);
                if (Parameter == null)
                    return RedirectToAction("Index");

                vm = new CreCelularEvaluacionVM(Parameter);
            }
            catch { }

            return View("EvaluacionEquipo", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarEvaluacionEquipo(CreCelularEvaluacionVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    CreCelularEvaluacion evaluacion = new CreCelularEvaluacion();
                    evaluacion.SetData(vm, CurrentUserId, false);
                    _CreCelularEvaluacionRepository.Edit(evaluacion);
                    _unitOfWork.Commit();

                    return RedirectToAction("EvaluacionEquipos");
                }
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            ViewBag.ActionMenuUrl = "/Credit/Config/EvaluacionEquipos";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Parameter;
            ViewBag.Action = "EditarEvaluacionEquipo";

            return View("EvaluacionEquipo", vm);
        }

        #endregion

        #region EnvioCorreo

        public ActionResult EnvioCorreoA() {
            ViewBag.Action = "EnvioCorreo";
            CreParametroEnvioCorreoVM vm = new CreParametroEnvioCorreoVM();

            var CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == "EnvioCorreo" && a.Descripcion == "DiasPrevios");
            if (CreParametro != null) {
                vm.DiasPrevios = Convert.ToInt32(CreParametro.Valor);
            }

            CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == "EnvioCorreo" && a.Descripcion == "Email");
            if (CreParametro != null)
            {
                vm.Email = Convert.ToBoolean(CreParametro.Valor);
            }

            CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == "EnvioCorreo" && a.Descripcion == "SMS");
            if (CreParametro != null)
            {
                vm.SMS = Convert.ToBoolean(CreParametro.Valor);
            }

            CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == "EnvioCorreo" && a.Descripcion == "WhatsApp");
            if (CreParametro != null)
            {
                vm.WhatsApp = Convert.ToBoolean(CreParametro.Valor);
            }


            return View("EnvioCorreo", vm);
        }


        [Authorize(Roles = "Admin")]
        public ActionResult EnvioCorreo()
        {
            string Categoria = "EnvioCorreo";
            List<CreParametrosVM> vm = new List<CreParametrosVM>();
            foreach (var parametro in _CreParametrosRepository.GetAll().Where(a => a.Categoria == Categoria))
            {
                User _userCreated = null;
                User _userModified = null;
                var param = new CreParametrosVM(parametro);
                _userCreated = _UserRepository.GetSingle(a => a.Id == parametro.Created_User);
                if (parametro.Modified_User != null)
                {
                    _userModified = _UserRepository.GetSingle(a => a.Id == parametro.Modified_User);
                }
                if (_userCreated != null)
                {
                    param.Created_User_Name = _userCreated.FullName;
                }
                if (_userModified != null)
                {
                    param.Modified_User_Name = _userModified.FullName;
                }
                vm.Add(param);
            }
            ViewBag.TextoCategoria = "Envío de correo";
            return View("ParametrosGenerales", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EnvioCorreo(CreParametroEnvioCorreoVM vm)
        {
            ViewBag.Action = "EnvioCorreo";
            string NombreParametro = "EnvioCorreo";
            string DescripcionParametro = string.Empty;

            try
            {
                CreParametrosVM data = new CreParametrosVM();

                DescripcionParametro = "DiasPrevios";
                var CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                if (CreParametro == null)
                {
                    CreParametro = new CreParametros();
                    data.Categoria = NombreParametro;
                    data.Nombre = NombreParametro;
                    data.Descripcion = DescripcionParametro;
                    data.Valor = vm.DiasPrevios.ToString();
                    data.Activo = true;
                    CreParametro.SetData(data, CurrentUserId, true);
                    _CreParametrosRepository.Add(CreParametro);
                }
                else {
                    data.Id = CreParametro.Id;
                    data.Categoria = NombreParametro;
                    data.Nombre = NombreParametro;
                    data.Descripcion = DescripcionParametro;
                    data.Valor = vm.DiasPrevios.ToString();
                    data.Activo = true;
                    data.Created_Date = CreParametro.Created_Date;
                    data.Created_User = CreParametro.Created_User;
                    CreParametro.SetData(data, CurrentUserId, false);
                    _CreParametrosRepository.Edit(CreParametro);
                }

                DescripcionParametro = "Email";
                CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                if (CreParametro == null)
                {
                    CreParametro = new CreParametros();
                    data.Categoria = NombreParametro;
                    data.Nombre = NombreParametro;
                    data.Descripcion = DescripcionParametro;
                    data.Valor = vm.Email.ToString();
                    data.Activo = true;
                    CreParametro.SetData(data, CurrentUserId, true);
                    _CreParametrosRepository.Add(CreParametro);
                }
                else
                {
                    data.Id = CreParametro.Id;
                    data.Categoria = NombreParametro;
                    data.Nombre = NombreParametro;
                    data.Descripcion = DescripcionParametro;
                    data.Valor = vm.Email.ToString();
                    data.Activo = true;
                    data.Created_Date = CreParametro.Created_Date;
                    data.Created_User = CreParametro.Created_User;
                    CreParametro.SetData(data, CurrentUserId, false);
                    _CreParametrosRepository.Edit(CreParametro);
                }

                DescripcionParametro = "SMS";
                CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                if (CreParametro == null)
                {
                    CreParametro = new CreParametros();
                    data.Categoria = NombreParametro;
                    data.Nombre = NombreParametro;
                    data.Descripcion = DescripcionParametro;
                    data.Valor = vm.SMS.ToString();
                    data.Activo = true;
                    CreParametro.SetData(data, CurrentUserId, true);
                    _CreParametrosRepository.Add(CreParametro);
                }
                else
                {
                    data.Id = CreParametro.Id;
                    data.Categoria = NombreParametro;
                    data.Nombre = NombreParametro;
                    data.Descripcion = DescripcionParametro;
                    data.Valor = vm.SMS.ToString();
                    data.Activo = true;
                    data.Created_Date = CreParametro.Created_Date;
                    data.Created_User = CreParametro.Created_User;
                    CreParametro.SetData(data, CurrentUserId, false);
                    _CreParametrosRepository.Edit(CreParametro);
                }

                DescripcionParametro = "WhatsApp";
                CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                if (CreParametro == null)
                {
                    CreParametro = new CreParametros();
                    data.Categoria = NombreParametro;
                    data.Nombre = NombreParametro;
                    data.Descripcion = DescripcionParametro;
                    data.Valor = vm.WhatsApp.ToString();
                    data.Activo = true;
                    CreParametro.SetData(data, CurrentUserId, true);
                    _CreParametrosRepository.Add(CreParametro);
                }
                else
                {
                    data.Id = CreParametro.Id;
                    data.Categoria = NombreParametro;
                    data.Nombre = NombreParametro;
                    data.Descripcion = DescripcionParametro;
                    data.Valor = vm.WhatsApp.ToString();
                    data.Activo = true;
                    data.Created_Date = CreParametro.Created_Date;
                    data.Created_User = CreParametro.Created_User;
                    CreParametro.SetData(data, CurrentUserId, false);
                    _CreParametrosRepository.Edit(CreParametro);
                }
                _unitOfWork.Commit();

            }
            catch { }

            return RedirectToAction("EnvioCorreo");

        }
        #endregion

        #region Parametros
        
        [Authorize (Roles="Admin")]
        public ActionResult Parametros() {
            
            List<CreParametrosVM> vm = new List<CreParametrosVM>();
            foreach (var parametro in _CreParametrosRepository.All) {
                vm.Add(new CreParametrosVM(parametro));
            }
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult CrearParametro()
        {
            ViewBag.Action = "Crear";
            CreParametrosVM vm = new CreParametrosVM();

            return View("Parametro", vm);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Parametro(string Id)
        {

            if (string.IsNullOrWhiteSpace(Id)) return RedirectToAction("Parametros");

            int int_Id = Convert.ToInt32(Id);
            var parametro = _CreParametrosRepository.GetSingle(a => a.Id == int_Id);
            if (parametro == null) return RedirectToAction("Paramestros");

            ViewBag.Action = "Editar";
            CreParametrosVM vm = new CreParametrosVM(parametro);
            ViewBag.Categoria = parametro.Categoria;

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult Parametro(CreParametrosVM vm)
        {
            bool IsNew = true;
            CreParametros parametro = null;
            if (vm.Id == 0)
            {
                parametro = new CreParametros();
            }
            else
            {
                IsNew = false;
                parametro = _CreParametrosRepository.GetSingle(a => a.Id == vm.Id);
            }

            if (parametro == null) return RedirectToAction("Parametros");

            try
            {
                parametro.SetData(vm, CurrentUserId, IsNew);
                if (IsNew)
                {
                    parametro.Activo = true;
                    _CreParametrosRepository.Add(parametro);
                }
                else
                {
                    _CreParametrosRepository.Edit(parametro);
                }
                _unitOfWork.Commit();
                return RedirectToAction("Parametros");
            }
            catch { }

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult EliminarParametro(string Id)
        {

            var result = new { };

            if (!string.IsNullOrWhiteSpace(Id)) 
            {
                int int_Id = Convert.ToInt32(Id);
                var parametro = _CreParametrosRepository.GetSingle(a => a.Id == int_Id);
                if (parametro != null)
                {
                    _CreParametrosRepository.Delete(parametro);
                    _unitOfWork.Commit();
                }
            }


            return Json(result);

        }

        #endregion

        #region ParametrosGenerales

        public ActionResult ParametrosGeneralesA() {

            CreParametrosGeneralesVM vm = new CreParametrosGeneralesVM();

            ViewBag.Action = "ParametrosGenerales";
            string Categoria = "ParametrosGenerales";

            vm.MontoPreAutorizacion = ValorParametroGeneral(Categoria, "MontoPreAutorización");
            vm.DiasVigenciaCreditoAutorizado = ValorParametroGeneral(Categoria, "DiasVigenciaCreditoAutorizado");
            vm.DiasVigenciaConsultaBuroCredito = ValorParametroGeneral(Categoria, "DiasVigenciaConsultaBuroCredito");
            vm.MesesVigenciaINE = ValorParametroGeneral(Categoria, "MesesVigenciaINE");
            vm.MesesVigenciaComprobanteDomicilio = ValorParametroGeneral(Categoria, "MesesVigenciaComprobanteDomicilio");
            vm.HorasVigenciaCodigoBarrasPago = ValorParametroGeneral(Categoria, "HorasVigenciaCodigoBarrasPago");
            vm.DiasPermitirCancelacionCredito = ValorParametroGeneral(Categoria, "DiasPermitirCancelacionCredito");
            vm.PorcentajeReduccionClienteSinBuroCredito = ValorParametroGeneral(Categoria, "PorcentajeReduccionClienteSinBuroCredito");


            return View(vm);
        }

        public ActionResult ParametrosGenerales() {
            string Categoria = "ParametrosGenerales";
            List<CreParametrosVM> vm = new List<CreParametrosVM>();
            foreach (var parametro in _CreParametrosRepository.GetAll().Where(a => a.Categoria == Categoria))
            {
                User _userCreated = null;
                User _userModified = null;
                var param = new CreParametrosVM(parametro);
                _userCreated = _UserRepository.GetSingle(a => a.Id == parametro.Created_User);
                if (parametro.Modified_User != null)
                {
                    _userModified = _UserRepository.GetSingle(a => a.Id == parametro.Modified_User);
                }
                if (_userCreated != null)
                {
                    param.Created_User_Name = _userCreated.FullName;
                }
                if (_userModified != null)
                {
                    param.Modified_User_Name = _userModified.FullName;
                }
                vm.Add(param);
            }
            ViewBag.TextoCategoria = "Parámetros Generales";

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ParametrosGenerales(CreParametrosGeneralesVM vm)
        {
            ViewBag.Action = "ParametrosGenerales";
            string Categoria = "ParametrosGenerales";
            string NombreParametro = "ParametrosGenerales";
            string DescripcionParametro = string.Empty;

            try
            {

                if (ModelState.IsValid) {

                    CreParametrosVM data = new CreParametrosVM();

                    NombreParametro = "MontoPreAutorización";
                    var CreParametro = _CreParametrosRepository.GetSingle(a=>a.Categoria==Categoria && a.Nombre == NombreParametro);
                    if (CreParametro == null)
                    {
                        CreParametro = new CreParametros();
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.MontoPreAutorizacion.ToString();
                        data.Activo = true;
                        CreParametro.SetData(data, CurrentUserId, true);
                        _CreParametrosRepository.Add(CreParametro);
                    }
                    else
                    {
                        data.Id = CreParametro.Id;
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.MontoPreAutorizacion.ToString();
                        data.Activo = true;
                        data.Created_Date = CreParametro.Created_Date;
                        data.Created_User = CreParametro.Created_User;
                        CreParametro.SetData(data, CurrentUserId, false);
                        _CreParametrosRepository.Edit(CreParametro);
                    }

                    //DescripcionParametro = "DiasVigenciaCreditoAutorizado";
                    //CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                    NombreParametro = "DiasVigenciaCreditoAutorizado";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Categoria == Categoria && a.Nombre == NombreParametro);


                    if (CreParametro == null)
                    {
                        CreParametro = new CreParametros();
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.DiasVigenciaCreditoAutorizado.ToString();
                        data.Activo = true;
                        CreParametro.SetData(data, CurrentUserId, true);
                        _CreParametrosRepository.Add(CreParametro);
                    }
                    else
                    {
                        data.Id = CreParametro.Id;
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.DiasVigenciaCreditoAutorizado.ToString();
                        data.Activo = true;
                        data.Created_Date = CreParametro.Created_Date;
                        data.Created_User = CreParametro.Created_User;
                        CreParametro.SetData(data, CurrentUserId, false);
                        _CreParametrosRepository.Edit(CreParametro);
                    }

                    //DescripcionParametro = "DiasVigenciaConsultaBuroCredito";
                    //CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                    NombreParametro = "DiasVigenciaConsultaBuroCredito";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Categoria == Categoria && a.Nombre == NombreParametro);
                    if (CreParametro == null)
                    {
                        CreParametro = new CreParametros();
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.DiasVigenciaConsultaBuroCredito.ToString();
                        data.Activo = true;
                        CreParametro.SetData(data, CurrentUserId, true);
                        _CreParametrosRepository.Add(CreParametro);
                    }
                    else
                    {
                        data.Id = CreParametro.Id;
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.DiasVigenciaConsultaBuroCredito.ToString();
                        data.Activo = true;
                        data.Created_Date = CreParametro.Created_Date;
                        data.Created_User = CreParametro.Created_User;
                        CreParametro.SetData(data, CurrentUserId, false);
                        _CreParametrosRepository.Edit(CreParametro);
                    }

                    //DescripcionParametro = "MesesVigenciaINE";
                    //CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                    NombreParametro = "MesesVigenciaINE";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Categoria == Categoria && a.Nombre == NombreParametro);
                    if (CreParametro == null)
                    {
                        CreParametro = new CreParametros();
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.MesesVigenciaINE.ToString();
                        data.Activo = true;
                        CreParametro.SetData(data, CurrentUserId, true);
                        _CreParametrosRepository.Add(CreParametro);
                    }
                    else
                    {
                        data.Id = CreParametro.Id;
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.MesesVigenciaINE.ToString();
                        data.Activo = true;
                        data.Created_Date = CreParametro.Created_Date;
                        data.Created_User = CreParametro.Created_User;
                        CreParametro.SetData(data, CurrentUserId, false);
                        _CreParametrosRepository.Edit(CreParametro);
                    }

                    //DescripcionParametro = "MesesVigenciaComprobanteDomicilio";
                    //CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                    NombreParametro = "MesesVigenciaComprobanteDomicilio";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Categoria == Categoria && a.Nombre == NombreParametro);
                    if (CreParametro == null)
                    {
                        CreParametro = new CreParametros();
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.MesesVigenciaComprobanteDomicilio.ToString();
                        data.Activo = true;
                        CreParametro.SetData(data, CurrentUserId, true);
                        _CreParametrosRepository.Add(CreParametro);
                    }
                    else
                    {
                        data.Id = CreParametro.Id;
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.MesesVigenciaComprobanteDomicilio.ToString();
                        data.Activo = true;
                        data.Created_Date = CreParametro.Created_Date;
                        data.Created_User = CreParametro.Created_User;
                        CreParametro.SetData(data, CurrentUserId, false);
                        _CreParametrosRepository.Edit(CreParametro);
                    }


                    //DescripcionParametro = "HorasVigenciaCodigoBarrasPago";
                    //CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                    NombreParametro = "HorasVigenciaCodigoBarrasPago";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Categoria == Categoria && a.Nombre == NombreParametro);
                    if (CreParametro == null)
                    {
                        CreParametro = new CreParametros();
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.HorasVigenciaCodigoBarrasPago.ToString();
                        data.Activo = true;
                        CreParametro.SetData(data, CurrentUserId, true);
                        _CreParametrosRepository.Add(CreParametro);
                    }
                    else
                    {
                        data.Id = CreParametro.Id;
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.HorasVigenciaCodigoBarrasPago.ToString();
                        data.Activo = true;
                        data.Created_Date = CreParametro.Created_Date;
                        data.Created_User = CreParametro.Created_User;
                        CreParametro.SetData(data, CurrentUserId, false);
                        _CreParametrosRepository.Edit(CreParametro);
                    }

                    //DescripcionParametro = "DiasPermitirCancelacionCredito";
                    //CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                    NombreParametro = "DiasPermitirCancelacionCredito";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Categoria == Categoria && a.Nombre == NombreParametro);
                    if (CreParametro == null)
                    {
                        CreParametro = new CreParametros();
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.DiasPermitirCancelacionCredito.ToString();
                        data.Activo = true;
                        CreParametro.SetData(data, CurrentUserId, true);
                        _CreParametrosRepository.Add(CreParametro);
                    }
                    else
                    {
                        data.Id = CreParametro.Id;
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.DiasPermitirCancelacionCredito.ToString();
                        data.Activo = true;
                        data.Created_Date = CreParametro.Created_Date;
                        data.Created_User = CreParametro.Created_User;
                        CreParametro.SetData(data, CurrentUserId, false);
                        _CreParametrosRepository.Edit(CreParametro);
                    }

                    //DescripcionParametro = "PorcentajeReduccionClienteSinBuroCredito";
                    //CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                    NombreParametro = "PorcentajeReduccionClienteSinBuroCredito";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Categoria == Categoria && a.Nombre == NombreParametro);
                    if (CreParametro == null)
                    {
                        CreParametro = new CreParametros();
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.PorcentajeReduccionClienteSinBuroCredito.ToString();
                        data.Activo = true;
                        CreParametro.SetData(data, CurrentUserId, true);
                        _CreParametrosRepository.Add(CreParametro);
                    }
                    else
                    {
                        data.Id = CreParametro.Id;
                        data.Categoria = NombreParametro;
                        data.Nombre = NombreParametro;
                        data.Descripcion = DescripcionParametro;
                        data.Valor = vm.PorcentajeReduccionClienteSinBuroCredito.ToString();
                        data.Activo = true;
                        data.Created_Date = CreParametro.Created_Date;
                        data.Created_User = CreParametro.Created_User;
                        CreParametro.SetData(data, CurrentUserId, false);
                        _CreParametrosRepository.Edit(CreParametro);
                    }


                    _unitOfWork.Commit();

                    return RedirectToAction("ParametrosGenerales");

                }


            }
            catch(Exception ex) { }

            ViewBag.Action = "ParametrosGenerales";

            return View(vm);

        }

        public ActionResult Param(string Id)
        {

            if (string.IsNullOrWhiteSpace(Id))
            {
                ViewBag.Error = "No se especificó el parámetro necesario.";
                return View("CreditGenericError");
            }

            int int_Id = Convert.ToInt32(Id);
            var parametro = _CreParametrosRepository.GetSingle(a => a.Id == int_Id);
            if (parametro == null)
            {
                ViewBag.Error = "No existe registro con el Id proporcionado.";
                return View("CreditGenericError");
            }

            ViewBag.Action = "Editar";
            CreParametrosVM vm = new CreParametrosVM(parametro);
            ViewBag.Categoria = parametro.Categoria;


            if (parametro.Nombre == "ModoOperacion")
            {
                return View("ModoOperacion", vm);
            }

            return View(vm);
        }

        [HttpPost]
        public ActionResult Param(CreParametrosVM vm)
        {
            bool IsNew = true;
            CreParametros parametro = null;
            if (vm.Id == 0)
            {
                parametro = new CreParametros();
            }
            else
            {
                IsNew = false;
                parametro = _CreParametrosRepository.GetSingle(a => a.Id == vm.Id);
            }

            //parametro = _CreParametrosRepository.GetSingle(a => a.Id == vm.Id);
            if (parametro == null) return RedirectToAction(vm.Categoria);

            ViewBag.Action = "Editar";

            try
            {
                //if(!ValidarValor(vm)) { return View(vm); }

                if (ModelState.IsValid) {
                    parametro.SetData(vm, CurrentUserId, IsNew);
                    if (IsNew)
                    {
                        _CreParametrosRepository.Add(parametro);
                    }
                    else
                    {
                        _CreParametrosRepository.Edit(parametro);
                    }
                    _unitOfWork.Commit();
                    return RedirectToAction(vm.Categoria);
                }

            }
            catch (Exception ex) { ModelState.AddModelError("", ex.Message); }

            return View(vm);
        }
        #endregion

        #region Contratos

        public ActionResult ContratosA() {
            //ViewBag.CreateAction = "/CrearContrato";
            //ViewBag.ActionMenuUrl = "/Credit/Config/Contratos";
            //ViewBag.ActionMenuOperation = "Detail";

            ICollection<CreContratosVM> vm = new List<CreContratosVM>();
            var contratos = _ContratosRepository.GetAll();
            if (contratos == null || contratos.Count()==0)
            {
                CreContratosVM item;
                item = new CreContratosVM
                {
                    Activo = true,
                    FilePath = string.Empty,
                    Id = -1,
                    Nombre = "Contrato Equipo",
                };
                vm.Add(item);
                item = new CreContratosVM
                {
                    Activo = true,
                    FilePath = string.Empty,
                    Id = -1,
                    Nombre = "Contrato Accesorios",
                };
                vm.Add(item);
                item = new CreContratosVM
                {
                    Activo = true,
                    FilePath = string.Empty,
                    Id = -1,
                    Nombre = "Swap Equipo",
                };
                vm.Add(item);
            }
            else {
                foreach (var contrato in contratos)
                {
                    vm.Add(new CreContratosVM(contrato));
                }
            }

            return View(vm);
        }

        public ActionResult Contratos()
        {
            string Categoria = "Contratos";
            List<CreParametrosVM> vm = new List<CreParametrosVM>();
            foreach (var parametro in _CreParametrosRepository.GetAll().Where(a => a.Categoria == Categoria))
            {
                User _userCreated = null;
                User _userModified = null;
                var param = new CreParametrosVM(parametro);
                _userCreated = _UserRepository.GetSingle(a => a.Id == parametro.Created_User);
                if (parametro.Modified_User != null)
                {
                    _userModified = _UserRepository.GetSingle(a => a.Id == parametro.Modified_User);
                }
                if (_userCreated != null)
                {
                    param.Created_User_Name = _userCreated.FullName;
                }
                if (_userModified != null)
                {
                    param.Modified_User_Name = _userModified.FullName;
                }
                vm.Add(param);
            }
            ViewBag.TextoCategoria = "Plantilla de contratos";
            return View("ParametrosGenerales", vm);
        }


        [HttpPost]
        public ActionResult Contratos(List<CreContratosVM> vm)
        {
            try
            {
                foreach (var item in vm)
                {
                    CreContratos contrato;
                    if (item.Id == -1)
                    {
                        if (item.Archivo != null) {
                            if (GuardarArchivo(item.Archivo))
                            {
                                item.FilePath = item.Archivo.FileName;
                                contrato = new CreContratos();
                                contrato.SetData(item, CurrentUserId, true);
                                _ContratosRepository.Add(contrato);
                            }
                        }
                    }
                    else
                    {
                        contrato = _ContratosRepository.GetSingle(a => a.Id == item.Id);
                        if (contrato != null)
                        {
                            if (item.Archivo != null) {
                                if (GuardarArchivo(item.Archivo))
                                {
                                    item.FilePath = item.Archivo.FileName;
                                    contrato.SetData(item, CurrentUserId, false);
                                    _ContratosRepository.Edit(contrato);
                                }
                            }
                        }
                    }
                }
                _unitOfWork.Commit();
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return RedirectToAction("Contratos");
        }

        public ActionResult CrearContrato()
        {
            ViewBag.ActionMenuUrl = "/Admin/Parameter/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.New + " " + Resource.Parameter;
            ViewBag.Action = "CrearContrato";

            CreParametrosVM vm = new CreParametrosVM();
            vm.Nombre = "Contrato";
            vm.Activo = true;

            return View("Contrato", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CrearContrato(HttpPostedFileBase Archivo, string Descripcion)
        {
            ViewBag.ActionMenuUrl = "/Credit/Config/Contratos";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.New + " " + Resource.Parameter;
            ViewBag.Action = "CrearContrato";

            var Nombrearchivo = Path.GetFileName(Archivo.FileName);
            if (Nombrearchivo.Length > 0)
            {

                try
                {
                    //~/Files/Credit/Contract/company
                    string DefaulFolder = _ParameterRepository.GetParameter("Credit", "ContractFiles");
                    string ContractsFolder = DefaulFolder + "/" + CurrentCompanyId + "/";
                    Directory.CreateDirectory(Server.MapPath(ContractsFolder));
                    string FilePath = ContractsFolder + Nombrearchivo;
                    string fullPath = Server.MapPath(FilePath);

                    Archivo.SaveAs(fullPath);
                    CreParametros CreParametro = new CreParametros();
                    CreParametro.Nombre = "Contrato";
                    CreParametro.Descripcion = Descripcion;
                    CreParametro.Valor = Nombrearchivo;
                    CreParametro.Activo = true;
                    CreParametro.Created_User = CurrentUserId;
                    CreParametro.Created_Date = DateTime.Now;
                    _CreParametrosRepository.Add(CreParametro);
                    _unitOfWork.Commit();
                }
                catch { }


            }

            return RedirectToAction("Contratos");
        }

        public ActionResult EditarContrato(int Id)
        {
            ViewBag.ActionMenuUrl = "/Credit/Config/Contratos";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Catalog + ": " + Resource.New + " " + Resource.Parameter;
            ViewBag.Action = "EditarContrato";

            CreParametrosVM vm = new CreParametrosVM();
            try
            {
                var Parameter = _CreParametrosRepository.GetSingle(a => a.Id == Id);
                if (Parameter == null)
                    return RedirectToAction("Index");

                vm = new CreParametrosVM(Parameter);
            }
            catch { }

            return View("Contrato", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarContrato(HttpPostedFileBase Archivo, string Descripcion, int Id, bool Activo)
        {
            ViewBag.ActionMenuUrl = "/Credit/Config/Contratos";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.New + " " + Resource.Parameter;
            ViewBag.Action = "CrearContrato";


            var CreParametro = _CreParametrosRepository.GetSingle(a => a.Id == Id);
            if (CreParametro == null)
                return RedirectToAction("Contratos");

            if (Archivo != null) {
                var Nombrearchivo = Path.GetFileName(Archivo.FileName);
                if (Nombrearchivo.Length > 0)
                {

                    try
                    {
                        //~/Files/Credit/Contract/company
                        string DefaulFolder = _ParameterRepository.GetParameter("Credit", "ContractFiles");
                        string ContractsFolder = DefaulFolder + "/" + CurrentCompanyId + "/";
                        Directory.CreateDirectory(Server.MapPath(ContractsFolder));
                        string FilePath = ContractsFolder + Nombrearchivo;
                        string fullPath = Server.MapPath(FilePath);

                        Archivo.SaveAs(fullPath);


                        CreParametro.Descripcion = Descripcion;
                        CreParametro.Valor = Nombrearchivo;

                    }
                    catch { }

                }
            }


            CreParametro.Activo = Activo;
            CreParametro.Modified_User = CurrentUserId;
            CreParametro.Modified_Date = DateTime.Now;
            _CreParametrosRepository.Edit(CreParametro);
            _unitOfWork.Commit();

            return RedirectToAction("Contratos");
        }

        #endregion

        #region Productos

        public ActionResult Productos() {

            ViewBag.CreateAction = "/CrearProducto";
            //ViewBag.ActionMenuUrl = "/Credit/Config/Productos";
            //ViewBag.ActionMenuOperation = "Detail";

            ICollection<CreProductoVM>  productos = new List<CreProductoVM>();

            try
            {
                foreach (var item in _ProductoRepository.GetAll())
                    productos.Add(new CreProductoVM(item));
            }
            catch(Exception ex) { ViewBag.Error = ex.Message; return View("CreditGenericError"); }

            return View(productos);
        }

        [HttpPost]
        public ActionResult Productos(int? StatusId)
        {

            ViewBag.CreateAction = "/CrearProducto";
            //ViewBag.ActionMenuUrl = "/Credit/Config/Productos";
            //ViewBag.ActionMenuOperation = "Detail";

            ICollection<CreProductoVM> productos = new List<CreProductoVM>();

            try
            {
                foreach (var item in _ProductoRepository.FilterBy(CurrentCompanyId, StatusId))
                    productos.Add(new CreProductoVM(item));
            }
            catch (Exception ex) { ViewBag.Error = ex.Message; return View("CreditGenericError"); }

            return View(productos);
        }

        public ActionResult CrearProducto()
        {
            //ViewBag.CreateAction = "/CrearProducto";
            //ViewBag.ActionMenuUrl = "/Credit/Config/Productos";
            //ViewBag.ActionMenuOperation = "Detail";

            ViewBag.Action = "CrearProducto";
            CreProductoVM vm = new CreProductoVM();
            return View("Producto", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CrearProducto(CreProductoVM vm)
        {
            //ViewBag.CreateAction = "/CrearProducto";
            //ViewBag.ActionMenuUrl = "/Credit/Config/Productos";
            //ViewBag.ActionMenuOperation = "Detail";

            ViewBag.Action = "CrearProducto";

            try
            {
                var producto = _ProductoRepository.GetSingle(a => a.Id == vm.Id);
                if (producto == null)
                {
                    producto = new CreProducto();
                    vm.CompanyId_FK = CurrentCompanyId;
                    producto.SetData(vm, CurrentUserId, true);
                    _ProductoRepository.Add(producto);
                    _unitOfWork.Commit();
                    RangosBuro(vm.RangosBuro, producto.Id);
                    Comisiones(vm.Comisiones, producto.Id);
                    Plazos(vm.Plazos, producto.Id);
                    _unitOfWork.Commit();

                    return RedirectToAction("Productos");
                }
            }
            catch { }

            return View("Producto", vm);
        }

        public ActionResult EditarProducto(int Id)
        {
            //ViewBag.CreateAction = "/CrearProducto";
            //ViewBag.ActionMenuUrl = "/Credit/Config/Productos";
            //ViewBag.ActionMenuOperation = "Detail";

            ViewBag.Action = "EditarProducto";
            CreProductoVM vm = new CreProductoVM();
            try {
                var producto = _ProductoRepository.GetSingle(a => a.Id == Id);
                if (producto != null)
                {
                    vm = new CreProductoVM(producto);
                    if (vm.RangosBuro == null)
                    {
                        vm.RangosBuro = RangosBuro();
                    }
                    if (vm.RangosBuro != null)
                    {
                        if (vm.RangosBuro.Count==0)
                        {
                            vm.RangosBuro = RangosBuro();
                        }
                    }

                }
            }
            catch { }

            return View("Producto", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarProducto(CreProductoVM vm)
        {
            //ViewBag.CreateAction = "/CrearProducto";
            //ViewBag.ActionMenuUrl = "/Credit/Config/Productos";
            //ViewBag.ActionMenuOperation = "Detail";

            ViewBag.Action = "EditarProducto";

            if (ModelState.IsValid) {
                try
                {
                    var producto = _ProductoRepository.GetSingle(a => a.Id == vm.Id);
                    if (producto != null)
                    {
                        producto.SetData(vm, CurrentUserId, false);
                        _ProductoRepository.Edit(producto);
                        RangosBuro(vm.RangosBuro, producto.Id);
                        Comisiones(vm.Comisiones, producto.Id);
                        Plazos(vm.Plazos, producto.Id);
                        _unitOfWork.Commit();

                        return RedirectToAction("Productos");
                    }
                }
                catch (Exception ex) { }
            } else
            {
                var errorList = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                );
                foreach (var item in errorList)
                    ViewBag.Errors += item.Key + ": " + item.Value[0].ToString() + "<br/>";

            }


            return View("Producto", vm);
        }

        public ActionResult ClonarProducto(int Id)
        {

            bool Error = false;
            ViewBag.Action = "CrearProducto";
            CreProductoVM vm = new CreProductoVM();

            var clone = new CreProductoVM();

            try
            {
                var producto = _ProductoRepository.GetSingle(a => a.Id == Id);
                if (producto != null)
                {
                    vm = new CreProductoVM(producto);
                    if (vm.RangosBuro == null)
                    {
                        vm.RangosBuro = RangosBuro();
                    }
                    if (vm.RangosBuro != null)
                    {
                        if (vm.RangosBuro.Count == 0)
                        {
                            vm.RangosBuro = RangosBuro();
                        }
                    }


                    clone.Activo = true;
                    clone.Comisiones = vm.Comisiones;
                    clone.CompanyId_FK = vm.CompanyId_FK;
                    clone.DescripcionProducto = string.Empty;
                    clone.DiasAceptacionSwap = vm.DiasAceptacionSwap;
                    clone.DiasCancelacion = vm.DiasCancelacion;
                    clone.DiasDevolucion = vm.DiasDevolucion;
                    clone.DiasFraude = vm.DiasFraude;
                    clone.DiasGracia = vm.DiasGracia;
                    clone.Enganche = vm.Enganche;
                    clone.InteresOrdinarioAnual = vm.InteresOrdinarioAnual;
                    clone.MaxMontoPago = vm.MaxMontoPago;
                    clone.MontoMaximoCredito = vm.MontoMaximoCredito;
                    clone.NombreProducto = string.Empty;
                    clone.Plazos = vm.Plazos;
                    clone.RangosBuro = vm.RangosBuro;
                    clone.ReactivacionLinea = vm.ReactivacionLinea;
                    clone.TipoCredito = vm.TipoCredito;

                } else
                {
                    return RedirectToAction("Productos");
                }
            }
            catch { Error = true; }

            if (Error)
                return RedirectToAction("Productos");

            return View("Producto", clone);

        }

        #endregion

        private string ValorParametroA(string NombreParametro, string DescripcionParametro) {
            string result = string.Empty;
            try
            {
                var CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
                if (CreParametro != null)
                {
                    result = CreParametro.Valor;
                }
            }
            catch { }
            return result;

        }

        private int ValorParametroGeneralA(string NombreParametro, string DescripcionParametro)
        {
            int result = 0;
            try {
                string valor = ValorParametro(NombreParametro, DescripcionParametro);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToInt32(valor);
                }
            }
            catch { }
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

        private void Comisiones(List<CreProdComisionesVM> Comisiones, int ProductoId) {
            try
            {
                foreach (var Comision in Comisiones)
                {
                    CreProdComisiones com;
                    if (Comision.Id == -1)
                    {
                        com = _ComisionesRepository.GetSingle(a => a.Nombre.ToUpper().Trim() == Comision.Nombre.ToUpper().Trim() && a.ProductoId_FK == ProductoId);
                        if (com==null)
                        {
                            com = new CreProdComisiones();
                            Comision.ProductoId_FK = ProductoId;
                            com.SetData(Comision, CurrentUserId, true);
                            _ComisionesRepository.Add(com);
                        }
                    }
                    else
                    {
                        com = _ComisionesRepository.GetSingle(a => a.Id == Comision.Id && a.ProductoId_FK == ProductoId);
                        if (com != null)
                        {
                            com.SetData(Comision, CurrentUserId, false);
                            _ComisionesRepository.Edit(com);
                        }
                    }
                }
            }
            catch { }

        }

        private void RangosBuro(List<CreRangoBuroVM> RangosBuro, int ProductoId ) {
            try {
                foreach (var RangoBuro in RangosBuro)
                {
                    CreRangoBuro rb;
                    if (RangoBuro.Id == -1)
                    {
                        rb = _RangoBuroRepository.GetSingle(a => a.Nombre.ToUpper().Trim() == RangoBuro.Nombre.ToUpper().Trim() && a.ProductoId_FK == ProductoId);
                        if (rb==null)
                        {
                            rb = new CreRangoBuro();
                            RangoBuro.ProductoId_FK = ProductoId;
                            rb.SetData(RangoBuro, CurrentUserId, true);
                            _RangoBuroRepository.Add(rb);
                        }
                    }
                    else
                    {
                        rb = _RangoBuroRepository.GetSingle(a => a.Id == RangoBuro.Id && a.ProductoId_FK == ProductoId);
                        if (rb != null)
                        {
                            rb.SetData(RangoBuro, CurrentUserId, false);
                            _RangoBuroRepository.Edit(rb);
                        }
                    }
                }
            }
            catch { }
        }

        private void Plazos(List<CreProdPlazosVM> Plazos, int ProductoId)
        {
            try {
                foreach (var Plazo in Plazos)
                {
                    CreProdPlazos rb;
                    if (Plazo.Id == -1)
                    {
                        rb = _PlazosRepository.GetSingle(a => a.SemanasPlazo == Plazo.SemanasPlazo && a.ProductoId_FK == ProductoId);
                        if (rb==null)
                        {
                            rb = new CreProdPlazos();
                            Plazo.ProductoId_FK = ProductoId;
                            rb.SetData(Plazo, CurrentUserId, true);
                            _PlazosRepository.Add(rb);
                        }
                    }
                    else
                    {
                        rb = _PlazosRepository.GetSingle(a => a.Id == Plazo.Id && a.ProductoId_FK == ProductoId);
                        if (rb != null)
                        {
                            rb.SetData(Plazo, CurrentUserId, false);
                            _PlazosRepository.Edit(rb);
                        }
                    }
                }
            }
            catch { }
        }

        private bool GuardarArchivo(HttpPostedFileBase Archivo) {
            bool result = true;
            var NombreArchivo = Path.GetFileName(Archivo.FileName);
            if (NombreArchivo.Length > 0)
            {
                try
                {
                    //~/Files/Credit/Contract/company
                    string DefaulFolder = _ParameterRepository.GetParameter("Credit", "ContractFiles");
                    string ContractsFolder = DefaulFolder + "/" + CurrentCompanyId + "/";
                    Directory.CreateDirectory(Server.MapPath(ContractsFolder));
                    string FilePath = ContractsFolder + NombreArchivo;
                    string fullPath = Server.MapPath(FilePath);
                    Archivo.SaveAs(fullPath);
                }
                catch { result = false; }
            }
            return result;
        }

        private bool ValidarValor(CreParametrosVM vm)
        {
            ViewBag.CustomError = string.Empty;
            switch(vm.Categoria)
            {
                case "ParametrosGenerales":
                    int Valor = Convert.ToInt32(vm.Valor);
                    bool DataValid = Valor >= 0;
                    if (!DataValid)
                    {
                        ViewBag.CustomError = "El valor debe ser >= 0";
                    }
                    if (vm.Nombre == "PorcentajeReduccionClienteSinBuroCredito")
                    {
                        if (Valor > 100)
                        {
                            ViewBag.CustomError = "El valor máximo permitido es 100";
                        }
                    }
                    break;
                default:
                    break;
            }
            return string.IsNullOrEmpty(ViewBag.CustomError);

        }

        private List<CreRangoBuroVM> RangosBuro()
        {

            List<CreRangoBuroVM> RangosBuro = new List<CreRangoBuroVM>();
            CreRangoBuroVM item;
            item = new CreRangoBuroVM
            {
                Id = -1,
                Nombre = "Rango Bajo",
                CalifMin = 0,
                CalifMax = 0,
                MaxCredito = 0,
            };
            RangosBuro.Add(item);
            item = new CreRangoBuroVM
            {
                Id = -1,
                Nombre = "Rango Medio",
                CalifMin = 0,
                CalifMax = 0,
                MaxCredito = 0,
            };
            RangosBuro.Add(item);
            item = new CreRangoBuroVM
            {
                Id = -1,
                Nombre = "Rango Alto",
                CalifMin = 0,
                CalifMax = 0,
                MaxCredito = 0,
            };
            RangosBuro.Add(item);

            return RangosBuro;
        }

        private IEnumerable<SelectListItem> TipoParametro(string Selected)
        {

            string[] tipos =
            {
                "string", "numeric", "html", "encrypted" 
            };

            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;

            foreach (var item in tipos)
            {
                yield return new SelectListItem
                {
                    Text = textInfo.ToTitleCase(item)
                    ,
                    Value = item
                    ,
                    Selected = Selected == item
                };
            }
        }


    }
}