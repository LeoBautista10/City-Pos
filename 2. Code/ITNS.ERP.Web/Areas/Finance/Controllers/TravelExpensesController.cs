using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Model.System.enums.Finance.TravelExpenses;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Finance.TravelExpenses;
using ITNS.ERP.Web.ViewModels.Service.Folios;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class TravelExpensesController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Model.TravelExpenses> _TravelExpensesRepository;
        private readonly IEntityBaseRepository<TravelExpensesTickets> _TravelExpensesTicketsRepository;
        private readonly IEntityBaseRepository<TravelExpensesReservationFiles> _TravelExpensesReservationFilesRepository;
        private readonly IEntityBaseRepository<TravelExpensesLog> _TravelExpensesLogRepository;
        public readonly IEntityBaseRepository<TravelExpensesExpenseAccount> _TravelExpensesExpenseAccountRepository;
        public  readonly IEntityBaseRepository<TravelExpensesExpenseAccountItem> _TravelExpensesExpenseAccountItemRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<City> _CityRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Roles> _RolesRepository;
        private readonly IEntityBaseRepository<TypeOfTransport> _TypeOfTransportRepository;
        private readonly IEntityBaseRepository<Model.Folios> _FoliosRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<Model.Folios_Log> _Folios_LogRepository;
        #endregion


        #region Constructor
        public TravelExpensesController(
          IEntityBaseRepository<Model.TravelExpenses> PerDiemFormatRepository
        , IEntityBaseRepository<TravelExpensesTickets> TravelExpensesTicketsRepository
        , IEntityBaseRepository<TravelExpensesReservationFiles> TravelExpensesReservationFilesRepository
        , IEntityBaseRepository<TravelExpensesLog> TravelExpensesLogRepository
        , IEntityBaseRepository<TravelExpensesExpenseAccount> TravelExpensesExpenseAccountRepository
        , IEntityBaseRepository<TravelExpensesExpenseAccountItem> TravelExpensesExpenseAccountItemRepository
        , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
        , IEntityBaseRepository<City> CityRepository
        , IEntityBaseRepository<User> UserRepository
        , IEntityBaseRepository<Roles> RolesRepository
        , IEntityBaseRepository<TypeOfTransport> TypeOfTransportRepository
            , IEntityBaseRepository<Model.Folios> FoliosRepository
        , INotificationServices NotificationServices
        , IEntityBaseRepository<Model.Folios_Log> Folios_LogRepository
        , IComboBox ComboBoxExtensions
        , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _TravelExpensesRepository = PerDiemFormatRepository;
            _TravelExpensesTicketsRepository = TravelExpensesTicketsRepository;
            _TravelExpensesReservationFilesRepository = TravelExpensesReservationFilesRepository;
            _TravelExpensesLogRepository = TravelExpensesLogRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _CityRepository = CityRepository;
            _UserRepository = UserRepository;
            _RolesRepository = RolesRepository;
            _NotificationServices = NotificationServices;
            _TravelExpensesExpenseAccountRepository = TravelExpensesExpenseAccountRepository;
            _TravelExpensesExpenseAccountItemRepository = TravelExpensesExpenseAccountItemRepository;
            _TypeOfTransportRepository = TypeOfTransportRepository;
            _FoliosRepository = FoliosRepository;
            _Folios_LogRepository = Folios_LogRepository;
        }

        #endregion


        #region Actions
        // GET: Finance/TravelExpenses
        public ActionResult Index()
        {
            ICollection<TravelExpensesVM> ListResult = new List<TravelExpensesVM>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            int? UserId = null;
            if (User.IsInRole("GV_Req"))
                UserId = CurrentUserId;

            bool Admin=false, AdminTecnicos = false, AdminAdministracion = false, GestionReservaciones = false, GestionViaticos = false;
            try
            {
                
                List<TravelExpensesStatus> Status = new List<TravelExpensesStatus>(); ;

                if (User.IsInRole("GV_AutorizarDpto"))
                {
                    Status.Add(TravelExpensesStatus.Requested);
                    AdminTecnicos = true;
                }

                if (User.IsInRole("GV_AutorizaAdmon"))
                {
                    Status.Add(TravelExpensesStatus.AdminTechnicians_Authorized);
                    Status.Add(TravelExpensesStatus.SentTravelExpenses);
                    AdminAdministracion = true;
                }

                if (User.IsInRole("GV_Reservas"))
                {
                    Status.Add(TravelExpensesStatus.Administration_Authorized);
                    GestionReservaciones = true;
                }

                if (User.IsInRole("GV_Viaticos"))
                {
                    
                    Status.Add(TravelExpensesStatus.Reservations_Authorized);
                    Status.Add(TravelExpensesStatus.Administration_Authorized);
                    GestionViaticos = true;
                }

                if (User.IsInRole("Admin"))
                {
                    AdminTecnicos = true;
                    AdminAdministracion = true;
                    GestionReservaciones = true;
                    GestionViaticos = true;
                    Admin = true;

                }

                _TravelExpensesRepository.GetTravelExpenses(DateStart, DateEnd, CurrentCompanyId, UserId,null, Status)
                    .ToList()
                    .ForEach(er => ListResult.Add(new TravelExpensesVM(er,CurrentUserId)));

            }
            catch (Exception)
            {

            }
            ViewBag.Title = Resource.TravelExpenses;
            ViewBag.Estatus = StatusTravelExpense;
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Detail";

            ViewBag.AdminTecnicos = AdminTecnicos;
            ViewBag.AdminAdministracion = AdminAdministracion;
            ViewBag.GestionReservaciones = GestionReservaciones;
            ViewBag.GestionViaticos = GestionViaticos;
            ViewBag.Admin= Admin ;
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(ListResult);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, List<TravelExpensesStatus> Status)
        {
            ICollection<TravelExpensesVM> ListResult = new List<TravelExpensesVM>();

            int? UserId = null;
            if (User.IsInRole("GV_Req"))
                UserId = CurrentUserId;
            bool Admin = false, AdminTecnicos = false, AdminAdministracion = false, GestionReservaciones = false, GestionViaticos = false;
            try
            {
                if (Status == null)
                    Status = new List<TravelExpensesStatus>();


                AdminTecnicos = User.IsInRole("GV_AutorizarDpto");
                AdminAdministracion = User.IsInRole("GV_AutorizaAdmon");
                GestionReservaciones = User.IsInRole("GV_Reservas");
                GestionViaticos = User.IsInRole("GV_Viaticos");

                if (User.IsInRole("Admin"))
                {
                    AdminTecnicos = true;
                    AdminAdministracion = true;
                    GestionReservaciones = true;
                    GestionViaticos = true;
                    Admin = true;
                }

                _TravelExpensesRepository.GetTravelExpenses(DateStart, DateEnd, CurrentCompanyId, UserId, null, Status)
                    .ToList()
                    .ForEach(er => ListResult.Add(new TravelExpensesVM(er,CurrentUserId)));

            }
            catch (Exception e)
            {


            }
            ViewBag.Title = Resource.TravelExpenses;
            ViewBag.Estatus = StatusTravelExpense;
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.AdminTecnicos = AdminTecnicos;
            ViewBag.AdminAdministracion = AdminAdministracion;
            ViewBag.GestionReservaciones = GestionReservaciones;
            ViewBag.GestionViaticos = GestionViaticos;
            ViewBag.Admin = Admin;
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(ListResult);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Create + " " + Resource.PerDiemFormat;
            ViewBag.Action = "Create";
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Write";

            int? UserId = null;
            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;
            ViewBag.tickets = _ComboBoxExtensions.GetTicketByTechnical(null, null, UserId);

            return View(new TravelExpensesVM() { Status = TravelExpensesStatus.Created });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TravelExpensesVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int Folio = _TravelExpensesRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    TravelExpenses NewFormat = new TravelExpenses();
                    vm.Folio = Folio;
                    NewFormat.UpdateFormat(vm, CurrentUserId, CurrentCompanyId, true);
                    _TravelExpensesRepository.Add(NewFormat);
                    _unitOfWork.Commit();
                    #region Log
                    TravelExpensesLog NewLog = new TravelExpensesLog();
                    TravelExpensesLogVM logVM = new TravelExpensesLogVM
                    {
                        TravelExpensesId = NewFormat.Id,
                        EntryStatus = null,
                        ExitStatus = NewFormat.Status,
                        Comments = vm.Reason,
                        AverageTime = 0,
                    };
                    NewLog.AddLog(logVM, CurrentUserId);
                    _TravelExpensesLogRepository.Add(NewLog);

                    List<int> IdsTickets = vm.TicketIds;

                    ChangeStatusTickets(IdsTickets);
                    _unitOfWork.Commit();
                    #endregion
                    if (vm.IsRequest)
                        _NotificationServices.AuthorizeTravelExpenses(NewFormat.Id);

                    return RedirectToAction("Index");

                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            ViewBag.Title = Resource.Create + " " + Resource.PerDiemFormat;
            ViewBag.Action = "Create";
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Write";
            int? UserId = null;
            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;
            ViewBag.tickets = _ComboBoxExtensions.GetTicketByTechnical(null, null, UserId);

            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            TravelExpensesVM CVM = new TravelExpensesVM();
            try
            {
                var vnc = _TravelExpensesRepository.GetSingle(a => a.Id == Id &&
                                                                   a.CompanyId_FK == CurrentCompanyId
                                                                   &&
                                                                   (a.Status == TravelExpensesStatus.Created || a.Status == TravelExpensesStatus.AdminTechnicians_Reject ||
                                                                   a.Status == TravelExpensesStatus.Administration_Reject)
                                                                   );
                if (vnc == null)
                    return RedirectToAction("Index");

                CVM = new TravelExpensesVM(vnc);
            }
            catch { }


            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Edit, Resource.PerDiemFormat, CVM.Prefix);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            
            int? UserId = null;
            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;
            ViewBag.tickets = _ComboBoxExtensions.GetTicketByTechnical(null, null, UserId);

            return View("Create", CVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TravelExpensesVM vm)
        {
            TravelExpensesVM CVM = new TravelExpensesVM();
            try
            {
                var TExpenseData = _TravelExpensesRepository.GetSingle(a => a.Id == vm.Id && a.CompanyId_FK == CurrentCompanyId);
                if (TExpenseData == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    _TravelExpensesTicketsRepository.DeleteWhere(w => w.TravelExpensesId_FK == vm.Id);
                    TExpenseData.UpdateFormat(vm, CurrentUserId, CurrentCompanyId, false);
                    _TravelExpensesRepository.Edit(TExpenseData);

                    #region Log
                    TravelExpensesLog NewLog = new TravelExpensesLog();
                    TravelExpensesLogVM logVM = new TravelExpensesLogVM
                    {
                        TravelExpensesId = TExpenseData.Id,
                        EntryStatus = CVM.Status,
                        ExitStatus = TExpenseData.Status,
                        Comments = vm.Reason,
                        AverageTime = 0,
                    };
                    NewLog.AddLog(logVM, CurrentUserId);
                    _TravelExpensesLogRepository.Add(NewLog);

                    #endregion

                    _unitOfWork.Commit();

                    if (vm.IsRequest)
                        _NotificationServices.AuthorizeTravelExpenses(TExpenseData.Id);
                    return RedirectToAction("Index");
                }

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Edit, Resource.PerDiemFormat, CVM.Prefix);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            int? UserId = null;
            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;
            ViewBag.tickets = _ComboBoxExtensions.GetTicketByTechnical(null, null, UserId);
            return View("Create", CVM);
        }

        public ActionResult Detail(int Id)
        {
            TravelExpensesVM CVM = new TravelExpensesVM();
            try
            {
                var vnc = _TravelExpensesRepository.GetSingle(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId);
                if (vnc == null)
                    return RedirectToAction("Index");

                CVM = new TravelExpensesVM(vnc);
            }
            catch { }


            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Detail, Resource.PerDiemFormat, CVM.Prefix);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";


            
            return View("Create", CVM);
        }

        public ActionResult AdminTechnicians(int Id)
        {

            TravelExpensesVM TExpensesVM = new TravelExpensesVM();
            try
            {

                if (!User.IsInRole("Admin") && !User.IsInRole("GV_AutorizarDpto"))//admin tecnicos
                    return RedirectToAction("UnauthorizedAccess","Error", new { Area = "" });

                

               
                var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == Id &&
                                                                  a.CompanyId_FK == CurrentCompanyId &&
                                                                  a.Status == TravelExpensesStatus.Requested
                                                                  );

                if (TravelExpensesData == null)
                    return RedirectToAction("Index");


                TExpensesVM = new TravelExpensesVM(TravelExpensesData)
                {
                    AdminTechnicals_Authorization = new TravelExpensesAuthorizations()
                };
            }
            catch { }


            ViewBag.Action = "AdminTechnicians";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.TravelAllowance);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", TExpensesVM);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult AdminTechnicians(TravelExpensesVM vm)
        {
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("GV_AutorizarDpto"))//admin tecnicos
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                if (vm.AdminTechnicals_Authorization.Authorize == null)
                    ModelState.AddModelError("AdminTechnicals_Authorization.Authorize", Resource.Required);
                if (vm.AdminTechnicals_Authorization.Authorize == TravelExpensesStatus.AdminTechnicians_Reject && string.IsNullOrEmpty(vm.AdminTechnicals_Authorization.Observation))
                    ModelState.AddModelError("AdminTechnicals_Authorization.Observation", Resource.Required);

                if (ModelState.IsValid)
                {
                    var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == vm.Id &&
                                                                 a.CompanyId_FK == CurrentCompanyId &&
                                                                 a.Status == TravelExpensesStatus.Requested
                                                                 );

                    if (TravelExpensesData == null)
                    {
                        ModelState.AddModelError("", Resource.NoDataFound);
                        goto _return;
                    }


                    TravelExpensesData.Status = vm.AdminTechnicals_Authorization.Authorize.Value;
                    TravelExpensesData.AdminTechnicians_LastObservations = vm.AdminTechnicals_Authorization.Observation;
                    TravelExpensesData.Modified_Date = DateTime.Now;
                    TravelExpensesData.Modified_User = CurrentUserId;

                    _TravelExpensesRepository.Edit(TravelExpensesData);

                    #region Log
                    DateTime StartDate = TravelExpensesData.TravelExpensesLog.Where(a => a.ExitStatus == TravelExpensesStatus.Requested)
                                                                             .ToList()
                                                                             .OrderByDescending(a => a.Created_Date)
                                                                             .FirstOrDefault()
                                                                             .Created_Date;

                    decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                    TravelExpensesLog NewLog = new TravelExpensesLog();
                    NewLog.AddLog(new TravelExpensesLogVM
                    {
                        TravelExpensesId = TravelExpensesData.Id,
                        EntryStatus = TravelExpensesStatus.Requested,
                        ExitStatus = TravelExpensesData.Status,
                        Comments = vm.AdminTechnicals_Authorization.Observation,
                        AverageTime = (decimal)AverageTime,
                    }, CurrentUserId);
                    _TravelExpensesLogRepository.Add(NewLog);

                    #endregion


                    _unitOfWork.Commit();

                    _NotificationServices.AuthorizeTravelExpenses(TravelExpensesData.Id);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }

        _return:
            ViewBag.Action = "AdminTechnicians";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.TravelAllowance);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);

        }

        public ActionResult Administration(int Id)
        {

            TravelExpensesVM TExpensesVM = new TravelExpensesVM();
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("GV_AutorizaAdmon"))//admin Administracion
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == Id &&
                                                                  a.CompanyId_FK == CurrentCompanyId &&
                                                                  a.Status == TravelExpensesStatus.AdminTechnicians_Authorized
                                                                  );

                if (TravelExpensesData == null)
                    return RedirectToAction("Index");


                TExpensesVM = new TravelExpensesVM(TravelExpensesData)
                {
                    Administration_Authorization = new TravelExpensesAuthorizations()
                };
            }
            catch { }


            ViewBag.Action = "Administration";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.TravelAllowance);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", TExpensesVM);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Administration(TravelExpensesVM vm)
        {
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("GV_AutorizaAdmon"))//admin Administracion
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                if (vm.Administration_Authorization.Authorize == null)
                    ModelState.AddModelError("Administration_Authorization.Authorize", Resource.Required);
                if (vm.Administration_Authorization.Authorize == TravelExpensesStatus.Administration_Reject && string.IsNullOrEmpty(vm.Administration_Authorization.Observation))
                    ModelState.AddModelError("Administration_Authorization.Observation", Resource.Required);

                if (ModelState.IsValid)
                {
                    var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == vm.Id &&
                                                                 a.CompanyId_FK == CurrentCompanyId &&
                                                                 a.Status == TravelExpensesStatus.AdminTechnicians_Authorized
                                                                 );

                    if (TravelExpensesData == null)
                    {
                        ModelState.AddModelError("", Resource.NoDataFound);
                        goto _return;
                    }


                    TravelExpensesData.Status = vm.Administration_Authorization.Authorize.Value;
                    TravelExpensesData.Administration_LastObservations = vm.Administration_Authorization.Observation;
                    TravelExpensesData.Modified_Date = DateTime.Now;
                    TravelExpensesData.Modified_User = CurrentUserId;

                    _TravelExpensesRepository.Edit(TravelExpensesData);

                    #region Log
                    DateTime StartDate = TravelExpensesData.TravelExpensesLog.Where(a => a.ExitStatus == TravelExpensesStatus.AdminTechnicians_Authorized)
                                                                             .ToList()
                                                                             .OrderByDescending(a => a.Created_Date)
                                                                             .FirstOrDefault()
                                                                             .Created_Date;

                    decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                    TravelExpensesLog NewLog = new TravelExpensesLog();
                    NewLog.AddLog(new TravelExpensesLogVM
                    {
                        TravelExpensesId = TravelExpensesData.Id,
                        EntryStatus = TravelExpensesStatus.AdminTechnicians_Authorized,
                        ExitStatus = TravelExpensesData.Status,
                        Comments = vm.Administration_Authorization.Observation,
                        AverageTime = (decimal)AverageTime,
                    }, CurrentUserId);
                    _TravelExpensesLogRepository.Add(NewLog);

                    #endregion


                    _unitOfWork.Commit();
                    _NotificationServices.AuthorizeTravelExpenses(TravelExpensesData.Id);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }

        _return:
            ViewBag.Action = "Administration";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.TravelAllowance);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);

        }

        public ActionResult Reservations(int Id)
        {

            TravelExpensesVM TExpensesVM = new TravelExpensesVM();
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("GV_Reservas"))//admin Reservaciones
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == Id &&
                                                                  a.CompanyId_FK == CurrentCompanyId &&
                                                                  a.Status == TravelExpensesStatus.Administration_Authorized
                                                                  );

                if (TravelExpensesData == null)
                    return RedirectToAction("Index");


                TExpensesVM = new TravelExpensesVM(TravelExpensesData);

                List<TravelExpensesReservationFilesVM> lst_files = new List<TravelExpensesReservationFilesVM>();

                if (TExpensesVM.Lodging && TExpensesVM.PerDiemLodging == true)
                    lst_files.Add(new TravelExpensesReservationFilesVM(TypeReservationFiles.Hotel, false));

                if (TExpensesVM.Flights)
                    lst_files.Add(new TravelExpensesReservationFilesVM(TypeReservationFiles.AirplaneFlight, false));

                if (TExpensesVM.Transport)
                {
                    if(TExpensesVM.TransportRequireReservations==true)
                        lst_files.Add(new TravelExpensesReservationFilesVM(TypeReservationFiles.Transport, false));
                }    



                TExpensesVM.Lst_TravelExpensesReservationFilesVM = lst_files;
            }
            catch { }


            ViewBag.Action = "Reservations";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.TravelAllowance);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", TExpensesVM);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Reservations(TravelExpensesVM vm)
        {
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("GV_Reservas"))//admin Reservaciones
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                if (ModelState.IsValid)
                {
                    var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == vm.Id &&
                                                                 a.CompanyId_FK == CurrentCompanyId &&
                                                                 a.Status == TravelExpensesStatus.Administration_Authorized
                                                                 );

                    if (TravelExpensesData == null)
                    {
                        ModelState.AddModelError("", Resource.NoDataFound);
                        goto _return;
                    }

                    TravelExpensesData.Status = TravelExpensesStatus.Reservations_Authorized;
                    TravelExpensesData.Reservations_Observations = vm.Reservations_Observations;
                    TravelExpensesData.Modified_Date = DateTime.Now;
                    TravelExpensesData.Modified_User = CurrentUserId;

                    if (vm.Lst_TravelExpensesReservationFilesVM != null)
                    {
                        ICollection<TravelExpensesReservationFiles> files = new List<TravelExpensesReservationFiles>();


                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Finance", "TravelExpenses", TravelExpensesData.Folio.ToString(), "Reservations");
                        if (!Directory.Exists(pathString))
                            Directory.CreateDirectory(pathString);

                        foreach (var ItemFile in vm.Lst_TravelExpensesReservationFilesVM.Where(a => a.File != null))
                        {
                            string FileName = Path.GetFileName(ItemFile.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            ItemFile.File.SaveAs(physicalPath);


                            files.Add(new TravelExpensesReservationFiles()
                            {
                                FileName = FileName,
                                TypeFile = ItemFile.TypeFile.Value,
                                Comments = ItemFile.Comments,
                                TravelExpensesId_FK = TravelExpensesData.Id,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId
                            });
                        }
                        TravelExpensesData.TravelExpensesReservationFiles = files;
                    }


                    _TravelExpensesRepository.Edit(TravelExpensesData);
                    #region Log
                    DateTime StartDate = TravelExpensesData.TravelExpensesLog.Where(a => a.ExitStatus == TravelExpensesStatus.Administration_Authorized)
                                                                             .ToList()
                                                                             .OrderByDescending(a => a.Created_Date)
                                                                             .FirstOrDefault()
                                                                             .Created_Date;

                    decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                    TravelExpensesLog NewLog = new TravelExpensesLog();
                    NewLog.AddLog(new TravelExpensesLogVM
                    {
                        TravelExpensesId = TravelExpensesData.Id,
                        EntryStatus = TravelExpensesStatus.Administration_Authorized,
                        ExitStatus = TravelExpensesData.Status,
                        Comments = vm.AdminTechnicals_Authorization.Observation,
                        AverageTime = (decimal)AverageTime,
                    }, CurrentUserId);
                    _TravelExpensesLogRepository.Add(NewLog);

                    #endregion



                    _unitOfWork.Commit();
                    _NotificationServices.AuthorizeTravelExpenses(TravelExpensesData.Id);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }

        _return:
            ViewBag.Action = "Reservations";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.TravelAllowance);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        public ActionResult DonwloadRservationFiles(int Id)
        {
            try
            {
                var TravelExpensesData = _TravelExpensesReservationFilesRepository.FindBy(a => a.Id == Id && a.TravelExpenses.CompanyId_FK == CurrentCompanyId)
                                                                                  .Include(a=>a.TravelExpenses)
                                                                                  .FirstOrDefault();
                if (TravelExpensesData == null)
                    return Content(Resource.NoDataFound);



                string pathString = Path.Combine(CurrentPathFiles,
                                                 CurrentCompanyId.ToString(),
                                                 "Finance",
                                                 "TravelExpenses",
                                                 TravelExpensesData.TravelExpenses.Folio.ToString(),
                                                 "Reservations",
                                                 TravelExpensesData.FileName
                                                 );

                if (!System.IO.File.Exists(pathString))
                    return Content(Resource.NoDataFound);

                byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);

                

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, TravelExpensesData.FileName);
            }
            catch(Exception e)
            {
                return Content(Resource.AnUnexpectedError+"error"+e.Message);
            }
        }
        public ActionResult TravelAllowance(int Id)
        {
            TravelExpensesVM TExpensesVM = new TravelExpensesVM();
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("GV_Viaticos"))//admin viaticos
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == Id &&
                                                                  a.CompanyId_FK == CurrentCompanyId &&
                                                                  (a.Status == TravelExpensesStatus.Administration_Authorized || a.Status == TravelExpensesStatus.Reservations_Authorized)
                                                                  );

                if (TravelExpensesData == null)
                    return RedirectToAction("Index");


                TExpensesVM = new TravelExpensesVM(TravelExpensesData);

            }
            catch { }


            ViewBag.Action = "TravelAllowance";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.TravelAllowance);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", TExpensesVM);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult TravelAllowance(TravelExpensesVM vm)
        {
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("GV_Viaticos"))//admin viaticos
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                if (ModelState.IsValid)
                {


                    var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == vm.Id &&
                                                                 a.CompanyId_FK == CurrentCompanyId &&
                                                                (a.Status == TravelExpensesStatus.Administration_Authorized || a.Status == TravelExpensesStatus.Reservations_Authorized)
                                                                 );

                    if (TravelExpensesData == null)
                    {
                        ModelState.AddModelError("", Resource.NoDataFound);
                        goto _return;
                    }




                    TravelExpensesData.Status = TravelExpensesStatus.TravelAllowance_Authorized;
                    TravelExpensesData.TravelAllowance_Observations = vm.TravelAllowance_LastObservations;
                    TravelExpensesData.Modified_Date = DateTime.Now;
                    TravelExpensesData.Modified_User = CurrentUserId;

                    if (vm.TravelAllowance_File != null)
                    {

                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Finance", "TravelExpenses", TravelExpensesData.Folio.ToString(), "TravelAllowance");
                        if (!Directory.Exists(pathString))
                            Directory.CreateDirectory(pathString);


                        string FileName = Path.GetFileName(vm.TravelAllowance_File.FileName);
                        var physicalPath = Path.Combine(pathString, FileName);
                        vm.TravelAllowance_File.SaveAs(physicalPath);
                        TravelExpensesData.TravelAllowance_File = FileName;
                    }


                    _TravelExpensesRepository.Edit(TravelExpensesData);
                    #region Log
                    var LogData = TravelExpensesData.TravelExpensesLog.Where(a => (a.ExitStatus == TravelExpensesStatus.Administration_Authorized || a.ExitStatus == TravelExpensesStatus.Reservations_Authorized))
                                                                              .ToList()
                                                                              .OrderByDescending(a => a.Created_Date)
                                                                              .FirstOrDefault();
                    DateTime StartDate = LogData.Created_Date;

                    decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                    TravelExpensesLog NewLog = new TravelExpensesLog();
                    NewLog.AddLog(new TravelExpensesLogVM
                    {
                        TravelExpensesId = TravelExpensesData.Id,
                        EntryStatus = LogData.ExitStatus,
                        ExitStatus = TravelExpensesData.Status,
                        Comments = vm.TravelAllowance_LastObservations,
                       AverageTime = (decimal)AverageTime,
                   
                    }, CurrentUserId);
                    _TravelExpensesLogRepository.Add(NewLog);

                    #endregion

                    _unitOfWork.Commit();
                    _NotificationServices.AuthorizeTravelExpenses(TravelExpensesData.Id);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }

        _return:
            ViewBag.Action = "Reservations";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.TravelAllowance);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        public ActionResult DonwloadTravelAllowanceFile(int Id)
        {
            try
            {
                var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId);
                if (TravelExpensesData == null)
                    return Content(Resource.NoDataFound);


      
                string pathString = Path.Combine(CurrentPathFiles,
                                                 CurrentCompanyId.ToString(),
                                                 "Finance",
                                                 "TravelExpenses",
                                                 TravelExpensesData.Folio.ToString(),
                                                 "TravelAllowance",
                                                 TravelExpensesData.TravelAllowance_File
                                                 );

                if (!System.IO.File.Exists(pathString))
                    return Content(Resource.NoDataFound);

                byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, TravelExpensesData.TravelAllowance_File);
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }


        public ActionResult AddExpenseAccount(int Id)
        {
            TravelExpensesVM TExpensesVM = new TravelExpensesVM();
            try
            {
                int? UserId = null;
                if (!User.IsInRole("Admin"))
                    UserId = CurrentUserId;

                var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == Id &&
                                                                  a.CompanyId_FK == CurrentCompanyId &&
                                                                  (a.Status == TravelExpensesStatus.TravelAllowance_Authorized ||
                                                                  a.Status == TravelExpensesStatus.WorkingTravelExpenses   ||
                                                                  a.Status==TravelExpensesStatus.TravelExpensesReject)&&
                                                                  (UserId == null || a.Created_User == UserId)
                                                                  );

                if (TravelExpensesData == null)
                    return RedirectToAction("Index");


                TExpensesVM = new TravelExpensesVM(TravelExpensesData);




            }
            catch { }


            ViewBag.Action = "AddExpenseAccount";
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.ExpenseAccount);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", TExpensesVM);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult AddExpenseAccount(TravelExpensesVM vm)
        {
            try
            {
             

                if (ModelState.IsValid)
                {

                    int? UserId = null;
                    if (!User.IsInRole("Admin"))
                        UserId = CurrentUserId;
                    var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == vm.Id &&
                                                                 a.CompanyId_FK == CurrentCompanyId &&
                                                                (a.Status == TravelExpensesStatus.TravelAllowance_Authorized ||
                                                                  a.Status == TravelExpensesStatus.WorkingTravelExpenses ||
                                                                  a.Status == TravelExpensesStatus.TravelExpensesReject) &&
                                                                (UserId == null || a.Created_User == UserId)
                                                                 );

                    if (TravelExpensesData == null)
                    {
                        ModelState.AddModelError("", Resource.NoDataFound);
                        goto _return;
                    }
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Finance", "TravelExpenses", TravelExpensesData.Folio.ToString(), "ExpenseAccount");
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);


                    if (TravelExpensesData.TravelExpensesExpenseAccount == null)
                        TravelExpensesData.TravelExpensesExpenseAccount = new TravelExpensesExpenseAccount();


                    TravelExpensesData.TravelExpensesExpenseAccount.TravelExpensesId_FK = TravelExpensesData.Id;
                    TravelExpensesData.TravelExpensesExpenseAccount.Comments = vm.TravelExpense_ExpenseAccountVM.Comments;
                    TravelExpensesData.TravelExpensesExpenseAccount.Created_Date = DateTime.Now;
                    TravelExpensesData.TravelExpensesExpenseAccount.Created_User = CurrentUserId;


                    if (vm.TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM != null)
                    {
                        var Lst_EAItem = TravelExpensesData.TravelExpensesExpenseAccount.TravelExpensesExpenseAccountItem.ToList();
                        if (Lst_EAItem != null && Lst_EAItem.Count>0)
                        {

                            //deleted items
                            foreach (var item in Lst_EAItem)
                            {
                                if (!vm.TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM.Any(a => a.Id == item.Id))
                                {
                                    var physicalPath = Path.Combine(pathString, item.FileName);
                                    if (System.IO.File.Exists(physicalPath))
                                    {
                                        try
                                        {
                                            System.IO.File.Delete(physicalPath);
                                        }
                                        catch (Exception)
                                        {
                                        }
                                    }
                                    _TravelExpensesExpenseAccountItemRepository.Delete(item);
                                }
                            }
                        }

                        //vm.TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM.Where(a=>a.Id!=null)

                        var lst_items = new List<TravelExpensesExpenseAccountItem>();
                        foreach (var item in vm.TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM)
                        {

                            string FileName = "";
                            if (item.File != null)
                            {
                                FileName = Path.GetFileName(item.File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                item.File.SaveAs(physicalPath);
                            }


                            if (item.Id == null) //Add
                            {
                                var NewItem=new TravelExpensesExpenseAccountItem()
                                {
                                    TravelExpensesExpenseAccountId_FK=TravelExpensesData.Id,
                                    FileName = FileName,
                                    TypeFile = item.TypeFile,
                                    Amount = item.Amount ?? 0,
                                    Comments = item.Comments,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId
                                };
                                _TravelExpensesExpenseAccountItemRepository.Add(NewItem);
                            }
                            else//edit
                            {
                                var EX_data = _TravelExpensesExpenseAccountItemRepository.GetSingle(a => a.Id == item.Id);

                                if (EX_data != null)
                                {
                                    EX_data.Amount = item.Amount ?? 0;
                                    EX_data.TypeFile = item.TypeFile;
                                    EX_data.Comments = item.Comments;
                                    EX_data.Modified_Date = DateTime.Now;
                                    EX_data.Modified_User = CurrentUserId;

                                    if (item.File != null)
                                        EX_data.FileName = FileName;

                                    _TravelExpensesExpenseAccountItemRepository.Edit(EX_data);
                                }

                            }
                        }
                    }



                    TravelExpensesData.Status = vm.IsRequest ? TravelExpensesStatus.SentTravelExpenses : TravelExpensesStatus.WorkingTravelExpenses;
                    _TravelExpensesRepository.Edit(TravelExpensesData);




                    #region Log
                    var LogData = TravelExpensesData.TravelExpensesLog.Where(a => a.ExitStatus ==vm.Status)
                                                                              .ToList()
                                                                              .OrderByDescending(a => a.Created_Date)
                                                                              .FirstOrDefault();

                    DateTime StartDate = LogData.Created_Date;

                    decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                    TravelExpensesLog NewLog = new TravelExpensesLog();
                    NewLog.AddLog(new TravelExpensesLogVM
                    {
                        TravelExpensesId = TravelExpensesData.Id,
                        EntryStatus = LogData.ExitStatus,
                        ExitStatus = TravelExpensesData.Status,
                        Comments = vm.TravelExpense_ExpenseAccountVM.Comments,
                        AverageTime = AverageTime,

                    }, CurrentUserId);
                    _TravelExpensesLogRepository.Add(NewLog);

                    #endregion

                    _unitOfWork.Commit();

                    //update amount
                    var _TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == vm.Id);
                    if (_TravelExpensesData != null)
                    {
                        _TravelExpensesData.TravelExpensesExpenseAccount.AmountToVerify= _TravelExpensesData.TravelExpensesExpenseAccount?.TravelExpensesExpenseAccountItem?.Sum(a => a.Amount) ?? 0;
                        //_TravelExpensesData.TravelExpensesExpenseAccount.PendingAmountAdministration = _TravelExpensesData.TotalExpenditureProject.Value - _TravelExpensesData.TravelExpensesExpenseAccount.AmountToVerify;
                        _TravelExpensesExpenseAccountRepository.Edit(_TravelExpensesData.TravelExpensesExpenseAccount);
                        _unitOfWork.Commit();
                    }
                    


                    if (vm.IsRequest)
                        _NotificationServices.AuthorizeTravelExpenses(TravelExpensesData.Id);

                    return RedirectToAction("Index");
                }
            }
            catch(Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }

        _return:
            ViewBag.Action = "AddExpenseAccount";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.TravelAllowance);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";

            foreach (var item in vm.TravelExpense_ExpenseAccountVM.Lst_ExpenseAccountItemVM.Where(a => a.FileSaved == false).ToList())
                item.FileName = "";

            return View("Create", vm);
        }

        public ActionResult ExpenseAccountAutorization(int Id)
        {
            TravelExpensesVM TExpensesVM = new TravelExpensesVM();
            try
            {

                if (!User.IsInRole("Admin") && !User.IsInRole("GV_AutorizaAdmon"))//admin Administracion
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == Id &&
                                                                  a.CompanyId_FK == CurrentCompanyId &&
                                                                  a.Status == TravelExpensesStatus.SentTravelExpenses

                                                                  );

                if (TravelExpensesData == null)
                    return RedirectToAction("Index");


                TExpensesVM = new TravelExpensesVM(TravelExpensesData);


                //TExpensesVM.TravelExpense_ExpenseAccountVM.AdjustTotal = TExpensesVM.TravelExpense_ExpenseAccountVM.AmountToVerify;

                //if (TExpensesVM.TravelExpense_ExpenseAccountVM.AmountToVerify<0 )
                    TExpensesVM.TravelExpense_ExpenseAccountVM.PendingAmountAdministration = TExpensesVM.TravelExpense_ExpenseAccountVM.AmountToVerify * -1;

                

            }
            catch { }


            ViewBag.Action = "ExpenseAccountAutorization";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.ExpenseAccount);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", TExpensesVM);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ExpenseAccountAutorization(TravelExpensesVM vm)
        {
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("GV_AutorizaAdmon"))//admin Administracion
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                if (vm.ExpenseAccount_Authorization.Authorize == TravelExpensesStatus.TravelExpensesReject && string.IsNullOrEmpty(vm.ExpenseAccount_Authorization.Observation))
                     ModelState.AddModelError("ExpenseAccount_Authorization.Observation", Resource.Required);

                    if (ModelState.IsValid)
                {


                    var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == vm.Id &&
                                                                 a.CompanyId_FK == CurrentCompanyId &&
                                                                 a.Status == TravelExpensesStatus.SentTravelExpenses
                                                                 );

                    if (TravelExpensesData == null)
                    {
                        ModelState.AddModelError("", Resource.NoDataFound);
                        goto _return;
                    }




                    TravelExpensesData.Status = vm.ExpenseAccount_Authorization.Authorize.Value;
                    TravelExpensesData.ExpenseAccount_LastObservations = vm.ExpenseAccount_Authorization.Observation;
                    TravelExpensesData.Modified_Date = DateTime.Now;
                    TravelExpensesData.Modified_User = CurrentUserId;
                    TravelExpensesData.TravelExpensesExpenseAccount.PendingAmountAdministration = vm.TravelExpense_ExpenseAccountVM.PendingAmountAdministration ?? 0;


                 
                        TravelExpensesData.TravelExpensesExpenseAccount.PendingAmountAdministration = vm.TravelExpense_ExpenseAccountVM.AmountToVerify??0;

                        

                    


                        _TravelExpensesRepository.Edit(TravelExpensesData);
                    #region Log
                    var LogData = TravelExpensesData.TravelExpensesLog.Where(a => a.ExitStatus == TravelExpensesStatus.SentTravelExpenses)
                                                                              .ToList()
                                                                              .OrderByDescending(a => a.Created_Date)
                                                                              .FirstOrDefault();
                    DateTime StartDate = LogData.Created_Date;

                    decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                    TravelExpensesLog NewLog = new TravelExpensesLog();
                    NewLog.AddLog(new TravelExpensesLogVM
                    {
                        TravelExpensesId = TravelExpensesData.Id,
                        EntryStatus = LogData.ExitStatus,
                        ExitStatus = TravelExpensesData.Status,
                        Comments = vm.ExpenseAccount_Authorization.Observation,
                        AverageTime = (decimal)AverageTime,

                    }, CurrentUserId);
                    _TravelExpensesLogRepository.Add(NewLog);

                    #endregion
                    _unitOfWork.Commit();
                    _NotificationServices.AuthorizeTravelExpenses(TravelExpensesData.Id);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }

        _return:
            ViewBag.Action = "ExpenseAccountAutorization";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.ExpenseAccount);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);

        }

        public ActionResult AdjustTravelExpense(int Id)
        {
            TravelExpensesVM TExpensesVM = new TravelExpensesVM();
            try
            {

                if (!User.IsInRole("Admin") && !User.IsInRole("GV_Adjust"))//admin Administracion
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == Id &&
                                                                  a.CompanyId_FK == CurrentCompanyId &&
                                                                  a.Status == TravelExpensesStatus.TravelExpensesAuthorized &&
                                                                  a.TravelExpensesExpenseAccount.AmountToVerify!=0
                                                                  );

                if (TravelExpensesData == null)
                    return RedirectToAction("Index");


                TExpensesVM = new TravelExpensesVM(TravelExpensesData);


                //TExpensesVM.TravelExpense_ExpenseAccountVM.AdjustTotal = TExpensesVM.TravelExpense_ExpenseAccountVM.AmountToVerify != 0;

                //if (TExpensesVM.TravelExpense_ExpenseAccountVM.AmountToVerify<0 )
                TExpensesVM.TravelExpense_ExpenseAccountVM.PendingAmountAdministration = TExpensesVM.TravelExpense_ExpenseAccountVM.AmountToVerify * -1;



            }
            catch { }


            ViewBag.Action = "AdjustTravelExpense";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.ExpenseAccount);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", TExpensesVM);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult AdjustTravelExpense(TravelExpensesVM vm)
        {
            TravelExpensesVM TExpensesVM = new TravelExpensesVM();
            try
            {


                if (!User.IsInRole("Admin") && !User.IsInRole("GV_Adjust"))//admin Administracion
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });


                if (ModelState.IsValid)
                {


                    var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == vm.Id &&
                                                                 a.CompanyId_FK == CurrentCompanyId &&
                                                                 a.Status == TravelExpensesStatus.TravelExpensesAuthorized &&
                                                                 a.TravelExpensesExpenseAccount.PendingAmountAdministration != 0
                                                                 );

                    if (TravelExpensesData == null)
                    {
                        ModelState.AddModelError("", Resource.NoDataFound);
                        goto _return;
                    }







                    TravelExpensesData.TravelExpensesExpenseAccount.UserAdjustedId_FK = CurrentUserId;
                    TravelExpensesData.TravelExpensesExpenseAccount.DateAdjusted = DateTime.Now;
                    TravelExpensesData.TravelExpensesExpenseAccount.AdjustTotal = vm.TravelExpense_ExpenseAccountVM.AdjustTotal ?? 0;
                    decimal PendingAMount = (TravelExpensesData.TotalExpenditureProject - TravelExpensesData.TravelExpensesExpenseAccount.AmountToVerify) ?? 0;
                    PendingAMount *= -1;
                    PendingAMount -= TravelExpensesData.TravelExpensesExpenseAccount.AdjustTotal.Value;

                    TravelExpensesData.TravelExpensesExpenseAccount.PendingAmountAdministration = PendingAMount;


                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Finance", "TravelExpenses", TravelExpensesData.Folio.ToString(), "ExpenseAccount");
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);

                    if (vm.TravelExpense_ExpenseAccountVM.FileVoucher != null)
                    {
                        string FileName = Path.GetFileName(vm.TravelExpense_ExpenseAccountVM.FileVoucher.FileName);
                        var physicalPath = Path.Combine(pathString, FileName);
                        vm.TravelExpense_ExpenseAccountVM.FileVoucher.SaveAs(physicalPath);
                        TravelExpensesData.TravelExpensesExpenseAccount.FileNameVoucher = FileName;
                    }





                    _TravelExpensesRepository.Edit(TravelExpensesData);
                    #region Log
                    var LogData = TravelExpensesData.TravelExpensesLog.Where(a => a.ExitStatus == TravelExpensesStatus.SentTravelExpenses)
                                                                              .ToList()
                                                                              .OrderByDescending(a => a.Created_Date)
                                                                              .FirstOrDefault();
                    DateTime StartDate = LogData.Created_Date;

                    decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                    TravelExpensesLog NewLog = new TravelExpensesLog();
                    NewLog.AddLog(new TravelExpensesLogVM
                    {
                        TravelExpensesId = TravelExpensesData.Id,
                        EntryStatus = TravelExpensesData.Status,
                        ExitStatus = TravelExpensesData.Status,
                        Comments = Resource.Adjustment,//vm.ExpenseAccount_Authorization.Observation,
                        AverageTime = AverageTime,

                    }, CurrentUserId);
                    _TravelExpensesLogRepository.Add(NewLog);

                    #endregion
                    _unitOfWork.Commit();
                    _NotificationServices.AuthorizeTravelExpenses(TravelExpensesData.Id);
                    return RedirectToAction("Index");
                }


            }
            catch { }

        _return:
            ViewBag.Action = "AdjustTravelExpense";
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorization, Resource.ExpenseAccount);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Finance/TravelExpenses";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", TExpensesVM);
        }
        public ActionResult DonwloadExpenseAccountFiles(int Id)
        {
            try
            {
                var TravelExpensesData = _TravelExpensesExpenseAccountItemRepository.GetSingle(a => a.Id == Id && a.TravelExpensesExpenseAccount.TravelExpenses.CompanyId_FK == CurrentCompanyId);
                if (TravelExpensesData == null)
                    return Content(Resource.NoDataFound);

                

                string pathString = Path.Combine(CurrentPathFiles,
                                                 CurrentCompanyId.ToString(),
                                                 "Finance",
                                                 "TravelExpenses",
                                                 TravelExpensesData.TravelExpensesExpenseAccount.TravelExpenses.Folio.ToString(),
                                                 "ExpenseAccount",
                                                 TravelExpensesData.FileName
                                                 );

                if (!System.IO.File.Exists(pathString))
                    return Content(Resource.NoDataFound);

                byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, TravelExpensesData.FileName);
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }
        public ActionResult DownloadExpenseAccountAdminFiles(int Id)
        {
            try
            {

                var TravelExpensesData = _TravelExpensesRepository.GetSingle(a => a.Id == Id &&
                                                                 a.CompanyId_FK == CurrentCompanyId
                                                                 );

                if (TravelExpensesData == null)
                    return Content(Resource.NoDataFound);



                string pathString = Path.Combine(CurrentPathFiles,
                    CurrentCompanyId.ToString(),
                    "Finance", 
                    "TravelExpenses", 
                    TravelExpensesData.Folio.ToString(), 
                    "ExpenseAccount",
                    TravelExpensesData.TravelExpensesExpenseAccount.FileNameVoucher
                    );

                if (!System.IO.File.Exists(pathString))
                    return Content(Resource.NoDataFound);

                byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, TravelExpensesData.TravelExpensesExpenseAccount.FileNameVoucher);
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }
        #endregion


        #region Ajax

        public ActionResult GetCities(int StateId)
        {

            return Json(_ComboBoxExtensions.GetCity(StateId, true));
        }
        public ActionResult GetTickets()
        {
            int? UserId = null;
            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;

            return Json(_ComboBoxExtensions.GetTicketByTechnical(null, null, UserId));
        }
        
        #endregion


        #region Private
        private void GetViewBags()
        {
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.TypeDiem = TypeDiem;
            ViewBag.PerDiemLodging = PerDiemLodging;
            ViewBag.State = _ComboBoxExtensions.GetState(1, true);
            ViewBag.TypeOfTransport = _ComboBoxExtensions.GetTypeOfTransport(CurrentCompanyId, true);
            ViewBag.ContractExceptionService = _ComboBoxExtensions.GetContractExceptionService(CurrentCompanyId, true);
            ViewBag.TypeFile = TypeFile;
            ViewBag.TypeFilesExpenseAccount = TypeFileExpenseAccount;
            //ViewBag.TicketIds = _ComboBoxExtensions.GetTicketByTechnical(null, null, CurrentUserId);
            ViewBag.tickets = new List<SelectListItem>();

        }
        private IEnumerable<SelectListItem> TypeDiem
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Engineering, Value = "1", Selected = true };
                yield return new SelectListItem { Text = Resource.Breathalyzers, Value = "2" };
                yield return new SelectListItem { Text = Resource.Quality, Value = "3" };

            }
        }
        private IEnumerable<SelectListItem> PerDiemLodging
        {
            get
            {
                yield return new SelectListItem { Text = Resource.ToDeposit, Value = "1", Selected = true };
                yield return new SelectListItem { Text = Resource.Reserve, Value = "2", Selected = true };
            }
        }

        private IEnumerable<SelectListItem> TypeFile
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Hotel, Value = "Hotel" };
                yield return new SelectListItem { Text = Resource.AirplaneFlight, Value = "AirplaneFlight" };
                yield return new SelectListItem { Text = Resource.Transport, Value = "Transport" };

            }
        }

        private IEnumerable<SelectListItem> TypeFileExpenseAccount
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Hotel, Value = "Hotel" };
                yield return new SelectListItem { Text = Resource.AirplaneFlight, Value = "AirplaneFlight" };
                yield return new SelectListItem { Text = Resource.Transport, Value = "Transport" };
                yield return new SelectListItem { Text = Resource.Toll, Value = "Toll" };
                yield return new SelectListItem { Text = Resource.Foods, Value = "Food" };
                yield return new SelectListItem { Text = Resource.Taxis, Value = "Taxi" };
                yield return new SelectListItem { Text = Resource.CashExpenses, Value = "CashExpenses" };
                yield return new SelectListItem { Text = Resource.Extra, Value = "Extra" };

            }
        }

        private IEnumerable<SelectListItem> StatusTravelExpense
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "Created" };
                yield return new SelectListItem { Text = Resource.Requested, Value = "Requested" };
                yield return new SelectListItem { Text = string.Format("{0}-Admin {1}", Resource.Authorized, Resource.Technicians), Value = "AdminTechnicians_Authorized" };
                yield return new SelectListItem { Text = string.Format("{0}-Admin {1}", Resource.AuthorizationDenied, Resource.Technicians), Value = "AdminTechnicians_Reject" };
                yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.Authorized, Resource.Administration), Value = "Administration_Authorized" };
                yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.AuthorizationDenied, Resource.Administration), Value = "Administration_Reject" };
                yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.Authorized, Resource.Reservations), Value = "Reservations_Authorized" };
                yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.Authorized, Resource.TravelAllowance), Value = "TravelAllowance_Authorized" };
                yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.Working, Resource.ExpenseAccount), Value = "WorkingTravelExpenses" };
                yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.ExpenseAccount, Resource.Sent), Value = "SentTravelExpenses" };
                yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.ExpenseAccount, Resource.Rejected), Value = "TravelExpensesReject" };
                yield return new SelectListItem { Text = string.Format("{0}", Resource.Finished), Value = "TravelExpensesAuthorized" };
                

            }
           
        }

        private decimal GetAverageTimeByTravelExp(DateTime StartDate, DateTime DateEnd)
        {

            double AverageTime = 0;
            int TotalWeekendDays = Utilities.GetTotalWeekendDays(StartDate, DateEnd);
            TimeSpan difFechas = DateEnd - StartDate;
            double _TotalDays = difFechas.TotalDays;

            if (_TotalDays > 1)
            {
                var TotalDays = _TotalDays - TotalWeekendDays;
                AverageTime = TotalDays * 8;//8=horario laboral
            }
            else
            {
                decimal Hours = difFechas.Hours;
                decimal Minutos = difFechas.Minutes;

                return Hours >= 1 ? Hours + (Minutos / 60) : Minutos / 60; ;
            }
            return (decimal)AverageTime;
        }


        private void ChangeStatusTickets(List<int> Ids)
        {


            var ticketsToUpdate = _FoliosRepository.FindBy(x=>Ids.Contains(x.Id));

            // Actualizar el estado de los elementos obtenidos
            foreach (var ticket in ticketsToUpdate)
            {
                ticket.SubEstatusId_Fk = 15;

                DateTime StartDate = ticket.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                Folios_Log newLog = new Folios_Log();
                newLog.AddLog(new Folios_LogVM()
                {
                    FolioId = ticket.Id,
                    SubStatusId = ticket.SubEstatusId_Fk.Value,
                    Comment = "SE SOLICITÓ VIATICO",
                    AverageTime = AverageTime,
                }, CurrentUserId);
                _Folios_LogRepository.Add(newLog);
            }
        }


        #endregion
    }
}