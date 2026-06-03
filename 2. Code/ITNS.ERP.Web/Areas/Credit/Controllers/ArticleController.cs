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
    public class ArticleController : BaseController
    {

        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;

        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;
        private readonly IEntityBaseRepository<CreMarca> _CreMarcaRepository;
        private readonly IEntityBaseRepository<CreCandado> _CreCandadoRepository;
        private readonly IEntityBaseRepository<CreArticulo_Candado> _CreArticuloCandadoRepository;

        public ArticleController(IUnitOfWork unitOfWork
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreArticulo> CreArticuloRepository
            , IEntityBaseRepository<CreMarca> CreMarcaRepository
            , IEntityBaseRepository<CreCandado> CreCandadoRepository
            , IEntityBaseRepository<CreArticulo_Candado> CreArticuloCandadoRepository
            ) : base(unitOfWork)
        {
            _ArticleRepository = ArticleRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreArticuloRepository = CreArticuloRepository;
            _CreMarcaRepository = CreMarcaRepository;
            _CreCandadoRepository = CreCandadoRepository;
            _CreArticuloCandadoRepository = CreArticuloCandadoRepository;
        }

        public ActionResult Index(string Id="") {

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

        [HttpPost]
        public ActionResult GuardarArticuloCandado(FormCollection form)
        {
            int Id = 0;
            try
            {
                if (form["items"] != null)
                {
                    var marca = Convert.ToInt32(form["Id"].ToString());
                    var _items = JsonConvert.DeserializeObject<List<ArticuloCandado>>(form["items"].ToString()).OrderBy(a => a.ArticuloId);
                    foreach (var item in _items)
                    {
                        var articulo = _CreArticuloRepository.All.Where(a=>a.Id == item.ArticuloId).FirstOrDefault();
                        if (articulo!=null)
                        {
                            articulo.CandadoId_FK = item.CandadoId;
                            _CreArticuloRepository.Edit(articulo);
                        }
                    }
                    _unitOfWork.Commit();
                    Id = marca;
                }
            }
            catch { }
            return RedirectToAction("Index", new { Id = Id });
        }

        private IEnumerable<SelectListItem> Marcas(int Selected = 0)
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

        private List<CreArticuloVM> Articulos(int MarcaId)
        {
            List<CreArticuloVM> Articulos = new List<CreArticuloVM>();
            foreach (var item in _CreArticuloRepository.FindBy(a => a.MarcaId_FK == MarcaId))
            {
                var vm = new CreArticuloVM(item);
                var ac = _CreArticuloCandadoRepository.FindBy(a => a.ArticuloId == item.Id).Select(a => a.CandadoId);
                if (ac != null)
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

        public ActionResult ArticulosModelos()
        {
            List<ArticuloERPModeloFinanciera> Articulos = new List<ArticuloERPModeloFinanciera>();

            foreach(var Article in _ArticleRepository.All.AsNoTracking().Where(a=>a.Cat_CreArticuloId_Fk != null))
            {
                var modelo = _CreArticuloRepository.All.AsNoTracking().Where(a => a.Id == Article.Cat_CreArticuloId_Fk.Value).FirstOrDefault();
                if (modelo != null)
                {
                    var vm = new ArticuloERPModeloFinanciera();
                    vm.ArticuloERP_Id = Article.Id;
                    vm.CodigoArticuloERP = Article.Code;
                    vm.DescripcionArticuloERP = Article.Name;
                    vm.ModeloFinanciera_Id = modelo.Id;
                    vm.CodigoModeloFinanciera = modelo.Codigo;
                    vm.DescripcionModeloFinanciera = modelo.Modelo;
                    if (modelo.CandadoAsignado != null)
                    {
                        vm.CandadoId = modelo.CandadoAsignado.Id;
                        vm.DescripcionCandado = modelo.CandadoAsignado.Descripcion;
                    }
                    Articulos.Add(vm);

                }
            }

            //foreach (var item in _CreArticuloRepository.All.AsNoTracking())
            //{
            //    var vm = new ArticuloERPModeloFinanciera();
            //    vm.ModeloFinanciera_Id = item.Id;
            //    vm.CodigoModeloFinanciera = item.Codigo;
            //    vm.DescripcionModeloFinanciera = item.Modelo;
            //    if (item.CandadoAsignado != null)
            //    {
            //        vm.CandadoId = item.CandadoAsignado.Id;
            //        vm.DescripcionCandado = item.CandadoAsignado.Descripcion;
            //    }
            //    var Article = _ArticleRepository.All.AsNoTracking().Where(a => a.Cat_CreArticuloId_Fk == item.Id).FirstOrDefault();
            //    if (Article != null)
            //    {
            //        vm.ArticuloERP_Id = Article.Id;
            //        vm.CodigoArticuloERP = Article.Code;
            //        vm.DescripcionArticuloERP = Article.Name;
            //    }
            //}

            return View(Articulos);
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

        private List<CreCandadoVM> Candados()
        {
            List<CreCandadoVM> Candados = new List<CreCandadoVM>();
            foreach (var item in _CreCandadoRepository.All)
            {
                Candados.Add(new CreCandadoVM(item));
            }
            return Candados;
        }

        internal class ArticuloCandado
        {
            public int ArticuloId { get; set; }
            public int CandadoId { get; set; }
        }

        public class ArticuloERPModeloFinanciera
        {
            public int ArticuloERP_Id { get; set; }
            public int ModeloFinanciera_Id { get; set; }
            public string CodigoArticuloERP { get; set; }
            public string DescripcionArticuloERP { get; set; }
            public string CodigoModeloFinanciera { get; set; }
            public string DescripcionModeloFinanciera { get; set; }
            public int? CandadoId { get; set; }
            public string DescripcionCandado { get; set; }
        }
    }
}