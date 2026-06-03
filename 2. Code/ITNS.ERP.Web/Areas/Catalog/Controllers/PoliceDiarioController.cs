using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class PoliceDiarioController : BaseController
    {
        // GET: Catalog/Pol_Diario
        #region Propierties
        private readonly IEntityBaseRepository<Model.Pol_Diario> _Pol_DiarioRepository; 
        #endregion

        #region Constructor
        public PoliceDiarioController(IEntityBaseRepository<Model.Pol_Diario> Pol_DiarioRepository,
              IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _Pol_DiarioRepository = Pol_DiarioRepository; 
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> list = new List<GenericCatalogVM>();
            try
            {
                var Data = _Pol_DiarioRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                           .AsNoTracking()
                                           .ToList();

                foreach (var item in Data)
                    list.Add(new GenericCatalogVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo  Marca ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            ViewBag.Title = Resource.Catalog + ": "  + Resource.Pol_Diario;

            return View("Index", list);

        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Pol_Diario;
            ViewBag.Action = "Create"; 

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Pol_Diario;
            try

            {
                if (_Pol_DiarioRepository.CodeExists(vm.Name, null, CurrentCompanyId))
                    ModelState.AddModelError("Name", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    Model.Pol_Diario newPol_Diario = new Model.Pol_Diario();
                    newPol_Diario.UpdatePol_Diario(vm, CurrentUserId, CurrentCompanyId, true);
                    _Pol_DiarioRepository.Add(newPol_Diario);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create"; 

            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {


            GenericCatalogVM Model = new GenericCatalogVM();

            try
            {
                var updatePol_DiarioRepository = _Pol_DiarioRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updatePol_DiarioRepository == null)
                    return RedirectToAction("Index");

                Model = new GenericCatalogVM(updatePol_DiarioRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Pol_Diario + ": " + Model.Name;
            ViewBag.Action = "Edit"; 
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Pol_Diario + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updatePol_Diario  = _Pol_DiarioRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updatePol_Diario == null)
                    return RedirectToAction("Index");

                if (_Pol_DiarioRepository.CodeExists(vm.Name, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {
                    updatePol_Diario.UpdatePol_Diario(vm, CurrentUserId, CurrentCompanyId, false);
                    _Pol_DiarioRepository.Edit(updatePol_Diario);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); } 
            return View("Create", vm);
        }


        #endregion

    }

}