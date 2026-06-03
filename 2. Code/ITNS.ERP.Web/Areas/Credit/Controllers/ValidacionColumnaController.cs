using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.ViewModels.Credit;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ValidacionColumnaController : BaseController
    {

        private readonly IValidacionColumnaService _ValidacionColumnaService;

        public ValidacionColumnaController(IUnitOfWork unitOfWork
            , IValidacionColumnaService ValidacionColumnaService

            ) : base(unitOfWork)
        {
            _ValidacionColumnaService = ValidacionColumnaService;
        }

        public ActionResult Index(string Contexto = "") {
            List<CreValidacionColumnaVM> vm = new List<CreValidacionColumnaVM>();
            foreach(var validacion in _ValidacionColumnaService.LeerValidaciones(Contexto))
                vm.Add(new CreValidacionColumnaVM(validacion));

            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var validacion = _ValidacionColumnaService.LeerValidacion(Id);
            if (validacion == null)
                return RedirectToAction("Index");

            var tipoValidacion = TipoValidacion();
            tipoValidacion.FirstOrDefault(a => a.Text == validacion.TipoValidacion.ToString()).Selected = true;

            ViewBag.Contextos = Contextos();
            ViewBag.TiposValidacion = tipoValidacion;


            return View(new CreValidacionColumnaVM(validacion));
        }

        public ActionResult Clone(int Id)
        {
            var validacion = _ValidacionColumnaService.LeerValidacion(Id);
            if (validacion == null)
                return RedirectToAction("Index");

            var tipoValidacion = TipoValidacion();
            tipoValidacion.FirstOrDefault(a => a.Text == validacion.TipoValidacion.ToString()).Selected = true;

            ViewBag.Contextos = Contextos();
            ViewBag.TiposValidacion = tipoValidacion;

            var clone = new CreValidacionColumnaVM {
                Columna = validacion.Columna,
                Contexto = validacion.Contexto,
                TipoValidacion = validacion.TipoValidacion,
            };

            return View("Create", clone);
        }

        public ActionResult Create()
        {

            ViewBag.Contextos = Contextos();
            ViewBag.TiposValidacion = TipoValidacion();

            return View(new CreValidacionColumnaVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreValidacionColumnaVM vm)
        {

            if (ModelState.IsValid)
                if (_ValidacionColumnaService.CrearValidacion(vm.Columna, vm.Contexto, vm.TipoValidacion, CurrentUserId).Success)
                    return RedirectToAction("Index");


            ViewBag.Contextos = Contextos();
            ViewBag.TiposValidacion = TipoValidacion();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(CreValidacionColumnaVM vm)
        {
            if (ModelState.IsValid)
                if (_ValidacionColumnaService.ActualizarValidacion(vm.Id, vm.Columna, vm.Contexto, vm.TipoValidacion, CurrentUserId).Success)
                    return RedirectToAction("Index");


            var tipoValidacion = TipoValidacion();
            tipoValidacion.FirstOrDefault(a => a.Text == vm.TipoValidacion.ToString()).Selected = true;

            ViewBag.Contextos = Contextos();
            ViewBag.TiposValidacion = tipoValidacion;

            return View(vm);
        }

        [HttpPost] // Ajax
        public ActionResult Delete(int? Id)
        {
            if (Id == null)
                return Json(new { result = false });

            return Json(new { result = _ValidacionColumnaService.EliminarValidacion(Id.Value).Success });
        }

        private IEnumerable<SelectListItem> Contextos()
        {
            return _ValidacionColumnaService.Contextos();
        }

        private IEnumerable<SelectListItem> TipoValidacion()
        {
            return _ValidacionColumnaService.TipoValidacion();
        }


    }




}