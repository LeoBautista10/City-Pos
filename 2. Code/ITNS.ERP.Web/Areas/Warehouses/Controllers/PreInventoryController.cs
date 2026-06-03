using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class PreInventoryController : BaseController
    {



        #region Properties
        private readonly IEntityBaseRepository<PreInventoryPorgram_Inventory> _PreInventoryPorgram_InventoryRepository;
        private readonly IEntityBaseRepository<PreInventoryProgram> _PreInventoryProgramRepository;
        private readonly IEntityBaseRepository<PreInventorySchedule> _PreInventoryScheduleRepository;
        private readonly IEntityBaseRepository<Inventory> _InventoryRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<InventorySellers> _InventorySellersRepository;
        private readonly IEntityBaseRepository<InventoryItem> _InventoryItemRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<InventoryCount> _InventoryCountRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<InventoryDifference> _InventoryDifferenceRepository;
        protected readonly IComboBox _IComboBox;
        #endregion


        public PreInventoryController(
         IEntityBaseRepository<PreInventoryPorgram_Inventory> PreInventoryPorgram_InventoryRepository
        , IEntityBaseRepository<PreInventoryProgram> PreInventoryProgramRepository
        , IEntityBaseRepository<PreInventorySchedule> PreInventoryScheduleRepository
        , IEntityBaseRepository<Inventory> InventoryRepository
        , IEntityBaseRepository<Warehouse> WarehouseRepository
        , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
        , IEntityBaseRepository<User> UserRepository
        , IEntityBaseRepository<InventorySellers> InventorySellersRepository
        , IEntityBaseRepository<InventoryItem> InventoryItemRepository
        , IEntityBaseRepository<Company> CompanyRepository
        , IEntityBaseRepository<InventoryCount> InventoryCountRepository
        , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
        , IEntityBaseRepository<InventoryDifference> InventoryDifferenceRepository
        , IComboBox IComboBox
        , IUnitOfWork unitOfWork
         ) : base(unitOfWork)
        {
            _PreInventoryPorgram_InventoryRepository = PreInventoryPorgram_InventoryRepository;
            _PreInventoryProgramRepository = PreInventoryProgramRepository;
            _PreInventoryScheduleRepository = PreInventoryScheduleRepository;
            _InventoryRepository = InventoryRepository;
            _WarehouseRepository = WarehouseRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _UserRepository = UserRepository;
            _InventorySellersRepository = InventorySellersRepository;
            _IComboBox = IComboBox;
            _InventoryItemRepository = InventoryItemRepository;
            _CompanyRepository = CompanyRepository;
            _InventoryCountRepository = InventoryCountRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _InventoryDifferenceRepository = InventoryDifferenceRepository;

        }





        // GET: Warehouses/PreInventory


        public ActionResult Index()
        {

            GetViewBags();
            ViewBag.Admin = false;
            ViewBag.ShowGenerate = false;
            int? UserWarehouseId = null, UserPlazaId = null;
            var UserPOS = _UserRepository.GetSingle(x => x.Id == CurrentUserId);

            DateTime DateStart = DateTime.Now;

            CultureInfo ci = CultureInfo.CurrentCulture;
            int currentWeek = ci.Calendar.GetWeekOfYear(DateStart, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            if (User.IsInRole("Admin"))
            {
                ViewBag.ShowGenerate = true;
            }
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            if (User.IsInRole("POS_Supervisor"))
            {
                UserPlazaId = CurrentUserPlazaId;
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());

                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Show = false;
            }
            if (User.IsInRole("POS_Vendedor"))
            {
                UserWarehouseId = CurrentUserWarehouseId;
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId.ToString());
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());

                ViewBag.TipoAudit = 2;
                ViewBag.Show = false;
            }
            if ((User.IsInRole("POS_Auditor") || User.IsInRole("POS_Coordinador")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }

            if (User.IsInRole("POS_Coordinador"))
            {
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
            }


           
            ICollection<PreInventoryPorgram_InventoryVM> Result = new List<PreInventoryPorgram_InventoryVM>();
            try
            {
                
                DateTime DateEnd = DateTime.Now;


                //var InvData = _PreInventoryPorgram_InventoryRepository.FindBy(a =>
                //               //   a.PreInventoryProgram.Created_Date >= DateStart
                //               //&& a.PreInventoryProgram.Created_Date < DbFunctions.AddDays(DateEnd, 1) 
                //               a.PreInventoryProgram.Week == currentWeek
                //               && (UserWarehouseId == null || a.PreInventoryProgram.WHS_WarehouseId_FK == UserWarehouseId)
                //               && (UserPlazaId == null || a.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == UserPlazaId)
                               
                //               && a.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == CurrentCompanyId

                //               ).ToList();
                ////foreach (var item in InvData.OrderByDescending(x => x.Created_Date))
                ////    Result.Add(new InventoryVM(item, CurrentUserId));


              

                //foreach (var item in InvData)
                //{
                    
                        
                //            Result.Add(new PreInventoryPorgram_InventoryVM(item, CurrentUserId));
                    
                //}


            }
            catch (Exception ex)
            {

                throw;
            }

           
            return View();


        }


        [HttpPost]
        public ActionResult Index(DateTime DateStart, int? Warehouse, int? Status,
                                 int? Zone, int? Division, int? State, int? City, int? Plaza, int? BranchType)
        {


            int? ZoneId = null;

            CultureInfo ci = CultureInfo.CurrentCulture;
            int currentWeek = ci.Calendar.GetWeekOfYear(DateStart, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            int year = DateStart.Year;

            GetViewBags();
            ViewBag.Admin = false;
            ViewBag.ShowGenerate = false;
            var UserPOS = _UserRepository.GetSingle(x => x.Id == CurrentUserId);
            if (User.IsInRole("Admin"))
            {
                ViewBag.ShowGenerate = true;
            }
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            if (User.IsInRole("POS_Supervisor"))
            {

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());

                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Show = false;
            }
            if (User.IsInRole("POS_Vendedor"))
            {

                //var User = _UserRepository.GetSingle(x => x.Id == CurrentUserId);

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId.ToString());
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());

                ViewBag.TipoAudit = 2;
                ViewBag.Show = false;
            }
            if ((User.IsInRole("POS_Auditor") || User.IsInRole("POS_Coordinador")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            ICollection<PreInventoryPorgram_InventoryVM> Result = new List<PreInventoryPorgram_InventoryVM>();
            try
            {
                ICollection<PreInventoryPorgram_Inventory> InvData;

                int? UserWarehouseId = null, UserPlazaId = null;
                if (User.IsInRole("POS_Vendedor"))
                {
                    UserWarehouseId = CurrentUserWarehouseId;

                    InvData = _PreInventoryPorgram_InventoryRepository.FindBy(a =>
                             (a.PreInventoryProgram.Week == currentWeek && a.PreInventoryProgram.Created_Date.Year == year)
                             && a.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == CurrentCompanyId

                            && (Warehouse == null || a.PreInventoryProgram.WHS_WarehouseId_FK == Warehouse)
                            && (Zone == null || a.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == Zone)
                            && (Division == null || a.PreInventoryProgram.Warehouse.Cat_DivisionId_FK == Division)
                            && (State == null || a.PreInventoryProgram.Warehouse.City.Cat_StateId_FK == State)
                            && (City == null || a.PreInventoryProgram.Warehouse.Cat_CityId_FK == City)
                            && (Plaza == null || a.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == Plaza)
                            && (
                             Status == null
                                ||
                                (Status == 100 && a.IsClosed == true && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status == 101 && a.IsClosed == false && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status != 100 && Status != 101 && a.Inventory.Sys_InventoryStatusId_FK == Status)
                                )
                            && (BranchType == null || a.PreInventoryProgram.Warehouse.Cat_BranchTypeId_FK == BranchType)
                            ).Where(x => x.PreInventoryProgram.WHS_WarehouseId_FK == UserWarehouseId).ToList();
                    foreach (var item in InvData)
                        Result.Add(new PreInventoryPorgram_InventoryVM(item, CurrentUserId));
                    goto _return;


                }

                if (User.IsInRole("POS_Supervisor"))
                {
                    UserPlazaId = CurrentUserPlazaId;

                    InvData = _PreInventoryPorgram_InventoryRepository.FindBy(a =>
                             (a.PreInventoryProgram.Week == currentWeek && a.PreInventoryProgram.Created_Date.Year == year)
                            && a.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == CurrentCompanyId

                           && (Warehouse == null || a.PreInventoryProgram.WHS_WarehouseId_FK == Warehouse)
                           && (Zone == null || a.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == Zone)
                           && (Division == null || a.PreInventoryProgram.Warehouse.Cat_DivisionId_FK == Division)
                           && (State == null || a.PreInventoryProgram.Warehouse.City.Cat_StateId_FK == State)
                           && (City == null || a.PreInventoryProgram.Warehouse.Cat_CityId_FK == City)
                           && (Plaza == null || a.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == Plaza)
                           && (
                             Status == null
                                ||
                                (Status == 100 && a.IsClosed == true && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status == 101 && a.IsClosed == false && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status != 100 && Status != 101 && a.Inventory.Sys_InventoryStatusId_FK == Status)
                                )
                            && (BranchType == null || a.PreInventoryProgram.Warehouse.Cat_BranchTypeId_FK == BranchType)
                           ).Where(x => x.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == UserPlazaId).ToList();
                    foreach (var item in InvData)
                        Result.Add(new PreInventoryPorgram_InventoryVM(item, CurrentUserId));
                    goto _return;

                }
                if (User.IsInRole("POS_Coordinador"))
                {


                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                    UserPlazaId = CurrentUserPlazaId;

                    InvData = _PreInventoryPorgram_InventoryRepository.FindBy(a =>
                             (a.PreInventoryProgram.Week == currentWeek && a.PreInventoryProgram.Created_Date.Year == year)
                            && a.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                           && (Warehouse == null || a.PreInventoryProgram.WHS_WarehouseId_FK == Warehouse)
                           && (Zone == null || a.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == Zone)
                           && (Division == null || a.PreInventoryProgram.Warehouse.Cat_DivisionId_FK == Division)
                           && (State == null || a.PreInventoryProgram.Warehouse.City.Cat_StateId_FK == State)
                           && (City == null || a.PreInventoryProgram.Warehouse.Cat_CityId_FK == City)
                           && (Plaza == null || a.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == Plaza)
                           && (
                             Status == null
                                ||
                                (Status == 100 && a.IsClosed == true && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status == 101 && a.IsClosed == false && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status != 100 && Status != 101 && a.Inventory.Sys_InventoryStatusId_FK == Status)
                                )
                            && (BranchType == null || a.PreInventoryProgram.Warehouse.Cat_BranchTypeId_FK == BranchType)
                           ).Where(x => x.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId).ToList();
                    foreach (var item in InvData)
                        Result.Add(new PreInventoryPorgram_InventoryVM(item, CurrentUserId));
                    goto _return;

                }

                if (User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_Auditor"))
                {


                    InvData = _PreInventoryPorgram_InventoryRepository.FindBy(a =>
                             (a.PreInventoryProgram.Week == currentWeek && a.PreInventoryProgram.Created_Date.Year == year)
                            && a.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                           && (Warehouse == null || a.PreInventoryProgram.WHS_WarehouseId_FK == Warehouse)
                           && (Zone == null || a.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == Zone)
                           && (Division == null || a.PreInventoryProgram.Warehouse.Cat_DivisionId_FK == Division)
                           && (State == null || a.PreInventoryProgram.Warehouse.City.Cat_StateId_FK == State)
                           && (City == null || a.PreInventoryProgram.Warehouse.Cat_CityId_FK == City)
                           && (Plaza == null || a.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == Plaza)
                          && (
                             Status == null
                                ||
                                (Status == 100 && a.IsClosed == true && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status == 101 && a.IsClosed == false && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status != 100 && Status != 101 && a.Inventory.Sys_InventoryStatusId_FK == Status)
                                )
                            && (BranchType == null || a.PreInventoryProgram.Warehouse.Cat_BranchTypeId_FK == BranchType)
                           ).ToList();
                    foreach (var item in InvData)
                        Result.Add(new PreInventoryPorgram_InventoryVM(item, CurrentUserId));
                    goto _return;

                }








            }
            catch (Exception ex)
            {

                throw;
            }

        _return:
            return View(Result);


        }




        public ActionResult GetExcel(DateTime DateStart, int? Warehouse, int? Status,
                                  int? Zone, int? Division, int? State, int? City, int? Plaza, int? BranchType)
        {

            int? ZoneId = null;

            CultureInfo ci = CultureInfo.CurrentCulture;
            int currentWeek = ci.Calendar.GetWeekOfYear(DateStart, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);


            GetViewBags();
            ViewBag.Admin = false;
            ViewBag.ShowGenerate = false;
            var UserPOS = _UserRepository.GetSingle(x => x.Id == CurrentUserId);
            if (User.IsInRole("Admin"))
            {
                ViewBag.ShowGenerate = true;
            }
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            if (User.IsInRole("POS_Supervisor"))
            {

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());

                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Show = false;
            }
            if (User.IsInRole("POS_Vendedor"))
            {

                //var User = _UserRepository.GetSingle(x => x.Id == CurrentUserId);

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId.ToString());
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());

                ViewBag.TipoAudit = 2;
                ViewBag.Show = false;
            }
            if ((User.IsInRole("POS_Auditor") || User.IsInRole("POS_Coordinador")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            ICollection<PreInventoryPorgram_InventoryVM> Result = new List<PreInventoryPorgram_InventoryVM>();
            try
            {
                ICollection<PreInventoryPorgram_Inventory> InvData;

                int? UserWarehouseId = null, UserPlazaId = null;
                if (User.IsInRole("POS_Vendedor"))
                {
                    UserWarehouseId = CurrentUserWarehouseId;

                    InvData = _PreInventoryPorgram_InventoryRepository.FindBy(a =>
                             (a.PreInventoryProgram.Week == currentWeek && a.PreInventoryProgram.Created_Date.Year == DateStart.Year)
                             && a.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == CurrentCompanyId

                            && (Warehouse == null || a.PreInventoryProgram.WHS_WarehouseId_FK == Warehouse)
                            && (Zone == null || a.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == Zone)
                            && (Division == null || a.PreInventoryProgram.Warehouse.Cat_DivisionId_FK == Division)
                            && (State == null || a.PreInventoryProgram.Warehouse.City.Cat_StateId_FK == State)
                            && (City == null || a.PreInventoryProgram.Warehouse.Cat_CityId_FK == City)
                            && (Plaza == null || a.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == Plaza)
                            && (
                             Status == null
                                ||
                                (Status == 100 && a.IsClosed == true && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status == 101 && a.IsClosed == false && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status != 100 && Status != 101 && a.Inventory.Sys_InventoryStatusId_FK == Status)
                                )
                            && (BranchType == null || a.PreInventoryProgram.Warehouse.Cat_BranchTypeId_FK == BranchType)
                            ).Where(x => x.PreInventoryProgram.WHS_WarehouseId_FK == UserWarehouseId).ToList();
                    foreach (var item in InvData)
                        Result.Add(new PreInventoryPorgram_InventoryVM(item, CurrentUserId));


                }

                if (User.IsInRole("POS_Supervisor"))
                {
                    UserPlazaId = CurrentUserPlazaId;

                    InvData = _PreInventoryPorgram_InventoryRepository.FindBy(a =>
                            (a.PreInventoryProgram.Week == currentWeek && a.PreInventoryProgram.Created_Date.Year == DateStart.Year)
                            && a.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == CurrentCompanyId

                           && (Warehouse == null || a.PreInventoryProgram.WHS_WarehouseId_FK == Warehouse)
                           && (Zone == null || a.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == Zone)
                           && (Division == null || a.PreInventoryProgram.Warehouse.Cat_DivisionId_FK == Division)
                           && (State == null || a.PreInventoryProgram.Warehouse.City.Cat_StateId_FK == State)
                           && (City == null || a.PreInventoryProgram.Warehouse.Cat_CityId_FK == City)
                           && (Plaza == null || a.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == Plaza)
                           && (
                             Status == null
                                ||
                                (Status == 100 && a.IsClosed == true && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status == 101 && a.IsClosed == false && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status != 100 && Status != 101 && a.Inventory.Sys_InventoryStatusId_FK == Status)
                                )
                            && (BranchType == null || a.PreInventoryProgram.Warehouse.Cat_BranchTypeId_FK == BranchType)
                           ).Where(x => x.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == UserPlazaId).ToList();
                    foreach (var item in InvData)
                        Result.Add(new PreInventoryPorgram_InventoryVM(item, CurrentUserId));

                }
                if (User.IsInRole("POS_Coordinador"))
                {


                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

                    UserPlazaId = CurrentUserPlazaId;

                    InvData = _PreInventoryPorgram_InventoryRepository.FindBy(a =>
                            (a.PreInventoryProgram.Week == currentWeek && a.PreInventoryProgram.Created_Date.Year== DateStart.Year)
                            && a.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                           && (Warehouse == null || a.PreInventoryProgram.WHS_WarehouseId_FK == Warehouse)
                           && (Zone == null || a.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == Zone)
                           && (Division == null || a.PreInventoryProgram.Warehouse.Cat_DivisionId_FK == Division)
                           && (State == null || a.PreInventoryProgram.Warehouse.City.Cat_StateId_FK == State)
                           && (City == null || a.PreInventoryProgram.Warehouse.Cat_CityId_FK == City)
                           && (Plaza == null || a.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == Plaza)
                           && (
                             Status == null
                                ||
                                (Status == 100 && a.IsClosed == true && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status == 101 && a.IsClosed == false && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status != 100 && Status != 101 && a.Inventory.Sys_InventoryStatusId_FK == Status)
                                )
                            && (BranchType == null || a.PreInventoryProgram.Warehouse.Cat_BranchTypeId_FK == BranchType)
                           ).Where(x => x.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == CurrentUserZoneId).ToList();
                    foreach (var item in InvData)
                        Result.Add(new PreInventoryPorgram_InventoryVM(item, CurrentUserId));

                }

                if (User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_Auditor"))
                {


                    InvData = _PreInventoryPorgram_InventoryRepository.FindBy(a =>
                            (a.PreInventoryProgram.Week == currentWeek && a.PreInventoryProgram.Created_Date.Year == DateStart.Year)
                            && a.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                           && (Warehouse == null || a.PreInventoryProgram.WHS_WarehouseId_FK == Warehouse)
                           && (Zone == null || a.PreInventoryProgram.Warehouse.Cat_ZoneId_FK == Zone)
                           && (Division == null || a.PreInventoryProgram.Warehouse.Cat_DivisionId_FK == Division)
                           && (State == null || a.PreInventoryProgram.Warehouse.City.Cat_StateId_FK == State)
                           && (City == null || a.PreInventoryProgram.Warehouse.Cat_CityId_FK == City)
                           && (Plaza == null || a.PreInventoryProgram.Warehouse.Cat_PlazaId_FK == Plaza)
                           && (
                             Status == null
                                ||
                                (Status == 100 && a.IsClosed == true && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status == 101 && a.IsClosed == false && a.Inventory.Sys_InventoryStatusId_FK == null)
                                ||
                                (Status != 100 && Status != 101 && a.Inventory.Sys_InventoryStatusId_FK == Status)
                                )

                            && (BranchType == null || a.PreInventoryProgram.Warehouse.Cat_BranchTypeId_FK == BranchType)
                           ).ToList();
                    foreach (var item in InvData)
                        Result.Add(new PreInventoryPorgram_InventoryVM(item, CurrentUserId));

                }
                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(Resource.Division, typeof(string));
                dt.Columns.Add(Resource.Zone, typeof(string));
                dt.Columns.Add(Resource.Folio, typeof(string));
                dt.Columns.Add(Resource.CreatedDate, typeof(string));
                dt.Columns.Add(Resource.Status, typeof(string));
                dt.Columns.Add(Resource.Day, typeof(string));
                dt.Columns.Add(Resource.Group + " 1", typeof(string));
                dt.Columns.Add(Resource.Group + " 2", typeof(string));
                dt.Columns.Add(Resource.Week, typeof(string));
                dt.Columns.Add(Resource.Date, typeof(string));
                dt.Columns.Add(Resource.User, typeof(string));
                dt.Columns.Add(Resource.Observations, typeof(string));
                if (ViewBag.Admin)
                {
                    dt.Columns.Add("Piezas Contadas", typeof(string));
                    dt.Columns.Add("Piezas POS", typeof(string));
                    dt.Columns.Add("% " + Resource.Count, typeof(string));
                    dt.Columns.Add("¿" + Resource.Closed + "?", typeof(string));
                }
               

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;


                foreach (var item in Result)
                {
                    string commaSeparatedNames = "";
                    if (item.ListGroup2 != null && item.ListGroup2.Count > 0)
                    {
                        var groupNames = item.ListGroup2.Select(items => items.Group2Name).ToList();
                        commaSeparatedNames = string.Join(", ", groupNames);
                    }

                    //dt.Rows.Add(
                    //    item.Branch,
                    //    item.Folio,
                    //    item.DatePreInventoryProgram,
                    //    item.Status,
                    //    item.Day,
                    //    item.Group1,
                    //    commaSeparatedNames,
                    //    item.Week,
                    //    item.Date,
                    //    item.User,
                    //    item.Comment
                    //    if (ViewBag.Admin)
                    //    {
                    //    string.Format("{0:N0}", item.CountPices),
                    //    string.Format("{0:N0}", item.POSPices),
                    //    string.Format("{0:N2}", item.PercentageCompleted),
                    //    item.IsClosed?"Si":"No" 
                    //    }
                    // );
                    // Initialize a list of objects to hold the row data
                    var rowData = new List<object>
                    {
                    item.Branch,
                    item.Division,
                    item.Zone,
                    item.Folio,
                    item.DatePreInventoryProgram,
                    item.Status,
                    item.Day,
                    item.Group1,
                    commaSeparatedNames,
                    item.Week,
                    item.Date,
                    item.User,
                    item.Comment
                    };

                    // Conditionally add admin-specific columns if ViewBag.Admin is true
                    if (ViewBag.Admin)
                    {
                        rowData.Add(string.Format("{0:N0}", item.CountPices));
                        rowData.Add(string.Format("{0:N0}", item.POSPices));
                        rowData.Add(string.Format("{0:N2}", item.PercentageCompleted));
                        rowData.Add(item.IsClosed ? "Si" : "No");
                    }

                    // Add the row to the DataTable
                    dt.Rows.Add(rowData.ToArray());

                }

                string fileName = string.Format("{0}", Resource.PreInventory);

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));




            }
            catch (Exception e) { return Content("No file name provided"); }
        }
        public ActionResult ControlDesk(int Id, int DayCode = 9)
        {

            var company = _CompanyRepository.GetSingle(X => X.Id == CurrentCompanyId);

            ViewBag.Admin = false;
            ViewBag.Title = Resource.PreInventory;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                
            }
            else if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                
            }
            else if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
             
            }
            else if (User.IsInRole("POS_Admin") || User.IsInRole("Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
               
            }
            ViewBag.Day = DayCode;

            InventoryVM vm = new InventoryVM();

            var Inventory = _InventoryRepository.GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

            if (Inventory == null)
                return RedirectToAction("Index");
            vm = new InventoryVM(Inventory, CurrentUserId, true);



            GetViewBags();
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Count, Inventory.TypeInventory.Name, Inventory.Warehouse.Name);
            ViewBag.Action = "ControlDesk";
            ViewBag.TypeInvntory = Inventory.Sys_TypeInventoryId_FK;
            ViewBag.InventoryId = Inventory.Id;
            ViewBag.StatusId = Inventory.Sys_InventoryStatusId_FK;
            ViewBag.AutoSave = company.CompanyConfigPOS.MaximumItemAutoSave;
            return View(vm);
        }


        public ActionResult Articles(int Id, int TabNumber = 2)
        {
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }
            else if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Admin") || User.IsInRole("Admin") || User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }

            InventoryVM Result = new InventoryVM();
            try
            {
                var inventory = _InventoryRepository
                    .GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                if (inventory != null)
                {
                    ViewBag.Title = "Lista Artículos";
                    ViewBag.InventoryId = inventory.Id;
                    ViewBag.Count = inventory.Sys_InventoryStatusId_FK;
                    ViewBag.InventoryWithShelf = _CompanyRepository
                        .GetSingle(a => a.Id == CurrentCompanyId)
                        .CompanySystemAlteration
                        .InventoryWithShelf;

                    // Construir InventoryVM a partir de la entidad Inventory
                    Result = new InventoryVM(inventory, CurrentUserId);
                    Result.TabNumber = TabNumber;



                }
                ViewBag.StatusId = Result.StatusId;
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo DoInventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(Result);
        }



        public ActionResult Report(int Id, int TabNumber = 1)
        {
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }
            else if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Admin") || User.IsInRole("Admin") || User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }

            InventoryVM Result = new InventoryVM();
            try
            {
                var inventory = _InventoryRepository
                    .GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                if (inventory != null)
                {
                    ViewBag.Title = "Lista Artículos";
                    ViewBag.InventoryId = inventory.Id;
                    ViewBag.Count = inventory.Sys_InventoryStatusId_FK;
                    ViewBag.InventoryWithShelf = _CompanyRepository
                        .GetSingle(a => a.Id == CurrentCompanyId)
                        .CompanySystemAlteration
                        .InventoryWithShelf;

                    // Construir InventoryVM a partir de la entidad Inventory
                    Result = new InventoryVM(inventory, CurrentUserId);
                    Result.TabNumber = TabNumber;



                }
                ViewBag.StatusId = Result.StatusId;
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo DoInventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View("Articles",Result);
        }


        private void GetViewBags()
        {

            var _Company = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);

            //ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.WarehouseActive = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeInventory = CbmTypeInventory;
            ViewBag.Status = CbmStatus;

            ViewBag.ClosePreinventory = User.IsInRole("Admin") || User.IsInRole("POS_PreInvCerrar");


            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);



            if (User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_Auditor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            }
            else
            {
                if (User.IsInRole("POS_Coordinador"))
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                
                else
                if (User.IsInRole("POS_Supervisor"))
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                else
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId).Where(a => a.Value == CurrentUserWarehouseId.ToString());

            }


            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            //ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);
            //ViewBag.ThirdGroup = _IComboBox.GetThirdGroup(null, true);

            ViewBag.GroupDays = _IComboBox.GetGroupDays();


            ViewBag.ClosingPreinventory = _Company.CompanyConfigPOS.ClosingPreinventory;
            ViewBag.PercentagePreinventory = _Company.CompanyConfigPOS.PercentagePreinventory;
            ViewBag.PercentagePreinventory2 = _Company.CompanyConfigPOS.PercentagePreinventory2;


        }


        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Initiated, Value = "1" };
                yield return new SelectListItem { Text = "Conteo", Value = "2" };
                yield return new SelectListItem { Text = Resource.Finalized, Value = "10" };

                // virtuales
                yield return new SelectListItem { Text = Resource.Finalized + " Sin Stock", Value = "100" };
                yield return new SelectListItem { Text = "Sin Ejecucion", Value = "101" };
            }
        }

        private IEnumerable<SelectListItem> CbmTypeInventory
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Audit, Value = "4" };
                yield return new SelectListItem { Text = "Pre " + Resource.Inventory, Value = "5" };
            }
        }




        #region ajax


        public ActionResult Generate()
        {
            //List<Warehouse> WHS_Ids = new List<Warehouse>();

            var WHS_Ids = _WarehouseRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId
            && x.Active
            && x.BranchType.Code == "2"
            //&& x.BranchType.Code=="2"
            //&& x.Id == 7
            //&& x.Cat_PlazaId_FK != 1
            ).ToList();
            var PreInvProgram = _PreInventoryScheduleRepository.FindBy(x=>x.Active).ToList();

            if (WHS_Ids == null)
                return Json(0);

            try
            {
                CultureInfo ci = CultureInfo.CurrentCulture;
                int currentWeek = ci.Calendar.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

                foreach (var item in WHS_Ids)
                {

                    var MaxFolio= _PreInventoryProgramRepository.FindBy(a => a.WHS_WarehouseId_FK == item.Id).Select(a => a.Folio).DefaultIfEmpty(0).Max() + 1;

                    PreInventoryProgram pip = new PreInventoryProgram
                    {
                        Folio = MaxFolio,
                        WHS_WarehouseId_FK = item.Id,
                        Week = currentWeek,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now
                    };
                    _PreInventoryProgramRepository.Add(pip);

                    foreach (var item2 in PreInvProgram)
                    {
                        

                     

                        PreInventoryPorgram_Inventory ppi = new PreInventoryPorgram_Inventory
                        {
                            PreInventoryProgramId_Fk = pip.Id,
                            PreInventory_ScheduleId_Fk=item2.Id
                        };
                        _PreInventoryPorgram_InventoryRepository.Add(ppi);

                        _unitOfWork.Commit();

                    }
                }

                return Json(1);
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }


        [HttpPost]
        public ActionResult OpenInventory(int Id)
        {
            try
            {
                var DataPreInventoryPorgram_Inventory = _PreInventoryPorgram_InventoryRepository.GetSingle(s => s.Id == Id);
                if (DataPreInventoryPorgram_Inventory == null)
                    return Json(1);

                var Data = _PreInventoryPorgram_InventoryRepository.GetSingle(x => x.Id == Id);
                var W = _WarehouseRepository.GetSingle(s => s.Id == Data.PreInventoryProgram.WHS_WarehouseId_FK);
                DateTime time = Date_Now(W.TimeZoneId).Date;
                DateTime now = Date_Now(W.TimeZoneId);

                if (Data == null)
                    return Json(1);

                var singleWarehouse = new int[] { Data.PreInventoryProgram.WHS_WarehouseId_FK };
                var Group1Filter = Data.PreInventorySchedule.Cat_GroupId_Fk;
                List<int> Group2Filter = Data.PreInventorySchedule.PreInventoryScheduleGroup2.Select(x => x.Cat_SubGroupId_Fk).ToList();

                var WHSnoseries = _Warehouse_LotItemRepository.GetWarehouse_LotItemsV2(CurrentCompanyId, singleWarehouse, null, null, null, null,
                   null, null, null, true, null, null, Group1Filter, null, null, null, null, null, null, null, null, null, null, null, null)
                    .Where(a => a.Warehouse_Lot.WarehouseItem.Article.Serialized == false && (Group2Filter.Count() == 0 || Group2Filter.Contains(a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK))).ToList();

                var WHSseries = _Warehouse_LotItemRepository.GetWarehouse_LotItemsV2(CurrentCompanyId, singleWarehouse, null, null, null, null,
                null, null, null, true, null, null, Group1Filter, null, null, null, null, null, null, null, null, null, null, null, null)
                 .Where(a => a.Warehouse_Lot.WarehouseItem.Article.Serialized == true
                 && (Group2Filter.Count() == 0 || Group2Filter.Contains(a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK))
                 ).ToList();

                if ((WHSseries == null || WHSseries.Count() == 0) && (WHSnoseries == null || WHSnoseries.Count() == 0))
                {
                    var PreInventoryPorgram_Inventory = _PreInventoryPorgram_InventoryRepository.GetSingle(x => x.Id == Id);
                    if (PreInventoryPorgram_Inventory != null)
                    {
                        PreInventoryPorgram_Inventory.IsClosed = true;
                    }
                    _unitOfWork.Commit();
                    return Json(2);
                }
                    

                int Folio = _InventoryRepository.NextFolioAudit(Data.PreInventoryProgram.WHS_WarehouseId_FK, 5);

                // Crear un nuevo inventario
                Inventory NewInventory = new Inventory();
                NewInventory.AddInventoryPOS(WHSseries, Data.PreInventoryProgram.WHS_WarehouseId_FK, Folio, 5, CurrentUserId, true, now);

                if (WHSnoseries != null && WHSnoseries.Any())
                {
                    var TempItems = NewInventory.InventoryItem.ToList();
                    List<InventoryItem> Items = new List<InventoryItem>();

                    foreach (var group in WHSnoseries.GroupBy(x => x.Warehouse_Lot.WarehouseItem.Id))
                    {
                        var totalQuantity = WHSnoseries.Where(a => a.Warehouse_Lot.WarehouseItem.Id == group.Key)?
                                                        .Sum(a => a.CurrentQuantity + (a.Warehouse_Reserved?.Quantity ?? 0));

                        Items.Add(new InventoryItem()
                        {
                            Inv_InventoryId_FK = NewInventory.Id,
                            WHS_WarehouseItemId_FK = group.Key,
                            CurrentQuantity = totalQuantity ?? -100,
                            Created_User = CurrentUserId,
                            Created_Date = now
                        });
                    }

                    if (TempItems.Any())
                    {
                        TempItems.AddRange(Items);
                        NewInventory.InventoryItem = TempItems;
                    }
                    else
                    {
                        NewInventory.InventoryItem = Items;
                    }
                }

                _InventoryRepository.Add(NewInventory);

                // SE AGREGAN LOS USUARIOS AUT
                var users = _UserRepository.FindBy(x => x.WHS_WarehouseId_FK == Data.PreInventoryProgram.WHS_WarehouseId_FK &&
                         (x.UserRole.Any(r => r.Role.Name == "POS_Vendedor") ||
                          x.UserRole.Any(r => r.Role.Name == "POS_Supervisor")));

                // Vincular usuarios al nuevo inventario
                foreach (var user in users)
                {
                    InventorySellers seller = new InventorySellers
                    {
                        InventoryId_Fk = NewInventory.Id,
                        UserId_Fk = user.Id
                    };
                    _InventorySellersRepository.Add(seller);
                }

                // Relacionar la programación y el inventario que se creó
                DataPreInventoryPorgram_Inventory.InventoryId_Fk = NewInventory.Id;
                _unitOfWork.Commit();

                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        //public ActionResult Count(List<Dictionary<string, object>> model, string Comment)
        //{
        //    try
        //    {

        //        if (model == null)
        //            return Json(3);

        //        foreach (var conteo in model)
        //        {

        //            int Inventory = Convert.ToInt32(conteo["Inventory"]);
        //            int Count = 1;
        //            string Shelf = "A1";
        //            int? LotItemFolio = conteo["LotItemFolio"] != null && !string.IsNullOrEmpty(conteo["LotItemFolio"].ToString()) ? Convert.ToInt32(conteo["LotItemFolio"]) : (int?)null;
        //            decimal Quantity = Convert.ToDecimal(conteo["Quantity"]);
        //            decimal Price = Convert.ToDecimal(conteo["Price"]);
        //            int? WarehouseItem = !string.IsNullOrEmpty(conteo["WarehouseItem"].ToString()) ? Convert.ToInt32(conteo["WarehouseItem"]) : (int?)null;


        //            var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
        //            if (_Inventory == null)
        //                return Json(0);

        //            //if (_Inventory.Sys_InventoryStatusId_FK != Count)
        //            //    return Json(6);

        //            if (LotItemFolio != null)
        //            {
        //                //var LotItems = Utilities.GetLotItemChildrens();


        //                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => LotItemFolio == null || a.Folio == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article);
        //                if (LotItem == null || LotItem.Warehouse_LotItem_Parent != null)
        //                    return Json(2);

        //                if (_Inventory.Sys_TypeInventoryId_FK != 1)
        //                    if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id && a.WHS_WarehouseLotItem_ParentId_FK == LotItem.Id).Any())
        //                        return Json(3);

        //                string _Shelf = Shelf;
        //                bool InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.InventoryWithShelf;
        //                if (InventoryWithShelf)
        //                {
        //                    if (Shelf == "")
        //                        return Json(7);
        //                }
        //                else
        //                    _Shelf = LotItem.Shelf;

        //                var _Count = _InventoryCountRepository.GetSingle(a =>
        //                    a.WHS_WarehouseLotItemId_FK == LotItem.Id
        //                    && a.Inv_InventoryId_FK == _Inventory.Id
        //                    && a.Shelf == _Shelf
        //                );

        //                if (_Count == null)
        //                {
        //                    InventoryCount NewCount = new InventoryCount();
        //                    NewCount.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, true, Price, null, LotItem);
        //                    _InventoryCountRepository.Add(NewCount);
        //                    _unitOfWork.Commit();
        //                }
        //                else
        //                    _Count.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, false, Price, null, LotItem);

        //            }
        //            else
        //            {
        //                var Whs_Item = _WarehouseItemRepository.GetSingle(a => a.Id == WarehouseItem, a => a.Article);
        //                if (Whs_Item == null)
        //                    return Json(2);

        //                if (_Inventory.Sys_TypeInventoryId_FK != 1)
        //                    if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id).Any())
        //                        return Json(3);

        //                string _Shelf = Shelf;
        //                bool InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.InventoryWithShelf;

        //                var _Count = _InventoryCountRepository.GetSingle(a =>
        //                       a.WHS_WarehouseItemId_FK == WarehouseItem
        //                       && a.Inv_InventoryId_FK == _Inventory.Id
        //                   );

        //                if (_Count == null)
        //                {
        //                    InventoryCount NewCount = new InventoryCount();
        //                    NewCount.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, true, Price, WarehouseItem, null);
        //                    _InventoryCountRepository.Add(NewCount);
        //                    _unitOfWork.Commit();
        //                }
        //                else
        //                    _Count.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, false, Price, WarehouseItem, null);




        //            }



        //        }



        //        var inventoryId = model.Select(a => Convert.ToInt32(a["Inventory"])).FirstOrDefault();
        //        var _InventoryId = _InventoryRepository.GetSingle(a => a.Id == inventoryId);

        //        var data = _PreInventoryPorgram_InventoryRepository.GetSingle(x => x.InventoryId_Fk == inventoryId);

        //        data.Comment = Comment;

        //        _PreInventoryPorgram_InventoryRepository.Edit(data);

        //        if (_InventoryId != null)
        //        {
        //            //Actualizar el estado del inventario a 2 // en conteo
        //            _InventoryId.Sys_InventoryStatusId_FK = 2;
        //            _InventoryRepository.Edit(_InventoryId);
        //            _unitOfWork.Commit();
        //        }


        //        return Json(new { success = true, message = "Conteo guardado exitosamente" });
        //    }
        //    catch
        //    {

        //        return Json(new { success = false, message = "Hubo un error al procesar el conteo" });
        //    }
        //}



        public ActionResult Count(List<Dictionary<string, object>> model, string Comment)
        {
            try
            {
                if (model == null || !model.Any())
                    return Json(3);

                const int LoteLNT = 50;
                var lotes = model.Select((item, index) => new { Item = item, Index = index })
                                  .GroupBy(x => x.Index / LoteLNT)
                                  .Select(g => g.Select(x => x.Item).ToList())
                                  .ToList();

                foreach (var lote in lotes)
                {
                    foreach (var conteo in lote)
                    {
                        int Inventory = Convert.ToInt32(conteo["Inventory"]);
                        int Count = 1;
                        string Shelf = "A1";
                        int? LotItemFolio = conteo["LotItemFolio"] != null && !string.IsNullOrEmpty(conteo["LotItemFolio"].ToString()) ? Convert.ToInt32(conteo["LotItemFolio"]) : (int?)null;
                        decimal Quantity = Convert.ToDecimal(conteo["Quantity"]);
                        decimal Price = Convert.ToDecimal(conteo["Price"]);
                        int? WarehouseItem = !string.IsNullOrEmpty(conteo["WarehouseItem"].ToString()) ? Convert.ToInt32(conteo["WarehouseItem"]) : (int?)null;

                        var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                        if (_Inventory == null)
                            return Json(0);

                        if (LotItemFolio != null)
                        {
                            var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article);
                            if (LotItem == null || LotItem.Warehouse_LotItem_Parent != null)
                                return Json(2);

                            if (_Inventory.Sys_TypeInventoryId_FK != 1)
                                if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id && a.WHS_WarehouseLotItem_ParentId_FK == LotItem.Id).Any())
                                    return Json(3);

                            string _Shelf = Shelf;
                            bool InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.InventoryWithShelf;
                            if (InventoryWithShelf)
                            {
                                if (Shelf == "")
                                    return Json(7);
                            }
                            else
                                _Shelf = LotItem.Shelf;

                            var _Count = _InventoryCountRepository.GetSingle(a =>
                                a.WHS_WarehouseLotItemId_FK == LotItem.Id
                                && a.Inv_InventoryId_FK == _Inventory.Id
                                && a.Shelf == _Shelf
                            );

                            if (_Count == null)
                            {
                                InventoryCount NewCount = new InventoryCount();
                                NewCount.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, true, Price, null, LotItem);
                                _InventoryCountRepository.Add(NewCount);
                            }
                            else
                            {
                                _Count.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, false, Price, null, LotItem);
                            }
                        }
                        else
                        {
                            var Whs_Item = _WarehouseItemRepository.GetSingle(a => a.Id == WarehouseItem, a => a.Article);
                            if (Whs_Item == null)
                                return Json(2);

                            if (_Inventory.Sys_TypeInventoryId_FK != 1)
                                if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id).Any())
                                    return Json(3);

                            string _Shelf = Shelf;
                            bool InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.InventoryWithShelf;

                            var _Count = _InventoryCountRepository.GetSingle(a =>
                                   a.WHS_WarehouseItemId_FK == WarehouseItem
                                   && a.Inv_InventoryId_FK == _Inventory.Id
                               );

                            if (_Count == null)
                            {
                                InventoryCount NewCount = new InventoryCount();
                                NewCount.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, true, Price, WarehouseItem, null);
                                _InventoryCountRepository.Add(NewCount);
                            }
                            else
                            {
                                _Count.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, false, Price, WarehouseItem, null);
                            }
                        }
                    }
                    _unitOfWork.Commit(); // Commit después de procesar cada lote
                }

                var inventoryId = model.Select(a => Convert.ToInt32(a["Inventory"])).FirstOrDefault();
                var _InventoryId = _InventoryRepository.GetSingle(a => a.Id == inventoryId);

                if (_InventoryId != null)
                {
                    var data = _PreInventoryPorgram_InventoryRepository.GetSingle(x => x.InventoryId_Fk == inventoryId);
                    data.Comment = Comment;
                    _PreInventoryPorgram_InventoryRepository.Edit(data);

                    // Actualizar el estado del inventario a 2 (en conteo)
                    _InventoryId.Sys_InventoryStatusId_FK = 2;
                    _InventoryRepository.Edit(_InventoryId);
                    _unitOfWork.Commit();
                }

                return Json(new { success = true, message = "Conteo guardado exitosamente" });
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return Json(new { success = false, message = "Hubo un error al procesar el conteo: " + ex.Message });
            }
        }



        public ActionResult CloseCount(int Inventory, int Count)
        {
            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                if (_Inventory == null)
                    return Json(0);

                if (_Inventory.Sys_InventoryStatusId_FK != Count)
                    return Json(2);

                _Inventory.CloseCount(Count, CurrentUserId);

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }


        public ActionResult SaveResults(List<Dictionary<string, object>> model)
        {
            try
            {
                decimal totalToPay = model.Sum(item => Convert.ToDecimal(item["TotalDifference"]));


                foreach (var group in model)
                {
                    int Inventory = Convert.ToInt32(group["InventoryId"]);
                    int GroupId = Convert.ToInt32(group["GroupId"]);
                    int? SubGroupId = group["SubGroupId"] != null ? Convert.ToInt32(group["SubGroupId"]) : (int?)null;

                    decimal MissingMoney = Convert.ToDecimal(group["MissingMoney"]);
                    decimal SpareMoney = Convert.ToDecimal(group["SpareMoney"]);
                    decimal ToPay = Convert.ToDecimal(group["TotalDifference"]);
                    decimal? Count = group["Count"] != null ? Convert.ToDecimal(group["Count"]) : (decimal?)null;





                    var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                    if (_Inventory == null)
                        return Json(0);




                    InventoryDifference NewCount = new InventoryDifference();
                    NewCount.UpdateInventoryDifference(Inventory, GroupId, SubGroupId, MissingMoney, SpareMoney, ToPay, CurrentUserId, true, null, Count);
                    _InventoryDifferenceRepository.Add(NewCount);
                    //_unitOfWork.Commit();

                }

                var inventoryId = model.Select(a => Convert.ToInt32(a["InventoryId"])).FirstOrDefault();
                var ArqueoFinId = model.Any(a => a.ContainsKey("ArqueoId")) ? model.Select(a => Convert.ToInt32(a["ArqueoId"])).FirstOrDefault() : (int?)null;


                var _InventoryId = _InventoryRepository.GetSingle(a => a.Id == inventoryId);
                if (_InventoryId != null)
                {
                    //Actualizar el estado del inventario 
                    _InventoryId.Sys_InventoryStatusId_FK = 10;
                    _InventoryId.ArqueoFinId_FK = ArqueoFinId;
                    _InventoryRepository.Edit(_InventoryId);
                }

                var PreInventoryPorgram_Inventory = _PreInventoryPorgram_InventoryRepository.GetSingle(x=>x.InventoryId_Fk== inventoryId);
                if (PreInventoryPorgram_Inventory!=null)
                {
                    PreInventoryPorgram_Inventory.IsClosed = true;
                }



                _unitOfWork.Commit();
                return Json(new { success = true, message = "Guardado exitosamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "ERROR" });
            }
        }

        public ActionResult Authorize(int Inventory)
        {
            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                if (_Inventory == null)
                    return Json(0);


                if (_Inventory != null)
                {
                    //Actualizar el estado del inventario a 8 // autorizado
                    _Inventory.Sys_InventoryStatusId_FK = 5;
                    _InventoryRepository.Edit(_Inventory);
                    _unitOfWork.Commit();
                }
                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        public ActionResult Reconcile(int Id)
        {
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }
            else if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Admin") || User.IsInRole("Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }

            InventoryVM Result = new InventoryVM();
            try
            {
                var inventory = _InventoryRepository
                    .GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                if (inventory != null)
                {
                    ViewBag.Title = "Lista Artículos";
                    ViewBag.InventoryId = inventory.Id;
                    ViewBag.Count = inventory.Sys_InventoryStatusId_FK;
                    ViewBag.InventoryWithShelf = _CompanyRepository
                        .GetSingle(a => a.Id == CurrentCompanyId)
                        .CompanySystemAlteration
                        .InventoryWithShelf;

                    // Construir InventoryVM a partir de la entidad Inventory
                    Result = new InventoryVM(inventory, CurrentUserId);




                }
                ViewBag.StatusId = Result.StatusId;
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo DoInventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            return View(Result);
        }




        public ActionResult recoSave(int Id)
        {
            try
            {
                var Inventory = _InventoryRepository.GetSingle(a => a.Id == Id);

                Inventory.FinalInventory(CurrentUserId);
                Inventory.Sys_InventoryStatusId_FK = 10;

                _unitOfWork.Commit();

                return Json(1);

            }
            catch (Exception)
            {


                return Json(0);
            }




        }


        #endregion





        #region PDF


        public ActionResult Resume_PDF(int Id)
        {
            PDFResumeVM VM = new PDFResumeVM();
            try
            {
                var data = _InventoryRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return RedirectToAction("Index");
                VM = new PDFResumeVM(data);
                VM.Img = false;
            }
            catch { return RedirectToAction("Index"); }

            var Builder = new PDFResult(this, "PDFResume", VM, false, "");
            return Builder.GetPdf();
        }

        #endregion


        public ActionResult Upload()
        {
            List<string> result = new List<string>();
            int ID = Convert.ToInt32(Request.Form["ID"]);
            Inventory BC = _InventoryRepository.GetSingle(s => s.Id == ID);

            try
            {
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.Stream fileStream = file.InputStream;

                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\InventoryAudit\" + BC.Id + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    file.SaveAs(FileDirect + fileName);

                    InventoryFile NewFiles = new InventoryFile();
                    NewFiles.Created_User = CurrentUserId;
                    NewFiles.Created_Date = DateTime.Now;
                    NewFiles.Name = fileName;
                    BC.InventoryFile.Add(NewFiles);


                    if (mimeType != "image/jpeg" && mimeType != "image/png")
                    {
                        BC.Sys_InventoryStatusId_FK = 8;
                    }

                }
                BC.Modified_Date = DateTime.Now;
                BC.Modified_User = CurrentUserId;
                _InventoryRepository.Edit(BC);

                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch
            {
                return Content(Resource.Error, "text/plain");
            }
        }


        public ActionResult UpdateStock(int Id)
        {

            //var Data = _PreInventoryPorgram_InventoryRepository.GetSingle(x => x.Id == Id);

            var Data = _PreInventoryPorgram_InventoryRepository.GetSingle(x => x.InventoryId_Fk == Id);
            if (Data==null)
                return Json(0);

            try
            {
                var WarehouseId = _InventoryRepository.GetSingle(x => x.Id == Id).WHS_WarehouseId_FK;

                // Fetch TableAudit inventory items
                var TableAudit = _InventoryItemRepository.FindBy(x => x.Inv_InventoryId_FK == Id).ToList();
                var singleWarehouse = new int[] { Data.PreInventoryProgram.WHS_WarehouseId_FK };
                var Group1Filter = Data.PreInventorySchedule.Cat_GroupId_Fk;
                List<int> Group2Filter = Data.PreInventorySchedule.PreInventoryScheduleGroup2.Select(x => x.Cat_SubGroupId_Fk).ToList();


                var WhsNoSeries = _Warehouse_LotItemRepository.GetWarehouse_LotItemsV2(CurrentCompanyId, singleWarehouse, null, null, null, null,
                   null, null, null, true, null, null, Group1Filter, null, null, null, null, null, null, null, null, null, null, null, null)
                    .Where(a => a.Warehouse_Lot.WarehouseItem.Article.Serialized == false && (Group2Filter.Count() == 0 || Group2Filter.Contains(a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK))).ToList();






                List<InventoryItem> Items = new List<InventoryItem>();

                if (WhsNoSeries != null && WhsNoSeries.Any())
                {

                    foreach (var group in WhsNoSeries.GroupBy(x => x.Warehouse_Lot.WarehouseItem.Id))
                    {

                        var totalQuantity = WhsNoSeries.Where(a => a.Warehouse_Lot.WarehouseItem.Id == group.Key)?
                                                        .Sum(a => a.CurrentQuantity + (a.Warehouse_Reserved?.Quantity ?? 0));

                        Items.Add(new InventoryItem()
                        {
                            Inv_InventoryId_FK = Id,
                            WHS_WarehouseItemId_FK = group.Key,
                            CurrentQuantity = totalQuantity ?? -100,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now
                        });
                    }
                }
                Items.ToList();



                var Warehouse_LotItem = _Warehouse_LotItemRepository.GetWarehouse_LotItemsV2(CurrentCompanyId, singleWarehouse, null, null, null, null,
                null, null, null, true, null, null, Group1Filter, null, null, null, null, null, null, null, null, null, null, null, null)
                 .Where(a => a.Warehouse_Lot.WarehouseItem.Article.Serialized == true && (Group2Filter.Count() == 0 || Group2Filter.Contains(a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK))).ToList();



                var summarizedItems = Warehouse_LotItem.GroupBy(x => (x.Warehouse_Lot.WarehouseItem.Article.Id, x.Warehouse_Lot.Id))
                    .Select(group =>
                    {
                        var firstItem = group.First();
                        var LotItemParent = Utilities.GetLotItemParent(firstItem);
                        var totalQuantity = group.Sum(it => it.CurrentQuantity + (it.Warehouse_Reserved?.Quantity ?? 0));

                        return new InventoryItem
                        {

                            WHS_WarehouseLotItem_OriginalId_FK = firstItem.Id,
                            WHS_WarehouseLotItem_ParentId_FK = LotItemParent.Id,
                            CurrentQuantity = totalQuantity,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now
                        };
                    }).ToList();


                Items.AddRange(summarizedItems);

                Items.ToList();


                var processedItemIds = new HashSet<int>();

                foreach (var item in Items)
                {
                    var auditItem = TableAudit.FirstOrDefault(x =>
                        (item.WHS_WarehouseLotItem_OriginalId_FK == null || x.WHS_WarehouseLotItem_OriginalId_FK == item.WHS_WarehouseLotItem_OriginalId_FK) &&
                        (item.WHS_WarehouseItemId_FK == null || x.WHS_WarehouseItemId_FK == item.WHS_WarehouseItemId_FK) &&
                        x.Inv_InventoryId_FK == Id);

                    if (auditItem != null)
                    {
                        auditItem.CurrentQuantity = item.CurrentQuantity;
                        auditItem.Modified_User = CurrentUserId;
                        auditItem.Modified_Date = DateTime.Now;
                        _InventoryItemRepository.Edit(auditItem);
                        processedItemIds.Add(auditItem.Id);
                    }
                    else
                    {


                        if (item.WHS_WarehouseItemId_FK == null)
                        {
                            InventoryItem ii = new InventoryItem
                            {
                                Inv_InventoryId_FK = Id,
                                WHS_WarehouseLotItem_OriginalId_FK = item.WHS_WarehouseLotItem_OriginalId_FK,
                                WHS_WarehouseLotItem_ParentId_FK = item.WHS_WarehouseLotItem_ParentId_FK,
                                CurrentQuantity = item.CurrentQuantity,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now,
                            };
                            _InventoryItemRepository.Add(ii);
                        }
                        else
                        {
                            InventoryItem iic = new InventoryItem
                            {
                                Inv_InventoryId_FK = Id,
                                WHS_WarehouseItemId_FK = item.WHS_WarehouseItemId_FK,
                                CurrentQuantity = item.CurrentQuantity,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now,
                            };
                            _InventoryItemRepository.Add(iic);
                        }
                        _unitOfWork.Commit();

                    }
                }



                foreach (var auditItem in TableAudit)
                {
                    if (!processedItemIds.Contains(auditItem.Id))
                    {
                        auditItem.CurrentQuantity = 0;
                        auditItem.Modified_User = CurrentUserId;
                        auditItem.Modified_Date = DateTime.Now;
                        _InventoryItemRepository.Edit(auditItem);
                    }
                }


                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception ex)
            {
                return Json(0);
            }
        }



        public ActionResult ReportMonth()
        {

            GetViewBags();
            ViewBag.Admin = false;
            var UserPOS = _UserRepository.GetSingle(x => x.Id == CurrentUserId);

          
            //if (User.IsInRole("POS_Supervisor"))
            //{

            //    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
            //    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
            //    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());
            //}
            //if (User.IsInRole("POS_Vendedor"))
            //{

            //    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId.ToString());
            //    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
            //    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());
            //}
           
            //ViewBag.Status = CbmStatus;
            //List<ReportMonthVM> Result = new List<ReportMonthVM>();
            try
            {



                DateTime StarDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime EndDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1);

                //List<ReportMonthBranchVM> _Branch = _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                //&& w.Active == true
                //&& w.BranchType.Code=="2"
                
                //).OrderBy(x=>x.Code).ToList().Select(s => new ReportMonthBranchVM { Branch = s.Code + " | " + s.Name, BranchId = s.Id}).ToList();



                //CultureInfo cultureInfo = CultureInfo.InvariantCulture;
                //Calendar calendar = cultureInfo.Calendar;
                //CalendarWeekRule weekRule = cultureInfo.DateTimeFormat.CalendarWeekRule;
                //DayOfWeek firstDayOfWeek = cultureInfo.DateTimeFormat.FirstDayOfWeek;


                //DateTime currentDate = StarDate;

                //List<int> Weeks = new  List<int>();
                //while (currentDate <= EndDate)
                //{
                //    int weekOfYear = calendar.GetWeekOfYear(currentDate, weekRule, DayOfWeek.Monday);
                //    Weeks.Add(weekOfYear);

                //    currentDate = currentDate.AddDays(1);
                //}
                //var WeekIterator = Weeks.Distinct();

                //foreach (var item in WeekIterator)
                //{
                //    ReportMonthVM model = new ReportMonthVM();
                //    model.Branch = _Branch;
                //    model.NameMonth = StarDate.ToString("MMMM");
                //    model.MonthWeekNumber = item;
                //    model.Items = _PreInventoryPorgram_InventoryRepository.GetAll()
                //                .Where(x => x.PreInventoryProgram.Week == item).ToList()
                //                  .Select(s => new ReportMonthItemVM(s)).ToList();
                //    Result.Add(model);
                //}


            }
            catch
            { }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportMonth(DateTime DateStart,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {

            GetViewBags();
            ViewBag.Admin = false;
            var UserPOS = _UserRepository.GetSingle(x => x.Id == CurrentUserId);
            int year = DateStart.Year;

            if (User.IsInRole("POS_Supervisor"))
            {

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());
            }
            if (User.IsInRole("POS_Vendedor"))
            {

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId.ToString());
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());
            }
            ViewBag.Status = CbmStatus;
            List<ReportMonthVM> Result = new List<ReportMonthVM>();
            try
            {



                DateTime StarDate = new DateTime(DateStart.Year, DateStart.Month, 1);
                DateTime EndDate = new DateTime(DateStart.Year, DateStart.Month, 1).AddMonths(1).AddDays(-1);

                List<ReportMonthBranchVM> _Branch = _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                   &&  w.BranchType.Code == "2"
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
               && w.Active == true).OrderBy(x => x.Code).ToList().Select(s => new ReportMonthBranchVM { Branch = s.Code + " | " + s.Name, BranchId = s.Id }).ToList();


                var monthData = _PreInventoryPorgram_InventoryRepository.GetAll()
    .Where(x =>
        x.PreInventoryProgram.Created_Date >= StarDate &&
        x.PreInventoryProgram.Created_Date <= EndDate
    )
    .ToList();

                CultureInfo cultureInfo = CultureInfo.InvariantCulture;
                Calendar calendar = cultureInfo.Calendar;
                CalendarWeekRule weekRule = cultureInfo.DateTimeFormat.CalendarWeekRule;
                DayOfWeek firstDayOfWeek = cultureInfo.DateTimeFormat.FirstDayOfWeek;


                DateTime currentDate = StarDate;

                List<int> Weeks = new List<int>();
                while (currentDate <= EndDate)
                {
                    int weekOfYear = calendar.GetWeekOfYear(currentDate, weekRule, DayOfWeek.Monday);
                    Weeks.Add(weekOfYear);

                    currentDate = currentDate.AddDays(1);
                }
                var WeekIterator = Weeks.Distinct();

                foreach (var item in WeekIterator)
                {
                    ReportMonthVM model = new ReportMonthVM();
                    model.Branch = _Branch;
                    model.NameMonth = StarDate.ToString("MMMM");
                    model.MonthWeekNumber = item;

                    model.Items = monthData
                        .Where(x => x.PreInventoryProgram.Week == item)
                        .Select(s => new ReportMonthItemVM(s))
                        .ToList();

                    Result.Add(model);
                }


            }
            catch
            { }

            return View(Result);
        }


        public ActionResult GetExcelReportMonth(DateTime DateStart,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {
            GetViewBags();
            ViewBag.Admin = false;
            var UserPOS = _UserRepository.GetSingle(x => x.Id == CurrentUserId);


            if (User.IsInRole("POS_Supervisor"))
            {

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());
            }
            if (User.IsInRole("POS_Vendedor"))
            {

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId.ToString());
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_ZoneId_FK.ToString());
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == UserPOS.Warehouse.Cat_PlazaId_FK.ToString());
            }
            ViewBag.Status = CbmStatus;
            List<ReportMonthVM> Result = new List<ReportMonthVM>();
            try
            {



                DateTime StarDate = new DateTime(DateStart.Year, DateStart.Month, 1);
                DateTime EndDate = new DateTime(DateStart.Year, DateStart.Month, 1).AddMonths(1).AddDays(-1);

                List<ReportMonthBranchVM> _Branch = _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                   && w.BranchType.Code == "2"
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
               && w.Active == true).OrderBy(x => x.Code).ToList().Select(s => 
               new ReportMonthBranchVM { Branch = s.Code + " | " + s.Name, BranchId = s.Id
                   , Division = s.Division.Name
                   , Zona = s.Zone.Name
               }).ToList();



                CultureInfo cultureInfo = CultureInfo.InvariantCulture;
                Calendar calendar = cultureInfo.Calendar;
                CalendarWeekRule weekRule = cultureInfo.DateTimeFormat.CalendarWeekRule;
                DayOfWeek firstDayOfWeek = cultureInfo.DateTimeFormat.FirstDayOfWeek;


                DateTime currentDate = StarDate;

                List<int> Weeks = new List<int>();
                while (currentDate <= EndDate)
                {
                    int weekOfYear = calendar.GetWeekOfYear(currentDate, weekRule, DayOfWeek.Monday);
                    Weeks.Add(weekOfYear);

                    currentDate = currentDate.AddDays(1);
                }
                var WeekIterator = Weeks.Distinct();

                foreach (var item in WeekIterator)
                {
                    ReportMonthVM model = new ReportMonthVM();
                    model.Branch = _Branch;
                    model.NameMonth = StarDate.ToString("MMMM");
                    model.MonthWeekNumber = item;
                    model.Items = _PreInventoryPorgram_InventoryRepository.GetAll()
                                .Where(x => x.PreInventoryProgram.Week == item).ToList()
                                  .Select(s => new ReportMonthItemVM(s)).ToList();
                    Result.Add(model);
                }
                // Create DataTable and add the headers
                DataTable dt = new DataTable();
                dt.Columns.Add("Branch");
                dt.Columns.Add("Zona");
                dt.Columns.Add("Division");

                // Add week columns dynamically based on the data
                foreach (var item in Result)
                {
                    dt.Columns.Add($"Semana {item.MonthWeekNumber} - {item.NameMonth}");
                }

                // Populate the DataTable rows with data
                foreach (var branch in Result.FirstOrDefault()?.Branch ?? new List<ReportMonthBranchVM>())
                {
                    DataRow row = dt.NewRow();
                    row["Branch"] = branch.Branch;
                    row["Zona"] = branch.Zona;
                    row["Division"] = branch.Division;

                    foreach (var resultItem in Result)
                    {
                        // Group the items by InventoryId
                        var branchItems = resultItem.Items.Where(w => w.BranchId == branch.BranchId && w.InventoryId != null);
                        var itemCount = branchItems.Count();
                        var totalPercentage = branchItems.Sum(s => s.Percentage);
                        decimal averagePercentage = itemCount > 0 ? totalPercentage : 0;

                        // Ensure the average does not exceed 100%
                        if (averagePercentage > 100)
                        {
                            averagePercentage = 100;
                        }

                        // Add the calculated average percentage to the respective week column
                        row[$"Semana {resultItem.MonthWeekNumber} - {resultItem.NameMonth}"] = $"{averagePercentage:N2}%";
                    }

                    dt.Rows.Add(row);
                }


                string fileName = string.Format("{0}_{1}", Resource.Report,Resource.PreInventory);

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }
        }

        public ActionResult GetCityForState(int StateId)
        {
            try
            {
                return Json(_IComboBox.GetCity(StateId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetPlazaForCity(int CityId)
        {
            try
            {
                if (User.IsInRole("POS_Supervisor"))
                {
                    return Json(_IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + ""));
                }
                return Json(_IComboBox.GetPlaza(CurrentCompanyId, true));
            }
            catch { return Json(0); }
        }





        ///SUGGESTIONS
        ///

        [HttpPost]
        public ActionResult GetSuggestions(int id)
        {
            try
            {
                var data = _PreInventoryPorgram_InventoryRepository.GetSingle(x => x.InventoryId_Fk == id);
                if (data == null)
                    return Json(0, JsonRequestBehavior.AllowGet);

                List<object> Lst_Items = new List<object>();

                foreach (var item in data.Inventory.InventoryItem.Where(x=> x.Warehouse_LotItem_Original!=null))
                {
                    var ItemUnique = item.Warehouse_LotItem_Original?.ArticleFullName;


                    Lst_Items.Add(ItemUnique); 
                }
                foreach (var item in data.Inventory.InventoryItem.Where(x => x.WHS_WarehouseItemId_FK != null))
                {
                    var ItemUnique = item.WarehouseItem?.ArticleFullName;


                    Lst_Items.Add(ItemUnique);
                }
                return Json(Lst_Items);
            }
            catch (Exception)
            {
                return Json(0, JsonRequestBehavior.AllowGet);
            }
        }
    }
}