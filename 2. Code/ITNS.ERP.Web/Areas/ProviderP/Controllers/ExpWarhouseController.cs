using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories; 
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers; 
using System;
using System.Collections.Generic;
using System.Linq; 
using System.Web.Mvc; 
using ITNS.ERP.Web.ViewModels.ProviderP; 
using ITNS.ERP.Services.Notification; 
using ITNS.ERP.Services;
using System.Data.Entity; 

namespace ITNS.ERP.Web.Areas.ProviderP.Controllers
{
    public class ExpWarhouseController : BaseController
    {
        #region Properties          
        
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<PPInvoiceFile> _PPInvoiceFileRepository;
        private readonly IEntityBaseRepository<PPInvoiceWAR> _PPInvoiceWARRepository;
        private readonly IEntityBaseRepository<WarehouseItem_Historical> _WarehouseItem_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;

        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;

        #endregion

        #region Constructor 
        public ExpWarhouseController(
             IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<PPInvoiceFile> PPInvoiceFileRepository 
            , IEntityBaseRepository<PPInvoiceWAR> PPInvoiceWARRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem_Historical> WarehouseItem_HistoricalRepository
            , IComboBox IComboBox
            , INotificationServices NotificationServices
            , PolicyService IPolicyService
            , IUnitOfWork unitOfWork 
            ) : base(unitOfWork)
        {
            _WarehouseRepository = WarehouseRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _PPInvoiceFileRepository = PPInvoiceFileRepository; 
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices; 
            _IPolicyService = IPolicyService;
            _PPInvoiceWARRepository = PPInvoiceWARRepository;
            _WarehouseItem_HistoricalRepository = WarehouseItem_HistoricalRepository; 
        }
        #endregion

        public ActionResult Index()
        {
            ICollection<PPInvoiceVM> Result = new List<PPInvoiceVM>();
            DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime EndDate = DateTime.Now.AddMonths(1).AddDays(-1);
            string prefixPO = "";
            ViewBag.Status = _IComboBox.GetStatusPPInvoice();
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
             
            try
            { 
                foreach (var item in _PPInvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                            && w.Cat_TypeInvoiceId_FK == Const_TypeInvoceProvider.Almacenaje
                             && w.PP_InvoiceStatusID_FK != 1
                            && (w.InvoiceDate >= StartDate && w.InvoiceDate <= EndDate)))
                {
                    var pp = new PPInvoiceVM(item, prefixPO, CurrentPortalPURL, true); 
                    Result.Add(pp);
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo ExpWarHouse;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch (Exception e)
            { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Status, int? Currency, int? Provider, List<int> GroupId)
        {
            ICollection<PPInvoiceVM> Result = new List<PPInvoiceVM>();
            string prefixPO = "";
            ViewBag.Status = _IComboBox.GetStatusPPInvoice();
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            
            if (GroupId == null)
                GroupId = new List<int>();
            try
            {
                List<SelectListItem> Prov = new List<SelectListItem>();

                foreach (var item in _PPInvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                             && (w.InvoiceDate >= DateStart && w.InvoiceDate <= DateEnd)
                             && w.Cat_TypeInvoiceId_FK == Const_TypeInvoceProvider.Almacenaje
                             && (w.PP_InvoiceStatusID_FK == Status || Status == null)
                             && w.PP_InvoiceStatusID_FK!=1
                             && (w.Cat_CurrencyId_FK == Currency || Currency == null)
                             && (w.Cat_ProviderId_FK == Provider || Provider == null)
                             && (w.Provider.ProviderGroup.Any(s => GroupId.Contains(s.Cat_GroupId_FK)) || GroupId.Count() == 0)
                             ))
                {
                    var ppInv = new PPInvoiceVM(item, prefixPO, CurrentPortalPURL, true);
                   
                    Result.Add(ppInv);
                }
                 
            }
            catch (Exception E)
            { }

            return View(Result);
        }

        public ActionResult Create(int Id)
        {
            List<PPInvoceWarVM> WarehouseItem = new List<PPInvoceWarVM>(); 
            try
            {
                PPInvoice Inv = _PPInvoiceRepository.GetSingle(s => s.Id == Id);

                if (Inv == null)
                    return RedirectToAction("Index");

                DateTime StartDate = Inv.STARTWarehouseDate.Value.AddDays(1);
                DateTime EndDate = Inv.ENDWarehouseDate.Value.AddDays(1);

       

                WarehouseItem = _WarehouseItem_HistoricalRepository.FindBy(
                                w => w.WarehouseItem.WHS_WarehouseId_FK == Inv.WarehouseId_FK.Value
                             && (w.Created_Date >= StartDate && w.Created_Date <= EndDate))
                    .Select(s => new
                    { s.WarehouseItem.Cat_ArticleId_FK, 
                        s.PurchaseOrderId_FK, 
                        s.Total, 
                        Date= DbFunctions.TruncateTime(s.Created_Date),
                        s.PurchaseOrder.Folio,
                        s.WarehouseItem.Article.Name
                    })
                    .GroupBy(g=> new { g.Cat_ArticleId_FK,g.PurchaseOrderId_FK,g.Total})
                    .Select(s2=> new PPInvoceWarVM {
                        Date= s2.Max(m=> m.Date.Value),
                        POFolio = s2.Max(m => m.Folio)+"",
                        Article = s2.Max(m => m.Name),
                        CaT_ArticleId_FK = s2.Key.Cat_ArticleId_FK,
                        PO_PurchaseOrderId_FK = s2.Key.PurchaseOrderId_FK.Value,
                        Total = s2.Key.Total }).OrderBy(o=> new {o.CaT_ArticleId_FK, o.PO_PurchaseOrderId_FK, o.Date }).ToList();
             
                

                decimal InvoiceSubTotal = Inv.Amount - (Inv.PPTaxs.Sum(s => s.Total));

                PPInvoceWarVM Prev = new PPInvoceWarVM();
                foreach (var item in WarehouseItem)
                {
                    item.InvoiceSubTotal = InvoiceSubTotal;
                    item.PP_CN_InvoiceId_FK = Inv.Id;
                    if (Prev != null)
                    {
                        if (Prev.PO_PurchaseOrderId_FK == item.PO_PurchaseOrderId_FK && Prev.CaT_ArticleId_FK == item.CaT_ArticleId_FK)
                        {
                            item.Day = (item.Date- Prev.Date).Days;
                            item.KG_Day = item.Total * item.Day;
                            item.StartDate = Prev.Date;
                        }
                        else
                        {
                            item.Day = (item.Date.AddDays(1) - Inv.STARTWarehouseDate.Value).Days;
                            item.KG_Day = item.Total * item.Day;
                            item.StartDate = Inv.STARTWarehouseDate.Value;
                        }
                        Prev = item;
                    }
                    else
                    {
                        item.Day = (StartDate - item.Date).Days;
                        item.KG_Day = item.Total * item.Day;
                    }

                }

            }
            catch (Exception e)
            { }

            
            return View(WarehouseItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(int InvoiceId, decimal Expenses)
        {
            List<PPInvoceWarVM> WarehouseItem = new List<PPInvoceWarVM>();
            try
            {
                PPInvoice Inv = _PPInvoiceRepository.GetSingle(s => s.Id == InvoiceId);

                DateTime StartDate = Inv.STARTWarehouseDate.Value.AddDays(1);
                DateTime EndDate = Inv.ENDWarehouseDate.Value.AddDays(1);
                WarehouseItem = _WarehouseItem_HistoricalRepository.GetAll()
                    .Where(w => w.WarehouseItem.WHS_WarehouseId_FK == Inv.WarehouseId_FK.Value
                             && (w.Created_Date >= StartDate && w.Created_Date <= EndDate))
                    .Select(s => new
                    {
                        s.WarehouseItem.Cat_ArticleId_FK,
                        s.PurchaseOrderId_FK,
                        s.Total,
                        Date = DbFunctions.TruncateTime(s.Created_Date),
                        s.PurchaseOrder.Folio,
                        s.WarehouseItem.Article.Name
                    })
                    .GroupBy(g => new { g.Cat_ArticleId_FK, g.PurchaseOrderId_FK, g.Total })
                    .Select(s2 => new PPInvoceWarVM
                    {
                        Date = s2.Max(m => m.Date.Value),
                        POFolio = s2.Max(m => m.Folio) + "",
                        Article = s2.Max(m => m.Name),
                        CaT_ArticleId_FK = s2.Key.Cat_ArticleId_FK,
                        PO_PurchaseOrderId_FK = s2.Key.PurchaseOrderId_FK.Value,
                        Total = s2.Key.Total
                    }).OrderBy(o => new { o.CaT_ArticleId_FK, o.PO_PurchaseOrderId_FK, o.Date }).ToList();

                decimal InvoiceSubTotal = (Inv.Amount - (Inv.PPTaxs.Sum(s => s.Total))*Inv.Rate);

                PPInvoceWarVM Prev = new PPInvoceWarVM();
                foreach (var item in WarehouseItem)
                {
                    item.InvoiceSubTotal = InvoiceSubTotal;
                    item.PP_CN_InvoiceId_FK = Inv.Id;
                    if (Prev != null)
                    {
                        if (Prev.PO_PurchaseOrderId_FK == item.PO_PurchaseOrderId_FK && Prev.CaT_ArticleId_FK == item.CaT_ArticleId_FK)
                        {
                            item.Day = (item.Date - Prev.Date).Days;
                            item.KG_Day = item.Total * item.Day;
                            item.StartDate = Prev.Date;
                        }
                        else
                        {
                            item.Day = (item.Date.AddDays(1) - Inv.STARTWarehouseDate.Value).Days;
                            item.KG_Day = item.Total * item.Day;
                            item.StartDate = Inv.STARTWarehouseDate.Value;
                        }
                        Prev = item;
                    }
                    else
                    {
                        item.Day = (StartDate - item.Date).Days;
                        item.KG_Day = item.Total * item.Day;
                    }
                    PPInvoiceWAR War = new PPInvoiceWAR();
                    War.KG_Day = item.KG_Day;
                    War.PO_PurchaseOrderId_FK = item.PO_PurchaseOrderId_FK;
                    War.CaT_ArticleId_FK = item.CaT_ArticleId_FK;
                    War.Expense_Amount = Expenses;
                    War.Created_Date = DateTime.Now;
                    War.Created_User = CurrentUserId;
                    Inv.PPInvoiceWAR.Add(War);
                }
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View(WarehouseItem);
        }

        public ActionResult Detail(int Id)
        {
            List<PPInvoceWarVM> WarehouseItem = new List<PPInvoceWarVM>();
            try
            {
                PPInvoice Inv = _PPInvoiceRepository.GetSingle(s => s.Id == Id);

                DateTime StartDate = Inv.STARTWarehouseDate.Value.AddDays(1);
                DateTime EndDate = Inv.ENDWarehouseDate.Value.AddDays(1);
                WarehouseItem = _WarehouseItem_HistoricalRepository.GetAll()
                    .Where(w => w.WarehouseItem.WHS_WarehouseId_FK == Inv.WarehouseId_FK.Value
                             && (w.Created_Date >= StartDate && w.Created_Date <= EndDate))
                    .Select(s => new
                    {
                        s.WarehouseItem.Cat_ArticleId_FK,
                        s.PurchaseOrderId_FK,
                        s.Total,
                        Date = DbFunctions.TruncateTime(s.Created_Date),
                        s.PurchaseOrder.Folio,
                        s.WarehouseItem.Article.Name
                    })
                    .GroupBy(g => new { g.Cat_ArticleId_FK, g.PurchaseOrderId_FK, g.Total })
                    .Select(s2 => new PPInvoceWarVM
                    {
                        Date = s2.Max(m => m.Date.Value),
                        POFolio = s2.Max(m => m.Folio) + "",
                        Article = s2.Max(m => m.Name),
                        CaT_ArticleId_FK = s2.Key.Cat_ArticleId_FK,
                        PO_PurchaseOrderId_FK = s2.Key.PurchaseOrderId_FK.Value,
                        Total = s2.Key.Total
                    }).OrderBy(o => new { o.CaT_ArticleId_FK, o.PO_PurchaseOrderId_FK, o.Date }).ToList();

                decimal InvoiceSubTotal = Inv.Amount - (Inv.PPTaxs.Sum(s => s.Total));

                PPInvoceWarVM Prev = new PPInvoceWarVM();
                foreach (var item in WarehouseItem)
                {
                    item.InvoiceSubTotal = InvoiceSubTotal;
                    item.PP_CN_InvoiceId_FK = Inv.Id;
                    if (Prev != null)
                    {
                        if (Prev.PO_PurchaseOrderId_FK == item.PO_PurchaseOrderId_FK && Prev.CaT_ArticleId_FK == item.CaT_ArticleId_FK)
                        {
                            item.Day = (item.Date - Prev.Date).Days;
                            item.KG_Day = item.Total * item.Day;
                            item.StartDate = Prev.Date;
                        }
                        else
                        {
                            item.Day = (item.Date.AddDays(1) - Inv.STARTWarehouseDate.Value).Days;
                            item.KG_Day = item.Total * item.Day;
                            item.StartDate = Inv.STARTWarehouseDate.Value;
                        }
                        Prev = item;
                    }
                    else
                    {
                        item.Day = (StartDate - item.Date).Days;
                        item.KG_Day = item.Total * item.Day;
                    }

                }

            }
            catch (Exception e)
            { }

            return View(WarehouseItem);
        }
        public ActionResult SaveInfo(int PPInvoiceId, int WarehouseID, DateTime STARTWarehouseDate, DateTime ENDWarehouseDate)
        {
            try
            { 
                 
                PPInvoice PIN = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId, i => i.PPInvoiceStatus, i2 => i2.TypeInvoiceProvider);
                PIN.STARTWarehouseDate = STARTWarehouseDate;
                PIN.ENDWarehouseDate = ENDWarehouseDate;
                PIN.WarehouseId_FK = WarehouseID;
                PIN.Modified_Date = DateTime.Now;
                PIN.Modified_User = CurrentUserId;
                   
                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.Comments = "Asignación de Almacen";
                Newlog.PP_InvoiceStatusID_FK = 1;
                PIN.PPInvoiceHistorical.Add(Newlog);

                _PPInvoiceRepository.Edit(PIN);
                _unitOfWork.Commit();

                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult Report()
        { 
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime DateEnd = DateTime.Now;   
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            WarReportVM Result = new WarReportVM();
            List<PPInvoceWarReportVM> InvoceWarReport = new List<PPInvoceWarReportVM>();
            try
            {
                DateTime EndDates = DateEnd.AddDays(2);
                foreach (var WR in _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    PPInvoceWarReportVM WarehouseItem = new PPInvoceWarReportVM();
                    WarehouseItem.PPInvoceWarVM = _WarehouseItem_HistoricalRepository.GetAll()
                   .Where(w => w.WarehouseItem.WHS_WarehouseId_FK == WR.Id
                    && w.PurchaseOrderId_FK != null
                    && (w.Created_Date >= DateStart && w.Created_Date <= EndDates))
                   .Select(s => new
                   {
                       s.Total,
                       Date = DbFunctions.TruncateTime(s.Created_Date),
                       s.WarehouseItem.WHS_WarehouseId_FK
                   })
                   .GroupBy(g => new { g.Date, g.WHS_WarehouseId_FK })
                   .Select(s2 => new PPInvoceWarVM
                   {
                       Date = s2.Max(m => m.Date.Value),
                       POFolio = "",
                       Article = "",
                       CaT_ArticleId_FK = 0,
                       PO_PurchaseOrderId_FK = 0,
                       Total = s2.Sum(m => m.Total)
                   }).OrderBy(o => new { o.Date }).ToList();
                    foreach (var item in WarehouseItem.PPInvoceWarVM)
                    {
                        item.Date = item.Date.AddDays(-1);
                    }
                    WarehouseItem.Warhouse = WR.Name;
                    WarehouseItem.Expenses = WR.Expense == null ? 0 : WR.Expense.Value;
                    InvoceWarReport.Add(WarehouseItem);
                }
                Result.DateEnd = DateEnd;
                Result.DateStart = DateStart;
                Result.PPInvoceWarReportVM = InvoceWarReport;
                Result.DateRange = new List<WarReportDateVM>();
                DateTime DateNext = DateStart;
                while (DateNext <= DateEnd)
                {
                    bool exist = _WarehouseItem_HistoricalRepository.GetAll()
                        .Any(a => a.Year == DateNext.Year
                        && a.Month == DateNext.Month
                        && a.Day == DateNext.Day
                        && a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                    Result.DateRange.Add(new WarReportDateVM { DateStart = DateNext, ExistInventory = DateNext.Date < DateTime.Now.Date ? exist : true });
                    DateNext = DateNext.AddDays(1);
                }

                foreach (var date in Result.DateRange.Where(w => w.ExistInventory == false))
                {
                    foreach (var r in Result.PPInvoceWarReportVM)
                    {
                        DateTime datelast = date.DateStart.AddDays(-1);
                        List<PPInvoceWarVM> PPInvoceWarVM = new List<PPInvoceWarVM>();
                        foreach (var item in r.PPInvoceWarVM.Where(w => w.Date == datelast))
                        {
                            var additem = new PPInvoceWarVM
                            {
                                Date = date.DateStart,
                                POFolio = "",
                                Article = "",
                                CaT_ArticleId_FK = 0,
                                PO_PurchaseOrderId_FK = 0,
                                Total = item.Total
                            };
                            PPInvoceWarVM.Add(additem);
                        }
                        r.PPInvoceWarVM.AddRange(PPInvoceWarVM);
                    }
                }
            }
            catch (Exception e)
            { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Report(DateTime DateStart, DateTime DateEnd )
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            WarReportVM Result = new WarReportVM();
            List<PPInvoceWarReportVM> InvoceWarReport = new List<PPInvoceWarReportVM>();
            try
            {
                DateTime EndDates = DateEnd.AddDays(2);
                foreach (var WR in _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    PPInvoceWarReportVM WarehouseItem = new PPInvoceWarReportVM();
                    WarehouseItem.PPInvoceWarVM = _WarehouseItem_HistoricalRepository.GetAll()
                   .Where(w => w.WarehouseItem.WHS_WarehouseId_FK == WR.Id
                    && w.PurchaseOrderId_FK != null
                    && (w.Created_Date >= DateStart && w.Created_Date <= EndDates))
                   .Select(s => new
                   { 
                       s.Total,
                       Date = DbFunctions.TruncateTime(s.Created_Date),
                       s.WarehouseItem.WHS_WarehouseId_FK
                   })
                   .GroupBy(g => new { g.Date, g.WHS_WarehouseId_FK })
                   .Select(s2 => new PPInvoceWarVM
                   {
                       Date = s2.Max(m => m.Date.Value),
                       POFolio = "",
                       Article = "",
                       CaT_ArticleId_FK = 0,
                       PO_PurchaseOrderId_FK = 0,
                       Total = s2.Sum(m=> m.Total)
                   }).OrderBy(o => new { o.Date }).ToList();
                    foreach (var item in WarehouseItem.PPInvoceWarVM)
                    { 
                        item.Date = item.Date.AddDays(-1); 
                    }
                    WarehouseItem.Warhouse = WR.Name;
                    WarehouseItem.Expenses = WR.Expense == null ? 0 : WR.Expense.Value;
                    InvoceWarReport.Add(WarehouseItem);
                }
                Result.DateEnd = DateEnd;
                Result.DateStart = DateStart;
                Result.PPInvoceWarReportVM = InvoceWarReport;
                Result.DateRange = new List<WarReportDateVM>();
                DateTime DateNext = DateStart;
                while (DateNext <= DateEnd)
                {
                    bool exist = _WarehouseItem_HistoricalRepository.GetAll()
                        .Any(a => a.Year == DateNext.Year 
                        && a.Month == DateNext.Month 
                        && a.Day == DateNext.Day
                        && a.WarehouseItem.Warehouse.Cat_CompanyId_FK== CurrentCompanyId);

                    Result.DateRange.Add(new WarReportDateVM { DateStart = DateNext, ExistInventory = DateNext.Date < DateTime.Now.Date ? exist : true });
                    DateNext = DateNext.AddDays(1);
                }

                foreach (var date in Result.DateRange.Where(w => w.ExistInventory == false))
                {
                    foreach (var r in Result.PPInvoceWarReportVM)
                    {
                        DateTime datelast = date.DateStart.AddDays(-1);
                        List<PPInvoceWarVM> PPInvoceWarVM = new List<PPInvoceWarVM>();
                        foreach (var item in r.PPInvoceWarVM.Where(w => w.Date == datelast))
                        {
                            var additem = new PPInvoceWarVM
                            {
                                Date = date.DateStart,
                                POFolio = "",
                                Article = "",
                                CaT_ArticleId_FK = 0,
                                PO_PurchaseOrderId_FK = 0,
                                Total = item.Total
                            };
                            PPInvoceWarVM.Add(additem);
                        }
                        r.PPInvoceWarVM.AddRange(PPInvoceWarVM);
                    }
                }

            }
            catch (Exception e)
            { }

            return View(Result);
        }
    }
}