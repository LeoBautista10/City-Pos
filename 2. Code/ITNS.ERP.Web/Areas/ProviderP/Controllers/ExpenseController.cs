using ExcelDataReader;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Dashboard.DashResult; 
using System;
using System.Collections.Generic;
using System.Data; 
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.ProviderP.Controllers
{
    public class ExpenseController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<Kpi_BranchExpense> _Kpi_BranchExpense; 
        private readonly IEntityBaseRepository<PPInvoiceBranch> _PPInvoiceBranch; 
        private readonly IEntityBaseRepository<BankTransactionBranch> _BankTransactionBranch;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransaction;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoice;
        private readonly IEntityBaseRepository<Zone> _Zone;
        private readonly IEntityBaseRepository<Division> _Division;
        private readonly IEntityBaseRepository<Plaza> _Plaza;
        private readonly IEntityBaseRepository<Warehouse> _Warehouse;
        private readonly IEntityBaseRepository<TypeInvoiceProvider> _TypeInvoiceProvider;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public ExpenseController(
            IEntityBaseRepository<Warehouse> Warehouse,
            IEntityBaseRepository<Kpi_BranchExpense> Kpi_BranchExpense,
            IEntityBaseRepository<PPInvoiceBranch> PPInvoiceBranch, 
            IEntityBaseRepository<BankTransactionBranch> BankTransactionBranch,
            IEntityBaseRepository<BankTransaction> BankTransaction,
            IEntityBaseRepository<PPInvoice> PPInvoice,
            IEntityBaseRepository<Zone> Zone,
            IEntityBaseRepository<Division> Division,
            IEntityBaseRepository<Plaza> Plaza,
            IEntityBaseRepository<TypeInvoiceProvider> TypeInvoiceProvider,
            IUnitOfWork unitOfWork,
            IComboBox IComboBox
            ) : base(unitOfWork)
        {
            _Zone = Zone;
            _Division = Division;
            _PPInvoice = PPInvoice;
            _Plaza = Plaza;
            _TypeInvoiceProvider = TypeInvoiceProvider;
            _Warehouse = Warehouse;
            _Kpi_BranchExpense = Kpi_BranchExpense;
            _PPInvoiceBranch = PPInvoiceBranch; 
            _BankTransactionBranch = BankTransactionBranch;
            _BankTransaction = BankTransaction;
            _IComboBox = IComboBox;
        }
        #endregion
         
        public ActionResult Index()
        {
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Company = _IComboBox.GetCompany(true);
            ViewBag.Expenses = _IComboBox.GetTypeinvoiceProviderExpense(true, false);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Zone, int? Division, int? Plaza, int? Warehouse, int? Company, int? ExpenseId, int Type =0)
        {
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Company = _IComboBox.GetCompany( true); 
            ViewBag.Expenses = _IComboBox.GetTypeinvoiceProviderExpense(true, false);

            Stopwatch Timers = new Stopwatch();
            Timers.Start();
            try
            {
                List<string>  CodeW = new List<string>();
                CodeW = _Warehouse.GetAll().Where(s => 
                    (s.Id == Warehouse || Warehouse == null)
                && (s.Cat_ZoneId_FK == Zone || Zone == null)
                && (s.Cat_DivisionId_FK == Division || Division == null)
                && (s.Cat_PlazaId_FK == Plaza || Plaza == null) 
                && s.NoEDR==false

                    ).Select(e=> e.Code).ToList();

                List<int> CompanyId = new List<int>();
                CompanyId.Add(1);
                CompanyId.Add(2);
                CompanyId.Add(3);

                DateTime EndDate = DateEnd.AddDays(1).AddMinutes(-1); 
                List<DashResultVM> Result = new List<DashResultVM>();
                List<DashResultVM> Ingreso = new List<DashResultVM>();

                if (Type == 0 || Type == 1)
                {
                    Result.AddRange(_PPInvoiceBranch.GetAll().ToList()
                        .Where(w => (w.Branch.Cat_CompanyId_FK == Company || Company == null)
                        && CompanyId.Contains(w.Branch.Cat_CompanyId_FK)
                        && CodeW.Contains(w.Branch.Code)
                        && (w.PPInvoice.TypeInvoiceProvider != null)
                        && (w.PPInvoice.Cat_TypeInvoiceId_FK== ExpenseId || ExpenseId == null)
                        && (w.PPInvoice.TypeInvoiceProvider?.NoEDR == false)
                        && w.PPInvoice.PPTransactionInvoice.Count() != 0
                        && (w.PPInvoice.PPTransactionInvoice.Any(a=> a.BankTransaction.Date_Bank.Value >= DateStart && a.BankTransaction.Date_Bank.Value <= EndDate))
                        && (w.PPInvoice.PPTransactionInvoice.Any(a => a.BankTransaction.Bank_File.Any(f => f.BankTransactionBranch.Count() == 0)))
                        )
                        .Select(s => new DashResultVM(s, DateStart, EndDate)));  
                }

                if (Type == 0 || Type == 2)
                { 
                    Result.AddRange(_BankTransactionBranch.GetAll().Where(w => w.Bank_File.BankTransaction.Date_Bank >= DateStart && w.Bank_File.BankTransaction.Date_Bank <= EndDate 
                    && (w.Bank_File.BankTransaction.Bank.Cat_CompanyId_FK == Company || Company == null)
                    && CodeW.Contains(w.Branch.Code)
                        && CompanyId.Contains(w.Branch.Cat_CompanyId_FK)
                    && w.Bank_File.TypeInvoiceProvider.NoEDR == false
                    && (w.Bank_File.Cat_TypeInvoiceId_FK == ExpenseId || ExpenseId == null)
                    && (w.Bank_File.BankTransaction.StatusEX == Model.System.enums.Bank.StatusTransaction.Authorized ||
                    w.Bank_File.BankTransaction.StatusEX == Model.System.enums.Bank.StatusTransaction.Deposit )
                    ).ToList().Select(s => new DashResultVM(s)));
                }

                if (Type == 0 || Type == 3)
                {
                    Result.AddRange(_Kpi_BranchExpense.GetAll().Where(w => w.Date_Expense >= DateStart && w.Date_Expense <= EndDate 
                    && (w.Branch.Cat_CompanyId_FK == Company || Company == null)
                    && CompanyId.Contains(w.Branch.Cat_CompanyId_FK)
                    && (w.Sys_TypeInvoiceProviderId_FK == ExpenseId || ExpenseId == null)
                    && CodeW.Contains(w.Branch.Code)
                    && w.TypeInvoiceProvider.NoEDR == false ).ToList().Select(s => new DashResultVM(s)));
                }
                 
                return View(Result.Where(w => CodeW.Contains(w.BranchCode)));
            }
            catch (Exception e)
            {
                return View();
            }
        }

        public ActionResult Create()
        {
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.BranchOffice = _IComboBox.GetWarehouse(CurrentCompanyId, true); 
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DateTime Date, HttpPostedFileBase Excel)
        {
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.BranchOffice = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            string NameB = "";
            try
            { 
                //if (TypeInvoice== null) 
                //    ModelState.AddModelError("TypeInvoice", Resource.Required);
                if (Excel == null)
                    ModelState.AddModelError("Excel", Resource.Required);
                else
                {
                    IExcelDataReader reader;
                    reader = ExcelReaderFactory.CreateReader(Excel.InputStream);
                    List<Kpi_BranchExpense> BE = new List<Kpi_BranchExpense>();
                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = a => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };
                    DataSet dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    foreach (DataRow row in dataTable.Rows)
                    {
                        Kpi_BranchExpense item = new Kpi_BranchExpense();
                        string Branch = row.ItemArray[1].ToString().Trim();
                        string TypeInvoice = row.ItemArray[0].ToString().Trim();
                        item.Expense_Amount = Convert.ToDecimal(row.ItemArray[2].ToString()); 
                        item.Comment = row.ItemArray[3].ToString() ;
                        item.Date_Expense = Date;
                        item.Created_Date = DateTime.Now;
                        item.Created_User = CurrentUserId;
                        if (_Warehouse.GetAll().Any(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Name == Branch))
                        {
                            NameB = Branch; 
                            var B = _Warehouse.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Name == Branch ).FirstOrDefault();
                            item.War_WarehouseId_FK = B.Id;

                        }
                        else
                        {
                            ModelState.AddModelError("", "No existe la sucursal" + item.Branch);
                        }

                        if (_TypeInvoiceProvider.GetAll().Any(a => a.Name == TypeInvoice))
                        {
                            var B = _TypeInvoiceProvider.GetAll().Single(a => a.Name == TypeInvoice);
                            item.Sys_TypeInvoiceProviderId_FK = B.Id;
                        }
                        else
                        {
                            ModelState.AddModelError("", "No existe el gasto" + TypeInvoice);
                        }

                        if (item.War_WarehouseId_FK != 0 && item.Sys_TypeInvoiceProviderId_FK!=0)
                            BE.Add(item);

                    }

                    if (ModelState.IsValid)
                    {
                        _Kpi_BranchExpense.AddRange(BE);
                        _unitOfWork.Commit();
                        return RedirectToAction("Index");
                    }
                }
            }
            catch (Exception e)
            { 
            }

            return View();
        }
         
        public ActionResult ChangeBranchOffice(int RegisterId, int BranchId, int TOrigin, int BranchOffice)
        {
            try
            {

                switch (TOrigin)
                {
                    case 1:
                        var Ninv = _PPInvoiceBranch.GetSingle(s => s.PP_InvoiceId_FK == RegisterId && s.War_WarehouseId_FK == BranchOffice);
                        if(Ninv != null)
                            return Content(Resource.CodeExists, "text/plain");

                        var inv = _PPInvoiceBranch.GetSingle(s => s.PP_InvoiceId_FK == RegisterId && s.War_WarehouseId_FK == BranchId);
                        PPInvoiceBranch PB = new PPInvoiceBranch();
                        PB.Expense_Amount = inv.Expense_Amount;
                        PB.PP_InvoiceId_FK  = RegisterId; 
                        PB.War_WarehouseId_FK = BranchOffice; 
                        _PPInvoiceBranch.Delete(inv);
                        _PPInvoiceBranch.Add(PB);
                        break;
                    case 2:
                        var Nbfile = _BankTransactionBranch.GetSingle(s => s.Bank_FileId_FK == RegisterId && s.War_WarehouseId_FK == BranchOffice);
                        if (Nbfile != null)
                            return Content(Resource.CodeExists, "text/plain");

                        var bfile = _BankTransactionBranch.GetSingle(s => s.Bank_FileId_FK == RegisterId && s.War_WarehouseId_FK == BranchId);

                        BankTransactionBranch BTB = new BankTransactionBranch();
                        BTB.War_WarehouseId_FK = BranchOffice;
                        BTB.Bank_FileId_FK = RegisterId;
                        BTB.Expense_Amount = bfile.Expense_Amount;

                        _BankTransactionBranch.Delete(bfile);
                        _BankTransactionBranch.Add(BTB);
                        break;
                    case 3:
                        var KPI = _Kpi_BranchExpense.GetSingle(s => s.Id == RegisterId  );
                         
                        KPI.War_WarehouseId_FK = BranchOffice;
                        _Kpi_BranchExpense.Edit(KPI);
                        break;
                }

                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch (Exception e)
            {
                return Content("0", "text/plain");
            }

        }

        public ActionResult ChangeTypeExpense(int RegisterId, int ExpenseId, int TOrigin)
        {
            try
            {

                switch (TOrigin)
                {
                    case 1:
                        var Ninv = _PPInvoice.GetSingle(s => s.Id == RegisterId );
                        Ninv.Cat_TypeInvoiceId_FK = ExpenseId; 
                        break;
                    case 2:
                        var Nbfile = _BankTransactionBranch.GetSingle(s => s.Bank_FileId_FK == RegisterId  );
                        Nbfile.Bank_File.Cat_TypeInvoiceId_FK = ExpenseId;  
                        break;
                    case 3:
                        var KPI = _Kpi_BranchExpense.GetSingle(s => s.Id == RegisterId); 
                        KPI.Sys_TypeInvoiceProviderId_FK = ExpenseId; 
                        break;
                }

                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch (Exception e)
            {
                return Content("0", "text/plain");
            }

        }


        public ActionResult ChangeTotal(int RegisterId, int BranchId, int TOrigin, decimal Total)
        {
            try
            {

                switch (TOrigin)
                {
                    case 1:
                       
                        var inv = _PPInvoiceBranch.GetSingle(s => s.PP_InvoiceId_FK == RegisterId && s.War_WarehouseId_FK == BranchId);
                        PPInvoiceBranch PB = new PPInvoiceBranch();
                        PB.Expense_Amount = Total;
                        PB.PP_InvoiceId_FK = RegisterId;
                        PB.War_WarehouseId_FK = inv.War_WarehouseId_FK;
                        _PPInvoiceBranch.Delete(inv);
                        _PPInvoiceBranch.Add(PB);
                        break;
                    case 2: 
                        var bfile = _BankTransactionBranch.GetSingle(s => s.Bank_FileId_FK == RegisterId && s.War_WarehouseId_FK == BranchId);

                        BankTransactionBranch BTB = new BankTransactionBranch();
                        BTB.War_WarehouseId_FK = BranchId;
                        BTB.Bank_FileId_FK = RegisterId;
                        BTB.Expense_Amount = Total;

                        _BankTransactionBranch.Delete(bfile);
                        _BankTransactionBranch.Add(BTB);
                        break;
                    case 3:
                        var KPI = _Kpi_BranchExpense.GetSingle(s => s.Id == RegisterId);
                        KPI.Expense_Amount = Total;
                        _Kpi_BranchExpense.Edit(KPI);
                        break;
                }

                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch (Exception e)
            {
                return Content("0", "text/plain");
            }

        }


        public ActionResult GetExcelExpense(DateTime DateStart, DateTime DateEnd, int? Zone, int? Division, int? Plaza, int? Warehouse, int? Company, int? ExpenseId, int Type = 0)
        {
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Origin, typeof(string));
                dt.Columns.Add(Resource.Company, typeof(string));
                dt.Columns.Add(Resource.Folio, typeof(string));
                dt.Columns.Add(Resource.Provider, typeof(string));
                dt.Columns.Add(Resource.Comments, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.PettyCash, "UUID"), typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Expenses, "1"), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Expenses, "2"), typeof(string));
                dt.Columns.Add(Resource.Total, typeof(decimal));
                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;


                List<string> CodeW = new List<string>();
                CodeW = _Warehouse.GetAll().Where(s =>
                    (s.Id == Warehouse || Warehouse == null)
                && (s.Cat_ZoneId_FK == Zone || Zone == null)
                && (s.Cat_DivisionId_FK == Division || Division == null)
                && (s.Cat_PlazaId_FK == Plaza || Plaza == null)
                    ).Select(e => e.Code).ToList();


                DateTime EndDate = DateEnd.AddDays(1).AddMinutes(-1);

                List<DashResultVM> Result = new List<DashResultVM>();


                if (Type == 0 || Type == 1)
                {
                    Result.AddRange(_PPInvoiceBranch.GetAll().ToList()
                                .Where(w => (w.Branch.Cat_CompanyId_FK == Company || Company == null)
                                && CodeW.Contains(w.Branch.Code)
                                && (w.PPInvoice.TypeInvoiceProvider != null)
                                && (w.PPInvoice.Cat_TypeInvoiceId_FK == ExpenseId || ExpenseId == null)
                                && (w.PPInvoice.TypeInvoiceProvider?.NoEDR == false)
                                && w.PPInvoice.PPTransactionInvoice.Count() != 0
                                && (w.PPInvoice.PPTransactionInvoice.Any(a => a.BankTransaction.Date_Bank.Value >= DateStart && a.BankTransaction.Date_Bank.Value <= EndDate))
                                && (w.PPInvoice.PPTransactionInvoice.Any(a => a.BankTransaction.Bank_File.Any(f => f.BankTransactionBranch.Count() == 0)))
                                )
                                .Select(s => new DashResultVM(s, DateStart, EndDate)));

                }


                if (Type == 0 || Type == 2)
                {
                    Result.AddRange(_BankTransactionBranch.GetAll().Where(w => w.Bank_File.BankTransaction.Date_Bank >= DateStart && w.Bank_File.BankTransaction.Date_Bank <= EndDate
                    && (w.Bank_File.BankTransaction.Bank.Cat_CompanyId_FK == Company || Company == null)
                    && CodeW.Contains(w.Branch.Code)
                    && w.Bank_File.TypeInvoiceProvider.NoEDR == false
                    && (w.Bank_File.Cat_TypeInvoiceId_FK == ExpenseId || ExpenseId == null)
                    && (w.Bank_File.BankTransaction.StatusEX == Model.System.enums.Bank.StatusTransaction.Authorized ||
                    w.Bank_File.BankTransaction.StatusEX == Model.System.enums.Bank.StatusTransaction.Deposit)
                    ).ToList().Select(s => new DashResultVM(s)));
                }

                if (Type == 0 || Type == 3)
                {
                    Result.AddRange(_Kpi_BranchExpense.GetAll().Where(w => w.Date_Expense >= DateStart && w.Date_Expense <= EndDate
                    && (w.Branch.Cat_CompanyId_FK == Company || Company == null)
                    && (w.Sys_TypeInvoiceProviderId_FK == ExpenseId || ExpenseId == null)
                    && CodeW.Contains(w.Branch.Code)
                    && w.TypeInvoiceProvider.NoEDR == false).ToList().Select(s => new DashResultVM(s)));
                }


                foreach (var item in Result)
                {
                    dt.Rows.Add(
                        item.Origin,
                        item.Company,
                        item.Folio,
                        item.Prov,
                        item.Comment,
                        item.PettyCash==null?"" : item.PettyCash,
                        item.Branch,
                        item.Expense1,
                        item.Expense2,
                        (item.Total*-1 )
                     );
                }

                string fileName = string.Format("{0}_{1}_{2}_{3}", Resource.Report,Resource.Expenses, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }
        }


    }
}