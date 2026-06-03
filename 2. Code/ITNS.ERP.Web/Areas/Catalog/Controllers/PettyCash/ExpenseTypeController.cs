using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.PettyCash;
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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.PettyCash
{
    public class ExpenseTypeController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<ExpenseType> _ExpenseTypeRepository;
        #endregion
        #region Constructor
        public ExpenseTypeController(
            IEntityBaseRepository<ExpenseType> ExpenseTypeRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _ExpenseTypeRepository = ExpenseTypeRepository;
        }
        #endregion
        // GET: Catalog/ExpenseType
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_ExpeneType = new List<GenericCatalogVM>();

            _ExpenseTypeRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_expenseType => lst_ExpeneType.Add(new GenericCatalogVM(_expenseType)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.ExpenseType);
            

            return View("Index",lst_ExpeneType);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.ExpenseType);
            ViewBag.Action = "Create";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            try
            {
                if(ModelState.IsValid)
                    if(_ExpenseTypeRepository.CodeExists(vm.Code,null,CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);
                
                if (ModelState.IsValid)
                {
                    ExpenseType NewExpenseType = new ExpenseType();
                    NewExpenseType.UpdateExpenseType(vm, CurrentUserId, CurrentCompanyId, true);
                    _ExpenseTypeRepository.Add(NewExpenseType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.ExpenseType);
            ViewBag.Action = "Create";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var DataExpenseType = _ExpenseTypeRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataExpenseType == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(DataExpenseType);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.ExpenseType);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var DataExpenseType = _ExpenseTypeRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataExpenseType == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_ExpenseTypeRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataExpenseType.UpdateExpenseType(vm, CurrentUserId, CurrentCompanyId, false);
                    _ExpenseTypeRepository.Edit(DataExpenseType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.ExpenseType);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }

    }
}