using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Sales.Closed;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ErrorCashAuditController : BaseController
    {
         #region Properties
        private readonly IEntityBaseRepository<Arqueos> _ArqueosRepository;
    private readonly IEntityBaseRepository<Withdrawal> _WithdrawalRepository;
    private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
    private readonly IEntityBaseRepository<Company> _CompanyRepository;
    private readonly IEntityBaseRepository<SA_POSPaymentsMethod> _SA_POSPaymentsMethodRepository;
    private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
    private readonly IEntityBaseRepository<User> _UserRepository;
    private readonly IEntityBaseRepository<BoxCut> _BoxCutRepository;
    private readonly IEntityBaseRepository<BoxCutItem> _BoxCutItemRepository;
    private readonly IEntityBaseRepository<RetailPaymentMethod> _RetailPaymentMethodRepository;
    private readonly IEntityBaseRepository<BoxCutFile> _BoxCutFileRepository;
    private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
    private readonly IEntityBaseRepository<BoxCutPOS> _BoxCutPOSRepository;
    private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
    private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
    private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
    private readonly IEntityBaseRepository<BoxCutTransaction> _BoxCutTransactionRepository;
    private readonly IEntityBaseRepository<Bank_File> _Bank_FileRepository;
    private readonly IComboBox _IComboBox;
    private readonly PolicyService _IPolicyService;
    private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
    private readonly IEntityBaseRepository<Account> _AccountRepository;
    #endregion
    public ErrorCashAuditController(
          IEntityBaseRepository<Arqueos> ArqueosRepository
        , IEntityBaseRepository<Withdrawal> WithdrawalRepository
        , IEntityBaseRepository<Warehouse> WarehouseRepository
        , IEntityBaseRepository<Company> CompanyRepository
        , IEntityBaseRepository<SA_POSPaymentsMethod> SA_POSPaymentsMethodRepository
        , IEntityBaseRepository<Currency> CurrencyRepository
        , IEntityBaseRepository<User> UserRepository
        , IEntityBaseRepository<BoxCut> BoxCutRepository
        , IEntityBaseRepository<BoxCutItem> BoxCutItemRepository
        , IEntityBaseRepository<BoxCutFile> BoxCutFileRepository
        , IEntityBaseRepository<BoxCutPOS> BoxCutPOSRepository
        , IEntityBaseRepository<RetailPaymentMethod> RetailPaymentMethodRepository
        , IEntityBaseRepository<SA_POS> SA_POSRepository
        , IEntityBaseRepository<BankTransaction> BankTransactionRepository
        , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
        , IEntityBaseRepository<SyncPOL> SyncPOLRepository
        , IEntityBaseRepository<Account> AccountRepository
        , IEntityBaseRepository<Model.Bank> BankRepository
        , IEntityBaseRepository<Model.BoxCutTransaction> BoxCutTransactionRepository
        , IEntityBaseRepository<Model.Bank_File> Bank_FileRepository
        , IComboBox IComboBox
        , PolicyService IPolicyService
        , IUnitOfWork unitOfWork) : base(unitOfWork)
    {
        _SyncPOLRepository = SyncPOLRepository;
        _AccountRepository = AccountRepository;
        _IPolicyService = IPolicyService;
        _BoxCutTransactionRepository = BoxCutTransactionRepository;
        _Bank_FileRepository = Bank_FileRepository;
        _BoxCutPOSRepository = BoxCutPOSRepository;
        _ArqueosRepository = ArqueosRepository;
        _WithdrawalRepository = WithdrawalRepository;
        _WarehouseRepository = WarehouseRepository;
        _CompanyRepository = CompanyRepository;
        _SA_POSPaymentsMethodRepository = SA_POSPaymentsMethodRepository;
        _CurrencyRepository = CurrencyRepository;
        _UserRepository = UserRepository;
        _BoxCutRepository = BoxCutRepository;
        _BoxCutItemRepository = BoxCutItemRepository;
        _RetailPaymentMethodRepository = RetailPaymentMethodRepository;
        _SA_POSRepository = SA_POSRepository;
        _IComboBox = IComboBox;
        _BoxCutFileRepository = BoxCutFileRepository;
        _BankTransactionRepository = BankTransactionRepository;
        _BankRepository = BankRepository;
        _CompanyStartFolioRepository = CompanyStartFolioRepository;
    }


        public ActionResult Index()
        {
            DateTime DateStart = new DateTime(2025, 04, 30);
            DateTime DateEnd = DateTime.Now;

            int? BranchOfficeId = null, ZoneId = null, DivisionId = null, PlazaId = null;

            var Lst_ErrorCashAudit = _BoxCutItemRepository.FindBy(a => a.BoxCut.Created_Date >= DateStart && a.Created_Date <= DbFunctions.AddDays(DateEnd, 1) &&
                                                           (BranchOfficeId == null || a.BoxCut.WHS_WarehouseId_FK == BranchOfficeId) &&
                                                           (DivisionId == null || a.BoxCut.Warehouse.Cat_DivisionId_FK == DivisionId) &&
                                                           (PlazaId == null || a.BoxCut.Warehouse.Cat_PlazaId_FK == PlazaId) &&
                                                           (ZoneId == null || a.BoxCut.Warehouse.Cat_ZoneId_FK == ZoneId) &&
                                                           a.RetailPaymentMethod.Id == 1 &&
                                                           a.BoxCut.BoxCutWithdrawal.Sum(b => b.Withdrawal.Total) != a.TotalSystem
               ).AsNoTracking()
               .ToList()?
               .Select(a => new ErrorCashAuditVM(a));

            Lst_ErrorCashAudit = Lst_ErrorCashAudit.Where(a => a.Diference > 0);

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Lst_ErrorCashAudit.ToList());
        }

    // GET: Sales/ErrorCashAudit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Index(DateTime DateStart, DateTime DateEnd,
            int? BranchOfficeId,
            int? ZoneId,
            int? PlazaId,
            int? DivisionId)
        {


            var Lst_ErrorCashAudit = _BoxCutItemRepository.FindBy(a => a.BoxCut.Created_Date >= DateStart && a.Created_Date <= DbFunctions.AddDays(DateEnd, 1) &&
                                                          (BranchOfficeId == null || a.BoxCut.WHS_WarehouseId_FK == BranchOfficeId) &&
                                                          (DivisionId==null || a.BoxCut.Warehouse.Cat_DivisionId_FK==DivisionId)&&
                                                          (PlazaId == null || a.BoxCut.Warehouse.Cat_PlazaId_FK == PlazaId) &&
                                                          (ZoneId == null || a.BoxCut.Warehouse.Cat_ZoneId_FK == ZoneId) &&
                                                          a.RetailPaymentMethod.Id == 1 &&
                                                          a.BoxCut.BoxCutWithdrawal.Sum(b => b.Withdrawal.Total) != a.TotalSystem
              ).AsNoTracking()
              .ToList()?
              .Select(a => new ErrorCashAuditVM(a));
            Lst_ErrorCashAudit = Lst_ErrorCashAudit.Where(a => a.Diference > 0);

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Lst_ErrorCashAudit.ToList());
        }

        public ActionResult SaveDataCorrection(List<ErrorCashAuditVM> errorCashes)
        {
            try
            {
                var Tosave = errorCashes.Where(a => a.ToAdjust);

                if (Tosave.Count() > 0)
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        foreach (var item in Tosave)
                        {
                            var DataToEdit = _BoxCutItemRepository.GetSingle(a => a.Id == item.CashOutItemId);
                            if (DataToEdit != null)
                            {
                                
                                DataToEdit.Total = item.TotalCashOut;
                                DataToEdit.TotalSystem = item.TotalCashOut;
                                DataToEdit.Modified_Date = DateTime.Now;
                                DataToEdit.Modified_User = CurrentUserId;

                                DataToEdit.BoxCut.Difference = DataToEdit.BoxCut.BoxCutItem.Sum(a => (a.Total * a.ExchangeRate) - (a.TotalSystem * a.ExchangeRate));

                                _BoxCutItemRepository.Edit(DataToEdit);
                            }
                        }
                        _unitOfWork.Commit();
                        scope.Complete();
                    }
                }



            }
            catch 
            {

                return Json(0);
            }

            return Json(1);
        }

    }

   

}