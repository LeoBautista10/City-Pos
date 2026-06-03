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
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System.Data.Entity;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class TipoProductoController : BaseController
    {
        private readonly IEntityBaseRepository<CreTipoProducto> _CreTipoProductoRepository;
        private readonly IEntityBaseRepository<CreTipoProductoCaracteristica> _CreTipoProductoCaracteristica;
        private readonly IPagoServices _PagoServices;

        public TipoProductoController(
              IEntityBaseRepository<CreTipoProducto> CreTipoProductoRepository
              ,IEntityBaseRepository<CreTipoProductoCaracteristica> CreTipoProductoCaracteristica
            , IPagoServices PagoServices
            ,IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreTipoProductoRepository = CreTipoProductoRepository;
            _CreTipoProductoCaracteristica = CreTipoProductoCaracteristica;
            _PagoServices = PagoServices;
        }

        public ActionResult Index(string Id = "")
        {
            List<CreTipoProductoVM> vm = new List<CreTipoProductoVM>();
            try
            {
                foreach (var tipoProducto in _CreTipoProductoRepository.All.AsNoTracking())
                    vm.Add(new CreTipoProductoVM(tipoProducto));
            }
            catch { }
            return View(vm);
        }

        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            return View("Detail", TipoProducto());
        }

        [HttpPost]
        public ActionResult Create(CreTipoProductoVM vm)
        {
            ViewBag.Action = "Create";

            if (ModelState.IsValid)
            {
                try
                {
                    bool _error = false;
                    if (_CreTipoProductoRepository.ExisteCodigo(vm.Codigo, null))
                    {
                        _error = true;
                        ModelState.AddModelError("Codigo", "Ya existe un artículo con este código.");
                    }
                    if (_CreTipoProductoRepository.ExisteNombre(vm.Nombre, null))
                    {
                        _error = true;
                        ModelState.AddModelError("Modelo", "Ya existe un artículo con este modelo.");
                    }

                    if (!_error)
                    {
                        CreTipoProducto item = new CreTipoProducto();
                        item.SetData(vm, CurrentUserId, true);
                        _CreTipoProductoRepository.Add(item);
                        _unitOfWork.Commit();
                        _GuardarCaracteristicas(vm.Caracteristicas, item.Id);
                        _unitOfWork.Commit();
                        return RedirectToAction("Index");
                    }
                }
                catch { }
            }

            return View("Detail", vm);
        }

        public ActionResult Edit(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("Index");

            CreTipoProductoVM vm = null;
            try
            {
                vm = TipoProducto(Convert.ToInt32(Id));
            }
            catch { }
            ViewBag.Action = "Edit";
            return View("Detail", vm);

        }

        [HttpPost]
        public ActionResult Edit(CreTipoProductoVM vm)
        {
            ViewBag.Action = "Edit";
            if (ModelState.IsValid)
            {
                try
                {
                    CreTipoProducto item = _CreTipoProductoRepository.All.Where(a => a.Id == vm.Id).FirstOrDefault();
                    if (item != null)
                    {
                        item.SetData(vm, CurrentUserId, false);
                        _CreTipoProductoRepository.Edit(item);
                        _GuardarCaracteristicas(vm.Caracteristicas, item.Id);
                        _unitOfWork.Commit();
                        return RedirectToAction("Index");
                    }
                }
                catch { }
            }
            return View("Detail", vm);
        }


        private CreTipoProductoVM TipoProducto(int Id = 0)
        {
            CreTipoProductoVM vm = new CreTipoProductoVM();
            try
            {
                if (Id > 0)
                {
                    var item = _CreTipoProductoRepository.All.Where(a => a.Id == Id).FirstOrDefault();
                    if (item != null)
                    {
                        vm = new CreTipoProductoVM(item);
                    }
                }
            }
            catch { }
            vm.Caracteristicas = Caracteristicas(Id);
            return vm;
        }

        private List<CreTipoProductoCaracteristicasVM> Caracteristicas(int TipoProductoId_FK = 0)
        {
            List<CreTipoProductoCaracteristicasVM> vm = new List<CreTipoProductoCaracteristicasVM>();

            try
            {
                foreach (var item in _CreTipoProductoCaracteristica.All.AsNoTracking().Where(a => a.TipoProductoId_FK == TipoProductoId_FK))
                    vm.Add(new CreTipoProductoCaracteristicasVM(item));

                if (vm.Count < 6)
                    for (int i = vm.Count; i < 6; i++)
                        vm.Add(new CreTipoProductoCaracteristicasVM { Id = 0, TipoProductoId_FK = TipoProductoId_FK });

            }
            catch { }


            return vm;
        }

        private void _GuardarCaracteristicas(List<CreTipoProductoCaracteristicasVM> Caracteristicas, int TipoProductoId_FK) {
            foreach(var item in Caracteristicas.Where(a=> !string.IsNullOrEmpty(a.Nombre)))
            {
                if (item.Id == 0)
                {
                    var _item = new CreTipoProductoCaracteristica();
                    item.Descripcion = item.Nombre;
                    item.TipoProductoId_FK = TipoProductoId_FK;
                    _item.SetData(item, CurrentUserId, true);
                    _CreTipoProductoCaracteristica.Add(_item);
                }
                else
                {
                    var _item = _CreTipoProductoCaracteristica.All.Where(a => a.Id == item.Id && a.TipoProductoId_FK == TipoProductoId_FK).FirstOrDefault();
                    if (_item != null)
                    {
                        item.Descripcion = item.Nombre;
                        _item.SetData(item, CurrentUserId, false);
                        _CreTipoProductoCaracteristica.Edit(_item);
                    }
                }
            }
        }

    }
}