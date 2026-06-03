using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Credit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{
    public class TemplateCreditoController : BaseController
    {
        private readonly ITemplateCreditoService _TemplateCreditoService;
        private readonly IComboBox _ComboBoxService;
        public TemplateCreditoController(IUnitOfWork unitOfWork
            , ITemplateCreditoService TemplateCreditoService
            , IComboBox ComboBoxService
        ) : base(unitOfWork) {
            _TemplateCreditoService = TemplateCreditoService;
            _ComboBoxService = ComboBoxService;
        }

        public ActionResult Index()
        {
            return View(Templates());
        }

        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            var vm = new CreTemplateCreditoVM();
            vm.Plazos = _TemplatePlazosVM(0);

            ViewBag.Plazos = vm.Plazos;
            ViewBag.Companies = _ComboBoxService.GetCompany(true);
            //WarehouseOptions();

            return View("Template", vm);
        }

        [HttpPost]
        public ActionResult Create(CreTemplateCreditoVM vm, string modelos, string sucursales)
        {
            try
            {
                vm.Active = true;
                CreTemplateCredito template = new CreTemplateCredito();
                template.SetData(vm, CurrentUserId, true);

                if (CrearTemplate(template, vm.Plazos, modelos, sucursales, vm.CompanyId_FK))
                {
                    return RedirectToAction("Index");
                }

            }
            catch(Exception ex) { }
            ViewBag.Action = "Create";
            ViewBag.Plazos = _TemplatePlazosVM(0);
            ViewBag.Companies = _ComboBoxService.GetCompany(true);
            ViewBag.Articulos = JsonConvert.SerializeObject(_ModelosTemplateVM(0));
            //WarehouseOptions();

            return View("Template", vm);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.Action = "Edit";
            ViewBag.Plazos = _TemplatePlazosVM(Id);
            ViewBag.Companies = _ComboBoxService.GetCompany(true);
            CreTemplateCredito m = _TemplateCreditoService.GetTemplate(Id);
            ViewBag.Articulos = JsonConvert.SerializeObject(_ModelosTemplateVM(Id));
            ViewBag.Sucursales = JsonConvert.SerializeObject(_SucursalesTemplateVM(Id, m.CompanyId_FK));
            ViewBag.SucursalesTemplate = _SucursalesActualesVM(Id, m.CompanyId_FK);

            WarehouseOptions(m.CompanyId_FK);
            return View("Template", _Template(Id));
        }

        [HttpPost]
        public ActionResult Edit(CreTemplateCreditoVM vm, string modelos, string sucursales)
        {
            try
            {
                vm.Active = true;
                int TemplateId_FK = vm.Id;
                CreTemplateCredito template = _TemplateCreditoService.GetTemplate(TemplateId_FK);
                template.SetData(vm, CurrentUserId, false);

                if (ActualizarTemplate(template, TemplateId_FK, vm.Plazos, modelos, sucursales, vm.CompanyId_FK))
                {
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex) { }
            ViewBag.Action = "Edit";
            ViewBag.Plazos = _TemplatePlazosVM(0);
            ViewBag.Companies = _ComboBoxService.GetCompany(true);
            ViewBag.Articulos = JsonConvert.SerializeObject(_ModelosTemplateVM(0));

            WarehouseOptions(vm.CompanyId_FK);

            return View("Template", vm);
        }

        [HttpPost]
        public ActionResult EliminarSucursales(int? Id)
        {
            if (Id != null)
            {
                CreTemplateCredito m = _TemplateCreditoService.GetTemplate(Id.Value);
                if (m != null)
                {
                    _TemplateCreditoService.GuardarSucursalesSeleccionadosTemplate(string.Empty, m.Id, m.CompanyId_FK, CurrentUserId);
                    return RedirectToAction("Edit", new { m.Id });
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult Sucursales(int? Zone, int? Division,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {
            var Templates = new List<TemplateCoreVM>();
            foreach(var template in _TemplateCreditoService.ListaTemplates().ToList())
            {
                Templates.Add(new TemplateCoreVM
                { 
                    Id = template.Id,
                    Code = template.Code,
                    Name = template.Name
                });
            }

            var Sucursales = new List<SucursalCoreVM>();
            foreach (var sucursal in _TemplateCreditoService.Sucursales(CurrentCompanyId, Zone, Division, Plaza, BranchClassification, BranchType).ToList())
            {
                Sucursales.Add(new SucursalCoreVM
                {
                    Id = sucursal.Id,
                    Code = sucursal.Code,
                    Name = sucursal.Name,
                    Cre_TemplateCredito_FK = sucursal.Cre_TemplateCredito_FK
                });
            }

            ViewBag.Templates = Templates;
            ViewBag.Sucursales = Sucursales;


            WarehouseOptions(CurrentCompanyId);

            return View();
        }

        [HttpPost]
        public ActionResult AsignarSucursales(FormCollection form)
        {
            var result = new { success = true };
            try
            {
                int i = -1;
                Dictionary<int, int> data = new Dictionary<int, int>();
                foreach(var item in form)
                {
                    i++;
                    int Id = Convert.ToInt32(form[$"Sucursal[{i}].Id"]);
                    int Cre_TemplateCredito_FK = Convert.ToInt32(form[$"Sucursal[{i}].Cre_TemplateCredito_FK"]);
                    if (Id == 0) continue;

                    data.Add(Id, Cre_TemplateCredito_FK);
                }
                result = new { success = _TemplateCreditoService.AsignarSucursales(data, CurrentCompanyId, CurrentUserId) };
            }
            catch { result = new { success = false }; }

            return Json(result);
        }

        public ActionResult AgregarModelos(int? Id)
        {
            if (Id == null)
                return RedirectToAction("Index");

            var Template = _TemplateCreditoService.GetTemplate(Id.Value);
            if (Template == null)
                return RedirectToAction("Index");

            ViewBag.Id = Id;
            ViewBag.Code = Template.Code;
            ViewBag.Modelos = JsonConvert.SerializeObject(_ModelosTemplateVM(Id.Value));
            return View();
        }

        public ActionResult DisplayA(int Id)
        {
            ViewBag.Action = "Display";
            ViewBag.TemplateId_FK = Id;
            return View(_Template(Id));
        }

        public ActionResult Modelos(int? Id = null)
        {

            ViewBag.Action = "Display";
            ViewBag.TemplateId_FK = Id;

            ViewBag.Templates = _ComboBoxService.GetTemplateCredito(null, true);
            return View(_Template(Id));
        }

        [HttpPost]
        public ActionResult ArticulosDisplay(int Id)
        {
            return Json(_ArticulosDisplay(Id));
        }

        [HttpPost]
        public ActionResult ModelosTemplate(int Id)
        {
            return Json(_ModelosTemplateVM(Id));
        }

        [HttpPost]
        public ActionResult SucuralesTemplate(int TemplateId, int CompanyId_FK,
            int? Zone, int? Division,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {
            return Json(_SucursalesTemplateVM(TemplateId, CompanyId_FK,
            Zone, Division,
            Plaza, BranchClassification,
            BranchType));
        }


        [HttpPost]      
        public ActionResult GuardarPlazosArticulosTemplate(FormCollection form)
        {

            int c = (form.Count / 6);
            int TemplateCreditoId_FK = 0;
            List<CrePlazosArticuloTemplateCredito> PlazosArticulo = new List<CrePlazosArticuloTemplateCredito>();
            for (var i = 0; i < c; i++)
            {

                var ArticuloTemplateCreditoId_FK = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].ArticuloTemplateCreditoId_FK"].ToString());
                var ArticuloId_FK = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].ArticuloId_FK"].ToString());
                TemplateCreditoId_FK = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].TemplateCreditoId_FK"].ToString());
                var Id = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].Id"].ToString());
                var Semanas = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].Semanas"].ToString());
                var Enganche = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].Enganche"].ToString());
                var Interes = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].Interes"].ToString());
 
                var plazo = new CrePlazosArticuloTemplateCredito
                {
                    Id = Id,
                    ArticuloTemplateCreditoId_FK = ArticuloTemplateCreditoId_FK,
                    ArticuloId_FK = ArticuloId_FK,
                    TemplateCreditoId_FK = TemplateCreditoId_FK,
                    Semanas = Semanas,
                    Enganche = Enganche,
                    Interes = Interes,
                };
                PlazosArticulo.Add(plazo);
            }

            TemplateCreditoId_FK = PlazosArticulo.FirstOrDefault().TemplateCreditoId_FK.Value;
            _TemplateCreditoService.ActualizarPlazosArticulosTemplate(PlazosArticulo, CurrentUserId);

            return RedirectToAction("Modelos", new { Id = TemplateCreditoId_FK });

        }

        [HttpPost]
        public ActionResult ActualizarPlazosArticulosTemplate(FormCollection form)
        {

            int c = (form.Count / 5);
            List<CrePlazosArticuloTemplateCredito> PlazosArticulo = new List<CrePlazosArticuloTemplateCredito>();
            for (var i = 0; i < c; i++)
            {
                var plazo = new CrePlazosArticuloTemplateCredito
                {
                    ArticuloId_FK = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].ArticuloId_FK"].ToString()),
                    TemplateCreditoId_FK = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].TemplateCreditoId_FK"].ToString()),
                    Semanas = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].Semanas"].ToString()),
                    Enganche = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].Enganche"].ToString()),
                    Interes = Convert.ToInt32(form["CrePlazosArticuloTemplateCredito[" + i + "].Interes"].ToString()),
                };
                PlazosArticulo.Add(plazo);
            }

            int TemplateCreditoId_FK = PlazosArticulo.FirstOrDefault().TemplateCreditoId_FK.Value;
            _TemplateCreditoService.GuardarPlazosArticulosTemplate(PlazosArticulo, CurrentUserId);

            return RedirectToAction("Display", new { Id = TemplateCreditoId_FK });

        }

        public ActionResult GuardarModelosTemplate(int TemplateId_FK, string Modelos)
        {
            _TemplateCreditoService.GuardarArticulosSeleccionadosTemplate(Modelos, TemplateId_FK, CurrentUserId, ConservarActuales: true);
            return RedirectToAction("Modelos" , new { Id = TemplateId_FK });
        }

        public ActionResult EliminarModeloTemplate(int TemplateId_FK, int ModeloId_FK)
        {
            _TemplateCreditoService.EliminarArticuloTemplate(TemplateId_FK, ModeloId_FK);
            return RedirectToAction("Modelos", new { Id = TemplateId_FK });
        }

        private List<ArticuloVM> _ArticulosDisplay(int TemplateId)
        {
            List<ArticuloVM> vm = new List<ArticuloVM>();

            var data = _TemplateCreditoService.PlazosArticuloTemplateCredito(TemplateId);
            var PlazosTemplate = _TemplatePlazosVM(TemplateId);
            var PlazosArticulos = _TemplateCreditoService.PlazosArticulos(null, TemplateId);
            var ArticulosTemplate = _TemplateCreditoService.ArticulosTemplate(TemplateId);


            foreach (var item in data)
            {
                var at = ArticulosTemplate.Where(a => a.Id == item.ArticuloId_FK).FirstOrDefault();
                var plazos = data.Where(a => a.ArticuloId_FK == item.ArticuloId_FK);
                var avm = new ArticuloVM
                {
                    Id = at.Id,
                    Codigo = at.Codigo,
                    Modelo = at.Modelo,
                    Marca = at.Marca.Nombre,
                    ArticuloTemplateCreditoId_FK = item.ArticuloTemplateCreditoId_FK,
                    PlazosArticuloTemplateCreditoId_FK = item.Id,
                };
                foreach (var p in plazos)
                {
                    avm.Plazos.Add(new PlazosArticuloVM
                    {
                        Id = 0,
                        Enganche = p.Enganche,
                        Interes = p.Interes,
                        Semanas = p.Semanas
                    });
                }
                vm.Add(avm);
            }

            foreach(var articulo in vm)
            {
                int ArticuloTemplateCreditoId_FK = articulo.ArticuloTemplateCreditoId_FK;
                foreach (var plazo in articulo.Plazos) {
                    var item = data.Where(a => a.ArticuloTemplateCreditoId_FK == ArticuloTemplateCreditoId_FK && a.Semanas == plazo.Semanas && a.Interes == plazo.Interes && a.Enganche == plazo.Enganche).FirstOrDefault();
                    if (item != null)
                    {
                        plazo.Id = item.Id;
                    }
                }
            }

            return vm.OrderBy(a => a.Marca).ToList();
        }

        private CreTemplateCreditoVM _Template(int? Id = null)
        {
            var vm = new CreTemplateCreditoVM();
            if (Id != null)
            {
                vm = new CreTemplateCreditoVM(_TemplateCreditoService.GetTemplate(Id.Value));
                vm.Plazos = _TemplatePlazosVM(Id.Value);
            }

            return vm;
        }

        private List<CreTemplateCreditoVM> Templates()
        {
            List<CreTemplateCreditoVM> result = new List<CreTemplateCreditoVM>();
            foreach(var item in _TemplateCreditoService.ListaTemplates())
            {
                result.Add(new CreTemplateCreditoVM(item));
            }
            return result;
        }

        public ActionResult ModelosA(int? Id=0)
        {
            ViewBag.TemplateId_FK = Id.Value;
            ViewBag.Companies = _ComboBoxService.GetCompany(true);
            ViewBag.Articulos = JsonConvert.SerializeObject(_ModelosTemplateVM(Id.Value, false));
            return View(_Template(Id.Value));
        }

        private List<int> ListaModelosTemplate(int? TemplateId = 0)
        {
            return _TemplateCreditoService.IdArticulosSeleccionadosTemplate(TemplateId.Value);
        }

        private ModelosTemplateVM _ModelosTemplateVM(int Id, bool SelectedOnly = false)
        {
            int idx = 1;
            var articulos_template = ListaModelosTemplate(Id);
            ModelosTemplateVM vm = new ModelosTemplateVM();
            List<ItemVM> items = new List<ItemVM>();
            var result = JsonConvert.DeserializeObject<List<ArticuloVM>>(JsonConvert.SerializeObject(_TemplateCreditoService.ListaArticulos()));
            var TipoProductoVM = new ItemVM();
            TipoProductoVM.id = idx;
            TipoProductoVM.level = 0;
            TipoProductoVM.fullName = "TELEFONIA";
            vm.items.Add(TipoProductoVM);
            var lista_marcas = result.OrderBy(a => a.Marca).Distinct().ToList();
            var marcas = result.OrderBy(a => a.Marca).Select(a => a.MarcaId_FK).Distinct().ToList();
            foreach (var marca in marcas)
            {
                idx++;
                var iMarca = new ItemVM { id = idx, fullName = lista_marcas.Where(a => a.MarcaId_FK == marca).FirstOrDefault().Marca, expanded = false, level = 1 };
                var articulos = result.Where(a => a.MarcaId_FK == marca).ToList();
                foreach (var articulo in articulos)
                {
                    idx++;
                    iMarca.items.Add(new ItemVM
                    {
                        id = idx,
                        fullName = articulo.Codigo + " | " + articulo.Modelo,
                        text = articulo.Id.ToString(),
                        expanded = false,
                        record_id = articulo.Id,
                        level = 2
                    });
                }
                if (iMarca.items.Count() > 0)
                {
                    bool selected = false;
                    iMarca.position = iMarca.items.Count().ToString();
                    foreach (var m in iMarca.items.Where(a => articulos_template.Contains(a.record_id)))
                    {
                        selected = true;
                        m.selected = true;
                    }
                    if (!SelectedOnly)
                    {
                        TipoProductoVM.items.Add(iMarca);
                    } else
                    {
                        if (selected)
                        {
                            var plazos_articulos = PlazosArticulos();
                            var Selected = new ItemVM { id = iMarca.id, fullName = iMarca.fullName, expanded = false, level = 1 };
                            foreach (var m in iMarca.items.Where(a => a.selected == true))
                            {
                                Selected.items.Add(m);
                            }

                            TipoProductoVM.items.Add(Selected);
                        }
                    }
                }
            }
            TipoProductoVM.position = "0 de " + result.Count().ToString() + " seleccionados";
            return vm;
        }

        private List<CreTemplatePlazosVM> _TemplatePlazosVM(int Id)
        {
            List<CreTemplatePlazosVM> result = new List<CreTemplatePlazosVM>();
            var PlazosTemplate = _TemplateCreditoService.PlazosTemplate(Id);
            foreach(var plazo in PlazosTemplate) {
                result.Add(new CreTemplatePlazosVM
                {
                    Id = plazo.Id,
                    Semanas = plazo.Semanas,
                    Interes = plazo.Interes,
                    Enganche = plazo.Enganche,
                    TemplateId_FK = Id
                });
            }
            return result;
        }

        private List<CrePlazosTemplateCredito> _PrepararPlazos(List<CreTemplatePlazosVM> Plazos, int TemplateId_FK, decimal Enganche)
        {
            List<CrePlazosTemplateCredito> PlazosTemplate = new List<CrePlazosTemplateCredito>();
            foreach (var item in Plazos)
            {
                CrePlazosTemplateCredito PlazoTemplateCredito = new CrePlazosTemplateCredito
                {
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    Modified_Date = DateTime.Now,
                    Modified_User = CurrentUserId,
                    Semanas = item.Semanas,
                    Enganche = Enganche,
                    Interes = item.Interes,
                    TemplateCreditoId_FK = TemplateId_FK
                };
                PlazosTemplate.Add(PlazoTemplateCredito);
            }
            return PlazosTemplate;
        }

        private bool CrearTemplate(CreTemplateCredito Template, List<CreTemplatePlazosVM> Plazos, string Modelos, string Sucursales, int CompanyId_FK)
        {
            try
            {
                int TemplateId_FK = _TemplateCreditoService.GuardarTemplate(Template);

                _TemplateCreditoService.GuardarPlazosTemplate(_PrepararPlazos(Plazos, TemplateId_FK, Template.Enganche.Value), TemplateId_FK);

                _TemplateCreditoService.GuardarArticulosSeleccionadosTemplate(Modelos, TemplateId_FK, CurrentUserId);

                _TemplateCreditoService.GuardarSucursalesSeleccionadosTemplate(Sucursales, TemplateId_FK, CompanyId_FK, CurrentUserId);

                return true;
            }
            catch { }

            return false;

        }

        private bool ActualizarTemplate(CreTemplateCredito Template, int TemplateId_FK, List<CreTemplatePlazosVM> Plazos, string Modelos, string Sucursales, int CompanyId_FK)
        {
            try
            {
                _TemplateCreditoService.GuardarTemplate(Template, Update: true);

                _TemplateCreditoService.GuardarPlazosTemplate(_PrepararPlazos(Plazos, TemplateId_FK, Template.Enganche.Value), TemplateId_FK);

                //_TemplateCreditoService.GuardarArticulosSeleccionadosTemplate(Modelos, TemplateId_FK, CurrentUserId);

                //_TemplateCreditoService.GuardarSucursalesSeleccionadosTemplate(Sucursales, TemplateId_FK, CompanyId_FK, CurrentUserId);

                return true;
            }
            catch { }

            return false;

        }

        private List<CrePlazosArticuloTemplateCredito> PlazosArticulos()
        {
            return  _TemplateCreditoService.PlazosArticulos();
        }

        private string ModelosSocio(int TemplateId_FK)
        {
            string result = string.Empty;
            var ModelosSocio = _TemplateCreditoService.ModeloSocio(TemplateId_FK, CurrentUserWarehouseId, CurrentCompanyId);
            if (ModelosSocio != null)
            {
                result = String.Join(",", ModelosSocio);
            }
            return result;
        }

        private void WarehouseOptions(int CompanyId)
        {
            ViewBag.Division = _ComboBoxService.GetDivision(CompanyId, true).ToList();
            ViewBag.Zone = _ComboBoxService.GetZone(CompanyId, true).ToList();
            ViewBag.Plaza = _ComboBoxService.GetPlaza(CompanyId, true).ToList();

            ViewBag.TypeWarehouse = _ComboBoxService.GetTypeWarehouse(true).ToList();
            ViewBag.TypeProduct = _ComboBoxService.GetTypeProduct(true).ToList();
            ViewBag.BranchClassification = _ComboBoxService.GetBranchClassification(CompanyId, true).ToList();
            ViewBag.BranchType = _ComboBoxService.GetBranchType(CompanyId, true).ToList();

        }

        private SucursalesTemplateVM _SucursalesTemplateVM(int TemplateId, int CompanyId_FK)
        {
            SucursalesTemplateVM result = new SucursalesTemplateVM();

            var Sucursales = _TemplateCreditoService.Sucursales(TemplateId, CompanyId_FK);
            var SucursalesTemplate = Sucursales.Where(a => a.Cre_TemplateCredito_FK == TemplateId);
            foreach(var plaza in _ComboBoxService.GetPlaza(CompanyId_FK, true).OrderBy(a=>a.Text))
            {
                List<ItemVM> _sucursales = new List<ItemVM>();
                int Cat_PlazaId_FK = Convert.ToInt32(plaza.Value);
                foreach (var sucursal in Sucursales.Where(a => a.Cat_PlazaId_FK == Cat_PlazaId_FK).OrderBy(a => a.Name))
                {
                    var _selected = SucursalesTemplate.Where(a => a.Id == sucursal.Id).FirstOrDefault();
                    _sucursales.Add(new ItemVM
                    {
                        id = sucursal.Id,
                        text = sucursal.Name,
                        fullName = string.Format("{0} | {1}", sucursal.Id, sucursal.Name) ,
                        expanded = false,
                        selected = _selected != null
                    });
                }
                if (_sucursales.Count > 0)
                {
                    result.items.Add(new ItemVM
                    {
                        id = Cat_PlazaId_FK + 10000,
                        text = plaza.Text,
                        fullName = plaza.Text,
                        items = _sucursales,
                        expanded = false,

                    });
                }
            }
            return result;
        }

        private SucursalesTemplateVM _SucursalesTemplateVM(int TemplateId, int CompanyId_FK,
            int? Zone, int? Division,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {
            List<ItemVM> _sucursales = new List<ItemVM>();
            SucursalesTemplateVM result = new SucursalesTemplateVM();

            bool All = (Zone == null && Division == null & Plaza == null && BranchClassification == null && BranchType == null);

            var Sucursales = _TemplateCreditoService.Sucursales(CompanyId_FK, Zone, Division, Plaza, BranchClassification, BranchType);
            var SucursalesTemplate = Sucursales.Where(a => a.Cre_TemplateCredito_FK == TemplateId);

            if (All)
            {
                foreach (var sucursal in Sucursales)
                {
                    var _selected = SucursalesTemplate.Where(a => a.Id == sucursal.Id).FirstOrDefault();
                    _sucursales.Add(new ItemVM
                    {
                        id = sucursal.Id,
                        text = sucursal.Name,
                        fullName = string.Format("{0} | {1}", sucursal.Id, sucursal.Name),
                        expanded = false,
                        selected = _selected != null
                    });
                }

            } else
            {
                foreach (var sucursal in Sucursales)
                {
                    var _selected = SucursalesTemplate.Where(a => a.Id == sucursal.Id).FirstOrDefault();
                    _sucursales.Add(new ItemVM
                    {
                        id = sucursal.Id,
                        text = sucursal.Name,
                        fullName = string.Format("{0} | {1}", sucursal.Id, sucursal.Name),
                        expanded = false,
                        selected = _selected != null
                    });
                }
            }

            var RootTitle = " Sucursales encontradas: " + _sucursales.Count;

            result.items.Add(new ItemVM
            {
                id = 10000,
                text = "Sucursales",
                fullName = RootTitle,
                items = _sucursales,
                expanded = true,

            });

            return result;
        }

        private List<ItemVM> _SucursalesActualesVM(int TemplateId, int CompanyId_FK)
        {
            List<ItemVM> _sucursales = new List<ItemVM>();

            var Sucursales = _TemplateCreditoService.Sucursales(TemplateId, CompanyId_FK);
            var SucursalesTemplate = Sucursales.Where(a => a.Cre_TemplateCredito_FK == TemplateId).ToList();
            foreach (var sucursal in Sucursales)
            {
                var _selected = SucursalesTemplate.Where(a => a.Id == sucursal.Id).FirstOrDefault();
                if (_selected != null)
                {
                    _sucursales.Add(new ItemVM
                    {
                        id = sucursal.Id,
                        text = sucursal.Name,
                        fullName = string.Format("{0} | {1}", sucursal.Id, sucursal.Name),
                        expanded = true,
                        selected = true
                    });
                }
            }


            return _sucursales;
        }

        public class SucursalesTemplateVM
        {
            public List<ItemVM> items { get; set; }
            public SucursalesTemplateVM() { items = new List<ItemVM>(); }

        }

        public class ModelosTemplateVM
        {
            public List<ItemVM> items { get; set; }
            public ModelosTemplateVM() { items = new List<ItemVM>(); }
        }


        public class ItemVM
        {
            public int id { get; set; }
            public string text { get; set; }
            public string fullName { get; set; }
            public bool expanded { get; set; } = true;
            public string position { get; set; } = string.Empty;
            public int record_id { get; set; }
            public bool selected { get; set; } = false;
            public int level { get; set; }

            public List<ItemVM> items { get; set; }

            public ItemVM() { items = new List<ItemVM>(); }
        }

        public class ArticuloVM
        {
            public int Id { get; set; }
            public string Codigo { get; set; }
            public string Modelo { get; set; }
            public bool Activo { get; set; }
            public string Marca { get; set; }
            public int MarcaId_FK { get; set; }
            public decimal? PrecioMinimo { get; set; } = 0;
            public decimal? PrecioMaximo { get; set; } = 0;
            public decimal? PrecioListaSugerido { get; set; } = 0;
            public int ArticuloTemplateCreditoId_FK { get; set; }
            public int PlazosArticuloTemplateCreditoId_FK { get; set; }

            public List<PlazosArticuloVM> Plazos { get; set; }

            public ArticuloVM()
            {
                Plazos = new List<PlazosArticuloVM>();
            }

        }

        public class PlazosArticuloVM
        {
            public int Id { get; set; }
            public decimal Semanas { get; set; }
            public decimal Enganche { get; set; }
            public decimal Interes { get; set; }
        }

        public class TemplateCoreVM
        {
            public int Id { get; set; }
            public string Code { get; set; }
            public string Name { get; set; }
        }

        public class SucursalCoreVM
        {
            public int Id { get; set; }
            public string Code { get; set; }
            public string Name { get; set; }
            public int? Cre_TemplateCredito_FK { get; set; }
        }

    }

    public class JsonModelBinder : IModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var request = controllerContext.HttpContext.Request;
            using (var reader = new StreamReader(request.InputStream))
            {
                var json = reader.ReadToEnd();
                return JsonConvert.DeserializeObject(json, bindingContext.ModelType);
            }
        }
    }

}