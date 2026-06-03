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
    public class ZoneController : BaseController
    {
        // GET: Catalog/Zone
        #region Propierties
        private readonly IEntityBaseRepository<Model.Zone> _ZoneRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public ZoneController(IEntityBaseRepository<Model.Zone> ZoneRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ZoneRepository = ZoneRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<ZoneVM> list = new List<ZoneVM>();
            try
            {
                var Data = _ZoneRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                foreach (var item in Data)
                    list.Add(new ZoneVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo  Marca ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Catalog/Zone/Index";
            ViewBag.ActionMenuOperation = "Detail";


            return View("Index", list);

        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Zone;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/Zone/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ZoneVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Zone;
            try

            {
                if (_ZoneRepository.CodeExists(vm.Name, null, CurrentCompanyId))
                    ModelState.AddModelError("Name", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    Model.Zone newZone = new Model.Zone();
                    newZone.UpdateZone(vm, CurrentUserId, CurrentCompanyId, true);
                    _ZoneRepository.Add(newZone);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/Zone/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, true);

            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {


            ZoneVM Model = new ZoneVM();

            try
            {
                var updateZoneRepository = _ZoneRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateZoneRepository == null)
                    return RedirectToAction("Index");

                Model = new ZoneVM(updateZoneRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Zone + ": " + Model.Name;
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/Zone/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ZoneVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Zone + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateZoneRepository = _ZoneRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateZoneRepository == null)
                    return RedirectToAction("Index");

                if (_ZoneRepository.CodeExists(vm.Name, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {
                    updateZoneRepository.UpdateZone(vm, CurrentUserId, CurrentCompanyId, false);
                    _ZoneRepository.Edit(updateZoneRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.ActionMenuUrl = "/Catalog/Zone/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            return View("Create", vm);
        }
        #endregion
    }
}