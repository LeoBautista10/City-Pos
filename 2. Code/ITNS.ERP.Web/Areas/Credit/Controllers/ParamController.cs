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


namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class ParamController : BaseController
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

        public ParamController(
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


        public ActionResult Index()
        {
            List<CreParametrosVM> vm = new List<CreParametrosVM>();
            foreach (var parametro in _CreParametrosRepository.GetAll().Where(a=>a.Categoria=="ParametrosGenerales"))
            {
                User _userCreated = null;
                User _userModified = null;
                var param = new CreParametrosVM(parametro);
                _userCreated = _UserRepository.GetSingle(a => a.Id == parametro.Created_User);
                if (parametro.Modified_User != null) {
                    _userModified = _UserRepository.GetSingle(a => a.Id == parametro.Modified_User);
                }
                if (_userCreated != null) {
                    param.Created_User_Name = _userCreated.FullName;
                }
                if (_userModified != null)
                {
                    param.Modified_User_Name = _userModified.FullName;
                }
                vm.Add(param);
            }
            return View(vm);
        }

        public ActionResult Param(string Id)
        {

            if (string.IsNullOrWhiteSpace(Id)) return RedirectToAction("Index");

            int int_Id = Convert.ToInt32(Id);
            var parametro = _CreParametrosRepository.GetSingle(a => a.Id == int_Id);
            if (parametro == null) return RedirectToAction("Index");

            ViewBag.Action = "Editar";
            CreParametrosVM vm = new CreParametrosVM(parametro);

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
            if (parametro == null) return RedirectToAction("Index");

            try
            {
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
                return RedirectToAction("Index");
            }
            catch (Exception ex) { }

            return View(vm);
        }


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

        public ActionResult EnvioCorreo() {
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


            return View(vm);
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
        

        public ActionResult CrearParametro()
        {
            ViewBag.Action = "Crear";
            CreParametrosVM vm = new CreParametrosVM();

            return View("Parametro", vm);
        }



        #endregion

        #region ParametrosGenerales

        public ActionResult ParametrosGenerales() {

            CreParametrosGeneralesVM vm = new CreParametrosGeneralesVM();

            ViewBag.Action = "ParametrosGenerales";
            string NombreParametro = "ParametrosGenerales";

            vm.MontoPreAutorizacion = ValorParametroGeneral(NombreParametro, "MontoPreAutorización");
            vm.DiasVigenciaCreditoAutorizado = ValorParametroGeneral(NombreParametro, "DiasVigenciaCreditoAutorizado");
            vm.DiasVigenciaConsultaBuroCredito = ValorParametroGeneral(NombreParametro, "DiasVigenciaConsultaBuroCredito");
            vm.MesesVigenciaINE = ValorParametroGeneral(NombreParametro, "MesesVigenciaINE");
            vm.MesesVigenciaComprobanteDomicilio = ValorParametroGeneral(NombreParametro, "MesesVigenciaComprobanteDomicilio");
            vm.HorasVigenciaCodigoBarrasPago = ValorParametroGeneral(NombreParametro, "HorasVigenciaCodigoBarrasPago");
            vm.DiasPermitirCancelacionCredito = ValorParametroGeneral(NombreParametro, "DiasPermitirCancelacionCredito");
            vm.PorcentajeReduccionClienteSinBuroCredito = ValorParametroGeneral(NombreParametro, "PorcentajeReduccionClienteSinBuroCredito");


            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ParametrosGenerales(CreParametrosGeneralesVM vm)
        {
            ViewBag.Action = "ParametrosGenerales";
            string NombreParametro = "ParametrosGenerales";
            string DescripcionParametro = string.Empty;

            try
            {

                if (ModelState.IsValid) {

                    CreParametrosVM data = new CreParametrosVM();

                    DescripcionParametro = "MontoPreAutorización";
                    var CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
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

                    DescripcionParametro = "DiasVigenciaCreditoAutorizado";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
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

                    DescripcionParametro = "DiasVigenciaConsultaBuroCredito";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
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

                    DescripcionParametro = "MesesVigenciaINE";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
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

                    DescripcionParametro = "MesesVigenciaComprobanteDomicilio";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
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


                    DescripcionParametro = "HorasVigenciaCodigoBarrasPago";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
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

                    DescripcionParametro = "DiasPermitirCancelacionCredito";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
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

                    DescripcionParametro = "PorcentajeReduccionClienteSinBuroCredito";
                    CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Descripcion == DescripcionParametro);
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

        #endregion

        #region Contratos

        public ActionResult Contratos() {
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
            catch { }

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

                    return RedirectToAction("Productos", new { Id = vm.Id });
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
            }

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

                    return RedirectToAction("EditarProducto", new { Id = vm.Id });
                }
            }
            catch(Exception ex) { }

            return View("Producto", vm);
        }

        #endregion

        private string ValorParametro(string NombreParametro, string DescripcionParametro) {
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

        private int ValorParametroGeneral(string NombreParametro, string DescripcionParametro)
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

        private void Comisiones(List<CreProdComisionesVM> Comisiones, int ProductoId) {
            try
            {
                foreach (var Comision in Comisiones)
                {
                    CreProdComisiones com;
                    if (Comision.Id == -1)
                    {
                        com = new CreProdComisiones();
                        Comision.ProductoId_FK = ProductoId;
                        com.SetData(Comision, CurrentUserId, true);
                        _ComisionesRepository.Add(com);
                    }
                    else
                    {
                        com = _ComisionesRepository.GetSingle(a => a.Id == Comision.Id);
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
                        rb = new CreRangoBuro();
                        RangoBuro.ProductoId_FK = ProductoId;
                        rb.SetData(RangoBuro, CurrentUserId, true);
                        _RangoBuroRepository.Add(rb);
                    }
                    else
                    {
                        rb = _RangoBuroRepository.GetSingle(a => a.Id == RangoBuro.Id);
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
                        rb = new CreProdPlazos();
                        Plazo.ProductoId_FK = ProductoId;
                        rb.SetData(Plazo, CurrentUserId, true);
                        _PlazosRepository.Add(rb);
                    }
                    else
                    {
                        rb = _PlazosRepository.GetSingle(a => a.Id == Plazo.Id);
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

    }
}