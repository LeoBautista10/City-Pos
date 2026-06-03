using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Services;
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
    public class SellerCentersController : BaseController
    {

        #region propiedades
        private readonly IEntityBaseRepository<Model.ExternalConnection> _SellerCenterRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructor
        public SellerCentersController(IEntityBaseRepository<Model.ExternalConnection> SellerCenterRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _SellerCenterRepository = SellerCenterRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        // GET: Catalog/SellerCenters
        #region Actions
        public ActionResult Index()
        {
            List<SellerCenterVM> lst = new List<SellerCenterVM>();

            var data = _SellerCenterRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId).ToList();

            foreach(var item in data)
                lst.Add(new SellerCenterVM(item));

            return View("Index",lst);
        }
        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.Add, Resource.SellerCenter);
            ViewBag.Action = "Create";
            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClaveAPIs = Get_ClaveAPIs.OrderBy(a => a.Text);
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(SellerCenterVM vm)
        {
            try
            {
                if (!string.IsNullOrEmpty(vm.Code))
                {
                    if (_SellerCenterRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);
                }

                if (ModelState.IsValid)
                {
                    vm.PrivateKey = EncryptionService.Encrypt(vm.PrivateKey);

                    Model.ExternalConnection NewSellerCenter = new Model.ExternalConnection();
                    NewSellerCenter.UpdateSellerCenter(vm, CurrentUserId, CurrentCompanyId, true);
                    _SellerCenterRepository.Add(NewSellerCenter);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Add,Resource.SellerCenter);
            ViewBag.Action = "Create";
            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClaveAPIs = Get_ClaveAPIs.OrderBy(a => a.Text);
            return View();
        }

        public ActionResult Edit(int Id)
        {
            SellerCenterVM vm = new SellerCenterVM();
            try
            {
                var Data_SellerCenter = _SellerCenterRepository.GetSingle(a => a.Id == Id);
                if (Data_SellerCenter == null)
                    return RedirectToAction("Index");

                vm=new SellerCenterVM(Data_SellerCenter);
                
            }
            catch 
            {

                return RedirectToAction("Index");
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, vm.Code);
            ViewBag.Action = "Edit";
            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClaveAPIs = Get_ClaveAPIs.OrderBy(a => a.Text);
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SellerCenterVM vm)
        {
            try
            {
                var Data_SellerCenter = _SellerCenterRepository.GetSingle(a => a.Id == vm.Id);
                if (Data_SellerCenter == null)
                    return RedirectToAction("Index");


                if (!string.IsNullOrEmpty(vm.Code))
                {
                    if (_SellerCenterRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);
                }

                if (ModelState.IsValid)
                {
                    vm.PrivateKey = EncryptionService.Encrypt(vm.PrivateKey);
                    

                    Data_SellerCenter.UpdateSellerCenter(vm, CurrentUserId, CurrentCompanyId, false);
                    _SellerCenterRepository.Edit(Data_SellerCenter);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, vm.Code);
            ViewBag.Action = "Edit";
            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClaveAPIs = Get_ClaveAPIs.OrderBy(a=>a.Text);
            return View("Create", vm);
        }
        #endregion

        #region Private

        private IEnumerable<SelectListItem> Get_ClaveAPIs
        {
            get
            {
                //yield return new SelectListItem { Text = "Amazon", Value = "Amazon" };
                yield return new SelectListItem { Text = "Walmart", Value = "Walmart" };
                yield return new SelectListItem { Text = "Liverpool", Value = "Liverpool" };
                yield return new SelectListItem { Text = "Linio", Value = "Linio" };
                yield return new SelectListItem { Text = "Coppel", Value = "Coppel" };
                yield return new SelectListItem { Text = "Magento", Value = "Magento" };
               // yield return new SelectListItem { Text = "Sears/Claro shop", Value = "searsclaroshop" };
                //yield return new SelectListItem { Text = "GAIA", Value = "Gaia" };
            }
        }


        #endregion

    }
}