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
using System.Data.Entity;
using Newtonsoft.Json;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class ArticuloController : BaseController
    {
        private readonly IComboBox _ComboBoxExtensions;

        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;
        private readonly IEntityBaseRepository<CreMarca> _CreMarcaRepository;
        private readonly IEntityBaseRepository<CreCandado> _CreCandadoRepository;
        private readonly IEntityBaseRepository<CreArticulo_Candado> _CreArticuloCandadoRepository;
        private readonly IEntityBaseRepository<CreTipoProducto> _CreTipoProductoRepository;
        private readonly IEntityBaseRepository<CreTipoProductoCaracteristica> _CreTipoProductoCaracteristica;
        private readonly IEntityBaseRepository<CreArticuloCaracteristica> _CreArticuloCaracteristica;


        public ArticuloController(
            IEntityBaseRepository<CreArticulo> CreArticuloRepository
            , IEntityBaseRepository<CreMarca> CreMarcaRepository
            , IEntityBaseRepository<CreCandado> CreCandadoRepository
            , IEntityBaseRepository<CreArticulo_Candado> CreArticuloCandadoRepository
            , IEntityBaseRepository<CreTipoProducto> CreTipoProductoRepository
            , IEntityBaseRepository<CreTipoProductoCaracteristica> CreTipoProductoCaracteristica
            , IEntityBaseRepository<CreArticuloCaracteristica> CreArticuloCaracteristica
            , IComboBox ComboBoxExtensions
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _ComboBoxExtensions = ComboBoxExtensions;
            _CreArticuloRepository = CreArticuloRepository;
            _CreMarcaRepository = CreMarcaRepository;
            _CreCandadoRepository = CreCandadoRepository;
            _CreArticuloCandadoRepository = CreArticuloCandadoRepository;
            _CreTipoProductoCaracteristica = CreTipoProductoCaracteristica;
            _CreArticuloCaracteristica = CreArticuloCaracteristica;
            _CreTipoProductoRepository = CreTipoProductoRepository;
        }
        public ActionResult Index()
        {
            return View(IndexList(null, null, null));
        }

        [HttpPost]
        public ActionResult Index(int? OS, int? Marca, bool? Status)
        {
            return View(IndexList(OS, Marca, Status));
        }

        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            return View("Detail", Articulo());
        }

        [HttpPost]
        public ActionResult Create(CreArticuloVM vm)
        {
            ViewBag.Action = "Create";

            if (ModelState.IsValid)
            {
                try
                {
                    bool _error = false;
                    if (_CreArticuloRepository.ExisteCodigo(vm.Codigo, null))
                    {
                        _error = true;
                        ModelState.AddModelError("Codigo", "Ya existe un artículo con este código.");
                    }
                    if (_CreArticuloRepository.ExisteModelo(vm.Modelo, null))
                    {
                        _error = true;
                        ModelState.AddModelError("Modelo", "Ya existe un artículo con este modelo.");
                    }
                    if (vm.PrecioMaximo < vm.PrecioMinimo)
                    {
                        _error = true;
                        ModelState.AddModelError("PrecioMaximo", "El precio máximo no puede ser menor que el precio mínimo.");
                    }
                    if (vm.PrecioListaSugerido < vm.PrecioMinimo || vm.PrecioListaSugerido > vm.PrecioMaximo)
                    {
                        _error = true;
                        ModelState.AddModelError("PrecioListaSugerido", "El precio sugerido debe estar entre el precio máximo y mínimo.");
                    }

                    if (!_error)
                    {
                        CreArticulo item = new CreArticulo();
                        item.SetData(vm, CurrentUserId, true);
                        _CreArticuloRepository.Add(item);
                        _GuardarCaracteristicas(vm.Caracteristicas, vm.Id);
                        _unitOfWork.Commit();
                        return RedirectToAction("Index");
                    }
                }
                catch { }
            }

            vm.Marcas = Marcas(vm.MarcaId_FK);
            vm.ComboCandados = Candados(vm.Candados, vm.CandadoId_FK);
            vm.Caracteristicas = Caracteristicas(vm.Id, vm.TipoProductoId_FK);
            vm.TiposProducto = TiposProducto(vm.TipoProductoId_FK);
            vm.ProductosCredito = _ComboBoxExtensions.GetProductosCredito(CurrentCompanyId, true);



            return View("Detail", vm);
        }

        public ActionResult Edit(int? Id)
        {
            if (Id == null)
                return RedirectToAction("Index");

            CreArticuloVM vm = null;
            try
            {
                vm = Articulo(Id.Value);
            }
            catch { }
            ViewBag.Action = "Edit";
            return View("Detail", vm);

        }

        [HttpPost]
        public ActionResult Edit(CreArticuloVM vm)
        {
            ViewBag.Action = "Edit";
            if (ModelState.IsValid)
            {
                try
                {
                    bool _error = false;
                    if (vm.PrecioMaximo < vm.PrecioMinimo)
                    {
                        _error = true;
                        ModelState.AddModelError("PrecioMaximo", "El precio máximo no puede ser menor que el precio mínimo.");
                    }
                    if (vm.PrecioListaSugerido < vm.PrecioMinimo || vm.PrecioListaSugerido > vm.PrecioMaximo)
                    {
                        _error = true;
                        ModelState.AddModelError("PrecioListaSugerido", "El precio sugerido debe estar entre el precio máximo y mínimo.");
                    }
                    if (vm.PorcentajeEnganche <= 0)
                    {
                        _error = true;
                        ModelState.AddModelError("PorcentajeEnganche", "El porcentaje de enganche debe ser mayor a 0 (cero).");
                    }
                    if (vm.ProductoCreditoId_FK == null)
                    {
                        _error = true;
                        ModelState.AddModelError("ProductoCreditoId_FK", "El producto de crédito es requerido.");
                    }
                    if (!_error)
                    {
                        CreArticulo item = _CreArticuloRepository.All.Where(a => a.Id == vm.Id).FirstOrDefault();
                        if (item != null)
                        {
                            item.SetData(vm, CurrentUserId, false);
                            _CreArticuloRepository.Edit(item);
                            _GuardarCaracteristicas(vm.Caracteristicas, vm.Id);
                            _unitOfWork.Commit();
                            return RedirectToAction("Index");
                        }
                    }
                }
                catch { }
            }
            vm.Marcas = Marcas(vm.MarcaId_FK);
            vm.ComboCandados = Candados(vm.Candados, vm.CandadoId_FK);
            vm.TiposProducto = TiposProducto(vm.TipoProductoId_FK);
            return View("Detail", vm);
        }

        public ActionResult Candado()
        {
            List<CreArticuloVM> vm = new List<CreArticuloVM>();
            foreach (var item in _CreArticuloRepository.All)
            {
                CreArticuloVM creArticuloVM = new CreArticuloVM(item);
                vm.Add(creArticuloVM);

            }

            return View(vm);
        }

        private IEnumerable<SelectListItem> Marcas(int Selected = 0)
        {
            List<SelectListItem> list = new List<SelectListItem>();
            foreach (var item in _CreMarcaRepository.All.AsNoTracking().Where(a => a.Activo).OrderBy(a => a.Nombre))
            {
                list.Add(
                new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Id, item.Nombre)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == Selected
                });
            }
            return list;
        }

        private IEnumerable<SelectListItem> TiposProducto(int? Selected = 0)
        {
            List<SelectListItem> list = new List<SelectListItem>();
            foreach (var item in _CreTipoProductoRepository.All.AsNoTracking().Where(a => a.Activo).OrderBy(a => a.Nombre))
            {
                list.Add(new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Id, item.Nombre)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == Selected
                });
            }
            return list;
        }

        private CreArticuloVM Articulo(int Id = 0)
        {
            CreArticuloVM vm = new CreArticuloVM();
            try
            {
                if (Id > 0)
                {
                    var item = _CreArticuloRepository.All.AsNoTracking().Where(a => a.Id == Id).FirstOrDefault();
                    if (item != null)
                    {
                        vm = new CreArticuloVM(item);
                        var ac = _CreArticuloCandadoRepository.All.AsNoTracking().Where(a => a.ArticuloId == item.Id).Select(a => a.CandadoId);
                        if (ac != null)
                        {
                            foreach (var i in ac)
                            {
                                vm.Candados.Add(i);
                            }
                        }
                        vm.ComboCandados = Candados(vm.Candados, vm.CandadoId_FK);
                        vm.ProductosCredito = _ComboBoxExtensions.GetProductosCredito(CurrentCompanyId, true, vm.ProductoCreditoId_FK);
                    }
                }
            }
            catch { }
            vm.Marcas = Marcas(vm.MarcaId_FK);
            vm.Caracteristicas = Caracteristicas(vm.Id, vm.TipoProductoId_FK);
            vm.TiposProducto = TiposProducto(vm.TipoProductoId_FK);
            vm.ProductosCredito = _ComboBoxExtensions.GetProductosCredito(CurrentCompanyId, true, vm.ProductoCreditoId_FK);
            return vm;
        }

        private IEnumerable<SelectListItem> Candados(List<int> CandadosCompatibles, int? Selected = 0)
        {
            List<SelectListItem> list = new List<SelectListItem>();
            foreach (var item in _CreCandadoRepository.All.AsNoTracking().Where(a => a.Activo).OrderBy(a => a.Nombre))
            {
                if (CandadosCompatibles.Contains(item.Id))
                {
                    list.Add(new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Id, item.Nombre)
                        ,
                        Value = item.Id.ToString()
                        ,
                        Selected = item.Id == Selected
                    });
                }
            }
            return list;
        }

        private List<CreArticuloVM> IndexList(int? OS, int? Marca, bool? Status)
        {

            List<CreArticuloVM> vm = vm = new List<CreArticuloVM>();

            if (OS == null && Marca == null && Status == null)
            {
                foreach (var item in _CreArticuloRepository.All.AsNoTracking().OrderByDescending(a => a.Created_Date))
                    vm.Add(new CreArticuloVM(item));
            }
            else
            {
                vm = new List<CreArticuloVM>();
                foreach (var item in _CreArticuloRepository.All.Where(a =>
                        (OS == null || (int)a.SistemaOperativo == OS)
                        && (Marca == null || a.MarcaId_FK == Marca)
                        && (Status == null) || a.Activo == Status)
                    )
                {
                    vm.Add(new CreArticuloVM(item));
                }
            }
            int _marca = Marca == null ? 0 : Convert.ToInt32(Marca);
            ViewBag.Marcas = Marcas(_marca);
            return vm;
        }

        private List<CreArticuloCaracteristicasVM> Caracteristicas(int ArticuloId_FK = 0, int? TipoProductoId_FK = 0)
        {

            List<CreArticuloCaracteristicasVM> vm = new List<CreArticuloCaracteristicasVM>();
            try
            {

                var CaracteristicasArticulo = _CreArticuloCaracteristica.All.AsNoTracking().Where(a => a.ArticuloId_FK == ArticuloId_FK).ToList();

                foreach (var TipoProductoCaracteristica in  _CreTipoProductoCaracteristica.All.AsNoTracking().Where(a => a.TipoProductoId_FK == TipoProductoId_FK)) {
                    int Id = 0;
                    string Valor = string.Empty;
                    if (CaracteristicasArticulo != null)
                    {
                        var item = CaracteristicasArticulo.FirstOrDefault(b => b.TipoProductoCaracteristicaId_FK == TipoProductoCaracteristica.Id);
                        if (item != null)
                        {
                            Id = item.Id;
                            Valor = item.Valor;
                        }
                    }
                    vm.Add(new CreArticuloCaracteristicasVM
                    {
                        Id = Id,
                        ArticuloId_FK = ArticuloId_FK,
                        TipoProductoCaracteristicaId_FK = TipoProductoCaracteristica.Id,
                        Nombre = TipoProductoCaracteristica.Nombre,
                        Valor = Valor
                    });
                }

            }
            catch { }


            return vm;
        }

        private void _GuardarCaracteristicas(List<CreArticuloCaracteristicasVM> Caracteristicas, int ArticuloId_FK)
        {
            foreach (var item in Caracteristicas.Where(a => !string.IsNullOrEmpty(a.Valor)))
            {
                if (item.Id == 0)
                {
                    var _item = new CreArticuloCaracteristica();
                    _item.SetData(item, CurrentUserId, true);
                    _CreArticuloCaracteristica.Add(_item);
                }
                else
                {
                    var _item = _CreArticuloCaracteristica.All.Where(a => a.Id == item.Id && a.ArticuloId_FK == ArticuloId_FK).FirstOrDefault();
                    if (_item != null)
                    {
                        _item.SetData(item, CurrentUserId, false);
                        _CreArticuloCaracteristica.Edit(_item);
                    }
                }
            }
        }

    }

}