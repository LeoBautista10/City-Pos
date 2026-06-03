using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.Retail;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class RetailTypeSaleController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IEntityBaseRepository<RetailTypeSalePaymentMethods> _RetailTypeSalePaymentMethodsRepository;
        private readonly IEntityBaseRepository<RetailTypeSaleSpecificItems> _RetailTypeSaleSpecificItemsRepository;
        private readonly IEntityBaseRepository<RetailTypeSaleTypeItems> _RetailTypeSaleTypeItemsRepository;
        private readonly IEntityBaseRepository<RetailTypeSaleFiles> _RetailTypeSaleFilesRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<RetailPaymentMethod> _RetailPaymentMethodRepository;
        private readonly IEntityBaseRepository<RetailTypeSaleGroupOne> _RetailTypeSaleGroupOneRepository;
        private readonly IEntityBaseRepository<RetailTypeSaleSubGroup> _RetailTypeSaleSubGroupRepository;
        private readonly IEntityBaseRepository<RetailTypeSaleSubGroupTwo> _RetailTypeSaleSubGroupTwoRepository;
        private readonly IEntityBaseRepository<RetailTypeSaleSubGroupTwoDown> _RetailTypeSaleSubGroupTwoDownRepository;

        private readonly IEntityBaseRepository<RetailTypeSaleGroupOneDown> _RetailTypeSaleGroupOneDownRepository;
        private readonly IEntityBaseRepository<RetailTypeSaleSubGroupDown> _RetailTypeSaleSubGroupDownRepository;

        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public RetailTypeSaleController(
              IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository
            , IEntityBaseRepository<RetailTypeSalePaymentMethods> RetailTypeSalePaymentMethodsRepository
            , IEntityBaseRepository<RetailTypeSaleSpecificItems> RetailTypeSaleSpecificItemsRepository
            , IEntityBaseRepository<RetailTypeSaleTypeItems> RetailTypeSaleTypeItemsRepository
            , IEntityBaseRepository<RetailTypeSaleFiles> RetailTypeSaleFilesRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<RetailPaymentMethod> RetailPaymentMethodRepository
            , IEntityBaseRepository<RetailTypeSaleGroupOne> RetailTypeSaleGroupOneRepository
            , IEntityBaseRepository<RetailTypeSaleSubGroup> RetailTypeSaleSubGroupRepository
            , IEntityBaseRepository<RetailTypeSaleSubGroupTwo> RetailTypeSaleSubGroupTwoRepository
            , IEntityBaseRepository<RetailTypeSaleSubGroupTwoDown> RetailTypeSaleSubGroupTwoDownRepository

            , IEntityBaseRepository<RetailTypeSaleGroupOneDown> RetailTypeSaleGroupOneDownRepository
            , IEntityBaseRepository<RetailTypeSaleSubGroupDown> RetailTypeSaleSubGroupDownRepository

            , IComboBox IComboBox
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _RetailTypeSalePaymentMethodsRepository = RetailTypeSalePaymentMethodsRepository;
            _RetailTypeSaleSpecificItemsRepository = RetailTypeSaleSpecificItemsRepository;
            _RetailTypeSaleFilesRepository = RetailTypeSaleFilesRepository;
            _ArticleRepository = ArticleRepository;
            _IComboBox = IComboBox;
            _RetailTypeSaleTypeItemsRepository = RetailTypeSaleTypeItemsRepository;
            _RetailPaymentMethodRepository = RetailPaymentMethodRepository;
            _RetailTypeSaleGroupOneRepository = RetailTypeSaleGroupOneRepository;
            _RetailTypeSaleSubGroupRepository = RetailTypeSaleSubGroupRepository;
            _RetailTypeSaleSubGroupTwoRepository = RetailTypeSaleSubGroupTwoRepository;
            _RetailTypeSaleSubGroupTwoDownRepository = RetailTypeSaleSubGroupTwoDownRepository;



            _RetailTypeSaleGroupOneDownRepository = RetailTypeSaleGroupOneDownRepository;
            _RetailTypeSaleSubGroupDownRepository = RetailTypeSaleSubGroupDownRepository;
        }
        #endregion

        // GET: Catalog/RetailTypeSale
        #region Actions
        [OutputCache(Duration = 600, VaryByParam = "*", Location = OutputCacheLocation.Server)]

        public ActionResult Index()
        {
            ICollection<RetailTypeSaleVM> lst_ExpeneType = new List<RetailTypeSaleVM>();

            lst_ExpeneType = _RetailTypeSaleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .AsNoTracking()
                                  .ToList()
                                  .Select(a => new RetailTypeSaleVM(a)).ToList();
                              

                                  //.ForEach(_RetailTypeSale => lst_ExpeneType.Add(new RetailTypeSaleVM(_RetailTypeSale)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.TypeSale);

            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.ActionMenuUrl = "/Catalog/RetailTypeSale/Index";
            return View("Index", lst_ExpeneType);
        }


        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.TypeSale);
            ViewBag.Action = "Create";
           
            GetViewbags();
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RetailTypeSaleVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_RetailTypeSaleRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    RetailTypeSale NewRetailTypeSale = new RetailTypeSale();
                    NewRetailTypeSale.UpdateRetailTypeSale(vm, CurrentUserId, CurrentCompanyId, true);
                    _RetailTypeSaleRepository.Add(NewRetailTypeSale);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch(Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.TypeSale);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuOperation = "Write";
            GetViewbags();
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            RetailTypeSaleVM vm = new RetailTypeSaleVM();
            try
            {
                var DataRetailTypeSale = _RetailTypeSaleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId)
                                                                  .AsNoTracking()
                                                                  .FirstOrDefault();

                if (DataRetailTypeSale == null)
                    return RedirectToAction("Index");
                vm = new RetailTypeSaleVM(DataRetailTypeSale);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.TypeSale);
            ViewBag.Action = "Edit";
            GetViewbags();
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RetailTypeSaleVM vm)
        {
            
            try
            {
                var DataRetailTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataRetailTypeSale == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_RetailTypeSaleRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {

                    _RetailTypeSaleTypeItemsRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    _RetailTypeSalePaymentMethodsRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    _RetailTypeSaleSpecificItemsRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    _RetailTypeSaleFilesRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    _RetailTypeSaleGroupOneRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    _RetailTypeSaleSubGroupRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    _RetailTypeSaleSubGroupTwoRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    _RetailTypeSaleGroupOneDownRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    _RetailTypeSaleSubGroupDownRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    _RetailTypeSaleSubGroupTwoDownRepository.DeleteWhere(a => a.RetailTypeSaleId_FK == DataRetailTypeSale.Id);
                    
                    DataRetailTypeSale.UpdateRetailTypeSale(vm, CurrentUserId, CurrentCompanyId, false);
                    _RetailTypeSaleRepository.Edit(DataRetailTypeSale);

                    _unitOfWork.Commit();

                  
                    //Elimina la página con el ID específico de la caché de salida
                    Response.RemoveOutputCacheItem(Url.Action("POS", "GetDataTypeSale", new { RetailTypeSaleId = vm.Id, Area= "Sales" }));


                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.TypeSale);
            ViewBag.Action = "Edit";
            GetViewbags();
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
        #endregion

        #region Private
        private void GetViewbags()
        {
            
            ViewBag.ActionMenuUrl = "/Catalog/RetailTypeSale/Index";

            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.RetailPaymentMethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true);
            ViewBag.TypeItems = CmbTypeItems;
            ViewBag.FinancialCompanies = CmbFinancialCompanies;
            ViewBag.RetailTypeFiles = _IComboBox.GetRetailTypeFiles(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.ExternalConnection = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
            ViewBag.Items = _IComboBox.GetArticle(CurrentCompanyId, true);

        }


        private IEnumerable<SelectListItem> CmbTypeItems// from Enum TypeItems
        {
            get
            {
                yield return new SelectListItem { Text = Resource.All, Value =((int)TypeItems.AllProducts).ToString()};
                yield return new SelectListItem { Text =string.Format("{0} ({1})",Resource.Product, Resource.Lot), Value = ((int)TypeItems.ProductLot).ToString()};
                yield return new SelectListItem { Text = string.Format("{0} ({1})", Resource.Product, Resource.Serie), Value = ((int)TypeItems.ProductSerial).ToString() };
                yield return new SelectListItem { Text = Resource.Service, Value = ((int)TypeItems.Services).ToString() };
            }
        }

        private IEnumerable<SelectListItem> CmbFinancialCompanies// from Enum FinancialCompanies
        {
            get
            {
                yield return new SelectListItem { Text = FinancialCompanies.PayJoy.GetDisplayName(), Value = ((int)FinancialCompanies.PayJoy).ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.CreditoTotal.GetDisplayName(), Value = ((int)FinancialCompanies.CreditoTotal).ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.AmigoPaguito.GetDisplayName(), Value = ((int)FinancialCompanies.AmigoPaguito).ToString()};
                yield return new SelectListItem { Text = FinancialCompanies.LessPago.GetDisplayName(), Value = ((int)FinancialCompanies.LessPago).ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.Otros.GetDisplayName(), Value = ((int)FinancialCompanies.Otros).ToString() };
            }
        }


        #endregion

        #region Ajax

        public ActionResult GetItemsByType(List<TypeItems> types)
        {
            List<int> TypeProductIds = new List<int>();
            bool? Serial = null;

            foreach(var type in types)
            {
                switch (type)
                {
                    case TypeItems.AllProducts:
                        TypeProductIds.Add(2);
                        TypeProductIds.Add(4);
                        break;
                    case TypeItems.ProductLot:
                        TypeProductIds.Add(2);
                        Serial = false;
                        break;
                    case TypeItems.ProductSerial:
                        TypeProductIds.Add(2);
                        Serial = true;
                        break;
                    case TypeItems.Services:
                        TypeProductIds.Add(4);
                        Serial = false;
                        break;
                }
            }
          
            return Json(_IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProductIds.Distinct(), true, Serial));
        }


        public ActionResult GetSubGroups(int GroupId)
        {
            return Json(_IComboBox.GetSubGroup(GroupId, true));
        }

        public ActionResult GetThirdGroupBySubGroup(List<int> SubGroupId)
        {
            return Json(_IComboBox.GetThirdGroup(CurrentCompanyId,SubGroupId, true));
        }


        #endregion
    }
}