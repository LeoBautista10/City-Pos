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
using Newtonsoft.Json;
using System.Data.Entity;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class AssociateController : BaseController
    {

        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;

        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;
        private readonly IEntityBaseRepository<CreMarca> _CreMarcaRepository;
        private readonly IEntityBaseRepository<CreCandado> _CreCandadoRepository;
        private readonly IEntityBaseRepository<CreArticulo_Candado> _CreArticuloCandadoRepository;
        private readonly IEntityBaseRepository<CreTipoProducto> _CreTipoProductoRepository;
        private readonly IEntityBaseRepository<CreTipoProductoCaracteristica> _CreTipoProductoCaracteristica;
        private readonly IEntityBaseRepository<CreArticuloCaracteristica> _CreArticuloCaracteristica;
        private readonly IEntityBaseRepository<Cre_Socio> _CreSocioRepository;
        private readonly IEntityBaseRepository<CreArticuloSocio> _CreArticuloSocioRepository;
        private readonly IEntityBaseRepository<CreArticuloPrecio> _CreArticuloPrecioRepository;



        public AssociateController(IUnitOfWork unitOfWork
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreArticulo> CreArticuloRepository
            , IEntityBaseRepository<CreMarca> CreMarcaRepository
            , IEntityBaseRepository<CreCandado> CreCandadoRepository
            , IEntityBaseRepository<CreArticulo_Candado> CreArticuloCandadoRepository
            , IEntityBaseRepository<CreTipoProductoCaracteristica> CreTipoProductoCaracteristica
            , IEntityBaseRepository<CreArticuloCaracteristica> CreArticuloCaracteristica
            , IEntityBaseRepository<CreTipoProducto> CreTipoProductoRepository
            , IEntityBaseRepository<CreArticuloSocio> CreArticuloSocioRepository
            , IEntityBaseRepository<CreArticuloPrecio> CreArticuloPrecioRepository
            , IEntityBaseRepository<Cre_Socio> CreSocioRepository
            ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreArticuloRepository = CreArticuloRepository;
            _CreMarcaRepository = CreMarcaRepository;
            _CreCandadoRepository = CreCandadoRepository;
            _CreArticuloCandadoRepository = CreArticuloCandadoRepository;
            _CreTipoProductoCaracteristica = CreTipoProductoCaracteristica;
            _CreArticuloCaracteristica = CreArticuloCaracteristica;
            _CreTipoProductoRepository = CreTipoProductoRepository;
            _CreSocioRepository = CreSocioRepository;
            _CreArticuloSocioRepository = CreArticuloSocioRepository;
            _CreArticuloPrecioRepository = CreArticuloPrecioRepository;

        }

        public ActionResult Index(int? Id)
        {
            int c = 0;
            int idx = 0;
            ViewBag.Id = Id;
            List<int> articulos_socio = ArticulosSocio(Id);
            ProductosPorSocio vm = new ProductosPorSocio();
            var marcas = _CreMarcaRepository.All.AsNoTracking().OrderBy(a => a.Nombre).Where(a => a.Activo).ToList();
            var marcas_articulos = _CreArticuloRepository.All.AsNoTracking().Where(a => a.Activo && a.RequiereCandado && a.CandadoId_FK != null).Select(a => a.MarcaId_FK).Distinct().ToList();
            var tipo_producto_articulos = _CreArticuloRepository.All.AsNoTracking().Where(a => a.Activo && a.RequiereCandado && a.CandadoId_FK != null && a.PrecioListaSugerido != null && a.PrecioListaSugerido > 0).Select(a => a.TipoProductoId_FK).Distinct().ToList();
            foreach (var producto in _CreTipoProductoRepository.All.AsNoTracking().OrderBy(a => a.Nombre).Where(a => tipo_producto_articulos.Contains(a.Id)))
            {
                idx++;
                var TipoProductoVM = new ItemVM();
                TipoProductoVM.id = idx;
                TipoProductoVM.fullName = producto.Nombre;
                foreach (var marca in marcas.Where(a => marcas_articulos.Contains(a.Id)))
                {
                    idx++;
                    var iMarca = new ItemVM { id = idx, fullName = marca.Nombre, expanded = false };
                    foreach (var articulo in _CreArticuloRepository.All.AsNoTracking().Where(a => a.MarcaId_FK == marca.Id && a.TipoProductoId_FK == producto.Id && a.PrecioListaSugerido != null))
                    {
                        c++;
                        idx++;
                        iMarca.items.Add(new ItemVM
                        {
                            id = idx,
                            fullName = articulo.Codigo + " | " + articulo.Modelo,
                            text = articulo.Id.ToString(),
                            expanded = false,
                            minimum = articulo.PrecioMinimo.ToString(),
                            maximum = articulo.PrecioMaximo.ToString(),
                            current = articulo.PrecioListaSugerido.ToString(),
                            record_id = articulo.Id
                        });
                    }
                    if (iMarca.items.Count() > 0)
                    {
                        iMarca.position = iMarca.items.Count().ToString();
                        foreach(var m in iMarca.items.Where(a=> articulos_socio.Contains(a.record_id)))
                        {
                            m.selected = true;
                        }
                        TipoProductoVM.items.Add(iMarca);
                    }
                }
                TipoProductoVM.position = c.ToString();
                vm.items.Add(TipoProductoVM);
            }
            ViewBag.Productos = JsonConvert.SerializeObject(vm);
            ViewBag.Socios = Socios(Id == null ? 0 : Id.Value);
            return View();
        }

        [HttpPost]
        public ActionResult SetItems(FormCollection form)
        {
            int SocioId_FK = 0;
            if (form["articulos"] != null && form["socio"] != null)
            {
                SocioId_FK = Convert.ToInt32(form["socio"].ToString());
                _CreArticuloSocioRepository.DeleteWhere(a => a.SocioId_FK == SocioId_FK);
                _unitOfWork.Commit();
                var articulos = form["articulos"].Split(',');
                foreach(var articulo in articulos)
                {
                    if (!string.IsNullOrEmpty(articulo))
                    {
                        var articulo_socio = new CreArticuloSocio
                        {
                            ArticuloId_FK = Convert.ToInt32(articulo),
                            SocioId_FK = SocioId_FK,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId
                        };
                        _CreArticuloSocioRepository.Add(articulo_socio);
                    }
                }
                _unitOfWork.Commit();
            }
            return RedirectToAction("Index", new { Id = SocioId_FK });
        }

        public ActionResult PriceList(int? Id)
        {
            ViewBag.Socio = Id == null ? 0 : Id.Value;
            ViewBag.Socios = Socios(Id == null ? 0 : Id.Value);
            ProductosPorSocio vm = ListaPreciosSocio(Id == null ? 0 : Id.Value);
            return View(vm);
        }

        public ActionResult SetPrice(int ArticuloId_FK, decimal Price, int SocioId_FK)
        {
            var result = new { result = true };
            try
            {
                //int SocioId_FK = 2;
                var articulo_precio = _CreArticuloPrecioRepository.All.AsNoTracking().Where(a => a.ArticuloId_FK == ArticuloId_FK && a.SocioId_FK == SocioId_FK).FirstOrDefault();
                if (articulo_precio == null)
                {
                    CreArticuloPrecio item = new CreArticuloPrecio
                    {
                        SocioId_FK = SocioId_FK,
                        ArticuloId_FK = ArticuloId_FK,
                        Precio = Price,
                        Codigo = _CreArticuloRepository.All.AsNoTracking().Where(a=>a.Id == ArticuloId_FK).FirstOrDefault().Codigo,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _CreArticuloPrecioRepository.Add(item);
                    _unitOfWork.Commit();
                } else
                {
                    articulo_precio.Precio = Price;
                    articulo_precio.Modified_Date = DateTime.Now;
                    articulo_precio.Modified_User = CurrentUserId;
                    _CreArticuloPrecioRepository.Edit(articulo_precio);
                    _unitOfWork.Commit();
                }
            }
            catch(Exception ex)
            {
                result = new { result = false};
            }
            return Json(result);

        }

        private IEnumerable<SelectListItem> Socios(int Selected = 0)
        {
            foreach (var item in _CreSocioRepository.FindBy(a => a.Active).OrderBy(a => a.Name))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Id, item.Name)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == Selected
                };
            }
        }

        private List<int> ArticulosSocio(int? SocioId_FK)
        {
            SocioId_FK = SocioId_FK == null ? 0 : SocioId_FK.Value;
            List<int> result = new List<int>();
            try
            {
                result = _CreArticuloSocioRepository.All.AsNoTracking().Where(a => a.SocioId_FK == SocioId_FK).Select(a => a.ArticuloId_FK).ToList();
            }
            catch { result = new List<int>(); }
            return result;
        }

        private ProductosPorSocio ListaPreciosSocio(int SocioId_FK = 0)
        {
            int c = 0;
            int idx = 0;
            //int SocioId_FK = 2;
            List<int> articulos_socio = ArticulosSocio(SocioId_FK);
            ProductosPorSocio vm = new ProductosPorSocio();
            var marcas = _CreMarcaRepository.All.AsNoTracking().OrderBy(a => a.Nombre).Where(a => a.Activo).ToList();
            var marcas_articulos = _CreArticuloRepository.All.AsNoTracking().Where(a => a.Activo && a.RequiereCandado && a.CandadoId_FK != null).Select(a => a.MarcaId_FK).Distinct().ToList();
            var tipo_producto_articulos = _CreArticuloRepository.All.AsNoTracking().Where(a => a.Activo && a.RequiereCandado && a.CandadoId_FK != null && a.PrecioListaSugerido != null && a.PrecioListaSugerido > 0).Select(a => a.TipoProductoId_FK).Distinct().ToList();
            foreach (var producto in _CreTipoProductoRepository.All.AsNoTracking().OrderBy(a => a.Nombre).Where(a => tipo_producto_articulos.Contains(a.Id)))
            {
                idx++;
                var TipoProductoVM = new ItemVM();
                TipoProductoVM.id = idx;
                TipoProductoVM.fullName = producto.Nombre;
                foreach (var marca in marcas.Where(a => marcas_articulos.Contains(a.Id)))
                {
                    idx++;
                    var iMarca = new ItemVM { id = idx, fullName = marca.Nombre, expanded = false };
                    foreach (var articulo in _CreArticuloRepository.All.AsNoTracking().Where(a => a.MarcaId_FK == marca.Id && a.TipoProductoId_FK == producto.Id && a.PrecioListaSugerido != null))
                    {
                        if (articulos_socio.Contains(articulo.Id))
                        {
                            c++;
                            idx++;
                            var articulo_precio = _CreArticuloPrecioRepository.All.AsNoTracking().Where(a => a.SocioId_FK == SocioId_FK && a.ArticuloId_FK == articulo.Id).FirstOrDefault();
                            iMarca.items.Add(new ItemVM
                            {
                                id = idx,
                                fullName = articulo.Codigo + " | " + articulo.Modelo,
                                text = articulo.Id.ToString(),
                                expanded = false,
                                minimum = articulo.PrecioMinimo.Value.ToString(),
                                maximum = articulo.PrecioMaximo.Value.ToString(),
                                current = articulo_precio == null ? articulo.PrecioListaSugerido.Value.ToString() : articulo_precio.Precio.ToString(),
                                record_id = articulo.Id
                            });
                        }
                    }
                    if (iMarca.items.Count() > 0)
                    {
                        iMarca.position = iMarca.items.Count().ToString();
                        foreach (var m in iMarca.items.Where(a => articulos_socio.Contains(a.record_id)))
                        {
                            m.selected = true;
                        }
                        TipoProductoVM.items.Add(iMarca);
                    }
                }
                TipoProductoVM.position = c.ToString();
                vm.items.Add(TipoProductoVM);
            }
            return vm;

        }

        public class ProductosPorSocio
        {
            public List<ItemVM> items { get; set; }
            public ProductosPorSocio() { items = new List<ItemVM>(); }
        }

        public class ItemVM
        {
            public int id { get; set; }
            public string text { get; set; }
            public string fullName { get; set; }
            public bool expanded { get; set; } = true;
            public string position { get; set; } = string.Empty;
            public string minimum { get; set; }
            public string maximum { get; set; }
            public string current { get; set; }
            public int record_id { get; set; }
            public bool selected { get; set; } = false;

            public List<ItemVM> items { get; set; }

            public ItemVM() { items = new List<ItemVM>(); }
        }

    }
}