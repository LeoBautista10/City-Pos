using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Invoice.Reports;
using ITNS.ERP.Web.ViewModels.Sales;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNS.ERP.Web.ViewModels.Sales.Reports;
using ITNS.ERP.Web.ViewModels.Warehouses;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class ReportsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;//PAra el excel
        private readonly IEntityBaseRepository<User> _UserRepository;//PAra el excel

        #endregion

        #region Constructor
        public ReportsController(
            IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<SaleItem> SaleItemRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            , IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
            , IComboBox IComboBox
            , IEntityBaseRepository<Company> Companyrepository//para el excel
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _IComboBox = IComboBox;
            _CurrencyRepository = CurrencyRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _CompanyRepository = Companyrepository;//para el excel
            _UserRepository = UserRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;

        }
        #endregion

        #region Actions

        // GET: Sales/Reports
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult SalesTracking()
        {
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            List<SalesTrackingVM> lst = new List<SalesTrackingVM>();
            try
            {
                var Sales = _SaleRepository.GetSalesTracking(DateStart, DateEnd, null, null, null, null, 1, CurrentCompanyId, null);

                foreach (Sale item in Sales)
                    lst.Add(new SalesTrackingVM(item));


                ViewBag.Sales = GetSales(Sales);
            }
            catch
            {
            }
            //ViewBag.Article = _IComboBox.GetArticlesForCompanyWarehouse(
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Statuss = _IComboBox.GetStatusPPInvoice();
            ViewBag.Status = CmbStatus;
            ViewBag.TypeSale = CmbTypeSale;
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SellerCenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            //GetArticleByTypeProduct(int ? CompanyId, IEnumerable<int> TypeProductIds, bool ? Active);
            return View("SalesTracking", lst);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SalesTracking(DateTime DateStart, DateTime DateEnd, int? SaleOrder, int? Customer, int? Currency, int? TypeSale)
        {

            List<SalesTrackingVM> lst = new List<SalesTrackingVM>();
            try
            {
                var Sales = _SaleRepository.GetSalesTracking(DateStart, DateEnd, null, Customer, null, Currency, 1, CurrentCompanyId, SaleOrder);

                foreach (Sale item in Sales)
                    lst.Add(new SalesTrackingVM(item));


                ViewBag.Sales = GetSales(Sales);
            }
            catch (Exception e)
            {
            }
            //ViewBag.Article = _IComboBox.GetArticlesForCompanyWarehouse(
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Statuss = _IComboBox.GetStatusPPInvoice();
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(CurrentCompanyId, true);
            ViewBag.SellerCenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.TypeSale = CmbTypeSale;
            ViewBag.Status = CmbStatus;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View("SalesTracking", lst);
        }


        public ActionResult SaleArticle()
        {
            ICollection<SaleItemVM> Result = new List<SaleItemVM>();
            try
            {
                DateTime DateStart = DateTime.Now.AddMonths(-3);
                DateTime DateEnd = DateTime.Now;
                ViewBag.Status = CmbStatus;
                ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
                ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
                ViewBag.Cunrrencys = _IComboBox.GetCurrency(true);
                ViewBag.Sellers = GetUserByRole();
                ViewBag.TypeSale = CmbTypeSale;
                ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
                ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
                ViewBag.SubGroup = _IComboBox.GetSubGroup(CurrentCompanyId, true);
                ViewBag.SellerCenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
                ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
                ViewBag.TypeProduct = _IComboBox.GetType(CurrentCompanyId, true);
                ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);

                var Sales = _SaleItemRepository.GetAll().Where(w =>
                      w.Created_Date >= DateStart
                    && w.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                   );

                foreach (var item in Sales)
                {
                    Result.Add(new SaleItemVM(
                        item, ViewBag.DecimalPrecision
                        ));
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Reports;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");


            }
            catch (Exception e) { }

            return View(Result);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SaleArticle(DateTime? DateStart, DateTime? DateEnd,
             int? cmbCustomer,
            List<int> cmbStatus, int? cmbCurrency,
            int? cmbTypeSale, int? cmbSeller,
            int? WarehouseId

            )
        {
            ICollection<SaleItemVM> Result = new List<SaleItemVM>();
            if (DateStart == null)
            {
                DateStart = DateTime.Now.AddMonths(-3);
                DateEnd = DateTime.Now;
            }
            if (cmbStatus == null)
                cmbStatus = new List<int>();
            try
            {
                ViewBag.Status = CmbStatus;
                ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
                ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
                ViewBag.Cunrrencys = _IComboBox.GetCurrency(true);
                ViewBag.Sellers = GetUserByRole();
                ViewBag.TypeSale = CmbTypeSale;
                ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
                ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
                ViewBag.SubGroup = _IComboBox.GetSubGroup(CurrentCompanyId, true);
                ViewBag.SellerCenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
                ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
                ViewBag.TypeProduct = _IComboBox.GetType(CurrentCompanyId, true);
                ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);

                var Sales = _SaleItemRepository.GetAll().Where(w =>
                      w.Created_Date >= DateStart
                    && w.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (cmbStatus.Contains(w.SA_SaleId_FK) || cmbStatus.Count == 0)
                    && (w.Sale.Cat_CustomerId_FK == cmbCustomer || cmbCustomer == null)
                    && (w.Sale.Cat_CurrencyId_FK == cmbCurrency || cmbCurrency == null)
                    && (w.Sale.Sys_TypeSaleId_FK == cmbTypeSale || cmbTypeSale == null)
                    && (w.Sale.SellerId_FK == cmbSeller || cmbSeller == null)
                    && (w.Sale.WHS_WarehouseId_FK == WarehouseId || WarehouseId == null)
                    );


                foreach (var item in Sales)
                {
                    Result.Add(new SaleItemVM(
                        item, item.Sale.Company.CompanySystemAlteration.DecimalPrecision
                        ));
                }

            }
            catch (Exception e)
            { }

            return View(Result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaleArticleDash(int? sArticleId)
        {
            ICollection<SaleItemVM> Result = new List<SaleItemVM>();

            try
            {
                ViewBag.Status = CmbStatus;
                ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
                ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
                ViewBag.Cunrrencys = _IComboBox.GetCurrency(true);
                ViewBag.Sellers = GetUserByRole();
                ViewBag.TypeSale = CmbTypeSale;
                ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
                ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
                ViewBag.SubGroup = _IComboBox.GetSubGroup(CurrentCompanyId, true);
                ViewBag.SellerCenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
                ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
                ViewBag.TypeProduct = _IComboBox.GetType(CurrentCompanyId, true);
                ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);

                var Sales = _SaleItemRepository.GetAll().Where(w =>
                    w.Sale.PursherOrderId_FK != null
                    && (w.Sale.PurchaseOrder_Ref.PurchaseOrderItem.Any(s => s.ReceptionItem.Sum(s2 => s2.Warehouse_LotItem.CurrentQuantity + s2.Warehouse_LotItem.Warehouse_Reserved.Quantity) != 0) ||
                       w.Sale.PurchaseOrder_Ref.PurchaseOrderItem.Any(s => s.ReceptionItem.Sum(s2 => s2.Warehouse_LotItem.Warehouse_LotItem_Children.Sum(s3 => s3.CurrentQuantity + s3.Warehouse_Reserved.Quantity)) != 0))
                    && (w.Cat_ArticleId_FK == sArticleId)
                    );


                foreach (var item in Sales)
                {
                    if (!item.Sale.SaleItem.Any(a => a.CFDI_InvoiceItem.Count != 0))
                        Result.Add(new SaleItemVM(item,item.Sale.Company.CompanySystemAlteration.DecimalPrecision));
                }

            }
            catch (Exception e)
            { }

            return View("SaleArticle", Result);
        }

        public ActionResult OrderPerItem()
        {
            ICollection<SaleVM> Result = new List<SaleVM>();
            try
            {
                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now;

                ViewBag.DateStart = DateStart;
                ViewBag.DateEnd = DateEnd;


                var Sales = _SaleRepository.FindBy(w =>
                     w.Created_Date >= DateStart
                   && w.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                   && w.Cat_CompanyId_FK == CurrentCompanyId

                   );

                foreach (var item in Sales)
                    Result.Add(new SaleVM(item, _CurrencyRepository.GetExchangeRateOfCurrency(), ""));







            }
            catch (Exception)
            {


            }

            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Cunrrencys = _IComboBox.GetCurrency(true);
            ViewBag.Status = CmbStatus;
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(CurrentCompanyId, true);
            ViewBag.SellerCenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);

            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OrderPerItem(DateTime DateStart, DateTime DateEnd, int? Customer,
            int? ArticleId,
            int? GroupId,
            int? SubGroupId,
            List<int> StatusId,
            int? BrandId,
            int? SellerCenterId,
            int? TypeId,
            int? ClassId,
            int? Cl1,
            int? Cl2,
            int? Cl3,
            int? Cl4,
            int? Cl5,
            List<int> cmbSeller

            )
        {
            ICollection<SaleVM> Result = new List<SaleVM>();
            try
            {
                if (StatusId == null)
                    StatusId = new List<int>();

                if (cmbSeller == null)
                    cmbSeller = new List<int>();

                ViewBag.DateStart = DateStart;
                ViewBag.DateEnd = DateEnd;


                var Sales = _SaleRepository.FindBy(w =>
                     w.Created_Date >= DateStart
                   && w.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                   && w.Cat_CompanyId_FK == CurrentCompanyId
                   && (cmbSeller.Count == 0 || cmbSeller.Contains(w.SellerId_FK ?? 0))
                   && (Customer == null || w.Cat_CustomerId_FK == Customer)
                   && (w.SaleItem.Any(i => i.Cat_ArticleId_FK == ArticleId) || ArticleId == null)
                   && (w.SaleItem.Any(i => i.Article.SubGroup.Cat_GroupId_FK == GroupId) || GroupId == null)
                   && (w.SaleItem.Any(i => i.Article.Cat_SubgroupId_FK == SubGroupId) || SubGroupId == null)
                   && (StatusId.Count == 0 || StatusId.Contains(w.SA_StatusId_FK))
                   //(w.SA_StatusId_FK == StatusId || StatusId == null )
                   && (w.SaleItem.Any(i => i.Article.Cat_BrandId_FK == BrandId) || BrandId == null)
                   && (w.SaleItem.Any(i => i.Sale.SellerId_FK == SellerCenterId) || SellerCenterId == null)
                   && (w.SaleItem.Any(i => i.Article.Cat_TypeId_FK == TypeId) || TypeId == null)
                   && (w.SaleItem.Any(i => i.Article.Cat_ClassId_FK == ClassId) || ClassId == null)
                   && (w.SaleItem.Any(i => i.Article.Cat_Classification_1Id_FK == Cl1) || Cl1 == null)
                   && (w.SaleItem.Any(i => i.Article.Cat_Classification_2Id_FK == Cl2) || Cl2 == null)
                   && (w.SaleItem.Any(i => i.Article.Cat_Classification_3Id_FK == Cl3) || Cl3 == null)
                   && (w.SaleItem.Any(i => i.Article.Cat_Classification_4Id_FK == Cl4) || Cl4 == null)
                   && (w.SaleItem.Any(i => i.Article.Cat_Classification_5Id_FK == Cl5) || Cl5 == null)
                   ).ToList();

                foreach (var item in Sales)
                    Result.Add(new SaleVM(item, _CurrencyRepository.GetExchangeRateOfCurrency(), ""));







            }
            catch (Exception e)
            {


            }

            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Cunrrencys = _IComboBox.GetCurrency(true);
            ViewBag.Status = CmbStatus;
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(CurrentCompanyId, true);
            ViewBag.SellerCenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);

            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);

            return View(Result);
        }



        #region Reportes Facturacion
        public ActionResult InvoiceiItemSpecificCost()
        {
            //ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";

            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            DateTime Star = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            try
            {
                foreach (var item in _InvoiceItemRepository.GetInvoicesReportForArticle(CurrentCompanyId, Star, DateTime.Now, null, null, null, null, null, null, 3))
                    lst.Add(
                           new InvoiceReportVM(
                               item
                               , item.Invoice.Company.CompanyStartFolio.PrefixInvoice
                               , item.Invoice.Company.CompanyStartFolio.PrefixSale
                               , USD_exchange
                               )
                           );

                foreach (var item in _InvoiceItemRepository.GetInvoicesReportNCReportForArticle(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, null, null, null, null, 3))
                    lst.Add(
                           new InvoiceReportVM(
                               item
                               , item.Invoice.Company.CompanyStartFolio.PrefixCreditNote
                               , item.Invoice.Company.CompanyStartFolio.PrefixSale
                               , USD_exchange
                               )
                           );

                ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };


                ViewBag.Currency = GetCurrency(true);
                ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
                ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
                ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
                ViewBag.TypeInvoice = GetTypeInvoice();
            }
            catch
            {


            }
            ViewBag.FAForeign = 3;
            return View(lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InvoiceiItemSpecificCost(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice, int Foreign)
        {
            // ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";

            ICollection<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {
                foreach (var item in _InvoiceItemRepository.GetInvoicesReportForArticle(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice, Foreign))
                    Result.Add(
                        new InvoiceReportVM(
                            item
                            , item.Invoice.Company.CompanyStartFolio.PrefixInvoice
                               , item.Invoice.Company.CompanyStartFolio.PrefixSale
                            , USD_exchange
                            )
                        );

                foreach (var item in _InvoiceItemRepository.GetInvoicesReportNCReportForArticle(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice, Foreign))
                    Result.Add(
                        new InvoiceReportVM(
                              item
                            , item.Invoice.Company.CompanyStartFolio.PrefixCreditNote
                            , item.Invoice.Company.CompanyStartFolio.PrefixSale
                            , USD_exchange
                            ));
            }
            catch { }

            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };


            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.FAForeign = Foreign;
            return View(Result);
        }

        public ActionResult InvoiceiItemSpecificCostLot()
        {
            ViewBag.ActionMenuUrl = "/Sales/Reports/InvoiceiItemSpecificCostLot";

            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            DateTime Star = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            try
            {
                var DataInvoices = _CFDI_InvoiceRepository.GetInvoicesReportForArticle_ReportFAce(CurrentCompanyId, Star, DateTime.Now, null, null, null, null, null, null, 3, null, null);
                foreach (CFDI_Invoice Cfdi in DataInvoices)
                {
                    foreach (CFDI_InvoiceItem CfdiItem in Cfdi.CFDI_InvoiceItem)
                    {
                        lst.Add(new InvoiceReportVM(CfdiItem, USD_exchange));
                    }
                }

                var DataInvoicesNC = _CFDI_InvoiceRepository.GetInvoicesReportForArticle_ReportFAceNC(CurrentCompanyId, Star, DateTime.Now, null, null, null, null, null, null, 3, null, null);
                foreach (CFDI_Invoice Cfdi in DataInvoicesNC)
                {
                    foreach (CFDI_InvoiceItem CfdiItem in Cfdi.CFDI_InvoiceItem)
                    {
                        lst.Add(new InvoiceReportVM(CfdiItem, USD_exchange));
                    }
                }


            }
            catch (Exception e)
            {
            }
            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };
            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.FAForeign = 3;
            ViewBag.POS = GetPOs(lst).DistinctBy(a => a.Text);
            ViewBag.Invoices = GetInvoices(lst);
            return View(lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InvoiceiItemSpecificCostLot(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? ArticleId, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice, int Foreign, int? PO, int? InvoiceId)
        {
            ViewBag.ActionMenuUrl = "/Sales/Reports/InvoiceiItemSpecificCostLot";

            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {
                var DataInvoices = _CFDI_InvoiceRepository.GetInvoicesReportForArticle_ReportFAce(CurrentCompanyId, DateStart, DateEnd, CustomerId, ArticleId, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice, Foreign, InvoiceId, PO);
                foreach (CFDI_Invoice Cfdi in DataInvoices)
                {
                    foreach (CFDI_InvoiceItem CfdiItem in Cfdi.CFDI_InvoiceItem.Where(a => (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)))
                    {
                        Result.Add(new InvoiceReportVM(CfdiItem, USD_exchange));
                    }
                }

                var DataInvoicesNC = _CFDI_InvoiceRepository.GetInvoicesReportForArticle_ReportFAceNC(CurrentCompanyId, DateStart, DateEnd, CustomerId, ArticleId, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice, Foreign, InvoiceId, PO);
                foreach (CFDI_Invoice Cfdi in DataInvoicesNC)
                {
                    foreach (CFDI_InvoiceItem CfdiItem in Cfdi.CFDI_InvoiceItem)
                    {
                        Result.Add(new InvoiceReportVM(CfdiItem, USD_exchange));
                    }
                }

            }
            catch (Exception e) { }

            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.FAForeign = Foreign;
            ViewBag.POS = GetPOs(Result).DistinctBy(a => a.Text);
            ViewBag.Invoices = GetInvoices(Result);
            return View(Result);
        }


        public ActionResult InvoiceiItemSpecificCostLotV2()
        {
            return View();
        }
        public ActionResult InvoiceiItemSpecificCostLotToExcel(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? ArticleId, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice, int Foreign, int? PO, int? InvoiceId)
        {
            try
            {
                List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
                Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);

                DataTable dt = new DataTable();
                dt.Columns.Add(Resource.Invoice, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Invoiced), typeof(DateTime));
                dt.Columns.Add(Resource.Order2, typeof(string));
                dt.Columns.Add(Resource.PurchaseOrder, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Invoice, Resource.Provider), typeof(string));
                dt.Columns.Add(Resource.Total + "MXN", typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Required), typeof(DateTime));
                dt.Columns.Add(Resource.Seller, typeof(string));
                dt.Columns.Add(Resource.Client, typeof(string));
                dt.Columns.Add(Resource.ConsignedTo, typeof(string));
                dt.Columns.Add(Resource.Code, typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));
                dt.Columns.Add(Resource.Name, typeof(string));
                dt.Columns.Add(Resource.Lot, typeof(string));
                dt.Columns.Add(Resource.Quantity, typeof(decimal));
                dt.Columns.Add(Resource.Currency, typeof(string));
                dt.Columns.Add(Resource.ChangeType, typeof(decimal));
                dt.Columns.Add(Resource.UnitPrice, typeof(decimal));
                dt.Columns.Add(Resource.Subtotal, typeof(decimal));
                dt.Columns.Add(Resource.VAT, typeof(decimal));
                dt.Columns.Add(Resource.Total, typeof(decimal));
                dt.Columns.Add(Resource.Subtotal + "USD", typeof(decimal));
                dt.Columns.Add(Resource.Subtotal + "MXN", typeof(decimal));
                dt.Columns.Add(Resource.VAT + "MXN", typeof(decimal));
                dt.Columns.Add(Resource.UnitPrice + "MXN", typeof(decimal));
                dt.Columns.Add(Resource.SpecificCost, typeof(decimal));
                dt.Columns.Add(string.Format("{0}{1}", Resource.UnitCost, Resource.Average), typeof(decimal));
                dt.Columns.Add(Resource.TotalCost, typeof(decimal));
                dt.Columns.Add(Resource.Utility, typeof(decimal));
                dt.Columns.Add(Resource.Utility + "%", typeof(decimal));
                dt.Columns.Add(Resource.Comments, typeof(string));


                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                var DataInvoices = _CFDI_InvoiceRepository.GetInvoicesReportForArticle_ReportFAce(CurrentCompanyId, DateStart, DateEnd, CustomerId, ArticleId, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice, Foreign, InvoiceId, PO);
                foreach (CFDI_Invoice Cfdi in DataInvoices)
                {
                    foreach (CFDI_InvoiceItem CfdiItem in Cfdi.CFDI_InvoiceItem.Where(a => (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)))
                    {
                        var InvoReport = new InvoiceReportVM(CfdiItem, USD_exchange);

                        foreach (var item in InvoReport.Lts_Lots)
                        {
                            string FacturasP = "";
                            if (item.FolioInvoiceProvider != null)
                            {
                                foreach (string FactP in item.FolioInvoiceProvider)
                                {
                                    FacturasP += FactP + ", ";
                                }
                            }

                            dt.Rows.Add(
                             InvoReport.Invoice,
                             string.Format("{0:yyyy-MM-dd}", InvoReport.DateInvoice),
                             InvoReport.Order,
                             item.FolioPO,
                             FacturasP,//string.Format("{0:n4}", item.FollioInvoiceTotalP),//aqui va el de la factura                                                 
                             item.FollioInvoiceTotalP,
                             (InvoReport.SaleItemRequiredDate == null ? "1900-01-01" : string.Format("{0:yyyy-MM-dd}", InvoReport.SaleItemRequiredDate)),
                             InvoReport.Seller,
                             InvoReport.Customer,
                             item.ShipTo,
                             InvoReport.Code,
                             InvoReport.CodeProd,
                             InvoReport.Article,
                             item.Lot,
                             item.Amount,
                             InvoReport.Currency,
                             item.ExchangeRate,
                             item.PU,
                             item.Subtotal,
                             item.IVA,
                             item.Total,
                             item.Subtotal_USD,
                             item.Subtotal_MX,
                             item.IVA_MX,
                             item.PU_MXN,
                             item.SpecificCost,
                             item.UnitCost,
                             item.CostTotalStandar,//Es el que se acerca mas, preguntar por este
                             item.Utility,////preguntar poe estos datos
                             item.UtilityPercentage,///////////preguntar poe estos datos
                             item.Comments
                             );
                        }

                        if (Cfdi.InvoiceRelationAP.Any())
                        {
                            foreach (CFDI_InvoiceRelation cfdi_NCR in Cfdi.InvoiceRelationAP)
                            {
                                var Cfdi_NC = _CFDI_InvoiceRepository.FindBy(a => a.Id == cfdi_NCR.InvoiceId_NC).FirstOrDefault();

                                var cFDI_InvoiceNC = Cfdi_NC.CFDI_InvoiceItem.Where(a => a.Cat_ArticleId_FK == CfdiItem.PickingListItem.SaleItem.Cat_ArticleId_FK).FirstOrDefault();

                                foreach (var ItemCfdiItem_Lot in CfdiItem.PickingListItem.PickingListItemLot)
                                {
                                    Warehouse_Historical _Historical = _Warehouse_HistoricalRepository.FindBy(a =>
                                                                       a.Folio == Cfdi_NC.Folio &&
                                                                       a.WHS_WarehouseLotItemId_FK == ItemCfdiItem_Lot.WHS_WarehouseLotItemId_FK &&
                                                                       a.Sys_HistoricalTypeMovementId_FK == 11
                                                                       ).FirstOrDefault();

                                    if (_Historical != null)
                                    {
                                        var InvoReport2 = new InvoiceReportVM(cFDI_InvoiceNC, USD_exchange, _Historical);

                                        foreach (var item2 in InvoReport.Lts_Lots)
                                        {
                                            string FacturasP2 = "";
                                            if (item2.FolioInvoiceProvider != null)
                                            {
                                                foreach (string FactP in item2.FolioInvoiceProvider)
                                                {
                                                    FacturasP2 += FactP + ", ";
                                                }
                                            }
                                            dt.Rows.Add(
                                             InvoReport2.Invoice,
                                             string.Format("{0:yyyy-MM-dd}", InvoReport2.DateInvoice),
                                             InvoReport2.Order,
                                             item2.FolioPO,
                                             FacturasP2,//string.Format("{0:n4}", item2.FollioInvoiceTotalP),//aqui va el de la factura                                                 
                                             item2.FollioInvoiceTotalP,
                                             (InvoReport2.SaleItemRequiredDate == null ? "1900-01-01" : string.Format("{0:yyyy-MM-dd}", InvoReport2.SaleItemRequiredDate)),
                                             InvoReport2.Seller,
                                             InvoReport2.Customer,
                                             item2.ShipTo,
                                             InvoReport2.Code,
                                             InvoReport2.CodeProd,
                                             InvoReport2.Article,
                                             item2.Lot, //"333", para acceder al lote 
                                             item2.Amount,
                                             InvoReport2.Currency,
                                             item2.ExchangeRate,
                                             item2.PU,
                                             item2.Subtotal,
                                             item2.IVA,
                                             item2.Total,
                                             item2.Subtotal_USD,
                                             item2.Subtotal_MX,
                                             item2.IVA_MX,
                                             item2.PU_MXN,
                                             item2.SpecificCost,
                                             item2.UnitCost,
                                             item2.CostTotalStandar,//Es el que se acerca mas, preguntar por este
                                             item2.Utility,////preguntar poe estos datos
                                             item2.UtilityPercentage,///////////preguntar poe estos datos
                                             item2.Comments
                                             );
                                        }

                                    }
                                }
                            }
                        }
                    }
                }

                string fileName = string.Format("{0}_{1}_{2}", Resource.InvoiceForArticle, Resource.SpecificCost, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));
            }
            catch (Exception e) { return Content("No file name provided"); }
        }


        public ActionResult InvoiceiItemSpecificCostLotToPO(int PoId)
        {
            ViewBag.ActionMenuUrl = "/Sales/Reports/InvoiceiItemSpecificCostLot";

            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            DateTime Star = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            try
            {
                var DataInvoices = _CFDI_InvoiceRepository.GetInvoicesReportForArticle_ReportFAcePO(_PurchaseOrderRepository, PoId);
                foreach (CFDI_Invoice Cfdi in DataInvoices)
                {

                    foreach (CFDI_InvoiceItem CfdiItem in Cfdi.CFDI_InvoiceItem)
                    {
                        lst.Add(new InvoiceReportVM(CfdiItem, USD_exchange));


                        if (Cfdi.InvoiceRelationAP.Any())
                        {

                            foreach (CFDI_InvoiceRelation cfdi_NCR in Cfdi.InvoiceRelationAP)
                            {
                                var Cfdi_NC = _CFDI_InvoiceRepository.FindBy(a => a.Id == cfdi_NCR.InvoiceId_NC).FirstOrDefault();

                                var cFDI_InvoiceNC = Cfdi_NC.CFDI_InvoiceItem.Where(a => a.Cat_ArticleId_FK == CfdiItem.PickingListItem.SaleItem.Cat_ArticleId_FK).FirstOrDefault();

                                foreach (var ItemCfdiItem_Lot in CfdiItem.PickingListItem.PickingListItemLot)
                                {
                                    Warehouse_Historical _Historical = _Warehouse_HistoricalRepository.FindBy(a =>
                                                                       a.Folio == Cfdi_NC.Folio &&
                                                                       a.WHS_WarehouseLotItemId_FK == ItemCfdiItem_Lot.WHS_WarehouseLotItemId_FK &&
                                                                       a.Sys_HistoricalTypeMovementId_FK == 11
                                                                       ).FirstOrDefault();

                                    if (_Historical != null)
                                    {

                                        lst.Add(new InvoiceReportVM(cFDI_InvoiceNC, USD_exchange, _Historical));


                                    }
                                }
                            }

                        }
                    }
                }
                ViewBag.POS = GetPOs(lst).DistinctBy(a => a.Text);
                ViewBag.Invoices = GetInvoices(lst);
            }
            catch (Exception e)
            {


            }
            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };
            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.FAForeign = 3;
            return View("InvoiceiItemSpecificCostLot", lst);
        }
        #endregion

        public ActionResult Customer()
        {

            //ViewBag.ActionMenuUrl = "/Dashboard/Sales/Sale"; 
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            int? SellerCode = null;
            try
            {
                DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 01);
                DateTime DateEnd = DateStart.AddMonths(1).AddDays(-1);
                Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);

                #region MesActual  
                foreach (var item in _CFDI_InvoiceRepository.GetInvoicesReportForDashboard(CurrentCompanyId, DateStart, DateEnd).Where(w => w.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? (w.CFDI_InvoiceItem.Any(a => a.SaleItem.Sale.SellerId_FK == SellerCode) || SellerCode == null) : (w.Customer.Admin_UserManagerId_FK == SellerCode || SellerCode == null)))
                    Result.Add(
                           new InvoiceReportVM(
                               item
                               , USD_exchange
                               , DateEnd
                               )
                           );

                foreach (var item in _CFDI_InvoiceRepository.GetInvoicesReportNCReportForDashboard(CurrentCompanyId, DateStart, DateEnd).Where(w => w.Customer.Admin_UserManagerId_FK == SellerCode || SellerCode == null))
                    Result.Add(
                           new InvoiceReportVM(
                               item
                               , USD_exchange
                               , DateEnd
                               )
                           );
                #endregion

            }
            catch (Exception e)
            { }
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Customer(DateTime DateStart, DateTime DateEnd)
        {

            //ViewBag.ActionMenuUrl = "/Dashboard/Sales/Sale"; 
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            int? SellerCode = null;
            try
            {

                DateTime DateStartLM = DateStart.AddMonths(-1);
                DateTime DateEndLM = DateStartLM.AddMonths(1).AddDays(-1);
                Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);

                #region MesActual  
                foreach (var item in _CFDI_InvoiceRepository.GetInvoicesReportForDashboard(CurrentCompanyId, DateStart, DateEnd).Where(w => w.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? (w.CFDI_InvoiceItem.Any(a => a.SaleItem.Sale.SellerId_FK == SellerCode) || SellerCode == null) : (w.Customer.Admin_UserManagerId_FK == SellerCode || SellerCode == null)))
                    Result.Add(
                           new InvoiceReportVM(
                               item
                               , USD_exchange
                               , DateEnd
                               )
                           );

                foreach (var item in _CFDI_InvoiceRepository.GetInvoicesReportNCReportForDashboard(CurrentCompanyId, DateStart, DateEnd).Where(w => w.Customer.Admin_UserManagerId_FK == SellerCode || SellerCode == null))
                    Result.Add(
                           new InvoiceReportVM(
                               item
                               , USD_exchange
                               , DateEnd
                               )
                           );
                #endregion  
            }
            catch
            { }
            return View(Result);
        }

        #region BON

        public ActionResult SalesByCustomer()
        {
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime DateEnd = DateTime.Now;


            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SalesByCustomer(DateTime DateStart, DateTime DateEnd,int? CustomerId, int? SaleOrderId)
        {
            IEnumerable<SalesByCustomerVM> SalesItemData = null;
            var _CompanyStartFolio=_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio;
            var SalePrefix = _CompanyStartFolio.PrefixSale;
            var ValePrefix = _CompanyStartFolio.PrefixVoucher;
            var InvoicePrefix = _CompanyStartFolio.PrefixInvoice;

            if (SaleOrderId != null)
            {
                SalesItemData = _SaleItemRepository.FindBy(a =>
                                                  a.SA_SaleId_FK == SaleOrderId
                                                && a.Sale.Cat_CompanyId_FK == CurrentCompanyId
                                                && a.Sale.SA_StatusId_FK != 3 && a.Sale.SA_StatusId_FK != 7
                                                )
                    .Include("PickingListItem.CFDI_InvoiceItem.Invoice.InvoiceRelationAP.Invoice_NC")
                    
                                               .ToList()
                                               .Select(a => new SalesByCustomerVM(a, SalePrefix, ValePrefix, InvoicePrefix));

            }
            else
            {
                SalesItemData = _SaleItemRepository.FindBy(a => a.Sale.Created_Date >= DateStart
                                                                && a.Sale.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                                && (SaleOrderId == null || a.SA_SaleId_FK == SaleOrderId)
                                                                && (CustomerId == null || a.Sale.Cat_CustomerId_FK == CustomerId)
                                                                && a.Sale.Cat_CompanyId_FK == CurrentCompanyId
                                                                && a.Sale.SA_StatusId_FK != 3 && a.Sale.SA_StatusId_FK != 7
                                                                )
                                                                .Include("PickingListItem.CFDI_InvoiceItem.Invoice.InvoiceRelationAP.Invoice_NC")
                                                               .ToList()
                                                               .Select(a => new SalesByCustomerVM(a, SalePrefix, ValePrefix, InvoicePrefix));

            }


            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            return View(SalesItemData);
        }
        #endregion
        #endregion

        #region Reporte de comisiones

        public ActionResult Commition()
        {
            DateTime DateStart = DateTime.Now.AddDays(-(DateTime.Now.Day - 1)).Date;
            DateTime DateEnd = DateTime.Now.Date.AddDays(1);
            CommitionVM Comit = new CommitionVM();
            Comit.Sale = new List<CommitionItemVM>();
            Comit.Paid = new List<CommitionItemVM>();
            Comit.Pending = new List<CommitionItemVM>();
            Comit.Expense = (decimal)0;
            Comit.StartS = DateStart;
            Comit.EndS = DateEnd;
            try
            {
                foreach (var inv in _CFDI_InvoiceRepository.GetAll().Where(w =>
                  w.TransactionInvoice.Any(a => a.BankTransaction.Date_Bank >= DateStart && a.BankTransaction.Date_Bank <= DateEnd)
                 && w.Cat_TypeInvoiceId_FK == 1
                 && w.Folio >= w.Company.CompanyStartFolio.Invoice
                 && w.InvoiceStatusId_FK == 5))
                {
                    foreach (var item in inv.CFDI_InvoiceItem)
                    {
                        foreach (var pic in item.PickingListItem.PickingListItemLot)
                        {
                            Comit.Paid.Add(new CommitionItemVM(item, pic, DateEnd, Comit.Expense));
                        }
                    }
                }


                foreach (var inv in _CFDI_InvoiceRepository.GetAll().Where(w =>
                  (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                 && w.Cat_TypeInvoiceId_FK == 1
                 && w.Folio >= w.Company.CompanyStartFolio.Invoice
                 && (w.InvoiceStatusId_FK != 9 && w.InvoiceStatusId_FK != 3)))
                {
                    foreach (var item in inv.CFDI_InvoiceItem)
                    {
                        foreach (var pic in item.PickingListItem.PickingListItemLot)
                        {
                            Comit.Sale.Add(new CommitionItemVM(item, pic, DateEnd, Comit.Expense));
                        }
                    }
                }


                foreach (var inv in _CFDI_InvoiceRepository.GetAll().Where(w =>
                  (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                 && w.Cat_TypeInvoiceId_FK == 1
                 && w.Folio >= w.Company.CompanyStartFolio.Invoice
                 && (w.InvoiceStatusId_FK != 9 && w.InvoiceStatusId_FK != 3 && w.InvoiceStatusId_FK != 5)))
                {
                    foreach (var item in inv.CFDI_InvoiceItem)
                    {
                        foreach (var pic in item.PickingListItem.PickingListItemLot)
                        {
                            Comit.Pending.Add(new CommitionItemVM(item, pic, DateEnd, Comit.Expense));
                        }
                    }
                }
            }
            catch
            { }

            return View(Comit);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Commition(CommitionVM Comit)
        {
            Comit.Sale = new List<CommitionItemVM>();
            Comit.Paid = new List<CommitionItemVM>();
            Comit.Pending = new List<CommitionItemVM>();
            DateTime DateStart = Comit.StartS;
            DateTime DateEnd = Comit.EndS;
            try
            {
                foreach (var inv in _CFDI_InvoiceRepository.GetAll().Where(w =>
                 w.TransactionInvoice.Any(a => a.BankTransaction.Date_Bank >= DateStart && a.BankTransaction.Date_Bank <= DateEnd)
                && w.Cat_TypeInvoiceId_FK == 1
                && w.Folio >= w.Company.CompanyStartFolio.Invoice
                && w.InvoiceStatusId_FK == 5))
                {
                    foreach (var item in inv.CFDI_InvoiceItem)
                    {
                        foreach (var pic in item.PickingListItem.PickingListItemLot)
                        {
                            Comit.Paid.Add(new CommitionItemVM(item, pic, DateEnd, Comit.Expense));
                        }
                    }
                }


                foreach (var inv in _CFDI_InvoiceRepository.GetAll().Where(w =>
                  (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                 && w.Cat_TypeInvoiceId_FK == 1
                 && w.Folio >= w.Company.CompanyStartFolio.Invoice
                 && (w.InvoiceStatusId_FK != 9 && w.InvoiceStatusId_FK != 3)))
                {
                    foreach (var item in inv.CFDI_InvoiceItem)
                    {
                        foreach (var pic in item.PickingListItem.PickingListItemLot)
                        {
                            Comit.Sale.Add(new CommitionItemVM(item, pic, DateEnd, Comit.Expense));
                        }
                    }
                }


                foreach (var inv in _CFDI_InvoiceRepository.GetAll().Where(w =>
                  (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                 && w.Cat_TypeInvoiceId_FK == 1
                 && w.Folio >= w.Company.CompanyStartFolio.Invoice
                 && (w.InvoiceStatusId_FK != 9 && w.InvoiceStatusId_FK != 3 && w.InvoiceStatusId_FK != 5)))
                {
                    foreach (var item in inv.CFDI_InvoiceItem)
                    {
                        foreach (var pic in item.PickingListItem.PickingListItemLot)
                        {
                            Comit.Pending.Add(new CommitionItemVM(item, pic, DateEnd, Comit.Expense));
                        }
                    }
                }
            }
            catch
            { }
            return View(Comit);
        }

        #endregion

        #region ReporteFolio

        public ActionResult Folios()
        { 
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = _IComboBox.GetTypeInvoice();
            try
            {
                DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 01);
                DateTime DateEnd = DateStart.AddMonths(1).AddDays(-1); 

                foreach (var item in _CFDI_InvoiceRepository.GetAll()
                    .Where(w=> w.Created_Date>=DateStart && w.Created_Date<=DateEnd
                    && w.Cat_CompanyId_FK == CurrentCompanyId
                    ))
                    Result.Add( new InvoiceReportVM( item ) );

            }
            catch (Exception e)
            { }
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Folios(DateTime DateStart, DateTime DateEnd, int? Custumer, int? UserCreate, int? TypeInvoice)
        { 
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = _IComboBox.GetTypeInvoice();
            try
            {
                foreach (var item in _CFDI_InvoiceRepository.GetAll()
                    .Where(w => w.Created_Date >= DateStart && w.Created_Date <= DateEnd
                    && w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.Cat_CustomerId_FK == Custumer || Custumer ==null)
                    && (w.Created_User == UserCreate || UserCreate == null)
                    && (w.Cat_TypeInvoiceId_FK == TypeInvoice || TypeInvoice == null)
                    ))
                    Result.Add(new InvoiceReportVM(item));

            }
            catch
            { }
            return View(Result);
        }



        public ActionResult GetExcelFolio(DateTime DateStart, DateTime DateEnd, int? Custumer, int? UserCreate, int? TypeInvoice)
        {
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Folio, typeof(string));
                dt.Columns.Add(Resource.TypeInvoice, typeof(string));
                dt.Columns.Add(Resource.Status, typeof(string));
                dt.Columns.Add(Resource.Customer, typeof(string));
                dt.Columns.Add("UUID", typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.User, Resource.Created), typeof(string));
                dt.Columns.Add(Resource.CreatedDate, typeof(string));
                dt.Columns.Add(Resource.Currency, typeof(string));
                dt.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                dt.Columns.Add(Resource.Subtotal + " USD", typeof(decimal));
                dt.Columns.Add(Resource.Tax + " USD", typeof(decimal));
                dt.Columns.Add(Resource.Retention + " USD", typeof(decimal));
                dt.Columns.Add(Resource.Total + " USD", typeof(decimal));
                dt.Columns.Add(Resource.Subtotal + " MXN", typeof(decimal));
                dt.Columns.Add(Resource.Tax + " MXN", typeof(decimal));
                dt.Columns.Add(Resource.Retention + " MXN", typeof(decimal));
                dt.Columns.Add(Resource.Total + " MXN", typeof(decimal));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;




                var DATA = _CFDI_InvoiceRepository.FindBy
                    (w => w.Created_Date >= DateStart && w.Created_Date <= DateEnd
                    && w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.Cat_CustomerId_FK == Custumer || Custumer == null)
                    && (w.Created_User == UserCreate || UserCreate == null)
                    && (w.Cat_TypeInvoiceId_FK == TypeInvoice || TypeInvoice == null)
                    ).ToList();

                foreach (var item in DATA)
                {
                    var sale = new InvoiceReportVM(
                        item
                        );

                    dt.Rows.Add(
                        sale.Invoice,
                        sale.TypeInvoice,
                        sale.StatusText, //ESTATUS
                        sale.Customer,
                        sale.UUID,
                        sale.UserCreate,
                        sale.DateInvoice.ToShortDateString(),
                        sale.Currency,
                        Math.Round(sale.ExchangeRate, 2),
                        Math.Round(sale.Subtotal_USD, 2),
                        Math.Round(sale.IVA, 2),
                        Math.Round(sale.Retention_USD, 2),
                        Math.Round(sale.Total_USD, 2),
                        Math.Round(sale.Subtotal_MX, 2),
                        Math.Round(sale.IVA_MX, 2),
                        Math.Round(sale.Retention_MX, 2),
                        Math.Round(sale.Total_MX, 2));
                }

                string fileName = string.Format("{0}_{1}_{2}", "Folios", DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }
        }


        #endregion

        #region Private 
        private IEnumerable<SelectListItem> CmbTypeSale
        {
            get
            {
                yield return new SelectListItem { Text = Resource.SaleOrder, Value = 1.ToString() };
                yield return new SelectListItem { Text = Resource.Project, Value = 2.ToString() };
                yield return new SelectListItem { Text = Resource.StockOrder, Value = 3.ToString() };
            }
        }
        public IEnumerable<SelectListItem> GetSales(IEnumerable<Sale> sales)
        {

            if (sales != null)
            {
                foreach (var item in sales)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixSale, item.Folio)
                 ,
                        Value = item.Id.ToString()

                    };
                }
            }
        }
        public IEnumerable<SelectListItem> GetCurrency(bool? Active)
        {
            foreach (var item in _CurrencyRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == 2
                };
            }
        }
        public IEnumerable<SelectListItem> GetTypeInvoice()
        {
            yield return new SelectListItem { Text = Resource.Articles, Value = 1.ToString() };
            yield return new SelectListItem { Text = Resource.Advance, Value = 4.ToString() };
            yield return new SelectListItem { Text = Resource.Service, Value = 5.ToString() };
            yield return new SelectListItem { Text = Resource.CreditNote, Value = 3.ToString() };
            yield return new SelectListItem { Text = Resource.CreditNoteFinancial, Value = 2.ToString() };
        }

        public IEnumerable<SelectListItem> GetPOs(List<InvoiceReportVM> dataPos)
        {

            var data = dataPos.Select(a => a.Lts_Lots.DistinctBy(b => b.FolioPO)).ToList();

            foreach (var item in data)
            {
                foreach (var item2 in item.DistinctBy(a => a.FolioPO))// .GroupBy(a=>new { a.Id_PO,a.FolioPO }))
                {
                    if (item2.Id_PO != 0 && item2.FolioPO != "")
                        yield return new SelectListItem { Text = item2.FolioPO, Value = item2.Id_PO.ToString() };
                }
            }
        }

        public IEnumerable<SelectListItem> GetInvoices(List<InvoiceReportVM> dataPos)
        {

            //var data = dataPos.Select(a =>new { a.InvoiceId,a.Invoice }).Distinct().ToList();
            var data = dataPos.Where(a => a.TypeInvoiceId == 1).Select(a => new { a.InvoiceId, a.Invoice }).Distinct();

            return dataPos.Where(a => a.TypeInvoiceId == 1).Select(a => new SelectListItem { Value=a.InvoiceId.ToString(),Text=a.Invoice}).Distinct();
            //foreach (var item in data)
            //    yield return new SelectListItem { Text = item.Invoice, Value = item.InvoiceId.ToString() };


        }
        #endregion

        #region SaleForGroup

        public ActionResult ReportSaleGrup()
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            var BoxCut = new List<BoxCut>();
            List<ReportSaleGroupVM> Result = new List<ReportSaleGroupVM>();
            int? PlazaId = null, ZonaId = null, BranchOfficeId = null;

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            if (User.IsInRole("POS_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;
            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;
            

            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
            ViewBag.VGroup = Result.Select(s =>   s.GName  ).Distinct();
          

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportSaleGrup(DateTime DateStart, DateTime DateEnd, int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? RetailTypeSale, List<int> BranchOfficeId)

        {
            if (BranchOfficeId == null)
                BranchOfficeId = new List<int>();

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");

            var BoxCut = new List<BoxCut>();
            List<ReportSaleGroupVM> Result = new List<ReportSaleGroupVM>();
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, Plaza, Zone, null);
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            ViewBag.CityId = City;
            ViewBag.PlazaId = Plaza;

            ViewBag.VGroup = new List<string>();

            try
            {
                var startDate = DateStart.Date;
                var endDate = DateEnd.AddDays(1);

                Result = _SA_POSItemsRepository.FindBy(w => w.SA_POS.Created_Date >= startDate
                    && w.SA_POS.Created_Date < endDate
                    && w.SA_POS.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    && (Zone == null || w.SA_POS.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.SA_POS.Warehouse.Cat_DivisionId_FK == Division)
                    && (State == null || w.SA_POS.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.SA_POS.Warehouse.Cat_CityId_FK == City)
                    && (RetailTypeSale == null || w.SA_POS.RetailTypeSaleId_FK == RetailTypeSale)
                    && (Plaza == null || w.SA_POS.Warehouse.Cat_PlazaId_FK==Plaza)
                    && (BranchOfficeId.Count == 0 || BranchOfficeId.Contains(w.SA_POS.Cat_BranchOfficeId_FK)))

                    .ToList()
                    .Select(s =>
                    new
                    {
                        WId = s.SA_POS.Warehouse.Id,
                        WCode = s.SA_POS.Warehouse.Code,
                        WName = s.SA_POS.Warehouse.Name,
                        PCode = s.SA_POS.Warehouse.Plaza.Code,
                        PName = s.SA_POS.Warehouse.Plaza.Name,
                        GId = s.Article.SubGroup.Group.Id,
                        GName = s.Article.SubGroup.Group.Name,
                        GCode = s.Article.SubGroup.Group.Code,
                        Total = s.SA_POS.RetailTypeSale.ItsAReturn ? (s.Total * -1) : s.Total,
                        Date = s.SA_POS.Created_Date.Date
                    }
                    ).GroupBy(g => new { g.WId, g.GId })
                    .Select(s => new ReportSaleGroupVM
                    {
                        WId = s.Key.WId,
                        WName = s.Max(m => m.WCode + " | " + m.WName),
                        PName = s.Max(m => m.PCode + " | " + m.PName),
                        GId = s.Key.GId,
                        GName = s.Max(m =>  m.GName),
                        Total = s.Sum(t => t.Total),
                        Date = s.Max(m => m.Date),
                    }).ToList();

                ViewBag.VGroup = Result.Select(s => new { s.GName, s.GId })
                    .Distinct()
                    .OrderBy(g => g.GId)
                    .Select(g => g.GName)
                    .ToList();
            }
            catch (Exception e)
            {
                ViewBag.VGroup = new List<string>();
            }

            return View(Result);
        }

        public ActionResult GetExcelReportSaleGroup(DateTime DateStart, DateTime DateEnd, int? Zone, int? Division,
            int? State, int? City, int? Plaza, int? RetailTypeSale, List<int> BranchOfficeId)
        {
            if (BranchOfficeId == null)
                BranchOfficeId = new List<int>();

            if (BranchOfficeId.Contains(0))
                BranchOfficeId = new List<int>();

            try
            {
                var startDate = DateStart.Date;
                var endDate = DateEnd.AddDays(1);

                var Result = _SA_POSItemsRepository.GetAll()
                    .Where(w => w.SA_POS.Created_Date >= startDate
                        && w.SA_POS.Created_Date < endDate
                        && w.SA_POS.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                        && (Zone == null || w.SA_POS.Warehouse.Cat_ZoneId_FK == Zone)
                        && (Division == null || w.SA_POS.Warehouse.Cat_DivisionId_FK == Division)
                        && (State == null || w.SA_POS.Warehouse.City.Cat_StateId_FK == State)
                        && (City == null || w.SA_POS.Warehouse.Cat_CityId_FK == City)
                        && (Plaza == null || w.SA_POS.Warehouse.Cat_PlazaId_FK == Plaza)
                        && (RetailTypeSale == null || w.SA_POS.RetailTypeSaleId_FK == RetailTypeSale)
                        && (BranchOfficeId.Count == 0 || BranchOfficeId.Contains(w.SA_POS.Cat_BranchOfficeId_FK))
                    ).ToList()
                    .Select(s =>
                        new
                        {
                            WId = s.SA_POS.Warehouse.Id,
                            WCode = s.SA_POS.Warehouse.Code,
                            WName = s.SA_POS.Warehouse.Name,
                            PCode = s.SA_POS.Warehouse.Plaza.Code,
                            PName = s.SA_POS.Warehouse.Plaza.Name,
                            GId = s.Article.SubGroup.Group.Id,
                            GName = s.Article.SubGroup.Group.Name,
                            GCode = s.Article.SubGroup.Group.Code,
                            Total = s.SA_POS.RetailTypeSale.ItsAReturn ? (s.Total * -1) : s.Total,
                            Date = s.SA_POS.Created_Date.Date
                        })
                    .GroupBy(g => new { g.WId, g.GId })
                    .Select(s => new ReportSaleGroupVM
                    {
                        WId = s.Key.WId,
                        WName = s.Max(m => m.WCode + " | " + m.WName),
                        PName = s.Max(m => m.PCode + " | " + m.PName),
                        GId = s.Key.GId,
                        GName = s.Max(m => m.GName),
                        Total = s.Sum(t => t.Total),
                        Date = s.Max(m => m.Date)
                    })
                    .ToList();

                var groups = Result.Select(s => new { s.GName, s.GId })
                    .Distinct()
                    .OrderBy(g => g.GId)
                    .Select(g => g.GName)
                    .ToList();

                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Plaza, typeof(string));
                DT.Columns.Add(Resource.BranchOffice, typeof(string));

                foreach (var group in groups)
                {
                    DT.Columns.Add(group, typeof(decimal));
                }

                var groupsData = Result
                    .GroupBy(g => new { g.PName, g.WName })
                    .ToList();

                foreach (var item in groupsData)
                {
                    var row = DT.NewRow();
                    row[Resource.Plaza] = item.Key.PName;
                    row[Resource.BranchOffice] = item.Key.WName;

                    foreach (var group in groups)
                    {
                        var total = item.Where(x => x.GName == group).Sum(s => s.Total);
                        row[group] = total;
                    }

                    DT.Rows.Add(row);
                }

                var totalRow = DT.NewRow();
                totalRow[Resource.Plaza] = "";
                totalRow[Resource.BranchOffice] = "Total:";

                foreach (var group in groups)
                {
                    var total = Result.Where(w => w.GName == group).Sum(s => s.Total);
                    totalRow[group] = total;
                }
                DT.Rows.Add(totalRow);

                string FileName = string.Format("{0}", "Reporte de ventas diarias por grupo");
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch (Exception e)
            {
                return Content(e.Message);
            }
        }

        #endregion
        public ActionResult GetCityForState(int StateId)
        {
            try
            {
                return Json(_IComboBox.GetCity(StateId, true));
            }
            catch { return Json(0); }
        }
        private IEnumerable<SelectListItem> GetUserByRole()
        {


            var data = _UserRepository.FindBy(a => a.UserRole.Any(b => b.Role.Name == "Ventas" || b.Role.Name == "Vendedor") && a.Locked != true && a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CurrentCompanyId)).ToList();

            foreach (var item in data)
                yield return new SelectListItem { Text = item.FullName, Value = item.Id.ToString() };


        }
        private IEnumerable<SelectListItem> CmbStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = 1.ToString() };
                yield return new SelectListItem { Text = Resource.Authorized, Value = 2.ToString() };
                yield return new SelectListItem { Text = Resource.Rejected, Value = 3.ToString() };
                yield return new SelectListItem { Text = Resource.PickingList + " " + Resource.Partial, Value = 4.ToString() };
                yield return new SelectListItem { Text = Resource.PickingList + " " + Resource.End, Value = 5.ToString() };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = 7.ToString() };
            }
        }
    }
}