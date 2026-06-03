using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class Retail_PayjoyItemModelsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Retail_PayjoyModel> _Retail_PayjoyModelRepository;
        #endregion

        #region Constructor
        public Retail_PayjoyItemModelsController(IEntityBaseRepository<Retail_PayjoyModel> Retail_PayjoyModelRepository,
            IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _Retail_PayjoyModelRepository = Retail_PayjoyModelRepository;
        }
        #endregion

        #region Actions
        // GET: Catalog/Retail_PayjoyItemModels

        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_Retail_PayjoyModel = new List<GenericCatalogVM>();

            _Retail_PayjoyModelRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_Retail_PayjoyModel => lst_Retail_PayjoyModel.Add(new GenericCatalogVM(_Retail_PayjoyModel)));

            ViewBag.Title = string.Format("{0}: {1} {2} ", Resource.Catalog, Resource.Add, "Payjoy Model");

            //ViewBag.ActionMenuUrl = "/Catalog/Retail_PayjoyItemModels/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lst_Retail_PayjoyModel);
        }

  
        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1} {2} ", Resource.Catalog, Resource.Add, "Payjoy Model");
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Retail_PayjoyItemModels/Index";
            //ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            ViewBag.Title = string.Format("{0}: {1} {2} ", Resource.Catalog, Resource.Add, "Payjoy Model");
            try
            {
                ModelState.Remove("Code");
                if (vm.Code.Length > 50)
                    ModelState.AddModelError("Code", Resource.MaxStringLength + "50");

                if (ModelState.IsValid)
                {
                    if (_Retail_PayjoyModelRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                    if (ModelState.IsValid)
                    {
                        Retail_PayjoyModel newDevice = new Retail_PayjoyModel();
                        newDevice.UpdatePayjoyModel(vm, CurrentUserId, CurrentCompanyId, true);
                        _Retail_PayjoyModelRepository.Add(newDevice);
                        _unitOfWork.Commit();
                        return RedirectToAction("Index");
                    }
                }
            }
            catch

            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "Create";
            // ViewBag.ActionMenuUrl = "/Catalog/Retail_PayjoyItemModels/Index";
            // ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }


        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var Data = _Retail_PayjoyModelRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1} {2} ", Resource.Catalog, Resource.Add, "Payjoy Model");
            ViewBag.Action = "Edit";
            //ViewBag.ActionMenuUrl = "/Catalog/Retail_PayjoyItemModels/Index";
            //ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            ViewBag.Title = string.Format("{0}: {1} {2} ", Resource.Catalog, Resource.Add, "Payjoy Model");
            ViewBag.Action = "Edit";
            try
            {
                ModelState.Remove("Code");
                if (vm.Code.Length > 50)
                    ModelState.AddModelError("Code", Resource.MaxStringLength + "50");

                var Data = _Retail_PayjoyModelRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_Retail_PayjoyModelRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdatePayjoyModel(vm, CurrentUserId, CurrentCompanyId, false);
                    _Retail_PayjoyModelRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            //ViewBag.ActionMenuUrl = "/Catalog/Retail_PayjoyItemModels/Index";
            // ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }


        #endregion

    }
}