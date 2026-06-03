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

namespace ITNS.ERP.Web.Areas.Service.Controllers
{
    public class FoliosController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Model.Folios> _FoliosRepository;
        private readonly IEntityBaseRepository<Model.Contract> _ContractRepository;
        private readonly IEntityBaseRepository<Model.Folios_File> _Folios_FileRepository;
        private readonly IEntityBaseRepository<Model.Folios_Comments> _Folios_CommentsRepository;
        private readonly IEntityBaseRepository<Model.AssignedTechnicians> _AssignedTechniciansRepository;
        private readonly IEntityBaseRepository<Model.Appoiment> _AppoimentRepository;
        private readonly IEntityBaseRepository<Model.Appoiment_Folios> _Appoiment_FoliosRepository;
        private readonly IEntityBaseRepository<Model.Folios_Log> _Folios_LogRepository;
        private readonly IEntityBaseRepository<Model.FoliosSubStatus> _FoliosSubStatusRepository;
        private readonly IEntityBaseRepository<Model.Folios_Log_Breathalyser> _Folios_Log_BreathalyserRepository;
        private readonly IEntityBaseRepository<Folios_Breathalyser> _Folios_BreathalysersRepository;
        private readonly IEntityBaseRepository<Model.User> _UserRepository;
        private readonly IEntityBaseRepository<Model.Technical> _TechnicalRepository;
        private readonly IEntityBaseRepository<Model.Folios_File_Support> _Folios_File_SupportRepository;
        private readonly IEntityBaseRepository<Model.Questions> _QuestionsRepository;
        private readonly IEntityBaseRepository<Model.Folios_Questions_Answer> _Folios_Questions_AnswerRepository;
        private readonly IEntityBaseRepository<Model.Folios_Diagnostics_Solution> _Folios_Diagnostics_SolutionRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Model.Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<Folios_SpareParts> _Folios_SparePartsRepository;

        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;

        #endregion

        #region Constructor 
        public FoliosController(IEntityBaseRepository<Model.Folios> FoliosRepository
          , IEntityBaseRepository<Model.Contract> ContractRepository
          , IEntityBaseRepository<Model.Folios_File> Folios_FileRepository
          , IEntityBaseRepository<Model.Folios_Comments> Folios_CommentsRepository
          , IEntityBaseRepository<Model.Folios_Log_Breathalyser> Folios_Log_BreathalyserRepository
          , IEntityBaseRepository<Model.AssignedTechnicians> AssignedTechniciansRepository
          , IEntityBaseRepository<Model.Appoiment> AppoimentRepository
          , IEntityBaseRepository<Model.Appoiment_Folios> Appoiment_FoliosRepository
          , IEntityBaseRepository<Model.Folios_Log> Folios_LogRepository
          , IEntityBaseRepository<Model.FoliosSubStatus> FoliosSubStatusRepository
          , IEntityBaseRepository<Model.User> UserRepository
          , IEntityBaseRepository<Model.Technical> TechnicalRepository
          , IEntityBaseRepository<Model.Folios_File_Support> Folios_File_SupportRepository
          , IEntityBaseRepository<Model.Questions> QuestionsRepository
          , IEntityBaseRepository<Model.Folios_Questions_Answer> Folios_Questions_AnswerRepository
          , IEntityBaseRepository<Model.Folios_Diagnostics_Solution> Folios_Diagnostics_SolutionRepository
          , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
          , IEntityBaseRepository<Model.Warehouse> WarehouseRepository
          , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
          , IEntityBaseRepository<Folios_Breathalyser> Folios_BreathalysersRepository
          , IEntityBaseRepository<Sale> SaleRepository
          , IEntityBaseRepository<Folios_SpareParts> Folios_SparePartsRepository
          , INotificationServices NotificationServices
          , IComboBox IComboBox, IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _FoliosRepository = FoliosRepository;
            _ContractRepository = ContractRepository;
            _Folios_FileRepository = Folios_FileRepository;
            _Folios_CommentsRepository = Folios_CommentsRepository;
            _Folios_Log_BreathalyserRepository = Folios_Log_BreathalyserRepository;
            _AssignedTechniciansRepository = AssignedTechniciansRepository;
            _AppoimentRepository = AppoimentRepository;
            _Appoiment_FoliosRepository = Appoiment_FoliosRepository;
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices;
            _Folios_LogRepository = Folios_LogRepository;
            _FoliosSubStatusRepository = FoliosSubStatusRepository;
            _UserRepository = UserRepository;
            _TechnicalRepository = TechnicalRepository;
            _Folios_File_SupportRepository = Folios_File_SupportRepository;
            _QuestionsRepository = QuestionsRepository;
            _Folios_Diagnostics_SolutionRepository = Folios_Diagnostics_SolutionRepository;
            _Folios_Questions_AnswerRepository = Folios_Questions_AnswerRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _WarehouseRepository = WarehouseRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Folios_BreathalysersRepository = Folios_BreathalysersRepository;
            _SaleRepository = SaleRepository;
            _Folios_SparePartsRepository = Folios_SparePartsRepository;


        }
        #endregion

        #region Actions
        // GET: Service/Folios
        public ActionResult Index()
        {

            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            ViewBag.HD_Alcoholimetro = User.IsInRole("Hd_Alcoholímetro") || User.IsInRole("Admin");



            //ViewBag.AppoimentStatus = _IComboBox.GetAppoimentStatus();
            ICollection<FoliosVM> Result = new List<FoliosVM>();
            try
            {


                DateTime DateStart = DateTime.Now.AddDays(-120);
                DateTime DateEnd = DateTime.Now;

                var FoliosData = _FoliosRepository.GetFolios(DateStart, DateEnd, CurrentUserId, null, null, null, null, null, CurrentCompanyId, null, null, null);
                foreach (var item in FoliosData.OrderByDescending(x=>x.Created_Date))
                    Result.Add(new FoliosVM(item, CurrentUserId));
            }
            catch { }
            ViewBag.Channel = _IComboBox.GetChannel(CurrentCompanyId, true);
            ViewBag.TypeService = _IComboBox.GetTypeServices(CurrentCompanyId, true);
            ViewBag.FoliosStatus = _IComboBox.GetFoliosStatus();
            ViewBag.Technical = _IComboBox.GetTechnicalForOffice(null, CurrentCompanyId);
            ViewBag.Office = _IComboBox.GetServicesOffice(CurrentCompanyId, true,false);

            ViewBag.ResponsibleDepartment = GetResponsibleDepartment;

            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Detail";



            return View(Result);
        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Folio, string Serie, int? FoliosStatus, int? Channel, int? TypeService, int? Office, int? Technical, ResponsibleDepartment? Department)
        {
            ICollection<FoliosVM> Result = new List<FoliosVM>();
            try
            {

                ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
                ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
                ViewBag.HD_Alcoholimetro = User.IsInRole("Hd_Alcoholímetro") || User.IsInRole("Admin");

                foreach (var item in _FoliosRepository.GetFolios(DateStart, DateEnd, CurrentUserId, Folio, FoliosStatus, Channel, TypeService, Office, CurrentCompanyId, Technical, Serie, Department))
                    Result.Add(new FoliosVM(item, CurrentUserId));
            }
            catch { }

            ViewBag.Channel = _IComboBox.GetChannel(CurrentCompanyId, true);
            //ViewBag.AppoimentStatus = _IComboBox.GetAppoimentStatus();
            ViewBag.TypeService = _IComboBox.GetTypeServices(CurrentCompanyId, true);
            ViewBag.FoliosStatus = _IComboBox.GetFoliosStatus();
            ViewBag.Office = _IComboBox.GetServicesOffice(CurrentCompanyId, true,false);
          
            ViewBag.Technical = _IComboBox.GetTechnicalForOffice(null, CurrentCompanyId);
            ViewBag.ResponsibleDepartment = GetResponsibleDepartment;
            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(Result);
        }
        public ActionResult Create()
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            ViewBag.HD_Alcoholimetro = User.IsInRole("Hd_Alcoholímetro") || User.IsInRole("Admin");
            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.Create + " Help Desk ";
            ViewBag.Action = "Create";

            GetViewBags();
            return View(new FoliosVM());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FoliosVM vm)
        {

            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            ViewBag.HD_Alcoholimetro = User.IsInRole("Hd_Alcoholímetro") || User.IsInRole("Admin");

            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Write";
            try
            {
                if (ModelState.IsValid)
                {
                    int Folio = _FoliosRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    Model.Folios NewFolio = new Model.Folios();
                    NewFolio.UpdateFolio(vm, Folio, CurrentUserId, CurrentCompanyId, true);

                    _FoliosRepository.Add(NewFolio);
                    _unitOfWork.Commit();
                    if (vm.Folio_Files != null && vm.Folio_Files.Count > 0)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Service", "Folios", Folio.ToString(), "Files");
                        Directory.CreateDirectory(pathString);
                        foreach (var _File in vm.Folio_Files)
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            Folios_File folios_File = new Folios_File();
                            folios_File.AddFolioFile(NewFolio.Id, FileName, physicalPath, _File.Comment, CurrentUserId);
                            _Folios_FileRepository.Add(folios_File);
                        }
                    }

                    List<Folios_LogBreathalyserVM> Lst_LogBreathalysers = new List<Folios_LogBreathalyserVM>();
                    if (vm.ResponsibleDepartment == ResponsibleDepartment.Alcoholimetros)
                    {
                        if (NewFolio.Folios_Breathalyser.Any())
                        {

                            foreach (var _Breathalyser in NewFolio.Folios_Breathalyser)
                            {

                                Lst_LogBreathalysers.Add(new Folios_LogBreathalyserVM()
                                {
                                    EntryStatus = null,
                                    Folio_BreathalyserId = _Breathalyser.Id,
                                    ExitStatus = _Breathalyser.Status,
                                    
                                    

                                });
                            }
                        }
                    }

                    Folios_Log newLog = new Folios_Log();
                    newLog.AddLog(new Folios_LogVM()
                    {
                        FolioId = NewFolio.Id,
                        SubStatusId = NewFolio.SubEstatusId_Fk.Value,
                        Comment = "FOLIO GENERADO",
                        Lst_LogBreathalyserVM = Lst_LogBreathalysers,
                        AverageTime=0
                    }, CurrentUserId);


                    _Folios_LogRepository.Add(newLog);
                   
                    _unitOfWork.Commit();
                    _NotificationServices.SuccessfulNotification(NewFolio.Id);
                    return RedirectToAction("Index");
                }

            }
            //catch (Exception e)
            //{

            //    Console.WriteLine("Se produjo un error: {0}", e.Message);
            //    if (e.InnerException != null)
            //    {
            //        Console.WriteLine("Excepción interna: {0}", e.InnerException.Message);
            //    }
            //}
            catch (DbEntityValidationException dbEx)
            {
                var sb = new StringBuilder();
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        sb.AppendLine(string.Format("Property: {0} Error: {1}",
                        validationError.PropertyName, validationError.ErrorMessage));
                        string xxx = string.Format("{0} {1}", validationError.PropertyName, validationError.ErrorMessage);
                        ModelState.AddModelError("", xxx);
                    }
                }
                //throw new Exception(sb.ToString(), dbEx);
            }
            ViewBag.Title = Resource.Create + " Help Desk ";




            ViewBag.Action = "Create";





            GetViewBags();
            vm.Folio_Files = new List<Folios_FileVM>();
            return View("Create", vm);
        }
        public ActionResult Edit(int Id)
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            ViewBag.HD_Alcoholimetro = User.IsInRole("Hd_Alcoholímetro") || User.IsInRole("Admin");
            var updateFoliosRepository = _FoliosRepository.FindBy(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId)
                                                          .Include(a => a.Folios_Log)
                                                          .Include(a => a.Folios_Log
                                                          .Select(b => b.Folios_Log_Breathalyser
                                                          .Select(c => c.Folios_Breathalyser))
                                                          ).FirstOrDefault();

            if (updateFoliosRepository == null)
                return RedirectToAction("Index");


            FoliosVM Model = new FoliosVM(updateFoliosRepository, CurrentUserId);



            ViewBag.questions = _QuestionsRepository.GetAll().ToList();
            ViewBag.cantidadDePreguntas = _QuestionsRepository.GetAll().Count();



            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Action = "Edit";
            ViewBag.Title = Resource.Edit + " Help Desk " + Model.Prefix;
            GetViewBags();
            return View("Create", Model);


        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(FoliosVM vm)
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            ViewBag.HD_Alcoholimetro = User.IsInRole("Hd_Alcoholímetro") || User.IsInRole("Admin");
            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var FolioToUpdateData = _FoliosRepository.GetSingle(a => a.Id == vm.Id && a.CompanyId_FK == CurrentCompanyId);
                if (FolioToUpdateData == null)
                    return RedirectToAction("Index");



                if (ModelState.IsValid)
                {

                    FolioToUpdateData.UpdateFolio(vm, null, CurrentUserId, CurrentCompanyId, false);



                    if (vm.FileSupport != null && vm.FileSupport.Count > 0)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Service", "Folios", FolioToUpdateData.Folio.ToString(), "Files Soporte");
                        if (!System.IO.Directory.Exists(pathString))
                            Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.FileSupport)
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            Folios_File_Support folios_File_Support = new Folios_File_Support();
                            folios_File_Support.AddFolioFile(FolioToUpdateData.Id, FileName, physicalPath, _File.Comment, CurrentUserId,false);
                            _Folios_File_SupportRepository.Add(folios_File_Support);
                        }
                    }


                    if (vm.Folio_Files != null && vm.Folio_Files.Count > 0)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Service", "Folios", FolioToUpdateData.Folio.ToString(), "Files");
                        if (!System.IO.Directory.Exists(pathString))
                            Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.Folio_Files.Where(a => a.File != null))
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            Folios_File folios_File = new Folios_File();
                            folios_File.AddFolioFile(FolioToUpdateData.Id, FileName, physicalPath, _File.Comment, CurrentUserId);
                            _Folios_FileRepository.Add(folios_File);
                        }
                    }

                    bool log = _Folios_File_SupportRepository.FindBy(x => x.FolioId_FK == vm.Id).Any();




                    #region Update Breathalysers
                    List<Folios_LogBreathalyserVM> Lst_LogBreathalysers = new List<Folios_LogBreathalyserVM>();
                    if (vm.ResponsibleDepartment == ResponsibleDepartment.Alcoholimetros)
                    {
                        if (vm.Lst_Breathalysers.Any())
                        {
                            List<int> statusInvalid = new List<int>
                        {
                           1,2,5
                        };

                            if (vm.Lst_Breathalysers.Any(a => statusInvalid.Contains(a.Status)))
                            {
                                FolioToUpdateData.SubEstatusId_Fk = 10;//En atencion
                                FolioToUpdateData.EstatusId_Fk = 4;//En atencion
                            }
                            else
                            {
                                FolioToUpdateData.SubEstatusId_Fk = 19;//En atencion
                                FolioToUpdateData.EstatusId_Fk = 7;//En atencion
                            }

                            _FoliosRepository.Edit(FolioToUpdateData);

                            foreach (var BItem in vm.Lst_Breathalysers.Where(a => a.Id != null))
                            {
                                var Breathalysers = _Folios_BreathalysersRepository.GetSingle(a => a.Id == BItem.Id);
                                Breathalysers.Comments = BItem.Comments;
                                var initialStatus = Breathalysers.Status;
                                if (Breathalysers == null)
                                    continue;

                                if (Breathalysers.Status == (BreathalyzerStatus)BItem.Status)
                                    continue;

                                Breathalysers.Status = (BreathalyzerStatus)BItem.Status;
                                _Folios_BreathalysersRepository.Edit(Breathalysers);

                                Lst_LogBreathalysers.Add(new Folios_LogBreathalyserVM()
                                {
                                    EntryStatus = initialStatus,
                                    Folio_BreathalyserId = Breathalysers.Id,
                                    ExitStatus = (BreathalyzerStatus)BItem.Status,

                                });



                            }


                        }
                    }

                    #endregion

                    DateTime StartDate = FolioToUpdateData.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                    decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                    Folios_Log newLog = new Folios_Log();
                    newLog.AddLog(new Folios_LogVM()
                    {
                        FolioId = FolioToUpdateData.Id,
                        SubStatusId = FolioToUpdateData.SubEstatusId_Fk.Value,
                        Comment = "Actualización",
                        Lst_LogBreathalyserVM = Lst_LogBreathalysers,
                        AverageTime=AverageTime
                    }, CurrentUserId);


                    _Folios_LogRepository.Add(newLog);
                    _unitOfWork.Commit();

                    //if (vm.ResponsibleDepartment == ResponsibleDepartment.Alcoholimetros)
                    //{
                    //    List<BreathalyzerStatus> statusInvalid = new List<BreathalyzerStatus>
                    //    {
                    //        BreathalyzerStatus.Recibido,
                    //        BreathalyzerStatus.Calibracion,
                    //        BreathalyzerStatus.Detenido
                    //    };

                    //    var FolioData= _FoliosRepository.GetSingle(a=>a.Id== vm.Id);


                    //    if (!FolioData.Folios_Breathalyser.Any(a=>statusInvalid.Contains(a.Status)))
                    //    {
                    //        FolioData.EstatusId_Fk = 7;
                    //        FolioData.SubEstatusId_Fk = 19;
                    //        _FoliosRepository.Edit(FolioData);
                    //        _unitOfWork.Commit();
                    //    }

                    //}

                    return RedirectToAction("Index");



                }

            }
            catch (Exception e)
            {
                Console.WriteLine("Se produjo un error: {0}", e.Message);
                if (e.InnerException != null)
                {
                    Console.WriteLine("Excepción interna: {0}", e.InnerException.Message);
                }
            }

            var RecFoliosRepository = _FoliosRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
            vm = new FoliosVM(RecFoliosRepository, CurrentUserId);
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " Help Desk " + vm.Prefix;
            ViewBag.Action = "Edit";

            GetViewBags();







            return View("Create", vm);


        }
        public ActionResult Detail(int Id)
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            ViewBag.HD_Alcoholimetro = User.IsInRole("Hd_Alcoholímetro") || User.IsInRole("Admin");
            ViewBag.Action = "Detail";
            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ViewBag.questions = _QuestionsRepository.GetAll().ToList();
            ViewBag.cantidadDePreguntas = _QuestionsRepository.GetAll().Count();
            FoliosVM FVM = new FoliosVM();
            try
            {

                var FolioData = _FoliosRepository.FindBy(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId)
                                              .Include(a => a.Folios_Log)
                                              .Include(a => a.Folios_Log
                                              .Select(b => b.Folios_Log_Breathalyser
                                              .Select(c => c.Folios_Breathalyser))
                                              ).FirstOrDefault();
                if (FolioData == null)
                    return RedirectToAction("Index");

                FVM = new FoliosVM(FolioData, CurrentUserId);
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.Title = Resource.Detail + " Help Desk " + FVM.Prefix;


            GetViewBags();
            return View("Create", FVM);
        }

        public ActionResult AnswerQuestionnaire(int Id)
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            var folioData = _FoliosRepository.GetSingle(a => a.Id == Id &&
                                                                          a.CompanyId_FK == CurrentCompanyId &&
                                                                          a.SubEstatusId_Fk == 17//resuelto
                                                                          );

            if (folioData == null)
                return RedirectToAction("Index");

            if (folioData.Folio_Questions_Answer.Any())
                return RedirectToAction("Index");


            FoliosVM Model = new FoliosVM(folioData, CurrentUserId);

            //if (Model.Lst_Answers.Any())
            //    return RedirectToAction("Index");
            var _Questions = _QuestionsRepository.FindBy(a => a.Active).ToList();

            if (_Questions == null)
                return RedirectToAction("Index");
            var lstQuestion = new List<Folio_Questions_AnswerVM>();
            _Questions.ForEach(q => lstQuestion.Add(new Folio_Questions_AnswerVM(q)));

            Model.Lst_Answers = lstQuestion;


            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Action = "AnswerQuestionnaire";
            ViewBag.Title = Resource.Edit + " Help Desk " + Model.Prefix;
            GetViewBags();
            return View("Create", Model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AnswerQuestionnaire(FoliosVM vm)
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            try
            {
                var updateFolio = _FoliosRepository.GetSingle(a => a.Id == vm.Id && a.CompanyId_FK == CurrentCompanyId);

                if (updateFolio == null)
                    return RedirectToAction("Index");

                if (updateFolio.Folio_Questions_Answer.Any())
                    ModelState.AddModelError("", "El cuestionario ya fue contestado");

                if (ModelState.IsValid)
                {
                    if (vm.Lst_Answers != null)
                    {
                        ICollection<Folios_Questions_Answer> lstAnswers = new List<Folios_Questions_Answer>();
                        foreach (var answr in vm.Lst_Answers)
                        {
                            var NewQuestion = new Folios_Questions_Answer()
                            {
                                Answer = string.Format("{0}", answr.Answer),
                                Question = answr.Question,
                                TypeAnswer = answr.TypeAnswer,
                                QuestionId_Fk = answr.QuestionId.Value,
                                FolioId_FK = vm.Id.Value,

                            };

                            _Folios_Questions_AnswerRepository.Add(NewQuestion);
                        }
                        updateFolio.EstatusId_Fk = 6;
                        updateFolio.SubEstatusId_Fk = 18;

                        DateTime StartDate = updateFolio.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                        decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                        Folios_Log newLog = new Folios_Log();
                        newLog.AddLog(new Folios_LogVM()
                        {
                            FolioId = updateFolio.Id,
                            SubStatusId = updateFolio.SubEstatusId_Fk.Value,
                            Comment = "FOLIO EN EVALUACIÓN",
                            AverageTime = AverageTime
                        }, CurrentUserId); ;
                        _Folios_LogRepository.Add(newLog);

                        var appointmentFolio = _Appoiment_FoliosRepository.GetSingle(x => x.FoliosId_Fk == vm.Id && x.Appoiment.AppoimentStatusId_Fk == 3);
                        appointmentFolio.Appoiment.AppoimentStatusId_Fk = 4;
                        _Appoiment_FoliosRepository.Edit(appointmentFolio);

                    }
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {

                throw;
            }

            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Action = "AnswerQuestionnaire";
            ViewBag.Title = Resource.Questionnaire + " Help Desk ";
            GetViewBags();
            return View("Create", vm);
        }
        public ActionResult Support(int Id)
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            var FolioData = _FoliosRepository.GetSingle(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId);



            if (FolioData == null)
                return RedirectToAction("Index");



            FoliosVM Model = new FoliosVM(FolioData, CurrentUserId);

            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Action = "Support";
            ViewBag.Title = Resource.Edit + " Help Desk " + Model.Prefix;
            GetViewBags();
            return View("Create", Model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Support(FoliosVM vm)
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ViewBag.HD_Tecnico = User.IsInRole("Hd_Tecnico") || User.IsInRole("Admin");
            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var FolioToUpdateData = _FoliosRepository.GetSingle(a => a.Id == vm.Id && a.CompanyId_FK == CurrentCompanyId);
                if (FolioToUpdateData == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    if (vm.Unfinished)
                    {
                        FolioToUpdateData.EstatusId_Fk = 1;
                        FolioToUpdateData.SubEstatusId_Fk = 1;
                        //se cierra la cita
                       var AppoimentData= FolioToUpdateData.Appoiment_Folios.Where(a => a.Appoiment.AppoimentStatusId_Fk == 3).FirstOrDefault();
                        AppoimentData.Appoiment.AppoimentStatusId_Fk = 5;
                        _Appoiment_FoliosRepository.Edit(AppoimentData);

                       var FolioTecnicals= FolioToUpdateData.AssignedTechnicians.Where(a=>a.AppoimentId_Fk== AppoimentData.Id).ToList();

                        foreach (var atech in FolioTecnicals)
                        {
                            atech.StatusId_Fk = 4;
                            atech.Comment = "NO SE FINALIZÓ LA CITA";
                            _AssignedTechniciansRepository.Edit(atech);

                        }

                        DateTime StartDate = FolioToUpdateData.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                        decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                        Folios_Log newLog = new Folios_Log();
                        newLog.AddLog(new Folios_LogVM()
                        {
                            FolioId = FolioToUpdateData.Id,
                            SubStatusId = FolioToUpdateData.SubEstatusId_Fk.Value,
                            Comment = "NO SE FINALIZO LA CITA, SE ABRE PARA REASIGNAR",
                            AverageTime= AverageTime,
                        }, CurrentUserId);

                        _Folios_LogRepository.Add(newLog);
                    }


                    var saleOrderIds = vm.LstSpareParts.Select(x => x.SO_Id).ToList();

                    _Folios_SparePartsRepository.DeleteWhere(w => saleOrderIds.Contains( w.SaleOrderId_FK));
                    FolioToUpdateData.UpdateFolio(vm, null, CurrentUserId, CurrentCompanyId, false);

                    if (vm.FileSupport != null && vm.FileSupport.Count > 0)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Service", "Folios", FolioToUpdateData.Folio.ToString(), "Files Soporte");
                        if (!System.IO.Directory.Exists(pathString))
                            Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.FileSupport)
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            Folios_File_Support folios_File_Support = new Folios_File_Support();
                            folios_File_Support.AddFolioFile(FolioToUpdateData.Id, FileName, physicalPath, _File.Comment, CurrentUserId,vm.Unfinished);
                            _Folios_File_SupportRepository.Add(folios_File_Support);
                        }
                    }


                    if (vm.Folio_Files != null && vm.Folio_Files.Count > 0)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Service", "Folios", FolioToUpdateData.Folio.ToString(), "Files");
                        if (!System.IO.Directory.Exists(pathString))
                            Directory.CreateDirectory(pathString);

                        foreach (var _File in vm.Folio_Files.Where(a => a.File != null))
                        {
                            if (_File == null || _File.File == null)
                                continue;

                            string FileName = Path.GetFileName(_File.File.FileName);
                            var physicalPath = Path.Combine(pathString, FileName);
                            _File.File.SaveAs(physicalPath);

                            Folios_File folios_File = new Folios_File();
                            folios_File.AddFolioFile(FolioToUpdateData.Id, FileName, physicalPath, _File.Comment, CurrentUserId);
                            _Folios_FileRepository.Add(folios_File);
                        }
                    }
                    
                    if (vm.FileSupport.Count > 1 && !vm.Unfinished)
                    {



                        FolioToUpdateData.EstatusId_Fk = 5;
                        FolioToUpdateData.SubEstatusId_Fk = 17;
                        DateTime StartDate = FolioToUpdateData.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                        decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                        Folios_Log newLog = new Folios_Log();
                        newLog.AddLog(new Folios_LogVM()
                        {
                            FolioId = FolioToUpdateData.Id,
                            SubStatusId = FolioToUpdateData.SubEstatusId_Fk.Value,
                            Comment = "FOLIO RESUELTO",
                            AverageTime = AverageTime,
                        }, CurrentUserId);
                        _Folios_LogRepository.Add(newLog);


                    }
                    else
                    {
                        //FolioToUpdateData.EstatusId_Fk = 5;
                        FolioToUpdateData.SubEstatusId_Fk = 11;
                        DateTime StartDate = FolioToUpdateData.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                        decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                        Folios_Log newLog = new Folios_Log();
                        newLog.AddLog(new Folios_LogVM()
                        {
                            FolioId = FolioToUpdateData.Id,
                            SubStatusId = FolioToUpdateData.SubEstatusId_Fk.Value,
                            Comment = "Refacciones",
                            AverageTime = AverageTime,
                        }, CurrentUserId);
                        _Folios_LogRepository.Add(newLog);
                    }

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            
            ViewBag.Title = Resource.Edit + " Help Desk " + vm.Prefix;
            ViewBag.Action = "Support";

            GetViewBags();
            return View("Create", vm);


        }

        public ActionResult DownloadFiles(int Id)
        {

            try
            {
                var FileData = _Folios_FileRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (FileData == null)
                    return null;
                string fullPath = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Service", "Folios", FileData.Folios.Folio.ToString(), "Files", FileData.Name); ;
                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FileData.Name);
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        public ActionResult DownloadFilesSupport(int Id)
        {

            try
            {
                var FileData = _Folios_File_SupportRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (FileData == null)
                    return null;

                string fullPath = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Service", "Folios", FileData.Folios.Folio.ToString(), "Files Soporte", FileData.Name); ;
                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FileData.Name);
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult Clone(int Id)
        {
            bool Admin = User.IsInRole("Admin");
            ViewBag.Folios_Admin = User.IsInRole("Admin");



            FoliosVM vmf = new FoliosVM();
            ViewBag.ActionMenuUrl = "/Service/Folios/Index";
            try
            {
                //var folio = _FoliosRepository.FindBy(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                var folio = _FoliosRepository.FindBy(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId)
                                                        .Include(a => a.Folios_Log)
                                                        .Include(a => a.Folios_Log
                                                        .Select(b => b.Folios_Log_Breathalyser
                                                        .Select(c => c.Folios_Breathalyser))
                                                        ).FirstOrDefault();

                if (folio == null)
                    return RedirectToAction("Index");

                vmf = new FoliosVM(folio, CurrentUserId)
                {
                    Folio = null
                };

            }
            catch (Exception)
            {

                return RedirectToAction("Index");
            }

            ViewBag.Title = Resource.Clone + " Help-Desk" ;
            ViewBag.Action = "Create";
            ViewBag.Clone = true;

            ViewBag.Channel = _IComboBox.GetChannel(CurrentCompanyId, true);
            ViewBag.TypeService = _IComboBox.GetTypeServices(CurrentCompanyId, true);
            ViewBag.FoliosStatus = _IComboBox.GetFoliosStatus();
            ViewBag.Office = _IComboBox.GetServicesOffice(CurrentCompanyId, true,false);
            ViewBag.ResponsibleDepartment = GetResponsibleDepartment;
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Roles = _IComboBox.GetRoles();

            return View("Create", vmf);
        }
        public ActionResult CreateAppoiment(AppoimentVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    Model.Appoiment NewAppoiment = new Model.Appoiment();
                    NewAppoiment.UpdateAppoiment(vm, CurrentUserId, CurrentCompanyId, true);

                    //_AppoimentRepository.Add(NewFolio);
                    _unitOfWork.Commit();


                    return RedirectToAction("Index");
                }

            }
            catch (Exception e)
            {

                Console.WriteLine("Se produjo un error: {0}", e.Message);
                if (e.InnerException != null)
                {
                    Console.WriteLine("Excepción interna: {0}", e.InnerException.Message);
                }
            }
            return View("Create", vm);
        }

        public List<Folios_LogVM> GetLog(int Id)
        {
            List<Folios_LogVM> LogVM = new List<Folios_LogVM>();
            var viewLog = _Folios_LogRepository.FindBy(x => x.FolioId_FK == Id);
            try
            {
                foreach (var item in viewLog)
                    LogVM.Add(new Folios_LogVM(item));

                return LogVM;

            }
            catch (Exception e)
            {
                return new List<Folios_LogVM>();
            }
        }

        #endregion

        #region Ajax

        public ActionResult GetInfoNoSerie(string Serie, int CustomerId)
        {
            try
            {
                if (string.IsNullOrEmpty(Serie) || CustomerId == 0)
                    return Json(0);

                var dataWarehouse = _WarehouseRepository.FindBy(a => a.IsABreathalyzer).Select(a => a.Id).ToList();

                if (dataWarehouse == null || dataWarehouse.Count() == 0)
                    return Json(1);

                var DataSerie = _Warehouse_LotItemRepository.GetSingle(a =>
                                                                         a.NoSerie == Serie &&
                                                                         dataWarehouse.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)
                                                                       );
                if (DataSerie == null)
                    return Json(2);

                var _Warehouse = DataSerie.Warehouse_Lot.WarehouseItem.Warehouse;
                var _Item = DataSerie.Warehouse_Lot.WarehouseItem;
                return Json(new { DataSerie.Id, _Warehouse.Code, Model = _Item.Article.Code, _Item.Article.Name });

            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult GetInfoListSeries(string Series, int CustomerId)
        {
            try
            {
                if (string.IsNullOrEmpty(Series) || CustomerId == 0)
                    return Json(0);
                List<string> lstSeries = new List<string>();

                Series = Series.Replace(" ", "");

                if (Series.Contains(','))
                    lstSeries = Series.Split(',').ToList();
                else
                    lstSeries = Series.Split(';').ToList();

                if (lstSeries.Count() == 0)
                    return Json(0);

                var SeriesDuplicates = lstSeries.GroupBy(item => item).SelectMany(grp => grp.Skip(1)).ToList();


                var dataWarehouse = _WarehouseRepository.FindBy(a => a.IsABreathalyzer==true && a.Cat_CompanyId_FK==CurrentCompanyId&&a.Active).Select(a => a.Id).ToList();

                if (dataWarehouse == null || dataWarehouse.Count() == 0)
                    return Json(1);



                List<Warehouse_LotItem> DataSerie = _Warehouse_LotItemRepository.FindBy(a =>
                                                                        a.Warehouse_Lot.WarehouseItem.Warehouse.IsABreathalyzer &&
                                                                        lstSeries.Contains(a.NoSerie) 
                                                                       ).ToList();
                if (DataSerie == null || DataSerie.Count()==0)
                    return Json(2);

                var listSeries = new List<object>();
                foreach (var item in DataSerie)
                {
                    var _Warehouse = item.Warehouse_Lot.WarehouseItem.Warehouse;
                    var _Item = item.Warehouse_Lot.WarehouseItem;
                    listSeries.Add(
                        new
                        {
                            WarehouseLotId = item.Id,
                            item.NoSerie,
                            Model = _Item.Article.Code,
                            Warehouse = _Warehouse.Code,
                            _Item.Article.Name,
                            Duplicate=false,
                            NoFound=false
                        });
                }
                if(DataSerie.Count != lstSeries.Count)
                {
                    lstSeries.Except(DataSerie.Select(a => a.NoSerie)).ToList().ForEach(nofound=>listSeries.Add(new
                    {
                        WarehouseLotId = 0,
                        NoSerie=nofound,
                        Model = "",
                        Warehouse = "",
                        Name="",
                        Duplicate = SeriesDuplicates.Any(a=>a==nofound),
                        NoFound = true
                    }));

                }

                if (SeriesDuplicates.Count > 0)
                {
                    SeriesDuplicates.ForEach(serieDuplicate => listSeries.Add(new {
                        WarehouseLotId = 0,
                        NoSerie= serieDuplicate,
                        Model = "",
                        Warehouse = "",
                        Name="",
                        Duplicate = true,
                        NoFound = false
                    }));
                }


                return Json(listSeries);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult GetInfoOnlyFolio(int Id)
        {
            try
            {
                var folio = _FoliosRepository.GetSingle(x => x.Id == Id);
                if (folio == null)
                    return Json(0);

                FoliosVM f = new FoliosVM(folio, CurrentUserId);
                return Json(f);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }
        public ActionResult GetInfoContract(string NoSerie)
        {
            try
            {


                var contrato = _ContractRepository
                .GetAll() // Obtener todos los contratos
                .SelectMany(c => c.Contract_Series) // Seleccionar todas las series de contratos en una unica secuencia
                .FirstOrDefault(cs => cs.Warehouse_LotItem != null && cs.Warehouse_LotItem.NoSerie == NoSerie);


                if (contrato == null)
                    return Json(0);

                Contract_SeriesVM cm = new Contract_SeriesVM(contrato);

                return Json(cm);

            }
            catch (Exception)
            {

                return Json(0);
            }
        }
        public ActionResult ClosedFolio(int Id, string Comment)
        {
            var folio = _FoliosRepository.GetSingle(a => a.Id == Id);

            if (folio != null)
            {
                folio.EstatusId_Fk = 7;
                folio.SubEstatusId_Fk = 19;

                _FoliosRepository.Edit(folio);
                // _unitOfWork.Commit();

                //se agrega el comentario de cierre a la table
                Folios_Comments cancelComment = new Folios_Comments
                {
                    FolioId_FK = Id,
                    Date = DateTime.Now,
                    UserId_Fk = CurrentUserId,
                    Comment = Comment,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId
                };
                _Folios_CommentsRepository.Add(cancelComment);
                // _unitOfWork.Commit();
                var appointmentFolio = _Appoiment_FoliosRepository.GetSingle(x => x.FoliosId_Fk == Id && x.Appoiment.AppoimentStatusId_Fk == 4);
                appointmentFolio.Appoiment.AppoimentStatusId_Fk = 5;
                _Appoiment_FoliosRepository.Edit(appointmentFolio);

                //Generar metodo para hacer menos codigo aquí 


                DateTime StartDate = folio.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);


                Folios_Log newLog = new Folios_Log();
                newLog.AddLog(new Folios_LogVM()
                {
                    FolioId = folio.Id,
                    SubStatusId = folio.SubEstatusId_Fk.Value,
                    Comment = "FOLIO CERRADO",
                    AverageTime=AverageTime,
                }, CurrentUserId);

                _Folios_LogRepository.Add(newLog);
                _unitOfWork.Commit();

            }

            return RedirectToAction("Index");

        }

        public ActionResult DeleteFile(List<int> fileDelete)
        {
            if (fileDelete != null && fileDelete.Count > 0)
            {
                foreach (var fileId in fileDelete)
                {
                    var fileToDelete = _Folios_FileRepository.GetSingle(a => a.Id == fileId);
                    if (fileToDelete != null)
                    {

                        // Eliminar el archivo físico si es necesario
                        //if (System.IO.File.Exists(fileToDelete.URL))
                        //{
                        //    System.IO.File.Delete(fileToDelete.URL);
                        //}

                        // Eliminar el registro de la base de datos
                        _Folios_FileRepository.Delete(fileToDelete);
                        _unitOfWork.Commit();
                    }
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetTechnicalbyOffice(int OfficeId)
        {
            return Json(_IComboBox.GetTechnicalForOffice(OfficeId, CurrentCompanyId));
        }

        public ActionResult getOffices(bool Breathalyser)
        {
            return Json(_IComboBox.GetServicesOffice(CurrentCompanyId, true, Breathalyser));
        }




        public ActionResult GetTechnicalForFolio(int id)
        {
            try
            {
                ICollection<TechnicalAssigendVM> Result = new List<TechnicalAssigendVM>();
                var Tech = _AssignedTechniciansRepository.FindBy(a => a.FolioId_Fk == id);
                if (Tech == null)
                    return Json(0);
                foreach (var item in Tech)
                    Result.Add(new TechnicalAssigendVM(item));
                return Json(Result);
            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        public ActionResult SaveTecnicalFolio(int FolioId, int TechincalId, string Comment)
        {
            if (ModelState.IsValid)
            {
                //var folio= _FoliosRepository.
                var Folio = _FoliosRepository.GetSingle(a => a.Id == FolioId);

                AssignedTechnicians newAssignment = new AssignedTechnicians();
                newAssignment.FolioId_Fk = FolioId;
                newAssignment.TechnicalId_Fk = TechincalId;
                newAssignment.StatusId_Fk = 1;
                newAssignment.Comment = Comment;
                newAssignment.Created_User = CurrentUserId;
                newAssignment.Created_Date = DateTime.Now;
                _AssignedTechniciansRepository.Add(newAssignment);
                _unitOfWork.Commit();
                //_NotificationServices.Technical(FolioId, TechincalId);



                return Json(1);
            }
            return Json(0);
        }

        public ActionResult DeleteTechnical(int Id)
        {
            try
            {
                var DataTech = _AssignedTechniciansRepository.GetSingle(a => a.Id == Id);


                if (DataTech == null)
                    return Json(0);

                var Folio = _FoliosRepository.GetSingle(b => b.Id == DataTech.FolioId_Fk);
                FoliosVM vm = new FoliosVM(Folio, CurrentUserId);

                int countTech = vm.Technical.Count();
                if (countTech == 1)
                {

                    Folio.EstatusId_Fk = 1;
                    _FoliosRepository.Edit(Folio);
                    _unitOfWork.Commit();
                }

                _AssignedTechniciansRepository.Delete(DataTech);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch
            {

                return Json(0);
            }

        }


        public ActionResult AcceptFolio(int Id, string comment)
        {
            var folio = _FoliosRepository.GetSingle(a => a.Id == Id);
            var technicalAssignedEdita = _AssignedTechniciansRepository.FindBy(x => x.FolioId_Fk == Id && x.StatusId_Fk == 1);
            int firstTechnicalId = technicalAssignedEdita.FirstOrDefault()?.TechnicalId_Fk ?? -1;
            if (folio != null)
            {
                foreach (var atech in technicalAssignedEdita)
                {
                    atech.StatusId_Fk = 2;
                    atech.Comment = comment;
                    _AssignedTechniciansRepository.Edit(atech);

                }
                _unitOfWork.Commit();





                folio.EstatusId_Fk = 3;
                folio.SubEstatusId_Fk = 3;
                _FoliosRepository.Edit(folio);
                _unitOfWork.Commit();

                var Tech = _TechnicalRepository.GetSingle(a => a.Id == firstTechnicalId);


                DateTime StartDate = folio.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                Folios_Log newLog = new Folios_Log();
                newLog.AddLog(new Folios_LogVM()
                {
                    FolioId = folio.Id,
                    SubStatusId = folio.EstatusId_Fk.Value,
                    Comment = string.Format("ACEPTACIÓN POR TÉCNICO  {0}", Tech.User.FullName.ToUpper()),
                    AverageTime = AverageTime,
                }, CurrentUserId);


                _Folios_LogRepository.Add(newLog);
                _unitOfWork.Commit();

                return Json(1);
            }
            return Json(0);
        }


        public ActionResult RejectedFolio(int Id, string comment)
        {



            var folio = _FoliosRepository.GetSingle(a => a.Id == Id);
            var technicalAssignedEdita = _AssignedTechniciansRepository.FindBy(x => x.FolioId_Fk == Id && x.StatusId_Fk == 1);
            int firstTechnicalId = technicalAssignedEdita.FirstOrDefault()?.TechnicalId_Fk ?? -1;
            _NotificationServices.FolioAdmin(Id, CurrentUserId);
            if (folio != null)
            {
                foreach (var atech in technicalAssignedEdita)
                {
                    atech.StatusId_Fk = 3;
                    atech.Comment = comment;
                    _AssignedTechniciansRepository.Edit(atech);

                }
                _unitOfWork.Commit();

                folio.EstatusId_Fk = 1;
                folio.SubEstatusId_Fk = 1;
                _FoliosRepository.Edit(folio);
                _unitOfWork.Commit();

                var Tech = _TechnicalRepository.GetSingle(a => a.Id == firstTechnicalId);

                DateTime StartDate = folio.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                Folios_Log newLog = new Folios_Log();
                newLog.AddLog(new Folios_LogVM()
                {
                    FolioId = folio.Id,
                    SubStatusId = folio.EstatusId_Fk.Value,
                    Comment = string.Format("ABIERTA - RECHAZADO POR TÉCNICO  {0}", Tech.User.FullName.ToUpper()),
                    AverageTime= AverageTime,
                }, CurrentUserId);

                _Folios_LogRepository.Add(newLog);
                _unitOfWork.Commit();


                return Json(1);
            }
            return Json(0);
        }


        public ActionResult GetFolios(int Id)
        {
            return Json(_IComboBox.GetFolio(Id, CurrentUserId));
        }

        public ActionResult GetInfoFolio(int Id)
        {
            try
            {

                var Tech = _AssignedTechniciansRepository.GetSingle(a => a.Id == Id);

                if (Tech == null)
                    return Json(0);

                TechnicalAssigendVM cm = new TechnicalAssigendVM(Tech, true);

                return Json(cm);

            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        //recupera la informacion del tecnico por el folio
        public ActionResult GetIF(int Id)
        {
            try
            {
                var Tech = _FoliosRepository.GetSingle(a => a.Id == Id);

                if (Tech == null)
                    return Json(0);

                FoliosVM cm = new FoliosVM(Tech,CurrentUserId);

                return Json(cm);

            }
            catch (Exception)
            {

                return Json(0);
            }

        }
        /// <summary>
        /// SAVE APPOIMENT
        /// </summary>
        /// <param name="date"></param>
        /// <param name="time"></param>
        /// <param name="customer"></param>
        /// <param name="phone"></param>
        /// <param name="direction"></param>
        /// <param name="FolioId"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        public ActionResult SaveAppointment(DateTime date, TimeSpan time, string customer, string phone, string direction, int FolioId, string email)
        {
            try
            {
                int Folio = _AppoimentRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);


                var folio = _FoliosRepository.GetSingle(a => a.Id == FolioId);

                folio.EstatusId_Fk = 3;
                folio.SubEstatusId_Fk = 4;
                folio.Modified_Date = DateTime.Now;
                folio.Modified_User = CurrentUserId;
                _FoliosRepository.Edit(folio);
                _unitOfWork.Commit();

                Appoiment newAppointment = new Appoiment();
                newAppointment.Date = date + time;
                newAppointment.NameCustomer = customer;
                newAppointment.Phone = phone;
                newAppointment.Email = email;
                newAppointment.Direction = direction;
                newAppointment.CompanyId_Fk = CurrentCompanyId;
                newAppointment.AppoimentStatusId_Fk = 1;

                newAppointment.Folio = Folio;
                newAppointment.Created_User = CurrentUserId;
                newAppointment.Created_Date = DateTime.Now;

                _AppoimentRepository.Add(newAppointment);
                _unitOfWork.Commit();

                Appoiment_Folios newAppointmentFolio = new Appoiment_Folios();
                newAppointmentFolio.AppoimentId_Fk = newAppointment.Id; // Usar el ID generado
                newAppointmentFolio.FoliosId_Fk = FolioId;
                newAppointmentFolio.Ubication = direction;
                newAppointmentFolio.Created_User = CurrentUserId;
                newAppointmentFolio.Created_Date = DateTime.Now;

                _Appoiment_FoliosRepository.Add(newAppointmentFolio);
                _unitOfWork.Commit();

                _NotificationServices.Appointment(newAppointment.Id, false);


                DateTime StartDate = folio.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                Folios_Log newLog = new Folios_Log();
                newLog.AddLog(new Folios_LogVM()
                {
                    FolioId = folio.Id,
                    SubStatusId = folio.SubEstatusId_Fk.Value,
                    Comment = "SE REGISTRO CITA",
                    AverageTime= AverageTime,
                }, CurrentUserId);

                var technicalAssignedEdita = _AssignedTechniciansRepository.FindBy(x => x.FolioId_Fk == FolioId && x.StatusId_Fk == 2);

                foreach (var atech in technicalAssignedEdita)
                {
                    atech.AppoimentId_Fk = newAppointment.Id;
                    _AssignedTechniciansRepository.Edit(atech);

                }


                _Folios_LogRepository.Add(newLog);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return Json(0);
            }
        }
        /// <summary>
        /// RETURN APPOIMENTS - FOLIO BY ID_FOLIO
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public ActionResult GetAppoiment(int Id)
        {
            try
            {
                ICollection<Appoiment_FoliosVM> Result = new List<Appoiment_FoliosVM>();


                var Tech = _Appoiment_FoliosRepository.FindBy(a => a.FoliosId_Fk == Id);


                if (Tech == null)
                    return Json(0);
                foreach (var item in Tech)
                    Result.Add(new Appoiment_FoliosVM(item));
                return Json(Result);
            }
            catch (Exception)
            {

                return Json(0);
            }

        }
        /// <summary>
        /// return json appoiment by AppoimentId
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public ActionResult GetOnlyAppoiment(int Id)
        {
            try
            {


                var Tech = _Appoiment_FoliosRepository.GetSingle(a => a.AppoimentId_Fk == Id);

                if (Tech == null)
                    return Json(0);

                Appoiment_FoliosVM cm = new Appoiment_FoliosVM(Tech);

                return Json(cm);
            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        public ActionResult EditAppoiment(int Id, DateTime date, TimeSpan time, int StatusFk, int? folioId)
        {
            try
            {
                var folio = _FoliosRepository.GetSingle(a => a.Id == folioId);

                folio.EstatusId_Fk = StatusFk == 2 ? 3 : 4;
                folio.SubEstatusId_Fk = StatusFk == 2 ? 5 : 10;
                folio.Modified_Date = DateTime.Now;
                folio.Modified_User = CurrentUserId;
                _FoliosRepository.Edit(folio);
                _unitOfWork.Commit();

                //Buscar el registro 
                var EditAppoiment = _AppoimentRepository.GetSingle(x => x.Id == Id);
                //var cm = Appoiment_FoliosVM(EditAppoiment);

                //EquipmentVM cm = new EquipmentVM(contrato);
                if (StatusFk == 3)
                    _NotificationServices.Appointment(Id, true);
                if (EditAppoiment != null)
                {


                    EditAppoiment.Date = date + time;
                    EditAppoiment.AppoimentStatusId_Fk = StatusFk;
                    EditAppoiment.Modified_User = CurrentUserId;
                    EditAppoiment.Modified_Date = DateTime.Now;

                    _AppoimentRepository.Edit(EditAppoiment);
                    _unitOfWork.Commit();

                    if (StatusFk == 2)
                        _NotificationServices.AppointmentConfirmation(Id, CurrentUserId);



                    AppoimentVM cm = new AppoimentVM(EditAppoiment);
                    return Json(cm);
                }


                return Json(0);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult TechnicalConfirm(int Id, int statusId, string comment)
        {

            try
            {
                var ExitsTechincan = _AssignedTechniciansRepository.FindBy(a => a.FolioId_Fk == Id).Any();

                if (!ExitsTechincan)
                    return Json(0);


                _NotificationServices.Technical(Id, CurrentUserId);
                var Folio = _FoliosRepository.GetSingle(a => a.Id == Id);

                if (Folio == null)
                    return Json(0);

                if (Folio.ResponsibleDepartment== ResponsibleDepartment.Alcoholimetros)
                {
                    Folio.EstatusId_Fk = 1;
                    Folio.SubEstatusId_Fk = 1;
                }
                else { 
                Folio.EstatusId_Fk = statusId;
                Folio.SubEstatusId_Fk = 2;
                
                }
                Folio.Modified_User = CurrentUserId;
                Folio.Modified_Date = DateTime.Now;
                _FoliosRepository.Edit(Folio);
                _unitOfWork.Commit();

                DateTime StartDate = Folio.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);


                Folios_Log newLog = new Folios_Log();
                newLog.AddLog(new Folios_LogVM()
                {
                    FolioId = Folio.Id,
                    SubStatusId = Folio.EstatusId_Fk.Value,
                    Comment = string.Format("TÉCNICO ASIGNADO {0}", comment.ToUpper()),
                    AverageTime= AverageTime,
                }, CurrentUserId);

                _Folios_LogRepository.Add(newLog);
                _unitOfWork.Commit();


                return Json(1);


            }
            catch (Exception)
            {

                return Json(0);
            }
        }
        public ActionResult ChangeStatusFolio(int Id, int statusId, int subStatusId, string comment)
        {
            try
            {
                var Folio = _FoliosRepository.GetSingle(x => x.Id == Id);

                if (Folio == null)
                    return Json(0);

                Folio.EstatusId_Fk = statusId;
                Folio.SubEstatusId_Fk = subStatusId;
                //Folio.Comment = comment;
                Folio.Modified_User = CurrentUserId;
                Folio.Modified_Date = DateTime.Now;
                _FoliosRepository.Edit(Folio);
                _unitOfWork.Commit();

                Folios_Comments newcomment = new Folios_Comments();
                newcomment.FolioId_FK = Id;
                newcomment.Date = DateTime.Now;
                newcomment.UserId_Fk = CurrentUserId;
                newcomment.Comment = comment;
                newcomment.Created_User = CurrentUserId;
                newcomment.Created_Date = DateTime.Now;

                _Folios_CommentsRepository.Add(newcomment);
                _unitOfWork.Commit();

                DateTime StartDate = Folio.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                Folios_Log newLog = new Folios_Log();
                newLog.AddLog(new Folios_LogVM()
                {
                    FolioId = Folio.Id,
                    SubStatusId = Folio.SubEstatusId_Fk.Value,
                    Comment = "",
                    AverageTime= AverageTime,
                }, CurrentUserId);

                switch (Folio.EstatusId_Fk.Value)
                {
                    case 1:
                        newLog.Comment = "FOLIO REABIERTO";
                        break;
                    case 8:
                        newLog.Comment = "FOLIO CANCELADO";
                        break;
                    default:
                        newLog.Comment = "NA";
                        break;
                }




                _Folios_LogRepository.Add(newLog);
                _unitOfWork.Commit();


                return Json(1);

            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult ChangeStatusAppoiment(int Id, int StatusId_Fk, int? folioId, int? statusFolioId, int? substatusFolioId)
        {
            try
            {
                var Folio = _FoliosRepository.GetSingle(a => a.Id == folioId);
                var EditAppoiment = _AppoimentRepository.GetSingle(x => x.Id == Id);

                Folio.EstatusId_Fk = statusFolioId;
                Folio.SubEstatusId_Fk = substatusFolioId;
                Folio.Modified_Date = DateTime.Now;
                Folio.Modified_User = CurrentUserId;
                _FoliosRepository.Edit(Folio);


                if (EditAppoiment != null)
                {
                    EditAppoiment.AppoimentStatusId_Fk = StatusId_Fk;
                    EditAppoiment.Modified_User = CurrentUserId;
                    EditAppoiment.Modified_Date = DateTime.Now;
                    _AppoimentRepository.Edit(EditAppoiment);

                    DateTime StartDate = Folio.Folios_Log.ToList().OrderByDescending(x => x.Created_Date).FirstOrDefault().Created_Date;

                    decimal AverageTime = GetAverageTimeByTravelExp(StartDate, DateTime.Now);

                    Folios_Log newLog = new Folios_Log();
                    newLog.AddLog(new Folios_LogVM()
                    {
                        FolioId = Folio.Id,
                        SubStatusId = Folio.SubEstatusId_Fk.Value,
                        Comment = "",
                        AverageTime= AverageTime,
                    }, CurrentUserId);

                    if (StatusId_Fk == 7)
                    {
                        RejectedAppoiment(folioId.Value, "CITA RECHAZADA");
                    }

                    switch (Folio.EstatusId_Fk.Value)
                    {
                        case 1:
                            newLog.Comment = "TÉCNICO RECHAZÓ CITA";
                            break;
                        case 3:
                            newLog.Comment = "CITA CONFIRMADA POR TÉCNICO";
                            _NotificationServices.AppointmentConfirmation(Id,CurrentUserId);
                            break;
                        case 4:
                            newLog.Comment = "CITA CONFIRMADA POR CLIENTE";
                            _NotificationServices.Appointment(Id,true);
                            break;
                        case 7:
                            newLog.Comment = "CITA RECHAZADA POR TÉCNICO";
                            break;
                        default:
                            newLog.Comment = "NA";
                            break;
                    }




                    _Folios_LogRepository.Add(newLog);
                    _unitOfWork.Commit();
                    return Json(1);
                }

                //_unitOfWork.Commit();

                return Json(0);

            }
            catch (Exception)
            {

                return Json(0);
            }
        }


        public ActionResult getInfoMessage(int id)
        {
            try
            {
                var tech = _TechnicalRepository.GetSingle(x => x.UserId_Fk == CurrentUserId);
                //var data = _AssignedTechniciansRepository.GetSingle(x => x.FolioId_Fk == id && x.TechnicalId_Fk == tech.Id && x.StatusId_Fk==1);

                var data = _AssignedTechniciansRepository.GetSingle(x => x.FolioId_Fk == id && x.StatusId_Fk == 1 && x.Technical.UserId_Fk == CurrentUserId);
                if (data == null)
                    return Json(0);

                TechnicalAssigendVM ta = new TechnicalAssigendVM(data);

                return Json(ta);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult GetAppoimentStatus(int statusId)
        {

            return Json(_IComboBox.GetAppoimentStatus(statusId));
        }


        public ActionResult GetSaleOrder(int Id)
        {
            // 2 autorizadas
            return Json(_IComboBox.GetOrderSale(CurrentCompanyId,Id,2));
        }

        public ActionResult GetSaleOrderInformation(int Id)
        {
            try
            {
                var item = _SaleRepository.GetSingle(a => a.Id == Id);
                //var item = _Contract_Series.GetSingle(a => a.Warehouse_LotItem.Id== WarehouseLotItemId);
                if (item == null)
                    return Json(0);

                SaleOrderFolioVM av = new SaleOrderFolioVM(item);

                return Json(av);

            }
            catch (Exception)
            {

                return Json(0);
            }
        }


        #endregion

        #region Private

        private void GetViewBags()
        {
            ViewBag.FullUserName = CurrentUserFullName;
            ViewBag.UserId = CurrentUserId;
            ViewBag.Channel = _IComboBox.GetChannel(CurrentCompanyId, true);
            ViewBag.TypeService = _IComboBox.GetTypeServices(CurrentCompanyId, true);
            ViewBag.FoliosStatus = _IComboBox.GetFoliosStatus();
            ViewBag.Office = _IComboBox.GetServicesOffice(CurrentCompanyId, true,false);
           
            ViewBag.ReathalysersStatus = GetReathalysersStatus;
            ViewBag.NivelOptions = GetOptions;



            ViewBag.ResponsibleDepartment = GetResponsibleDepartment;//GetResponsibleDepartment;
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
        }

        private IEnumerable<SelectListItem> GetResponsibleDepartment
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Engineering, Value = "1" };
                yield return new SelectListItem { Text = Resource.Breathalyzers, Value = "2" };
                yield return new SelectListItem { Text = Resource.Quality, Value = "3" };

            }
        }

        private IEnumerable<SelectListItem> GetReathalysersStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Received, Value = "1" };
                yield return new SelectListItem { Text = Resource.Calibration, Value = "2" };
                yield return new SelectListItem { Text = "Scrap", Value = "3" };
                yield return new SelectListItem { Text = Resource.Finished, Value = "4" };
                yield return new SelectListItem { Text = Resource.Stopped, Value = "5" };
                yield return new SelectListItem { Text = Resource.Report, Value = "6" };

            }
        }

        private IEnumerable<SelectListItem> GetOptions
        {
            get
            {
                yield return new SelectListItem { Text = "1", Value = "1" };
                yield return new SelectListItem { Text = "2", Value = "2" };
                yield return new SelectListItem { Text = "3", Value = "3" };
                yield return new SelectListItem { Text = "4", Value = "4" };
                yield return new SelectListItem { Text = "5", Value = "5" };
                yield return new SelectListItem { Text = "6", Value = "6" };
                yield return new SelectListItem { Text = "7", Value = "7" };
                yield return new SelectListItem { Text = "8", Value = "8" };
                yield return new SelectListItem { Text = "9", Value = "9" };
                yield return new SelectListItem { Text = "10", Value = "10" };
            }
        }



        private void RejectedAppoiment(int Id, string comment)
        {



            var folio = _FoliosRepository.GetSingle(a => a.Id == Id);
            var technicalAssignedEdita = _AssignedTechniciansRepository.FindBy(x => x.FolioId_Fk == Id && x.StatusId_Fk == 2);
            //int firstTechnicalId = technicalAssignedEdita.FirstOrDefault()?.TechnicalId_Fk ?? -1;
            //_NotificationServices.FolioAdmin(Id, CurrentUserId);
            if (folio != null)
            {
                foreach (var atech in technicalAssignedEdita)
                {
                    atech.StatusId_Fk = 3;
                    atech.Comment = comment;
                    _AssignedTechniciansRepository.Edit(atech);

                }
                _unitOfWork.Commit();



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

        #endregion
    }
}