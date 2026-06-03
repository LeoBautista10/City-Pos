using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.Insaurce;
using ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog
{
    public class InsuranceCRController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Insaurce> _InsaurceRepository;
        private readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public InsuranceCRController(
            IEntityBaseRepository<Insaurce> InsaurceRepository,
             IComboBox IComboBox,
            IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _InsaurceRepository = InsaurceRepository;
            _IComboBox = IComboBox;
        }
        #endregion


        #region action

        // GET: Catalog/Insaurce
        public ActionResult Index()
        {
            List<InsaurceVM> Items = new List<InsaurceVM>();
            _InsaurceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                         .ToList()
                                         .ForEach(item => Items.Add(new InsaurceVM(item)));


            return View(Items);
        }


        public ActionResult Create()
        {


            ViewBag.Title = string.Format("{0} {1} || {2}", Resource.Create, Resource.Insurance, Resource.Credit);
            ViewBag.Action = "Create";
            
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InsaurceVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                Model.Insaurce newInsaurceVM = new Model.Insaurce();

                newInsaurceVM.UpdateInsaurceVM(vm, CurrentUserId, CurrentCompanyId, true);
             


                _InsaurceRepository.Add(newInsaurceVM);
                _unitOfWork.Commit();
                return RedirectToAction("Index");

            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


        _return:
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.SpecialOffer);
            ViewBag.Action = "Create";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var Data = _InsaurceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (Data == null)
                return RedirectToAction("Index");

            var vm = new InsaurceVM(Data);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.SpecialOffer);
            ViewBag.Action = "Edit";
            return View("Create", vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(InsaurceVM vm)
        {


            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                var Data = _InsaurceRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    return RedirectToAction("Index");

           

                Data.UpdateInsaurceVM(vm, CurrentUserId, CurrentCompanyId, false);
                _InsaurceRepository.Edit(Data);
                _unitOfWork.Commit();

                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


        _return:
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.SpecialOffer);
            ViewBag.Action = "Edit";
            return View("Create", vm);
        }


        #endregion
    }
}