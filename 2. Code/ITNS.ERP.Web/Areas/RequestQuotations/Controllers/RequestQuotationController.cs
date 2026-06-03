using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.RequestQuotations;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.RequestQuotations.Controllers
{
    public class RequestQuotationController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<RequestQuotation> _RequestQuotationRepository;
        private readonly IEntityBaseRepository<RequestQuotationStatus> _RequestQuotationStatusRepository;
        private readonly IEntityBaseRepository<RequestQuotationMaterialData> _RequestQuotationMaterialDataRepository;
        private readonly IEntityBaseRepository<RequestQuotationMaterialDataMaterial> _RequestQuotationMaterialDataMaterialRepository;
        private readonly IEntityBaseRepository<RequestQuotationPurchases> _RequestQuotationPurchasesRepository;
        private readonly IEntityBaseRepository<RequestQuotationPurchasesItems> _RequestQuotationPurchasesItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<Machine> _MachineRepository;
        private readonly IEntityBaseRepository<Process> _ProcessRepository;
        private readonly IEntityBaseRepository<RequestQuotationEngineer> _RequestQuotationEngineerRepository;
        private readonly IEntityBaseRepository<RequestQuotationProcess> _RequestQuotationProcessRepository;
        private readonly IEntityBaseRepository<RequestQuotationProcessItem> _RequestQuotationProcessItemRepository;
        private readonly IEntityBaseRepository<RequestQuotationProduction> _RequestQuotationProductionRepository;
        private readonly IEntityBaseRepository<RequestQuotationPlanning> _RequestQuotationPlanningRepository;
        private readonly IEntityBaseRepository<RequestQuotationQuoter> _RequestQuotationQuoterRepository;
        private readonly IEntityBaseRepository<RequestQuotationParametersSalesExpensesAndAdmon> _RequestQuotationParametersSalesExpensesAndAdmonRepository;
        private readonly IEntityBaseRepository<RequestQuotationFiles> _RequestQuotationFilesRepository;
        private readonly IEntityBaseRepository<RequestQuotationLog> _RequestQuotationLogRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly INotificationServices _NotificationServices;
        protected readonly IComboBox _IComboBox;
        private readonly ICollection<int> _DepartmentDeleteFiles;
        #endregion

        #region Constructor 
        public RequestQuotationController(
            IEntityBaseRepository<RequestQuotation> RequestQuotationRepository
            , IEntityBaseRepository<RequestQuotationStatus> RequestQuotationStatusRepository
            , IEntityBaseRepository<RequestQuotationMaterialData> RequestQuotationMaterialDataRepository
            , IEntityBaseRepository<RequestQuotationMaterialDataMaterial> RequestQuotationMaterialDataMaterialRepository
            , IEntityBaseRepository<RequestQuotationPurchases> RequestQuotationPurchasesRepository
            , IEntityBaseRepository<RequestQuotationPurchasesItems> RequestQuotationPurchasesItemRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<RequestQuotationEngineer> RequestQuotationEngineerRepository
            , IEntityBaseRepository<RequestQuotationProcess> RequestQuotationProcessRepository
            , IEntityBaseRepository<RequestQuotationProcessItem> RequestQuotationProcessItemRepository
            , IEntityBaseRepository<Machine> MachineRepository
            , IEntityBaseRepository<Process> ProcessRepository
            , IEntityBaseRepository<RequestQuotationProduction> RequestQuotationProductionRepository
            , IEntityBaseRepository<RequestQuotationPlanning> RequestQuotationPlanningRepository
            , IEntityBaseRepository<RequestQuotationQuoter> RequestQuotationQuoterRepository
            , IEntityBaseRepository<RequestQuotationParametersSalesExpensesAndAdmon> RequestQuotationParametersSalesExpensesAndAdmonRepository
            , IEntityBaseRepository<RequestQuotationFiles> RequestQuotationFilesRepository
            , IEntityBaseRepository<RequestQuotationLog> RequestQuotationLogRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , INotificationServices NotificationServices
            , IComboBox IComboBox
            , ICollection<int> DepartmentDeleteFiles
            , IUnitOfWork unitOfWork
             , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            )
            : base(unitOfWork)
        {
            _RequestQuotationRepository = RequestQuotationRepository;
            _RequestQuotationStatusRepository = RequestQuotationStatusRepository;
            _RequestQuotationMaterialDataRepository = RequestQuotationMaterialDataRepository;
            _RequestQuotationMaterialDataMaterialRepository = RequestQuotationMaterialDataMaterialRepository;
            _RequestQuotationPurchasesRepository = RequestQuotationPurchasesRepository;
            _RequestQuotationPurchasesItemRepository = RequestQuotationPurchasesItemRepository;
            _ParameterRepository = ParameterRepository;
            _ArticleRepository = ArticleRepository;
            _ProviderRepository = ProviderRepository;
            _RequestQuotationEngineerRepository = RequestQuotationEngineerRepository;
            _RequestQuotationProcessRepository = RequestQuotationProcessRepository;
            _RequestQuotationProcessItemRepository = RequestQuotationProcessItemRepository;
            _MachineRepository = MachineRepository;
            _ProcessRepository = ProcessRepository;
            _RequestQuotationProductionRepository = RequestQuotationProductionRepository;
            _RequestQuotationPlanningRepository = RequestQuotationPlanningRepository;
            _RequestQuotationQuoterRepository = RequestQuotationQuoterRepository;
            _RequestQuotationParametersSalesExpensesAndAdmonRepository = RequestQuotationParametersSalesExpensesAndAdmonRepository;
            _RequestQuotationFilesRepository = RequestQuotationFilesRepository;
            _RequestQuotationLogRepository = RequestQuotationLogRepository;
            _NotificationServices = NotificationServices;
            _CurrencyRepository = CurrencyRepository;
            _IComboBox = IComboBox;
            _DepartmentDeleteFiles = DepartmentDeleteFiles;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
        }
        #endregion

        #region Actions

        #region Index, Create

        public ActionResult Index()
        {
            ICollection<OpeningQuoteRequestVM> Result = new List<OpeningQuoteRequestVM>();
            bool UserSales = false;
            bool EditCustomer = false;

            if (User.IsInRole("SC_Ventas") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserSales = true;
            if (User.IsInRole("SC_EditarCliente") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                EditCustomer = true;

            try
            {
                foreach (var item in _RequestQuotationRepository.GetRequestQuotations(DateTime.Now.AddMonths(-6), DateTime.Now, CurrentCompanyId, null))
                {
                    OpeningQuoteRequestVM _Item = new OpeningQuoteRequestVM(item);

                    if (item.Sys_RequestQuotationStatusId_FK == 14)
                        _Item.Status = Resource.SalesAuthorizing;
                    else if (item.Sys_RequestQuotationStatusId_FK < 14)
                        _Item.Status = _RequestQuotationStatusRepository.GetSingle(a => a.Id == (item.Sys_RequestQuotationStatusId_FK + 1)).Name;

                    Result.Add(_Item);
                }
            }
            catch { }

            ViewBag.UserSales = UserSales;
            ViewBag.AuthorizationStatus = cmbAuthorizationStatus;
            ViewBag.FiltersDepartments = CmbFiltersDepartments;
            ViewBag.EditCustomer = EditCustomer;
            if (User.IsInRole("SC_Autorización") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                ViewBag.Ventas = true;
            else
                ViewBag.Ventas = false;

            if (User.IsInRole("SC_Autorización") || User.IsInRole("SC_Admin") || User.IsInRole("Admin") || User.IsInRole("SC_Cancelación"))
                ViewBag.CancelRequestQuote = true;
            else
                ViewBag.CancelRequestQuote = false;

            if (User.IsInRole("SC_Autorización") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                ViewBag.Quoter = true;
            else
                ViewBag.Quoter = false;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Department)
        {
            ICollection<OpeningQuoteRequestVM> Result = new List<OpeningQuoteRequestVM>();
            bool UserSales = false;
            bool EditCustomer = false;
            if (User.IsInRole("SC_Ventas") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserSales = true;
            if (User.IsInRole("SC_EditarCliente") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                EditCustomer = true;

            try
            {
                foreach (var item in _RequestQuotationRepository.GetRequestQuotations(DateStart, DateEnd, CurrentCompanyId, Department))
                {
                    OpeningQuoteRequestVM _Item = new OpeningQuoteRequestVM(item);

                    if (item.Sys_RequestQuotationStatusId_FK == 14)
                        _Item.Status = Resource.SalesAuthorizing;
                    else if (item.Sys_RequestQuotationStatusId_FK < 14)
                        _Item.Status = _RequestQuotationStatusRepository.GetSingle(a => a.Id == (item.Sys_RequestQuotationStatusId_FK + 1)).Name;

                    Result.Add(_Item);
                }
            }
            catch { }

            ViewBag.UserSales = UserSales;
            ViewBag.AuthorizationStatus = cmbAuthorizationStatus;
            ViewBag.FiltersDepartments = CmbFiltersDepartments;
            ViewBag.EditCustomer = EditCustomer;
            if (User.IsInRole("SC_Autorización") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                ViewBag.Ventas = true;
            else
                ViewBag.Ventas = false;

            if (User.IsInRole("SC_Autorización") || User.IsInRole("SC_Admin") || User.IsInRole("Admin") || User.IsInRole("SC_Cancelación"))
                ViewBag.CancelRequestQuote = true;
            else
                ViewBag.CancelRequestQuote = false;

            if (User.IsInRole("SC_Autorización") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                ViewBag.Quoter = true;
            else
                ViewBag.Quoter = false;

            return View(Result);
        }

        public ActionResult Create(int? Id, bool newVersion=false)
        {
            bool UserCorrect = false;

            OpeningQuoteRequestVM vm = new OpeningQuoteRequestVM();

            if (User.IsInRole("SC_Ventas") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            if (newVersion)
            {
                var DataClone = _RequestQuotationRepository.GetSingle(x => x.Id == Id);


                 vm = new OpeningQuoteRequestVM(DataClone)
                {
                    Id = null,
                    ParentId_Fk = Id,
                    Clone = newVersion

                };

            }
            else
            {
                 vm = new OpeningQuoteRequestVM
                {
                    Seller = CurrentUserFullName
              ,
                    DateApplication = DateTime.Now
                };
            }



            ViewBag.Action = "Create";
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Title = Resource.OpeningQuoteRequest;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OpeningQuoteRequestVM vm)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Ventas") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });


            try
            {
                if (ModelState.IsValid)
                {
                    var Folio = _RequestQuotationRepository.NextFolio(CurrentCompanyId);
                    int? NextVersion = null;
                    if (vm.Clone==true)
                         NextVersion = _RequestQuotationRepository.NextVersion(CurrentCompanyId, vm.ParentId_Fk);



                    RequestQuotation NewRequestQuotation = new RequestQuotation();
                    NewRequestQuotation.AddRequestQuotation(vm, Folio, CurrentCompanyId, CurrentUserId, NextVersion);

                    _RequestQuotationRepository.Add(NewRequestQuotation);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Title = Resource.OpeningQuoteRequest;
            return View(vm);
        }



        public ActionResult EditCustomer(int Id)
        {
            bool UserCorrect = false;

            OpeningQuoteRequestVM vm = new OpeningQuoteRequestVM();

            if (User.IsInRole("SC_EditarCliente") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            
            var DataClone = _RequestQuotationRepository.GetSingle(x => x.Id == Id);


            vm = new OpeningQuoteRequestVM(DataClone)
            {
            };

            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Action = "EditCustomer";
            ViewBag.Title = Resource.Edit + " " + Resource.Customer;
            return View("Create",vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCustomer(OpeningQuoteRequestVM vm)
        {
            bool UserCorrect = false;

            if (User.IsInRole("SC_EditarCliente") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });


            var DATA = _RequestQuotationRepository.FindBy(x => x.Id == vm.Id || x.ParentId_Fk==vm.Id ).ToList();


            try
            {
                foreach (var item in DATA)
                {
                    item.Cat_CustumerId_FK = (int)vm.CustumerId;
                    item.Modified_User = CurrentUserId;
                    item.Modified_Date = DateTime.Now;
                }
                _unitOfWork.Commit();

                return RedirectToAction("Index");
            }
            
            catch (Exception ex)
            {

            }
            var DT = _RequestQuotationRepository.GetSingle(x => x.Id == vm.Id);
            vm = new OpeningQuoteRequestVM(DT);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Action = "EditCustomer";
            ViewBag.Title = Resource.Edit + " " + Resource.Customer;
            return View("Create", vm);
        }

        #endregion

        #region DownloadFile
        public FileResult Download(int Id)
        {
            var file = _RequestQuotationFilesRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString() ,"RQ", file.RequestQuotation.Folio.ToString(), file.Name);

            byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);
            string fileName = file.Name;
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        #endregion
        
        #region Material Data

        public ActionResult MaterialData(int Id)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Ventas") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            RequestQuotationVM vm = new RequestQuotationVM();

            try
            {
                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK != 1)
                    return RedirectToAction("Index");
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                vm = new RequestQuotationVM(RequestQuotation, USD);

            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region combobox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            //ViewBag.Returns = _IComboBox.GetDepartamentReturn(0);
            //ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;

            ViewBag.Data = true;
            #endregion



            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MaterialData(RequestQuotationVM vm, List<HttpPostedFileBase> fileupload)
        {

             bool UserCorrect = false;
            if (User.IsInRole("SC_Ventas") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            if (fileupload == null || fileupload.Count() < 1 || fileupload[0] == null)
                ModelState.AddModelError("", Resource.DataSheet + " " + Resource.Required3);

            try
            {
                var RQ = _RequestQuotationRepository.GetSingle(a => a.Id == vm.Id);
                if (RQ == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                  { 
                    if (vm.MaterialData.Returned == null || vm.MaterialData.Returned == false)
                    {
                        RQ.Sys_RequestQuotationStatusId_FK = 2;
                        RequestQuotationMaterialData RQHelper = new RequestQuotationMaterialData();
                        RQHelper.UpdateMaterialData(vm, CurrentCompanyId, CurrentUserId, true);
                        _RequestQuotationMaterialDataRepository.Add(RQHelper);
                    }
                    else 
                    {
                        RQ.Sys_RequestQuotationStatusId_FK = 2;

                        var RQMaterialData = RQ.RequestQuotationMaterialData;

                        RQMaterialData.UpdateMaterialData(vm, CurrentCompanyId, CurrentUserId, false);
                       
                        _RequestQuotationMaterialDataRepository.Edit(RQMaterialData);
                    }


                    if (vm.MaterialData.Materials != null)
                    {
                        _RequestQuotationMaterialDataMaterialRepository.DeleteWhere(a => a.RequestQuotationId_FK == vm.Id);
                        foreach (var item in vm.MaterialData.Materials)
                        {
                            RequestQuotationMaterialDataMaterial NewMaterial = new RequestQuotationMaterialDataMaterial();
                            NewMaterial.AddMaterialDataMaterial(item, vm.Id, CurrentUserId, true);
                            _RequestQuotationMaterialDataMaterialRepository.Add(NewMaterial);

                        }
                    }

                    #region Files
                    //Carpeta Default(Tomada sistema)\Compañia\RQ (Diferenciador)\Folio
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "RQ", RQ.Folio.ToString());
                    Directory.CreateDirectory(pathString);
                    string Department = "Material_";

                    foreach (HttpPostedFileBase File in fileupload)
                    {
                        try
                        {
                            if (File != null)
                            {
                                var FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);

                                File.SaveAs(physicalPath);

                                RequestQuotationFiles FileHelp = new RequestQuotationFiles();
                                RQ_FileVM vmFile = new RQ_FileVM() { Department = 1 , Name = FileName};
                                FileHelp.AddFile(vmFile, RQ.Id, CurrentUserId, true);
                                _RequestQuotationFilesRepository.Add(FileHelp);
                            }
                        }
                        catch { }
                    }
                    #endregion

                    _unitOfWork.Commit();

                    _NotificationServices.Department_RequestQuotation(RQ.Id, "SC_"+Resource.Sales, "SC_" + Resource.Purchases);

                    return RedirectToAction("Index");
                }
                
            }
            catch (Exception )
            {
                //Console.WriteLine(e);
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            #region combobox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);

            ViewBag.MaterialData = true;
            #endregion

            return View(vm);
        }

        #endregion

        #region Purchases
        public ActionResult Purchases(int Id)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Compras") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            RequestQuotationVM RQ_vm = new RequestQuotationVM();

            try
            {
                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK != 2 && RequestQuotation.Sys_RequestQuotationStatusId_FK != 3)
                    return RedirectToAction("Index");
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                RQ_vm = new RequestQuotationVM(RequestQuotation,USD);

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK == 2)
                {
                    //Cambio de estados y agrega a la bitacora
                    int currentStatus = RequestQuotation.Sys_RequestQuotationStatusId_FK = 3;
                    RequestQuotation.Modified_User = CurrentUserId;
                    RequestQuotation.Modified_Date = DateTime.Now;

                    //log para el procesando
                    RequestQuotationLog NewLog = new RequestQuotationLog();
                    LogVM vmLog = new LogVM();
                    NewLog.AddLog(vmLog, Id, CurrentUserId, 2, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(NewLog);

                    //estado actual para que tambien se guarde en log
                    RequestQuotationLog CurrentLog = new RequestQuotationLog();
                    LogVM vmCurrent = new LogVM() { StatusId = currentStatus };
                    CurrentLog.AddLog(vmCurrent, Id, CurrentUserId, 3, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(CurrentLog);

                    _unitOfWork.Commit();
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region ComboBox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
            //ViewBag.Products = cmbProducts();
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.Material = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Providers = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Returns =_IComboBox.GetDepartamentReturn(2);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId,2,true); ;

            ViewBag.modalMaterials = _IComboBox.GetArticle(CurrentCompanyId, true);

            //ViewBag.Purchases = true;
            #endregion

            return View(RQ_vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Purchases(RequestQuotationVM vm, List<HttpPostedFileBase> fileUpload)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Compras") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            if (vm.RQ_Purchase.RQ_PurchaseMaterial == null || vm.RQ_Purchase.RQ_PurchaseMaterial.Count < 1)
                ModelState.AddModelError("", Resource.AtLeastOneMaterial);

            if (vm.RQ_Purchase.PurchaseObservation == null)
                ModelState.AddModelError("", Resource.Observations + " " + Resource.Required3);

            if (fileUpload == null || fileUpload.Count() < 1 || fileUpload[0] == null)
                ModelState.AddModelError("", Resource.DataSheet + " " + Resource.Required3);

            try
            {
                var RQ = _RequestQuotationRepository.GetSingle(a => a.Id == vm.Id);
                if (RQ == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                    DateTime ExchangeRateDate = (DateTime)_CurrencyRepository.GetSingle(x => x.Id == 2).Modified_Date;
                    RQ.Sys_RequestQuotationStatusId_FK = 4;
                    RequestQuotationPurchases RQP_Helper = new RequestQuotationPurchases();
                    RQP_Helper.AddPurchases(vm.RQ_Purchase, vm.Id, CurrentUserId,true,USD, ExchangeRateDate);
                    _RequestQuotationPurchasesRepository.Add(RQP_Helper);

                    if (vm.RQ_Purchase.RQ_PurchaseMaterial != null)
                    {
                        foreach (var item in vm.RQ_Purchase.RQ_PurchaseMaterial)
                        {
                            RequestQuotationPurchasesItems NewArticle = new RequestQuotationPurchasesItems();
                            NewArticle.AddPurchaseItem(item, vm.Id, CurrentUserId, true);
                            _RequestQuotationPurchasesItemRepository.Add(NewArticle);

                        }
                    }

                    #region Files
                    //Carpeta Default(Tomada sistema)\Compañia\RQ (Diferenciador)\Folio
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "RQ", RQ.Folio.ToString());
                    Directory.CreateDirectory(pathString);
                    string Department = "Compras_";

                    foreach (HttpPostedFileBase File in fileUpload)
                    {
                        try
                        {
                            if (File != null)
                            {
                                var FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);

                                File.SaveAs(physicalPath);

                                RequestQuotationFiles FileHelp = new RequestQuotationFiles();
                                RQ_FileVM vmFile = new RQ_FileVM() { Department = 2, Name = FileName };
                                FileHelp.AddFile(vmFile, RQ.Id, CurrentUserId, true);
                                _RequestQuotationFilesRepository.Add(FileHelp);
                            }
                        }
                        catch { }
                    }
                    #endregion                    

                    _unitOfWork.Commit();
                    _NotificationServices.Department_RequestQuotation(RQ.Id, "SC_"+Resource.Purchases, "SC_" + Resource.Engineer);
                    return RedirectToAction("Index");
                }
                
            }
            catch(Exception ) {

                //Console.WriteLine(e);
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            #region combobox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
            //ViewBag.Products = cmbProducts();
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.Material = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Providers = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(2);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;

            ViewBag.modalMaterials = _IComboBox.GetArticle(CurrentCompanyId, true);

            //ViewBag.Purchases = true;
            #endregion

            return View(vm);
        }

        #endregion

        #region Engineer
        public ActionResult Engineer(int Id)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Ingeniería") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;
            if(!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            RequestQuotationVM RQ_vm = new RequestQuotationVM();
            
            try
            {
                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK != 4 && RequestQuotation.Sys_RequestQuotationStatusId_FK != 5)
                    return RedirectToAction("Index");
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                RQ_vm = new RequestQuotationVM(RequestQuotation,USD);

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK == 4)
                {
                    //Cambio de estados y agrega a la bitacora
                    int currentStatus = RequestQuotation.Sys_RequestQuotationStatusId_FK = 5;
                    RequestQuotation.Modified_User = CurrentUserId;
                    RequestQuotation.Modified_Date = DateTime.Now;

                    //log
                    RequestQuotationLog NewLog = new RequestQuotationLog();
                    LogVM vmLog = new LogVM();
                    NewLog.AddLog(vmLog, Id, CurrentUserId, 4, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(NewLog);

                    //estado actual para que tambien se guarde en log
                    RequestQuotationLog CurrentLog = new RequestQuotationLog();
                    LogVM vmCurrent = new LogVM() { StatusId = currentStatus };
                    CurrentLog.AddLog(vmCurrent, Id, CurrentUserId, 5, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(CurrentLog);

                    _unitOfWork.Commit();

                }

            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.DeleteButton = false;

            #region Combobox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(3);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;
            #endregion

            return View(RQ_vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Engineer(RequestQuotationVM vm, List<HttpPostedFileBase> fileUpload)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Ingeniería") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;
            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            try
            {
                var RQ = _RequestQuotationRepository.GetSingle(a => a.Id == vm.Id);
                if (RQ == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    RQ.Sys_RequestQuotationStatusId_FK = 6;
                    RequestQuotationEngineer RQ_EngineerHelper = new RequestQuotationEngineer();
                    RQ_EngineerHelper.AddEngineer(vm.RQ_Engineer, vm.Id, CurrentUserId, true);
                    _RequestQuotationEngineerRepository.Add(RQ_EngineerHelper);

                    #region Files
                    //Carpeta Default(Tomada sistema)\Compañia\RQ (Diferenciador)\Folio
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "RQ", RQ.Folio.ToString());
                    Directory.CreateDirectory(pathString);
                    string Department = "Ingeniería_";

                    foreach (HttpPostedFileBase File in fileUpload)
                    {
                        try
                        {
                            if (File != null)
                            {
                                var FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);

                                File.SaveAs(physicalPath);

                                RequestQuotationFiles FileHelp = new RequestQuotationFiles();
                                RQ_FileVM vmFile = new RQ_FileVM() { Department = 3, Name = FileName };
                                FileHelp.AddFile(vmFile, RQ.Id, CurrentUserId, true);
                                _RequestQuotationFilesRepository.Add(FileHelp);
                            }
                        }
                        catch { }
                    }
                    #endregion

                    _unitOfWork.Commit();

                    _NotificationServices.Department_RequestQuotation(RQ.Id, "SC_"+Resource.Engineer, "SC_" + Resource.Process);

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region Combobox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(3);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;
            #endregion

            return View(vm);
        }
        #endregion

        #region Process
        public ActionResult Process(int Id)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Proceso") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            RequestQuotationVM RQ_vm = new RequestQuotationVM();

            try
            {
                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK != 6 && RequestQuotation.Sys_RequestQuotationStatusId_FK != 7)
                    return RedirectToAction("Index");
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                RQ_vm = new RequestQuotationVM(RequestQuotation,USD);

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK == 6)
                {
                    //Cambio de estados y agrega a la bitacora
                    int currentStatus = RequestQuotation.Sys_RequestQuotationStatusId_FK = 7;
                    RequestQuotation.Modified_User = CurrentUserId;
                    RequestQuotation.Modified_Date = DateTime.Now;

                    //log
                    RequestQuotationLog NewLog = new RequestQuotationLog();
                    LogVM vmLog = new LogVM();
                    NewLog.AddLog(vmLog, Id, CurrentUserId, 6, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(NewLog);

                    //estado actual para que tambien se guarde en log
                    RequestQuotationLog CurrentLog = new RequestQuotationLog();
                    LogVM vmCurrent = new LogVM() { StatusId = currentStatus };
                    CurrentLog.AddLog(vmCurrent, Id, CurrentUserId, 7, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(CurrentLog);

                    _unitOfWork.Commit();

                }

            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region Comboboxes
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);

            ViewBag.modalProcess = _IComboBox.GetProcess(CurrentCompanyId, true);
            ViewBag.modalMachine = _IComboBox.GetMachine(CurrentCompanyId, true);
            ViewBag.modalOptionalMachine = _IComboBox.GetMachine(CurrentCompanyId, true);
            ViewBag.DeteleMaterialPurchase = false;
            ViewBag.Process = true;
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(4);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;
            #endregion

            return View(RQ_vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Process(RequestQuotationVM vm, List<HttpPostedFileBase> fileUpload)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Proceso") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            if (vm.RQ_Process.ProcessItem == null || vm.RQ_Process.ProcessItem.Count < 1)
                ModelState.AddModelError("", Resource.AtLeastOneProcess);

            try
            {
                var RQ = _RequestQuotationRepository.GetSingle(a => a.Id == vm.Id);
                if (RQ == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    RQ.Sys_RequestQuotationStatusId_FK = 8;
                    RequestQuotationProcess RQ_ProcessHelper = new RequestQuotationProcess();
                    RQ_ProcessHelper.AddProcess(vm.RQ_Process, vm.Id, CurrentUserId, true);
                    _RequestQuotationProcessRepository.Add(RQ_ProcessHelper);

                    if (vm.RQ_Process.ProcessItem != null)
                    {
                        foreach (var item in vm.RQ_Process.ProcessItem)
                        {
                            RequestQuotationProcessItem NewProcessItem = new RequestQuotationProcessItem();
                            NewProcessItem.AddProcessItem(item, vm.Id, CurrentUserId, true);
                            _RequestQuotationProcessItemRepository.Add(NewProcessItem);
                        }
                    }

                    #region Files
                    //Carpeta Default(Tomada sistema)\Compañia\RQ (Diferenciador)\Folio
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "RQ", RQ.Folio.ToString());
                    Directory.CreateDirectory(pathString);
                    string Department = "Procesos_";

                    foreach (HttpPostedFileBase File in fileUpload)
                    {
                        try
                        {
                            if (File != null)
                            {
                                var FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);

                                File.SaveAs(physicalPath);

                                RequestQuotationFiles FileHelp = new RequestQuotationFiles();
                                RQ_FileVM vmFile = new RQ_FileVM() { Department = 4, Name = FileName };
                                FileHelp.AddFile(vmFile, RQ.Id, CurrentUserId, true);
                                _RequestQuotationFilesRepository.Add(FileHelp);
                            }
                        }
                        catch { }
                    }
                    #endregion

                    _unitOfWork.Commit();
                    _NotificationServices.Department_RequestQuotation(RQ.Id, "SC_"+Resource.Process, "SC_" + Resource.Production);
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region Combobox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(4);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;

            ViewBag.modalProcess = _IComboBox.GetProcess(CurrentCompanyId, true);
            ViewBag.modalMachine = _IComboBox.GetMachine(CurrentCompanyId, true);
            ViewBag.modalOptionalMachine = _IComboBox.GetMachine(CurrentCompanyId, true);
            ViewBag.DeteleMaterialPurchase = false;
            ViewBag.Process = true;
            #endregion

            return View(vm);
        }
        #endregion

        #region Production
        public ActionResult Production(int Id)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Producción") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            RequestQuotationVM RQ_vm = new RequestQuotationVM();

            try
            {
                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK != 8 && RequestQuotation.Sys_RequestQuotationStatusId_FK != 9)
                    return RedirectToAction("Index");
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                RQ_vm = new RequestQuotationVM(RequestQuotation,USD);

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK == 8)
                {
                    //Cambio de estados y agrega a la bitacora
                    int currentStatus = RequestQuotation.Sys_RequestQuotationStatusId_FK = 9;
                    RequestQuotation.Modified_User = CurrentUserId;
                    RequestQuotation.Modified_Date = DateTime.Now;

                    //log
                    RequestQuotationLog NewLog = new RequestQuotationLog();
                    LogVM vmLog = new LogVM();
                    NewLog.AddLog(vmLog, Id, CurrentUserId, 8, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(NewLog);

                    //estado actual para que tambien se guarde en log
                    RequestQuotationLog CurrentLog = new RequestQuotationLog();
                    LogVM vmCurrent = new LogVM() { StatusId = currentStatus };
                    CurrentLog.AddLog(vmCurrent, Id, CurrentUserId, 9, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(CurrentLog);

                    _unitOfWork.Commit();

                }

            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.DeleteButton = false;

            #region Comboboxes
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(5);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;
            #endregion

            return View(RQ_vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Production(RequestQuotationVM vm, List<HttpPostedFileBase> fileUpload)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Producción") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            if (vm.RQ_Production.ProductionProcessList == null || vm.RQ_Production.ProductionProcessList.Count < 1)
                ModelState.AddModelError("", Resource.ProductionNotEmpty);

            try
            {
                var RQ = _RequestQuotationRepository.GetSingle(a => a.Id == vm.Id);
                if (RQ == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    RQ.Sys_RequestQuotationStatusId_FK = 10;
                    RequestQuotationProduction RQ_ProductionHelp = new RequestQuotationProduction();
                    RQ_ProductionHelp.AddProduction(vm.RQ_Production, vm.Id, CurrentUserId, true);
                    _RequestQuotationProductionRepository.Add(RQ_ProductionHelp);

                    bool Error = false;
                    foreach (var item in vm.RQ_Production.ProductionProcessList)
                    {
                        var ProItem = _RequestQuotationProcessItemRepository.GetSingle(a => a.Id == item.Id);
                        if (ProItem == null)
                        {
                            Error = true;
                            break;
                        }

                        ProItem.Hours = item.Hours.Value;
                        ProItem.Modified_User = CurrentUserId;
                        ProItem.Modified_Date = DateTime.Now;
                    }

                    #region Files
                    //Carpeta Default(Tomada sistema)\Compañia\RQ (Diferenciador)\Folio
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "RQ", RQ.Folio.ToString());
                    Directory.CreateDirectory(pathString);
                    string Department = "Producción_";

                    foreach (HttpPostedFileBase File in fileUpload)
                    {
                        try
                        {
                            if (File != null)
                            {
                                var FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);

                                File.SaveAs(physicalPath);

                                RequestQuotationFiles FileHelp = new RequestQuotationFiles();
                                RQ_FileVM vmFile = new RQ_FileVM() { Department = 5, Name = FileName };
                                FileHelp.AddFile(vmFile, RQ.Id, CurrentUserId, true);
                                _RequestQuotationFilesRepository.Add(FileHelp);
                            }
                        }
                        catch { }
                    }
                    #endregion

                    if (!Error)
                    {
                        _unitOfWork.Commit();
                        _NotificationServices.Department_RequestQuotation(RQ.Id, "SC_"+Resource.Production, "SC_" + Resource.Planning);
                        return RedirectToAction("Index");
                    }
                    else
                        ModelState.AddModelError("", Resource.AnUnexpectedError);
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region Comboboxes
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(5);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;
            #endregion

            return View(vm);
        }
        #endregion

        #region Planning
        public ActionResult Planning(int Id)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Planeación") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            RequestQuotationVM RQ_vm = new RequestQuotationVM();
            try
            {
                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK != 10 && RequestQuotation.Sys_RequestQuotationStatusId_FK != 11)
                    return RedirectToAction("Index");
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                RQ_vm = new RequestQuotationVM(RequestQuotation,USD);

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK == 10)
                {
                    //Cambio de estados y agrega a la bitacora
                    int currentStatus = RequestQuotation.Sys_RequestQuotationStatusId_FK = 11;
                    RequestQuotation.Modified_User = CurrentUserId;
                    RequestQuotation.Modified_Date = DateTime.Now;

                    //log
                    RequestQuotationLog NewLog = new RequestQuotationLog();
                    LogVM vmLog = new LogVM();
                    NewLog.AddLog(vmLog, Id, CurrentUserId, 10, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(NewLog);

                    //estado actual para que tambien se guarde en log
                    RequestQuotationLog CurrentLog = new RequestQuotationLog();
                    LogVM vmCurrent = new LogVM() { StatusId = currentStatus };
                    CurrentLog.AddLog(vmCurrent, Id, CurrentUserId, 11, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(CurrentLog);

                    _unitOfWork.Commit();

                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.DeleteButton = false;

            #region ComboBox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(6);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;

            #endregion

            return View(RQ_vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Planning(RequestQuotationVM vm, List<HttpPostedFileBase> fileUpload)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Planeación") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            if (vm.RQ_Planning.RQ_PlanningMaterialList == null || vm.RQ_Planning.RQ_PlanningMaterialList.Count < 1)
                ModelState.AddModelError("", Resource.PlanningNotEmpty);

            try
            {
                var RQ = _RequestQuotationRepository.GetSingle(a => a.Id == vm.Id);
                if (RQ == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    RQ.Sys_RequestQuotationStatusId_FK = 12;
                    RequestQuotationPlanning RQ_PlanningHelper = new RequestQuotationPlanning();
                    RQ_PlanningHelper.AddPlanning(vm.RQ_Planning, vm.Id, CurrentUserId, true);
                    _RequestQuotationPlanningRepository.Add(RQ_PlanningHelper);

                    bool Error = false;
                    foreach (var item in vm.RQ_Planning.RQ_PlanningMaterialList)
                    {
                        var ProItem = _RequestQuotationPurchasesItemRepository.GetSingle(a => a.Id == item.Id);
                        if (ProItem == null)
                        {
                            Error = true;
                            break;
                        }

                        ProItem.CalculationOfMaterial = item.CalculationOfMaterial.Value;
                        ProItem.Modified_User = CurrentUserId;
                        ProItem.Modified_Date = DateTime.Now;
                    }

                    #region Files
                    //Carpeta Default(Tomada sistema)\Compañia\RQ (Diferenciador)\Folio
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "RQ", RQ.Folio.ToString());
                    Directory.CreateDirectory(pathString);
                    string Department = "Planeación_";

                    foreach (HttpPostedFileBase File in fileUpload)
                    {
                        try
                        {
                            if (File != null)
                            {
                                var FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);

                                File.SaveAs(physicalPath);

                                RequestQuotationFiles FileHelp = new RequestQuotationFiles();
                                RQ_FileVM vmFile = new RQ_FileVM() { Department = 6, Name = FileName };
                                FileHelp.AddFile(vmFile, RQ.Id, CurrentUserId, true);
                                _RequestQuotationFilesRepository.Add(FileHelp);
                            }
                        }
                        catch { }
                    }
                    #endregion

                    if (!Error)
                    {
                        _unitOfWork.Commit();
                        _NotificationServices.Department_RequestQuotation(RQ.Id, "SC_"+Resource.Planning, "SC_" + Resource.Quoter);
                        return RedirectToAction("Index");
                    }
                    else
                        ModelState.AddModelError("", Resource.AnUnexpectedError);
                }

            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region Combocbox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(6);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); 
            #endregion

            return View(vm);
        }
        #endregion

        #region Quoter
        public ActionResult Quoter(int Id)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Cotizador") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;

            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            RequestQuotationVM RQ_vm = new RequestQuotationVM();
            try
            {

                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                var SalesExpenseAdmon = _RequestQuotationParametersSalesExpensesAndAdmonRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (SalesExpenseAdmon == null)
                    return RedirectToAction("Index");

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK != 12 && RequestQuotation.Sys_RequestQuotationStatusId_FK != 13)
                    return RedirectToAction("Index");
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                //traer el valor de tipo de cambio de la compra

                decimal? ExchangeRate = _RequestQuotationPurchasesRepository.GetSingle(x => x.RequestQuotationID_FK==Id).ExchangeRate;
                RQ_vm = new RequestQuotationVM(RequestQuotation, SalesExpenseAdmon, ExchangeRate);

                if (RequestQuotation.Sys_RequestQuotationStatusId_FK == 12)
                {
                    //Cambio de estados y agrega a la bitacora
                    int currentStatus = RequestQuotation.Sys_RequestQuotationStatusId_FK = 13;
                    RequestQuotation.Modified_User = CurrentUserId;
                    RequestQuotation.Modified_Date = DateTime.Now;

                    //log
                    RequestQuotationLog NewLog = new RequestQuotationLog();
                    LogVM vmLog = new LogVM();
                    NewLog.AddLog(vmLog, Id, CurrentUserId, 12, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(NewLog);

                    //estado actual para que tambien se guarde en log
                    RequestQuotationLog CurrentLog = new RequestQuotationLog();
                    LogVM vmCurrent = new LogVM() { StatusId = currentStatus };
                    CurrentLog.AddLog(vmCurrent, Id, CurrentUserId, 13, DifferenceHours(Id), true);
                    _RequestQuotationLogRepository.Add(CurrentLog);

                    _unitOfWork.Commit();

                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.DeleteButton = false;

            #region ComboBox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(7);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); 

            #endregion

            return View(RQ_vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Quoter(RequestQuotationVM vm, List<HttpPostedFileBase> fileUpload)
        {
            bool UserCorrect = false;
            if (User.IsInRole("SC_Cotizador") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
                UserCorrect = true;
            if(vm.RQ_Quoter==null)
                return RedirectToAction("Index");
            if (!UserCorrect)
                return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            if (vm.RQ_Quoter.Materials == null || vm.RQ_Quoter.Materials.Count < 1)
                ModelState.AddModelError("", Resource.AtLeastOneMaterial);

            if (vm.RQ_Quoter.Processes == null || vm.RQ_Quoter.Processes.Count < 1)
                ModelState.AddModelError("", Resource.AtLeastOneProcess);

            try
            {
                var RQ = _RequestQuotationRepository.GetSingle(a => a.Id == vm.Id);
                if (RQ == null)
                    return RedirectToAction("Index");


                if (ModelState.IsValid)
                {
                    int FinalStatus = RQ.Sys_RequestQuotationStatusId_FK = 14;
                    RequestQuotationLog FinalLog = new RequestQuotationLog();
                    LogVM vmFinal = new LogVM() { StatusId = FinalStatus };
                    FinalLog.AddLog(vmFinal, vm.Id, CurrentUserId, 14, DifferenceHours(vm.Id), true);
                    _RequestQuotationLogRepository.Add(FinalLog);

                    //obtener la cmopra para impactar el tipo de cambio que se registro cuando se realizo

                    var Purchase = _RequestQuotationPurchasesRepository.GetSingle(x => x.RequestQuotationID_FK == vm.Id);

                    Purchase.ExchangeRate = vm.RQ_Quoter.TypeChange;
                    Purchase.ExchangeRateDate = DateTime.Now;
                    Purchase.Modified_Date= DateTime.Now;
                    Purchase.Modified_User = CurrentUserId;
                    _RequestQuotationPurchasesRepository.Edit(Purchase);

                    RequestQuotationQuoter QuoterHelper = new RequestQuotationQuoter();
                    QuoterHelper.AddQuoter(vm.RQ_Quoter, vm.Id, CurrentUserId, true);
                    _RequestQuotationQuoterRepository.Add(QuoterHelper);

                    #region Files
                    //Carpeta Default(Tomada sistema)\Compañia\RQ (Diferenciador)\Folio
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "RQ", RQ.Folio.ToString());
                    Directory.CreateDirectory(pathString);
                    string Department = "Cotizador_";

                    foreach (HttpPostedFileBase File in fileUpload)
                    {
                        try
                        {
                            if (File != null)
                            {
                                var FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);

                                File.SaveAs(physicalPath);

                                RequestQuotationFiles FileHelp = new RequestQuotationFiles();
                                RQ_FileVM vmFile = new RQ_FileVM() { Department = 7, Name = FileName };
                                FileHelp.AddFile(vmFile, RQ.Id, CurrentUserId, true);
                                _RequestQuotationFilesRepository.Add(FileHelp);
                            }
                        }
                        catch { }
                    }
                    #endregion

                    _unitOfWork.Commit();
                    _NotificationServices.Department_RequestQuotation(RQ.Id, "SC_"+Resource.Quoter, "SC_" + Resource.Authorization);
                    return RedirectToAction("Index");
                }

            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region Combobox
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            ViewBag.Returns = _IComboBox.GetDepartamentReturn(3);
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 7, true); ;

            #endregion

            return View(vm);
        }
        #endregion

        #region RQ_Detail
        public ActionResult Detail(int Id)
        {
        //    bool UserCorrect = false;
        //    if (User.IsInRole("SC_Ventas") || User.IsInRole("SC_Admin") || User.IsInRole("Admin"))
        //        UserCorrect = true;

        //    if (!UserCorrect)
        //        return RedirectToAction("AccessDenied", "Home", new { Area = "" });

            RequestQuotationVM vm = new RequestQuotationVM();

            try
            {
                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();



                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);

                //bool contains = _RequestQuotationPurchasesRepository.Any(x => x.RequestQuotationID_FK == Id);
                decimal? ExchangeRate = 1;
                var purchase = _RequestQuotationPurchasesRepository.GetSingle(x => x.RequestQuotationID_FK == Id && x.ExchangeRate!=null);
                if(purchase!=null)
                    ExchangeRate = _RequestQuotationPurchasesRepository.GetSingle(x => x.RequestQuotationID_FK == Id).ExchangeRate;

                vm = new RequestQuotationVM(RequestQuotation, ExchangeRate);
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region ComboBox For MaterialData&Header
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Application = _IComboBox.GetRQ_Application(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BusinessType = _IComboBox.GetRQ_BusinessType(CurrentCompanyId, true);
            ViewBag.DesignBasis = _IComboBox.GetRQ_DesignBasis(CurrentCompanyId, true);
            ViewBag.AdhesiveBase = _IComboBox.GetRQ_AdhesiveBase(CurrentCompanyId, true);
            ViewBag.AdhesiveType = _IComboBox.GetRQ_AdhesiveType(CurrentCompanyId, true);
            ViewBag.TypeSupport = _IComboBox.GetRQ_TypeSupport(CurrentCompanyId, true);
            ViewBag.AdhesiveArea = _IComboBox.GetRQ_AdhesiveArea(CurrentCompanyId, true);
            ViewBag.Tolerance = _IComboBox.GetRQ_Tolerance(CurrentCompanyId, true);
            ViewBag.TypeMarket = _IComboBox.GetRQ_TypeMarket(CurrentCompanyId, true);
            ViewBag.Presentation = _IComboBox.GetRQ_Presentation(CurrentCompanyId, true);
            ViewBag.Arrangement = _IComboBox.GetRQ_Arrangement(CurrentCompanyId, true);
            ViewBag.Packaging = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
            ViewBag.PPAP = _IComboBox.GetRQ_PPAP(CurrentCompanyId, true);
            ViewBag.LabelIRGSA = _IComboBox.GetRQ_LabelIRGSA(CurrentCompanyId, true);
            ViewBag.TypeFlooring = _IComboBox.GetRQ_TypeFlooring(CurrentCompanyId, true);
            ViewBag.TypeBox = _IComboBox.GetRQ_TypeBox(CurrentCompanyId, true);
            #endregion

            ViewBag.Quoter = true;
            ViewBag.DeleteButton = false;

            return View(vm);
        }
        #endregion

        #region RQ_PDF
        public ActionResult RQ_PDF(int Id)
        {
            RQ_PDFVM VM = new RQ_PDFVM();
            try
            {
                bool Childs = _RequestQuotationRepository.FindBy(a => a.ParentId_Fk == Id).Any();
                var RequestQuotation = _RequestQuotationRepository.GetSingle(a => a.Id == Id);
                int FolioParent = _RequestQuotationRepository.GetSingle(a => a.Id == Id).Folio;
                if (Childs)
                {
                    RequestQuotation = _RequestQuotationRepository
                                        .FindBy(a => a.ParentId_Fk == Id)
                                        .OrderByDescending(a => a.Created_Date)
                                        .FirstOrDefault();
                    RequestQuotation.Folio = FolioParent;
                }

                if (RequestQuotation == null)
                    return RedirectToAction("Index");
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                VM = new RQ_PDFVM(RequestQuotation, _RequestQuotationParametersSalesExpensesAndAdmonRepository.GetAll().FirstOrDefault(), USD);
                VM.Img = false;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                //return RedirectToAction("Index"); 
            }

            var Builder = new PDFResult(this, "PDF_RequestForQuotation", VM, false, "");
            return Builder.GetPdf();
        }

        public ActionResult QuoterPDF(int Id)
        {
            RQ_PDFVM vm = new RQ_PDFVM();
            try
            {
                bool Childs = _RequestQuotationRepository.FindBy(a => a.ParentId_Fk == Id).Any();
                var RequestQuotation = _RequestQuotationRepository.GetSingle(a => a.Id == Id);
                var FolioParent = _RequestQuotationRepository.GetSingle(a => a.Id == Id).Folio;
                if (Childs)
                {
                    RequestQuotation = _RequestQuotationRepository
                                        .FindBy(a => a.ParentId_Fk == Id)
                                        .OrderByDescending(a => a.Created_Date)
                                        .FirstOrDefault();
                    RequestQuotation.Folio = FolioParent;
                }



                if (RequestQuotation == null)
                    return RedirectToAction("Index");
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                vm = new RQ_PDFVM(RequestQuotation, _RequestQuotationParametersSalesExpensesAndAdmonRepository.GetAll().FirstOrDefault(), USD);
                vm.Img = false;
            }
            catch { return RedirectToAction("Index"); }

            var Builder = new PDFResult(this, "PDF_Quoter", vm, true, "");
            return Builder.GetPdf();
        }
        #endregion

        #endregion

        #region Ajax
        [HttpPost]
        public ActionResult AddMaterial(int article, int provider, decimal costFree, decimal amountQuoted, int deliveryTime, int sampleDeliveryTime)
        {

            var Provider = _ProviderRepository.FindBy(a => a.Id == provider).FirstOrDefault();
            decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);

            var Material = _ArticleRepository.GetSingle(a => a.Id == article);

            
            decimal? LastPurchaseCost = Material.RequisitionItem.Select(a => a.UnitCost).FirstOrDefault();



            var HM = _Warehouse_HistoricalRepository.FindBy(x => x.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == article).OrderByDescending(a=>a.Created_Date).FirstOrDefault();

            decimal CostFreeOn = HM!=null?  HM.Warehouse_LotItem.Warehouse_Lot.UnitCost: Material.AverageCost ;


            RQ_PurchaseMaterialVM item = new RQ_PurchaseMaterialVM
            {



                MaterialId = Material.Id,
                UnitofMeasure = Material.UnitOfMeasure.Code,
                MaterialCode = string.Format("{0} | {1}", Material.Code, Material.Name),
                AssignedProviderId = Provider.Id,
                AssignedProvider = string.Format("{0} | {1}", Provider.Code, Provider.Name),
                CostFreeOnBoard = CostFreeOn, //LastPurchaseCost==null? Material.AverageCost: LastPurchaseCost, //si el articulo no tiene requisicion se pone el costo promedio                            //Material.AverageCost,// / USD, //costFree, se verificara en que se va a mostrar
                CostFree = costFree,// CostFreeOnBoardUsa = Material.AverageCost / USD, 
                AmountQuoted = amountQuoted,
                DeliveryTime = deliveryTime,
                SampleDeliveryTime = sampleDeliveryTime
            };

            return PartialView("pvPurchaseMaterial", item);
        }

        [HttpPost]
        public ActionResult GetMachineProcess(int process)
        {
            try
            {
                var Result = _IComboBox.GetMachineByProcess(process, true);
                return Json(Result);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult AuthorizeRequest(int RQ_Id, int Status, string Observation)
        {
            try
            {
                var Requestquotation = _RequestQuotationRepository.FindBy(a => a.Id == RQ_Id).FirstOrDefault();

                if (Requestquotation == null)
                    return Json(0);

                RequestQuotationLog AuthorizeLog = new RequestQuotationLog
                {
                    RQ_RequestQuotationId_FK = RQ_Id,
                    Sys_RequestQuotationStatusId_FK = Status,
                    Observation = Observation,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId
                };

                Requestquotation.Sys_RequestQuotationStatusId_FK = Status;
                Requestquotation.Modified_Date = DateTime.Now;
                Requestquotation.Modified_User = CurrentUserId;

                _RequestQuotationLogRepository.Add(AuthorizeLog);
                _unitOfWork.Commit();

                return Json(1);

            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult CancelRequest(int RQ_Id, string Observation)
        {
            try
            {
                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == RQ_Id).FirstOrDefault();

                if (RequestQuotation == null)
                    return Json(0);

                RequestQuotationLog CancelLog = new RequestQuotationLog
                {
                    RQ_RequestQuotationId_FK = RQ_Id,
                    Sys_RequestQuotationStatusId_FK = 17,
                    Observation = Observation,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId
                };

                RequestQuotation.Sys_RequestQuotationStatusId_FK = 17;
                RequestQuotation.Modified_Date = DateTime.Now;
                RequestQuotation.Modified_User = CurrentUserId;

                _RequestQuotationLogRepository.Add(CancelLog);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult ReturnRequest(int Id, int returnStatus, int CauseRejectionId, string Observation)
        {
            try
            {
                var data = _RequestQuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (data == null)
                    return Json(0);
              
                //1=Material, 2=Purchases, 3=Engineer, 4=Process 5=Production, 6=Planning 7=Qouter
                int statusId = 0;

                string DepartmentReject = "", DepartmentReturn = "";
                switch (data.Sys_RequestQuotationStatusId_FK)
                {

                    case 3:
                    case 4:
                        DepartmentReject = Resource.Purchase;
                        break;
                    case 5:
                    case 6:
                        DepartmentReject = Resource.Engineer;
                        break;
                    case 7:
                    case 8:
                        DepartmentReject = Resource.Process;
                        break;
                    case 9:
                    case 10:
                        DepartmentReject = Resource.Production;
                        break;
                    case 11:
                    case 12:
                        DepartmentReject = Resource.Planning;
                        break;
                    case 13:
                        DepartmentReject = Resource.Quoter;
                        break;
                    case 14:
                        DepartmentReject = Resource.Sales;
                        break;
                }

                switch (returnStatus)
                {
                    case 1:
                        statusId = 1;
                        DepartmentReturn = Resource.Sales;
                        data.RequestQuotationMaterialData.Returned = true;

                        _RequestQuotationPurchasesItemRepository.DeleteWhere(a => a.RQ_RequestQuotationID_FK == Id);
                        _RequestQuotationPurchasesRepository.DeleteWhere(a => a.RequestQuotationID_FK == Id);
                        _RequestQuotationEngineerRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationProcessItemRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationProcessRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);
                        _RequestQuotationProductionRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationPlanningRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);
                        break;
                    case 2:
                        statusId = 3;
                        DepartmentReturn = Resource.Purchase;
                        _RequestQuotationPurchasesItemRepository.DeleteWhere(a => a.RQ_RequestQuotationID_FK == Id);
                        _RequestQuotationPurchasesRepository.DeleteWhere(a => a.RequestQuotationID_FK == Id);
                        _RequestQuotationEngineerRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationProcessItemRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationProcessRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);
                        _RequestQuotationProductionRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationPlanningRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);
                        break;
                    case 3:
                        statusId = 5;
                        DepartmentReturn = Resource.Engineer;
                        _RequestQuotationEngineerRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationProcessItemRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationProcessRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);
                        _RequestQuotationProductionRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationPlanningRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);
                        break;
                    case 4:
                        statusId = 7;
                        DepartmentReturn = Resource.Process;
                        _RequestQuotationProcessItemRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationProcessRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);
                        _RequestQuotationProductionRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationPlanningRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);
                        break;
                    case 5:
                        statusId = 9;
                        DepartmentReturn = Resource.Production;
                        _RequestQuotationProductionRepository.DeleteWhere(a => a.RQ_RequestQuotationId_FK == Id);
                        _RequestQuotationPlanningRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);

                        break;
                    case 6:
                        statusId = 11;
                        DepartmentReturn = Resource.Planning;
                        _RequestQuotationPlanningRepository.DeleteWhere(a => a.RequestQuotationId_FK == Id);
                        break;
                    case 7:
                        statusId = 13;
                        break;
                }

                #region Delete Files
                FileStaus(returnStatus);
                var FilesToDelete = _RequestQuotationFilesRepository.FindBy(a => a.RequestQuotationID_FK == Id && _DepartmentDeleteFiles.Contains(a.Department)).ToList();
                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "RQ", data.Folio.ToString(),"");

                foreach (var item in FilesToDelete)
                {
                    string Path_fileName = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "RQ", data.Folio.ToString(), item.Name);
                    if (System.IO.File.Exists(Path_fileName))
                    {
                        System.IO.File.Delete(Path_fileName);
                        _RequestQuotationFilesRepository.Delete(item);
                    }
                }

                #endregion

                //if (Result)
                //_NotificationServices.NotificationReturn(folio, returnStatus);

                RequestQuotationLog Log = new RequestQuotationLog
                {
                    RQ_RequestQuotationId_FK= data.Id,
                    Sys_RequestQuotationStatusId_FK= statusId,
                    Hours = 0,
                    Observation = Observation,
                    Cat_CauseRejectionId_FK= CauseRejectionId,
                    DepartmentReject = DepartmentReject,
                    DepartmentReturn = DepartmentReturn,
                    Created_User = CurrentUserId,
                    Created_Date = DateTime.Now
                };

                data.Sys_RequestQuotationStatusId_FK = statusId;
                data.Modified_Date = DateTime.Now;
                data.Modified_User = CurrentUserId;
                _RequestQuotationRepository.Edit(data);

                _RequestQuotationLogRepository.Add(Log);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }


        }

        [HttpPost]
        public ActionResult GetVersion(int Id)
        {
            try
            {
               
                var parent = _RequestQuotationRepository.GetSingle(a => a.Id == Id);
                if (parent == null)
                    return Json(1);

                var requestQuotations = _RequestQuotationRepository
                    .FindBy(a => a.Id == Id || a.ParentId_Fk == Id)
                    .Select(rq => new
                    {
                        Folio = parent.Folio,  
                                rq.Version,
                                rq.Id ,
                                rq.Sys_RequestQuotationStatusId_FK 
                    })
                    .ToList();

                return Json(requestQuotations);
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }



        #endregion

        #region Private

        private IEnumerable<SelectListItem> CmbFiltersDepartments
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Sales, Value = "1" };
                yield return new SelectListItem { Text = Resource.Purchases, Value = "2" };
                yield return new SelectListItem { Text = Resource.Engineer, Value = "3" };
                yield return new SelectListItem { Text = Resource.Process, Value = "4" };
                yield return new SelectListItem { Text = Resource.Production, Value = "5" };
                yield return new SelectListItem { Text = Resource.Planning, Value = "6" };
            }
        }

        private IEnumerable<SelectListItem> cmbAuthorizationStatus
        {
            get 
            {
                yield return new SelectListItem { Text = Resource.Authorize, Value = 15.ToString() };
                yield return new SelectListItem { Text = Resource.Reject, Value = 16.ToString() };
                yield return new SelectListItem { Text = Resource.NA, Value = 18.ToString() };
            }
        }

        private int DifferenceHours(int RQId)
        {
            var PreviousLog = _RequestQuotationLogRepository.FindBy(a => a.RQ_RequestQuotationId_FK == RQId).OrderByDescending(a => a.Id).FirstOrDefault();
            TimeSpan DifferenceTime = DateTime.Now - PreviousLog.Created_Date;
            return DifferenceTime.TotalHours == 0 ? 1 : Convert.ToInt32(Math.Round(DifferenceTime.TotalHours)) == 0 ? 1 : Convert.ToInt32(Math.Round(DifferenceTime.TotalHours));
        }

        private int FileStaus(int initial) 
        {
            if (initial < 7)
            {
                _DepartmentDeleteFiles.Add(initial);
                initial++;
                return FileStaus(initial);
            }
            else
                return initial; 
           
        }

        #endregion
    }
}