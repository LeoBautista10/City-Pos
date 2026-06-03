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
    public class Trav_CardController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<Trav_Card> _Trav_CardRepository; 
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public Trav_CardController( 
              IEntityBaseRepository<Trav_Card> Trav_CardRepository 
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        { 
            _Trav_CardRepository = Trav_CardRepository; 
            _IComboBox = IComboBox;

        }
        #endregion



        #region TypeExpense

        public ActionResult Index()
        {
            ICollection<Trav_CardVM> result = new List<Trav_CardVM>();
            try
            {
                foreach (var item in _Trav_CardRepository.GetAll())
                {
                    var Trav_Card = new Trav_CardVM(item);

                    result.Add(Trav_Card);
                }
            }
            catch { }
            return View(result);
        }


        public ActionResult Create()
        {

            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetUser(CurrentCompanyId);
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Card;
            ViewBag.Action = "Create";

            return View("TravCard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Trav_CardVM vm)
        {
            try
            {
                if (_Trav_CardRepository.CodeExists(vm.NoAccount, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Trav_Card newTrav_Card = new Trav_Card();

                    newTrav_Card.UpdateTrav_Card(vm, CurrentUserId, CurrentCompanyId, true);
                    _Trav_CardRepository.Add(newTrav_Card);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetUser(CurrentCompanyId);
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Card;
            ViewBag.Action = "Create";

            return View("TravCard", vm);
        }

        public ActionResult Edit(int Id)
        {
            var _Trav_Card = _Trav_CardRepository.GetSingle(a => a.Id == Id);

            if (_Trav_Card == null)
                return RedirectToAction("Index");

            Trav_CardVM vm = new Trav_CardVM(_Trav_Card);


            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true); 
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetUser(CurrentCompanyId);
            ViewBag.Title = Resource.Edit + " " + Resource.ExpenseType + ": " + vm.Name;
            ViewBag.Action = "Edit";

            return View("TravCard", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Trav_CardVM vm)
        {
            try
            {
                var updateTrav_Card = _Trav_CardRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (updateTrav_Card == null)
                    return RedirectToAction("Index");

                if (_Trav_CardRepository.CodeExists(vm.NoAccount, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateTrav_Card.UpdateTrav_Card(vm, CurrentUserId, CurrentCompanyId, false);

                    _Trav_CardRepository.Edit(updateTrav_Card);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetUser(CurrentCompanyId);
            ViewBag.Title = Resource.Edit + " " + Resource.Card + ": " + vm.Name;
            ViewBag.Action = "Edit";
            return View("TravCard", vm);
        }

        #endregion
    }
}