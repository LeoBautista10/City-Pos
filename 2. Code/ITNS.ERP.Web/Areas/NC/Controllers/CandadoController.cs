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

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class CandadoController : BaseController
    {
        private readonly IEntityBaseRepository<CreCandado> _CreCandadoRepository;

        public CandadoController(
            IEntityBaseRepository<CreCandado> CreCandadoRepository
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreCandadoRepository = CreCandadoRepository;
        }
        public ActionResult Index(int OS = 0)
        {
            List<CreCandadoVM> vm = new List<CreCandadoVM>();
            foreach (var item in _CreCandadoRepository.All)
                vm.Add(new CreCandadoVM(item));

            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            return View("Detail", new CreCandadoVM());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult Create(CreCandadoVM vm)
        {
            ViewBag.Action = "Create";

            try
            {
                bool _existe = false;
                if (_CreCandadoRepository.ExisteNombre(vm.Nombre, null))
                {
                    _existe = true;
                    ModelState.AddModelError("Nombre", "Ya existe un candado con este nombre.");
                }
                if (_CreCandadoRepository.ExisteDescripcion(vm.Descripcion, null))
                {
                    _existe = true;
                    ModelState.AddModelError("Descripcion", "Ya existe un candado con esta descripción.");
                }
                if (!_existe) {
                    CreCandado item = new CreCandado();
                    item.SetData(vm, CurrentUserId, true);
                    _CreCandadoRepository.Add(item);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { }
            return View("Detail", vm);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Detail(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("Index");

            CreCandadoVM vm = null;
            try
            {
                int _Id = Convert.ToInt32(Id);
                var item = _CreCandadoRepository.GetSingle(a => a.Id == _Id);
                if (item != null)
                {
                    vm = new CreCandadoVM(item);
                }
            }
            catch { }
            ViewBag.Action = "Detail";
            return View("Detail", vm);

        }

        [Authorize(Roles = "Admin")]
        public ActionResult Edit(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("Index");

            CreCandadoVM vm = null;
            try
            {
                int _Id = Convert.ToInt32(Id);
                var item = _CreCandadoRepository.GetSingle(a => a.Id == _Id);
                if (item != null)
                {
                    vm = new CreCandadoVM(item);
                }
            }
            catch { }
            ViewBag.Action = "Edit";
            return View("Detail", vm);

        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult Edit(CreCandadoVM vm)
        {
            ViewBag.Action = "Edit";

            try
            {
                CreCandado item = _CreCandadoRepository.GetSingle(a => a.Id == vm.Id);
                if (item != null)
                {
                    item.SetData(vm, CurrentUserId, false);
                    item.Vinculacion = (VinculacionCandado)Enum.ToObject(typeof(VinculacionCandado), vm.Vinculacion);
                    if (item.Vinculacion == VinculacionCandado.API)
                    {
                        item.QRImagen = string.Empty;
                    }
                    _CreCandadoRepository.Edit(item);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { }
            return View("Detail", vm);
        }

    }
}