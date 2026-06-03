using ITNS.ERP.Controllers;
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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class RetailDownPRangeFinancialController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Model.Retail_DownPRangeFinancial> _Retail_DownPRangeFinancialRepository;
        private readonly IEntityBaseRepository<Retail_DownPRangeFinancialWhs> _Retail_DownPRangeFinancialWhs;
        private readonly IEntityBaseRepository<Model.Retail_DownPRangeFinancialModels> _Retail_DownPRangeFinancialModelsRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<Model.Classification_2> _ModelRepository;

        #endregion

        #region Costructor
        public RetailDownPRangeFinancialController(
            IEntityBaseRepository<Model.Company> CompanyRepository,
            IEntityBaseRepository<Model.Retail_DownPRangeFinancial> Retail_DownPRangeFinancialRepository,
            IEntityBaseRepository<Retail_DownPRangeFinancialWhs> Retail_DownPRangeFinancialWhs,
            IEntityBaseRepository<Model.Retail_DownPRangeFinancialModels> Retail_DownPRangeFinancialModelsRepository,
            IEntityBaseRepository<Warehouse> WarehouseRepository,
            IEntityBaseRepository<Model.Classification_2> ModelRepository,
             IComboBox ComboBoxExtensions,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CompanyRepository = CompanyRepository;
            _Retail_DownPRangeFinancialRepository = Retail_DownPRangeFinancialRepository;
            _Retail_DownPRangeFinancialWhs = Retail_DownPRangeFinancialWhs;
            _IComboBox = ComboBoxExtensions;
            _WarehouseRepository = WarehouseRepository;
            _ModelRepository = ModelRepository;
            _Retail_DownPRangeFinancialModelsRepository = Retail_DownPRangeFinancialModelsRepository;
        }
        #endregion
        // GET: Catalog/RetailDownPRangeFinancial
        #region Actions
        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPRangeFinancial/Index";
            ViewBag.ActionMenuOperation = "Detail";


            var DownPaymentRanges_Data = _Retail_DownPRangeFinancialRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                .AsNoTracking()
                .ToList()
                .Select(a => new Retail_DownPRangeFinancialVM(a,true));
              
        

            return View(DownPaymentRanges_Data);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPRangeFinancial/Index";
            ViewBag.ActionMenuOperation = "Write";

            Retail_DownPRangeFinancialVM vm = new Retail_DownPRangeFinancialVM();

            var Warehouses = _WarehouseRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)
                                                .AsNoTracking()
                                                .ToList()
                                                .Select(a => new Retail_DownPRangeFinancialWHSVM(a)).ToList();

            vm.Warehouses = Warehouses;
            vm.Models = _ModelRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)
                .AsNoTracking().ToList().Select(a => new SelectListItem()
                {
                    Value = a.Id.ToString(),
                    Text = a.Name

                }).ToList();
                                

            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Add, Resource.DownPaymentPercentage);
            ViewBag.Action = "Create";
            GetViewBags();
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(Retail_DownPRangeFinancialVM vm)
        {

            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPRangeFinancial/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {

                //var exist = _Retail_DownPRangeFinancialRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Financial == vm.Financial && a.Retail_DownPaymentRangesId_FK == vm.Retail_DownPaymentRangesId).Any();

                //if (exist)
                //    ModelState.AddModelError("", "la combinacion entre financiera y montos de enganche ya existe!");

                if (!ModelState.IsValid)
                    goto _return;


                Retail_DownPRangeFinancial NewRetail_downP = new Retail_DownPRangeFinancial();
                NewRetail_downP.UpdateRetail_DownPRangeFinancial(vm, CurrentCompanyId, CurrentCompanyId, true);
                _Retail_DownPRangeFinancialRepository.Add(NewRetail_downP);
                _unitOfWork.Commit();

                if (vm.Warehouses != null)
                {
                    var NewWarehouses = vm.Warehouses.Where(a => a.Enable == true && a.WarehouseId != null)
                                                   .Select(a => a.WarehouseId.Value);

                    var _DownPRangeFinancialWhs = CatalogEntities.AddReatil_DownPRangeFWHS(NewWarehouses, NewRetail_downP.Id, CurrentCompanyId, CurrentUserId);


                    if (_DownPRangeFinancialWhs.Count > 0)
                    {
                        _Retail_DownPRangeFinancialWhs.AddRange(_DownPRangeFinancialWhs);
                        _unitOfWork.Commit();
                    }

                }

                if (vm.Models != null && vm.Models.Any())
                {
                    var NewModels = vm.Models?.Where(a => a.Selected)
                                             .Select(a => new Retail_DownPRangeFinancialModels()
                                             {
                                                 Cat_ModelId_FK = Convert.ToInt32(a.Value),
                                                 Cat_Retail_DownPRangeFinancialId_FK = NewRetail_downP.Id,
                                                 Created_Date = DateTime.Now,
                                                 Created_User = CurrentUserId
                                             });

                    if (NewModels != null && NewModels.Any())
                    {
                        _Retail_DownPRangeFinancialModelsRepository.AddRange(NewModels);
                        _unitOfWork.Commit();
                    }


                }


                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }




        _return:
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Add, Resource.Machine);
            ViewBag.Action = "Create";
            GetViewBags();
            return View();

        }

        public ActionResult Edit(int Id)
        {
            var DataToEdit = _Retail_DownPRangeFinancialRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (DataToEdit == null)
                return RedirectToAction("Index");

            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPRangeFinancial/Index";
            ViewBag.ActionMenuOperation = "Edit";


            var vm = new Retail_DownPRangeFinancialVM(DataToEdit,false);
            List<int> CurrentWarehouse = new List<int>();
            if (vm.Warehouses !=null)
                CurrentWarehouse = vm.Warehouses.Where(a => a.WarehouseId != null)
                                                     ?.Select(a => a.WarehouseId.Value)
                                                     .ToList();

            _WarehouseRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && !CurrentWarehouse.Contains(a.Id))
                           .ToList()
                           .ForEach(warehouse => vm.Warehouses.Add(new Retail_DownPRangeFinancialWHSVM(warehouse)));

            List<int> CurrentModels = new List<int>();
            if (vm.Models != null && vm.Models.Any())
                CurrentModels = vm.Models.Select(a => Convert.ToInt32(a.Value)).ToList();
            else
                vm.Models = new List<SelectListItem>();

            var NewModels = _ModelRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active &&
            
            (CurrentModels.Count==0 || !CurrentModels.Contains(a.Id)))
                                              .AsNoTracking()
                                              .ToList()
                                              .Select(a => new SelectListItem()
                                              {
                                                  Value = a.Id.ToString(),
                                                  Text = a.Name

                                              }).ToList();

            vm.Models.AddRange(NewModels);

            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Edit, Resource.DownPaymentPercentage);
            ViewBag.Action = "Edit";
            GetViewBags();
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Retail_DownPRangeFinancialVM vm)
        {

            if (!ModelState.IsValid)
                goto _Return;

            var DataToEdit = _Retail_DownPRangeFinancialRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (DataToEdit == null)
                return RedirectToAction("Index");

            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPRangeFinancial/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
               var Whs_ToDelete= DataToEdit.Retail_DownPRangeFinancialWhs.ToList();
                if (Whs_ToDelete.Any())
                    _Retail_DownPRangeFinancialWhs.RemoveRange(Whs_ToDelete);

                var modelsToDelete = DataToEdit.Retail_DownPRangeFinancialModels.ToList();
                if (modelsToDelete.Any())
                    _Retail_DownPRangeFinancialModelsRepository.RemoveRange(modelsToDelete);
                
                //_Retail_DownPRangeFinancialWhs.DeleteWhere(a => a.Cat_Retail_DownPRangeFinancialId_FK == vm.Id);
                DataToEdit.UpdateRetail_DownPRangeFinancial(vm, CurrentUserId, CurrentCompanyId, false);
                _Retail_DownPRangeFinancialRepository.Edit(DataToEdit);
               

                if (vm.Warehouses != null)
                {
                    var NewWarehouses = vm.Warehouses.Where(a => a.Enable == true && a.WarehouseId != null)
                                                     .Select(a => a.WarehouseId.Value);

                    var _DownPRangeFinancialWhs = CatalogEntities.AddReatil_DownPRangeFWHS(NewWarehouses, DataToEdit.Id, CurrentCompanyId, CurrentUserId);


                    if (_DownPRangeFinancialWhs.Count > 0)
                        _Retail_DownPRangeFinancialWhs.AddRange(_DownPRangeFinancialWhs);
                   

                }
                if (vm.Models != null)
                {
                    var NewModels = vm.Models?.Where(a => a.Selected)
                                             .Select(a => new Retail_DownPRangeFinancialModels() { 
                                             Cat_ModelId_FK=Convert.ToInt32( a.Value),
                                             Cat_Retail_DownPRangeFinancialId_FK=DataToEdit.Id,
                                             Created_Date=DateTime.Now,
                                             Created_User=CurrentUserId
                                             });

                    if(NewModels!=null && NewModels.Any())
                        _Retail_DownPRangeFinancialModelsRepository.AddRange(NewModels);
                       
                    

                }

                _unitOfWork.Commit();

                return RedirectToAction("Index");

            }
            catch(Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _Return:
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Edit, Resource.DownPaymentPercentage);
            ViewBag.Action = "Edit";
            GetViewBags();
            return View("Create", vm);
        }




        #endregion

        #region Ajax


        #endregion

        #region Private

        private void GetViewBags()
        {
            ViewBag.Financial = CbmFinancial;
            ViewBag.RetailDownPaymentRanges = _IComboBox.GetRetail_DownPaymentRanges(CurrentCompanyId, true);

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
        }
        private IEnumerable<SelectListItem> CbmFinancial
        {
            get
            {

                yield return new SelectListItem { Text = FinancialCompanies.PayJoy.GetDisplayName(), Value = ((int)FinancialCompanies.PayJoy).ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.CreditoTotal.GetDisplayName(), Value = ((int)FinancialCompanies.CreditoTotal).ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.AmigoPaguito.GetDisplayName(), Value = ((int)FinancialCompanies.AmigoPaguito).ToString()};
                yield return new SelectListItem { Text = FinancialCompanies.Otros.GetDisplayName(), Value = ((int)FinancialCompanies.Otros).ToString() };            }
        }

        #endregion

    }
}