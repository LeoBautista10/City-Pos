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
using Newtonsoft.Json;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class ACController : BaseController
    {
        private readonly IEntityBaseRepository<CreMarca> _CreMarcaRepository;
        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;
        private readonly IEntityBaseRepository<CreCandado> _CreCandadoRepository;
        private readonly IEntityBaseRepository<CreArticulo_Candado> _CreArticuloCandadoRepository;


        public ACController(
            IEntityBaseRepository<CreMarca> CreMarcaRepository
            , IEntityBaseRepository<CreArticulo> CreArticuloRepository
            ,IEntityBaseRepository<CreCandado> CreCandadoRepository
            , IEntityBaseRepository<CreArticulo_Candado> CreArticuloCandadoRepository
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreMarcaRepository = CreMarcaRepository;
            _CreArticuloRepository = CreArticuloRepository;
            _CreCandadoRepository = CreCandadoRepository;
            _CreArticuloCandadoRepository = CreArticuloCandadoRepository;
        }
        public ActionResult IndexA()
        {
            return View();
        }

        public ActionResult Articulo(string Id = "")
        {
            int _Id = 0;
            List<CreArticuloVM> vm = new List<CreArticuloVM>();
            if (!string.IsNullOrEmpty(Id))
            {
                _Id = Convert.ToInt32(Id);
                if (_Id > 0)
                {
                    vm = Articulos(_Id);
                }
            }
            ViewBag.Id = Id;
            ViewBag.Candados = Candados();
            ViewBag.Marcas = ComboMarcas(_Id);
            return View(vm);
        }

        public ActionResult Index(string Id = "")
        {
            int _Id = 0;
            List<CreMarcaVM> vm = new List<CreMarcaVM>();
            if (!string.IsNullOrEmpty(Id))
            {
                _Id = Convert.ToInt32(Id);
                if (_Id>0)
                {
                    vm = Marcas(_Id);
                }
            }
            ViewBag.Id = Id;
            ViewBag.Candados = ComboCandados(_Id);
            return View(vm);
        }

        [HttpPost]
        public ActionResult GuardarCandadoArticulos(FormCollection form)
        {
            int Id = 0;
            try
            {
                if (form["items"] != null)
                {
                    var candado = Convert.ToInt32(form["Id"].ToString());
                    var _items = JsonConvert.DeserializeObject<List<Child>>(form["items"].ToString());
                    _CreArticuloCandadoRepository.DeleteWhere(a => a.CandadoId == candado);
                    _unitOfWork.Commit();
                    foreach (var item in _items)
                    {
                        var articulo = item.Id;
                        var ac = new CreArticulo_Candado { ArticuloId = articulo, CandadoId = candado };
                        _CreArticuloCandadoRepository.Add(ac);
                    }
                    _unitOfWork.Commit();
                    Id = candado;
                }
            }
            catch { }
            return RedirectToAction("Index", new { Id = Id });
        }

        [HttpPost]
        public ActionResult GuardarArticuloCandados(FormCollection form)
        {
            int Id = 0;
            try
            {
                if (form["items"] != null)
                {
                    var marca = Convert.ToInt32(form["Id"].ToString());
                    var _items = JsonConvert.DeserializeObject<List<ArticuloCandado>>(form["items"].ToString()).OrderBy(a=>a.ArticuloId);
                    foreach(var item in _items)
                    {
                        _CreArticuloCandadoRepository.DeleteWhere(a => a.ArticuloId == item.ArticuloId);
                    }
                    _unitOfWork.Commit();
                    foreach (var item in _items)
                    {
                        var articulo = item.ArticuloId;
                        var ac = new CreArticulo_Candado { ArticuloId = articulo, CandadoId = item.CandadoId };
                        _CreArticuloCandadoRepository.Add(ac);
                    }
                    _unitOfWork.Commit();
                    Id = marca;
                }
                if (form["articulo_candado"] != null)
                {
                    var articulo_candado = JsonConvert.DeserializeObject<List<ArticuloCandado>>(form["articulo_candado"].ToString()).OrderBy(a => a.ArticuloId);
                    foreach (var item in articulo_candado)
                    {
                        var articulo = _CreArticuloRepository.All.Where(a => a.Id == item.ArticuloId).FirstOrDefault();
                        if (articulo != null)
                        {
                            articulo.CandadoId_FK = item.CandadoId;
                            _CreArticuloRepository.Edit(articulo);
                        }
                    }
                    _unitOfWork.Commit();
                }
            }
            catch(Exception ex) { }
            return RedirectToAction("Articulo", new { Id = Id });
        }

        private IEnumerable<SelectListItem> ComboCandados(int Selected = 0)
        {
            foreach (var item in _CreCandadoRepository.FindBy(a => a.Activo).OrderBy(a => a.Nombre))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Id, item.Descripcion)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == Selected
                };
            }
        }

        private IEnumerable<SelectListItem> ComboMarcas(int Selected = 0)
        {
            foreach (var item in _CreMarcaRepository.FindBy(a => a.Activo).OrderBy(a => a.Nombre))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Id, item.Nombre)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == Selected
                };
            }
        }

        private List<CreMarcaVM> Marcas(int CandadoId)
        {
            List<CreMarcaVM> Marcas = new List<CreMarcaVM>();
            foreach (var item in _CreMarcaRepository.All)
            {
                Marcas.Add(new CreMarcaVM(item));
            }

            foreach (var articulo in Items(CandadoId))
            {
                foreach(var marca in Marcas)
                {
                    var item = marca.Articulos.Where(a => a.Id == articulo.Id).FirstOrDefault();
                    if (item != null)
                    {
                        marca.Selected = true;
                        item.Selected = true;
                    }
                }
            }
            return Marcas;
        }

        private List<CreCandadoVM> Candados()
        {
            List<CreCandadoVM> Candados = new List<CreCandadoVM>();
            foreach (var item in _CreCandadoRepository.All)
            {
                Candados.Add(new CreCandadoVM(item));
            }
            return Candados;
        }

        private List<CreArticuloVM> Articulos(int MarcaId)
        {
            List<CreArticuloVM> Articulos = new List<CreArticuloVM>();
            foreach (var item in _CreArticuloRepository.FindBy(a=>a.MarcaId_FK == MarcaId) )
            {
                var vm = new CreArticuloVM(item);
                var ac = _CreArticuloCandadoRepository.FindBy(a => a.ArticuloId == item.Id).Select(a=>a.CandadoId);
                if (ac!=null)
                {
                    foreach (var i in ac)
                    {
                        vm.Candados.Add(i);
                    }
                }
                Articulos.Add(vm);
            }

            return Articulos;
        }

        private List<Child> Items(int CandadoId = 0)
        {
            List<Child> articulos = new List<Child>();
            var __items = _CreArticuloCandadoRepository.FindBy(a => a.CandadoId == CandadoId);
            if (__items != null)
            {
                foreach (var articulo in __items.Select(a => a.Articulo))
                {
                    if(_CreArticuloRepository.All.Where(a=>a.Id == articulo.Id && a.Activo).FirstOrDefault() != null)
                    {
                        articulos.Add(new Child { Id = articulo.Id });
                    }
                }
            }
            return articulos;
        }

        private List<Child> ArticulosSeleccionados()
        {
            var json = "[{\"id\":\"3\"},{\"id\":\"4\"},{\"id\":\"5\"}]}]";
            return JsonConvert.DeserializeObject<List<Child>>(json);
        }

        internal class Child
        {
            public int Id { get; set; }
        }

        internal class Parent
        {
            public int Id { get; set; }
            public List<Child> Children { get; set; }
        }

        internal class ArticuloCandado
        {
            public int ArticuloId { get; set; }
            public int CandadoId { get; set; }
        }


    }
}