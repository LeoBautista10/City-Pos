using ITNS.ERP.Controllers; 
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories; 
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers; 
using System.Web.Mvc; 
using ITNS.ERP.Services;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.TravExp;
using System.Linq;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.TravExp;
using System.Collections.Generic;
using System;

namespace ITNS.ERP.Web.Areas.TravExp
{
    public class TypeExpenseController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Trav_TypeExpense> _Trav_TypeExpenseRepository; 
     
        protected readonly IComboBox _IComboBox; 
        #endregion

        #region Constructor 
        public TypeExpenseController(
            IEntityBaseRepository<Trav_TypeExpense> Trav_TypeExpenseRepository 
            , IComboBox IComboBox 
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _Trav_TypeExpenseRepository = Trav_TypeExpenseRepository; 
            _IComboBox = IComboBox;

        }
        #endregion 

        #region TypeExpense
        
        public ActionResult Index()
        {   
            ICollection<Trav_TypeExpenseVM> result = new List<Trav_TypeExpenseVM>();
            try
            {
                foreach (var item in _Trav_TypeExpenseRepository.GetAll())
                {
                    var Trav_TypeExpense = new Trav_TypeExpenseVM(item); 

                    result.Add(Trav_TypeExpense);
                } 
            }
            catch { } 
            return View(result);
        }


        public ActionResult Create()
        {

            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ExpenseType;
            ViewBag.Action = "Create";

            return View("TypeExpense");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Trav_TypeExpenseVM vm)
        { 
            try
            {
                if (_Trav_TypeExpenseRepository.CodeExists(vm.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Trav_TypeExpense newTrav_TypeExpense = new Trav_TypeExpense();

                    newTrav_TypeExpense.UpdateTrav_TypeExpense(vm, CurrentUserId, CurrentCompanyId, true);
                    _Trav_TypeExpenseRepository.Add(newTrav_TypeExpense);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ExpenseType;
            ViewBag.Action = "Create";

            return View("TypeExpense", vm);
        }

        public ActionResult Edit(int Id)
        {
            var _Trav_TypeExpense = _Trav_TypeExpenseRepository.GetSingle(a => a.Id == Id);

            if (_Trav_TypeExpense == null)
                return RedirectToAction("Index");

            Trav_TypeExpenseVM vm = new Trav_TypeExpenseVM(_Trav_TypeExpense);


            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);

            ViewBag.Title = Resource.Edit + " " + Resource.ExpenseType + ": " + vm.Name;
            ViewBag.Action = "Edit";

            return View("TypeExpense", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Trav_TypeExpenseVM vm)
        {
            try
            {
                var updateTrav_TypeExpense = _Trav_TypeExpenseRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (updateTrav_TypeExpense == null)
                    return RedirectToAction("Index");

                if (_Trav_TypeExpenseRepository.CodeExists(vm.Code, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateTrav_TypeExpense.UpdateTrav_TypeExpense(vm, CurrentUserId, CurrentCompanyId, false);
                     
                    _Trav_TypeExpenseRepository.Edit(updateTrav_TypeExpense);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Title = Resource.Edit + " " + Resource.ExpenseType + ": " + vm.Name;
            ViewBag.Action = "Edit";
            return View("TypeExpense", vm);
        }
         
        #endregion
    }
}