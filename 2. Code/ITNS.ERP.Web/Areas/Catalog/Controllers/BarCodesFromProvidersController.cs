using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers;
using System.Data.Entity;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class BarCodesFromProvidersController : BaseController
    {
        // GET: Catalog/BarCodesFromProviders
        #region propiedades
        private readonly IEntityBaseRepository<Model.BarCodesFromProviders> _BarCodesFromProvidersRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion


        #region constructores
        public BarCodesFromProvidersController(IEntityBaseRepository<Model.BarCodesFromProviders> BarCodesFromProvidersRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _BarCodesFromProvidersRepository = BarCodesFromProvidersRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region actions
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                lista = _BarCodesFromProvidersRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                    .AsNoTracking()
                    .ToList()
                    .Select(a => new GenericCatalogVM(a)).ToList();
                    
        

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo BarcodesFrom provider;"; 
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch{}

            //ViewBag.ActionMenuUrl = "/Catalog/ArticleBarCodesFromProviders/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.BarCode, Resource.Provider);
            return View("Index", lista);
        }

        public ActionResult Create()
        {
            ViewBag.Title =string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Add , Resource.BarCode);
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/ArticleBarCodesFromProviders/Index";
           // ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create(GenericCatalogVM Model)
        {
            try
            {


                

                if (_BarCodesFromProvidersRepository.CodeExists(CurrentCompanyId,Model.Name, null))
                    ModelState.AddModelError("Name", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.BarCodesFromProviders newArticleBarCodesFromProviders = new Model.BarCodesFromProviders();
                    newArticleBarCodesFromProviders.UpdateBarCodesFromProviders(Model, CurrentUserId, CurrentCompanyId, true);
                    _BarCodesFromProvidersRepository.Add(newArticleBarCodesFromProviders);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                throw;
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Add, Resource.BarCode);
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/ArticleBarCodesFromProviders/Index";
            //ViewBag.ActionMenuOperation = "Write";
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            var updateBarCodesFromProvidersRepository = _BarCodesFromProvidersRepository.FindBy(a => a.Id == Id &&
                                                                                                     a.Cat_CompanyId_FK == CurrentCompanyId)
                                                                                        .AsNoTracking()
                                                                                        .FirstOrDefault();
            
            if (updateBarCodesFromProvidersRepository == null)
                return RedirectToAction("Index");

            GenericCatalogVM Model = new GenericCatalogVM(updateBarCodesFromProvidersRepository);

            ViewBag.Title =string.Format("{0} {1} {2}", Resource.Edit, Resource.BarCode,  Model.Code);
            ViewBag.Action = "Edit";
            //ViewBag.ActionMenuUrl = "/Catalog/ArticleBarCodesFromProviders/Index";
            //ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(GenericCatalogVM Model)
        {
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Edit, Resource.BarCode, Model.Code);
            ViewBag.Action = "Edit";

            try
            {
                var UpdateBarCodesFromProvidersRepositry = _BarCodesFromProvidersRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (UpdateBarCodesFromProvidersRepositry == null)
                    return RedirectToAction("Index");

                if (_BarCodesFromProvidersRepository.CodeExists(CurrentCompanyId, Model.Name, Model.Id))
                    ModelState.AddModelError("Name", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateBarCodesFromProvidersRepositry.UpdateBarCodesFromProviders(Model, CurrentUserId, CurrentCompanyId, false);
                    _BarCodesFromProvidersRepository.Edit(UpdateBarCodesFromProvidersRepositry);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            //ViewBag.ActionMenuUrl = "/Catalog/ArticleBarCodesFromProviders/Index";
            //ViewBag.ActionMenuOperation = "Edit";
            
            return View("Create", Model);
        }

        #endregion
    }
}