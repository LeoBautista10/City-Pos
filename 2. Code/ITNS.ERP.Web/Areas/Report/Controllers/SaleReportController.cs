using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Invoice.Reports;
using ITNS.ERP.Web.ViewModels.Production.Planning;
using ITNS.ERP.Web.ViewModels.Production.Report;
using ITNS.ERP.Web.ViewModels.Sales;
using ITNS.ERP.Web.ViewModels.Warehouses;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Mozilla;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;


namespace ITNS.ERP.Web.Areas.Report
{
    public class SaleReportController : BaseController
    {
        #region Properties   
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<PickingListItem_ProjectGroupItem> _PickingListItem_ProjectGroupItemRepository;
        private readonly IEntityBaseRepository<PlanningWeek> _PlanningWeekRepository;
        private readonly IEntityBaseRepository<Machine> _MachineRepository;
        private readonly IEntityBaseRepository<PlanningMachine> _PlanningMachineRepository;
        private readonly IEntityBaseRepository<PlanningHead> _PlanningHeadRepository;
        private readonly IEntityBaseRepository<PlanningMaterial> _PlanningMaterialRepository;
        private readonly IEntityBaseRepository<Concept> _ConceptRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItemRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<WarehouseItem_Historical> _WarehouseItem_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<DocumentWarehouseItemLot> _DocumentWarehouseItemLotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        protected readonly IComboBox _ComboBoxExtensions;

        #endregion

        #region Constructor 
        public SaleReportController(
            IEntityBaseRepository<Sale> SaleRepository
            ,IEntityBaseRepository<SaleItem> SaleItemRepository
            ,IEntityBaseRepository<PickingListItem_ProjectGroupItem> PickingListItem_ProjectGroupItemRepository
            ,IEntityBaseRepository<PlanningWeek> PlanningWeekRepository
            ,IEntityBaseRepository<Machine> MachineRepository
            ,IEntityBaseRepository<PlanningMachine> PlanningMachineRepository
            ,IEntityBaseRepository<Concept> ConceptRepository
            ,IEntityBaseRepository<PlanningHead> PlanningHeadRepository
            ,IEntityBaseRepository<PlanningMaterial> PlanningMaterialRepository
            ,IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<Currency> CurrencyRepository
            ,IEntityBaseRepository<CFDI_InvoiceItem> CFDI_InvoiceItemRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,IEntityBaseRepository<WarehouseItem_Historical> WarehouseItem_HistoricalRepository
            ,IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            ,IEntityBaseRepository<DocumentWarehouseItemLot> DocumentWarehouseItemLotRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<Parameter> ParameterRepository
            , IComboBox IComboBox
            ,IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _PickingListItem_ProjectGroupItemRepository = PickingListItem_ProjectGroupItemRepository;
            _PlanningWeekRepository = PlanningWeekRepository;
            _MachineRepository = MachineRepository;
            _PlanningMachineRepository = PlanningMachineRepository;
            _ConceptRepository = ConceptRepository;
            _PlanningHeadRepository = PlanningHeadRepository;
            _PlanningMaterialRepository = PlanningMaterialRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _CompanyRepository = CompanyRepository;
            _CurrencyRepository = CurrencyRepository;
            _CFDI_InvoiceItemRepository = CFDI_InvoiceItemRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _WarehouseItem_HistoricalRepository = WarehouseItem_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _DocumentWarehouseItemLotRepository = DocumentWarehouseItemLotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _ParameterRepository = ParameterRepository;
            _ComboBoxExtensions = IComboBox;
        }
        #endregion

        #region Actions

        public ActionResult SaleDetail()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/SaleDetail";
            List<PlanningVM> result = new List<PlanningVM>();
            try
            {

                DateTime StartDate = DateTime.Now.AddMonths(-3);
                DateTime EndDate = DateTime.Now.AddMonths(1);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);

                var Sales = _SaleItemRepository.FindBy(w =>
                    (
                        w.RequiredDate >= StartDate
                        && w.RequiredDate <= EndDate
                        && (w.Sale.SA_StatusId_FK == 2)
                    )
                    && (
                       w.Sale.SA_StatusId_FK >= 2
                       && w.Sale.SA_StatusId_FK != 3
                    )
                );

                foreach (var s in Sales)
                    result.Add(new PlanningVM(s, PrefixSale));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
             + "; Busqueda ; Catalogo SaleReport;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }


            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaleDetail(DateTime StartDate, DateTime EndDate)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/SaleDetail";
            List<PlanningVM> result = new List<PlanningVM>();
            try
            {
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);

                var Sales = _SaleItemRepository.FindBy(w =>
                    (
                        w.RequiredDate >= StartDate
                        && w.RequiredDate <= EndDate
                    )
                    && (
                       w.Sale.SA_StatusId_FK >= 2
                       && w.Sale.SA_StatusId_FK != 3
                    )
                );

                foreach (var s in Sales)
                    result.Add(new PlanningVM(s, PrefixSale));
            }
            catch { }


            return View(result);
        }

        public ActionResult ReportForArticle()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/ReportForArticle";

            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {
                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, 2, null, null, null))
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, 2, null, null, null))
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));

                if (lst != null)
                {

                    foreach (var item in lst)
                    {
                        if (!Result.Any(a => a.ArticleId == item.ArticleId))
                            Result.Add(new InvoiceReportVM(item));
                        else
                        {
                            Result.Find(a => a.ArticleId == item.ArticleId).Amount += item.Amount;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal += item.Subtotal;
                            Result.Find(a => a.ArticleId == item.ArticleId).IVA += item.IVA;
                            Result.Find(a => a.ArticleId == item.ArticleId).Total += item.Total;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal_USD += item.Subtotal_USD;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal_MX += item.Subtotal_MX;
                            Result.Find(a => a.ArticleId == item.ArticleId).PU_MXN += item.PU_MXN;
                            Result.Find(a => a.ArticleId == item.ArticleId).UnitCost += item.UnitCost;
                            Result.Find(a => a.ArticleId == item.ArticleId).Utility += item.Utility;
                        }
                    }
                }

            }
            catch { }

            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();


            return View("ReportForArticle", Result);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportForArticle(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice)
        {

            ViewBag.ActionMenuUrl = "/Report/SaleReport/ReportForArticle";

            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            try
            {
                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));




                if (lst != null)
                {
                    foreach (var item in lst)
                    {
                        if (!Result.Any(a => a.ArticleId == item.ArticleId))
                            Result.Add(new InvoiceReportVM(item));
                        else
                        {
                            Result.Find(a => a.ArticleId == item.ArticleId).Amount += item.Amount;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal += item.Subtotal;
                            Result.Find(a => a.ArticleId == item.ArticleId).IVA += item.IVA;
                            Result.Find(a => a.ArticleId == item.ArticleId).Total += item.Total;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal_USD += item.Subtotal_USD;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal_MX += item.Subtotal_MX;
                            Result.Find(a => a.ArticleId == item.ArticleId).PU_MXN += item.PU_MXN;
                            Result.Find(a => a.ArticleId == item.ArticleId).UnitCost += item.UnitCost;
                            Result.Find(a => a.ArticleId == item.ArticleId).Utility += item.Utility;
                        }
                    }
                }
            }
            catch { }

            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();

            return View("ReportForArticle", Result);
        }

        //reporte de server a excel
        public ActionResult ArticleSaleReportToExcel(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice)
        {
            try
            {
                Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);


                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                DT.Columns.Add(Resource.Quantity, typeof(decimal));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.ChangeType, typeof(decimal));
                DT.Columns.Add(Resource.UnitPrice, typeof(decimal));
                DT.Columns.Add(Resource.Subtotal, typeof(decimal));
                DT.Columns.Add(Resource.VAT, typeof(decimal));
                DT.Columns.Add(Resource.Total, typeof(decimal));
                DT.Columns.Add(Resource.Subtotal + "USD", typeof(decimal));
                DT.Columns.Add(Resource.Subtotal + "MXN", typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Cost, Resource.Final+"MXN"), typeof(decimal));
                DT.Columns.Add(Resource.Utility, typeof(decimal));
                DT.Columns.Add(Resource.Utility+"%", typeof(decimal));

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;

                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                {                                                                    
                    InvoiceReportVM SalesNet = new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange);                    
                    DT.Rows.Add(
                        SalesNet.Code,
                        SalesNet.Article,
                        SalesNet.UM,
                        SalesNet.Amount,
                        SalesNet.Currency,
                        SalesNet.ExchangeRate,
                        SalesNet.PU,
                        SalesNet.Subtotal,
                        SalesNet.IVA,
                        SalesNet.Total,
                        SalesNet.Subtotal_USD,
                        SalesNet.Subtotal_MX,
                        SalesNet.MXN_TotalCost,
                        SalesNet.Utility_NetSalesProduct,
                        SalesNet.UtilityPercentage_NetSalesProduct
                        );
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                {
                    InvoiceReportVM SalesNet = new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange);
                    DT.Rows.Add(
                        SalesNet.Code,
                        SalesNet.Article,
                        SalesNet.UM,
                        SalesNet.Amount,
                        SalesNet.Currency,
                        SalesNet.ExchangeRate,
                        SalesNet.PU,
                        SalesNet.Subtotal,
                        SalesNet.IVA,
                        SalesNet.Total,
                        SalesNet.Subtotal_USD,
                        SalesNet.Subtotal_MX,
                        SalesNet.MXN_TotalCost,
                        SalesNet.Utility_NetSalesProduct,
                        SalesNet.UtilityPercentage_NetSalesProduct
                        );                  
                }

                string fileName = string.Format("{0}_{1}_{2}", Resource.NetSalesByProduct, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(DT, fileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e)
            {
                return Content("No file name provided");
            }
        }


        #region New Report to replace ReportForArticle and ReportForCustomer
        public ActionResult ArticleSaleReport()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/ArticleSaleReport";

            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {

                var companyPrefixesData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio;

                string PrefixInvoice = companyPrefixesData.PrefixInvoice;
                string PrefixSale = companyPrefixesData.PrefixSale;
                string PrefixCreditNote = companyPrefixesData.PrefixCreditNote;


                var CfdiItemsData = _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, 2, null, null, null);


                foreach (var item in CfdiItemsData)
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));

                var CreditNotesItemsData = _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, 2, null, null, null);
                foreach (var item in CreditNotesItemsData)
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));

                if (lst != null)
                {

                    foreach (var item in lst.AsParallel())
                    {
                        if (!Result.Any(a => a.ArticleId == item.ArticleId))
                            Result.Add(new InvoiceReportVM(item));
                        else
                        {
                            Result.Find(a => a.ArticleId == item.ArticleId).Amount += item.Amount;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal += item.Subtotal;
                            Result.Find(a => a.ArticleId == item.ArticleId).IVA += item.IVA;
                            Result.Find(a => a.ArticleId == item.ArticleId).Total += item.Total;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal_USD += item.Subtotal_USD;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal_MX += item.Subtotal_MX;
                            Result.Find(a => a.ArticleId == item.ArticleId).PU_MXN += item.PU_MXN;
                            Result.Find(a => a.ArticleId == item.ArticleId).UnitCost += item.UnitCost;
                            Result.Find(a => a.ArticleId == item.ArticleId).MXN_TotalCost += item.MXN_TotalCost;
                            Result.Find(a => a.ArticleId == item.ArticleId).Utility_NetSalesProduct += item.Utility_NetSalesProduct;
                        }
                    }
                }

            }
            catch(Exception e) { }

            ICollection<int> TypeProduct = new List<int> { 2, 4 };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();


            return View("ArticleSaleReport", Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ArticleSaleReport(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/ArticleSaleReport";
            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            try
            {
                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));

                if (lst != null)
                {
                    foreach (var item in lst)
                    {
                        if (!Result.Any(a => a.ArticleId == item.ArticleId))
                            Result.Add(new InvoiceReportVM(item));
                        else
                        {
                            Result.Find(a => a.ArticleId == item.ArticleId).Amount += item.Amount;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal += item.Subtotal;
                            Result.Find(a => a.ArticleId == item.ArticleId).IVA += item.IVA;
                            Result.Find(a => a.ArticleId == item.ArticleId).Total += item.Total;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal_USD += item.Subtotal_USD;
                            Result.Find(a => a.ArticleId == item.ArticleId).Subtotal_MX += item.Subtotal_MX;
                            Result.Find(a => a.ArticleId == item.ArticleId).PU_MXN += item.PU_MXN;
                            Result.Find(a => a.ArticleId == item.ArticleId).UnitCost += item.UnitCost;
                            Result.Find(a => a.ArticleId == item.ArticleId).MXN_TotalCost += item.MXN_TotalCost;
                            Result.Find(a => a.ArticleId == item.ArticleId).Utility_NetSalesProduct += item.Utility_NetSalesProduct;
                        }
                    }
                }
            }
            catch { }

            ICollection<int> TypeProduct = new List<int> { 2, 4 };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();

            return View("ArticleSaleReport", Result);
        }

        public ActionResult CustomerSaleReport()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/CustomerSaleReport";
            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {
                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);


                // en currecncy tenian harcodeado el id 2, lo cambie a null GetInvoicesReport
                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, null, null, null, null))
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, null, null, null, null))
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));

                lst.GroupBy(a => a.CustomerId);
            }
            catch { }

            ICollection<int> TypeProduct = new List<int> { 2, 4 };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.Detail = false;



            return View("CustomerSaleReport", lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CustomerSaleReport(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice, bool Detail)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/CustomerSaleReport";
            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {
                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));

                lst.GroupBy(a => a.CustomerId);
            }
            catch { }

            ICollection<int> TypeProduct = new List<int> { 2, 4 };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.Detail = Detail; 

            return View("CustomerSaleReport", lst);
        }
        #endregion


        #region VENTAS NETAS POR CLUIENTE BONITA

        public ActionResult CustomerSaleReport2()
        {
            //ViewBag.ActionMenuUrl = "/Report/SaleReport/CustomerSaleReport2";
            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {
                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, 2, null, null, null))
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, 2, null, null, null))
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));

                lst.GroupBy(a => a.CustomerId);
            }
            catch { }

            ICollection<int> TypeProduct = new List<int> { 2, 4 };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.Detail = false;



            return View("CustomerSaleReport2", lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CustomerSaleReport2(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice, bool Detail)
        {
            //ViewBag.ActionMenuUrl = "/Report/SaleReport/CustomerSaleReport2";
            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {
                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));

                lst.GroupBy(a => a.CustomerId);
            }
            catch { }

            ICollection<int> TypeProduct = new List<int> { 2, 4 };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.Detail = Detail;

            return View("CustomerSaleReport2", lst);
        }

        #endregion

        public ActionResult ReportForCustomer()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/ReportForCustomer";

            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {
                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, 2, null, null, null))
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, 2, null, null, null))
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));

                lst.GroupBy(a => a.CustomerId);
            }
            catch { }

            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.Detail = true;

            return View("ReportForCustomer", lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportForCustomer(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice, bool Detail)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/ReportForCustomer";
            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {
                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
                string PrefixCreditNote = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReport(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));


                foreach (var item in _CFDI_InvoiceItemRepository.GetInvoicesReportNC(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice))
                    lst.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));

                lst.GroupBy(a => a.CustomerId);
            }
            catch { }

            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.Detail = Detail;

            return View("ReportForCustomer", lst);
        }

        public ActionResult Rotation()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/Rotation";

            ICollection<RotationVM> Invoice = new List<RotationVM>();
            ICollection<RotationVM> NC = new List<RotationVM>();
            try
            {
                DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime DateEnd = DateTime.Now;
                
                var Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
                ViewBag.Warehouse = Warehouses;
                int WarehouseId = int.Parse(Warehouses.FirstOrDefault().Value);

                ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);

                #region Invoice
                Invoice = _CFDI_InvoiceItemRepository
                    .FindBy(a =>
                        a.Invoice.Created_Date >= DateStart
                        && a.Invoice.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.Invoice.Cat_SAT_TypeDocumentId_FK == 1
                        && a.Invoice.Cat_TypeInvoiceId_FK == 1
                        && a.Invoice.InvoiceStatusId_FK != 8
                        && a.Invoice.InvoiceStatusId_FK != 10
                        && a.SA_SaleItemId_FK != null
                        && a.SaleItem.Sale.WHS_WarehouseId_FK == WarehouseId
                    )
                    .GroupBy(a => new
                    {
                        WarehouseId = a.SaleItem.Sale.WHS_WarehouseId_FK
                        ,WarehouseCode = a.SaleItem.Sale.Warehouse.Code
                        ,WarehouseName = a.SaleItem.Sale.Warehouse.Name
                        ,ArticleId = a.Cat_ArticleId_FK
                        ,ArticleCode = a.Article.Code
                        ,a.Article.AverageCost
                        ,ArticleName = a.Article.Name
                        ,UM = a.Article.UnitOfMeasure.Code
                        ,ClassCode = a.Article.Class.Code
                        ,ClassName = a.Article.Class.Name
                    })
                    .Select(a => new RotationVM() 
                    {
                        WarehouseId = a.Key.WarehouseId
                        ,WarehouseCode = a.Key.WarehouseCode
                        ,WarehouseName = a.Key.WarehouseName
                        ,ArticleId = a.Key.ArticleId
                        ,ArticleCode = a.Key.ArticleCode
                        ,ArticleName = a.Key.ArticleName
                        ,AverageCost = a.Key.AverageCost
                        ,UM = a.Key.UM
                        ,_Customers = a.Select(b => b.Invoice.Customer.Code + " | " + b.Invoice.Customer.Name).ToList()
                        ,Class = a.Key.ClassCode + " | " + a.Key.ClassName
                        ,Quantity = a.Sum(b => b.Quantity)
                    }).ToList();
                #endregion

                #region NC

                NC = _CFDI_InvoiceItemRepository
                    .FindBy(a =>
                        a.Invoice.Created_Date >= DateStart
                        && a.Invoice.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.Invoice.Cat_SAT_TypeDocumentId_FK == 2
                        && a.Invoice.Cat_TypeInvoiceId_FK == 3
                        && a.Invoice.InvoiceStatusId_FK != 8
                        && a.Invoice.InvoiceStatusId_FK != 10
                        && a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SA_SaleItemId_FK != null
                        && a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.WHS_WarehouseId_FK == WarehouseId
                    )
                    .GroupBy(a => new
                    {
                        WarehouseId = a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.WHS_WarehouseId_FK
                        ,WarehouseCode = a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Code
                        ,WarehouseName = a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Name
                        ,ArticleId = a.Cat_ArticleId_FK
                        ,ArticleCode = a.Article.Code
                        ,a.Article.AverageCost
                        ,ArticleName = a.Article.Name
                        ,UM = a.Article.UnitOfMeasure.Code
                        ,ClassCode = a.Article.Class.Code
                        ,ClassName = a.Article.Class.Name
                    })
                    .Select(a => new RotationVM() 
                    {
                        WarehouseId = a.Key.WarehouseId
                        ,WarehouseCode = a.Key.WarehouseCode
                        ,WarehouseName = a.Key.WarehouseName
                        ,ArticleId = a.Key.ArticleId
                        ,ArticleCode = a.Key.ArticleCode
                        ,AverageCost = a.Key.AverageCost
                        ,ArticleName = a.Key.ArticleName
                        ,UM = a.Key.UM
                        ,_Customers = a.Select(b => b.Invoice.Customer.Code + " | " + b.Invoice.Customer.Name).ToList()
                        ,Class = a.Key.ClassCode + " | " + a.Key.ClassName
                        ,Quantity = a.Sum(b => (-1) * b.Quantity)
                    }).ToList();
                #endregion

                #region Calculations
                foreach (var item in Invoice)
                {
                    var _NC = NC.FirstOrDefault(a => a.ArticleId == item.ArticleId && a.WarehouseId == item.WarehouseId);
                    if (_NC != null)
                        item.Quantity += _NC.Quantity;

                    item.Start = _WarehouseItem_HistoricalRepository
                        .FindBy(a =>
                            a.Year == DateStart.Year
                            && a.Month == DateStart.Month
                            && a.Day == DateStart.Day
                            && a.WarehouseItem.Cat_ArticleId_FK == item.ArticleId
                            && a.WarehouseItem.WHS_WarehouseId_FK == item.WarehouseId
                        )
                        .Select(a => a.Total)
                        .DefaultIfEmpty(0)
                        .FirstOrDefault();

                    if (DateTime.Now.Year == DateEnd.Year && DateTime.Now.Month == DateEnd.Month && DateTime.Now.Day == DateEnd.Day)
                    {
                        item.End = _WarehouseItemRepository
                            .FindBy(a =>
                                a.Cat_ArticleId_FK == item.ArticleId
                                && a.WHS_WarehouseId_FK == item.WarehouseId
                            )
                            .Select(a => a.Quantity)
                            .DefaultIfEmpty(0)
                            .FirstOrDefault();

                        item.End += _Warehouse_ReservedRepository
                            .FindBy(a =>
                                a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.ArticleId
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == item.WarehouseId
                            )
                            .Select(a => a.Quantity)
                            .DefaultIfEmpty(0)
                            .Sum();
                    }
                    else
                    {
                        item.End = _WarehouseItem_HistoricalRepository
                            .FindBy(a =>
                                a.Year == DateEnd.Year
                                && a.Month == DateEnd.Month
                                && a.Day == DateEnd.Day
                                && a.WarehouseItem.Cat_ArticleId_FK == item.ArticleId
                                && a.WarehouseItem.WHS_WarehouseId_FK == item.WarehouseId
                            )
                            .Select(a => a.Total)
                            .DefaultIfEmpty(0)
                            .FirstOrDefault();
                    }

                    //Cálculos necesarios
                    item.InvPromedio = (item.Start + item.End) / 2;
                    if (item.InvPromedio != 0 && item.Quantity != 0)
                    {
                        item.Total = item.AverageCost * item.InvPromedio;

                        item.Rotation = item.InvPromedio / item.Quantity;
                        if (item.Rotation != 0)
                            item.InvDays = 30 * item.Rotation;
                    }
                }
                #endregion
            }
            catch { }

            return View(Invoice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Rotation(DateTime DateStart, DateTime DateEnd, int Warehouse, int? Customer)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/Rotation";

            ICollection<RotationVM> Invoice = new List<RotationVM>();
            ICollection<RotationVM> NC = new List<RotationVM>();

            var Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Warehouse = Warehouses;

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
          DateEnd=  DateEnd.AddDays(1);

            int TotalMeses = Math.Abs((DateStart.Month - DateEnd.Month) + 12 * (DateEnd.Year - DateStart.Year));
            

            DateEnd = DateEnd.AddDays(-1);
            #region Invoice
            Invoice = _CFDI_InvoiceItemRepository
                .FindBy(a =>
                    a.Invoice.Created_Date >= DateStart
                    && a.Invoice.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Invoice.Cat_SAT_TypeDocumentId_FK == 1
                    && a.Invoice.Cat_TypeInvoiceId_FK == 1
                    && a.Invoice.InvoiceStatusId_FK != 8
                    && a.Invoice.InvoiceStatusId_FK != 10
                    && a.SA_SaleItemId_FK != null
                    && a.SaleItem.Sale.WHS_WarehouseId_FK == Warehouse
                    && (Customer == null || a.Invoice.Cat_CustomerId_FK == Customer)
                )
                .GroupBy(a => new
                {
                    WarehouseId = a.SaleItem.Sale.WHS_WarehouseId_FK
                    ,WarehouseCode = a.SaleItem.Sale.Warehouse.Code
                    ,WarehouseName = a.SaleItem.Sale.Warehouse.Name
                    ,ArticleId = a.Cat_ArticleId_FK
                    ,ArticleCode = a.Article.Code
                    ,a.Article.AverageCost
                    ,ArticleName = a.Article.Name
                    ,UM = a.Article.UnitOfMeasure.Code
                    ,ClassCode = a.Article.Class.Code
                    ,ClassName = a.Article.Class.Name
                })
                .Select(a => new RotationVM()
                {
                    WarehouseId = a.Key.WarehouseId
                    ,WarehouseCode = a.Key.WarehouseCode
                    ,WarehouseName = a.Key.WarehouseName
                    ,ArticleId = a.Key.ArticleId
                    ,ArticleCode = a.Key.ArticleCode
                    ,ArticleName = a.Key.ArticleName
                    ,AverageCost = a.Key.AverageCost
                    ,UM = a.Key.UM
                    ,_Customers = a.Select(b => b.Invoice.Customer.Code + " | " + b.Invoice.Customer.Name).ToList()
                    ,Class = a.Key.ClassCode + " | " + a.Key.ClassName
                    ,Quantity = a.Sum(b => b.Quantity)
                    //,DeparturesPerPeriod= a.Sum(b => b.Quantity)/(TotalMeses==0?1:TotalMeses),

                }).ToList();
            #endregion

            #region NC

            NC = _CFDI_InvoiceItemRepository
                .FindBy(a =>
                    a.Invoice.Created_Date >= DateStart
                    && a.Invoice.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Invoice.Cat_SAT_TypeDocumentId_FK == 2
                    && a.Invoice.Cat_TypeInvoiceId_FK == 3
                    && a.Invoice.InvoiceStatusId_FK != 8
                    && a.Invoice.InvoiceStatusId_FK != 10
                    && a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SA_SaleItemId_FK != null
                    && a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.WHS_WarehouseId_FK == Warehouse
                    && (Customer == null || a.Invoice.Cat_CustomerId_FK == Customer)
                )
                .GroupBy(a => new
                {
                    WarehouseId = a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.WHS_WarehouseId_FK
                    ,WarehouseCode = a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Code
                    ,WarehouseName = a.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Name
                    ,ArticleId = a.Cat_ArticleId_FK
                    ,ArticleCode = a.Article.Code
                    ,a.Article.AverageCost
                    ,ArticleName = a.Article.Name
                    ,UM = a.Article.UnitOfMeasure.Code
                    ,ClassCode = a.Article.Class.Code
                    ,ClassName = a.Article.Class.Name
                })
                .Select(a => new RotationVM()
                {
                    WarehouseId = a.Key.WarehouseId
                    ,WarehouseCode = a.Key.WarehouseCode
                    ,WarehouseName = a.Key.WarehouseName
                    ,ArticleId = a.Key.ArticleId
                    ,ArticleCode = a.Key.ArticleCode
                    ,AverageCost = a.Key.AverageCost
                    ,ArticleName = a.Key.ArticleName
                    ,UM = a.Key.UM
                    ,_Customers = a.Select(b => b.Invoice.Customer.Code + " | " + b.Invoice.Customer.Name).ToList()
                    ,Class = a.Key.ClassCode + " | " + a.Key.ClassName
                    ,Quantity = a.Sum(b => (-1) * b.Quantity)
                    , DeparturesPerPeriod=a.Sum(b => (-1) *b.Quantity)
                }).ToList();
            #endregion

            #region Calculations
            foreach (var item in Invoice)
            {
                var _NC = NC.FirstOrDefault(a => a.ArticleId == item.ArticleId && a.WarehouseId == item.WarehouseId);
                if (_NC != null)
                    item.Quantity += _NC.Quantity;
                
                item.Start = _WarehouseItem_HistoricalRepository
                    .FindBy(a =>
                        a.Year == DateStart.Year
                        && a.Month == DateStart.Month
                        && a.Day == DateStart.Day
                        && a.WarehouseItem.Cat_ArticleId_FK == item.ArticleId
                        && a.WarehouseItem.WHS_WarehouseId_FK == item.WarehouseId
                    )
                    .Select(a => a.Total)
                    .DefaultIfEmpty(0)
                    .FirstOrDefault();

                if (DateTime.Now.Year == DateEnd.Year && DateTime.Now.Month == DateEnd.Month && DateTime.Now.Day == DateEnd.Day)
                {
                    item.End = _WarehouseItemRepository
                        .FindBy(a =>
                            a.Cat_ArticleId_FK == item.ArticleId
                            && a.WHS_WarehouseId_FK == item.WarehouseId
                        )
                        .Select(a => a.Quantity)
                        .DefaultIfEmpty(0)
                        .FirstOrDefault();

                    item.End += _Warehouse_ReservedRepository
                        .FindBy(a =>
                            a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.ArticleId
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == item.WarehouseId
                        )
                        .Select(a => a.Quantity)
                        .DefaultIfEmpty(0)
                        .Sum();
                }
                else
                {
                    item.End = _WarehouseItem_HistoricalRepository
                        .FindBy(a =>
                            a.Year == DateEnd.Year
                            && a.Month == DateEnd.Month
                            && a.Day == DateEnd.Day
                            && a.WarehouseItem.Cat_ArticleId_FK == item.ArticleId
                            && a.WarehouseItem.WHS_WarehouseId_FK == item.WarehouseId
                        )
                        .Select(a => a.Total)
                        .DefaultIfEmpty(0)
                        .FirstOrDefault();
                }
                //Cálculos
                item.InvPromedio = (item.Start + item.End) / 2;
                if (item.InvPromedio != 0 && item.Quantity != 0)
                {
                    item.Total = item.AverageCost * item.InvPromedio;
                    item.DeparturesPerPeriod = item.Quantity / (TotalMeses==0?1:TotalMeses);

                    item.Rotation = item.InvPromedio / item.DeparturesPerPeriod;//item.Quantity;
                    if (item.Rotation != 0)
                        item.InvDays = 30 * item.Rotation;
                }
            }
            #endregion

            return View(Invoice);
        }

        public ActionResult ProfitProjectSale()
        {
            ICollection<ProjectSaleUtilityVM> Result = new List<ProjectSaleUtilityVM>();
            try
            {
                foreach (var Sale in _SaleRepository.GetProfitProjectSale(DateTime.Now.AddMonths(-2), DateTime.Now, null, null, CurrentCompanyId))
                {
                    ProjectSaleUtilityVM vm = new ProjectSaleUtilityVM();
                    vm = new ProjectSaleUtilityVM(Sale);

                    List<ProjectSaleUtility_DWVM> ListDW = new List<ProjectSaleUtility_DWVM>();
                    List<ProjectSaleUtility_PILVM> ListPIL = new List<ProjectSaleUtility_PILVM>();

                    #region DW

                    var DWIL = _DocumentWarehouseItemLotRepository.FindBy(a => a.DocumentWarehouseItem.DocumentWarehouse.PlanningHead.SaleItem.SA_SaleId_FK == Sale.Id);

                    foreach (var item in DWIL)
                        ListDW.Add(new ProjectSaleUtility_DWVM(item));

                    #endregion

                    #region PIL

                    var PLIPGI = _PickingListItem_ProjectGroupItemRepository
                        .FindBy(a =>
                            a.Sale_ProjectGroupItem.Sale_ProjectGroup.SA_SaleId_FK == Sale.Id

                            && (
                                a.PickingList.SA_StatusId_FK == 100
                                || a.PickingList.SA_StatusId_FK == 110
                            )
                            && a.Quantity > 0
                        )
                        .OrderBy(a => a.PickingList.Folio);

                    foreach (var item in PLIPGI)
                        ListPIL.Add(new ProjectSaleUtility_PILVM(item));

                    #endregion

                    vm.ListDW = ListDW;
                    vm.ListPIL = ListPIL;

                    vm.Total_DW = ListDW.Sum(a => a.Subtotal);
                    vm.Total_PIL = ListPIL.Sum(a => a.Subtotal);
                    vm.Profit = vm.Total_PIL - vm.Total_DW;

                    if (vm.Total_PIL != 0)
                        vm.PercentageProfit = vm.Profit / vm.Total_PIL;
                    else
                        vm.PercentageProfit = 0;

                    Result.Add(vm);
                }
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProfitProjectSale(DateTime DateStart, DateTime DateEnd, int? Customer, int? ProjectSale)
        {
            ICollection<ProjectSaleUtilityVM> Result = new List<ProjectSaleUtilityVM>();
            try
            {
                foreach (var Sale in _SaleRepository.GetProfitProjectSale(DateStart, DateEnd, Customer, ProjectSale, CurrentCompanyId))
                {
                    ProjectSaleUtilityVM vm = new ProjectSaleUtilityVM();
                    vm = new ProjectSaleUtilityVM(Sale);

                    List<ProjectSaleUtility_DWVM> ListDW = new List<ProjectSaleUtility_DWVM>();
                    List<ProjectSaleUtility_PILVM> ListPIL = new List<ProjectSaleUtility_PILVM>();

                    #region DW

                    var DWIL = _DocumentWarehouseItemLotRepository.FindBy(a => a.DocumentWarehouseItem.DocumentWarehouse.PlanningHead.SaleItem.SA_SaleId_FK == Sale.Id);

                    foreach (var item in DWIL)
                        ListDW.Add(new ProjectSaleUtility_DWVM(item));

                    #endregion

                    #region PIL

                    var PLIPGI = _PickingListItem_ProjectGroupItemRepository
                        .FindBy(a =>
                            a.Sale_ProjectGroupItem.Sale_ProjectGroup.SA_SaleId_FK == Sale.Id

                            && (
                                a.PickingList.SA_StatusId_FK == 100
                                || a.PickingList.SA_StatusId_FK == 110
                            )
                            && a.Quantity > 0
                        )
                        .OrderBy(a => a.PickingList.Folio);

                    foreach (var item in PLIPGI)
                        ListPIL.Add(new ProjectSaleUtility_PILVM(item));

                    #endregion

                    vm.ListDW = ListDW;
                    vm.ListPIL = ListPIL;

                    vm.Total_DW = ListDW.Sum(a => a.Subtotal);
                    vm.Total_PIL = ListPIL.Sum(a => a.Subtotal);
                    vm.Profit = vm.Total_PIL - vm.Total_DW;

                    if (vm.Total_PIL != 0)
                        vm.PercentageProfit = vm.Profit / vm.Total_PIL;
                    else
                        vm.PercentageProfit = 0;

                    Result.Add(vm);
                }
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);

            return View(Result);
        }

        public ActionResult ProfitProjectSaleDetail(int Id)
        {
            ProjectSaleUtilityVM vm = new ProjectSaleUtilityVM();
            List<ProjectSaleUtility_DWVM> ListDW = new List<ProjectSaleUtility_DWVM>();
            List<ProjectSaleUtility_PILVM> ListPIL = new List<ProjectSaleUtility_PILVM>();

            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Sale == null)
                    ModelState.AddModelError("", Resource.No + " " + Resource.Existence);

                if (ModelState.IsValid)
                {
                    vm = new ProjectSaleUtilityVM(Sale);

                    #region DW

                    var DWIL = _DocumentWarehouseItemLotRepository.FindBy(a => a.DocumentWarehouseItem.DocumentWarehouse.PlanningHead.SaleItem.SA_SaleId_FK == Sale.Id);

                    foreach (var item in DWIL)
                        ListDW.Add(new ProjectSaleUtility_DWVM(item));

                    #endregion

                    #region PIL

                    var PLIPGI = _PickingListItem_ProjectGroupItemRepository
                        .FindBy(a =>
                            a.Sale_ProjectGroupItem.Sale_ProjectGroup.SA_SaleId_FK == Sale.Id
                            
                            && (
                                a.PickingList.SA_StatusId_FK == 100
                                || a.PickingList.SA_StatusId_FK == 110
                            )
                            && a.Quantity > 0
                        )
                        .OrderBy(a => a.PickingList.Folio);

                    foreach (var item in PLIPGI)
                        ListPIL.Add(new ProjectSaleUtility_PILVM(item));

                    #endregion

                    vm.ListDW = ListDW;
                    vm.ListPIL = ListPIL;

                    vm.Total_DW = ListDW.Sum(a => a.Subtotal);
                    vm.Total_PIL = ListPIL.Sum(a => a.Subtotal);
                    vm.Profit = vm.Total_PIL - vm.Total_DW;

                    if (vm.Total_PIL != 0)
                        vm.PercentageProfit = vm.Profit / vm.Total_PIL;
                    else
                        vm.PercentageProfit = 0;
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return View(vm);
        }

        public ActionResult OrderTracking()
        {
           // ViewBag.ActionMenuUrl = "/Report/SaleReport/OrderTracking";
            ICollection<OrderTrackingVM> Result = new List<OrderTrackingVM>();
            foreach (var item in _SaleItemRepository.GetOrderTrackings(CurrentCompanyId, DateTime.Now.AddMonths(-1), DateTime.Now, null, null, null, null, null, null))
                Result.Add(new OrderTrackingVM(item));

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, true);
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OrderTracking(DateTime DateStart, DateTime DateEnd, int? SaleOrder, int? Planning, int? PickingList, int? Invoice, int? Customer, int? Article)
        {
          //  ViewBag.ActionMenuUrl = "/Report/SaleReport/OrderTracking";
            ICollection<OrderTrackingVM> Result = new List<OrderTrackingVM>();
            try
            {
                var SearchOrder = _SaleItemRepository.GetOrderTrackings(CurrentCompanyId, DateStart, DateEnd, SaleOrder, Planning, PickingList, Invoice, Customer, Article);
                foreach (var item in SearchOrder)
                    Result.Add(new OrderTrackingVM(item));
            }
            catch (Exception ex) { ModelState.AddModelError("", ex.Message); }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, true);
            return View(Result);
        }

        public ActionResult SlowMovementFP()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/SlowMovementFP";
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _ComboBoxExtensions.GetTypeProduct(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.ValueWithExistence = true;
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SlowMovementFP(int? WarehouseId, int? ArticleId, int? TypeProductId, int? Lot, int? ID, int? ProviderId, int Antiquity)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/SlowMovementFP";
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            try
            {
                foreach (var item in _Warehouse_LotItemRepository.GetWarehouse_SlowMovement(CurrentCompanyId, WarehouseId, ArticleId, TypeProductId, Lot, ID, true, ProviderId))
                {
                    WarehouseLotVM _Item = new WarehouseLotVM(item);

                    if (item.Warehouse_Lot.Modified_Date != null)
                    {
                        TimeSpan Verify = DateTime.Now - item.Warehouse_Lot.Modified_Date.Value;
                        if (Convert.ToInt32(Verify.TotalDays) >= Antiquity)
                        {
                            if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                            {
                                WarehouseLotVM Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                                Item.CurrentQuantity += _Item.CurrentQuantity;
                                Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                                Item.Lst_LotItemId.Add(_Item.LotItemId);
                                Item.Json_Lst_LotItemId = JsonConvert.SerializeObject(Item.Lst_LotItemId);
                                Item.Reserved += _Item.Reserved;
                            }
                            else
                            {
                                Result.Add(new WarehouseLotVM(item));
                            }
                        }
                    }
                    else
                    {
                        TimeSpan Verify = DateTime.Now - item.Warehouse_Lot.Created_Date;
                        if (Convert.ToInt32(Verify.TotalDays) >= Antiquity)
                        {
                            if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                            {
                                WarehouseLotVM Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                                Item.CurrentQuantity += _Item.CurrentQuantity;
                                Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                                Item.Lst_LotItemId.Add(_Item.LotItemId);
                                Item.Json_Lst_LotItemId = JsonConvert.SerializeObject(Item.Lst_LotItemId);
                                Item.Reserved += _Item.Reserved;
                            }
                            else
                            {
                                Result.Add(new WarehouseLotVM(item));
                            }
                        }
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _ComboBoxExtensions.GetTypeProduct(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.ValueWithExistence = true;

            return View(Result);
        }

        #region Cost Sale

        public ActionResult CostSale()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/CostSale";

            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();
            ICollection<DetailCostSaleVM> Group = new List<DetailCostSaleVM>();
            try
            {
                DateTime DateEnd = DateTime.Now;
                DateTime DateStart = new DateTime(DateEnd.Year, DateEnd.Month, 1);

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null, null,null))
                {
                    foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, ItemLot));
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null,null))
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }

                Group = CostSale_Helper(Result);
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CostSale(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? InvoiceFolio, bool? Foreign)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/CostSale";

            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();
            ICollection<DetailCostSaleVM> Group = new List<DetailCostSaleVM>();
            try
            {
                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign, null,null))
                {
                    foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, ItemLot));
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign,null))
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }

                Group = CostSale_Helper(Result);
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Group);
        }

        public ActionResult CostSaleForArticle()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/CostSaleForArticle";

            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();
            ICollection<DetailCostSaleVM> Group = new List<DetailCostSaleVM>();
            try
            {
                DateTime DateEnd = DateTime.Now;
                DateTime DateStart = new DateTime(DateEnd.Year, DateEnd.Month, 1);

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null, null,null))
                {
                    foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, ItemLot));
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null,null))
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }

                Group = CostSaleForArticle_Helper(Result);
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CostSaleForArticle(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? InvoiceFolio, bool? Foreign)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/CostSaleForArticle";

            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();
            ICollection<DetailCostSaleVM> Group = new List<DetailCostSaleVM>();
            try
            {
                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign, null,null))
                {
                    foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, ItemLot));
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign,null))
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }

                Group = CostSaleForArticle_Helper(Result);
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Group);
        }

        public ActionResult DetailCostSale()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/DetailCostSale";

            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();
            try
            {
                DateTime DateEnd = DateTime.Now;
                DateTime DateStart = new DateTime(DateEnd.Year, DateEnd.Month, 1);

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null, null,null))
                {
                    foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, ItemLot));
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null,null))
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DetailCostSale(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? InvoiceFolio, bool? Foreign, int? Sale)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/DetailCostSale";

            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();
            try
            {
                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign, Sale,null))
                {
                    foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, ItemLot));
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign,null))
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Result);
        }

        public ActionResult CostSaleGroupForArticle()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/CostSaleGroupForArticle";

            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();
            ICollection<DetailCostSaleVM> Group = new List<DetailCostSaleVM>();
            try
            {
                DateTime DateEnd = DateTime.Now;
                DateTime DateStart = new DateTime(DateEnd.Year, DateEnd.Month, 1);

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null, null,null))
                {
                    foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, ItemLot));
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null,null))
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }

                Group = CostSaleGroupForArticle_Helper(Result);
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CostSaleGroupForArticle(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? InvoiceFolio, bool? Foreign)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/CostSaleGroupForArticle";

            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();
            ICollection<DetailCostSaleVM> Group = new List<DetailCostSaleVM>();
            try
            {
                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign, null,null))
                {
                    foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, ItemLot));
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign,null))
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }

                Group = CostSaleGroupForArticle_Helper(Result);
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Group);
        }

        public ActionResult InvoiceTracking()
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/InvoiceTracking";
            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();

            try
            {
                DateTime DateEnd = DateTime.Now;
                DateTime DateStart = new DateTime(DateEnd.Year, DateEnd.Month, 1);

                int? cmbSeller = null;
                if ( User.IsInRole("Vendedor") &&_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var InvoicesData = _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null, null, cmbSeller)
                                                            .ToList();

                foreach (var item in InvoicesData)
                {
                    foreach (var itemData in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, itemData));
                }

                var CreditNotesData = _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, null, null, null, null, cmbSeller)
                                                                .ToList();

                foreach (var item in CreditNotesData)
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }

            
            }
            catch { }
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InvoiceTracking(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? InvoiceFolio, bool? Foreign, int? Sale)
        {
            ViewBag.ActionMenuUrl = "/Report/SaleReport/InvoiceTracking";
            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();

            try
            {
                int? cmbSeller = null;
                if ( User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var InvoicesData = _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign, Sale, cmbSeller)
                                                                .ToList();
                foreach (var item in InvoicesData)
                {
                    foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                        Result.Add(new DetailCostSaleVM(item, ItemLot));
                }


                var CreditNotesData = _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSale(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign, cmbSeller)
                                                                .ToList();
                foreach (var item in CreditNotesData)
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }
            }
            catch(Exception e) { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);

            return View(Result);
        }



        public ActionResult InvoiceTrackingFull()
        {
            //ViewBag.ActionMenuUrl = "/Report/SaleReport/InvoiceTrackingFull";
            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();

            try
            {
                DateTime DateEnd = DateTime.Now;
                DateTime DateStart = new DateTime(DateEnd.Year, DateEnd.Month, 1);



            }
            catch { }
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);
            ViewBag.Seller = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InvoiceTrackingFull(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? InvoiceFolio, bool? Foreign, int? Sale, int? Seller, int? Warehouse)
        {
            //ViewBag.ActionMenuUrl = "/Report/SaleReport/InvoiceTrackingFull";
            ICollection<DetailCostSaleVM> Result = new List<DetailCostSaleVM>();

            try
            { 
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    Seller = CurrentUserId;

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForCostSaleFull(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign, Sale, Seller, Warehouse))
                {
                    if (item.PickingListItem != null)
                    {
                        foreach (var ItemLot in item.PickingListItem.PickingListItemLot)
                            Result.Add(new DetailCostSaleVM(item, ItemLot));
                        if(!item.Article.Inventory)
                        {
                            Result.Add(new DetailCostSaleVM(item)); 
                        }
                    }
                    else
                    {
                        Result.Add(new DetailCostSaleVM(item)); 
                    }
                }

                foreach (var item in _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsNCForCostSaleFull(DateStart, DateEnd, CurrentCompanyId, Customer, Article, InvoiceFolio, Foreign, Seller, Warehouse))
                {
                    var Historicals = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.OperationId == item.Invoice.Id
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item.Cat_ArticleId_FK
                            && a.Sys_HistoricalTypeMovementId_FK == 11
                        );

                    foreach (var Historical in Historicals)
                        Result.Add(new DetailCostSaleVM(item, Historical));
                }
            }
            catch { }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticle(CurrentCompanyId, null);
            ViewBag.Seller = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true); 
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);

            return View(Result);
        }
        #endregion

        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetShipTo(int CustomerId)
        {
            try
            {
                return Json(_ComboBoxExtensions.GetCustomerShipTo(CustomerId, true));
            }
            catch
            {
                return Json(0);
            }
        }

        #endregion

        #region Private 
        private IEnumerable<SelectListItem> GetCurrency(bool? Active)
        {
            foreach (var item in _CurrencyRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == 2 ? true : false
                };
            }
        }

        private IEnumerable<SelectListItem> GetUser(IEnumerable<CFDI_Invoice> data)
        {
            foreach (var item in data.Select(a => new { a.Created_User, a.User.FullName }).Distinct())
            {
                yield return new SelectListItem
                {
                    Text = item.FullName
                    ,Value = item.Created_User.ToString()
                };
            }
        }

        private IEnumerable<SelectListItem> GetTypeInvoice()
        {
            yield return new SelectListItem { Text = Resource.Articles, Value = 1.ToString() };
            yield return new SelectListItem { Text = Resource.Advance, Value = 4.ToString() };
            yield return new SelectListItem { Text = Resource.Service, Value = 5.ToString() };
            yield return new SelectListItem { Text = Resource.CreditNote, Value = 3.ToString() };
            yield return new SelectListItem { Text = Resource.CreditNoteFinancial, Value = 2.ToString() };
        }

        private ICollection<DetailCostSaleVM> CostSale_Helper(ICollection<DetailCostSaleVM> Result)
        {
            ICollection<DetailCostSaleVM> Group = new List<DetailCostSaleVM>();

            Group = Result
                .GroupBy(a => new
                {
                    a.Invoice
                    ,a.InvoiceDate
                    ,a.Customer
                })
                .Select(a => new DetailCostSaleVM
                {
                    Invoice = a.Key.Invoice
                    ,InvoiceDate = a.Key.InvoiceDate
                    ,Customer = a.Key.Customer
                    ,CostSaleAverage = a.Sum(b => b.CostSaleAverage)
                    ,Standar_Total_Material = a.Sum(b => b.Standar_Total_Material)
                    ,Standar_Total_MO = a.Sum(b => b.Standar_Total_MO)
                    ,Standar_Total_GIF = a.Sum(b => b.Standar_Total_GIF)
                    ,Real_Total_Material = a.Sum(b => b.Real_Total_Material)
                    ,Real_Total_MO = a.Sum(b => b.Real_Total_MO)
                    ,Real_Total_GIF = a.Sum(b => b.Real_Total_GIF)
                    ,Total = a.Sum(b => b.UnitPrice * b.Quantity)
                }).ToList();

            foreach (var item in Group)
            {
                item.Standar_Total = item.Standar_Total_Material + item.Standar_Total_MO + item.Standar_Total_GIF;
                item.Real_Total = item.Real_Total_Material + item.Real_Total_MO + item.Real_Total_GIF;
                item.Difference = item.Real_Total - item.Standar_Total;
                item.Standar_Profit = item.Total - item.Standar_Total;
                item.Standar_ProfitPercentage = item.Standar_Profit / item.Total;
                item.Real_Profit = item.Total - item.Real_Total;
                item.Real_ProfitPercentage = item.Real_Profit / item.Total;
            }

            return Group;
        }

        private ICollection<DetailCostSaleVM> CostSaleForArticle_Helper(ICollection<DetailCostSaleVM> Result)
        {
            ICollection<DetailCostSaleVM> Group = new List<DetailCostSaleVM>();

            Group = Result
                .GroupBy(a => new
                {
                    a.Invoice
                    ,a.InvoiceDate
                    ,a.AverageCostSale
                    ,a.CurrentAverageCost
                    ,a.Customer
                    ,a.ArticleCode
                    ,a.ArticleName
                    ,a.SaleIndex
                    ,a.PickingList
                    ,a.TotalQuantity
                    ,a.UnitPrice
                })
                .Select(a => new DetailCostSaleVM
                {
                    Invoice = a.Key.Invoice
                    ,InvoiceDate = a.Key.InvoiceDate
                    ,AverageCostSale = a.Key.AverageCostSale
                    ,CurrentAverageCost = a.Key.CurrentAverageCost
                    ,Customer = a.Key.Customer
                    ,ArticleCode = a.Key.ArticleCode
                    ,ArticleName = a.Key.ArticleName
                    ,TotalQuantity = a.Key.TotalQuantity
                    ,UnitPrice = a.Key.UnitPrice
                    ,Quantity = a.Sum(b => b.Quantity)
                    ,Standar_UnitCost_Material = a.Sum(b => b.Quantity * b.Standar_UnitCost_Material) / a.Sum(b => b.Quantity)
                    ,Standar_UnitCost_MO = a.Sum(b => b.Quantity * b.Standar_UnitCost_MO) / a.Sum(b => b.Quantity)
                    ,Standar_UnitCost_GIF = a.Sum(b => b.Quantity * b.Standar_UnitCost_GIF) / a.Sum(b => b.Quantity)
                    ,Real_UnitCost_Material = a.Sum(b => b.Quantity * b.Real_UnitCost_Material) / a.Sum(b => b.Quantity)
                    ,Real_UnitCost_MO = a.Sum(b => b.Quantity * b.Real_UnitCost_MO) / a.Sum(b => b.Quantity)
                    ,Real_UnitCost_GIF = a.Sum(b => b.Quantity * b.Real_UnitCost_GIF) / a.Sum(b => b.Quantity)
                }).ToList();

            foreach (var item in Group)
            {
                item.Standar_UnitCost = item.Standar_UnitCost_Material + item.Standar_UnitCost_MO + item.Standar_UnitCost_GIF;
                item.Standar_Total_Material = item.Standar_UnitCost_Material * item.TotalQuantity;
                item.Standar_Total_MO = item.Standar_UnitCost_MO * item.TotalQuantity;
                item.Standar_Total_GIF = item.Standar_UnitCost_GIF * item.TotalQuantity;
                item.Standar_Total = item.Standar_Total_Material + item.Standar_Total_MO + item.Standar_Total_GIF;
                item.Real_UnitCost = item.Real_UnitCost_Material + item.Real_UnitCost_MO + item.Real_UnitCost_GIF;
                item.Real_Total_Material = item.Real_UnitCost_Material * item.TotalQuantity;
                item.Real_Total_MO = item.Real_UnitCost_MO * item.TotalQuantity;
                item.Real_Total_GIF = item.Real_UnitCost_GIF * item.TotalQuantity;
                item.Real_Total = item.Real_Total_Material + item.Real_Total_MO + item.Real_Total_GIF;
                item.CostSaleAverage = item.AverageCostSale * item.TotalQuantity;
                item.Total = item.TotalQuantity * item.UnitPrice;
                item.Difference = item.Real_Total - item.Standar_Total;
                item.Standar_Profit = item.Total - item.Standar_Total;
                item.Standar_ProfitPercentage = item.Standar_Profit / item.Total;
                item.Real_Profit = item.Total - item.Real_Total;
                item.Real_ProfitPercentage = item.Real_Profit / item.Total;
            }

            return Group;
        }

        private ICollection<DetailCostSaleVM> CostSaleGroupForArticle_Helper(ICollection<DetailCostSaleVM> Result)
        {
            ICollection<DetailCostSaleVM> Group = new List<DetailCostSaleVM>();

            Group = Result
                .GroupBy(a => new
                {
                    a.ArticleCode
                    ,a.ArticleName
                })
                .Select(a => new DetailCostSaleVM
                {
                    ArticleCode = a.Key.ArticleCode
                    ,ArticleName = a.Key.ArticleName
                    ,TotalQuantity = a.Sum(b => b.Quantity)
                    ,InvoiceCount = a.GroupBy(b => b.InvoiceId).Count()
                    ,CostSaleAverage = a.Sum(b => b.CostSaleAverage)
                    ,Standar_Total_Material = a.Sum(b => b.Standar_Total_Material)
                    ,Standar_Total_MO = a.Sum(b => b.Standar_Total_MO)
                    ,Standar_Total_GIF = a.Sum(b => b.Standar_Total_GIF)
                    ,Real_Total_Material = a.Sum(b => b.Real_Total_Material)
                    ,Real_Total_MO = a.Sum(b => b.Real_Total_MO)
                    ,Real_Total_GIF = a.Sum(b => b.Real_Total_GIF)
                    ,Total = a.Sum(b => b.UnitPrice * b.Quantity)
                }).ToList();

            foreach (var item in Group)
            {
                item.Standar_Total = item.Standar_Total_Material + item.Standar_Total_MO + item.Standar_Total_GIF;
                item.Real_Total = item.Real_Total_Material + item.Real_Total_MO + item.Real_Total_GIF;
                item.Difference = item.Real_Total - item.Standar_Total;
                item.Standar_Profit = item.Total - item.Standar_Total;
                item.Standar_ProfitPercentage = item.Standar_Profit / item.Total;
                item.Real_Profit = item.Total - item.Real_Total;
                item.Real_ProfitPercentage = item.Real_Profit / item.Total;
            }

            return Group;
        }

        #endregion
    }
}