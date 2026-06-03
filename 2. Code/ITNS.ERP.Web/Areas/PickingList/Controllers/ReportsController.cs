using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.PickingList;
using ITNS.ERP.Web.ViewModels.Catalog;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.PickingList.Controllers
{
    public class ReportsController : BaseController
    {
        #region Propierties
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<PickingListItem> _PickingListItemRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IComboBox _IComboBox;
        #endregion
        public ReportsController(
                  IEntityBaseRepository<Model.PickingList> PickingListRepository
            , IEntityBaseRepository<PickingListItem> PickingListItemRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _PickingListRepository = PickingListRepository;
            _PickingListItemRepository = PickingListItemRepository;
            _IComboBox = IComboBox;
            _ArticleRepository = ArticleRepository;
        }

        #region Actions
        // GET: PickingList/Reports
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult PickingListByArticle()
        {
            List<PickingListVM> lst_pickingList = new List<PickingListVM>();


            try
            {
                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now;

                ViewBag.DateStart = DateStart;
                ViewBag.DateEnd = DateEnd;


                var Picking = _PickingListRepository.FindBy(w =>
                     w.Created_Date >= DateStart
                   && w.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                   && w.Sale.Cat_CompanyId_FK == CurrentCompanyId
                   && w.SA_StatusId_FK == 100
                   );

                foreach (var item in Picking)
                    lst_pickingList.Add(new PickingListVM(item, false, false));


                bool UserWarehouse = false, UserSales = false;

                if (User.IsInRole("Almacen") || User.IsInRole("Admin"))
                    UserWarehouse = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("PickingList"))
                    UserSales = true;


                ViewBag.UserWarehouse = UserWarehouse;
                ViewBag.UserSales = UserSales;



            }
            catch (Exception)
            {


            }

            ViewBag.StatusSelect = JsonConvert.SerializeObject(new List<int>() { 100 });
            ViewBag.Status = CmbStatus;
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Cunrrencys = _IComboBox.GetCurrency(true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            List<int> TypeItems = new List<int>() { 2, 3, 7 };
            ViewBag.Articles = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeItems, true);

            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);


            return View(lst_pickingList);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PickingListByArticle(DateTime DateStart, DateTime DateEnd, 
            int? cmbCustomer, 
            List<int> cmbStatus, 
            int? cmbItem, 
            int? TypeSaleId,
            int? GroupId,
            int? SubGroupId,
            int? BrandId,
            int? ClassId,
            int? Cl1,
            int? Cl2,
            int? Cl3,
            int? Cl4,
            int? Cl5

            )
        {
            List<PickingListVM> lst_pickingList = new List<PickingListVM>();


            try
            {
                if (cmbStatus == null)
                    cmbStatus = new List<int>();

                ViewBag.DateStart = DateStart;
                ViewBag.DateEnd = DateEnd;


                var Picking = _PickingListRepository.FindBy(w =>
                     w.Created_Date >= DateStart
                   && w.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                   && w.Sale.Cat_CompanyId_FK == CurrentCompanyId
                   && (cmbItem == null || w.PickingListItem.Any(a => a.SaleItem.Cat_ArticleId_FK == cmbItem))
                   && (cmbCustomer == null || w.Sale.Cat_CustomerId_FK == cmbCustomer)
                   && (cmbStatus.Count == 0 || cmbStatus.Contains(w.SA_StatusId_FK))
                   && (TypeSaleId == null || w.PickingListItem.Any(a => a.SaleItem.Article.Cat_TypeId_FK == TypeSaleId))
                   && (GroupId == null || w.PickingListItem.Any(a => a.SaleItem.Article.SubGroup.Cat_GroupId_FK == GroupId))
                   && (SubGroupId == null || w.PickingListItem.Any(a => a.SaleItem.Article.Cat_SubgroupId_FK == SubGroupId))
                   && (BrandId == null || w.PickingListItem.Any(a => a.SaleItem.Article.Cat_BrandId_FK == BrandId))
                   && (ClassId == null || w.PickingListItem.Any(a => a.SaleItem.Article.Cat_ClassId_FK == ClassId))
                   && (Cl1 == null || w.PickingListItem.Any(a => a.SaleItem.Article.Cat_Classification_1Id_FK==Cl1))
                   && (Cl2 == null || w.PickingListItem.Any(a => a.SaleItem.Article.Cat_Classification_2Id_FK == Cl1))
                   && (Cl3 == null || w.PickingListItem.Any(a => a.SaleItem.Article.Cat_Classification_3Id_FK == Cl1))
                   && (Cl4 == null || w.PickingListItem.Any(a => a.SaleItem.Article.Cat_Classification_4Id_FK == Cl1))
                   && (Cl5 == null || w.PickingListItem.Any(a => a.SaleItem.Article.Cat_Classification_5Id_FK == Cl1))


                   );

                foreach (var item in Picking)
                    lst_pickingList.Add(new PickingListVM(item, false, false));




                bool UserWarehouse = false, UserSales = false;

                if (User.IsInRole("Almacen") || User.IsInRole("Admin"))
                    UserWarehouse = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("PickingList"))
                    UserSales = true;


                ViewBag.UserWarehouse = UserWarehouse;
                ViewBag.UserSales = UserSales;


            }
            catch (Exception)
            {


            }
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Cunrrencys = _IComboBox.GetCurrency(true);
            ViewBag.Status = CmbStatus;
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.StatusSelect = (cmbStatus == null ? "" : JsonConvert.SerializeObject(cmbStatus));
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            List<int> TypeItems = new List<int>() { 2, 3, 7 };
            ViewBag.Articles = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeItems, true);

            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

            return View(lst_pickingList);
        }
        #endregion

        private IEnumerable<SelectListItem> CmbStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = 100.ToString() };
                yield return new SelectListItem { Text = Resource.Assortment, Value = 110.ToString() };
                yield return new SelectListItem { Text = Resource.Rejected, Value = 120.ToString() };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = 130.ToString() };
                //yield return new SelectListItem { Text = Resource.Invoiced , Value = 140.ToString() };

            }
        }

    }
}