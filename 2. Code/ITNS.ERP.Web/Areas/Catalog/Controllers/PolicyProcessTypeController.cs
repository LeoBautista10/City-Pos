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
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Web.Helpers;
using System;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{

    public class PolicyProcessTypeController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<PolicyProcessType> _PolicyProcessTypeRepository;
        private readonly IEntityBaseRepository<PolicyTemplate> _PolicyTemplateRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public PolicyProcessTypeController(
            IEntityBaseRepository<PolicyProcessType> PolicyProcessTypeRepository
            ,IEntityBaseRepository<PolicyTemplate> PolicyTemplateRepository
            , IComboBox IComboBox

            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _IComboBox = IComboBox;
            _PolicyProcessTypeRepository = PolicyProcessTypeRepository;
            _PolicyTemplateRepository = PolicyTemplateRepository;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ICollection<PolicyProcessTypeVM> result = new List<PolicyProcessTypeVM>();
            
            try
            {
                foreach (var item in _PolicyProcessTypeRepository.GetAll())
                {
                    string templates = "";
                    var ptr = _PolicyTemplateRepository.FindBy(a=>a.Code.StartsWith(item.Id.ToString())).Select(a=>a.Code).ToArray();
                    if (ptr!=null)
                    {
                        foreach(var a in ptr)
                        {
                            templates += a + ", ";
                        }
                    }
                    var ppt = new PolicyProcessTypeVM(item);
                    ppt.Templates = templates;
                    ppt.aTemplates = ptr.ToList();

                    result.Add(ppt);
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Tipo de proceso de política ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/PolicyProcessType/Index"; 

            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/PolicyProcessType/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.PolicyProcessType;
            ViewBag.Action = "Create";
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            return View("PolicyProcessType");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PolicyProcessTypeVM Model)
        {
            
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.PolicyProcessType;
            ViewBag.Action = "Create";
            

            try
            {
                if (_PolicyProcessTypeRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    PolicyProcessType NewPolicyType = new PolicyProcessType();
                    NewPolicyType.SetData(Model, CurrentUserId, true);

                    _PolicyProcessTypeRepository.Add(NewPolicyType);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {ModelState.AddModelError("", Resource.AnUnexpectedError);}

            ViewBag.ActionMenuUrl = "/Catalog/PolicyProcessType/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);

            return View("PolicyProcessType", Model);
        }

        public ActionResult Edit(int Id)
        {
            var PolicyProcessType = _PolicyProcessTypeRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.SyncPOL.Where(b => b.Cat_CompanyId_FK == CurrentCompanyId).Any());//se agregó lo de companyid
            if (PolicyProcessType == null)
                return RedirectToAction("Index");

            PolicyProcessTypeVM Model = new PolicyProcessTypeVM(PolicyProcessType);
            

            ViewBag.Title = Resource.Edit + " " + Resource.PolicyProcessType + ": " + Model.Description;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/PolicyProcessType/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);

            return View("PolicyProcessType", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PolicyProcessTypeVM vm)
        {
         
            try
            {
                
                var PolicyType = _PolicyProcessTypeRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id && a.SyncPOL.Where(b => b.Cat_CompanyId_FK == CurrentCompanyId).Any());

                if (PolicyType == null)
                    return RedirectToAction("Index");
                

                if (_PolicyProcessTypeRepository.CodeExists(vm.Code,vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    PolicyType.SetData(vm,CurrentUserId, false);
                    _PolicyProcessTypeRepository.Edit(PolicyType);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Title = Resource.Edit + " " + Resource.PolicyProcessType + ": " + vm.Description;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/PolicyProcessType/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);

            return View("PolicyProcessType", vm);
        }

        #endregion

        
    }
}