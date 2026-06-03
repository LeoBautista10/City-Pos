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
using Newtonsoft.Json;
using ITNS.ERP.Web.Helpers;
using System;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{

    public class PolicyTemplateController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<PolicyTemplate> _PolicyTemplateRepository;
        private readonly IEntityBaseRepository<PolicyItemTemplate> _PolicyItemTemplateRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public PolicyTemplateController(
            IEntityBaseRepository<PolicyTemplate> PolicyTemplateRepository
            ,IEntityBaseRepository<PolicyItemTemplate> PolicyItemTemplateRepository
            , IComboBox IComboBox
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _PolicyTemplateRepository = PolicyTemplateRepository;
            _PolicyItemTemplateRepository = PolicyItemTemplateRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ICollection<PolicyTemplateVM> result = new List<PolicyTemplateVM>();
            ViewBag.Title = Resource.Catalog + " " + Resource.PolicyTemplate;

            try
            {
                if (User.IsInRole("Admin"))
                {
                    foreach (var item in _PolicyTemplateRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId))
                        result.Add(new PolicyTemplateVM(item));
                }
                else
                {
                    foreach (var item in _PolicyTemplateRepository.GetAll().Where(w=> w.IsRecurrent==true && w.Cat_CompanyId_FK == CurrentCompanyId))
                        result.Add(new PolicyTemplateVM(item));
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Plantilla de política ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/PolicyTemplate/Index"; 

            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.PolicyTemplate;
            PolicyTemplateVM PolicyTemplateVM = new PolicyTemplateVM();
            List<PolicyItemTemplateVM> PolicyItems = new List<PolicyItemTemplateVM>();
            PolicyItemTemplateVM PolicyItemTemplateVM = new PolicyItemTemplateVM();
            PolicyTemplateVM.PolicyItems = PolicyItems;
            ViewBag.ActionMenuUrl = "/Catalog/PolicyTemplate/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.PolicyTemplate = JsonConvert.SerializeObject(PolicyTemplateVM);
            ViewBag.Accounts = JsonConvert.SerializeObject(_IComboBox.GetAccount(CurrentCompanyId,true));
            ViewBag.AccountList = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Action = "Create";
            return View("PolicyTemplate");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string PolicyData)
        {
            
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.PolicyTemplate;
            ViewBag.Action = "Create";

            PolicyTemplateVM Model = JsonConvert.DeserializeObject<PolicyTemplateVM>(PolicyData);

            try
            {

                if (_PolicyTemplateRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    PolicyTemplate NewPolicytemplate = new PolicyTemplate();
                    NewPolicytemplate.SetData(Model, CurrentCompanyId, CurrentUserId, true);

                    _PolicyTemplateRepository.Add(NewPolicytemplate);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {ModelState.AddModelError("", Resource.AnUnexpectedError);}

            ViewBag.ActionMenuUrl = "/Catalog/PolicyTemplate/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View("PolicyTemplate", Model);
        }

        public ActionResult Edit(int Id)
        {

            PolicyTemplateVM Model = new PolicyTemplateVM();

            try
            {
                var PolicyTemplate = _PolicyTemplateRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (PolicyTemplate == null)
                    return RedirectToAction("Index");

                Model = new PolicyTemplateVM(PolicyTemplate);

            }
            catch (Exception ex) { Utilities.Log(0,ex,0); return RedirectToAction("Index"); }

            ViewBag.ActionMenuUrl = "/Catalog/PolicyTemplate/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " " + Resource.PolicyTemplate + " " + Model.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.PolicyTemplate = JsonConvert.SerializeObject(Model);
            ViewBag.Accounts = JsonConvert.SerializeObject(_IComboBox.GetAccount(CurrentCompanyId, true));
            ViewBag.AccountList = _IComboBox.GetAccount(CurrentCompanyId, true);

            return View("PolicyTemplate");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(string PolicyData)
        {
            PolicyTemplateVM vm = JsonConvert.DeserializeObject<PolicyTemplateVM>(PolicyData);

            try
            {

                var PolicyTemplate = _PolicyTemplateRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (PolicyTemplate == null)
                    return RedirectToAction("Index");

                if (_PolicyTemplateRepository.CodeExists(vm.Code,vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {

                    _PolicyItemTemplateRepository.DeleteWhere(a=>a.Pol_PolicyTemplateId_FK== vm.Id);
                    _unitOfWork.Commit();
                    PolicyTemplate.SetData(vm, CurrentCompanyId, CurrentUserId, false);
                    _PolicyTemplateRepository.Edit(PolicyTemplate);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");

                }
            }

            catch (Exception ex) { Utilities.Log(0, ex, 0); ModelState.AddModelError("", Resource.AnUnexpectedError); }


            ViewBag.Title = Resource.Edit + " " + Resource.PolicyTemplate + ": " + vm.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/PolicyTemplate/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.PolicyTemplate = JsonConvert.SerializeObject(vm);
            ViewBag.Accounts = JsonConvert.SerializeObject(_IComboBox.GetAccount(CurrentCompanyId, true));

            return View("PolicyTemplate");
        }

        public ActionResult ViewItemData(string Code)
        {
            PolicyTemplateVM Model = null;
            if (Code != null && Code.Trim().Length>0)
            {
                var PolicyTemplate = _PolicyTemplateRepository.GetSingle(a => a.Code == Code && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (PolicyTemplate != null)
                    Model = new PolicyTemplateVM(PolicyTemplate);
            }
            return Json(JsonConvert.SerializeObject(Model));
        }

        public ActionResult ShowTemplate(string Code)
        {
            try
            {
                if (Code != null)
                {
                    var PolicyTemplate = _PolicyTemplateRepository.GetSingle(a => a.Code == Code && a.Cat_CompanyId_FK == CurrentCompanyId);
                    if (PolicyTemplate != null)
                        return RedirectToAction("Edit", new { Id = PolicyTemplate.Id });
                }
            }
            catch { }
            return RedirectToAction("Index");
        }

        public JsonResult GetViewModel(int? Id)
        {
            PolicyTemplateVM Model = new PolicyTemplateVM();
            try
            {
                if (Id!=null)
                {
                    var PolicyTemplate = _PolicyTemplateRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                    if (PolicyTemplate != null)
                        Model = new PolicyTemplateVM(PolicyTemplate);
                }
            }
            catch (Exception ex) { Utilities.Log(0, ex, 0); }
            ViewBag.ActionMenuUrl = "/Catalog/PolicyTemplate/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return Json(JsonConvert.SerializeObject(Model));
        }

        #endregion
    }
}