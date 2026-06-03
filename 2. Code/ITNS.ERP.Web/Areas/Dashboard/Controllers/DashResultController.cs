using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Dashboard.DashResult;
using ITNS.ERP.Web.ViewModels.Dashboard.Inventory;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Security;
using System.Transactions;
using System.Web.Mvc; 

namespace ITNS.ERP.Web.Areas.Dashboard.Controllers
{
    public class DashResultController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItem;
        private readonly IEntityBaseRepository<Kpi_BranchExpense> _Kpi_BranchExpense;
        private readonly IEntityBaseRepository<Warehouse> _Warehouse;
        private readonly IEntityBaseRepository<TypeInvoiceProvider> _TypeInvoiceProvider;
        private readonly IEntityBaseRepository<PPInvoiceBranch> _PPInvoiceBranch;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_Historical;
        private readonly IEntityBaseRepository<PurchaseOrderItem> _PurchaseOrderItem;
        private readonly IEntityBaseRepository<BankTransactionBranch> _BankTransactionBranch;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItems;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransaction;
        private readonly IEntityBaseRepository<Kpi_EDR_Log> _Kpi_EDR_Log;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public DashResultController(
            IEntityBaseRepository<Kpi_BranchExpense> Kpi_BranchExpense,
            IEntityBaseRepository<CFDI_InvoiceItem> CFDI_InvoiceItem,
            IEntityBaseRepository<Warehouse> Warehouse,
            IEntityBaseRepository<TypeInvoiceProvider> TypeInvoiceProvider,
            IEntityBaseRepository<PPInvoiceBranch> PPInvoiceBranch,
            IEntityBaseRepository<PurchaseOrderItem> PurchaseOrderItem,
            IEntityBaseRepository<BankTransactionBranch> BankTransactionBranch,
            IEntityBaseRepository<Warehouse_Historical> Warehouse_Historical,
            IEntityBaseRepository<SA_POSItems> SA_POSItems,
            IEntityBaseRepository<BankTransaction> BankTransaction,
            IEntityBaseRepository<Kpi_EDR_Log> Kpi_EDR_Log,
            IUnitOfWork unitOfWork,
            IComboBox IComboBox
            ) : base(unitOfWork)
        {
            _Kpi_BranchExpense = Kpi_BranchExpense;
            _CFDI_InvoiceItem = CFDI_InvoiceItem;
            _PurchaseOrderItem = PurchaseOrderItem;
            _Warehouse = Warehouse;
            _TypeInvoiceProvider = TypeInvoiceProvider;
            _PPInvoiceBranch = PPInvoiceBranch;
            _Warehouse_Historical = Warehouse_Historical;
            _BankTransactionBranch = BankTransactionBranch;
            _BankTransaction = BankTransaction;
            _SA_POSItems = SA_POSItems;
            _Kpi_EDR_Log = Kpi_EDR_Log;
            _IComboBox = IComboBox;
        }
        #endregion

        public ActionResult Index()
        {
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.EDR_Admin = User.IsInRole("EDR_Admin");
            ViewBag.Meses = new List<string>();  
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true); 
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);
            List<SelectListItem> type = new List<SelectListItem>();
            type.Add(new SelectListItem { Text = "INGRESO", Value = "1" });
            type.Add(new SelectListItem { Text = "COSTO", Value = "2" });
            ViewBag.Type = type;

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Zone, int? Division, int? Plaza, int? Warehouse, int? State)
        {

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.EDR_Admin = User.IsInRole("EDR_Admin");
            ViewBag.Meses = new List<string>();
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);
            List<SelectListItem> type = new List<SelectListItem>();
            type.Add(new SelectListItem { Text = "INGRESO", Value = "1" });
            type.Add(new SelectListItem { Text = "COSTO", Value = "2" });
            ViewBag.Type = type;

            Stopwatch Timers = new Stopwatch();
            List<DashResultVM> Result = new List<DashResultVM>();
            List<ReportLevel> Niveles = new List<ReportLevel>();  
            DateTime StartDate = new DateTime(DateStart.Year, DateStart.Month, 1);
            Timers.Start();
            try
            {
                List<string> CodeW = new List<string>();
                CodeW = _Warehouse.GetAll().Where(s =>
                    (s.Id == Warehouse || Warehouse == null)
                    && (s.Cat_ZoneId_FK == Zone || Zone == null)
                    && (s.Cat_DivisionId_FK == Division || Division == null)
                    && (s.Cat_PlazaId_FK == Plaza || Plaza == null)
                    && (s.City.Cat_StateId_FK == State || State == null)
                    && s.BranchType.Code != "1" 
                    && s.NoEDR==false
                    ).Select(e => e.Code).Distinct().ToList();


                List<Warehouse> Branch = new List<Warehouse>();
                Branch = _Warehouse.GetAll().Where(s =>
                      s.Cat_CompanyId_FK == 1
                    && (s.Id == Warehouse || Warehouse == null)
                    && (s.Cat_ZoneId_FK == Zone || Zone == null)
                    && (s.Cat_DivisionId_FK == Division || Division == null)
                    && (s.Cat_PlazaId_FK == Plaza || Plaza == null)
                    && s.NoEDR == false
                    ).ToList();

                DataTable dT = new DataTable();
                DateTime EndDate = DateEnd.AddDays(1).AddMinutes(-1);
                var list = _Kpi_EDR_Log.GetAll().Where(w => w.Date_MY >= StartDate && w.Date_MY <= EndDate
                        && CodeW.Contains(w.Branch.Code) && w.Branch.NoEDR == false).OrderBy(o=> o.Date_MY);
                foreach (var r in list)
                {
                    string Expense1 = "";
                    string Expense2 = "";
                    int Expenseid = 0;
                    if (r.TypeInvoiceProvider != null)
                    {
                        var expense = r.TypeInvoiceProvider.Name.Split('|');
                        Expenseid = r.Cat_TypeInvoiceProviderId_FK.Value;
                        if (expense.Count() == 2)
                        {
                            Expense1 = expense[0];
                            Expense2 = expense[1];
                        }
                    }
                    Result.Add(new DashResultVM
                    {
                        CompanyId = r.CompanyId_FK,
                        BranchId = r.Branch.Id,
                        type = r.TypeEDR,
                        Company = r.Company.Name,
                        Branch = r.Branch.Code + " " + r.Branch.Name,
                        typeName = r.TypeEDR == 1 ? "1-INGRESO" : r.TypeEDR == 2 ? "2-COSTO" : "3-GASTO",
                        Mes = ConstName.GetMount(r.Date_MY.Month),
                        TypeSale = r.TypeEDR == 3 ? Expense2 : (r.TypeEDR == 1 && r.RetailTypeSale == null ? "Manual" : r.RetailTypeSale != null ? r.RetailTypeSale.Name : ""),
                        Group2Id = r.SubGroup != null ? r.SubGroup.Id :Expenseid,
                        Group = (r.SubGroup != null ? r.SubGroup.Group.Name : "") + Expense1,
                        Group2 = (r.SubGroup != null ? r.SubGroup.Name : "") + Expense2,
                        Total = r.Total,
                        TotalAV = r.TotalAV,
                        TotalOC = r.TotalOC,
                        Qty = r.Quantity == null ? 0 : r.Quantity.Value,
                    }) ;
                }
                ViewBag.Meses = Result.Select(s => s.Mes).Distinct().ToList();
                if (User.IsInRole("EDR_Admin"))
                {
                    Niveles = Result
                                .GroupBy(r => r.Company)
                                .Select(companyGroup =>
                                {
                                    var branches = companyGroup.GroupBy(r => r.Branch)
                                        .Select(branchGroup =>
                                        {
                                            var types = branchGroup.GroupBy(r => r.typeName)
                                                .Select(typeGroup =>
                                                {
                                                    var groups = typeGroup.GroupBy(r => r.Group)
                                                        .Select(groupGroup =>
                                                        {
                                                            var typeSales = groupGroup.GroupBy(r => r.TypeSale)
                                                                .Select(typeSaleGroup => new TypeSaleLevel
                                                                {
                                                                    TypeSaleId = typeSaleGroup.Max(s=> s.TypeSaleId),
                                                                    TypeSale = typeSaleGroup.Key,
                                                                    MonthlyTotals = typeSaleGroup
                                                                        .GroupBy(x => x.Mes)
                                                                        .Select(m => new MonthData
                                                                        {
                                                                            Mes = m.Key,
                                                                            Qty = m.Sum(x => x.Qty),
                                                                            Total = m.Sum(x => x.Total),
                                                                            TotalAV = m.Sum(x => x.TotalAV),
                                                                            TotalOC = m.Sum(x => x.TotalOC)
                                                                        }).ToList()
                                                                }).ToList();

                                                            return new GroupLevel
                                                            { 
                                                                GroupId = groupGroup.Max(s=> s.Group2Id),
                                                                Group = groupGroup.Key,
                                                                TypeSales = typeSales,
                                                                MonthlyTotals = typeSales
                                                                    .SelectMany(ts => ts.MonthlyTotals)
                                                                    .GroupBy(m => m.Mes)
                                                                    .Select(g => new MonthData
                                                                    {
                                                                        Mes = g.Key,
                                                                        Qty = g.Sum(x => x.Qty),
                                                                        Total = g.Sum(x => x.Total),
                                                                        TotalAV = g.Sum(x => x.TotalAV),
                                                                        TotalOC = g.Sum(x => x.TotalOC)
                                                                    }).ToList()
                                                            };
                                                        }).ToList();

                                                    return new TypeLevel
                                                    {
                                                        TypeNameId = typeGroup.Max(s=> s.type),
                                                        TypeName = typeGroup.Key,
                                                        Groups = groups,
                                                        MonthlyTotals = groups
                                                            .SelectMany(g => g.MonthlyTotals)
                                                            .GroupBy(m => m.Mes)
                                                            .Select(g => new MonthData
                                                            {
                                                                Mes = g.Key,
                                                                Qty = g.Sum(x => x.Qty),
                                                                Total = g.Sum(x => x.Total),
                                                                TotalAV = g.Sum(x => x.TotalAV),
                                                                TotalOC = g.Sum(x => x.TotalOC)
                                                            }).ToList()
                                                    };
                                                }).ToList();

                                            return new BranchLevel
                                            {
                                                BranchId = branchGroup.Max(s=> s.BranchId),
                                                Branch = branchGroup.Key,
                                                Types = types,
                                                MonthlyTotals = types
                                                    .SelectMany(t => t.MonthlyTotals)
                                                    .GroupBy(m => m.Mes)
                                                    .Select(g => new MonthData
                                                    {
                                                        Mes = g.Key,
                                                        Qty = g.Sum(x => x.Qty),
                                                        Total = g.Sum(x => x.Total),
                                                        TotalAV = g.Sum(x => x.TotalAV),
                                                        TotalOC = g.Sum(x => x.TotalOC)
                                                    }).ToList()
                                            };
                                        }).ToList();

                                    return new ReportLevel
                                    {
                                        CompanyId = companyGroup.Max(s=> s.CompanyId),
                                        Company = companyGroup.Key,
                                        Branches = branches,
                                        MonthlyTotals = branches
                                            .SelectMany(b => b.MonthlyTotals)
                                            .GroupBy(m => m.Mes)
                                            .Select(g => new MonthData
                                            {
                                                Mes = g.Key,
                                                Qty = g.Sum(x => x.Qty),
                                                Total = g.Sum(x => x.Total),
                                                TotalAV = g.Sum(x => x.TotalAV),
                                                TotalOC = g.Sum(x => x.TotalOC)
                                            }).ToList()
                                    };
                                }).ToList();
                }
                else
                {
                    Niveles = Result
                                .GroupBy(r => r.Branch)
                                .Select(branchGroup =>
                                {
                                    var types = branchGroup.GroupBy(r => r.typeName)
                                        .Select(typeGroup =>
                                        {
                                             var groups = typeGroup.GroupBy(r => r.Group)
                                                .Select(groupGroup =>
                                                {
                                                 
                                                            var typeSales = groupGroup.GroupBy(r => r.TypeSale)
                                                                .Select(typeSaleGroup => new GroupLevel
                                                                {
                                                                    Group = typeSaleGroup.Key,
                                                                    MonthlyTotals = typeSaleGroup
                                                                        .GroupBy(x => x.Mes)
                                                                        .Select(m => new MonthData
                                                                        {
                                                                            Mes = m.Key,
                                                                            Qty = m.Sum(x => x.Qty),
                                                                            Total = m.Sum(x => x.Total),
                                                                            TotalAV = m.Sum(x => x.TotalAV),
                                                                            TotalOC = m.Sum(x => x.TotalOC)
                                                                        }).ToList()
                                                                }).ToList(); 

                                                    return new TypeLevel
                                                    {
                                                        TypeNameId = groupGroup.Max(s=> s.type),
                                                        TypeName = groupGroup.Key,
                                                        Groups = typeSales,
                                                        MonthlyTotals = typeSales
                                                            .SelectMany(g => g.MonthlyTotals)
                                                            .GroupBy(m => m.Mes)
                                                            .Select(g => new MonthData
                                                            {
                                                                Mes = g.Key,
                                                                Qty = g.Sum(x => x.Qty),
                                                                Total = g.Sum(x => x.Total),
                                                                TotalAV = g.Sum(x => x.TotalAV),
                                                                TotalOC = g.Sum(x => x.TotalOC)
                                                            }).ToList()
                                                    };
                                                }).ToList();

                                            return new BranchLevel
                                            {
                                                Branch = typeGroup.Key,
                                                Types = groups,
                                                MonthlyTotals = groups
                                                    .SelectMany(t => t.MonthlyTotals)
                                                    .GroupBy(m => m.Mes)
                                                    .Select(g => new MonthData
                                                    {
                                                        Mes = g.Key,
                                                        Qty = g.Sum(x => x.Qty),
                                                        Total = g.Sum(x => x.Total),
                                                        TotalAV = g.Sum(x => x.TotalAV),
                                                        TotalOC = g.Sum(x => x.TotalOC)
                                                    }).ToList()
                                            };
                                        }).ToList();

                                    return new ReportLevel
                                    {
                                        Company = branchGroup.Key,
                                        Branches = types,
                                        MonthlyTotals = types
                                            .SelectMany(b => b.MonthlyTotals)
                                            .GroupBy(m => m.Mes)
                                            .Select(g => new MonthData
                                            {
                                                Mes = g.Key,
                                                Qty = g.Sum(x => x.Qty),
                                                Total = g.Sum(x => x.Total),
                                                TotalAV = g.Sum(x => x.TotalAV),
                                                TotalOC = g.Sum(x => x.TotalOC)
                                            }).ToList()
                                    };
                                }).ToList();

                }  
                Timers.Stop(); 
            }
            catch (Exception e)
            {
            }
            return View(Niveles);
        }


        public ActionResult GetData(DateTime DateStart, DateTime DateEnd, int? Zone, int? Division, int? Plaza, int? Warehouse, int? State)
        {

            Stopwatch Timers = new Stopwatch();
            Timers.Start();
            DateTime StartDate = new DateTime(DateStart.Year, DateStart.Month, 1);
            try
            {
                List<string> CodeW = new List<string>();
                CodeW = _Warehouse.GetAll().Where(s =>
                    (s.Id == Warehouse || Warehouse == null)
                    && (s.Cat_ZoneId_FK == Zone || Zone == null)
                    && (s.Cat_DivisionId_FK == Division || Division == null)
                    && (s.Cat_PlazaId_FK == Plaza || Plaza == null)
                    && (s.City.Cat_StateId_FK == State || State == null)

                    && s.NoEDR == false
                    ).Select(e => e.Code).Distinct().ToList();


                List<Warehouse> Branch = new List<Warehouse>();
                Branch = _Warehouse.GetAll().Where(s =>
                      s.Cat_CompanyId_FK == 1
                    && (s.Id == Warehouse || Warehouse == null)
                    && (s.Cat_ZoneId_FK == Zone || Zone == null)
                    && (s.Cat_DivisionId_FK == Division || Division == null)
                    && (s.Cat_PlazaId_FK == Plaza || Plaza == null)
                    && s.NoEDR == false
                    ).ToList();

                DataTable dT = new DataTable();
                DateTime EndDate = DateEnd.AddDays(1).AddMinutes(-1);

                dT.Columns.Add("Compania", typeof(string));
                dT.Columns.Add("Sucursal", typeof(string));
                dT.Columns.Add("Tipo", typeof(string));
                dT.Columns.Add("Mes", typeof(string));
                dT.Columns.Add("Division", typeof(string));
                dT.Columns.Add("Estado", typeof(string));
                dT.Columns.Add("Ciudad", typeof(string));
                dT.Columns.Add("Activo", typeof(string));
                dT.Columns.Add("Tipo Venta", typeof(string));
                dT.Columns.Add("Grupo1", typeof(string));
                dT.Columns.Add("Grupo2", typeof(string));
                dT.Columns.Add("Grupo3", typeof(string));
                dT.Columns.Add("Suma de FLUJO DE EFECTIVO (Compra)", typeof(decimal));
                dT.Columns.Add("Suma de FLUJO DE EFECTIVO (Costo Promedio)", typeof(decimal));
                dT.Columns.Add("Suma de FLUJO DE EFECTIVO (Ultima Compra)", typeof(decimal));
                dT.Columns.Add("Suma de PZ", typeof(decimal));

                for (int i = 0; i < dT.Columns.Count; i++)
                    dT.Columns[i].AllowDBNull = true;

                List<DashResultVM> Result = new List<DashResultVM>();
                List<Kpi_EDR_Log> list = _Kpi_EDR_Log.GetAll().Where(w => w.Date_MY >= StartDate && w.Date_MY <= EndDate
                    && CodeW.Contains(w.Branch.Code) && w.Branch.NoEDR==false).ToList();

                foreach (var r in list)
                {
                    string Expense1 = "";
                    string Expense2 = "";
                    if (r.TypeInvoiceProvider != null)
                    {
                        var expense = r.TypeInvoiceProvider.Name.Split('|');
                        if (expense.Count() == 2)
                        {
                            Expense1 = expense[0];
                            Expense2 = expense[1];
                        }
                    }
                    dT.Rows.Add( 
                        r.Company.Name,
                        r.Branch.Code + " " + r.Branch.Name,
                         r.TypeEDR == 1 ? "1-INGRESO" : r.TypeEDR == 2 ? "2-COSTO" : "3-GASTO",
                          ConstName.GetMount(r.Date_MY.Month ) ,
                         !Branch.Any(s => s.Code == r.Branch.Code) ? "" : Branch.Single(s => s.Code == r.Branch.Code).Division.Name,
                         !Branch.Any(s => s.Code == r.Branch.Code) ? "" : Branch.Single(s => s.Code == r.Branch.Code).City.State.Name,
                        !Branch.Any(s => s.Code == r.Branch.Code) ? "" : Branch.Single(s => s.Code == r.Branch.Code).City.Name,
                         !Branch.Any(s => s.Code == r.Branch.Code) ? "" : Branch.Single(s => s.Code == r.Branch.Code).Active == true ? "Activo" : "Inactivo",
                         r.TypeEDR == 3? Expense2: r.TypeEDR == 1 && r.RetailTypeSale == null ? "Manual" : r.RetailTypeSale != null ? r.RetailTypeSale.Name : "",
                         (r.SubGroup != null ? r.SubGroup.Group.Name : "") + Expense1,
                         (r.SubGroup != null ? r.SubGroup.Name : "") + Expense2,
                         r.ThirdGroup != null ? r.ThirdGroup.Name : "",
                         r.Total,
                         r.TotalAV,
                         r.TotalOC,
                         r.Quantity == null ? 0 : r.Quantity.Value 
                    );
                }

                //Result.ForEach(f =>
                //      dT.Rows.Add(
                //           f.Company
                //          , f.Branch
                //          , f.type
                //          , f.Mes
                //          , !Branch.Any(s => s.Code == f.BranchCode) ? "" : Branch.Single(s => s.Code == f.BranchCode).Division.Name
                //          , !Branch.Any(s => s.Code == f.BranchCode) ? "" : Branch.Single(s => s.Code == f.BranchCode).City.State.Name
                //          , !Branch.Any(s => s.Code == f.BranchCode) ? "" : Branch.Single(s => s.Code == f.BranchCode).City.Name
                //          , !Branch.Any(s => s.Code == f.BranchCode) ? "" : Branch.Single(s => s.Code == f.BranchCode).Active == true ? "Activo" : "Inactivo"
                //          , f.TypeSale
                //          , f.Group + f.Expense1
                //          , f.Group2 + f.Expense2
                //          , f.Group3
                //          , f.Total
                //          , f.TotalAV
                //          , f.TotalOC
                //          , f.Qty));

                string FileName = string.Format("{0}_{1}_{2}", Resource.State + " " + Resource.Result, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(dT, FileName, true);
                Timers.Stop();
                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));


            }
            catch (Exception e)
            {
                return Content(Resource.AnUnexpectedError);
            }
        }
         
        public ActionResult SaveLog(DateTime DateStartSave)
        {

            DateTime StartDate = new DateTime(DateStartSave.Year, DateStartSave.Month, 1);
            DateTime EndDate = StartDate.AddMonths(1).AddMinutes(-1);
            Stopwatch Timers = new Stopwatch();
            List<Kpi_EDR_Log> ERD = new List<Kpi_EDR_Log>();
            Timers.Start();
            try
            {

                if (_Kpi_EDR_Log.GetAll().Any(a => a.Date_MY == StartDate))
                {
                    var Data = _Kpi_EDR_Log.GetAll().Where(a => a.Date_MY == StartDate && a.Modified_User==null);
                    _Kpi_EDR_Log.RemoveRange(Data);
                    _unitOfWork.Commit();
                }
                List<string> CodeW = new List<string>();
                CodeW = _Warehouse.GetAll().Where(w=> w.NoEDR==false).Select(e => e.Code).Distinct().ToList();

                List<int> CompanyId = new List<int>();
                CompanyId.Add(1);
                CompanyId.Add(2);
                CompanyId.Add(3);

                List<Warehouse> Branch = new List<Warehouse>();
                Branch = _Warehouse.GetAll().Where(s =>
                      s.Cat_CompanyId_FK == 1
                    && s.NoEDR == false
                    ).ToList();

                List<DashResultVM> Result = new List<DashResultVM>();

                List<DashResultVM> Ingreso = new List<DashResultVM>();

                Ingreso.AddRange(_SA_POSItems.GetAll().Where(w =>
                        w.Created_Date >= StartDate
                        && w.Created_Date < EndDate
                        && CodeW.Contains(w.SA_POS.Warehouse.Code)
                        && CompanyId.Contains(w.SA_POS.Cat_CompanyId_FK)
                        && w.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado
                        && w.Article.SubGroup.Group.Result == true)
                    .Include(i => i.SA_POS.Warehouse)
                    .Select(s => new DashResultVM
                    {
                        CompanyId = s.Article.Company.Id,
                        BranchId = s.SA_POS.Warehouse.Id,
                        BranchCode = s.SA_POS.Warehouse.Code,
                        type = 1,
                        Mes = s.Created_Date.Month + "",
                        ArtcileId = s.Cat_ItemId_FK,
                        Unitcost = s.SA_POSItemsLot.Count == 0 ? s.UnitPrice : s.SA_POSItemsLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.UnitCost,
                        UnitcostOC = s.Article.OCCost,
                        AverageCost = s.Article.AverageCost,
                        TypeSale = s.SA_POS.RetailTypeSale.Name,
                        TypeSaleId = s.SA_POS.RetailTypeSale.Id,
                        ItsAPayment = s.SA_POS.RetailTypeSale.ItsAPayment,
                        Group = s.Article.SubGroup != null ? s.Article.SubGroup.Group.Name : "",
                        Group2 = s.Article.SubGroup != null ? s.Article.SubGroup.Name : "",
                        Group3 = s.Article.ThirdGroup != null ? s.Article.ThirdGroup.Name : "",
                        Group2Id = s.Article.Cat_SubgroupId_FK,
                        Group3Id = s.Article.Cat_ThirdGroupId_FK,
                        Qty = s.Quantity,
                        Total = s.Quantity * (s.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? s.UnitPrice : s.UnitPrice / (1 + (s.SA_POS.Warehouse.ValueTaxes.Value / 100))),
                        TotalAV = s.Quantity * (s.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? s.UnitPrice : s.UnitPrice / (1 + (s.SA_POS.Warehouse.ValueTaxes.Value / 100))),
                        TotalOC = s.Quantity * (s.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? s.UnitPrice : s.UnitPrice / (1 + (s.SA_POS.Warehouse.ValueTaxes.Value / 100))),
                        Totalpayjoy = s.Quantity * ((s.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? s.UnitPrice : s.UnitPrice / (1 + (s.SA_POS.Warehouse.ValueTaxes.Value / 100))) * (decimal).98)

                    }).ToList());


                Ingreso.AddRange(_CFDI_InvoiceItem.GetAll().Where(w =>
                        w.Created_Date >= StartDate
                        && w.Created_Date < EndDate
                        && CodeW.Contains(w.SaleItem.Sale.Warehouse.Code)
                        && CompanyId.Contains(w.Invoice.Cat_CompanyId_FK)
                        && w.Invoice.Cat_SAT_TypeDocumentId_FK == 1
                        && w.Invoice.Cat_TypeInvoiceId_FK == 1
                        && w.Pil_PickingItemId_FK != null
                        && w.Invoice.InvoiceStatusId_FK != 9
                        && w.Invoice.InvoiceStatusId_FK != 10
                        && w.Article.SubGroup.Group.Result == true
                        )
                    .Include(i => i.SaleItem.Sale.Warehouse)
                    .Include(i => i.PickingListItem.PickingListItemLot.Select(s => s.Warehouse_LotItem))
                    .Select(s => new DashResultVM
                    {
                        CompanyId = s.Article.Company.Id,
                        BranchId = s.SaleItem.Sale.Warehouse.Id,
                        BranchCode = s.SaleItem.Sale.Warehouse.Code,
                        type = 1,
                        Mes = s.Created_Date.Month + "",
                        ArtcileId = s.Cat_ArticleId_FK,
                        Unitcost = s.PickingListItem.PickingListItemLot.Count == 0 ? s.UnitPrice : s.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.UnitCost,
                        UnitcostOC = s.Article.OCCost,
                        AverageCost = s.Article.AverageCost,
                        TypeSale = "MAYOREO",
                        ItsAPayment = false,
                        Group = s.Article.SubGroup != null ? s.Article.SubGroup.Group.Name : "",
                        Group2 = s.Article.SubGroup != null ? s.Article.SubGroup.Name : "",
                        Group3 = s.Article.ThirdGroup != null ? s.Article.ThirdGroup.Name : "",
                        Group2Id = s.Article.Cat_SubgroupId_FK,
                        Group3Id = s.Article.Cat_ThirdGroupId_FK,
                        Qty = s.Quantity,
                        Total = s.Quantity * (s.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? s.UnitPrice : s.UnitPrice / (1 + (s.SaleItem.Sale.Warehouse.ValueTaxes.Value / 100))),
                        TotalAV = s.Quantity * (s.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? s.UnitPrice : s.UnitPrice / (1 + (s.SaleItem.Sale.Warehouse.ValueTaxes.Value / 100))),
                        TotalOC = s.Quantity * (s.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? s.UnitPrice : s.UnitPrice / (1 + (s.SaleItem.Sale.Warehouse.ValueTaxes.Value / 100))),
                        Totalpayjoy = s.Quantity * ((s.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? s.UnitPrice : s.UnitPrice / (1 + (s.SaleItem.Sale.Warehouse.ValueTaxes.Value / 100))) * (decimal).98)

                    }).ToList());

                var Egreso = Ingreso.Select(s => new DashResultVM
                {
                    CompanyId = s.CompanyId,
                    BranchId = s.BranchId,
                    BranchCode = s.BranchCode,
                    Mes = s.Mes,
                    type = 2,
                    Group = s.Group,
                    TypeSale = s.TypeSale,
                    Group2 = s.Group2,
                    Group3 = s.Group3,
                    TypeSaleId = s.TypeSaleId,
                    Group2Id = s.Group2Id,
                    Group3Id = s.Group3Id,
                    Qty = s.Qty,
                    Total = -1 * (s.ItsAPayment == false ?
                        s.Qty * s.Unitcost : s.Totalpayjoy),
                    TotalAV = -1 * (s.ItsAPayment == false ?
                        s.Qty * (s.AverageCost == 0 ? s.Unitcost : s.AverageCost) : s.Totalpayjoy),
                    TotalOC = -1 * (s.ItsAPayment == false ?
                        s.Qty * (s.UnitcostOC == 0 ? s.Unitcost : s.UnitcostOC) : s.Totalpayjoy)
                }).ToList();

                Result.AddRange(Ingreso);
                Result.AddRange(Egreso);

                //_BankTransaction.GetAll().Where(w => w.Date_Bank.Value >= StartDate && w.Date_Bank.Value <= EndDate
                //&& w.Bank_File.Any(f => f.BankTransactionBranch.Count() == 0));


                Result.AddRange(_PPInvoiceBranch.GetAll().ToList()
                     .Where(w => CodeW.Contains(w.Branch.Code)
                     && (w.PPInvoice.TypeInvoiceProvider != null)
                     && CompanyId.Contains(w.PPInvoice.Cat_CompanyId_FK)
                     && (w.PPInvoice.TypeInvoiceProvider?.NoEDR == false)
                     && w.PPInvoice.PPTransactionInvoice.Count() != 0
                     && (w.PPInvoice.PPTransactionInvoice.Any(a => a.BankTransaction.Date_Bank.Value >= StartDate && a.BankTransaction.Date_Bank.Value <= EndDate))
                     && (w.PPInvoice.PPTransactionInvoice.Any(a => a.BankTransaction.Bank_File.Any(f => f.BankTransactionBranch.Count() == 0)))
                     )
                     .Select(s => new DashResultVM(s, StartDate, EndDate)));


                Result.AddRange(_BankTransactionBranch.GetAll().Where(w =>
                w.Bank_File.BankTransaction.Date_Bank.Value >= StartDate && w.Bank_File.BankTransaction.Date_Bank.Value <= EndDate
                && CodeW.Contains(w.Branch.Code)
                && CompanyId.Contains(w.Branch.Cat_CompanyId_FK)
                && w.Bank_File.TypeInvoiceProvider.NoEDR == false
                && (w.Bank_File.BankTransaction.StatusEX == Model.System.enums.Bank.StatusTransaction.Authorized ||
                    w.Bank_File.BankTransaction.StatusEX == Model.System.enums.Bank.StatusTransaction.Deposit)
                ).ToList().Select(s => new DashResultVM(s)));

                Result.AddRange(_Kpi_BranchExpense.GetAll().Where(w => w.Date_Expense >= StartDate && w.Date_Expense <= EndDate
                && CodeW.Contains(w.Branch.Code)
                && CompanyId.Contains(w.Branch.Cat_CompanyId_FK)
                && w.TypeInvoiceProvider.NoEDR == false).ToList().Select(s => new DashResultVM(s)));

                Result.GroupBy(g => new { g.BranchId, g.type, g.Group, g.Group2Id, g.Group3Id, g.ExpenseId, g.TypeSaleId, g.CompanyId, g.BranchCode, g.Mes })
                      .Select(s => new
                      {
                          s.Key.CompanyId,
                          s.Key.BranchId,
                          s.Key.BranchCode,
                          s.Key.Mes,
                          s.Key.type,
                          s.Key.TypeSaleId,
                          s.Key.Group,
                          s.Key.Group2Id,
                          s.Key.Group3Id,
                          s.Key.ExpenseId,
                          Total = s.Sum(s2 => s2.Total),
                          TotalAV = s.Sum(s2 => s2.TotalAV),
                          TotalOC = s.Sum(s2 => s2.TotalOC),
                          Qty = s.Key.type == 1 ? s.Sum(s3 => s3.Qty) : 0
                      }).ToList()
                      .ForEach(f =>
                     ERD.Add(new Kpi_EDR_Log
                     {
                         Date_MY = StartDate,
                         CompanyId_FK = f.CompanyId,
                         War_WarehouseId_FK = f.BranchId,
                         TypeEDR = f.type,
                         Sys_RetailTypeSaleId_FK = f.TypeSaleId,
                         Cat_SubGroupId_FK = f.Group2Id,
                         Cat_ThirdGroupId_FK = f.Group3Id,
                         Cat_TypeInvoiceProviderId_FK = f.ExpenseId == 0 ? null : f.ExpenseId,
                         Total = f.Total,
                         TotalAV = f.TotalAV,
                         TotalOC = f.TotalOC,
                         Quantity = f.Qty,
                         Created_Date = DateTime.Now,
                         Created_User = CurrentUserId
                     }));

                _Kpi_EDR_Log.AddRange(ERD);
                _unitOfWork.Commit();

                List<Kpi_EDR_Log> ERDTP = new List<Kpi_EDR_Log>();
                TypeInvoiceProvider TP = _TypeInvoiceProvider.GetSingle(s => s.Code == "GA");
                if (TP != null)
                {
                    foreach (var Com in ERD.Select(s => s.CompanyId_FK).Distinct())
                    {
                        var Cedis = _Kpi_EDR_Log.GetAll().Where(a => a.Date_MY == StartDate
                                   && a.Branch.BranchType.Code == "1" && a.TypeEDR == 3 && a.CompanyId_FK == Com).ToList();
                        var Sucursales = _Kpi_EDR_Log.GetAll().Where(a => a.Date_MY == StartDate
                                   && a.Branch.BranchType.Code != "1" && a.TypeEDR == 3 && a.CompanyId_FK == Com).ToList();
                        var SucursalesIng = _Kpi_EDR_Log.GetAll().Where(a => a.Date_MY == StartDate
                                   && a.Branch.BranchType.Code != "1" && a.TypeEDR == 1 && a.CompanyId_FK == Com).ToList();

                        var SucursalesCantidad = SucursalesIng.Select(s => s.War_WarehouseId_FK).Distinct();
                        if (Cedis.Count() != 0)
                        {
                            //var Total = Cedis.Sum(s => s.Total) / SucursalesCantidad.Count();
                            var totalGasto = Cedis.Sum(s => s.Total)  ;
                            var totalIngresos = SucursalesIng.Sum(s => s.Total);

                            foreach (var s in SucursalesCantidad)
                            {
                                var f = SucursalesIng.Where(ss => ss.War_WarehouseId_FK == s).FirstOrDefault();

                                var ingresoSucursal = SucursalesIng.Where(ss => ss.War_WarehouseId_FK == s).FirstOrDefault().Total ; 

                                if(ingresoSucursal ==0)
                                    continue;

                                var porcentaje = totalIngresos > 0
                                    ? ingresoSucursal / totalIngresos
                                    : 0;

                                var totalProrrateado = -Math.Abs(totalGasto * porcentaje);


                                ERDTP.Add(new Kpi_EDR_Log
                                {
                                    Date_MY = StartDate,
                                    CompanyId_FK = f.CompanyId_FK,
                                    War_WarehouseId_FK = f.War_WarehouseId_FK,
                                    TypeEDR = 3,
                                    Cat_TypeInvoiceProviderId_FK = TP.Id,
                                    Total = totalProrrateado,
                                    TotalAV = totalProrrateado,
                                    TotalOC = totalProrrateado,
                                    Quantity = 0,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId
                                });

                            }
                        }
                    }
                    _Kpi_EDR_Log.AddRange(ERDTP);
                    _unitOfWork.Commit();
                }

                Timers.Stop();
                return Json(1);
            }
            catch (Exception e)
            {
            }

            return Json(0);
        }

        public ActionResult SaveMov(DateTime DateSave, int Type, int Branch, int GroupId, int SubgroupId, decimal ExpenseAmount)
        {
            try
            {
                var BranchOffices = _Warehouse.GetSingle(s => s.Id == Branch);

                if (Type == 2)
                {
                    ExpenseAmount = ExpenseAmount * -1;
                }
                var KPI =new Kpi_EDR_Log
                {
                    Date_MY = DateSave,
                    CompanyId_FK = CurrentCompanyId,
                    War_WarehouseId_FK = Branch,
                    TypeEDR = Type,
                    Cat_SubGroupId_FK = SubgroupId, 
                    Total = ExpenseAmount,
                    TotalAV = ExpenseAmount,
                    TotalOC = ExpenseAmount,
                    Quantity = 0,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    Modified_Date = DateTime.Now,
                    Modified_User = CurrentUserId
                } ;

                _Kpi_EDR_Log.Add(KPI);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch
            { }
            return Json(0);
        }

        public ActionResult GetSubgroupByGroup(int GroupId)
        {
            try
            {
                return Json(_IComboBox.GetSubGroup(GroupId, true));
            }
            catch { return Json(0); }
        }
        decimal GetPrecioNeto(decimal unitPrice, string impuestoCode, decimal tasa)
        {
            return impuestoCode != "IMPINCLUIDO" ? unitPrice : unitPrice / (1 + (tasa / 100));
        }
    }
}