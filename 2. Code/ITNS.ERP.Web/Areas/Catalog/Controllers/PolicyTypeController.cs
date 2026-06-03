using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Controllers;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{

    public class PolicyTypeController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<PolicyType> _PolicyTypeRepository;
        #endregion

        #region Constructor
        public PolicyTypeController(
            IEntityBaseRepository<PolicyType> PolicyTypeRepository
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _PolicyTypeRepository = PolicyTypeRepository;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ICollection<PolicyTypeVM> result = new List<PolicyTypeVM>();
            
            try
            {
                foreach (var item in _PolicyTypeRepository.GetAll())
                    result.Add(new PolicyTypeVM(item));
            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/PolicyType/Index"; 

            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/PolicyType/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.PolicyType;
            ViewBag.Action = "Create";
            return View("PolicyType");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PolicyTypeVM Model)
        {
            
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.PolicyType;
            ViewBag.Action = "Create";
            

            try
            {
                if (_PolicyTypeRepository.CodeExists(Model.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    PolicyType NewPolicyType = new PolicyType();
                    NewPolicyType.SetData(Model, CurrentUserId, true);

                    _PolicyTypeRepository.Add(NewPolicyType);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {ModelState.AddModelError("", Resource.AnUnexpectedError);}

            ViewBag.ActionMenuUrl = "/Catalog/PolicyType/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View("PolicyType", Model);
        }

        public ActionResult Edit(int Id)
        {
            var PolicyType = _PolicyTypeRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (PolicyType == null)
                return RedirectToAction("Index");

            PolicyTypeVM Model = new PolicyTypeVM(PolicyType);
            

            ViewBag.Title = Resource.Edit + " " + Resource.PolicyType + ": " + Model.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/PolicyType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("PolicyType", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PolicyTypeVM vm)
        {
         
            try
            {
                
                var PolicyType = _PolicyTypeRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (PolicyType == null)
                    return RedirectToAction("Index");
                

                if (_PolicyTypeRepository.CodeExists(vm.Code,vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    PolicyType.SetData(vm,CurrentUserId, false);
                    _PolicyTypeRepository.Edit(PolicyType);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Title = Resource.Edit + " " + Resource.PolicyType + ": " + vm.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/_PolicyType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("PolicyType", vm);
        }

        #endregion

        
    }
}