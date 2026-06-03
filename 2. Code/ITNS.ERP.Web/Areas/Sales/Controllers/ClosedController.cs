using ITNS.ERP.Controllers;
using ITNS.ERP.Data;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Sales.Closed; 
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNS.ERP.Web.ViewModels.Sync;
using ITNS.ERP.Web.ViewModels.Warehouses;
using ITNSPDF;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class ClosedController : BaseController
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
        public ClosedController(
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

        #region Index
        public ActionResult IndexA()
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);

            ICollection<ArqueoVM> Result = new List<ArqueoVM>();
            try
            {
                DateTime StartDate = DateTime.Now.Date;
                DateTime EndDate = DateTime.Now.AddDays(1);

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    foreach (var item in _ArqueosRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.WHS_WarehouseId_FK == CurrentUserWarehouseId
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
                if (User.IsInRole("POS_Supervisor"))
                {

                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    foreach (var item in _ArqueosRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
                if (User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                    foreach (var item in _ArqueosRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
                {

                    foreach (var item in _ArqueosRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)))
                        Result.Add(new ArqueoVM(item));
                }
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexA(DateTime DateStart, DateTime DateEnd,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);

            DateEnd = DateEnd.AddDays(1);

            ICollection<ArqueoVM> Result = new List<ArqueoVM>();
            try
            {
                if (User.IsInRole("POS_Vendedor"))
                {

                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    foreach (var item in _ArqueosRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (w.WHS_WarehouseId_FK == CurrentUserWarehouseId)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
              if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    foreach (var item in _ArqueosRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
              if (User.IsInRole("POS_Coordinador"))
                {

                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                    foreach (var item in _ArqueosRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
                {

                    foreach (var item in _ArqueosRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
            }
            catch { }

            return View(Result);
        }

        public ActionResult IndexW()
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);

            ICollection<ArqueoVM> Result = new List<ArqueoVM>();
            try
            {
                DateTime StartDate = DateTime.Now.Date;
                DateTime EndDate = DateTime.Now.AddDays(1);
                if (User.IsInRole("POS_Vendedor"))
                {

                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    foreach (var item in _WithdrawalRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.WHS_WarehouseId_FK == CurrentUserWarehouseId
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
              if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    foreach (var item in _WithdrawalRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
              if (User.IsInRole("POS_Coordinador"))
                {

                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                    foreach (var item in _WithdrawalRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
                {

                    foreach (var item in _WithdrawalRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)))
                        Result.Add(new ArqueoVM(item));
                }
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexW(DateTime DateStart, DateTime DateEnd,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.NewBC = true;

            ICollection<ArqueoVM> Result = new List<ArqueoVM>();
            DateEnd = DateEnd.AddDays(1);
            try
            {
                if (User.IsInRole("POS_Vendedor"))
                {

                    ViewBag.NewBC = false;
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");


                    foreach (var item in _WithdrawalRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (w.WHS_WarehouseId_FK == CurrentUserWarehouseId)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");


                    foreach (var item in _WithdrawalRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else if (User.IsInRole("POS_Coordinador"))
                {

                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                    foreach (var item in _WithdrawalRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
                {

                    foreach (var item in _WithdrawalRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }

            }
            catch { }

            return View(Result);
        }


        public ActionResult IndexBC()
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethodBC(CurrentCompanyId, true, true);
            ViewBag.Status = CbmStatus;
            ViewBag.POS_Cortes = (User.IsInRole("POS_Cortes") || User.IsInRole("Admin"));


            ICollection<BoxCutVM> Result = new List<BoxCutVM>();
            try
            {
                ViewBag.NewBC = true;
                DateTime StartDate = DateTime.Now.Date.AddDays(-1);
                DateTime EndDate = DateTime.Now;
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.NewBC = false;
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    foreach (var item in _BoxCutRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.WHS_WarehouseId_FK == CurrentUserWarehouseId
                    ))
                        Result.Add(new BoxCutVM(item, true));
                }
                else
              if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    foreach (var item in _BoxCutRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId
                    ))
                    {
                        var bc = new BoxCutVM(item, true);
                        bc.Delete = bc.Create_DDate.Date == DateTime.Now.Date ? true : false;
                        Result.Add(bc);
                    }
                } else
                if (User.IsInRole("POS_Coordinador"))
                {

                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                    foreach (var item in _BoxCutRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId
                    ))
                        Result.Add(new BoxCutVM(item, true));
                }
                else
                {
                    foreach (var item in _BoxCutRepository.GetAll()
                    .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate) && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId))
                    {
                        var bc = new BoxCutVM(item, true);
                        bc.Delete = bc.Create_DDate.Date == DateTime.Now.Date ? true : false;
                        Result.Add(bc);
                    }
                }


                if (User.IsInRole("POS_CorteSucursal"))
                {
                    ViewBag.NewBC = true;
                }
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexBC(DateTime DateStart, DateTime DateEnd,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification, int? StatusId,
            int? BranchType)
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethodBC(CurrentCompanyId, true, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Status = CbmStatus;
            ViewBag.POS_Cortes = (User.IsInRole("POS_Cortes") || User.IsInRole("Admin"));
            ViewBag.NewBC = true;

            ICollection<BoxCutVM> Result = new List<BoxCutVM>();
            DateEnd = DateEnd.AddDays(1);
            var StatusEnum = GetStatus(StatusId);
            try
            {
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
                    ViewBag.NewBC = false;


                    foreach (var item in _BoxCutRepository.GetAll()
                    .Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                    && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.WHS_WarehouseId_FK == CurrentUserWarehouseId)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (StatusId == null || w.Status == StatusEnum)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new BoxCutVM(item, true));
                }
                else
                if (User.IsInRole("POS_Supervisor"))
                {

                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");


                    foreach (var item in _BoxCutRepository.GetAll()
                    .Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                    && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (StatusId == null || w.Status == StatusEnum)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                    {
                        var bc = new BoxCutVM(item, true);
                        bc.Delete = bc.Create_DDate.Date == DateTime.Now.Date ? true : false;
                        Result.Add(bc);
                    }
                }
                else
                if (User.IsInRole("POS_Coordinador"))
                {

                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                    foreach (var item in _BoxCutRepository.GetAll()
                    .Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                    && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (StatusId == null || w.Status == StatusEnum)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new BoxCutVM(item, true));
                }
                else
                {

                    foreach (var item in _BoxCutRepository.GetAll()
                    .Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                    && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (StatusId == null || w.Status == StatusEnum)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                    {
                        var bc = new BoxCutVM(item, true);
                        bc.Delete = bc.Create_DDate.Date == DateTime.Now.Date ? true : false;
                        Result.Add(bc);
                    }
                }


                if (User.IsInRole("POS_CorteSucursal"))
                {
                    ViewBag.NewBC = true;
                }
            }
            catch (Exception e)
            { }

            return View(Result);
        }

        #endregion

        #region BoxCut 
        public ActionResult BoxCut()
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCut";
            BoxCutVM Model = new BoxCutVM();
            decimal P = 0, R = 0;
            ViewBag.ValEfect = false;
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {

                Warehouse WS = _WarehouseRepository.GetSingle(s => s.Id == CurrentUserWarehouseId);
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);

                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                }
                else
                {
                    if (User.IsInRole("Admin"))
                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, null);
                    else

                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                }
            }
            catch
            {
                return RedirectToAction("IndexBC");
            }

            return View(Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoxCutLoad(int WarhouseId)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCut";
            BoxCutVM Model = new BoxCutVM();
            decimal P = 0, R = 0;
            ViewBag.ValEfect = false;
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");

                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);

                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                }
                else
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, null);
                }

                DateTime time = DateTime.Now.Date;
                Warehouse WS = _WarehouseRepository.GetSingle(s => s.Id == WarhouseId);
                #region Validacion de retiro 
                try
                {
                    P = _SA_POSPaymentsMethodRepository.GetAll().Where(w => w.SA_POS.Cat_BranchOfficeId_FK == WS.Id
                  && w.Cat_RetailPaymentMethodId_FK == 1
                  && w.Created_Date >= time).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);
                }
                catch
                { }
                R = _WarehouseRepository.GetSingle(s => s.Id == WS.Id).Withdrawal.Where(w => w.Created_Date >= time).Sum(s => s.Total);

                if (P != R)
                {
                    ViewBag.ValEfect = true;
                }

                List<WithdrawalBillVM> CB = new List<WithdrawalBillVM>();
                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM();
                    WB.CurrencyBillId = b.Id;
                    WB.Bill = b.Name;
                    WB.CurrencyBillCode = Convert.ToDecimal(b.Code);
                    CB.Add(WB);
                }
                ViewBag.CB = JsonConvert.SerializeObject(CB);
                ViewBag.E = (P - R);

                if ((P - R) < 0)
                {
                    ViewBag.ValEfect = false;
                }
                #endregion 

                Model.Folio = NextFolioBC(WarhouseId);
                Model.FolioS = "1" + WS.Code + Model.Folio.ToString("D6");

                foreach (var b in _RetailPaymentMethodRepository.GetAll().Where(w => w.ReturnFolioRequired == false && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    BoxCutItemVM bi = new BoxCutItemVM();
                    bi.RetailPaymentMethod = b.Name;
                    bi.CurrencyId = b.Cat_CurrencyId_FK;
                    bi.RetailPaymentMethodId = b.Id;
                    bi.ExchangeRate = b.Currency.ExchangeRate;
                    if (b.Id == 1)
                    {
                        if (_BoxCutItemRepository.GetAll().Any(w => w.BoxCut.WHS_WarehouseId_FK == WS.Id && w.Created_Date >= time && w.Cat_RetailPaymentMethodId_FK == b.Id))
                        {
                            R = WS.Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0).Sum(s => s.Total);
                        }
                        bi.Total = decimal.Round(R, 2);
                    }
                    if (_SA_POSPaymentsMethodRepository.GetAll().Any(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                            && w.SA_POS.BoxCutPOS.Count() == 0 && w.SA_POS.Cat_BranchOfficeId_FK == WarhouseId
                            && w.Created_Date >= time))
                        if (_SA_POSPaymentsMethodRepository.GetAll().Any(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                            && w.SA_POS.BoxCutPOS.Count() == 0
                            && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == WarhouseId))
                        {
                            bi.TotalSystem = _SA_POSPaymentsMethodRepository.GetAll().Where(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                            && w.SA_POS.BoxCutPOS.Count() == 0
                            && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == WarhouseId)
                                .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);
                        }
                        else
                            bi.TotalSystem = 0;

                    if (bi.Total > bi.TotalSystem)
                        bi.Total = decimal.Round(bi.TotalSystem, 2); ;

                    Model.BoxCutItemVM.Add(bi);
                }
                Model.Total = Model.BoxCutItemVM.Sum(s => s.Total);
                Model.TotalSystem = Model.BoxCutItemVM.Sum(s => s.TotalSystem);
                Model.WithdrawalBillVM = new List<WithdrawalBillVM>();
                Model.WHS_WarehouseId_FK = WarhouseId;
                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM();
                    WB.CurrencyBillId = b.Id;
                    WB.Bill = b.Name;
                    WB.Total = WS.Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0).SelectMany(s => s.WithdrawalBill).Where(w => w.Cat_CurrencyBillId_FK == b.Id).Sum(s => s.Total);
                    WB.CurrencyBillCode = Convert.ToDecimal(b.Code);
                    WB.MontoTotal = WB.Total * WB.CurrencyBillCode;
                    Model.WithdrawalBillVM.Add(WB);
                }

                //if (Model.TotalSystem == 0)
                //{
                //    return RedirectToAction("IndexBC");
                //}
            }
            catch
            {
                return RedirectToAction("IndexBC");
            }

            return View("BoxCut", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoxCut(BoxCutVM Model)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCut";
            ViewBag.ValEfect = false;
            ViewBag.E = "";
            ViewBag.CB = "";
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {
                int? Max = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanyConfigPOS.MaximumBoxCutVal;
                int? Min = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanyConfigPOS.MinimBoxCutVal;

                decimal MaxPor = Max == null ? (decimal)1.10 : (Max.Value / 100);
                decimal MinPor = Min == null ? (decimal).90 : (Min.Value / 100);

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");

                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);

                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                }
                else
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, null);
                }

                DateTime time = DateTime.Now.Date;
                Warehouse WS = _WarehouseRepository.GetSingle(s => s.Id == Model.WHS_WarehouseId_FK);
                Model.WithdrawalBillVM = new List<WithdrawalBillVM>();
                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM();
                    WB.CurrencyBillId = b.Id;
                    WB.Bill = b.Name;
                    WB.Total = WS.Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0).SelectMany(s => s.WithdrawalBill).Where(w => w.Cat_CurrencyBillId_FK == b.Id).Sum(s => s.Total);
                    WB.CurrencyBillCode = Convert.ToDecimal(b.Code);
                    WB.MontoTotal = WB.Total * WB.CurrencyBillCode;
                    Model.WithdrawalBillVM.Add(WB);
                }


                var mont = Model.BoxCutItemVM.Sum(s => s.TotalSystem) * MinPor;
                var Maxmont = Model.BoxCutItemVM.Sum(s => s.TotalSystem) * MaxPor;
                Model.Total = Model.BoxCutItemVM.Sum(s => s.Total * s.ExchangeRate);
                Model.TotalSystem = Model.BoxCutItemVM.Sum(s => s.TotalSystem);

                int index = 0;
                bool Error = false;
                foreach (var b in Model.BoxCutItemVM)
                {
                    var montItem = b.TotalSystem * (decimal)0.90;
                    var MaxmontItem = b.TotalSystem * (decimal)1.10;

                    if ((b.Total * b.ExchangeRate) < montItem)
                    {
                        ModelState.AddModelError("BoxCutItemVM[" + index + "].Total", "Se debe registrar mínimo el 90% del total del sistema.");
                        Error = true;
                    }
                    else if ((b.Total * b.ExchangeRate) > MaxmontItem)
                    {
                        ModelState.AddModelError("BoxCutItemVM[" + index + "].Total", "Se debe registrar máximo el 110% del total del sistema.");
                        Error = true;
                    }
                    index++;
                }

                if (_BoxCutRepository.GetAll().Any(a => a.WHS_WarehouseId_FK == Model.WHS_WarehouseId_FK && a.Folio == Model.Folio))
                {
                    ModelState.AddModelError("WHS_WarehouseId_FK", "El corte ya existe en el sistema");
                    Error = true;
                }

                if (Error)
                {
                    return View(Model);
                }

                if (Model.Total < mont)
                {
                    ModelState.AddModelError("", "Se debe registrar mínimo el 90% del total del sistema.");
                    return View(Model);
                }
                else if (Model.Total > Maxmont)
                {
                    ModelState.AddModelError("", "Se debe registrar máximo el 110% del total del sistema.");
                    return View(Model);
                }


                BoxCut BC = new BoxCut();
                BC.Complet = true;
                BC.Status = StatusBoxCut.Incompleto;
                BC.Created_Date = DateTime.Now;
                BC.Created_User = CurrentUserId;
                BC.Folio = Model.Folio;
                BC.Difference = Model.BoxCutItemVM.Sum(s => s.Total) - Model.BoxCutItemVM.Sum(s => s.TotalSystem);
                BC.WHS_WarehouseId_FK = Model.WHS_WarehouseId_FK;

                foreach (var w in WS.Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0))
                {
                    BoxCutWithdrawal BCW = new BoxCutWithdrawal();
                    BCW.POS_WithdrawalId_FK = w.Id;
                    BC.BoxCutWithdrawal.Add(BCW);
                }

                foreach (var b in _SA_POSRepository.GetAll().Where(w => w.Cat_BranchOfficeId_FK == WS.Id
                  && w.BoxCutPOS.Count() == 0
                  && w.Created_Date >= time))
                {
                    BoxCutPOS BCI = new BoxCutPOS();
                    BCI.SA_POSId_FK = b.Id;
                    BC.BoxCutPOS.Add(BCI);
                }

                foreach (var b in Model.BoxCutItemVM)
                {
                    BoxCutItem BCI = new BoxCutItem();
                    BCI.Created_Date = DateTime.Now;
                    BCI.Created_User = CurrentUserId;
                    BCI.Cat_RetailPaymentMethodId_FK = b.RetailPaymentMethodId;
                    BCI.Total = b.Total;
                    BCI.TotalSystem = b.TotalSystem;
                    BCI.ExchangeRate = b.ExchangeRate;
                    BC.BoxCutItem.Add(BCI);
                }

                _BoxCutRepository.Add(BC);
                _unitOfWork.Commit();

                return RedirectToAction("IndexBC");
            }
            catch { }

            return View(Model);
        }

        public ActionResult BoxCutDetail(int Id, int TabNumber = 1)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCutDetail";
            ViewBag.Audit = true;
            ViewBag.POS_Corte_Regreso = false;
            ViewBag.POS_Cortes_Completo = false;
            BoxCutVM Model = new BoxCutVM();
            ViewBag.ValEfect = false;
            ViewBag.E = "";
            ViewBag.CB = "";
            //ViewBag.WayToPay = _IComboBox.GetWayToPayCXC(true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {

                if (User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Supervisor"))
                    ViewBag.Audit = false;

                if (User.IsInRole("POS_Corte_Regreso") || User.IsInRole("Admin"))
                    ViewBag.POS_Corte_Regreso = true;

                if (User.IsInRole("POS_Cortes_Completo") || User.IsInRole("Admin"))
                    ViewBag.POS_Cortes_Completo = true;

                var BC = _BoxCutRepository.GetSingle(s => s.Id == Id);
                Model = new BoxCutVM(BC);
                Model.TabNumber = ViewBag.Audit == true && (BC.Status != StatusBoxCut.SinDeposito && BC.Status != StatusBoxCut.Completo) ? 1 : TabNumber;


                DateTime time = BC.Created_Date.Date;
                DateTime Endtime = BC.Created_Date.Date.AddHours(23).AddMinutes(59);
                Model.WithdrawalBillVM = new List<WithdrawalBillVM>();
                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM();
                    WB.CurrencyBillId = b.Id;
                    WB.Bill = b.Name;
                    WB.Total = BC.BoxCutWithdrawal.SelectMany(s => s.Withdrawal.WithdrawalBill).Where(w => w.Cat_CurrencyBillId_FK == b.Id).Sum(s => s.Total);
                    WB.CurrencyBillCode = Convert.ToDecimal(b.Code);
                    WB.MontoTotal = WB.Total * WB.CurrencyBillCode;
                    Model.WithdrawalBillVM.Add(WB);
                }

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == Model.WHS_WarehouseId_FK + "");
            }
            catch { }

            return View("BoxCut", Model);
        }

        public ActionResult BoxCutEdit(int Id)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCutDetail";
            ViewBag.Audit = true;
            ViewBag.POS_Corte_Regreso = false;
            ViewBag.POS_Cortes_Completo = false;
            BoxCutVM Model = new BoxCutVM();
            ViewBag.ValEfect = false;
            ViewBag.E = "";
            ViewBag.CB = "";
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {
                if (!(User.IsInRole("POS_Cortes") || User.IsInRole("Admin")))
                    return RedirectToAction("IndexBC");

                if (User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Supervisor"))
                    ViewBag.Audit = false;

                if (User.IsInRole("POS_Corte_Regreso") || User.IsInRole("Admin"))
                    ViewBag.POS_Corte_Regreso = true;

                if (User.IsInRole("POS_Cortes_Completo") || User.IsInRole("Admin"))
                    ViewBag.POS_Cortes_Completo = true;

                var BC = _BoxCutRepository.GetSingle(s => s.Id == Id);
                Model = new BoxCutVM(BC);
                Model.TabNumber = 1;


                DateTime time = BC.Created_Date.Date;
                DateTime Endtime = BC.Created_Date.Date.AddHours(23).AddMinutes(59);
                Model.WithdrawalBillVM = new List<WithdrawalBillVM>();

                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM
                    {
                        CurrencyBillId = b.Id,
                        Bill = b.Name,
                        Total = BC.BoxCutWithdrawal.SelectMany(s => s.Withdrawal.WithdrawalBill).Where(w => w.Cat_CurrencyBillId_FK == b.Id).Sum(s => s.Total),
                        CurrencyBillCode = Convert.ToDecimal(b.Code)
                    };
                    WB.MontoTotal = WB.Total * WB.CurrencyBillCode;
                    Model.WithdrawalBillVM.Add(WB);
                }

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == Model.WHS_WarehouseId_FK + "");
            }
            catch { }

            return View("BoxCutEdit", Model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoxCutEdit(BoxCutVM Model)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCut";
            ViewBag.ValEfect = false;
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.E = "";
            ViewBag.CB = "";
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == Model.WHS_WarehouseId_FK + "");

                var mont = Model.BoxCutItemVM.Sum(s => s.TotalSystem) * (decimal)0.90;
                var Maxmont = Model.BoxCutItemVM.Sum(s => s.TotalSystem) * (decimal)1.10;
                Model.Total = Model.BoxCutItemVM.Sum(s => s.Total * s.ExchangeRate);
                Model.TotalSystem = Model.BoxCutItemVM.Sum(s => s.TotalSystem);
                if (Model.Total < mont)
                {
                    ModelState.AddModelError("", "Se debe registrar mínimo el 90% del total del sistema.");
                    return View(Model);
                }
                else if (Model.Total > Maxmont)
                {
                    ModelState.AddModelError("", "Se debe registrar máximo el 110% del total del sistema.");
                    return View(Model);
                }

                foreach (var b in Model.BoxCutItemVM)
                {
                    BoxCutItem BCI = _BoxCutItemRepository.GetSingle(s => s.Id == b.Id);
                    BCI.Total = b.Total;
                    BCI.Modified_Date = DateTime.Now;
                    BCI.Modified_User = CurrentUserId;
                    _BoxCutItemRepository.Edit(BCI);
                }

                _unitOfWork.Commit();

                return RedirectToAction("IndexBC");
            }
            catch { }

            return View(Model);
        }

        public ActionResult SaveBoxCutTransaccion()
        {
            try
            {
                BankTransactionVM BKT = new BankTransactionVM();
                int BoxCutId = Convert.ToInt32(Request.Form["BoxCutId"]);
                BKT.BankId = Convert.ToInt32(Request.Form["BankId"]);
                BKT.Concept = Convert.ToString(Request.Form["Concept"]);
                BKT.BankReferent = Convert.ToString(Request.Form["BankReferent"]);
                BKT.DateBank = Convert.ToDateTime(Request.Form["DateBank"]);
                BKT.Deposit = Convert.ToDecimal(Request.Form["Deposit"]);
                BKT.OperationNumber = Convert.ToString(Request.Form["OperationNumber"]);
                BKT.PaymethodsId = Convert.ToInt32(Request.Form["PaymethodsId"]);
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    BKT.FilePDF = Request.Files[i];
                }

                BankTransaction NewBT = new BankTransaction();
                var BC = _BoxCutRepository.GetSingle(s => s.Id == BoxCutId);
                var BK = _BankRepository.GetSingle(s => s.Id == BKT.BankId);
                BKT.TypeTransactionId = 3;
                Decimal DepositBK = 0;
                if (BK.Currency.ExchangeRate == 1)
                {
                    DepositBK = BKT.Deposit.Value;
                    BKT.ExchangeRate = 1;
                }


                NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                BK.Balance = BK.Balance + Decimal.Round(DepositBK, 2);
                BKT.Withdraw = 0;
                BKT.Deposit = DepositBK;
                NewBT.UpdateBankTransaction(BKT, CurrentUserId, true);
                NewBT.Concept = BC.Warehouse.Name;
                NewBT.OperationNumber = string.Format("{0}{1}{2}", "1", BC.Warehouse.Code, BC.Folio.ToString("D6"));
                NewBT.Cat_AccountId_FK = null;
                NewBT.ExchangeRate = BKT.ExchangeRate <= 0 ? 1 : BKT.ExchangeRate;
                NewBT.Balance = BK.Balance;

                if (BKT.FilePDF != null)
                {

                    int fileSize = BKT.FilePDF.ContentLength;
                    string fileName = BKT.FilePDF.FileName;
                    string mimeType = BKT.FilePDF.ContentType;
                    System.IO.Stream fileStream = BKT.FilePDF.InputStream;


                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + BK.Id + @"\" + NewBT.Folio + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    BKT.FilePDF.SaveAs(FileDirect + fileName);

                    Bank_File NewFiles = new Bank_File();
                    NewFiles.Created_User = CurrentUserId;
                    NewFiles.Created_Date = DateTime.Now;
                    NewFiles.Name = fileName;
                    NewFiles.Comment = fileName;
                    NewBT.Bank_File.Add(NewFiles);
                }


                BK.BankTransaction.Add(NewBT);
                _BankRepository.Edit(BK);
                _unitOfWork.Commit();

                BoxCutTransaction BCT = new BoxCutTransaction();
                BCT.ExchangeRate = BKT.ExchangeRate;
                BCT.Bk_BankTransactionId_FK = NewBT.Id;
                BCT.Amount = BKT.Deposit.Value;
                BC.BoxCutTransaction.Add(BCT);
                _BoxCutRepository.Edit(BC);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch { }

            return Json(0);
        }
         
        #region ManualJob

        public ActionResult BoxCutGeneration()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoxCutGeneration(DateTime DateStart)
        {

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true
                    && w.Id == CurrentCompanyId))
                    {
                        string timeConf = e.CompanyConfigPOS.BC_Time1;
                        TimeSpan ConfTimer1 = new TimeSpan(Convert.ToInt32(timeConf) - 1, 0, 0);
                        TimeSpan ConfTimer2 = new TimeSpan(Convert.ToInt32(timeConf), 50, 0);


                        DateTime time = DateStart.Date;
                        DateTime Endtime = DateStart.Date.AddHours(23).AddMinutes(55);
                        List<Warehouse> items = _context.Warehouse
                            .Where(w => w.Cat_CompanyId_FK == e.Id && w.BranchType.Code == "2" && w.Active == true).ToList();
                        foreach (var item in items)
                        {
                            decimal P = 0, R = 0;
                            try
                            {

                                if (_context.SA_POSPaymentsMethod.Where(w => w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                   && w.Cat_RetailPaymentMethodId_FK == 1
                                   && w.SA_POS.BoxCutPOS.Count() == 0
                                   && (w.Created_Date >= time && w.Created_Date <= Endtime)).Count() != 0)
                                {
                                    #region Validacion y Alta de retiro 

                                    try
                                    {
                                        P = _context.SA_POSPaymentsMethod.Where(w => w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                      && w.Cat_RetailPaymentMethodId_FK == 1
                                      && w.SA_POS.BoxCutPOS.Count() == 0
                                      && (w.Created_Date >= time && w.Created_Date <= Endtime)).Sum(s => s.Amount);
                                    }
                                    catch
                                    { }
                                    R = item.Withdrawal.Where(w => w.Created_Date >= time && w.Created_Date <= Endtime && w.BoxCutWithdrawal.Count() == 0).Sum(s => s.Total);

                                    if (P != R)
                                    {

                                        var CurrentFolio = _context.Withdrawal.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                        && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;
                                        //(P - R)
                                        Withdrawal W = new Withdrawal();
                                        W.Folio = CurrentFolio + 1;
                                        W.Total = (P - R);
                                        W.Created_Date = Endtime;
                                        W.Created_User = 1;
                                        W.WHS_WarehouseId_FK = item.Id;

                                        List<WithdrawalBillVM> CB = new List<WithdrawalBillVM>();
                                        foreach (var b in _context.CurrencyBill.Where(w => w.Cat_CurrencyId_FK == 1))
                                        {
                                            WithdrawalBill WB = new WithdrawalBill();
                                            WB.Total = b.Code == "1" ? (P - R) : 0;
                                            WB.Cat_CurrencyBillId_FK = b.Id;
                                            WB.Created_Date = Endtime;
                                            WB.Created_User = 1;
                                            W.WithdrawalBill.Add(WB);
                                        }
                                        _context.Withdrawal.Add(W);
                                    }
                                    #endregion
                                    #region Alta de Corte de Caja
                                    var CurrentFolioBoxCut = _context.BoxCut.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                    && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;

                                    BoxCut BC = new BoxCut();
                                    BC.Complet = true;
                                    BC.Status = StatusBoxCut.Automatico;
                                    BC.Created_Date = Endtime;
                                    BC.Created_User = 1;
                                    BC.Folio = CurrentFolioBoxCut + 1;
                                    BC.WHS_WarehouseId_FK = item.Id;
                                    BC.Difference = 0;

                                    foreach (var b in _context.RetailPaymentMethod.Where(w => w.Active == true && w.Cat_CompanyId_FK == item.Cat_CompanyId_FK))
                                    {
                                        BoxCutItem BCI = new BoxCutItem();

                                        if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                               && w.SA_POS.BoxCutPOS.Count() == 0 && w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                               && (w.Created_Date >= time && w.Created_Date <= Endtime)))
                                            if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                && w.SA_POS.BoxCutPOS.Count() == 0
                                                && (w.Created_Date >= time && w.Created_Date <= Endtime) && w.SA_POS.Cat_BranchOfficeId_FK == item.Id))
                                            {

                                                BCI.TotalSystem = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                             && w.SA_POS.BoxCutPOS.Count() == 0
                                             && (w.Created_Date >= time && w.Created_Date <= Endtime) && w.SA_POS.Cat_BranchOfficeId_FK == item.Id).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);
                                                if (b.Currency.ExchangeRate != 1)
                                                {
                                                    BCI.Total = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                     && w.SA_POS.BoxCutPOS.Count() == 0
                                                     && (w.Created_Date >= time && w.Created_Date <= Endtime) && w.SA_POS.Cat_BranchOfficeId_FK == item.Id).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.Amount * -1) : s.Amount);
                                                }
                                                else
                                                {
                                                    BCI.Total = BCI.TotalSystem;
                                                }
                                            }
                                            else
                                            {
                                                BCI.TotalSystem = 0;
                                                BCI.Total = 0;
                                            }


                                        BCI.Created_Date = Endtime;
                                        BCI.Created_User = 1;
                                        BCI.Cat_RetailPaymentMethodId_FK = b.Id;
                                        BCI.ExchangeRate = b.Currency.ExchangeRate;
                                        BC.BoxCutItem.Add(BCI);
                                    }

                                    #endregion Alta de Corte de Caja
                                    foreach (var w in _context.Warehouse.Single(s => s.Id == item.Id).Withdrawal.Where(w => (w.Created_Date >= time && w.Created_Date <= Endtime) && w.BoxCutWithdrawal.Count() == 0))
                                    {
                                        BoxCutWithdrawal BCW = new BoxCutWithdrawal();
                                        BCW.POS_WithdrawalId_FK = w.Id;
                                        if (w.Id != 0)
                                            BC.BoxCutWithdrawal.Add(BCW);
                                    }

                                    foreach (var b in _context.SA_POS.Where(w => w.Cat_BranchOfficeId_FK == item.Id
                                      && w.BoxCutPOS.Count() == 0
                                      && (w.Created_Date >= time && w.Created_Date <= Endtime)))
                                    {
                                        BoxCutPOS BCI = new BoxCutPOS();
                                        BCI.SA_POSId_FK = b.Id;
                                        BC.BoxCutPOS.Add(BCI);
                                    }

                                    _context.BoxCut.Add(BC);
                                }
                                else
                                if (_context.SA_POSPaymentsMethod.Where(w => w.SA_POS.Cat_BranchOfficeId_FK == item.Id                                    
                                   && w.SA_POS.BoxCutPOS.Count() == 0
                                   && (w.Created_Date >= time && w.Created_Date <= Endtime)).Count() != 0)
                                {
                                    #region Alta de Corte de Caja
                                    var CurrentFolioBoxCut = _context.BoxCut.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                    && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;

                                    BoxCut BC = new BoxCut();
                                    BC.Complet = true;
                                    BC.Status = StatusBoxCut.Automatico;
                                    BC.Created_Date = Endtime;
                                    BC.Created_User = 1;
                                    BC.Folio = CurrentFolioBoxCut + 1;
                                    BC.WHS_WarehouseId_FK = item.Id;
                                    BC.Difference = 0;

                                    foreach (var b in _context.RetailPaymentMethod.Where(w => w.Active == true && w.Cat_CompanyId_FK == item.Cat_CompanyId_FK))
                                    {
                                        BoxCutItem BCI = new BoxCutItem();

                                        if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                               && w.SA_POS.BoxCutPOS.Count() == 0 && w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                               && (w.Created_Date >= time && w.Created_Date <= Endtime)))
                                            if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                && w.SA_POS.BoxCutPOS.Count() == 0
                                                && (w.Created_Date >= time && w.Created_Date <= Endtime) && w.SA_POS.Cat_BranchOfficeId_FK == item.Id))
                                            {

                                                BCI.TotalSystem = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                             && w.SA_POS.BoxCutPOS.Count() == 0
                                             && (w.Created_Date >= time && w.Created_Date <= Endtime) && w.SA_POS.Cat_BranchOfficeId_FK == item.Id).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);
                                                if (b.Currency.ExchangeRate != 1)
                                                {
                                                    BCI.Total = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                     && w.SA_POS.BoxCutPOS.Count() == 0
                                                     && (w.Created_Date >= time && w.Created_Date <= Endtime) && w.SA_POS.Cat_BranchOfficeId_FK == item.Id).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.Amount * -1) : s.Amount);
                                                }
                                                else
                                                {
                                                    BCI.Total = BCI.TotalSystem;
                                                }
                                            }
                                            else
                                            {
                                                BCI.TotalSystem = 0;
                                                BCI.Total = 0;
                                            }


                                        BCI.Created_Date = Endtime;
                                        BCI.Created_User = 1;
                                        BCI.Cat_RetailPaymentMethodId_FK = b.Id;
                                        BCI.ExchangeRate = b.Currency.ExchangeRate;
                                        BC.BoxCutItem.Add(BCI);
                                    }

                                    foreach (var b in _context.SA_POS.Where(w => w.Cat_BranchOfficeId_FK == item.Id
                                      && w.BoxCutPOS.Count() == 0
                                      && (w.Created_Date >= time && w.Created_Date <= Endtime)))
                                    {
                                        BoxCutPOS BCI = new BoxCutPOS();
                                        BCI.SA_POSId_FK = b.Id;
                                        BC.BoxCutPOS.Add(BCI);
                                    }

                                    _context.BoxCut.Add(BC);
                                    #endregion Alta de Corte de Caja
                                }
                                if (_context.BoxCut.Where(w => w.WHS_WarehouseId_FK == item.Id
                                   && (w.Created_Date >= time && w.Created_Date <= Endtime)).Count() == 0)
                                {
                                    #region Alta de Corte de Caja
                                    var CurrentFolioBoxCut = _context.BoxCut.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                    && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;

                                    BoxCut BC = new BoxCut();
                                    BC.Complet = true;
                                    BC.Status = StatusBoxCut.Automatico;
                                    BC.Created_Date = Endtime;
                                    BC.Created_User = 1;
                                    BC.Folio = CurrentFolioBoxCut + 1;
                                    BC.WHS_WarehouseId_FK = item.Id;
                                    BC.Difference = 0;

                                    //foreach (var b in _context.RetailPaymentMethod.Where(w => w.Active == true && w.Cat_CompanyId_FK == item.Cat_CompanyId_FK))
                                    //{
                                    //    BoxCutItem BCI = new BoxCutItem();

                                    //    BCI.TotalSystem = 0;
                                    //    BCI.Total = 0;
                                    //    BCI.Created_Date = Endtime;
                                    //    BCI.Created_User = 1;
                                    //    BCI.Cat_RetailPaymentMethodId_FK = b.Id;
                                    //    BCI.ExchangeRate = b.Currency.ExchangeRate;
                                    //    BC.BoxCutItem.Add(BCI);

                                    //    _context.BoxCut.Add(BC);
                                    //}


                                    foreach (var b in _context.RetailPaymentMethod.Where(w => w.Active == true && w.Cat_CompanyId_FK == item.Cat_CompanyId_FK))
                                    {
                                        BoxCutItem BCI = new BoxCutItem();

                                        if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                               && w.SA_POS.BoxCutPOS.Count() == 0 && w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                               && (w.Created_Date >= time && w.Created_Date <= Endtime)))
                                            if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                && w.SA_POS.BoxCutPOS.Count() == 0
                                                && (w.Created_Date >= time && w.Created_Date <= Endtime) && w.SA_POS.Cat_BranchOfficeId_FK == item.Id))
                                            {

                                                BCI.TotalSystem = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                             && w.SA_POS.BoxCutPOS.Count() == 0
                                             && (w.Created_Date >= time && w.Created_Date <= Endtime) && w.SA_POS.Cat_BranchOfficeId_FK == item.Id).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);
                                                if (b.Currency.ExchangeRate != 1)
                                                {
                                                    BCI.Total = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                     && w.SA_POS.BoxCutPOS.Count() == 0
                                                     && (w.Created_Date >= time && w.Created_Date <= Endtime) && w.SA_POS.Cat_BranchOfficeId_FK == item.Id).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.Amount * -1) : s.Amount);
                                                }
                                                else
                                                {
                                                    BCI.Total = BCI.TotalSystem;
                                                }
                                            }
                                            else
                                            {
                                                BCI.TotalSystem = 0;
                                                BCI.Total = 0;
                                            }


                                        BCI.Created_Date = Endtime;
                                        BCI.Created_User = 1;
                                        BCI.Cat_RetailPaymentMethodId_FK = b.Id;
                                        BCI.ExchangeRate = b.Currency.ExchangeRate;
                                        BC.BoxCutItem.Add(BCI);
                                    }

                                    foreach (var b in _context.SA_POS.Where(w => w.Cat_BranchOfficeId_FK == item.Id
                                      && w.BoxCutPOS.Count() == 0
                                      && (w.Created_Date >= time && w.Created_Date <= Endtime)))
                                    {
                                        BoxCutPOS BCI = new BoxCutPOS();
                                        BCI.SA_POSId_FK = b.Id;
                                        BC.BoxCutPOS.Add(BCI);
                                    }

                                    _context.BoxCut.Add(BC);
                                    #endregion Alta de Corte de Caja
                                }

                            }
                            catch (Exception es)
                            { }
                        }
                    }
                    _context.SaveChanges();
                }
                using (ERPContext _context = new ERPContext())
                {
                    DateTime time = DateStart.Date;
                    DateTime Endtime = DateStart.Date.AddHours(23).AddMinutes(55);

                    foreach (var BC in
                        _context.BoxCut.Where(w => w.Created_Date >= time && w.Created_Date <= Endtime
                            && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                        ).ToList())
                    {
                        foreach (var w in _context.Warehouse.Single(s => s.Id == BC.WHS_WarehouseId_FK).Withdrawal.Where(w => (w.Created_Date >= time && w.Created_Date <= Endtime) && w.BoxCutWithdrawal.Count() == 0))
                        {
                            BoxCutWithdrawal BCW = new BoxCutWithdrawal();
                            BCW.POS_WithdrawalId_FK = w.Id;
                            if (w.Id != 0)
                                BC.BoxCutWithdrawal.Add(BCW);
                        }
                    }
                    _context.SaveChanges();
                }

            }
            catch (Exception e)
            { }
            return View();
        }

        #endregion


        #region ManualPlyce 
        public ActionResult ManualAdvancePolyce(int Id)
        {
            ViewBag.Result = "";
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            BankTransactionVM VM = new BankTransactionVM();
            VM.Id = Id;
            VM.DateBank = DateTime.Now;
            VM.ExchangeRate = 1;
            Policy Policy = CreatePolicy140(Id);
            VM.PolicyVM = new PolicyVM(Policy);
            foreach (var p in VM.PolicyVM.PolicyItems)
            {
                VM.Concept = p.Concept;
                if (p.Account != "")
                    p.AccountWithDescription = _IPolicyService._Helpers.GetAccount(p.Account).Description;
            }

            return View(VM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ManualAdvancePolyce(BankTransactionVM vm)
        {
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ModelState.Clear();

            if (vm.Concept == "" || vm.Concept == null)
            {
                ModelState.AddModelError("Concept", Resource.Required);
            }

            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;


                if (Period == 0)
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    if (Convert.ToDateTime(vm.DateBank) < StartDate)
                        ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                }
                else
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                    if (Convert.ToDateTime(vm.DateBank) < StartDate)
                        ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                }

                if (ModelState.IsValid)
                {

                    if (vm.PolicyVM.PolicyItems.Sum(s => s.Ammount1) == vm.PolicyVM.PolicyItems.Sum(s => s.Ammount2))
                    {
                        #region Póliza  

                        Policy Policy = new Policy();
                        Policy.Concept = vm.Concept;
                        Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Ingresos);
                        Policy.RecordType = 140;
                        Policy.Sys_PolicyProcessTypeId_FK = 140;
                        Policy.OriginalDate = vm.DateBank;

                        List<PolicyItem> PolicyItems = new List<PolicyItem>();
                        foreach (PolicyItemVM PolicyItemVM in vm.PolicyVM.PolicyItems)
                        {
                            PolicyItems.Add(new PolicyItem
                            {
                                Account = PolicyItemVM.Account,
                                Concept = PolicyItemVM.Concept,
                                MovementType = PolicyItemVM.MovementType,
                                Ammount = PolicyItemVM.MovementType == 1 ? PolicyItemVM.Ammount1 : PolicyItemVM.Ammount2,
                                DETREFERENCIA = PolicyItemVM.Reference,
                                DETUUID = PolicyItemVM.UUID,
                            });
                        }
                        Policy.PolicyItems = PolicyItems;
                        _IPolicyService._Helpers._UUIDS = "";
                        foreach (var uuid in Policy.PolicyItems.Where(w=> w.DETUUID!="" && w.DETUUID != null).Select(s=> s.DETUUID).Distinct())
                        { 
                            _IPolicyService._Helpers._UUIDS += uuid + ","; 
                        } 

                        int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, vm.Id.Value);
                        if (newId != 0)
                        {

                            var Pol = _SyncPOLRepository.GetSingle(s => s.Id == newId);
                            Pol.Status = 4;
                            Pol.Sys_SyncPOLStatusId_FK = 4;
                            _unitOfWork.Commit();

                            return RedirectToAction("Detail", "Accounting", new { id = newId, Area = "Sync" });
                        }
                        else
                        {
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                        }

                        #endregion
                    }
                    else
                    {
                        ModelState.AddModelError("", "El cargo y abono deben ser los mismos");
                    }


                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Action = "ManualAdvancePolyce";

            ViewBag.Template = _IComboBox.GetPolicyTemplate(CurrentCompanyId);

            return View("ManualAdvancePolyce", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePolicy(BankTransactionVM vm, int? deleteItem)
        {
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ModelState.Clear();
            try
            {
                if (deleteItem != null)
                {
                    vm.PolicyVM.PolicyItems.RemoveAt(deleteItem.Value);
                }
                else
                {
                    if (vm.PolicyVM.Account != null)
                    {

                        var items = vm.PolicyVM.PolicyItems;
                        vm.PolicyVM.PolicyItems = null;
                        vm.PolicyVM.PolicyItems = items;

                        int c0 = Convert.ToInt32(vm.PolicyVM.Account);
                        Account Account = _AccountRepository.GetSingle(m => m.Id == c0);
                        string CuentaContable = string.Format("{0}{1}{2}{3}"
                        , Account.Position1
                        , Account.Position2
                        , Account.Position3
                        , Account.Position4
                        );

                        decimal ImporteCargo = Convert.ToDecimal(vm.PolicyVM.Ammount);
                        decimal ImporteAbono = Convert.ToDecimal(vm.PolicyVM.Ammount2);
                        int TipoMovimiento = ImporteCargo > ImporteAbono ? 1 : 2;


                        PolicyItemVM PolicyItem = new PolicyItemVM
                        {
                            Id = vm.PolicyVM.PolicyItems == null ? 1 : vm.PolicyVM.PolicyItems.Count() + 1,
                            Account = CuentaContable,
                            AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description),
                            Ammount = TipoMovimiento == 1 ? ImporteCargo : ImporteAbono,
                            Ammount1 = ImporteCargo,
                            Ammount2 = ImporteAbono,
                            Concept = vm.PolicyVM.Concept2,
                            Reference = vm.PolicyVM.Reference, 
                            MovementType = TipoMovimiento
                        };

                        if (vm.PolicyVM.PolicyItems == null)
                            vm.PolicyVM.PolicyItems = new List<PolicyItemVM>();

                        vm.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItem));
                    }
                }

            }
            catch { }

            vm.PolicyVM.Ammount = 0;
            vm.PolicyVM.Ammount2 = 0;
            vm.PolicyVM.Concept2 = "";
            vm.PolicyVM.Account = "";


            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);

            return View("ManualAdvancePolyce", vm);
        }


        public Policy CreatePolicy140(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 140;
            _IPolicyService._Helpers._CompanyId = CurrentCompanyId;
            Policy Policy = new Policy();
            _IPolicyService._Helpers._UUIDS = "";
            try
            {
                var CorteCaja = _BoxCutRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (CorteCaja == null)
                    return Policy;


                if (_IPolicyService._Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, CorteCaja.Warehouse.Cat_CompanyId_FK))
                    return Policy;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                Policy = new Policy
                {
                    Concept = "Corte de Caja: " + string.Format("{0}{1}{2}", "1", CorteCaja.Warehouse.Code, CorteCaja.Folio.ToString("D6")) + " " + CorteCaja.Warehouse.Name,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Ingresos),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = CorteCaja.Created_Date
                };

                #region CuentasGenerales
                int AccountPGId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 1).Cat_AccountId_FK;


                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 2).Cat_AccountId_FK;


                int AccountIVA8CId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 3).Cat_AccountId_FK;


                int AccountDesId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 4).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 5).Cat_AccountId_FK;


                int AccountIVA16CId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 6).Cat_AccountId_FK;

                int AccountPajoyCTercerosCId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 7).Cat_AccountId_FK;

                int AccountPaguitosCId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 26).Cat_AccountId_FK;

                int AccountCOBROS_EMPLEADOSId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 27).Cat_AccountId_FK;

                int AccountAPARTADOSId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 28).Cat_AccountId_FK;

                int AccountCREDITOTOTALId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 29).Cat_AccountId_FK;

                int AccountCREDITOTOTALFINACIADOId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 31).Cat_AccountId_FK;
                #endregion
                decimal totalFac = 0;
                decimal totalClient = 0;
                decimal totalDescu = 0;
                decimal totalPaguitos = 0;

                decimal totalefv = 0;
                decimal totalefvCorte = 0;
                decimal totalDiferencia = 0;
                decimal totalApartado = 0;
                decimal totalCreditoTotal = 0;
                decimal totalCreditoTotalEQP = 0;

                totalefvCorte = CorteCaja.BoxCutItem.Where(w => w.RetailPaymentMethod.Code == "EFVO" || w.RetailPaymentMethod.Code == "DOLARES").Sum(s => s.Total);

                totalApartado = CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "ABONO").Sum(s => s.SA_POS.Total);

                totalCreditoTotal = CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "SORIANA_CT" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "SORIANA_CT")
                   .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                         .Where(w => w.RetailPaymentMethod.Code != "CREDITO")
                          .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalCreditoTotal += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "PAGOCTOTAL" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "PAGOCTOTAL")
                            .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                            .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalCreditoTotal += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "PAGPUBCRE" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "PAGPUBCRE")
                            .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                            .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalCreditoTotal += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "VTAPUBCRE" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "VTAPUBCRE")
                            .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                           .Where(w => w.RetailPaymentMethod.Code != "CREDITO")
                            .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalCreditoTotal += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "VTACTOTAL" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "VTACTOTAL")
                            .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                           .Where(w => w.RetailPaymentMethod.Code != "CREDITO")
                            .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalDescu += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code != "CAN").SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                           .Where(w => w.Cat_TPVId_FK == null && w.RetailPaymentMethod.Code != "CREDITO"
                           && w.RetailPaymentMethod.Code != "EFVO"
                           && w.RetailPaymentMethod.Code != "CLUB_PAGO")
                           .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);


                totalPaguitos = CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code != "CAN").Where(w => w.SA_POS.RetailTypeSale.Code == "CREDITOTEL"
                || w.SA_POS.RetailTypeSale.Code == "PAGOTELCEL").SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                           .Where(w => w.Cat_TPVId_FK == null && w.RetailPaymentMethod.Code != "CREDITO")
                           .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                foreach (var BI in CorteCaja.BoxCutPOS.Where(w => w.SA_POS.SA_POSInvoice != null &&
                (w.SA_POS.RetailTypeSale.Code == "MENUDEO"
                || w.SA_POS.RetailTypeSale.Code == "APARTADO"
                || w.SA_POS.RetailTypeSale.Code == "VTACTOTAL"
                || w.SA_POS.RetailTypeSale.Code == "POSTPAGOTE"
                || w.SA_POS.RetailTypeSale.Code == "PREPAGOTEL"
                || w.SA_POS.RetailTypeSale.Code == "TIEMPOAIRE"
                || w.SA_POS.RetailTypeSale.Code == "VENTACHIPS"
                || w.SA_POS.RetailTypeSale.Code == "SORCONTADO"
                || w.SA_POS.RetailTypeSale.Code == "VTAPUBCRE")).Select(w => w.SA_POS.SA_POSInvoice.CFDI_Invoice).Distinct())
                {
                    if (BI.Customer.Code != "21189" && BI.Customer.Code != "52938" && BI.Customer.Code != "11")
                    {
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _IPolicyService._Helpers.GetAccountString(AccountPGId),
                            Ammount = BI.Total * BI.ExchangeRate,
                            MovementType = 2,
                            Concept = Policy.Concept,
                            DETREFERENCIA = string.Format("{0}-{1}", BI.Company.CompanyStartFolio.PrefixInvoice, BI.Folio),
                            DETUUID = BI.UUID
                        });

                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _IPolicyService._Helpers.GetAccountString(BI.IVA == 8 ? AccountIVA8NCId : AccountIVA16NCId),
                            Ammount = BI.SubTotal * (BI.IVA / 100) * BI.ExchangeRate,
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETREFERENCIA = string.Format("{0}-{1}", BI.Company.CompanyStartFolio.PrefixInvoice, BI.Folio),
                            DETUUID = BI.UUID
                        });

                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _IPolicyService._Helpers.GetAccountString(BI.IVA == 8 ? AccountIVA8CId : AccountIVA16CId),
                            Ammount = BI.SubTotal * (BI.IVA / 100) * BI.ExchangeRate,
                            MovementType = 2,
                            Concept = Policy.Concept,
                            DETREFERENCIA = string.Format("{0}-{1}", BI.Company.CompanyStartFolio.PrefixInvoice, BI.Folio),
                            DETUUID = BI.UUID
                        });
                        totalFac += BI.Total;
                    }
                }

                foreach (var BI in CorteCaja.BoxCutPOS.Where(w => w.SA_POS.SA_POSInvoice != null && (w.SA_POS.SA_POSInvoice.CFDI_Invoice.Cat_TypeInvoiceId_FK == 2 || w.SA_POS.SA_POSInvoice.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3))
                    .Select(w => w.SA_POS.SA_POSInvoice.CFDI_Invoice).Distinct())
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _IPolicyService._Helpers.GetAccountString(AccountPGId),
                        Ammount = BI.Total * BI.ExchangeRate,
                        MovementType = 1,
                        Concept = Policy.Concept,
                        DETREFERENCIA = string.Format("{0}-{1}", BI.Company.CompanyStartFolio.PrefixCreditNote, BI.Folio),
                        DETUUID = BI.UUID
                    });

                    totalFac -= BI.Total;
                }

                foreach (var BI in CorteCaja.BoxCutTransaction)
                {
                    if (BI.BankTransaction.RetailPaymentMethod.Code == "EFVO" || BI.BankTransaction.RetailPaymentMethod.Code == "DOLARES")
                    {
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _IPolicyService._Helpers.GetAccountString(BI.BankTransaction.Bank.Cat_AccountId_FK),
                            Ammount = BI.BankTransaction.Deposit,
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETREFERENCIA = BI.BankTransaction.Date_Bank.Value.ToShortDateString()
                        });
                        totalClient += BI.BankTransaction.Deposit;
                        totalefv += BI.BankTransaction.Deposit;
                    }
                    else
                    {
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _IPolicyService._Helpers.GetAccountString(BI.BankTransaction.Bank.Cat_AccountId_FK),
                            Ammount = BI.BankTransaction.Deposit,
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETREFERENCIA = BI.BankTransaction.BankReferent
                        });
                        totalClient += BI.BankTransaction.Deposit;
                    }
                }

                if (totalPaguitos != 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _IPolicyService._Helpers.GetAccountString(AccountPaguitosCId),
                        Ammount = totalPaguitos,
                        MovementType = 2,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "PAGUITOS"
                    });
                }

                if (totalDescu != 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _IPolicyService._Helpers.GetAccountString(AccountDesId),
                        Ammount = totalDescu,
                        MovementType = 1,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "PAYJOY"
                    });
                }

                if (totalApartado != 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _IPolicyService._Helpers.GetAccountString(AccountAPARTADOSId),
                        Ammount = totalApartado,
                        MovementType = 2,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "APARTADOS"
                    });
                }

                if (totalefv != totalefvCorte)
                {
                    totalDiferencia = totalefv - totalefvCorte;

                    decimal Diferrencia = System.Math.Abs(totalDiferencia);

                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = totalDiferencia < (decimal)-100 ? _IPolicyService._Helpers.GetAccountString(AccountCOBROS_EMPLEADOSId) : _IPolicyService._Helpers.GetAccountString(CorteCaja.Warehouse.Cat_AccountId_FK),
                        Ammount = totalDiferencia > 0 ? totalDiferencia : totalDiferencia * -1,
                        MovementType = totalDiferencia > 0 ? 2 : 1,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "DIFERENCIA"
                    });
                }

                if (totalCreditoTotal != 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _IPolicyService._Helpers.GetAccountString(AccountCREDITOTOTALId),
                        Ammount = totalCreditoTotal,
                        MovementType = 2,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "CREDITO TOTAL"
                    });
                    if (totalCreditoTotalEQP != 0)
                    {
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _IPolicyService._Helpers.GetAccountString(AccountCREDITOTOTALFINACIADOId),
                            Ammount = totalCreditoTotalEQP,
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETREFERENCIA = "FINANCIADO"
                        });
                    }
                }

                if ((totalClient - totalFac + totalDescu - totalPaguitos - totalDiferencia - totalApartado - totalCreditoTotal + totalCreditoTotalEQP) > 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _IPolicyService._Helpers.GetAccountString(AccountPajoyCTercerosCId),
                        Ammount = totalClient - totalFac + totalDescu - totalPaguitos - totalDiferencia - totalApartado - totalCreditoTotal + totalCreditoTotalEQP,
                        MovementType = 2,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "PAYJOY"
                    });
                }
            }
            catch (Exception ex) { _IPolicyService._Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return Policy;

        }
        #endregion

        #region Reporte

        public ActionResult ReportBC()
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            var BoxCut = new List<BoxCut>();
            List<ReportBCVM> Result = new List<ReportBCVM>();

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
            try
            {
                DateTime StartDate = getMonday(DateTime.Now);
                DateTime EndDate = getSunday(DateTime.Now).AddHours(23).AddMinutes(59);

                if (User.IsInRole("POS_Supervisor"))
                {
                    BoxCut = _BoxCutRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                       && w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId).ToList();

                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    List<WarehouseVM> WVM = new List<WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Cat_PlazaId_FK == CurrentUserPlazaId && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2"))
                    {
                        WVM.Add(new WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM;
                }
                else
                if (User.IsInRole("POS_Coordinador"))
                {
                    BoxCut = _BoxCutRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                       && w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId).ToList();

                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");


                    List<WarehouseVM> WVM = new List<WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Cat_ZoneId_FK == CurrentUserZoneId && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2"))
                    {
                        WVM.Add(new WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM;
                }
                else
                {
                    BoxCut = _BoxCutRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId).ToList();

                    List<WarehouseVM> WVM = new List<WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2").AsParallel())
                    {
                        WVM.Add(new WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM;
                }

                for (int i = 0; i < 7; i++)
                {
                    ReportBCVM RB = new ReportBCVM();
                    RB.DayWeek = StartDate.AddDays(i);
                    RB.BoxCut = new List<BoxCutVM>();
                    DateTime EndDateW = RB.DayWeek.AddHours(23).AddMinutes(59);
                    foreach (var I in BoxCut.Where(w => (w.Created_Date >= RB.DayWeek && w.Created_Date <= EndDateW)
                    && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId).AsParallel())
                    {
                        RB.BoxCut.Add(new BoxCutVM(I, true));
                    }
                    Result.Add(RB);
                }
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportBC(DateTime Week, int? Zone, int? Division,
            int? State, int? City,
            int? Plaza)
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            var BoxCut = new List<BoxCut>();
            List<ReportBCVM> Result = new List<ReportBCVM>();

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);

            ViewBag.CityId = City;
            ViewBag.PlazaId = Plaza;
            try
            {
                DateTime StartDate = getMonday(Week);
                DateTime EndDate = getSunday(Week).AddHours(23).AddMinutes(59); ;


                if (User.IsInRole("POS_Supervisor"))
                {
                    BoxCut = _BoxCutRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                       && w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId).ToList();

                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    List<WarehouseVM> WVM = new List<WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Cat_PlazaId_FK == CurrentUserPlazaId && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId
                     && (Zone == null || w.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Cat_DivisionId_FK == Division)
                    && (State == null || w.City.Cat_StateId_FK == State)
                    && (City == null || w.Cat_CityId_FK == City)
                    && w.BranchType.Code == "2"))
                    {
                        WVM.Add(new WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM;
                } else
                if (User.IsInRole("POS_Coordinador"))
                {
                    BoxCut = _BoxCutRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                       && w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId).ToList();

                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");


                    List<WarehouseVM> WVM = new List<WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Cat_ZoneId_FK == CurrentUserZoneId && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId
                  && (Plaza == null || w.Cat_PlazaId_FK == Plaza)
                 && (Division == null || w.Cat_DivisionId_FK == Division)
                 && (State == null || w.City.Cat_StateId_FK == State)
                 && (City == null || w.Cat_CityId_FK == City)
                 && w.BranchType.Code == "2"))
                    {
                        WVM.Add(new WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM;
                }
                else
                {
                    BoxCut = _BoxCutRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                    && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId).ToList();

                    List<WarehouseVM> WVM = new List<WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId
                     && (Zone == null || w.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.City.Cat_StateId_FK == State)
                    && (City == null || w.Cat_CityId_FK == City)
                    && w.BranchType.Code == "2"))
                    {
                        WVM.Add(new WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM;
                }

                for (int i = 0; i < 7; i++)
                {
                    ReportBCVM RB = new ReportBCVM();
                    RB.DayWeek = StartDate.AddDays(i);
                    RB.BoxCut = new List<BoxCutVM>();
                    DateTime EndDateW = RB.DayWeek.AddHours(23).AddMinutes(59);
                    RB.BoxCut.AddRange(BoxCut.Where(w => (w.Created_Date >= RB.DayWeek && w.Created_Date <= EndDateW)).Select(s => new BoxCutVM(s, 1)));
                    Result.Add(RB);
                }
            }
            catch { }

            return View(Result);
        }


        public ActionResult ReportBCBank()
        {
            List<BankTransactionVM> Result = new List<BankTransactionVM>();
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportBCBank(DateTime StartDate, DateTime EndDate,
            int? Zone, int? Division, int? BankId, int? WarehouseId,
            int? State, int? City,
            int? Plaza)
        {

            List<BankTransactionVM> Result = new List<BankTransactionVM>();
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
            try
            {
                DateTime DateE = EndDate.Date.AddDays(1);
                foreach (var b in _BankTransactionRepository.GetAll().Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                 && (w.Date_Bank >= StartDate && w.Date_Bank <= DateE)
                 && (w.Cat_BankId_FK == BankId || BankId == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.WHS_WarehouseId_FK == WarehouseId || WarehouseId == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_ZoneId_FK == Zone || Zone == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_DivisionId_FK == Division || Division == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_PlazaId_FK == Plaza || Plaza == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_CityId_FK == City || City == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.City.Cat_StateId_FK == State || State == null)
                 && w.BoxCutTransaction.Count() != 0))
                {
                    Result.Add(new BankTransactionVM(b));
                }
            }
            catch (Exception e)
            { }

            return View(Result);
        }


        public ActionResult ReportCashRegisterClosingImages()
        {
            List<BankTransactionVM> Result = new List<BankTransactionVM>();
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportCashRegisterClosingImages(DateTime StartDate, DateTime EndDate,
            int? Zone, int? Division, int? BankId, int? WarehouseId,
            int? State, int? City,
            int? Plaza)
        {

            List<BankTransactionVM> Result = new List<BankTransactionVM>();
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
            try
            {
                DateTime DateE = EndDate.Date.AddDays(1);
                foreach (var b in _BankTransactionRepository.GetAll().Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                 && (w.Date_Bank >= StartDate && w.Date_Bank <= DateE)
                 && (w.Cat_BankId_FK == BankId || BankId == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.WHS_WarehouseId_FK == WarehouseId || WarehouseId == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_ZoneId_FK == Zone || Zone == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_DivisionId_FK == Division || Division == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_PlazaId_FK == Plaza || Plaza == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_CityId_FK == City || City == null)
                 && w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.City.Cat_StateId_FK == State || State == null)
                 && w.BoxCutTransaction.Count() != 0))
                {
                    Result.Add(new BankTransactionVM(b));
                }
            }
            catch (Exception e)
            { }

            return View(Result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]


        //public ActionResult DownLoadDopcuments(string InvoicesAut)
        //{
        //    try
        //    {
        //        // Parametro: [["158873","148869"],["158878","995533"]]
        //        var items = JsonConvert.DeserializeObject<List<List<string>>>(InvoicesAut);

        //        if (items == null || items.Count == 0)
        //            return Json(new { ok = false, msg = "No se recibieron datos válidos" });

        //        string targetFolder = Server.MapPath(@"~\Files\DownloadDocs\");

        //        if (!Directory.Exists(targetFolder))
        //            Directory.CreateDirectory(targetFolder);

        //        List<string> filesCopied = new List<string>();

        //        foreach (var item in items)
        //        {
        //            int transactionId = int.Parse(item[0]);   
        //            string folio = item[1];                   


        //            var trans = _BankTransactionRepository.GetAll()
        //                .FirstOrDefault(t => t.Id == transactionId);

        //            if (trans == null)
        //                continue;

        //            int bankId = trans.Cat_BankId_FK;


        //            var docs = _Bank_FileRepository.GetAll()
        //                .Where(f => f.BK_BankTransactionId_FK == transactionId)
        //                .ToList();

        //            foreach (var doc in docs)
        //            {
        //                if (doc == null) continue;


        //                string sourcePath = Path.Combine(
        //                        CurrentPathFiles,             // \Files\
        //                        CurrentCompanyId.ToString(),  // 1
        //                        "BK",
        //                        bankId.ToString(),            // Ej. 99
        //                        folio,                        // Ej. 148869
        //                        doc.Name                      // nombre real desde BD
        //                );


        //                if (System.IO.File.Exists(sourcePath))
        //                {
        //                    string destPath = Path.Combine(targetFolder, doc.Name);
        //                    System.IO.File.Copy(sourcePath, destPath, true);
        //                    filesCopied.Add(destPath);
        //                }
        //            }
        //        }

        //        return Json(new { ok = true, files = filesCopied }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { ok = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
        //    }
        //}





        public ActionResult DownLoadDopcuments(string InvoicesAut, DateTime StartDate, DateTime EndDate)
        {
            try
            {
                
                var items = JsonConvert.DeserializeObject<List<List<string>>>(InvoicesAut);

                if (items == null || items.Count == 0)
                    return Json(new { ok = false, msg = "Datos vacíos" });

              
                string mesInicio = StartDate.ToString("MMMM", new CultureInfo("es-ES"));
                string mesFin = EndDate.ToString("MMMM", new CultureInfo("es-ES"));

                mesInicio = char.ToUpper(mesInicio[0]) + mesInicio.Substring(1);
                mesFin = char.ToUpper(mesFin[0]) + mesFin.Substring(1);

                string folderName = $"{mesInicio}-{mesFin}";


                string basePath = Server.MapPath(@"~\Files\" + CurrentCompanyId + @"\ReportCashRegister\");



                string outerFolder = Path.Combine(basePath, "TempZip");

                if (Directory.Exists(outerFolder))
                    Directory.Delete(outerFolder, true);

                Directory.CreateDirectory(outerFolder);

               
                string targetFolder = Path.Combine(outerFolder, folderName);
                Directory.CreateDirectory(targetFolder);

                List<string> filesCopied = new List<string>();

             
                var allTrans = _BankTransactionRepository.GetAll().ToList();
                var allFiles = _Bank_FileRepository.GetAll().ToList();

               
                foreach (var item in items)
                {
                    int transactionId = int.Parse(item[0]);
                    string folio = item[1];

                    var trans = allTrans.FirstOrDefault(t => t.Id == transactionId);
                    if (trans == null) continue;

                    int bankId = trans.Cat_BankId_FK;

                    var docs = allFiles.Where(f => f.BK_BankTransactionId_FK == transactionId).ToList();

                    foreach (var doc in docs)
                    {
                        string sourcePath = Path.Combine(
                            CurrentPathFiles,
                            CurrentCompanyId.ToString(),
                            "BK",
                            bankId.ToString(),
                            folio,
                            doc.Name
                        );

                        if (!System.IO.File.Exists(sourcePath))
                            continue;


                        string newFileName = $"{doc.BankTransaction.Date_Bank:yyyyMMdd}_{doc.BankTransaction.OperationNumber}_{doc.Name}";
                        string destPath = Path.Combine(targetFolder, newFileName);

                        System.IO.File.Copy(sourcePath, destPath, true);

                        filesCopied.Add(destPath);
                    }

                }

              
                string zipName = folderName + ".zip";
                string zipPath = Path.Combine(basePath, zipName);

                if (System.IO.File.Exists(zipPath))
                    System.IO.File.Delete(zipPath);

                ZipFile.CreateFromDirectory(outerFolder, zipPath);

              
                Directory.Delete(outerFolder, true);


                //byte[] fileBytes = System.IO.File.ReadAllBytes(zipPath);
                //return File(fileBytes, "application/zip", zipName);

                return Json(new { ok = true, msg = "Documentos generados correctamente en el servidor.", file = zipName },
                        JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { ok = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult ReportPayments()
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethodBC(CurrentCompanyId, true, true);
            ViewBag.Status = CbmStatus;
            List<BC_ReportPaymentsVM> Result = new List<BC_ReportPaymentsVM>();
            try
            {
                DateTime StarDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime EndDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1);
                List<int> WarehouseId = new List<int>();
                List<BC_ReportPaymentsBranchVM> _Branch = _WarehouseRepository.FindBy(w => w.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                           w.Active == true &&
                                                                                           w.BranchType.Code == "2")
                                                                               .ToList()
                                                                               .Select(s => new BC_ReportPaymentsBranchVM {
                                                                                   Branch = s.Code + " | " + s.Name,
                                                                                   BranchId = s.Id }).ToList();



                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    _Branch = _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId && w.Id == CurrentUserWarehouseId
                        && w.Active == true && w.BranchType.Code == "2").ToList().Select(s => new BC_ReportPaymentsBranchVM { Branch = s.Code + " | " + s.Name, BranchId = s.Id }).ToList();
                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    _Branch = _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId && w.Cat_PlazaId_FK == CurrentUserPlazaId
                       && w.Active == true && w.BranchType.Code == "2").ToList().Select(s => new BC_ReportPaymentsBranchVM { Branch = s.Code + " | " + s.Name, BranchId = s.Id }).ToList();
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    _Branch = _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId && w.Cat_ZoneId_FK == CurrentUserZoneId
                      && w.Active == true && w.BranchType.Code == "2").ToList().Select(s => new BC_ReportPaymentsBranchVM { Branch = s.Code + " | " + s.Name, BranchId = s.Id }).ToList();
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                }

                List<int> BranchId = _Branch.Select(s => s.BranchId).ToList();

                for (var i = 0; i < EndDate.Day; i++)
                {
                    BC_ReportPaymentsVM model = new BC_ReportPaymentsVM
                    {
                        Branch = _Branch,
                        Date = StarDate.AddDays(i)
                    };

                    DateTime Start = model.Date.Date;
                    DateTime End = Start.Date.AddDays(1);
                    model.Items = _BoxCutRepository.FindBy(w => w.Created_Date >= Start && w.Created_Date <= End && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId && BranchId.Contains(w.WHS_WarehouseId_FK)).ToList()
                        .Select(s => new BC_ReportPaymentsItemVM(s)).ToList();
                    Result.Add(model);
                }


            }
            catch
            { }

            return View(Result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportPayments(DateTime DateStart,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethodBC(CurrentCompanyId, true, true);
            ViewBag.Status = CbmStatus;
            List<BC_ReportPaymentsVM> Result = new List<BC_ReportPaymentsVM>();
            try
            {
                DateTime StarDate = new DateTime(DateStart.Year, DateStart.Month, 1);
                DateTime EndDate = new DateTime(DateStart.Year, DateStart.Month, 1).AddMonths(1).AddDays(-1);

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                    Warehouse = CurrentUserWarehouseId;
                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
                    Plaza = CurrentUserPlazaId;
                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    Zone = CurrentUserZoneId;
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                }


                List<BC_ReportPaymentsBranchVM> _Branch = _WarehouseRepository.GetAll()
                    .Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.Id == Warehouse || Warehouse == null)
                    && (w.Cat_ZoneId_FK == Zone || Zone == null)
                    && (w.Cat_DivisionId_FK == Division || Division == null)
                    && (w.Cat_PlazaId_FK == Plaza || Plaza == null)
                    && (State == null || w.City.Cat_StateId_FK == State)
                    && (City == null || w.Cat_CityId_FK == City)
                    && (w.Cat_PlazaId_FK == Plaza || Plaza == null)
                    && (w.Cat_PlazaId_FK == Plaza || Plaza == null)
                    && (w.Cat_BranchClassificationId_FK == BranchClassification || BranchClassification == null)
                    && (w.Cat_BranchTypeId_FK == BranchType || BranchType == null)
                    && w.BranchType.Code == "2"
                    && w.Active == true).ToList().Select(s => new BC_ReportPaymentsBranchVM { Branch = s.Code + " | " + s.Name, BranchId = s.Id }).ToList();

                List<int> _BranchId = _Branch.Select(s => s.BranchId).ToList();

                for (var i = 0; i < EndDate.Day; i++)
                {
                    BC_ReportPaymentsVM model = new BC_ReportPaymentsVM();
                    model.Branch = _Branch;
                    model.Date = StarDate.AddDays(i);
                    DateTime Start = model.Date.Date;
                    DateTime End = Start.Date.AddDays(1);
                    model.Items = _BoxCutRepository.GetAll()
                        .Where(w => w.Created_Date >= Start && w.Created_Date <= End && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                        && _BranchId.Contains(w.WHS_WarehouseId_FK)).ToList()
                        .Select(s => new BC_ReportPaymentsItemVM(s)).ToList();
                    Result.Add(model);
                }


            }
            catch
            { }

            return View(Result);
        }
        #endregion

        #region AutomaticPolicy

        public ActionResult BoxCutPolicy()
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ICollection<BoxCutVM> Result = new List<BoxCutVM>();
            try
            {
                ViewBag.NewBC = true;
                DateTime StartDate = DateTime.Now.Date.AddDays(-1);
                DateTime EndDate = DateTime.Now;
                foreach (var item in _BoxCutRepository.GetAll()
                       .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate
                       && (w.Status == StatusBoxCut.Completo || w.Status == StatusBoxCut.Discrepancia)) && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    var bc = new BoxCutVM(item, "");
                    Result.Add(bc);
                }
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoxCutPolicy(DateTime DateStart, DateTime DateEnd,
            int? Warehouse, int Policy)
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);


            ICollection<BoxCutVM> Result = new List<BoxCutVM>();
            List<int> Ids = new List<int>();
            DateEnd = DateEnd.AddDays(1);
            DateTime DateStartPol = DateStart.AddMonths(-1);
            DateTime DateEndPol = DateEnd.AddMonths(1);
            try
            {
                if (Policy == 1 || Policy == 2)
                {
                    Ids = _SyncPOLRepository.GetAll().Where(w =>
                    (w.Record_Original_Date >= DateStartPol && w.Record_Original_Date <= DateEndPol)
                    && w.Sys_PolicyProcessTypeId_FK == 140).Select(s => s.ReferenceId)
                        .ToList();
                }

                var ResultBC = _BoxCutRepository.GetAll()
                .Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                && (w.Status == StatusBoxCut.Completo || w.Status == StatusBoxCut.Discrepancia)).ToList()
                .Where(w =>
                ((Policy == 1 && !Ids.Contains(w.Id))
                || (Policy == 2 && Ids.Contains(w.Id))
                || Ids.Count() == 0)).ToList();

                foreach (var item in ResultBC)
                {
                    var bc = new BoxCutVM(item, "");
                    Result.Add(bc);
                }

                //if (Policy == 1)
                //    Result = Result.Where(w => w.Policy == false).ToList();
                //if (Policy == 2)
                //    Result = Result.Where(w => w.Policy == true).ToList();
            }
            catch (Exception e)
            { }

            return View(Result);
        }

        [HttpPost]
        public ActionResult CreatePolicyAuto(List<int> list)
        {
            try
            {
                foreach (var id in list)
                {
                    _IPolicyService.CreatePolicy(140, id, CurrentCompanyId);
                }

                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }
        [HttpPost]
        public ActionResult ChangePolicyStatus(List<int> list)
        {
            try
            {
                foreach (var item in _SyncPOLRepository.GetAll().Where(w => w.Status == 4 && list.Contains(w.ReferenceId) && w.Sys_PolicyProcessTypeId_FK == 140))
                {
                    item.Status = 100;
                    item.Sys_SyncPOLStatusId_FK = 100;
                }
                _unitOfWork.Commit();

                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }
        #endregion
        #endregion

        #region BoxCut2

        public ActionResult BoxCutV2()
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCutV2";
            BoxCutVM Model = new BoxCutVM();
            decimal P = 0, R = 0;
            ViewBag.ValEfect = false;
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {

                Warehouse WS = _WarehouseRepository.GetSingle(s => s.Id == CurrentUserWarehouseId);
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);

                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                }
                else
                {
                    if (User.IsInRole("Admin"))
                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, null);
                    else

                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                }
            }
            catch
            {
                return RedirectToAction("IndexBC");
            }

            return View("V2/BoxCutV2", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoxCutLoadV2(int WarhouseId)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCutV2";
            BoxCutVM Model = new BoxCutVM(); 
            ViewBag.ValEfect = false;
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");

                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);

                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                }
                else
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, null);
                }

                DateTime time = DateTime.Now.Date;
                Warehouse WS = _WarehouseRepository.GetSingle(s => s.Id == WarhouseId);
                
                Model.Folio = NextFolioBC(WarhouseId);
                Model.FolioS = "1" + WS.Code + Model.Folio.ToString("D6");

                foreach (var b in _RetailPaymentMethodRepository.GetAll().Where(w => w.ReturnFolioRequired == false && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    BoxCutItemVM bi = new BoxCutItemVM();
                    bi.RetailPaymentMethod = b.Name;
                    bi.RPMCode = b.Code;
                    bi.CurrencyId = b.Cat_CurrencyId_FK;
                    bi.RetailPaymentMethodId = b.Id;
                    bi.ExchangeRate = b.Currency.ExchangeRate;
                   
                    if (_SA_POSPaymentsMethodRepository.GetAll().Any(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                            && w.SA_POS.BoxCutPOS.Count() == 0 && w.SA_POS.Cat_BranchOfficeId_FK == WarhouseId
                            && w.Created_Date >= time))
                        if (_SA_POSPaymentsMethodRepository.GetAll().Any(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                            && w.SA_POS.BoxCutPOS.Count() == 0
                            && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == WarhouseId))
                        {
                            bi.TotalSystem = _SA_POSPaymentsMethodRepository.GetAll().Where(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                            && w.SA_POS.BoxCutPOS.Count() == 0
                            && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == WarhouseId)
                                .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);
                        }
                        else
                            bi.TotalSystem = 0;

                  
                    if (bi.Total > bi.TotalSystem)
                        bi.Total = decimal.Round(bi.TotalSystem, 2);

                    if (b.Code == "CREDITO")
                        bi.Total = bi.TotalSystem;

                    Model.BoxCutItemVM.Add(bi);
                }
                Model.Total = Model.BoxCutItemVM.Sum(s => s.Total);
                Model.TotalSystem = Model.BoxCutItemVM.Sum(s => s.TotalSystem);
                Model.WithdrawalBillVM = new List<WithdrawalBillVM>();
                Model.WHS_WarehouseId_FK = WarhouseId;
                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM();
                    WB.CurrencyBillId = b.Id;
                    WB.Bill = b.Name;
                    WB.Total = WS.Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0).SelectMany(s => s.WithdrawalBill).Where(w => w.Cat_CurrencyBillId_FK == b.Id).Sum(s => s.Total);
                    WB.CurrencyBillCode = Convert.ToDecimal(b.Code);
                    WB.MontoTotal = WB.Total * WB.CurrencyBillCode;
                    Model.WithdrawalBillVM.Add(WB);
                } 
            }
            catch
            {
                return RedirectToAction("IndexBC");
            }

            return View("V2/BoxCutV2", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoxCutV2(BoxCutVM Model)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCutV2";
            ViewBag.ValEfect = false;
            ViewBag.E = "";
            ViewBag.CB = "";
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {
                int EFVO_ID = _RetailPaymentMethodRepository.GetSingle(s => s.Code == "EFVO" && s.Cat_CompanyId_FK == CurrentCompanyId && s.Active == true).Id;

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");

                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);

                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                }
                else
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, null);
                }

                #region Validaciones
                DateTime time = DateTime.Now.Date;
                Warehouse WS = _WarehouseRepository.GetSingle(s => s.Id == Model.WHS_WarehouseId_FK);
                 
                var mont = Model.BoxCutItemVM.Sum(s => s.TotalSystem) * (decimal)0.90;
                var Maxmont = Model.BoxCutItemVM.Sum(s => s.TotalSystem) * (decimal)1.10;
                Model.Total = Model.BoxCutItemVM.Sum(s => s.Total * s.ExchangeRate);
                Model.TotalSystem = Model.BoxCutItemVM.Sum(s => s.TotalSystem);

                int index = 0;
                bool Error = false;
                foreach (var b in Model.BoxCutItemVM)
                {
                    var montItem = b.TotalSystem * (decimal)0.90;
                    var MaxmontItem = b.TotalSystem * (decimal)1.10;

                    if ((b.Total * b.ExchangeRate) < montItem)
                    {
                        ModelState.AddModelError("BoxCutItemVM[" + index + "].Total", "Se debe registrar mínimo el 90% del total del sistema.");
                        Error = true;
                    }
                    else if ((b.Total * b.ExchangeRate) > MaxmontItem)
                    {
                        ModelState.AddModelError("BoxCutItemVM[" + index + "].Total", "Se debe registrar máximo el 110% del total del sistema.");
                        Error = true;
                    }
                    index++;
                }

                if (_BoxCutRepository.GetAll().Any(a => a.WHS_WarehouseId_FK == Model.WHS_WarehouseId_FK && a.Folio == Model.Folio))
                {
                    ModelState.AddModelError("WHS_WarehouseId_FK", "El corte ya existe en el sistema");
                    Error = true;
                } 
                if (Model.Total < mont)
                {
                    ModelState.AddModelError("", "Se debe registrar mínimo el 90% del total del sistema.");
                    Error = true;
                }
                else if (Model.Total > Maxmont)
                {
                    ModelState.AddModelError("", "Se debe registrar máximo el 110% del total del sistema.");
                    Error = true;
                }

                if (Model.WithdrawalBillVM.Sum(s => s.Total*s.CurrencyBillCode) != Model.BoxCutItemVM.Where(w => w.RetailPaymentMethodId == EFVO_ID).Sum(s => s.Total))
                {
                    ModelState.AddModelError("", "El monto del retiro debe ser igual al efectivo capturado");
                    Error = true;
                }

                if (Error)
                { 
                    return View("V2/BoxCutV2", Model);
                }
                #endregion

                using (TransactionScope scope = new TransactionScope())
                {
                    #region AltaDeCorte
                    BoxCut BC = new BoxCut();
                    BC.Complet = true;
                    BC.Status = StatusBoxCut.Incompleto;
                    BC.Created_Date = DateTime.Now;
                    BC.Created_User = CurrentUserId;
                    BC.Folio = Model.Folio;
                    BC.Difference = Model.BoxCutItemVM.Sum(s => s.Total) - Model.BoxCutItemVM.Sum(s => s.TotalSystem);
                    BC.WHS_WarehouseId_FK = Model.WHS_WarehouseId_FK;

                    DateTime now = Date_Now(WS.TimeZoneId);
                    Withdrawal W = new Withdrawal();
                    W.Folio = NextFolioW(WS.Id);
                    W.Total = Model.WithdrawalBillVM.Sum(s => s.Total);
                    W.Created_Date = now;
                    W.Created_User = CurrentUserId;
                    W.WHS_WarehouseId_FK = WS.Id;

                    foreach (var c in Model.WithdrawalBillVM)
                    {
                        WithdrawalBill WB = new WithdrawalBill();
                        WB.Total = c.Total;
                        WB.Cat_CurrencyBillId_FK = c.CurrencyBillId;
                        WB.Created_Date = now;
                        WB.Created_User = CurrentUserId;
                        W.WithdrawalBill.Add(WB);
                    }
                    _WithdrawalRepository.Add(W);
                    _unitOfWork.Commit();
                    BoxCutWithdrawal BCW = new BoxCutWithdrawal();
                    BCW.POS_WithdrawalId_FK = W.Id;
                    BC.BoxCutWithdrawal.Add(BCW);

                    foreach (var b in _SA_POSRepository.GetAll().Where(w => w.Cat_BranchOfficeId_FK == WS.Id
                      && w.BoxCutPOS.Count() == 0
                      && w.Created_Date >= time))
                    {
                        BoxCutPOS BCI = new BoxCutPOS();
                        BCI.SA_POSId_FK = b.Id;
                        BC.BoxCutPOS.Add(BCI);
                    }

                    foreach (var b in Model.BoxCutItemVM)
                    {
                        BoxCutItem BCI = new BoxCutItem();
                        BCI.Created_Date = DateTime.Now;
                        BCI.Created_User = CurrentUserId;
                        BCI.Cat_RetailPaymentMethodId_FK = b.RetailPaymentMethodId;
                        BCI.Total = b.Total;
                        BCI.TotalSystem = b.TotalSystem;
                        BCI.ExchangeRate = b.ExchangeRate;
                        BC.BoxCutItem.Add(BCI);
                    }

                    _BoxCutRepository.Add(BC);
                    _unitOfWork.Commit();
                    #endregion
                     
                    scope.Complete();
                }
                return RedirectToAction("IndexBC");
            }
            catch (Exception e)
            { }

            return View("V2/BoxCutV2", Model);
        }
         
        public ActionResult BoxCutDetailV2(int Id, int TabNumber = 1)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCutDetailV2";
            ViewBag.Audit = true;
            ViewBag.POS_Corte_Regreso = false;
            ViewBag.POS_Cortes_Completo = false;
            BoxCutVM Model = new BoxCutVM();
            ViewBag.ValEfect = false;
            ViewBag.E = "";
            ViewBag.CB = ""; 
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor");
            try
            {

                if (User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Supervisor"))
                    ViewBag.Audit = false;

                if (User.IsInRole("POS_Corte_Regreso") || User.IsInRole("Admin"))
                    ViewBag.POS_Corte_Regreso = true;

                if (User.IsInRole("POS_Cortes_Completo") || User.IsInRole("Admin"))
                    ViewBag.POS_Cortes_Completo = true;

                var BC = _BoxCutRepository.GetSingle(s => s.Id == Id);
                Model = new BoxCutVM(BC);
                Model.TabNumber = ViewBag.Audit == true && (BC.Status != StatusBoxCut.SinDeposito && BC.Status != StatusBoxCut.Completo) ? 1 : TabNumber;

             

                DateTime time = BC.Created_Date.Date;
                DateTime Endtime = BC.Created_Date.Date.AddHours(23).AddMinutes(59);
                Model.WithdrawalBillVM = new List<WithdrawalBillVM>();
                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM();
                    WB.CurrencyBillId = b.Id;
                    WB.Bill = b.Name;
                    WB.Total = BC.BoxCutWithdrawal.SelectMany(s => s.Withdrawal.WithdrawalBill).Where(w => w.Cat_CurrencyBillId_FK == b.Id).Sum(s => s.Total);
                    WB.CurrencyBillCode = Convert.ToDecimal(b.Code);
                    WB.MontoTotal = WB.Total * WB.CurrencyBillCode;
                    Model.WithdrawalBillVM.Add(WB);
                }

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == Model.WHS_WarehouseId_FK + "");
            }
            catch { }

            return View("V2/BoxCutV2", Model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoxCutDetailV2(BoxCutVM Model)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.BoxCutDepositMax = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.BoxCutDepositMax;
            ViewBag.Action = "BoxCutDetailV2";
            ViewBag.Audit = true;
            ViewBag.POS_Corte_Regreso = false;
            ViewBag.POS_Cortes_Completo = false; 
            ViewBag.ValEfect = false;
            ViewBag.E = "";
            ViewBag.CB = "";
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.POS_Vendedor = User.IsInRole("POS_Vendedor"); 
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == Model.WHS_WarehouseId_FK + "");
            try
            {

                if (User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Supervisor"))
                    ViewBag.Audit = false;

                if (User.IsInRole("POS_Corte_Regreso") || User.IsInRole("Admin"))
                    ViewBag.POS_Corte_Regreso = true;

                if (User.IsInRole("POS_Cortes_Completo") || User.IsInRole("Admin"))
                    ViewBag.POS_Cortes_Completo = true;

                var BC = _BoxCutRepository.GetSingle(s => s.Id == Model.Id);
                BC.Comment = Model.Comment;
                BC.Modified_Date = DateTime.Now;
                BC.Modified_User = CurrentUserId;
                Model.StatusId = BC.Status;
                foreach (var C in Model.BoxCutItemVM.Where(w => w.Concilation != 0))
                {
                    var BI = _BoxCutItemRepository.GetSingle(s => s.Id == C.Id);
                    BI.Concilation = C.Concilation;
                    BI.ItsConcilation = true;
                    BI.Modified_Date = DateTime.Now;
                    BI.Modified_User = CurrentUserId;
                }

                if (Model.BoxCutItemVM.Where(w => w.ConcilationBC == true).Sum(s => s.Total) != Model.BoxCutItemVM.Where(w => w.ConcilationBC == true).Sum(s => s.Concilation))
                    BC.Status = StatusBoxCut.Discrepancia;
                else
                    BC.Status = StatusBoxCut.Completo;

                _unitOfWork.Commit();
                return RedirectToAction("IndexBC");
            }
            catch { }

            return View("V2/BoxCutV2", Model);
        }

        #endregion

        #region Ajax
        [HttpPost]
        public ActionResult ValLimitEfect(int Id)
        {
            decimal P = 0;
            decimal R = 0;
            decimal E = 0;
            decimal MinRetiro = 0;
            List<WithdrawalBillVM> CB = new List<WithdrawalBillVM>();
            List<ArqueoItemVM> AI = new List<ArqueoItemVM>();
            try
            {

                var W = _WarehouseRepository.GetSingle(s => s.Id == Id);
                DateTime time = Date_Now(W.TimeZoneId).Date;
                DateTime now = Date_Now(W.TimeZoneId);


                //if (W.BranchType.Code!="2")
                //{
                //    return Json(new { LC = 0, A = 0, P = R, CB = CB, E = E });
                //}

                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM();
                    WB.CurrencyBillId = b.Id;
                    WB.Bill = b.Name;
                    WB.CurrencyBillCode = Convert.ToDecimal(b.Code);
                    CB.Add(WB);
                }

                if (!User.IsInRole("POS_Vendedor") && !User.IsInRole("POS_Auditor") && !User.IsInRole("POS_Supervisor"))
                {
                    return Json(new { LC = 0, A = 0, P = R, CB = CB, E = E });
                }
                else
                {
                    var C = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    try
                    {
                        P = _SA_POSPaymentsMethodRepository.GetAll().Where(w => w.SA_POS.Cat_BranchOfficeId_FK == Id
                      && w.RetailPaymentMethod.Code == "EFVO"
                      && w.Created_Date >= time).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn   ? (s.AmountMXN * -1) : s.AmountMXN);
                    }
                    catch
                    { }
                    R = _WarehouseRepository.GetSingle(s => s.Id == Id).Withdrawal.Where(w => w.Created_Date >= time).Sum(s => s.Total);

                    if (W.LimitCash <= (P - R))
                    {
                        MinRetiro = (P - R) * (decimal).90;
                        return Json(new { LC = 1, A = 0, P = R, CB = CB, E = (P - R), AI = AI, MinRetiro = MinRetiro });
                    }
                    else
                    {
                        if (C.CompanyConfigPOS != null)

                        {

                            foreach (var b in _RetailPaymentMethodRepository.GetAll().Where(w => w.ReturnFolioRequired == false && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId))
                            {
                                ArqueoItemVM bi = new ArqueoItemVM();
                                bi.RetailPaymentMethod = b.Name;
                                bi.CurrencyId = b.Cat_CurrencyId_FK;
                                bi.RetailPaymentMethodId = b.Id;
                                bi.ExchangeRate = b.Currency.ExchangeRate;
                                if (_SA_POSPaymentsMethodRepository.GetAll().Any(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                                        && w.Created_Date >= time))
                                    if (_SA_POSPaymentsMethodRepository.GetAll().Any(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                                        && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == Id))
                                    {
                                        bi.TotalSystem = _SA_POSPaymentsMethodRepository.GetAll().Where(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                                        && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == Id).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);
                                    }
                                    else
                                        bi.TotalSystem = 0;
                                AI.Add(bi);
                            }

                            var pos = C.CompanyConfigPOS;
                            var AP = W.Arqueos.Where(w => w.Created_Date >= time && w.Total == 0 && w.Complet == false && w.InventoryArqueosFin.Count() == 0 && w.InventoryArqueosInicio.Count() == 0).Count();

                            if (AP == 1)
                            {
                                var ArP = W.Arqueos.Where(w => w.Created_Date >= time && w.Total == 0 && w.Complet == false && w.InventoryArqueosFin.Count() == 0 && w.InventoryArqueosInicio.Count() == 0).FirstOrDefault();

                                if (ArP.Postponed == pos.Arq_Postponed)
                                {
                                    return Json(new { LC = 0, A = 2, P = R, CB = CB, E = E, AI = AI, MinRetiro = MinRetiro });
                                }
                                else
                                {
                                    return Json(new { LC = 0, A = 1, P = R, CB = CB, E = E, AI = AI, MinRetiro = MinRetiro });
                                }
                            }
                            else
                            if (W.Arqueos.Where(w => w.Created_Date >= time && w.Complet == true && w.InventoryArqueosFin.Count() == 0 && w.InventoryArqueosInicio.Count() == 0).Count() == 3)
                            {
                                return Json(new { LC = 0, A = 0, P = R, CB = CB, E = E, AI = AI, MinRetiro = MinRetiro });
                            }
                            else
                            {
                                var A = W.Arqueos.Where(w => w.Created_Date >= time && w.Complet == true && w.InventoryArqueosFin.Count() == 0 && w.InventoryArqueosInicio.Count() == 0).Count();
                                switch (A)
                                {
                                    case 0:
                                        TimeSpan TS1 = new TimeSpan(Convert.ToInt32(pos.Arq_Time1), 0, 0);
                                        if (TS1 <= now.TimeOfDay)
                                        {
                                            return Json(new { LC = 0, A = 1, P = R, CB = CB, E = E, AI = AI, MinRetiro = MinRetiro });
                                        }

                                        break;
                                    case 1:
                                        TimeSpan TS2 = new TimeSpan(Convert.ToInt32(pos.Arq_Time2), 0, 0);
                                        if (TS2 <= now.TimeOfDay)
                                        {
                                            return Json(new { LC = 0, A = 1, P = R, CB = CB, E = E, AI = AI, MinRetiro = MinRetiro });
                                        }
                                        break;
                                    case 2:
                                        TimeSpan TS3 = new TimeSpan(Convert.ToInt32(pos.Arq_Time3), 0, 0);
                                        if (TS3 <= now.TimeOfDay)
                                        {
                                            return Json(new { LC = 0, A = 1, P = R, CB = CB, E = E, AI = AI, MinRetiro = MinRetiro });
                                        }
                                        break;
                                    default:
                                        return Json(new { LC = 0, A = 0, P = R, CB = CB, E = E, AI = AI, MinRetiro = MinRetiro });
                                        break;
                                }
                            }
                        }
                    }
                    return Json(new { LC = 0, A = 0, P = R, CB = CB, E = E, AI = AI, MinRetiro = MinRetiro });
                }
            }
            catch (Exception)
            {
                return Json(new { LC = 0, A = 0, P = R, CB = CB, E = E, AI = AI, MinRetiro = MinRetiro });
            }
        }

        [HttpPost]
        public ActionResult SaveRetiro(int Id, decimal total, List<WithdrawalBillVM> CB)
        {
            try
            {
                var WR = _WarehouseRepository.GetSingle(s => s.Id == Id);
                DateTime now = Date_Now(WR.TimeZoneId);
                Withdrawal W = new Withdrawal();
                W.Folio = NextFolioW(Id);
                W.Total = total;
                W.Created_Date = now;
                W.Created_User = CurrentUserId;

                foreach (var c in CB)
                {
                    WithdrawalBill WB = new WithdrawalBill();
                    WB.Total = c.Total;
                    WB.Cat_CurrencyBillId_FK = c.CurrencyBillId;
                    WB.Created_Date = now;
                    WB.Created_User = CurrentUserId;
                    W.WithdrawalBill.Add(WB);
                }

                WR.Withdrawal.Add(W);
                _unitOfWork.Commit();

                return Json(W.Id);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult SavePosponer(int Id)
        {
            try
            {
                var WR = _WarehouseRepository.GetSingle(s => s.Id == Id);
                DateTime now = Date_Now(WR.TimeZoneId);
                DateTime time = now.Date;

                var A = WR.Arqueos.Where(w => w.Created_Date >= time && w.Total == 0 && w.Complet == false).Count();

                if (A == 0)
                {
                    Arqueos W = new Arqueos();
                    W.Folio = NextFolioA(Id);
                    W.Postponed = 1;
                    W.Created_Date = now;
                    W.Created_User = CurrentUserId;
                    W.Complet = false;
                    WR.Arqueos.Add(W);
                    _unitOfWork.Commit();
                }
                else
                {
                    var W = WR.Arqueos.Where(w => w.Created_Date >= time && w.Total == 0 && w.Complet == false).FirstOrDefault();

                    W.Postponed = W.Postponed + 1;
                    W.Modified_Date = now;
                    W.Modified_User = CurrentUserId;
                    W.Complet = false;

                    _ArqueosRepository.Edit(W);
                    _unitOfWork.Commit();
                }

                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }
        [HttpPost]
        public ActionResult SaveArqueo(ArqueoVM Model, bool IsAudit)
        {
            var u = _UserRepository.GetSingle(s => s.Id == CurrentUserId).WHS_WarehouseId_FK;
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == u + "");

            var W = _WarehouseRepository.GetSingle(s => s.Id == Model.WHS_WarehouseId_FK);
            DateTime now = Date_Now(W.TimeZoneId);
            DateTime time = now.Date;
            try
            {
                decimal P = 0;
                try
                {
                    P = _SA_POSPaymentsMethodRepository.GetAll().Where(w => w.SA_POS.Cat_BranchOfficeId_FK == CurrentUserWarehouseId
                  && w.Created_Date >= time).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn   ? (s.AmountMXN * -1) : s.AmountMXN);
                }
                catch
                { }
                var Ar = 0;

                if (!IsAudit)
                {
                    Ar = W.Arqueos.Where(w => w.Created_Date >= time && w.Total == 0 && !w.Complet && w.InventoryArqueosFin.Count() == 0 && w.InventoryArqueosInicio.Count() == 0).Count();
                }
                else
                {
                    Ar = IsAudit ? 0 : W.Arqueos.Where(w => w.Created_Date >= time && w.Total == 0 && w.Postponed == 0 && !w.Complet && w.InventoryArqueosFin.Count() == 0 && w.InventoryArqueosInicio.Count() == 0).Count();
                }

                if (Ar == 0)
                {
                    Arqueos A = new Arqueos();
                    A.Folio = NextFolioA(Model.WHS_WarehouseId_FK);
                    A.Postponed = 0;
                    A.Withdrawal = Model.Withdrawal;
                    A.Total = Model.ArqueoItemVM.Sum(s => s.Total * s.ExchangeRate);
                    A.TotalSystem = P;
                    A.Complet = true;
                    A.Created_Date = now;
                    A.Created_User = CurrentUserId;

                    foreach (var b in Model.ArqueoItemVM)
                    {
                        ArqueoItem AI = new ArqueoItem();
                        AI.Created_Date = now;
                        AI.Created_User = CurrentUserId;
                        AI.Cat_RetailPaymentMethodId_FK = b.RetailPaymentMethodId;
                        AI.Total = b.Total;
                        AI.TotalSystem = b.TotalSystem;
                        AI.ExchangeRate = b.ExchangeRate;
                        A.ArqueoItem.Add(AI);
                    }

                    W.Arqueos.Add(A);
                    _unitOfWork.Commit();
                    return Json(A.Id);
                }
                else
                {
                    var A = W.Arqueos.Where(w => w.Created_Date >= time && w.Total == 0 && w.Complet == false && w.InventoryArqueosFin.Count() == 0 && w.InventoryArqueosInicio.Count() == 0).FirstOrDefault();
                    A.Withdrawal = Model.Withdrawal;
                    A.Total = Model.ArqueoItemVM.Sum(s => s.Total * s.ExchangeRate);
                    A.TotalSystem = P;
                    A.Complet = true;
                    A.Modified_Date = now;
                    A.Created_User = CurrentUserId;
                    A.Modified_User = CurrentUserId;

                    foreach (var b in Model.ArqueoItemVM)
                    {
                        ArqueoItem AI = new ArqueoItem();
                        AI.Created_Date = now;
                        AI.Created_User = CurrentUserId;
                        AI.Cat_RetailPaymentMethodId_FK = b.RetailPaymentMethodId;
                        AI.Total = b.Total;
                        AI.TotalSystem = b.TotalSystem;
                        AI.ExchangeRate = b.ExchangeRate;
                        A.ArqueoItem.Add(AI);
                    }

                    _ArqueosRepository.Edit(A);
                    _unitOfWork.Commit();
                    return Json(A.Id);
                }
                 
            }
            catch { }

            return Json(1);
        }

        public ActionResult GetCityForState(int StateId)
        {
            try
            {
                return Json(_IComboBox.GetCity(StateId, true));
            }
            catch { return Json(0); }
        }
         
        public ActionResult Upload()
        {
            List<string> result = new List<string>();
            int ID = Convert.ToInt32(Request.Form["ID"]);
            BoxCut BC = _BoxCutRepository.GetSingle(s => s.Id == ID);

            try
            {
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.Stream fileStream = file.InputStream;

                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BoxCut\" + BC.Id + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    file.SaveAs(FileDirect + fileName);

                    BoxCutFile NewFiles = new BoxCutFile();
                    NewFiles.Created_User = CurrentUserId;
                    NewFiles.Created_Date = DateTime.Now;
                    NewFiles.Name = fileName;
                    BC.BoxCutFile.Add(NewFiles);

                }

                if (BC.Status == StatusBoxCut.Incompleto || BC.Status == StatusBoxCut.SinDeposito || BC.Status == StatusBoxCut.Automatico)
                {
                    BC.Status = StatusBoxCut.PendienteAuditoria;
                    BC.Modified_User = CurrentUserId;
                    BC.Modified_Date = DateTime.Now;
                }

                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch
            {
                return Content(Resource.Error, "text/plain");
            }
        }

        [HttpPost]
        public ActionResult SaveAudtBC(int Id, int Type, string Comment)
        {
            try
            {
                BoxCut BC = _BoxCutRepository.GetSingle(s => s.Id == Id);
                BC.Status = Type == 0 ? StatusBoxCut.Discrepancia : Type == 1 ? StatusBoxCut.Completo: StatusBoxCut.Revisado;
                BC.Comment = Comment;
                BC.Modified_User = CurrentUserId;
                BC.Modified_Date = DateTime.Now;

                //if (BC.Status == StatusBoxCut.Completo)
                //    _IPolicyService.CreatePolicy(140, BC.Id, CurrentCompanyId);

                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult ChangeStatusAuditPendingBC(int Id)
        {
            try
            {
                BoxCut BC = _BoxCutRepository.GetSingle(s => s.Id == Id);
                BC.Status =  StatusBoxCut.PendienteAuditoria ; 
                BC.Modified_User = CurrentUserId;
                BC.Modified_Date = DateTime.Now;
                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult CancelCXP_BK(int Id)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    BoxCutTransaction BT = _BoxCutTransactionRepository.GetSingle(s => s.Bk_BankTransactionId_FK == Id);

                    int idbC = BT.POS_BoxCutId_FK;

                    BankTransaction BankT =
                        _BankTransactionRepository.GetSingle(w => w.Id == Id, a => a.Bank,
                        a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                    var BTM = new BankTransactionVM(BankT, ""); 
                    Model.Bank BK = _BankRepository.GetSingle(s => s.Id == BankT.Bank.Id);
                    _BoxCutTransactionRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankT.Id); 
                    _Bank_FileRepository.DeleteWhere(s => s.BK_BankTransactionId_FK == BankT.Id);
                    if (BankT.Cat_TypeTransactionId_FK != 6)
                    {
                        BK.Balance += BankT.Withdraw;
                        BK.Balance -= BankT.Deposit;
                    }
                    else if (BankT.Concilation)
                    {
                        BK.Balance += BankT.Withdraw;
                        BK.Balance -= BankT.Deposit;
                    }

                    _BankRepository.Edit(BK);
                    _BankTransactionRepository.Delete(BankT);
                    _unitOfWork.Commit();

                    var BC = _BoxCutRepository.GetSingle(s => s.Id == idbC);
                    if(BC.BoxCutTransaction.Count==0)
                    { 
                        BC.Status = StatusBoxCut.SinDeposito;
                        BC.Modified_User = CurrentUserId;
                        BC.Modified_Date = DateTime.Now;
                        _BoxCutRepository.Edit(BC);
                        _unitOfWork.Commit();
                    }

                    scope.Complete();

                    return Json(true);
                }
            }
            catch (Exception e)
            {
                return Json(false);
            }
             
        }

        [HttpPost]
        public ActionResult DetailRetiro(int Id)
        {
            List<WithdrawalBillVM> CB = new List<WithdrawalBillVM>();

            try
            {
                foreach (var b in _WithdrawalRepository.GetSingle(w => w.Id == Id, t => t.WithdrawalBill).WithdrawalBill)
                {
                    CB.Add(new WithdrawalBillVM(b));
                }

                return Json(new { CB = CB });
            }
            catch (Exception)
            {
                return Json(new { CB = CB });
            }
        }

        [HttpPost]
        public ActionResult DetailArqueo(int Id)
        {
            List<ArqueoItemVM> AI = new List<ArqueoItemVM>();

            try
            {
                foreach (var b in _ArqueosRepository.GetSingle(w => w.Id == Id, t => t.ArqueoItem).ArqueoItem)
                {
                    AI.Add(new ArqueoItemVM(b));
                }

                return Json(new { AI = AI, Total = AI.Sum(s => s.Total), TotalSystem = AI.Sum(s => s.TotalSystem) });
            }
            catch (Exception)
            {
                return Json(new { AI = AI, Total = 0, TotalSystem = 0 });
            }
        }

        [HttpPost]
        public ActionResult DeleteBoxCut(int Id)
        {
            try
            {

                _BoxCutItemRepository.DeleteWhere(w => w.POS_BoxCutId_FK == Id);
                _BoxCutFileRepository.DeleteWhere(w => w.POS_BoxCutId_FK == Id);
                _BoxCutPOSRepository.DeleteWhere(w => w.POS_BoxCutId_FK == Id);
                _BoxCutRepository.DeleteWhere(w => w.Id == Id);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        public ActionResult Edit_BK()
        {
            List<string> result = new List<string>(); 
            int BankTranId = Convert.ToInt32(Request.Form["BankTranId"]);
            int PaymethodsId = Convert.ToInt32(Request.Form["PaymethodsId"]);
            int BankId = Convert.ToInt32(Request.Form["BankId"]);
            string BankReferent =  Request.Form["BankReferent"] ;
            DateTime DateBank = Convert.ToDateTime(Request.Form["DateBank"]);
            decimal ExchangeRate = Convert.ToDecimal(Request.Form["ExchangeRate"]);
            decimal Deposit = Convert.ToDecimal(Request.Form["Deposit"]);
            BankTransaction BC = _BankTransactionRepository.GetSingle(s => s.Id == BankTranId);

            try
            {
                BC.Cat_RetailPaymentMethodId_FK = PaymethodsId;
                BC.Cat_BankId_FK = BankId;
                BC.BankReferent = BankReferent;
                BC.Date_Bank = DateBank;
                BC.ExchangeRate = ExchangeRate;
                BC.Deposit = Deposit;
                BC.Modified_Date = DateTime.Now;
                BC.Modified_User = CurrentUserId;

                if(BC.BoxCutTransaction!=null) 
                if(BC.BoxCutTransaction.Count!=0)
                BC.BoxCutTransaction.FirstOrDefault().Amount = Deposit;

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                   
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.Stream fileStream = file.InputStream;


                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + BC.Bank.Id + @"\" + BC.Folio + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    file.SaveAs(FileDirect + fileName);

                    Bank_File NewFiles = new Bank_File();
                    NewFiles.Created_User = CurrentUserId;
                    NewFiles.Created_Date = DateTime.Now;
                    NewFiles.Name = fileName;
                    NewFiles.Comment = fileName;
                    BC.Bank_File.Add(NewFiles);

                }

                _BankTransactionRepository.Edit(BC);
                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch
            {
                return Content(Resource.Error, "text/plain");
            }

        }
        #endregion

        #region NextFolio
        public int NextFolioA(int wId)
        {
            var CurrentFolio = _ArqueosRepository.GetAll().Where(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
            && a.WHS_WarehouseId_FK == wId).Max(a => (int?)a.Folio) ?? 0;

            return CurrentFolio + 1;
        }
        public int NextFolioW(int wId)
        {
            var CurrentFolio = _WithdrawalRepository.GetAll().Where(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
            && a.WHS_WarehouseId_FK == wId).Max(a => (int?)a.Folio) ?? 0;

            return CurrentFolio + 1;
        }
        public int NextFolioBC(int wId)
        {
            var CurrentFolio = _BoxCutRepository.GetAll().Where(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
            && a.WHS_WarehouseId_FK == wId).Max(a => (int?)a.Folio) ?? 0;

            return CurrentFolio + 1;
        }

        #endregion

        #region TICKETS
        /// <summary>
        /// /ticket arqueo
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public ActionResult TicketPDF(int Id)
        {


            TicketVM vm = new TicketVM();

            try
            {
                var Ticket = _ArqueosRepository.GetSingle(x => x.Id == Id);
                if (Ticket == null)
                    return RedirectToAction("Index");

                vm = new TicketVM(Ticket);
            }
            catch (Exception e)
            {


            }
            ViewBag.Thanks = Resource.Thanks.ToUpper();
            var Builder = new PDFResult(this, "TicketPDF", vm, true, 325, 120, 0, 0, 3, 3);
            return Builder.GetPdfLabels();
        }
        /// <summary>
        /// //ticket retiro
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public ActionResult TicketWithdrawalPDF(int Id)
        {


            TicketVM vm = new TicketVM();

            try
            {
                var Ticket = _WithdrawalRepository.GetSingle(x => x.Id == Id);
                if (Ticket == null)
                    return RedirectToAction("Index");

                vm = new TicketVM(Ticket);
            }
            catch (Exception e)
            {


            }
            ViewBag.Thanks = Resource.Thanks.ToUpper();
            var Builder = new PDFResult(this, "TicketrWithdrawalPDF", vm, true, 325, 120, 0, 0, 3, 3);
            return Builder.GetPdfLabels();
        }


        #endregion

        #region helpers 
        DateTime getMonday(DateTime fecha)
        { 
            int diaSemana = (int)fecha.DayOfWeek-1;  
            var lunes = fecha.AddDays(-diaSemana);
            return lunes; 
        }
        DateTime getSunday(DateTime fecha)
        {  
            int diaSemana = 7-((int)fecha.DayOfWeek); 
            var domingo = fecha.AddDays(diaSemana);
            return domingo;
        }
        #endregion

        #region ArqueoAuditoria
        public ActionResult ValLimitEfect2(int Id)
        {
            decimal P = 0;
            decimal R = 0;
            decimal E = 0;
            List<WithdrawalBillVM> CB = new List<WithdrawalBillVM>();
            List<ArqueoItemVM> AI = new List<ArqueoItemVM>();
            DateTime time = DateTime.Now.Date;
            try
            {
                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM();
                    WB.CurrencyBillId = b.Id;
                    WB.Bill = b.Name;
                    WB.CurrencyBillCode = Convert.ToDecimal(b.Code);
                    CB.Add(WB);
                }

                if (!User.IsInRole("POS_Vendedor") && !User.IsInRole("POS_Auditor") && !User.IsInRole("POS_Supervisor") && !User.IsInRole("POS_Admin") && !User.IsInRole("Admin"))
                {
                    return Json(new { LC = 0, A = 0, P = R, CB = CB, E = E });
                }
                else
                {
                    var W = _WarehouseRepository.GetSingle(s => s.Id == Id);
                    var C = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    try
                    {
                        P = _SA_POSPaymentsMethodRepository.GetAll().Where(w => w.SA_POS.Cat_BranchOfficeId_FK == Id
                      && w.Cat_RetailPaymentMethodId_FK == 1
                      && w.Created_Date >= time).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn   ? (s.AmountMXN * -1) : s.AmountMXN);
                    }
                    catch
                    { }
                    R = _WarehouseRepository.GetSingle(s => s.Id == Id).Withdrawal.Where(w => w.Created_Date >= time).Sum(s => s.Total);



                    if (C.CompanyConfigPOS != null)

                    {

                        foreach (var b in _RetailPaymentMethodRepository.GetAll().Where(w => w.ReturnFolioRequired == false && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId))
                        {
                            ArqueoItemVM bi = new ArqueoItemVM();
                            bi.RetailPaymentMethod = b.Name;
                            bi.CurrencyId = b.Cat_CurrencyId_FK;
                            bi.RetailPaymentMethodId = b.Id;
                            bi.ExchangeRate = b.Currency.ExchangeRate;
                            if (_SA_POSPaymentsMethodRepository.GetAll().Any(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                                    && w.Created_Date >= time))
                                if (_SA_POSPaymentsMethodRepository.GetAll().Any(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                                    && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == Id))
                                {
                                    bi.TotalSystem = _SA_POSPaymentsMethodRepository.GetAll().Where(w => w.Cat_RetailPaymentMethodId_FK == bi.RetailPaymentMethodId
                                    && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == Id).Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn   ? (s.AmountMXN * -1) : s.AmountMXN);
                                }
                                else
                                    bi.TotalSystem = 0;
                            AI.Add(bi);
                        }

                        var pos = C.CompanyConfigPOS;
                        var AP = W.Arqueos.Where(w => w.Created_Date >= time && w.Total == 0 && w.Complet == false).Count();

                        if (AP == 1)
                        {
                            var ArP = W.Arqueos.Where(w => w.Created_Date >= time && w.Total == 0 && w.Complet == false).FirstOrDefault();

                            if (ArP.Postponed == pos.Arq_Postponed)
                            {
                                return Json(new { LC = 0, A = 2, P = R, CB = CB, E = E, AI = AI });
                            }
                            else
                            {
                                return Json(new { LC = 0, A = 1, P = R, CB = CB, E = E, AI = AI });
                            }
                        }
                        else
                        {
                            var A = W.Arqueos.Where(w => w.Created_Date >= time && w.Complet == true).Count();
                            switch (A)
                            {
                                case 0:
                                    TimeSpan TS1 = new TimeSpan(Convert.ToInt32(pos.Arq_Time1), 0, 0);
                                    if (TS1 <= DateTime.Now.TimeOfDay)
                                    {
                                        return Json(new { LC = 0, A = 1, P = R, CB = CB, E = E, AI = AI });
                                    }

                                    break;
                                case 1:
                                    TimeSpan TS2 = new TimeSpan(Convert.ToInt32(pos.Arq_Time2), 0, 0);
                                    if (TS2 <= DateTime.Now.TimeOfDay)
                                    {
                                        return Json(new { LC = 0, A = 1, P = R, CB = CB, E = E, AI = AI });
                                    }
                                    break;
                                case 2:
                                    TimeSpan TS3 = new TimeSpan(Convert.ToInt32(pos.Arq_Time3), 0, 0);
                                    if (TS3 <= DateTime.Now.TimeOfDay)
                                    {
                                        return Json(new { LC = 0, A = 1, P = R, CB = CB, E = E, AI = AI });
                                    }
                                    break;
                            }
                        }
                    }

                    return Json(new { LC = 0, A = 0, P = R, CB = CB, E = E, AI = AI });
                }
            }
            catch (Exception)
            {
                return Json(new { LC = 0, A = 0, P = R, CB = CB, E = E, AI = AI });
            }
        }



        #endregion

        #region Helpers
        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Automatic, Value = 6 + "" };
                yield return new SelectListItem { Text = Resource.Incompleto, Value = 1 + "" };
                yield return new SelectListItem { Text = Resource.SinDeposito, Value = 2 + "" };
                yield return new SelectListItem { Text = Resource.PendienteAuditoria, Value = 3 + "" };
                yield return new SelectListItem { Text = Resource.Discrepancia, Value = 4 + "" };
                yield return new SelectListItem { Text = Resource.Revised, Value = 7 + "" };
                yield return new SelectListItem { Text = Resource.Complete, Value = 5 + "" };

            }
        }
        private StatusBoxCut GetStatus(int? Status)
        {
            switch (Status)
            {
                case 1:
                    return StatusBoxCut.Incompleto;
                case 2:
                    return StatusBoxCut.SinDeposito;
                case 3:
                    return StatusBoxCut.PendienteAuditoria;
                case 4:
                    return StatusBoxCut.Discrepancia;
                case 5:
                    return StatusBoxCut.Completo;
                case 6:
                    return StatusBoxCut.Automatico;
                case 7:
                    return StatusBoxCut.Revisado;

            }
            return StatusBoxCut.Incompleto;
        }
         
        public ActionResult BoxCutePDF(int Id)
        {
            BoxCutePDFVM VM = new BoxCutePDFVM();
            var data = _BoxCutRepository.GetSingle(a => a.Id == Id);
            try
            {
                

                if (data == null)
                    return RedirectToAction("Index");
                VM = new BoxCutePDFVM(data);
                VM.Img = false;



                DateTime time = data.Created_Date.Date;
                DateTime Endtime = data.Created_Date.Date.AddHours(23).AddMinutes(59);
                VM.WithdrawalBillVM = new List<WithdrawalBillVM>();
                foreach (var b in _CurrencyRepository.GetAll().Single(w => w.Id == 1).CurrencyBill)
                {
                    WithdrawalBillVM WB = new WithdrawalBillVM();
                    WB.CurrencyBillId = b.Id;
                    WB.Bill = b.Name;
                    WB.Total = data.Warehouse.Withdrawal.Where(w => w.Created_Date >= time && w.Created_Date <= Endtime).SelectMany(s => s.WithdrawalBill).Where(w => w.Cat_CurrencyBillId_FK == b.Id).Sum(s => s.Total);
                    WB.CurrencyBillCode = Convert.ToDecimal(b.Code);
                    WB.MontoTotal = WB.Total * WB.CurrencyBillCode;
                    VM.WithdrawalBillVM.Add(WB);
                }



            }
            catch { return RedirectToAction("Index"); }

            PDFResult Builder = null;
            if (data.Warehouse.Company.RFC == "RIGR880531N59")//CKT 
            {
                Builder = new PDFResult(this, "BoxCutePDF2", VM, true, 120, 200, 0, 0, 3, 3);
                return Builder.GetTicket();
            }
            else
            {
                Builder = new PDFResult(this, "BoxCutePDF", VM, false, "");
                return Builder.GetPdf();
            }

                

        }

        [HttpPost]
        public ActionResult DeleteDepositBC(int Id)
        {
            try {

                var F = _BoxCutFileRepository.GetSingle(w => w.Id == Id);
                var BC = _BoxCutRepository.GetSingle(w=> w.Id == F.POS_BoxCutId_FK);

                BC.Status = StatusBoxCut.SinDeposito;
                BC.Modified_User = CurrentUserId;
                BC.Modified_Date = DateTime.Now;
                _BoxCutRepository.Edit(BC);

                _BoxCutFileRepository.DeleteWhere(w => w.Id == Id);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch { }
            return Json(0);
        }


        [HttpPost]
        public ActionResult GetImagenVoucher(int Id)
        {
            List<string> Vaoucher = new List<string>();
            try
            {
                var BC = _BoxCutRepository.GetSingle(w => w.Id == Id, i=> i.BoxCutPOS.Select(s=> s.SA_POS.SA_POSPaymentsMethod));

                foreach (var vm in BC.BoxCutPOS.SelectMany(s => s.SA_POS.SA_POSPaymentsMethod).Where(w => w.Voucher != "" && w.Voucher != null))
                {
                    string pathString = Path.Combine("/Files/", CurrentCompanyId.ToString(), "Sales", "POS", vm.SA_POS.Cat_BranchOfficeId_FK.ToString(), vm.SA_POS.Folio.ToString(), "Vouchers");

                    Vaoucher.Add(pathString.Replace("\\", "/") + "/"+vm.Voucher);
                }  
                return Json(Vaoucher);
            }
            catch { }
            return Json(0);
        }
        #endregion

        #region Excels

        public ActionResult GetExcelRetiro(DateTime DateStart, DateTime DateEnd,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {


            ICollection<ArqueoVM> Result = new List<ArqueoVM>();
            DateEnd = DateEnd.AddDays(1);
            try
            {

                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.BranchOffice, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Total, typeof(decimal));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.CreatedDate, typeof(DateTime));


                if (User.IsInRole("POS_Vendedor"))
                {
                    foreach (var item in _WithdrawalRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (w.WHS_WarehouseId_FK == CurrentUserWarehouseId)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    foreach (var item in _WithdrawalRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    foreach (var item in _WithdrawalRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
                {

                    foreach (var item in _WithdrawalRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }

                foreach(var item in Result)
                {
                    DT.Rows.Add(
                        item.Warehouse,
                        item.FolioS,
                        item.Total,
                        item.Create_User,
                        item.Create_Date
                        );

                }

                string FileName = string.Format("{0}", "Retiros de Efectivo");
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


        public ActionResult GetExcelAqueo(DateTime DateStart, DateTime DateEnd,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {
            DateEnd = DateEnd.AddDays(1);

            ICollection<ArqueoVM> Result = new List<ArqueoVM>();
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.BranchOffice, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Total, typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Total, Resource.System), typeof(decimal));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.CreatedDate, typeof(DateTime));


                if (User.IsInRole("POS_Vendedor"))
                {

                    foreach (var item in _ArqueosRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (w.WHS_WarehouseId_FK == CurrentUserWarehouseId)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else 
                
                if (User.IsInRole("POS_Supervisor"))
                {

                    foreach (var item in _ArqueosRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
                
                if (User.IsInRole("POS_Coordinador"))
                {

                    foreach (var item in _ArqueosRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (w.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }
                else
                {

                    foreach (var item in _ArqueosRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    ))
                        Result.Add(new ArqueoVM(item));
                }

                foreach(var item in Result)
                {
                    DT.Rows.Add(
                        item.Warehouse,
                        item.FolioS,
                        item.Total,
                        item.TotalSystem,
                        item.Create_User,
                        item.Create_Date
                        );
                }

                string FileName = string.Format("{0}", "Arqueos");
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

        public ActionResult GetExcelReportBank(DateTime StartDate, DateTime EndDate,
            int? Zone, int? Division, int? BankId, int? WarehouseId,
            int? State, int? City, int? Plaza)
        {
            List<BankTransactionVM> Result = new List<BankTransactionVM>();
            try
            {
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Bank, typeof(string));
                DT.Columns.Add(Resource.BoxCut, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.BoxCut), typeof(DateTime));
                DT.Columns.Add(Resource.PaymentMethod, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.TypeOf2, Resource.Operation), typeof(string));
                DT.Columns.Add(Resource.Reference, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Bank), typeof(DateTime));
                DT.Columns.Add(string.Format("{0} {1}", Resource.DateOf, Resource.Capture), typeof(DateTime));
                DT.Columns.Add(Resource.Concept, typeof(string));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT.Columns.Add(Resource.BankDeposit, typeof(decimal));

                DateTime DateE = EndDate.Date.AddDays(1);

                var baseQuery = _BankTransactionRepository.GetAll()
                    .Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                             && w.Date_Bank >= StartDate
                             && w.Date_Bank <= DateE
                             && w.BoxCutTransaction.Any());

                if (BankId.HasValue)
                    baseQuery = baseQuery.Where(w => w.Cat_BankId_FK == BankId.Value);

                if (WarehouseId.HasValue)
                    baseQuery = baseQuery.Where(w => w.BoxCutTransaction.Any(a => a.BoxCut.WHS_WarehouseId_FK == WarehouseId.Value));

                if (Zone.HasValue)
                    baseQuery = baseQuery.Where(w => w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_ZoneId_FK == Zone.Value));

                if (Division.HasValue)
                    baseQuery = baseQuery.Where(w => w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_DivisionId_FK == Division.Value));

                if (Plaza.HasValue)
                    baseQuery = baseQuery.Where(w => w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_PlazaId_FK == Plaza.Value));

                if (City.HasValue)
                    baseQuery = baseQuery.Where(w => w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.Cat_CityId_FK == City.Value));

                if (State.HasValue)
                    baseQuery = baseQuery.Where(w => w.BoxCutTransaction.Any(a => a.BoxCut.Warehouse.City.Cat_StateId_FK == State.Value));

                var bankTransactions = baseQuery.ToList();

                foreach (var b in bankTransactions)
                {
                    Result.Add(new BankTransactionVM(b));
                }
                decimal? totalDeposit = 0;

                foreach (var item in Result)
                {
                    totalDeposit += item.Deposit;

                    DT.Rows.Add(
                        item.Bank,
                        item.OperationNumber,
                        item.DateBoxCut,
                        item.Paymethods,
                        item.Folio,
                        item.TypeTransactionName,
                        item.BankReferent,
                        item.DateBank,
                        item.CreateDate,
                        item.Concept,
                        item.ExchangeRate,
                        item.Deposit
                    );
                }
                DataRow totalRow = DT.NewRow();
                totalRow[Resource.Concept] = "Total";
                totalRow[Resource.ExchangeRate] = totalDeposit;
                DT.Rows.Add(totalRow);

                string FileName = string.Format("Reporte Corte de Caja- Depositos");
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


        public ActionResult GetExcelBoxCutPolicy(DateTime DateStart, DateTime DateEnd,
            int? Warehouse, int Policy)
        {

            ICollection<BoxCutVM> Result = new List<BoxCutVM>();
            List<int> Ids = new List<int>();
            DateEnd = DateEnd.AddDays(1);
            DateTime DateStartPol = DateStart.AddMonths(-1);
            DateTime DateEndPol = DateEnd.AddMonths(1);

            try
            {

                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.BranchOffice, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Total, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Total, Resource.System), typeof(string));
                DT.Columns.Add(Resource.Difference, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.CreatedDate, typeof(DateTime));
                DT.Columns.Add(Resource.Invoices, typeof(string));
                DT.Columns.Add(Resource.Policy, typeof(string));



                if (Policy == 1 || Policy == 2)
                {
                    Ids = _SyncPOLRepository.GetAll().Where(w =>
                    (w.Record_Original_Date >= DateStartPol && w.Record_Original_Date <= DateEndPol)
                    && w.Sys_PolicyProcessTypeId_FK == 140).Select(s => s.ReferenceId)
                        .ToList();
                }

                var ResultBC = _BoxCutRepository.GetAll()
                .Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                && (w.Status == StatusBoxCut.Completo || w.Status == StatusBoxCut.Discrepancia)).ToList()
                .Where(w =>
                ((Policy == 1 && !Ids.Contains(w.Id))
                || (Policy == 2 && Ids.Contains(w.Id))
                || Ids.Count() == 0)).ToList();

                foreach (var item in ResultBC)
                {
                    var bc = new BoxCutVM(item, "");
                    Result.Add(bc);


                    DT.Rows.Add(
                        bc.Status,
                        bc.Warehouse,
                        bc.FolioS,
                        string.Format("{0:c2}", bc.Total),
                        string.Format("{0:c2}", bc.TotalSystem),
                        string.Format("{0:c2}", bc.Difference),
                        bc.Create_User,
                        bc.Create_Date,
                        bc.Invoices,
                        bc.PolicyFolio
                        );

                }


                string FileName = string.Format("Generar Poliza de Corte de Caja");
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
    }
}
