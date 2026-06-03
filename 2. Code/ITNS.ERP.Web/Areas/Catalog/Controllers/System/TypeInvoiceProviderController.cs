using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace ITNS.ERP.Web.Areas.Catalog
{
    public class TypeInvoiceProviderController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<TypeInvoiceProvider> _TypeInvoiceProviderRepository;
        private readonly IEntityBaseRepository<CompanySystemAlteration> _CompanySystemAlterationRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public TypeInvoiceProviderController(
            IEntityBaseRepository<TypeInvoiceProvider> TypeInvoiceProviderRepository
            , IEntityBaseRepository<CompanySystemAlteration> CompanySystemAlterationRepository
            , IComboBox ComboBoxExtensions
            , IUnitOfWork _iunitOfWork
            ) : base(_iunitOfWork)
        {
            _TypeInvoiceProviderRepository = TypeInvoiceProviderRepository;
            _CompanySystemAlterationRepository = CompanySystemAlterationRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
          IEnumerable< TypeInvoiceProviderVM> lst_data = new List<TypeInvoiceProviderVM>();

            lst_data = _TypeInvoiceProviderRepository.GetAll()
                                                     .AsNoTracking()
                                                     .ToList()
                                                     .Select(a=>new TypeInvoiceProviderVM(a)); 


            //foreach (var item in data)
            //    lst_data.Add(new TypeInvoiceProviderVM(item));

            return View(lst_data);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.TypeOf2 + " " + Resource.File;
            ViewBag.Action = "Create";

            GetViewBags();

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TypeInvoiceProviderVM vm)
        {
            try
            {
             
                if (_TypeInvoiceProviderRepository.FindBy(a=> a.Code== vm.Code).Any())
                    ModelState.AddModelError("Code", Resource.CodeExists);

               var ConfigCompany= _CompanySystemAlterationRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                if (ConfigCompany.PPInvoiceGroupClassifier && vm.ExpenseGroupId == null)
                    ModelState.AddModelError("ExpenseGroupId", Resource.Required);

                if (!ModelState.IsValid)
                    goto _return;


                TypeInvoiceProvider newTypeInvoiceProvider = new TypeInvoiceProvider
                {
                    Code = vm.Code,
                    Name = vm.Name,
                    NoExpense = vm.NoExpense,
                    NoEDR = vm.NoEDR,
                    Cat_AccountExpense_Id_FK = vm.Cat_AccountExpense_Id,
                    Cat_ExpenseGroupId_FK=vm.ExpenseGroupId,
                    Active = vm.Active,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId
                };

                _TypeInvoiceProviderRepository.Add(newTypeInvoiceProvider);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index"); 

              

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
            GetViewBags();
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            TypeInvoiceProviderVM Model = new TypeInvoiceProviderVM();

            try
            {
                var updateBuyersRepository = _TypeInvoiceProviderRepository.GetSingle(a => a.Id == Id );
                if (updateBuyersRepository == null)
                    return RedirectToAction("Index");


                Model = new TypeInvoiceProviderVM(updateBuyersRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Type + " " + Resource.File + ": " + Model.Name;
            ViewBag.Action = "Edit";

            GetViewBags();
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TypeInvoiceProviderVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.TypeOf + Resource.File + ": " + vm.Name;
            ViewBag.Action = "Edit";
         
            try
            {
                var updateTypeInvoiceProviderRepository = _TypeInvoiceProviderRepository.GetSingle(a => a.Id == vm.Id);
                if (updateTypeInvoiceProviderRepository == null)
                    return RedirectToAction("Index");


                var ConfigCompany = _CompanySystemAlterationRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                if (ConfigCompany.PPInvoiceGroupClassifier && vm.ExpenseGroupId == null)
                    ModelState.AddModelError("ExpenseGroupId", Resource.Required);

                if (!ModelState.IsValid)
                    goto _return;


              
                    updateTypeInvoiceProviderRepository.Name = vm.Name;
                    updateTypeInvoiceProviderRepository.NoExpense = vm.NoExpense;
                    updateTypeInvoiceProviderRepository.NoEDR = vm.NoEDR;
                    updateTypeInvoiceProviderRepository.Cat_AccountExpense_Id_FK = vm.Cat_AccountExpense_Id;
                    updateTypeInvoiceProviderRepository.Active = vm.Active;
                    updateTypeInvoiceProviderRepository.Modified_Date = DateTime.Now;
                    updateTypeInvoiceProviderRepository.Modified_User = CurrentUserId;
                    updateTypeInvoiceProviderRepository.Cat_ExpenseGroupId_FK = vm.ExpenseGroupId;

                    _TypeInvoiceProviderRepository.Edit(updateTypeInvoiceProviderRepository);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
            GetViewBags();
            return View("Create", vm);
        }
        #endregion

        #region Private
        public void GetViewBags()
        {
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.EnableInvoiceGroup = _CompanySystemAlterationRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId).PPInvoiceGroupClassifier;
            ViewBag.ExpenseGroups = _ComboBoxExtensions.GetExpenseGroups(CurrentCompanyId, true);
        }
        #endregion


    }
}