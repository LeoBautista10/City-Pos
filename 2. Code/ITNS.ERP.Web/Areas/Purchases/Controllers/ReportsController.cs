using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using ITNS.ERP.Web.ViewModels.Purchases.Reports;
using ITNS.ERP.Web.ViewModels.Sales;
using Microsoft.Ajax.Utilities;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace ITNS.ERP.Web.Areas.Purchases.Controllers
{
    public class ReportsController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Reception> _ReceptionRepository;
        private readonly IEntityBaseRepository<ReceptionItem> _ReceptionItemRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<Complement> _ComplementRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<PurchaseOrderItem> _PurchaseOrderItemRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<PlanningMaterial> _PlanningMaterialRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItem;
        protected readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        #endregion

        #region Constructor 
        public ReportsController(
            IEntityBaseRepository<Reception> ReceptionRepository
            , IEntityBaseRepository<ReceptionItem> ReceptionItemRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<PurchaseOrderItem> PurchaseOrderItemRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<Complement> ComplementRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<PlanningMaterial> PlanningMaterialRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<SaleItem> SaleItem
            , IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _ReceptionRepository = ReceptionRepository;
            _ReceptionItemRepository = ReceptionItemRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _CompanyRepository = CompanyRepository;
            _ComplementRepository = ComplementRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _PurchaseOrderItemRepository = PurchaseOrderItemRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _IComboBox = IComboBox;
            _ArticleRepository = ArticleRepository;
            _PlanningMaterialRepository = PlanningMaterialRepository;
            _SaleRepository = SaleRepository;
            _SaleItem = SaleItem;
            _UnitOfMeasureConversionRepository = UnitOfMeasureConversionRepository;
        }
        #endregion
        // GET: Purchases/Reports   
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult MonitoringReportPOEXByItem()
        {
            List<MonitoringReportPOEXVM> Lst_Data = new List<MonitoringReportPOEXVM>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            try
            {
                var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, 24,null);


                foreach (PurchaseOrder item in data)
                    Lst_Data.Add(new MonitoringReportPOEXVM(item,
                        _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK), null)
                       );



                ViewBag.PurchaseOrders = GetPO(data);
            }
            catch
            {
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3, 5 }, true);

            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                3,//Miceleanos
                5//Inderectos
            };

            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);

            return View( Lst_Data);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MonitoringReportPOEXByItem(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Provider, int? Currency, int? Article, int? PurchaseOrder)
        {
            List<MonitoringReportPOEXVM> Lst_Data = new List<MonitoringReportPOEXVM>();
            
            try
            {
                var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, null, 24,null)
                                                    .Where(a =>
                                                                (Warehouse == null || a.WHS_WarehouseId_FK == Warehouse) &&
                                                                a.PO_External &&
                                                                // a.Received !=null &&  

                                                                (Article == null || a.PurchaseOrderItem.Any(b => b.Cat_ArticleId_FK == Article)) &&
                                                                (PurchaseOrder == null || a.Id == PurchaseOrder)
                                                                ).OrderBy(a => a.Folio);

                foreach (PurchaseOrder item in data)  
                        Lst_Data.Add(new MonitoringReportPOEXVM(item,
                        _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK),
                        Article)
                       );
                    
                    
                



                ViewBag.PurchaseOrders = GetPO(data);
            }
            catch
            {
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3, 5 }, true);
            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                2,//PT
                
            };

            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
            ViewBag.GroupArticle = _IComboBox.GetGroup(CurrentCompanyId, true);

            return View(Lst_Data);
        }


        //public ActionResult MonitoringReportPOEX() 
        //{
        //    List<MonitoringReportPOEXVM> Lst_Data = new List<MonitoringReportPOEXVM>();
        //    DateTime DateStart = DateTime.Now.AddMonths(-1);
        //    DateTime DateEnd = DateTime.Now;
        //    try
        //    {
        //        var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, 24);
                                               

        //        foreach (PurchaseOrder item in data) 
        //            Lst_Data.Add(new MonitoringReportPOEXVM(item,
        //                _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK))
        //                );
                
                

        //        ViewBag.PurchaseOrders = GetPO(data);
        //    }
        //    catch
        //    {
        //    }

        //    ViewBag.DateStart = DateStart;
        //    ViewBag.DateEnd = DateEnd;
        //    ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
        //    ViewBag.Currency = _IComboBox.GetCurrency(true);
        //    ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3,5 }, true);

        //    List<int> TypeProducts = new List<int>
        //    {
        //        1,//Materia Prima
        //        3,//Miceleanos
        //        5//Inderectos
        //    };

        //    ViewBag.Article = GetArticlesByGroupTypePurchase( TypeProducts);
            
        //    return View("MonitoringReportPOEX",Lst_Data);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult MonitoringReportPOEX(DateTime DateStart, DateTime DateEnd,int? Warehouse, int? Provider, int? Currency, int? Article,int? PurchaseOrder)
        //{
        //    List<MonitoringReportPOEXVM> Lst_Data = new List<MonitoringReportPOEXVM>();
         
        //    try
        //    {
        //        var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, null, 24)
        //                                            .Where(a => 
        //                                                        (Warehouse==null || a.WHS_WarehouseId_FK==Warehouse)&&
        //                                                        a.PO_External && 
        //                                                       // a.Received !=null &&  
                                                              
        //                                                        (Article == null || a.PurchaseOrderItem.Any(b => b.Cat_ArticleId_FK == Article)) &&
        //                                                        (PurchaseOrder==null || a.Id==PurchaseOrder)                                                                
        //                                                        ).OrderBy(a => a.Folio); 

        //        foreach (PurchaseOrder item in data)
        //            Lst_Data.Add(new MonitoringReportPOEXVM(item,
        //                _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK)
        //                ));
                
        //        ViewBag.PurchaseOrders = GetPO(data);
        //    }
        //    catch
        //    {
        //    }

        //    ViewBag.DateStart = DateStart;
        //    ViewBag.DateEnd = DateEnd;
        //    ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
        //    ViewBag.Currency = _IComboBox.GetCurrency(true);
        //    ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3, 5 }, true);
        //    List<int> TypeProducts = new List<int>
        //    {
        //        1,//Materia Prima
        //        2,//PT
                
        //    };

        //    ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
        //    ViewBag.GroupArticle = _IComboBox.GetGroup(CurrentCompanyId, true);

        //    return View("MonitoringReportPOEX", Lst_Data);
        //}

        public ActionResult MaterialRequirementPlan()
        {
            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now.AddMonths(1);
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            List<MaterialRequirementPlanVM> Result = new List<MaterialRequirementPlanVM>();
          
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            List<int> TypeProducts = new List<int>
            {
                1,2,5,7
            };

          
            ViewBag.InEnglish = InEnglish;
            ViewBag.TypeArticle =Cbx_TypeArticle;
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProducts,true);
            ViewBag.Warehouses = _IComboBox.GetWarehouse(CurrentCompanyId,true);
            ViewBag.GroupArticle = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Warehouses = null;
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);

            return View("MaterialRequirementPlan",Result);
        }

        //public ActionResult MaterialRequirementPlan(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int TypeArticle, int? GroupArticle, int? Type, int? Class)
        //{

        //    List<MaterialRequirementPlanVM> ListPlanning = new List<MaterialRequirementPlanVM>();
        //    List<MaterialRequirementPlanVM> ListSale = new List<MaterialRequirementPlanVM>();
        //    List<MaterialRequirementPlanVM> ListPurchase = new List<MaterialRequirementPlanVM>();
        //    List<MaterialRequirementPlanVM> ResultReport = new List<MaterialRequirementPlanVM>();

        //    try
        //    {
        //        int WeekStart = NoWeek(DateStart);
        //        int WeekEnd = NoWeek(DateEnd);
        //        //string YearWeek = string.Format("{0}-{1}", Date.Year, Week);

        //        var Articles = _ArticleRepository
        //             .FindBy(a => 
        //                   a.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeArticle)
        //                   && (Article==null || a.Id==Article)
        //                   && a.Cat_CompanyId_FK==CurrentCompanyId
        //                   && (Warehouse==null || a.WarehouseItem.Any(b=>b.WHS_WarehouseId_FK==Warehouse))
        //                   && (GroupArticle == null || a.SubGroup.Cat_GroupId_FK == GroupArticle)
        //                   && (Type==null || a.Cat_TypeId_FK==Type)
        //                   && (Class==null || a.Cat_ClassId_FK==Class)
        //                   );

        //        switch (TypeArticle)
        //        {
        //            case 1: //MP
        //                var Plannings = _PlanningMaterialRepository
        //                    .FindBy(a =>
        //                        a.PlanningHead.PlanningMachine.FirstOrDefault().PlanningWeek.Year >= DateStart.Year 
        //                        && a.PlanningHead.PlanningMachine.FirstOrDefault().PlanningWeek.Year <= DateEnd.Year
        //                        && a.PlanningHead.PlanningMachine.FirstOrDefault().PlanningWeek.Week >= WeekStart 
        //                        && a.PlanningHead.PlanningMachine.FirstOrDefault().PlanningWeek.Week < WeekEnd + 1 
        //                        && (Warehouse == null || a.PlanningHead.DocumentWarehouse.Any(b => b.WHS_WarehouseId_FK == Warehouse))
        //                        && (Article==null || a.Cat_ArticleId_FK==Article)
        //                        && (GroupArticle==null || a.Article.SubGroup.Cat_GroupId_FK==GroupArticle)
        //                        &&( Type==null || a.Article.Cat_TypeId_FK==Type)
        //                        && (Class == null || a.Article.Cat_ClassId_FK == Class)
        //                        && a.PlanningHead.Cat_CompanyId_FK==CurrentCompanyId
        //                );
        //                foreach (var item in Plannings)
        //                    ListPlanning.Add(new MaterialRequirementPlanVM(item));

        //                break;
        //            case 2://PT

        //                    var  Sales = _SaleItem
        //                          .FindBy(
        //                                  a => a.RequiredDate >= DateStart &&
        //                                  a.RequiredDate < DbFunctions.AddDays(DateEnd, 1) 
        //                                 && (a.Sale.SA_StatusId_FK == 2 || a.Sale.SA_StatusId_FK == 4) 
        //                                 && (Article == null || a.Cat_ArticleId_FK == Article) 
        //                                 && (GroupArticle==null || a.Article.SubGroup.Cat_GroupId_FK==GroupArticle) 
        //                                 && (Warehouse == null || a.Sale.WHS_WarehouseId_FK == Warehouse)
        //                                 && (Type == null || a.Article.Cat_TypeId_FK == Type)
        //                                 && (Class == null || a.Article.Cat_ClassId_FK == Class)
        //                                 && a.Sale.Cat_CompanyId_FK==CurrentCompanyId
        //                          );

        //                    foreach (SaleItem saleItem in Sales)
        //                        ListSale.Add(new MaterialRequirementPlanVM(saleItem));

        //                break;
        //        }




        //        var Purchases = _PurchaseOrderItemRepository
        //            .FindBy(a => a.PurchaseOrder.RequiredDate >= DateStart &&
        //            a.PurchaseOrder.RequiredDate < DbFunctions.AddDays(DateEnd, 1) &&
        //            a.PurchaseOrder.Sys_PurchaseStatusId_FK == 24 && 
        //            a.PurchaseOrder.Received != true &&
        //            (Article == null || a.Cat_ArticleId_FK == Article) &&
        //            (Warehouse == null || a.PurchaseOrder.WHS_WarehouseId_FK == Warehouse)
        //            && a.PurchaseOrder.Cat_CompanyId_FK==CurrentCompanyId
        //        );


        //        foreach (PurchaseOrderItem purchase in Purchases)
        //            ListPurchase.Add(new MaterialRequirementPlanVM(purchase));



        //        if (Articles != null) {
        //            foreach (var item in Articles)
        //            {

        //                //stockSafety

        //                MaterialRequirementPlanVM _SafetyStock = new MaterialRequirementPlanVM(item);



        //                //Ventas y Planeacion Aplica para PT
        //                var ArticleSale = ListSale.Where(a => a.ArticleId == item.Id);

        //                MaterialRequirementPlanVM materialVM = new MaterialRequirementPlanVM()
        //                {
        //                    ArticleId = item.Id,
        //                    Article = string.Format("{0} | {1} | {2}", item.Code, item.Name,item.UnitOfMeasure.Code), //item.Article,
        //                    Requested = ArticleSale.Sum(a => a.Requested),
        //                    QtyPlaning= ArticleSale.Sum(a=>a.QtyPlaning),
        //                    Scheduled=ArticleSale.Sum(a=>a.Scheduled),
        //                    SafetyStock= _SafetyStock.SafetyStock
        //                };



        //                //Compras
        //                var ArticlePurchase = ListPurchase.Where(a => a.ArticleId == item.Id);
        //                if (ArticlePurchase != null)
        //                    materialVM.QuantityPurchase = ArticlePurchase.Sum(a => a.QuantityPurchase);

        //                materialVM.Stock = item.WarehouseItem.Sum(a => a.Quantity);

        //                switch (TypeArticle)
        //                {
        //                    case 1: //MP

        //                        //Planeacion aplica MP
        //                        var ArticlePlanning = ListPlanning.Where(a => a.ArticleId == item.Id);
        //                        if (ArticlePlanning != null)
        //                            materialVM.Scheduled = ArticlePlanning.Sum(a => a.Scheduled);

        //                        materialVM.PurchaseSuggestion = (materialVM.Stock + materialVM.QuantityPurchase) - (materialVM.Scheduled+materialVM.SafetyStock);
        //                        break;
        //                    case 2://PT
        //                        materialVM.PurchaseSuggestion = (materialVM.Stock + materialVM.Planned + materialVM.Scheduled + materialVM.QuantityPurchase) -( materialVM.Requested+materialVM.SafetyStock);
        //                        break;
        //                }








        //                ResultReport.Add(materialVM);

        //            }
        //        }









        //    }
        //    catch(Exception e)
        //    {


        //    }



        //    ViewBag.DateStart = DateStart;
        //    ViewBag.DateEnd = DateEnd;
        //    List<int> TypeProducts = new List<int>
        //    {
        //        1,2
        //    };


        //    ViewBag.TypeArticle = Cbx_TypeArticle;
        //    ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProducts, true);
        //    ViewBag.Warehouses = _IComboBox.GetWarehouse(CurrentCompanyId, true);
        //    ViewBag.GroupArticle = _IComboBox.GetGroup(CurrentCompanyId, true);
        //    ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
        //    ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
        //    return View("MaterialRequirementPlan", ResultReport);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MaterialRequirementPlan(DateTime DateStart, DateTime DateEnd, List<int> Warehouse, int? Article, int TypeArticle, int? GroupArticle, int? Type, int? Class, int? brand)
        {

            List<MaterialRequirementPlanVM> ListPlanning = new List<MaterialRequirementPlanVM>();
            List<MaterialRequirementPlanVM> ListSale = new List<MaterialRequirementPlanVM>();
            List<MaterialRequirementPlanVM> ListPurchase = new List<MaterialRequirementPlanVM>();
            List<MaterialRequirementPlanVM> ResultReport = new List<MaterialRequirementPlanVM>();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;

            try
            {
                int WeekStart = NoWeek(DateStart);
                int WeekEnd = NoWeek(DateEnd);
                //string YearWeek = string.Format("{0}-{1}", Date.Year, Week);
                if (Warehouse == null)
                    Warehouse = new List<int>();


                var Articles = _ArticleRepository
                     .FindBy(a =>
                           a.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeArticle)
                           && (Article == null || a.Id == Article)
                           && a.Cat_CompanyId_FK == CurrentCompanyId
                           && (Warehouse.Count==0 || a.WarehouseItem.Any(b => Warehouse.Contains(b.WHS_WarehouseId_FK)))
                           && (GroupArticle == null || a.SubGroup.Cat_GroupId_FK == GroupArticle)
                           && (Type == null || a.Cat_TypeId_FK == Type)
                           && (Class == null || a.Cat_ClassId_FK == Class)
                           && (brand == null || a.Cat_BrandId_FK == brand)
                           &&(a.Active)
                           ).ToList();
                 

                switch (TypeArticle)
                {
                    case 1: //MP
                        var Plannings = _PlanningMaterialRepository
                            .FindBy(a =>
                                a.PlanningHead.PlanningMachine.FirstOrDefault().PlanningWeek.Year >= DateStart.Year
                                && a.PlanningHead.PlanningMachine.FirstOrDefault().PlanningWeek.Year <= DateEnd.Year
                                && a.PlanningHead.PlanningMachine.FirstOrDefault().PlanningWeek.Week >= WeekStart
                                && a.PlanningHead.PlanningMachine.FirstOrDefault().PlanningWeek.Week < WeekEnd + 1
                                && (Warehouse.Count == 0 || a.PlanningHead.DocumentWarehouse.Any(b => Warehouse.Contains(b.WHS_WarehouseId_FK)))
                                && (Article == null || a.Cat_ArticleId_FK == Article)
                                && (GroupArticle == null || a.Article.SubGroup.Cat_GroupId_FK == GroupArticle)
                                && (Type == null || a.Article.Cat_TypeId_FK == Type)
                                && (Class == null || a.Article.Cat_ClassId_FK == Class)
                                && a.PlanningHead.Cat_CompanyId_FK == CurrentCompanyId
                        );
                        foreach (var item in Plannings)
                            ListPlanning.Add(new MaterialRequirementPlanVM(item));

                        break;
                    case 2://PT

                        var Sales = _SaleItem
                              .FindBy(
                                      a => a.RequiredDate >= DateStart &&
                                      a.RequiredDate < DbFunctions.AddDays(DateEnd, 1)
                                     && (a.Sale.SA_StatusId_FK == 2 || a.Sale.SA_StatusId_FK == 4)
                                     && (Article == null || a.Cat_ArticleId_FK == Article)
                                     && (GroupArticle == null || a.Article.SubGroup.Cat_GroupId_FK == GroupArticle)
                                     && (Warehouse.Count == 0 || Warehouse.Contains(a.Sale.WHS_WarehouseId_FK)) 
                                     && (Type == null || a.Article.Cat_TypeId_FK == Type)
                                     && (Class == null || a.Article.Cat_ClassId_FK == Class)
                                     && a.Sale.Cat_CompanyId_FK == CurrentCompanyId
                              );

                        foreach (SaleItem saleItem in Sales)
                        {
                            if (saleItem.Article.ArticleTypeProduct.Any(a=> a.Sys_TypeProductId_FK==7))
                            {
                                foreach (ArticleComponent Component in saleItem.Article.ParentArticleComponent)
                                {
                                    ListSale.Add(new MaterialRequirementPlanVM(Component.SoonArticle));
                                }
                            }
                            else
                            ListSale.Add(new MaterialRequirementPlanVM(saleItem));
                        }
                         
                        var Salesk = _SaleItem
                              .FindBy(
                                      a => a.RequiredDate >= DateStart &&
                                      a.RequiredDate < DbFunctions.AddDays(DateEnd, 1)
                                     && (a.Sale.SA_StatusId_FK == 2 || a.Sale.SA_StatusId_FK == 4) 
                                     && (Article == null || a.Article.ParentArticleComponent.Any(c => c.Soon_ArticleId_FK== Article ))
                                     && (GroupArticle == null || a.Article.ParentArticleComponent.Any(c => c.SoonArticle.SubGroup.Cat_GroupId_FK == GroupArticle))
                                     && (Warehouse.Count == 0 || Warehouse.Contains(a.Sale.WHS_WarehouseId_FK))
                                     && (Type == null || a.Article.ParentArticleComponent.Any(c => c.SoonArticle.Cat_TypeId_FK == 7))
                                     && (Class == null || a.Article.ParentArticleComponent.Any(c => c.SoonArticle.Cat_ClassId_FK == Class))
                                     && a.Sale.Cat_CompanyId_FK == CurrentCompanyId
                              );

                        foreach (SaleItem saleItem in Salesk)
                        {
                            if (saleItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 7))
                            {
                                foreach (ArticleComponent Component in saleItem.Article.ParentArticleComponent)
                                {
                                    ListSale.Add(new MaterialRequirementPlanVM(saleItem, Component));
                                }
                            }
                        }

                     //   Articles = _ArticleRepository
                     //.FindBy(a =>
                     //      a.SoonArticleComponent.Any(c => c.ParentArticle.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeArticle))
                     //      && (Article == null || a.Id == Article)
                     //      && a.Cat_CompanyId_FK == CurrentCompanyId
                     //      && (Warehouse.Count == 0 || a.WarehouseItem.Any(b => Warehouse.Contains(b.WHS_WarehouseId_FK)))
                     //      && (GroupArticle == null || a.SubGroup.Cat_GroupId_FK == GroupArticle)
                     //      && (Type == null || a.Cat_TypeId_FK == Type)
                     //      && (Class == null || a.Cat_ClassId_FK == Class)
                     //      && (brand == null || a.Cat_BrandId_FK == brand)
                     //      );

                        break;

                    case 5:

                        break;
                    //case 7://Kit

                    //    var Salesk = _SaleItem
                    //            .FindBy(
                    //                    a => a.RequiredDate >= DateStart &&
                    //                    a.RequiredDate < DbFunctions.AddDays(DateEnd, 1)
                    //                    && (a.Sale.SA_StatusId_FK == 2 || a.Sale.SA_StatusId_FK == 4)
                    //                    && (Article == null || a.Cat_ArticleId_FK == Article)
                    //                    && (GroupArticle == null || a.Article.SubGroup.Cat_GroupId_FK == GroupArticle)
                    //                    && (Warehouse.Count == 0 || Warehouse.Contains(a.Sale.WHS_WarehouseId_FK))
                    //                    && (Type == null || a.Article.Cat_TypeId_FK == Type)
                    //                    && (Class == null || a.Article.Cat_ClassId_FK == Class)
                    //                    && a.Sale.Cat_CompanyId_FK == CurrentCompanyId
                    //            );

                    //    foreach (SaleItem saleItem in Salesk)
                    //    {
                    //        if (saleItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 7))
                    //        {
                    //            foreach (ArticleComponent Component in saleItem.Article.ParentArticleComponent)
                    //            {
                    //                ListSale.Add(new MaterialRequirementPlanVM(saleItem,Component));
                    //            }
                    //        } 
                    //    }

                    //    Articles = _ArticleRepository
                    //    .FindBy(a =>
                    //        a.SoonArticleComponent.Any(c=> c.ParentArticle.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeArticle))
                    //        && (Article == null || a.Id == Article)
                    //        && a.Cat_CompanyId_FK == CurrentCompanyId
                    //        && (Warehouse.Count == 0 || a.WarehouseItem.Any(b => Warehouse.Contains(b.WHS_WarehouseId_FK)))
                    //        && (GroupArticle == null || a.SubGroup.Cat_GroupId_FK == GroupArticle)
                    //        && (Type == null || a.Cat_TypeId_FK == Type)
                    //        && (Class == null || a.Cat_ClassId_FK == Class)
                    //        && (brand == null || a.Cat_BrandId_FK == brand)
                    //        );

                    //    break;
                } 

                var Purchases = _PurchaseOrderItemRepository
                    .FindBy(a => a.PurchaseOrder.RequiredDate >= DateStart &&
                    a.PurchaseOrder.RequiredDate < DbFunctions.AddDays(DateEnd, 1) &&
                    a.PurchaseOrder.Sys_PurchaseStatusId_FK == 24 &&
                    a.PurchaseOrder.Received != true &&
                    (Article == null || a.Cat_ArticleId_FK == Article) &&
                    (Warehouse.Count == 0 || Warehouse.Contains(a.PurchaseOrder.WHS_WarehouseId_FK.Value))
                    && a.PurchaseOrder.Cat_CompanyId_FK == CurrentCompanyId
                ); 

                foreach (PurchaseOrderItem purchase in Purchases)
                    ListPurchase.Add(new MaterialRequirementPlanVM(purchase));
                 
                if (Articles != null)
                {
                    foreach (var item in Articles)
                    { 
                        //stockSafety 
                        MaterialRequirementPlanVM _SafetyStock = new MaterialRequirementPlanVM(item); 
                        //Ventas y Planeacion Aplica para PT
                        var ArticleSale = ListSale.Where(a => a.ArticleId == item.Id);

                        MaterialRequirementPlanVM materialVM = new MaterialRequirementPlanVM()
                        {
                            ArticleId = item.Id,
                            Group = item.SubGroup.Group.Name,
                            Article = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code), //item.Article,
                            Requested = ArticleSale.Sum(a => a.Requested),
                            QtyPlaning = ArticleSale.Sum(a => a.QtyPlaning),
                            Scheduled = ArticleSale.Sum(a => a.Scheduled),
                            SafetyStock = _SafetyStock.SafetyStock,
                            Produced=ArticleSale.Sum(a=>a.Produced),
                            Planned=ArticleSale.Sum(a=>a.Planned),
                            QtyPending=ArticleSale.Sum(a=>a.QtyPending) 
                        }; 
                        //Compras
                        var ArticlePurchase = ListPurchase.Where(a => a.ArticleId == item.Id);
                        if (ArticlePurchase != null)
                            materialVM.QuantityPurchase = ArticlePurchase.Sum(a => a.QuantityPurchase);

                        try
                        {
                            materialVM.Stock = item.WarehouseItem.Sum(a => a.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Sum(c => c.CurrentQuantity +( c.Warehouse_Reserved==null?0 : c.Warehouse_Reserved.Quantity))));
                            materialVM.StockRes = item.WarehouseItem.Sum(a => a.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Sum(c => c.Warehouse_Reserved == null ? 0 : c.Warehouse_Reserved.Quantity)));
                            materialVM.StockSRes = item.WarehouseItem.Sum(a => a.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Sum(c => c.CurrentQuantity)));
                        }
                        catch (Exception e)
                        {

                            item.WarehouseItem.Sum(a => a.Quantity);
                        }
                         
                        //item.WarehouseItem.Sum(a => a.Quantity);

                        switch (TypeArticle)
                        {
                            case 1: //MP 
                                //Planeacion aplica MP
                                var ArticlePlanning = ListPlanning.Where(a => a.ArticleId == item.Id);
                                if (ArticlePlanning != null)
                                    materialVM.Scheduled = ArticlePlanning.Sum(a => a.Scheduled);

                                materialVM.PurchaseSuggestion = (materialVM.Stock + materialVM.QuantityPurchase) - (materialVM.Scheduled + materialVM.SafetyStock);
                                break;
                            case 2://PT
                                materialVM.PurchaseSuggestion = (materialVM.Stock + materialVM.Planned + materialVM.Scheduled + materialVM.QuantityPurchase) - (materialVM.Requested + materialVM.SafetyStock);
                                break;
                            case 7://Kit
                                materialVM.PurchaseSuggestion = (materialVM.Stock + materialVM.Planned + materialVM.Scheduled + materialVM.QuantityPurchase) - (materialVM.Requested + materialVM.SafetyStock);
                                break;
                            case 5://Indirecto
                                materialVM.PurchaseSuggestion = (materialVM.Stock + materialVM.Planned + materialVM.Scheduled + materialVM.QuantityPurchase) - (materialVM.Requested + materialVM.SafetyStock);
                                break;
                        } 

                        ResultReport.Add(materialVM);

                    }
                }

            }
            catch
            {  
            } 
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            List<int> TypeProducts = new List<int>
            {
                1,2,5,7
            };
          
            ViewBag.InEnglish = InEnglish;
            ViewBag.TypeArticle = Cbx_TypeArticle;
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProducts, true);
            ViewBag.Warehouses = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.GroupArticle = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Warehouses = Warehouse;
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);

            return View("MaterialRequirementPlan", ResultReport);
        }
         
        public ActionResult POunitCost()
        {
            List<POunitCostVM> Lst_Data = new List<POunitCostVM>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            try
            {
                var data = _PurchaseOrderRepository.GetAll().Where(w=> w.Created_Date>=DateStart && w.Created_Date<=DateEnd && w.Logistic.Count != 0 && w.ExchangeRate!=1);
                 
                foreach (var item in data)
                    Lst_Data.Add(new POunitCostVM(item )); 
                 
            }
            catch
            {
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd; 

            return View(Lst_Data);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult POunitCost(DateTime DateStart, DateTime DateEnd )
        {
            List<POunitCostVM> Lst_Data = new List<POunitCostVM>();  
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            try
            {
                var data = _PurchaseOrderRepository.GetAll().Where(w => w.Created_Date >= DateStart && w.Created_Date <= DateEnd && w.Logistic.Count!= 0 && w.ExchangeRate != 1);

                foreach (var item in data)
                    Lst_Data.Add(new POunitCostVM(item));
            }
            catch
            {
            }

            return View(Lst_Data);
        }

        public ActionResult LastPurchaseCost()
        {
            
            List<LastPurchaseCostVM> Lst_lastPoItems = new List<LastPurchaseCostVM>();

            try
            {
                var itemsData = _ArticleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && a.PurchaseOrderItem.Any() && a.PurchaseOrderItem.Any(b=>b.PurchaseOrder.Sys_PurchaseStatusId_FK==24));

                foreach (var item in itemsData)
                    Lst_lastPoItems.Add(new LastPurchaseCostVM(item,DateTime.Now));

            }
            catch 
            {

                
            }
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.LastPurchaseDate = DateTime.Now;
            return View(Lst_lastPoItems);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult LastPurchaseCost(DateTime DateEnd, int? WarehouseId, int? GroupId)
        {
       
            List<LastPurchaseCostVM> Lst_lastPoItems = new List<LastPurchaseCostVM>();

            try
            {
                var itemsData = _ArticleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active &&
                (GroupId == null || a.SubGroup.Cat_GroupId_FK == GroupId) &&
                (WarehouseId == null || a.WarehouseItem.Any(b => b.WHS_WarehouseId_FK == WarehouseId)) &&
                a.PurchaseOrderItem.Any(b => b.PurchaseOrder.Sys_PurchaseStatusId_FK == 24));

                foreach (var item in itemsData)
                    Lst_lastPoItems.Add(new LastPurchaseCostVM(item,DateEnd));

                if(WarehouseId!=null)
                    Lst_lastPoItems = Lst_lastPoItems.Where(a => a.WarehouseId == WarehouseId.Value).ToList();

                

            }
            catch(Exception e)
            {


            }
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.LastPurchaseDate = DateEnd;
            return View("LastPurchaseCost",Lst_lastPoItems);
        }



        #region Ajax

        public ActionResult GetWarehouseForTypeArticle(int TypeArticle)
        {
            try
            {
                IEnumerable<int> Wh_MPPT = new List<int>() { TypeArticle };
                

                return Json(_IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, Wh_MPPT,true));
            }
            catch 
            {
                return Json(0);
            }
        }

        public ActionResult GetArticlesForWarehouse(int WarehouseId, int TypeArticle)
        {
            try
            {
                var data = GetArticlesForCompanyWarehouse(true, TypeArticle, WarehouseId);
                return Json(data);
                //return Json(_IComboBox.GetArticlesForCompanyWarehouse(true, TypeArticle, WarehouseId));
            }
            catch 
            {

                return Json(0);
            }
        }
        #endregion

        #region Private 
        public IEnumerable<SelectListItem> GetArticlesByGroupTypePurchase(List<int> TypeProducts)
        {
         
                ICollection<SelectListItem> Result = new List<SelectListItem>();
     
                

                var Article = _ArticleRepository
                    .FindBy(a =>
                       // a.SubGroup.Cat_GroupId_FK == _Group.Id
                         a.Cat_CompanyId_FK == CurrentCompanyId
                        && a.ArticleTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                        && a.Active
                    );



                foreach (var item in Article)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                        ,
                        Value = item.Id.ToString()

                    };
                }

       
           
        }

        public IEnumerable<SelectListItem> GetPO(IQueryable<PurchaseOrder> po) 
        {

            if (po != null) {
                foreach (var item in po) 
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixPurchaseOrder, item.Folio)
                 ,
                        Value = item.Id.ToString()

                    };
                }
            }
        }

        public IEnumerable<SelectListItem> GetArticlesForCompanyWarehouse(bool? Active, int TypeProduct, int WarehouseId)
        {
            var data = _WarehouseItemRepository.FindBy(
                a => a.WHS_WarehouseId_FK == WarehouseId &&
                //a.Warehouse.Sys_TypeWarehouseId_FK == 1 &&
                a.Article.Active && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProduct) &&
                (Active == null || a.Article.Active == Active)
                );

            //foreach (var item in _Article
            //   .FindBy(a => 
            //   (Active==null || a.Active == Active) 
            //   && a.Article_TypeProduct.Any(b=>b.Cat_TypeProductId_FK== TypeProduct) && a.Cat_CompanyId_FK==CompanyId))

            foreach (var item in data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Article.Code, item.Article.Name)
                    ,
                    Value = item.Cat_ArticleId_FK.ToString()
                };
            }
        }

        private IEnumerable<SelectListItem> Cbx_TypeArticle
        {
            get
            {
                yield return new SelectListItem { Text = Resource.RawMaterial, Value = "1" };
                yield return new SelectListItem { Text = Resource.FinishedProduct, Value = "2" };
                yield return new SelectListItem { Text = Resource.Indirect, Value = "5" };
                //yield return new SelectListItem { Text = Resource.kit, Value = "7" };
                // yield return new SelectListItem { Text = Resource.Miscellaneous, Value = "3" };
            }
        }
        #endregion
    }
}