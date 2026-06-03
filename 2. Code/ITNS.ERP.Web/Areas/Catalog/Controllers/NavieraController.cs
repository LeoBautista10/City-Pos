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
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class NavieraController : BaseController
    {
        // GET: Catalog/Naviera
        #region Propierties
        private readonly IEntityBaseRepository<Model.Naviera> _NavieraRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public NavieraController(IEntityBaseRepository<Model.Naviera> NavieraRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _NavieraRepository = NavieraRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<NavieraVM> list = new List<NavieraVM>();
            try
            {
                var Data = _NavieraRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                foreach (var item in Data)
                    list.Add(new NavieraVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo  Envios ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
             
            return View("Index", list);

        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Naviera;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Naviera/Index";
            //ViewBag.ActionMenuOperation = "Write";

            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NavieraVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Naviera;
            try

            {
                if (_NavieraRepository.CodeExists(vm.Name, null, CurrentCompanyId))
                    ModelState.AddModelError("Name", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    Model.Naviera newNaviera = new Model.Naviera();
                    newNaviera.UpdateNaviera(vm, CurrentUserId, CurrentCompanyId, true);
                    _NavieraRepository.Add(newNaviera);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Naviera/Index";
            //ViewBag.ActionMenuOperation = "Write";

            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);

            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {


            NavieraVM Model = new NavieraVM();

            try
            {
                var updateNavieraRepository = _NavieraRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateNavieraRepository == null)
                    return RedirectToAction("Index");

                Model = new NavieraVM(updateNavieraRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Naviera + ": " + Model.Name;
            ViewBag.Action = "Edit";

            //ViewBag.ActionMenuUrl = "/Catalog/Naviera/Index";
            //ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NavieraVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Naviera + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateNavieraRepository = _NavieraRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateNavieraRepository == null)
                    return RedirectToAction("Index");

                if (_NavieraRepository.CodeExists(vm.Name, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {
                    updateNavieraRepository.UpdateNaviera(vm, CurrentUserId, CurrentCompanyId, false);
                    _NavieraRepository.Edit(updateNavieraRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            //ViewBag.ActionMenuUrl = "/Catalog/Naviera/Index";
            //ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            return View("Create", vm);
        }
        #endregion
    }
}