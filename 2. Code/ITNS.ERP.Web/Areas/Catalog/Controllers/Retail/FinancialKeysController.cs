using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class FinancialKeysController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<BranchClassification> _BranchClassificationRepository;
        private readonly IEntityBaseRepository<Retail_FinancialKeys> _Retail_FinancialKeysRepository;
        protected readonly IComboBox _IComboBox;
        #endregion
        #region Constructor
        public FinancialKeysController(
            IEntityBaseRepository<BranchClassification> BranchClassificationRepository,
            IEntityBaseRepository<Retail_FinancialKeys> Retail_FinancialKeysRepository,
            IComboBox IComboBox,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _BranchClassificationRepository = BranchClassificationRepository;
            _Retail_FinancialKeysRepository = Retail_FinancialKeysRepository;
            _IComboBox = IComboBox;
        }
        #endregion
        // GET: Catalog/FinancialKeys
        public ActionResult Index()
        {
            

           var Lst_Retail_FinancialKey = _Retail_FinancialKeysRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                .AsNoTracking()
                .ToList()
                .Select(a => new FinancialKeysVM(a));

            ViewBag.ActionMenuUrl = "/Catalog/FinancialKeys/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Financial = CbmFinancialCompanies;
            return View(Lst_Retail_FinancialKey);
        }

        [HttpPost]
        public ActionResult Index(bool? Active, FinancialCompanies? financialCompanies)
        {


            var Lst_Retail_FinancialKey = _Retail_FinancialKeysRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
            (Active==null || a.Active==Active)&&
            (financialCompanies==null || a.Financial==financialCompanies)
            )
                 .AsNoTracking()
                 .ToList()
                 .Select(a => new FinancialKeysVM(a));

            ViewBag.ActionMenuUrl = "/Catalog/FinancialKeys/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Financial = CbmFinancialCompanies;
            return View(Lst_Retail_FinancialKey);
        }
        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            ViewBag.Financial = CbmFinancialCompanies;
            ViewBag.Title = string.Format("{0} llave financiera", Resource.Create);
            ViewBag.ActionMenuUrl = "/Catalog/FinancialKeys/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FinancialKeysVM vm)
        {
            if (ModelState.IsValid)
            {
                Retail_FinancialKeys financialKeys = new Retail_FinancialKeys
                {
                    Cat_CompanyId_FK=CurrentCompanyId,
                    Financial = vm.Financial,
                    CredentialId = vm.CredentialId,
                    Credential=vm.Credential,
                    Active=vm.Active,
                    Created_Date=DateTime.Now,
                    Created_User=CurrentUserId
                };
                _Retail_FinancialKeysRepository.Add(financialKeys);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            ViewBag.Action = "Create";
            ViewBag.Financial = CbmFinancialCompanies;
            ViewBag.Title = string.Format("{0} llave financiera", Resource.Create);
            ViewBag.ActionMenuUrl = "/Catalog/FinancialKeys/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }

        [HttpGet]
        public ActionResult Edit(int Id)
        {
            var FinancialKeyData = _Retail_FinancialKeysRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (FinancialKeyData == null)
                return RedirectToAction("Index");

            ViewBag.Action = "Edit";
            ViewBag.Financial = CbmFinancialCompanies;
            ViewBag.Title = string.Format("{0} llave financiera", Resource.Edit);
            ViewBag.ActionMenuUrl = "/Catalog/FinancialKeys/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", new FinancialKeysVM(FinancialKeyData));

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(FinancialKeysVM vm)
        {
            if (vm.Id == null)
                ModelState.AddModelError("", "No se puede llevar acabo la operacion");

            var FinancialKeyData = _Retail_FinancialKeysRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (FinancialKeyData == null)
                return RedirectToAction("Index");


            if (ModelState.IsValid)
            {
                FinancialKeyData.Financial = vm.Financial;
                FinancialKeyData.Credential = vm.Credential;
                FinancialKeyData.CredentialId = vm.CredentialId;
                FinancialKeyData.Active = vm.Active;
                FinancialKeyData.Modified_Date = DateTime.Now;
                FinancialKeyData.Modified_User = CurrentUserId;
                _Retail_FinancialKeysRepository.Edit(FinancialKeyData);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }

            ViewBag.Action = "Edit";
            ViewBag.Financial = CbmFinancialCompanies;
            ViewBag.Title = string.Format("{0} llave financiera", Resource.Edit);
            ViewBag.ActionMenuUrl = "/Catalog/FinancialKeys/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create",vm);
        }
        #region Private

        private IEnumerable<SelectListItem> CbmFinancialCompanies
        {
            get
            {
                yield return new SelectListItem { Text = FinancialCompanies.PayJoy.GetDisplayName(), Value = FinancialCompanies.PayJoy.ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.CreditoTotal.GetDisplayName(), Value = FinancialCompanies.CreditoTotal.ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.AmigoPaguito.GetDisplayName(), Value = FinancialCompanies.AmigoPaguito.ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.LessPago.GetDisplayName(), Value = FinancialCompanies.LessPago.ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.Otros.GetDisplayName(), Value = FinancialCompanies.Otros.ToString() };
                

            }
        }
        #endregion
    }
}