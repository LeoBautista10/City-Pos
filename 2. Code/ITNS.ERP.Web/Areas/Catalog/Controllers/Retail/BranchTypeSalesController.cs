using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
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
    public class BranchTypeSalesController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.Warehouse> _BranchRepository;
        private readonly IEntityBaseRepository<Model.BranchTypeSales> _BranchTypeSalesRepository;
        private readonly IEntityBaseRepository<Model.RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IComboBox _IComboBox;
        #endregion
        #region Constructor
        public BranchTypeSalesController(
              IEntityBaseRepository<Model.Warehouse> BranchRepository,
              IEntityBaseRepository<Model.BranchTypeSales> BranchTypeSalesRepository,
              IEntityBaseRepository<Model.RetailTypeSale> RetailTypeSaleRepository,
               IComboBox ComboBoxExtensions,
               IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _BranchRepository = BranchRepository;
            _BranchTypeSalesRepository = BranchTypeSalesRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _IComboBox = ComboBoxExtensions;
        }
        #endregion
        // GET: Catalog/BranchTypeSales
        public ActionResult Index()
        {
            ViewBag.Title = string.Format("{0} {1}", Resource.BranchOffice, Resource.TypeSale);
            //ViewBag.ActionMenuUrl = "/Catalog/BranchTypeSales/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            GetViewBags();
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(List<BranchTypeSalesVM> vm)
        {
            ViewBag.Succes = false;
            if(vm.Count==0)
                return RedirectToAction("Index");

           
                var Whs = vm.Where(a => a.BranchOfficeId != null)
                  .Select(a => a.BranchOfficeId)
                  .ToList();

                var BranchsData = _BranchTypeSalesRepository.FindBy(a => Whs.Contains(a.Whs_BranchId_FK)).ToList();
                _BranchTypeSalesRepository.RemoveRange(BranchsData);

         var TypeSaleHideInPos=   _RetailTypeSaleRepository.FindBy(a => a.Active && a.ShowPOS == false)
                                     .Select(a=>a.Id)
                                     .ToList();

                List<Model.BranchTypeSales> NewBranchTypeSales = new List<Model.BranchTypeSales>();

                foreach (var item in vm.AsParallel())
                {
                    var TypeSalesToAdd = item.BranchTypeSalesItems.Where(a => a.IsSelected)
                          .Select(b => new Model.BranchTypeSales()
                          {
                              Whs_BranchId_FK = item.BranchOfficeId.Value,
                              Cat_Retail_TypeSaleId_FK = b.RetailTypeSaleId.Value,
                              Created_Date = DateTime.Now,
                              Created_User = CurrentUserId,
                          });
                if(NewBranchTypeSales.Any())
                    NewBranchTypeSales.AddRange(TypeSalesToAdd);
                else
                    NewBranchTypeSales=TypeSalesToAdd.ToList();


               var TypeSaleDefaults= TypeSaleHideInPos.Select(a=> new Model.BranchTypeSales()
                {
                    Whs_BranchId_FK = item.BranchOfficeId.Value,
                    Cat_Retail_TypeSaleId_FK = a,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                });
                NewBranchTypeSales.AddRange(TypeSaleDefaults);
            }

                if (NewBranchTypeSales.Count > 0)
                    _BranchTypeSalesRepository.AddRange(NewBranchTypeSales);

                _unitOfWork.Commit();
                ViewBag.Succes = true;
                vm = new List<BranchTypeSalesVM>();

            ViewBag.Title = string.Format("{0} {1}", Resource.BranchOffice, Resource.TypeSale);
            //ViewBag.ActionMenuUrl = "/Catalog/BranchTypeSales/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            GetViewBags();
            return View( "Index",vm);

        }


        public ActionResult Create()
        {
            var BranchTypeSales = _BranchRepository.FindBy(a => a.Active && a.Cat_CompanyId_FK == CurrentCompanyId)
                             .AsNoTracking()
                              .ToList()
                             .Select(a => new BranchTypeSalesVM(a)).ToList();

            IDictionary<int, string> TypeSales = new Dictionary<int, string>();

         var _TypeSalesData=   _RetailTypeSaleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)
                                     .AsNoTracking()
                                     .Select(a=> new {a.Id,a.Name })
                                     .ToList();

            TypeSales = _TypeSalesData.ToDictionary(keySelector: a => a.Id, elementSelector: a => a.Name);

            ViewBag.TypeSales = TypeSales;
            ViewBag.Title = string.Format("{0} {1}", Resource.BranchOffice,Resource.TypeSale);
            return View(BranchTypeSales);
        }

        #region Ajax
        public ActionResult GetWarehouses(int? TypeWarehouse,
         int? Zone, int? Division,
         int? State, int? City,
         int? Plaza, int? BranchClassification,
         int? BranchType
     
         )
        {
            try
            {
                List<BranchTypeSalesVM> Warehouses = new List<BranchTypeSalesVM>();
                Warehouses = _BranchRepository.GetWarehouses(CurrentCompanyId, TypeWarehouse, Zone,
                                                      Division, State, City, Plaza, BranchClassification, BranchType, false, true
                                                      ).ToList()
                                                      .Select(a => new BranchTypeSalesVM()
                                                      {
                                                          BranchOfficeId = a.Id,
                                                          BranchOffice = a.Name,
                                                          BranchTypeSalesItems = a.BranchTypeSales.Select(b=>new BranchTypeSalesItemsVM() 
                                                                                                        { IsSelected=true, 
                                                                                                          RetailTypeSaleId=b.Cat_Retail_TypeSaleId_FK
                                                                                                        }).ToList()
                                                      }).ToList();



                IDictionary<int, string> TypeSales = new Dictionary<int, string>();

                var _TypeSalesData = _RetailTypeSaleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && 
                                                                           a.Active && a.ShowPOS)
                                            .AsNoTracking()
                                            .Select(a => new { a.Id, a.Name })
                                            .ToList();

                TypeSales = _TypeSalesData.ToDictionary(keySelector: a => a.Id, elementSelector: a => a.Name);

                ViewBag.TypeSales = TypeSales;


                return PartialView("pvBranchTypeSalesTBody", Warehouses);

            }
            catch
            {
                return Json(0);
            }
        }


        #endregion
        #region Private
        private void GetViewBags()
        {
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);

            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);


            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.Country = _IComboBox.GetCountry(true);



            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);

            var _TypeSalesData = _RetailTypeSaleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                     a.Active &&
                                                                     a.ShowPOS)
                                  .AsNoTracking()
                                  .Select(a => new { a.Id, a.Name })
                                  .ToList();
            IDictionary<int, string> TypeSales = new Dictionary<int, string>();
            TypeSales = _TypeSalesData.ToDictionary(keySelector: a => a.Id, elementSelector: a => a.Name);

            ViewBag.TypeSales = TypeSales;

        }
        #endregion

    }
}