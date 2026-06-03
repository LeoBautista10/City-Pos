using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class DownPaymentPercentagesController : BaseController
    {
        #region Propierties
        private readonly IEntityBaseRepository<Model.RetailDownPaymentPercentages> _RetailDownPaymentPercentagesRepository;
        private readonly IEntityBaseRepository<Model.Group> _GroupRepository;
        private readonly IComboBox _ComboBoxExtensions;

        public DownPaymentPercentagesController(IEntityBaseRepository<Model.RetailDownPaymentPercentages> RetailDownPaymentPercentagesRepository,
            IEntityBaseRepository<Model.Group> GroupRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _RetailDownPaymentPercentagesRepository = RetailDownPaymentPercentagesRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _GroupRepository = GroupRepository;
        }
        #endregion

        #region Constructor

        #endregion
        #region Actions
        // GET: Catalog/DownPaymentPercentages
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        public ActionResult Index()
        {
            List<DownPaymentPercentagesVM> lst_data = new List<DownPaymentPercentagesVM>();

            _RetailDownPaymentPercentagesRepository.FindBy(a => a.Group.Cat_CompanyId_FK == CurrentCompanyId)
                                                   .ToList()
                                                   .ForEach(item => lst_data.Add(new DownPaymentPercentagesVM(item)));
            ViewBag.ActionMenuUrl = "/Catalog/DownPaymentPercentages/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(lst_data);
        }

        // GET: Catalog/DownPaymentPercentages
        public ActionResult Create()
        {

            ViewBag.Group = GetGroups();
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Add, Resource.DownPaymentPercentage);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/DownPaymentPercentages/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DownPaymentPercentagesVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    Model.RetailDownPaymentPercentages NewP = new Model.RetailDownPaymentPercentages();
                    NewP.UpdateRetailDownPaymentPercentages(vm, CurrentUserId, CurrentCompanyId, true);
                    _RetailDownPaymentPercentagesRepository.Add(NewP);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Group = GetGroups();
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Add, Resource.DownPaymentPercentage);
            ViewBag.Action = "Create";

            ViewBag.ActionMenuUrl = "/Catalog/DownPaymentPercentages/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var Data = _RetailDownPaymentPercentagesRepository.GetSingle(a => a.Cat_GroupId_FK == Id && a.Group.Cat_CompanyId_FK == CurrentCompanyId);

            if (Data == null)
                return RedirectToAction("Index");

            var vm = new DownPaymentPercentagesVM(Data);


            ViewBag.Group = GetGroups();
            ViewBag.Title =string.Format("{0}: {1} {2}",Resource.Catalog, Resource.Update, Resource.DownPaymentPercentage);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/DownPaymentPercentages/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create",vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DownPaymentPercentagesVM vm)
        {

            RetailDownPaymentPercentages DataToUpdate =null;

            try
            {
                if (ModelState.IsValid)
                {
                    DataToUpdate = _RetailDownPaymentPercentagesRepository.GetSingle(a => a. Cat_GroupId_FK == vm.GroupId && a.Group.Cat_CompanyId_FK == CurrentCompanyId);
                    if (DataToUpdate == null)
                        goto _return;

                    DataToUpdate.UpdateRetailDownPaymentPercentages(vm, CurrentUserId, CurrentCompanyId, false);

                    _RetailDownPaymentPercentagesRepository.Edit(DataToUpdate);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
             
            _return:
            ViewBag.Group = GetGroups();
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Update, Resource.DownPaymentPercentage);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/DownPaymentPercentages/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);

        }
        #endregion

        #region Ajax 

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult DeletePercentages(int Id)
        {
            var data = _RetailDownPaymentPercentagesRepository.GetSingle(a => a.Cat_GroupId_FK == Id);

            if (data == null)
                return Json(0);

            _RetailDownPaymentPercentagesRepository.Delete(data);
            _unitOfWork.Commit();
            return Json(true);

        }
        #endregion
        #region Private 
        private IEnumerable<SelectListItem> GetGroups()
        {

            
           var Grps=  _RetailDownPaymentPercentagesRepository.FindBy(a => a.Group.Cat_CompanyId_FK == CurrentCompanyId).Select(a => a.Cat_GroupId_FK).ToList();

            var GroupDats = _GroupRepository.FindBy(a => a.Active && a.Cat_CompanyId_FK == CurrentCompanyId && !Grps.Contains(a.Id)).ToList();

            foreach(var item in GroupDats)
                yield return new SelectListItem { Text =string.Format("{0} | {1}", item.Code,item.Name), Value = item.Id.ToString() };
            
        }

        
        #endregion
    }
}