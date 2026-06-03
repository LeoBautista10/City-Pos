using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class DevicesController : BaseController
    {
        // GET: Catalog/Devices
        #region Propierties
        private readonly IEntityBaseRepository<Model.CompanyDevices> _DevicesRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public DevicesController(IEntityBaseRepository<Model.CompanyDevices> DevicesRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _DevicesRepository = DevicesRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<CompanyDevicesVM> list = new List<CompanyDevicesVM>();
            try
            {
                var Data = _DevicesRepository.FindBy(a => a.CompanyId_FK == CurrentCompanyId);

                foreach (var item in Data)
                    list.Add(new CompanyDevicesVM(item));

            }
            catch { }

            ViewBag.ActionMenuUrl = "/Catalog/Devices/Index";
            ViewBag.ActionMenuOperation = "Detail";


            return View("Index", list);

        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Devices;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/Devices/Index";
            ViewBag.ActionMenuOperation = "Write";



            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true);
            ViewBag.TypeDevices = _ComboBoxExtensions.GetTypeDevices(CurrentCompanyId, true);

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CompanyDevicesVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Brand;
            try

            {
               if (_DevicesRepository.CodeExists(vm.Name, null, CurrentCompanyId))
                    ModelState.AddModelError("Name", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    Model.CompanyDevices newDevice = new Model.CompanyDevices();
                    newDevice.UpdateDevices(vm, CurrentUserId, CurrentCompanyId, true);
                    _DevicesRepository.Add(newDevice);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch(Exception e) { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/Devices/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true);
            ViewBag.TypeDevices = _ComboBoxExtensions.GetTypeDevices(CurrentCompanyId, true);


            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {


            CompanyDevicesVM Model = new CompanyDevicesVM();

            try
            {
                var updateDevicesRepository = _DevicesRepository.GetSingle(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId);
                if (updateDevicesRepository == null)
                    return RedirectToAction("Index");

                Model = new CompanyDevicesVM(updateDevicesRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Brand + ": " + Model.Name;
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/Devices/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true);
            ViewBag.TypeDevices = _ComboBoxExtensions.GetTypeDevices(CurrentCompanyId, true);
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CompanyDevicesVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Brand + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateDevicesRepository = _DevicesRepository.GetSingle(a => a.Id == vm.Id && a.CompanyId_FK == CurrentCompanyId);
                if (updateDevicesRepository == null)
                    return RedirectToAction("Index");

                if (_DevicesRepository.CodeExists(vm.Name, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {
                    updateDevicesRepository.UpdateDevices(vm, CurrentUserId, CurrentCompanyId, false);
                    _DevicesRepository.Edit(updateDevicesRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.ActionMenuUrl = "/Catalog/Devices/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true);
            ViewBag.TypeDevices = _ComboBoxExtensions.GetTypeDevices(CurrentCompanyId, true);
            return View("Create", vm);
        }
        #endregion
    }
}