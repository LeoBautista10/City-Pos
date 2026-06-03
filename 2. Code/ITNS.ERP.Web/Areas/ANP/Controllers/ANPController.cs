using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web;
using System.IO;
using System.Transactions;
using System.Web.Routing;
using ITNS.ERP.Data.Extensions.Contract;
using Newtonsoft.Json;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.ViewModels.Service.Folios;
using System.Data.Entity.Validation;
using System.Text;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Services;
using System.Data.Entity;
using ITNS.ERP.Web.ViewModels.SampleApplication;
using ITNS.ERP.Web.ViewModels.RequestQuotations;
using ITNSPDF;

namespace ITNS.ERP.Web.Areas.ANP.Controllers
{
    public class ANPController : BaseController
    {
        #region Properties          

        protected readonly IComboBox _IComboBox;

        private readonly IEntityBaseRepository<Model.ANP> _ANPRepository;
        private readonly IEntityBaseRepository<ANP_Files> _ANP_FilesRepository;
        private readonly IEntityBaseRepository<ANP_Planning> _ANP_PlanningRepository;
        private readonly IEntityBaseRepository<ANP_Planning_Machines> _ANP_Planning_MachinesRepository;
        private readonly IEntityBaseRepository<ANP_Quality> _ANP_QualityRepository;
        private readonly IEntityBaseRepository<ANP_Engineering> _ANP_EngineeringRepository;
        private readonly IEntityBaseRepository<ANP_Production> _ANP_ProductionRepository;
        private readonly IEntityBaseRepository<ANP_Process> _ANP_ProcessRepository;
        private readonly IEntityBaseRepository<ANP_LOG> _ANP_LogRepository;
        private readonly IEntityBaseRepository<Model.SampleApplication> _SampleApplicationRepository;
        private readonly IEntityBaseRepository<Model.RequestQuotation> _RequestQuotationRepository;
        private readonly IEntityBaseRepository<RequestQuotationPurchases> _RequestQuotationPurchasesRepository;
        private readonly ICollection<int> _DepartmentDeleteFiles;
        private readonly IEntityBaseRepository<RequestQuotationFiles> _RequestQuotationFilesRepository;
        private readonly IEntityBaseRepository<SampleApplicationFile> _SampleApplicationFileRepository;



        #endregion

        #region Constructor 
        public ANPController(

            IEntityBaseRepository<Model.ANP> ANPRepository
          , IEntityBaseRepository<Model.ANP_Files> ANP_FilesRepository
          , IEntityBaseRepository<Model.ANP_Planning> ANP_PlanningRepository
          , IEntityBaseRepository<Model.ANP_Planning_Machines> ANP_Planning_MachinesRepository
          , IEntityBaseRepository<Model.ANP_Quality> ANP_QualityRepository
          , IEntityBaseRepository<Model.ANP_Engineering> ANP_EngineeringRepository
          , IEntityBaseRepository<Model.ANP_Production> ANP_ProductionRepository
          , IEntityBaseRepository<Model.ANP_Process> ANP_ProcessRepository
          , IEntityBaseRepository<Model.ANP_LOG> ANP_LogRepository
          , IEntityBaseRepository<Model.SampleApplication> SampleApplicationRepository
          , IEntityBaseRepository<Model.RequestQuotation> RequestQuotationRepository
          , IEntityBaseRepository<RequestQuotationPurchases> RequestQuotationPurchasesRepository
          , ICollection<int> DepartmentDeleteFiles
          , IEntityBaseRepository<RequestQuotationFiles> RequestQuotationFilesRepository
           , IEntityBaseRepository<SampleApplicationFile> SampleApplicationFileRepository
          , IComboBox IComboBox, IUnitOfWork unitOfWork) : base(unitOfWork)

        {
           
            _IComboBox = IComboBox;
            _ANPRepository = ANPRepository;
            _ANP_FilesRepository = ANP_FilesRepository;
            _ANP_PlanningRepository = ANP_PlanningRepository;
            _ANP_Planning_MachinesRepository = ANP_Planning_MachinesRepository;
            _ANP_QualityRepository = ANP_QualityRepository;
            _ANP_EngineeringRepository = ANP_EngineeringRepository;
            _ANP_LogRepository = ANP_LogRepository;
            _SampleApplicationRepository = SampleApplicationRepository;
            _RequestQuotationRepository = RequestQuotationRepository;
            _RequestQuotationPurchasesRepository = RequestQuotationPurchasesRepository;
            _ANP_ProductionRepository = ANP_ProductionRepository;
            _DepartmentDeleteFiles = DepartmentDeleteFiles;
            _ANP_ProcessRepository = ANP_ProcessRepository;
            _RequestQuotationFilesRepository = RequestQuotationFilesRepository;
            _SampleApplicationFileRepository = SampleApplicationFileRepository;

        }
        #endregion


        #region actions
        // GET: ANP/ANP
        public ActionResult Index()
        {
            bool Admin = false, AdminSC = false, UserVentas = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Ventas"))
            {
                UserVentas = true;

            }
            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;

            }
            ICollection<ANPVM> Result = new List<ANPVM>();
            try
            {
                
                foreach (var item in _ANPRepository.GetANP(DateTime.Now.AddMonths(-6), DateTime.Now, CurrentCompanyId, null))
                    Result.Add(new ANPVM(item));

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Ventas = UserVentas;
            GetViewBags();
            ViewBag.Title = Resource.ApprovalOfNewProducts;
            return View(Result);
            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? Departament, DateTime? DateStart, DateTime? DateEnd)
        {
            bool Admin = false, AdminSC = false, UserVentas=false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Ventas"))
            {
                UserVentas = true;

            }
            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;

            }
            ICollection<ANPVM> Result = new List<ANPVM>();
            try
            {
               

              
                foreach (var item in _ANPRepository.GetANP(DateTime.Now.AddMonths(-6), DateTime.Now, CurrentCompanyId, Departament))
                    Result.Add(new ANPVM(item));

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Ventas = UserVentas;
            GetViewBags();
            ViewBag.Title = Resource.ApprovalOfNewProducts;
            return View(Result);

        }
        public ActionResult Create()
        {
            bool Admin = false, AdminSC = false, UserVentas=false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Ventas"))
            {
                AdminSC = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserVentas = true;
            }

            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Ventas = UserVentas;
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";
            ViewBag.Title = Resource.Create +" "+ Resource.ApprovalOfNewProducts;
            GetViewBags();
            return View();
            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ANPVM vm)
        {
            bool Admin = false, AdminSC = false, UserVentas=false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Ventas"))
            {
                AdminSC = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserVentas = true;
            }

            try
            {

                if (vm.LstFile == null || vm.LstFile.Count() < 2 )
                    ModelState.AddModelError("", Resource.File + " " + Resource.Required3);

                if (ModelState.IsValid)
                {

                    int Folio = 1;
                    if (_ANPRepository.GetAll().Any())
                        Folio = _ANPRepository.GetAll().Select(a => a.Folio).Max() + 1;

                    Model.ANP newANP = new Model.ANP();
                    newANP.UpdateANP(vm, Folio, CurrentUserId, CurrentCompanyId, true);
                    _ANPRepository.Add(newANP);
                    _unitOfWork.Commit();

                    #region Files

                    if (vm.LstFile!=null&&vm.LstFile.Count>0)
                    {
                        //string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", Folio.ToString(), "ANP");
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", Folio.ToString(), "Files");
                        Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.LstFile)
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            ANP_Files ANP_Files = new ANP_Files();
                            ANP_Files.AddFile(newANP.Id, 1, FileName, CurrentUserId);
                            _ANP_FilesRepository.Add(ANP_Files);

                        }

                    }


                    #endregion

                    #region Log
                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = newANP.Id,
                        Sys_ANPStausId_FK = 1,
                        Hours = 0,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);

                    #endregion




                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Ventas = UserVentas;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Write";
            GetViewBags();
            ViewBag.Title = Resource.Create + " " + Resource.ApprovalOfNewProducts;

            return View("Create", vm);
        }



        public ActionResult Edit(int Id)
        {
            var data = _ANPRepository.GetSingle(x => x.Id == Id);
            if (data==null)
                return RedirectToAction("Index");

            ANPVM vm = new ANPVM(data);
            ViewBag.Action = "Edit";
            ViewBag.Title = Resource.Edit + " " + Resource.ApprovalOfNewProducts;
            GetViewBags();
            return View("Create", vm);


        }

        public ActionResult Detail(int Id)
        {
            bool Admin = false, AdminSC = false, UserPlanning = false, UserQuality = false, UserEngineering = false, UserProduction = false, UserProcess = false;

            var data = _ANPRepository.GetSingle(x => x.Id == Id);
            if (data == null)
                return RedirectToAction("Index");

            ANPVM vm = new ANPVM(data);
            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.ApprovalOfNewProducts;
            GetViewBags();
            ViewBag.Planning = UserPlanning;
            ViewBag.Quality = UserQuality;
            ViewBag.Engineering = UserEngineering;
            ViewBag.Production = UserProduction;
            ViewBag.Process = UserProcess;
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(2);
            
            return View("Create", vm);


        }


        public ActionResult Planning(int Id)
        {
            bool Admin = false, AdminSC = false, UserPlanning = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Planeación"))
            {
                UserPlanning = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserPlanning = true;

            }
            ANPVM vm = new ANPVM();
            try
            {
                var data = _ANPRepository.GetSingle(x => x.Id == Id);

                vm = new ANPVM(data);

                if (data.Sys_ANPStausId_FK==2)
                {
                    data.Sys_ANPStausId_FK = 3; // se pasa a planeacion procesando
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;

                    #region Log
                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK = 2,
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);

                    #endregion

                    _ANP_LogRepository.Add(Log);
                    _unitOfWork.Commit();

                }

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Planning = UserPlanning;
            ViewBag.Action = "Planning";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(4);
            GetViewBags();
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Planning(ANPVM vm)
        {
            bool Admin = false, AdminSC = false, UserPlanning = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Planeación"))
            {
                UserPlanning = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserPlanning = true;

            }
            try
            {
                if (vm.Planning.LstMachines == null)
                    ModelState.AddModelError("", Resource.Machine + " " + Resource.Required3);

                if (vm.LstFile == null || vm.LstFile.Count() < 2)
                    ModelState.AddModelError("", Resource.File + " " + Resource.Required3);

                var data = _ANPRepository.GetSingle(x => x.Id == vm.Id);
                if (data == null) 
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    data.Sys_ANPStausId_FK = 4; /// calidad 
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;
                    ANP_Planning Planning = new ANP_Planning();
                    Planning.UpdatePlanning(vm.Planning, vm.Id,CurrentUserId,true);
                    _ANP_PlanningRepository.Add(Planning);


                    #region Files

                    if (vm.LstFile != null && vm.LstFile.Count > 0)
                    {
                        //string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", Folio.ToString(), "ANP");
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", data.Folio.ToString(), "Files");
                        Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.LstFile)
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            ANP_Files ANP_Files = new ANP_Files();
                            ANP_Files.AddFile(data.Id, 2, FileName, CurrentUserId);
                            _ANP_FilesRepository.Add(ANP_Files);

                        }

                    }


                    #endregion


                    #region Log

                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK = 3, // PLANEACION PROCESANDO
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);
                    #endregion



                    _unitOfWork.Commit();
                    return RedirectToAction("Index");

                }

            }
            catch (Exception e)
            {

                Console.WriteLine(e);
            }
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Planning = UserPlanning;
            ViewBag.Action = "Planning";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(4);
            GetViewBags();
            return View("Create", vm);
        }

        public ActionResult Quality(int Id)
        {

            bool Admin = false, AdminSC = false, UserQuality=false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Calidad"))
            {
                UserQuality = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserQuality = true;

            }

            ANPVM vm = new ANPVM();
            try
            {
                var data = _ANPRepository.GetSingle(x => x.Id == Id);

                vm = new ANPVM(data);

                if (data.Sys_ANPStausId_FK == 4)
                {
                    data.Sys_ANPStausId_FK = 5; // se pasa a planeacion procesando
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;

                    #region Log
                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK = 4,
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);

                    #endregion

                    _ANP_LogRepository.Add(Log);
                    _unitOfWork.Commit();

                }

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Quality = UserQuality;
            ViewBag.Action = "Quality";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            GetViewBags();
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(4);
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Quality(ANPVM vm)
        {
            bool Admin = false, AdminSC = false, UserQuality = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Calidad"))
            {
                UserQuality = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserQuality = true;

            }

            try
            {
                if (vm.LstFile == null || vm.LstFile.Count() < 2)
                    ModelState.AddModelError("", Resource.File + " " + Resource.Required3);

                var data = _ANPRepository.GetSingle(x => x.Id == vm.Id);
                if (data == null)
                    return RedirectToAction("Index");
                if (ModelState.IsValid)
                {
                    data.Sys_ANPStausId_FK = 6; /// calidad 
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;
                    ANP_Quality Quality = new ANP_Quality();
                    Quality.UpdateQuality(vm.Quality, vm.Id,CurrentUserId,true);
                    _ANP_QualityRepository.Add(Quality);


                    #region Files

                    if (vm.LstFile != null && vm.LstFile.Count > 0)
                    {
                        //string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", Folio.ToString(), "ANP");
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", data.Folio.ToString(), "Files");
                        Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.LstFile)
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            ANP_Files ANP_Files = new ANP_Files();
                            ANP_Files.AddFile(data.Id, 4, FileName, CurrentUserId);
                            _ANP_FilesRepository.Add(ANP_Files);

                        }

                    }


                    #endregion

                    #region Log

                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK = 5, // PLANEACION PROCESANDO
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);
                    #endregion
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Quality = UserQuality;
            ViewBag.Action = "Quality";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            GetViewBags();
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(4);
            return View("Create", vm);
        }
        public ActionResult Engineering(int Id)
        {
            bool Admin = false, AdminSC = false, UserEngineering = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Ingeniería"))
            {
                UserEngineering = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserEngineering = true;

            }
            ANPVM vm = new ANPVM();
            try
            {
              

                var data = _ANPRepository.GetSingle(x => x.Id == Id);

                vm = new ANPVM(data);

                if (data.Sys_ANPStausId_FK == 6)
                {
                    data.Sys_ANPStausId_FK = 7; // se pasa a planeacion procesando
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;

                    #region Log
                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK = 6,
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);

                    #endregion

                    _ANP_LogRepository.Add(Log);
                    _unitOfWork.Commit();

                }

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Engineering = UserEngineering;
            ViewBag.Action = "Engineering";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(6);
            GetViewBags();
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Engineering(ANPVM vm)
        {
            bool Admin = false, AdminSC = false, UserEngineering = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Ingeniería"))
            {
                UserEngineering = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserEngineering = true;

            }
            try
            {
                if (vm.LstFile == null || vm.LstFile.Count() < 2)
                    ModelState.AddModelError("", Resource.File + " " + Resource.Required3);

                var data = _ANPRepository.GetSingle(x => x.Id == vm.Id);
                if (data == null)
                    return RedirectToAction("Index");
                if(ModelState.IsValid)
                {
                    data.Sys_ANPStausId_FK = 8; /// produccion 
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;
                    ANP_Engineering Engineering = new ANP_Engineering();
                    Engineering.UpdateEngineering(vm.Engineering,vm.Id,CurrentUserId,true);
                    _ANP_EngineeringRepository.Add(Engineering);

                    #region Files

                    if (vm.LstFile != null && vm.LstFile.Count > 0)
                    {
                        //string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", Folio.ToString(), "ANP");
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", data.Folio.ToString(), "Files");
                        Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.LstFile)
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            ANP_Files ANP_Files = new ANP_Files();
                            ANP_Files.AddFile(data.Id, 6, FileName, CurrentUserId);
                            _ANP_FilesRepository.Add(ANP_Files);

                        }

                    }


                    #endregion


                    #region Log

                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK = 7, // PLANEACION PROCESANDO
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);
                    #endregion
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Engineering = UserEngineering;
            ViewBag.Action = "Engineering";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(6);
            GetViewBags();
            return View("Create", vm);
        }

        public ActionResult Production(int Id)
        {
            bool Admin = false, AdminSC = false, UserProduction = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Producción"))
            {
                UserProduction = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserProduction = true;

            }
            ANPVM vm = new ANPVM();
            try
            {
                var data = _ANPRepository.GetSingle(x => x.Id == Id);

                vm = new ANPVM(data);

                if (data.Sys_ANPStausId_FK == 8)
                {
                    data.Sys_ANPStausId_FK = 9; // se pasa a planeacion procesando
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;

                    #region Log
                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK = 8,
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);

                    #endregion

                    _ANP_LogRepository.Add(Log);
                    _unitOfWork.Commit();

                }

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Production = UserProduction;
            ViewBag.Action = "Production";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(8);
            GetViewBags();
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Production(ANPVM vm)
        {
            bool Admin = false, AdminSC = false, UserProduction = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Producción"))
            {
                UserProduction = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserProduction = true;

            }
            try
            {
                if (vm.LstFile == null || vm.LstFile.Count() < 2)
                    ModelState.AddModelError("", Resource.File + " " + Resource.Required3);

                var data = _ANPRepository.GetSingle(x => x.Id == vm.Id);
                if (data == null)
                    return RedirectToAction("Index");
                if (ModelState.IsValid)
                {
                    data.Sys_ANPStausId_FK = 10; /// proceso procesando
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;
                    ANP_Production Production = new ANP_Production();
                    Production.UpdateProduction(vm.Production, vm.Id, CurrentUserId, true);
                    _ANP_ProductionRepository.Add(Production);

                    #region Files

                    if (vm.LstFile != null && vm.LstFile.Count > 0)
                    {
                        //string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", Folio.ToString(), "ANP");
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", data.Folio.ToString(), "Files");
                        Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.LstFile)
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            ANP_Files ANP_Files = new ANP_Files();
                            ANP_Files.AddFile(data.Id, 8, FileName, CurrentUserId);
                            _ANP_FilesRepository.Add(ANP_Files);

                        }

                    }


                    #endregion


                    #region Log

                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK = 9, // PLANEACION PROCESANDO
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);
                    #endregion
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {

                throw;
            }

            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Production = UserProduction;
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(8);
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Action = "Production";
            GetViewBags();
            return View("Create", vm);
        }
        public ActionResult Process(int Id)
        {
            bool Admin = false, AdminSC = false, UserProcess = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Proceso"))
            {
                UserProcess = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserProcess = true;

            }
            ANPVM vm = new ANPVM();
            try
            {
                var data = _ANPRepository.GetSingle(x => x.Id == Id);

                vm = new ANPVM(data);

                if (data.Sys_ANPStausId_FK == 10)
                {
                    data.Sys_ANPStausId_FK = 11; // se pasa a planeacion procesando
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;

                    #region Log
                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK = 10,
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);

                    #endregion

                    _ANP_LogRepository.Add(Log);
                    _unitOfWork.Commit();

                }

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Process = UserProcess;
            ViewBag.Action = "Process";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(10);
            
            GetViewBags();
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Process(ANPVM vm)
        {
            bool Admin = false, AdminSC = false, UserProcess = false;
            if (User.IsInRole("SC_Admin"))
            {
                AdminSC = true;

            }
            if (User.IsInRole("SC_Proceso"))
            {
                UserProcess = true;

            }

            if (User.IsInRole("Admin"))
            {
                AdminSC = true;
                Admin = true;
                UserProcess = true;

            }
            try
            {
                if (vm.LstFile == null || vm.LstFile.Count() < 2)
                    ModelState.AddModelError("", Resource.File + " " + Resource.Required3);

                var data = _ANPRepository.GetSingle(x => x.Id == vm.Id);
                if (data == null)
                    return RedirectToAction("Index");
                if (ModelState.IsValid)
                {
                    data.Sys_ANPStausId_FK = 12; /// proceso autorizando
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;
                    ANP_Process Production = new ANP_Process();
                    Production.UpdateProcess(vm.Process, vm.Id, CurrentUserId, true);
                    _ANP_ProcessRepository.Add(Production);

                    #region Files

                    if (vm.LstFile != null && vm.LstFile.Count > 0)
                    {
                        //string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", Folio.ToString(), "ANP");
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", data.Folio.ToString(), "Files");
                        Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.LstFile)
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            ANP_Files ANP_Files = new ANP_Files();
                            ANP_Files.AddFile(data.Id, 10, FileName, CurrentUserId);
                            _ANP_FilesRepository.Add(ANP_Files);

                        }

                    }


                    #endregion


                    #region Log

                    Model.ANP_LOG Log = new Model.ANP_LOG
                    {
                        ANP_ApprovalNewProductsId_FK = data.Id,
                        Sys_ANPStausId_FK =11, // PLANEACION PROCESANDO
                        Hours = DifferenceHours(data.Id),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _ANP_LogRepository.Add(Log);
                    #endregion
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {

                throw;
            }

            ViewBag.Admin = Admin;
            ViewBag.AdminSC = AdminSC;
            ViewBag.Process = UserProcess;
            ViewBag.Returns = _IComboBox.GetDepartamentReturnANP(10);
           
            ViewBag.Action = "Process";
            ViewBag.ActionMenuUrl = "/ANP/ANP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            GetViewBags();
            return View("Create", vm);
        }
        public FileResult Download(int Id)
        {
            var file = _ANP_FilesRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            //string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", file.ANP.Folio.ToString(), file.Name);
            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", file.ANP.Folio.ToString(), "Files", file.Name); 

            byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);
            string fileName = file.Name;
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        public FileResult DownloadSample(int Id)
        {
            var file = _SampleApplicationFileRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sample", file.SampleApplication.Folio.ToString(), file.Name);

            byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);
            string fileName = file.Name;
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }



        #region RQ_PDF
        public ActionResult ANP_PDF(int Id)
        {
            ANP_PDFVM VM = new ANP_PDFVM();
            try
            {
                var RequestQuotation = _ANPRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (RequestQuotation == null)
                    return RedirectToAction("Index");
                VM = new ANP_PDFVM(RequestQuotation);
                VM.Img = false;
            }
            catch { return RedirectToAction("Index"); }

            var Builder = new PDFResult(this, "PDF_ANP", VM, false, "");
            return Builder.GetPdf();
        }

    
        #endregion



        #endregion


        #region Ajax

        public ActionResult GetANP(int ANPId)
        {
            try
            {
                var data = _ANPRepository.GetSingle(x => x.Id == ANPId);

                if (data == null)
                    return Json(0);
              
                ANPVM ANP = new ANPVM(data);



                return Json(ANP);
            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        public ActionResult GetInfoSC(int SampleId)
        {
            try
            {
                var SC_ID = _SampleApplicationRepository.GetSingle(x => x.Id == SampleId).RequestQuotationId_FK;

                var data = _RequestQuotationRepository.GetSingle(z => z.Id == SC_ID);
                if (data == null)
                    return Json(0);
                decimal? ExchangeRate = 1;
                var purchase = _RequestQuotationPurchasesRepository.GetSingle(x => x.RequestQuotationID_FK == SC_ID && x.ExchangeRate != null);
                if (purchase != null)
                    ExchangeRate = _RequestQuotationPurchasesRepository.GetSingle(x => x.RequestQuotationID_FK == SC_ID).ExchangeRate;
                RequestQuotationVM SC = new RequestQuotationVM(data, ExchangeRate);



                return Json(SC);
            }
            catch (Exception)
            {

                return Json(0); 
            }
          
        }

        public ActionResult GetInfoSample(int SampleId)
        {
            try
            {
                var Sample = _SampleApplicationRepository.GetSingle(x => x.Id == SampleId);

                if (Sample == null)
                    return Json(0);

              
                SampleApplicationVM SM = new SampleApplicationVM(Sample);



                return Json(SM);
            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        public ActionResult AuthorizeRejected(int Id, int Status, string Observation)
        {
            try
            {
                var Requestquotation = _ANPRepository.GetSingle(a => a.Id == Id);

                if (Requestquotation == null)
                    return Json(0);

                ANP_LOG Log = new ANP_LOG
                {
                    ANP_ApprovalNewProductsId_FK = Id,
                    Sys_ANPStausId_FK = Status,
                    Observation = Observation,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId
                };

                Requestquotation.Sys_ANPStausId_FK = Status;
                Requestquotation.Modified_Date = DateTime.Now;
                Requestquotation.Modified_User = CurrentUserId;

                _ANP_LogRepository.Add(Log);
                _unitOfWork.Commit();

                return Json(1);

            }
            catch { return Json(0); }
        }


        public ActionResult ReturnRequest(int Id, int returnStatus, int CauseRejectionId, string Observation)
        {
            try
            {
                var data = _ANPRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return Json(0);
                int statusId = 0;

                string DepartmentReject = "", DepartmentReturn = "";
                switch (data.Sys_ANPStausId_FK)
                {

                    case 4:
                    case 5:
                        DepartmentReject = Resource.Quality;
                        break;
                    case 6:
                    case 7:
                        DepartmentReject = Resource.Engineering;
                        break;
                    case 8:
                    case 9:
                        DepartmentReject = Resource.Production;
                        break;
                    case 10:
                    case 11:
                        DepartmentReject = Resource.Process;
                        break;
                }
                var IdPlanniung = _ANP_PlanningRepository.GetSingle(x => x.ANP_ApprovalNewProductsId_FK == Id).Id;
                switch (returnStatus)
                {
                     
                    case 2:
                        statusId = 2;
                        DepartmentReturn = Resource.Planning;
                       
                        _ANP_Planning_MachinesRepository.DeleteWhere(a=>a.ANP_PlanningId_FK== IdPlanniung);
                        _ANP_PlanningRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        _ANP_QualityRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        _ANP_EngineeringRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        _ANP_ProductionRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        break;
                    case 4:
                        statusId = 4;
                        DepartmentReturn = Resource.Quality;
                        _ANP_QualityRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        _ANP_EngineeringRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        _ANP_ProductionRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        break;
                    case 6:
                        statusId = 6;
                        DepartmentReturn = Resource.Engineering;
                        _ANP_EngineeringRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        _ANP_ProductionRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        break;
                    case 8:
                        statusId = 8;
                        _ANP_ProductionRepository.DeleteWhere(a => a.ANP_ApprovalNewProductsId_FK == Id);
                        break;

                    case 7:
                        statusId = 13;
                        break;
                }

                #region Delete Files
                FileStaus(returnStatus);
                var FilesToDelete = _ANP_FilesRepository.FindBy(a => a.ANP_ApprovalNewProductsId_FK == Id && _DepartmentDeleteFiles.Contains(a.Department)).ToList();
              
                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", data.Folio.ToString(), "Files"); 


                foreach (var item in FilesToDelete)
                {
                    string Path_fileName = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "ANP", data.Folio.ToString(), "Files", item.Name);
                    if (System.IO.File.Exists(Path_fileName))
                    {
                        System.IO.File.Delete(Path_fileName);
                        _ANP_FilesRepository.Delete(item);
                    }
                }

                #endregion

                //if (Result)
                //    _NotificationServices.NotificationReturn(folio, returnStatus);

                Model.ANP_LOG Log = new Model.ANP_LOG
                {
                    ANP_ApprovalNewProductsId_FK = data.Id,
                    Sys_ANPStausId_FK = statusId,
                    Hours = 0,
                    Observation = Observation,
                    CauseRejectionId_FK = CauseRejectionId,
                    DepartmentReject = DepartmentReject,
                    DepartmentReturn = DepartmentReturn,
                    Created_User = CurrentUserId,
                    Created_Date = DateTime.Now
                };

                data.Sys_ANPStausId_FK = statusId;
                data.Modified_Date = DateTime.Now;
                data.Modified_User = CurrentUserId;
                _ANPRepository.Edit(data);

                _ANP_LogRepository.Add(Log);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }


        }

        #endregion

        #region private

        private void GetViewBags()
        {

            ViewBag.Sample = _IComboBox.GetSamples();
            ViewBag.TypeDocument = _IComboBox.GetTypeDocumentApproval(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Status = CmbFilterDepartment;
            ViewBag.AuthorizationStatus = cmbAuthorizationStatus;
            ViewBag.CauseRejections = _IComboBox.GetReason(CurrentCompanyId, 3, true); ;
            ViewBag.TypePacking = _IComboBox.GetRQ_Packaging(CurrentCompanyId, true);
        }


        private IEnumerable<SelectListItem> CmbFilterDepartment
        {
            get
            {
                yield return new SelectListItem { Text = Resource.All, Value = "1" };
                yield return new SelectListItem { Text = Resource.Planning, Value = "2" };
                yield return new SelectListItem { Text = Resource.Quality, Value = "4" };
                yield return new SelectListItem { Text = Resource.Engineer, Value = "6" };
                yield return new SelectListItem { Text = Resource.Production, Value = "8" };
                yield return new SelectListItem { Text = Resource.Process, Value = "10" };
                yield return new SelectListItem { Text = Resource.Processing + " " + Resource.Authorization, Value = "12" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "14" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "15" };
            }
        }


        private int DifferenceHours(int Id)
        {
            var PreviousLog = _ANP_LogRepository
               .FindBy(a => a.ANP_ApprovalNewProductsId_FK == Id)
               .OrderByDescending(a => a.Id)
               .FirstOrDefault();

            if (PreviousLog != null)
            {
                TimeSpan DifferenceTime = DateTime.Now - PreviousLog.Created_Date;
                return (int)DifferenceTime.TotalHours;
            }

            return 0;
        }



        private IEnumerable<SelectListItem> cmbAuthorizationStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Authorize, Value = 10.ToString() };
                yield return new SelectListItem { Text = Resource.Reject, Value = 12.ToString() };
                yield return new SelectListItem { Text = Resource.NA, Value = 13.ToString() };
            }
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