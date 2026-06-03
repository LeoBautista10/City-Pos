using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Purchases;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;
using ITNSPDF;
using System;
using System.Data;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using ITNS.ERP.Web.ViewModels.Purchases.Reports;
using Newtonsoft.Json;

namespace ITNS.ERP.Web.Areas.Purchases.Controllers
{
    public class RequisitionsController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Requisition> _RequisitionRepository;
        private readonly IEntityBaseRepository<RequisitionItem> _RequisitionItemRepository;
        private readonly IEntityBaseRepository<Requisition_ManualArticle> _Requisition_ManualArticleRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStructure> _CompanyStructureRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<RequisitionFile> _RequisitionFileRepository;
        private readonly IEntityBaseRepository<SyncPOL> _PolicyRepository;
        private readonly INotificationServices _NotificationServices;
        protected readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        private readonly IEntityBaseRepository<Group> _GroupRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        #endregion

        #region Constructor 
        public RequisitionsController(
            IEntityBaseRepository<Requisition> RequisitionRepository
            , IEntityBaseRepository<RequisitionItem> RequisitionItemRepository
            , IEntityBaseRepository<Requisition_ManualArticle> Requisition_ManualArticleRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CompanyStructure> CompanyStructureRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<RequisitionFile> RequisitionFileRepository
            , IEntityBaseRepository<SyncPOL> PolicyRepository
            , INotificationServices NotificationServices
            , IComboBox IComboBox
            , IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionRepository
            , IEntityBaseRepository<Group> GroupRepository
            , IEntityBaseRepository<UserGroup> UserGroupRepository
            , IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _RequisitionRepository = RequisitionRepository;
            _RequisitionItemRepository = RequisitionItemRepository;
            _Requisition_ManualArticleRepository = Requisition_ManualArticleRepository;
            _ArticleRepository = ArticleRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyStructureRepository = CompanyStructureRepository;
            _SaleRepository = SaleRepository;
            _ParameterRepository = ParameterRepository;
            _RequisitionFileRepository = RequisitionFileRepository;
            _NotificationServices = NotificationServices;
            _IComboBox = IComboBox;
            _UnitOfMeasureConversionRepository = UnitOfMeasureConversionRepository;
            _PolicyRepository = PolicyRepository;
            _GroupRepository = GroupRepository;
            _UserGroupRepository = UserGroupRepository;
        }
        #endregion

        #region Actions

        public ActionResult GetExcelData(DateTime DateStart, DateTime DateEnd, int? Location, int? Department, int? Group, int? Status)
        {
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Applicant, typeof(string));
                DT.Columns.Add(Resource.OrderReference, typeof(double));
                DT.Columns.Add(Resource.Location, typeof(string));
                DT.Columns.Add(Resource.Department, typeof(string));
                DT.Columns.Add(Resource.Group, typeof(string));
                DT.Columns.Add(Resource.Date, typeof(DateTime));
                DT.Columns.Add(Resource.RequiredDate, typeof(DateTime));

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;

                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    Admin = true;

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var DepartmentOwnerIds = _CompanyStructureRepository.GetDepartmentOwnerByUser(CurrentUserId);
                var Requisition = _RequisitionRepository.GetRequisitions(Admin, CurrentUserId, DepartmentOwnerIds, DateStart, DateEnd, CurrentCompanyId, Location, Department, Group, Status, users);

                foreach (var item in Requisition)
                {
                    RequisitionVM vmData = new RequisitionVM(item, Admin, DepartmentOwnerIds);
                    DT.Rows.Add(
                        GetStatus(vmData.StatusId),
                        vmData.PrefixFolio,
                        vmData.Created_User,
                        vmData.Reference,
                        vmData.Location,
                        vmData.Department,
                        vmData.Group,
                        vmData.Created_Date,
                        vmData.RequiredDate
                        );
                }

                string FileName = string.Format("{0}_{1}_{2}", Resource.Requisitions, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        public ActionResult Index()
        {
            ICollection<RequisitionVM> Result = new List<RequisitionVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    Admin = true;

                var DepartmentOwnerIds = _CompanyStructureRepository.GetDepartmentOwnerByUser(CurrentUserId);

                foreach (var item in _RequisitionRepository.GetRequisitions(Admin, CurrentUserId, DepartmentOwnerIds, DateTime.Now.AddMonths(-4), DateTime.Now.AddMonths(4), CurrentCompanyId, null, null, null, null,users))
                    Result.Add(new RequisitionVM(item, Admin, DepartmentOwnerIds));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Requisitions;"; 
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Location, int? Department, int? Group, int? Status)
        {
            ICollection<RequisitionVM> Result = new List<RequisitionVM>();
            try
            {
                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    Admin = true;
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var DepartmentOwnerIds = _CompanyStructureRepository.GetDepartmentOwnerByUser(CurrentUserId);
                var Requisitions = _RequisitionRepository
                    .GetRequisitions(Admin, CurrentUserId, DepartmentOwnerIds, DateStart, DateEnd, CurrentCompanyId, Location, Department, Group, Status, users);

                foreach (var item in Requisitions)
                    Result.Add(new RequisitionVM(item, Admin, DepartmentOwnerIds));
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);


            return View(Result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";
            ViewBag.ActionMenuOperation = "Write";

            if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            else
                ViewBag.Location = _IComboBox.GetLocationForUser(CurrentCompanyId, CurrentUserId, true);

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            int DaysToRequest = int.Parse(_ParameterRepository.GetParameter("Requisition", "DaysToRequest"));
            ViewBag.StartRequiredDate = DateTime.Now.AddDays(DaysToRequest);
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);


            ViewBag.Title = Resource.New + " " + Resource.Requisition;
            ViewBag.Action = "Create";

            RequisitionVM requisitionVM = new RequisitionVM();
            try
            {
                var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                ViewBag.CostCenter = CompanyData.CompanySystemAlteration.CostCenter;
                ViewBag.PrefixSale = CompanyData.CompanyStartFolio.PrefixSale;
                ViewBag.CostCenter_data= _IComboBox.GetCostCenter(CurrentCompanyId, true);

                ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"));
                ViewBag.DisableDepartament = (CompanyData.RFC == "IRG0706078Q1");

                requisitionVM.CostCenterActive = CompanyData.CompanySystemAlteration.CostCenter;
            }
            catch (Exception)
            {

                
            }

            





            return View("Requisition", requisitionVM);
        }
        public ActionResult CreateR(string Req)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";
            ViewBag.ActionMenuOperation = "Write";

            if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            else
                ViewBag.Location = _IComboBox.GetLocationForUser(CurrentCompanyId, CurrentUserId, true);

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            int DaysToRequest = int.Parse(_ParameterRepository.GetParameter("Requisition", "DaysToRequest"));
            ViewBag.StartRequiredDate = DateTime.Now.AddDays(DaysToRequest);

            ViewBag.Title = Resource.New + " " + Resource.Requisition;
            ViewBag.Action = "Create";
            ViewBag.PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);

            RequisitionVM vm = new RequisitionVM();

            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.CostCenter = CompanyData.CompanySystemAlteration.CostCenter;
            ViewBag.PrefixSale = CompanyData.CompanyStartFolio.PrefixSale;
            ViewBag.CostCenter_data = _IComboBox.GetCostCenter(CurrentCompanyId, true);
            vm.CostCenterActive = CompanyData.CompanySystemAlteration.CostCenter;
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"));
            ViewBag.DisableDepartament = (CompanyData.RFC == "IRG0706078Q1");

            try
            {
                List < MRP_RequisitionVM > Items = JsonConvert.DeserializeObject<List<MRP_RequisitionVM>>(Req);
                vm.Item = new List<RequisitionItemVM>();
                foreach (var r in Items)
                {
                    var A = _ArticleRepository.GetAll().Where(w => w.Id+"" == r.ArticleId).FirstOrDefault();
                    vm.GroupId = A.SubGroup.Cat_GroupId_FK; 
                    var re = new RequisitionItemVM(A);
                    re.Quantity = Convert.ToDecimal( r.PurchaseSuggestion)*-1;
                    vm.Item.Add(re);
                }
            }
            catch { }

            return View("Requisition", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RequisitionVM vm, List<HttpPostedFileBase> fileUpload)
        {
            try
            {
                var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                ViewBag.CostCenter = CompanyData.CompanySystemAlteration.CostCenter;
                ViewBag.PrefixSale = CompanyData.CompanyStartFolio.PrefixSale;
                ViewBag.CostCenter_data = _IComboBox.GetCostCenter(CurrentCompanyId, true);

                ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"));
                ViewBag.DisableDepartament = (CompanyData.RFC == "IRG0706078Q1");

                if (ModelState.IsValid)
                {
                    int Folio = _RequisitionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                    Requisition NewRequisition = new Requisition();
                    NewRequisition.UpdateRequisition(vm, Folio, CurrentCompanyId, CurrentUserId, true);

                    _RequisitionRepository.Add(NewRequisition);

                    #region UploadFiles

                    if (fileUpload != null)
                    {
                        var Req = _RequisitionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Requisition", Req.ToString());
                        Directory.CreateDirectory(pathString);
                        string Department = "Requisición_";

                        foreach (HttpPostedFileBase File in fileUpload)
                        {
                            try
                            {
                                if (File != null)
                                {
                                    var FileName = Department + Path.GetFileName(File.FileName);
                                    var physicalPath = Path.Combine(pathString, FileName);

                                    File.SaveAs(physicalPath);

                                    RequisitionFile FileHelp = new RequisitionFile();
                                    RequisitionFileVM vmFile = new RequisitionFileVM() { Req_FileId = Req, Name = FileName };
                                    FileHelp.AddRequisitionFile(vmFile, vm.Id, CurrentUserId, true);
                                    _RequisitionFileRepository.Add(FileHelp);
                                }
                            }
                            catch { }
                        }
                    }

                    #endregion

                    _unitOfWork.Commit();


                    _NotificationServices.NewRequisition(NewRequisition.Id, NewRequisition.Cat_LocationId_FK, NewRequisition.Cat_DepartmentId_FK);

                    return RedirectToAction("Detail", "Requisitions", new { NewRequisition.Id });
                }
            }
            catch(Exception e)
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";
            ViewBag.ActionMenuOperation = "Write";

            if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            else
                ViewBag.Location = _IComboBox.GetLocationForUser(CurrentCompanyId, CurrentUserId, true);

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            int DaysToRequest = int.Parse(_ParameterRepository.GetParameter("Requisition", "DaysToRequest"));
            ViewBag.StartRequiredDate = DateTime.Now.AddDays(DaysToRequest);
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            ViewBag.Title = Resource.New + " " + Resource.Requisition;
            ViewBag.Action = "Create";

            

            return View("Requisition", vm);
        }

        public ActionResult Clone(int Id)
        {
            ViewBag.PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);

            RequisitionVM vm = new RequisitionVM();
            try
            {
                var Requisition = _RequisitionRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Requisition == null)
                    return RedirectToAction("Index");

                vm = new RequisitionVM(Requisition)
                {
                    RequiredDate = null
                };
            }
            catch { return RedirectToAction("Index"); }


            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";
            ViewBag.ActionMenuOperation = "Write";

            if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            else
                ViewBag.Location = _IComboBox.GetLocationForUser(CurrentCompanyId, CurrentUserId, true);

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            int DaysToRequest = int.Parse(_ParameterRepository.GetParameter("Requisition", "DaysToRequest"));
            ViewBag.StartRequiredDate = DateTime.Now.AddDays(DaysToRequest);

            ViewBag.Title = Resource.New + " " + Resource.Requisition;
            ViewBag.Action = "Create";
            ViewBag.ForClone = true;

            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.CostCenter = CompanyData.CompanySystemAlteration.CostCenter;
            ViewBag.PrefixSale = CompanyData.CompanyStartFolio.PrefixSale;
            ViewBag.CostCenter_data = _IComboBox.GetCostCenter(CurrentCompanyId, true);

            ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"));
            ViewBag.DisableDepartament = (CompanyData.RFC == "IRG0706078Q1");
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            return View("Requisition", vm);
        }

        public ActionResult Edit(int Id)
        {
            

            RequisitionVM vm = new RequisitionVM();
            try
            {
                var Requisition = _RequisitionRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Requisition == null || Requisition.Cat_CompanyId_FK != CurrentCompanyId)
                    return RedirectToAction("Index");

                if (Requisition.Sys_PurchaseStatusId_FK != 1)
                    return RedirectToAction("Index");

                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    Admin = true;

                var DepartmentOwnerIds = _CompanyStructureRepository.GetDepartmentOwnerByUser(CurrentUserId);
                vm = new RequisitionVM(Requisition, Admin, DepartmentOwnerIds);

                if (!Admin)
                    if (Requisition.Created_User != CurrentUserId && !vm.DepartmentOwner)
                        return RedirectToAction("Index");
            }
            catch { return RedirectToAction("Index"); }


            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";
            ViewBag.ActionMenuOperation = "Edit";

            if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            else
                ViewBag.Location = _IComboBox.GetLocationForUser(CurrentCompanyId, CurrentUserId, true);

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            int DaysToRequest = int.Parse(_ParameterRepository.GetParameter("Requisition", "DaysToRequest"));
            ViewBag.StartRequiredDate = DateTime.Now.AddDays(DaysToRequest);

            ViewBag.Title = Resource.Edit + " " + Resource.Requisition + " " + Resource.Folio + ": " + vm.Folio;
            ViewBag.Action = "Edit";

            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.CostCenter = CompanyData.CompanySystemAlteration.CostCenter;
            ViewBag.PrefixSale = CompanyData.CompanyStartFolio.PrefixSale;
            ViewBag.CostCenter_data = _IComboBox.GetCostCenter(CurrentCompanyId, true);

            ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"));
            ViewBag.DisableDepartament = (CompanyData.RFC == "IRG0706078Q1");
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            return View("Requisition", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RequisitionVM vm, List<HttpPostedFileBase> fileUpload)
        {
            

            try
            {
                if (ModelState.IsValid)
                {
                    var UpdateRequisition = _RequisitionRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                    if (UpdateRequisition == null || UpdateRequisition.Cat_CompanyId_FK != CurrentCompanyId)
                        return RedirectToAction("Index");

                    #region To Delete
                    var ManualIds = UpdateRequisition.RequisitionItem.Where(a => a.Req_ManualArticleId_FK != null).Select(a => a.Req_ManualArticleId_FK);
                    _RequisitionItemRepository.DeleteWhere(a => a.Req_RequisitionId_FK == UpdateRequisition.Id);
                    _Requisition_ManualArticleRepository.DeleteWhere(a => ManualIds.Contains(a.Id));
                    #endregion

                    #region Files

                    #region Delete file(s)
                    //Consultamos si hay archivos
                    var CurrentFilesIds = UpdateRequisition.RequisitionFile.Select(a => a.Id);
                    if (CurrentFilesIds != null)
                    {
                        string CurrentFilePath = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Requisition", UpdateRequisition.Folio.ToString());

                        if (vm.Req_File == null)
                        {
                            _RequisitionFileRepository.DeleteWhere(a => a.Req_RequisitionId_FK == UpdateRequisition.Id);

                            if (Directory.Exists(CurrentFilePath))
                                Directory.Delete(CurrentFilePath, true);
                        }
                        else
                        {
                            //Sacamos ID que no se borraron, estan en la vista, diferente a 0, por que cero es que se agrega
                            var FilesNoDelete = vm.Req_File.Where(a => a.Req_FileId != 0).Select(b => b.Req_FileId);
                            //Sacamos ID que se van a eliminar
                            var FileToDelete = UpdateRequisition.RequisitionFile.Where(a => !FilesNoDelete.Contains(a.Id) && a.Id != 0).ToList();

                            foreach (var item in FileToDelete)
                            {
                                _RequisitionFileRepository.Delete(item);

                                var FilePath = Path.Combine(CurrentFilePath, item.Name);
                                if (System.IO.File.Exists(FilePath))
                                    System.IO.File.Delete(FilePath);
                            }
                        }
                    }

                    #endregion

                    #region Add new file(s)
                    if (fileUpload != null)
                    {
                        string Department = "Requisición_";
                        var currentFilePath = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Requisition", UpdateRequisition.Folio.ToString());
                        Directory.CreateDirectory(currentFilePath);

                        foreach (HttpPostedFileBase AddFile in fileUpload)
                        {
                            if (AddFile != null)
                            {
                                string NewFileName = Department + Path.GetFileName(AddFile.FileName);
                                string pshycalPath = Path.Combine(currentFilePath, NewFileName);

                                AddFile.SaveAs(pshycalPath);

                                RequisitionFile newFile = new RequisitionFile();
                                RequisitionFileVM vmNewFile = new RequisitionFileVM() { Req_FileId = UpdateRequisition.Folio, Name = NewFileName };
                                newFile.AddRequisitionFile(vmNewFile, vm.Id, CurrentUserId, true);
                                _RequisitionFileRepository.Add(newFile);
                            }
                        }
                    }
                    #endregion

                    #endregion

                    UpdateRequisition.UpdateRequisition(vm, 0, CurrentCompanyId, CurrentUserId, false);

                    _unitOfWork.Commit();

                    return RedirectToAction("Detail", "Requisitions", new { UpdateRequisition.Id });
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";
            ViewBag.ActionMenuOperation = "Edit";

            if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            else
                ViewBag.Location = _IComboBox.GetLocationForUser(CurrentCompanyId, CurrentUserId, true);

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            int DaysToRequest = int.Parse(_ParameterRepository.GetParameter("Requisition", "DaysToRequest"));
            ViewBag.StartRequiredDate = DateTime.Now.AddDays(DaysToRequest);

            ViewBag.Title = Resource.Edit + " " + Resource.Requisition + " " + Resource.Folio + ": " + vm.Folio;
            ViewBag.Action = "Edit";

            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.CostCenter = CompanyData.CompanySystemAlteration.CostCenter;
            ViewBag.PrefixSale = CompanyData.CompanyStartFolio.PrefixSale;
            ViewBag.CostCenter_data = _IComboBox.GetCostCenter(CurrentCompanyId, true);

            ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"));
            ViewBag.DisableDepartament = (CompanyData.RFC == "IRG0706078Q1");
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);


            return View("Requisition", vm);
        }

        public ActionResult Authorization(int Id)
        {
            

            RequisitionVM vm = new RequisitionVM();
            try
            {
                var Requisition = _RequisitionRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Requisition == null || Requisition.Cat_CompanyId_FK != CurrentCompanyId)
                    return RedirectToAction("Index");

                if (Requisition.Sys_PurchaseStatusId_FK != 1)
                    return RedirectToAction("Index");

                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    Admin = true;

                var DepartmentOwnerIds = _CompanyStructureRepository.GetDepartmentOwnerByUser(CurrentUserId);

                vm = new RequisitionVM(Requisition, Admin, DepartmentOwnerIds);

                if (!vm.CanAuthorize)
                    return RedirectToAction("Index");
            }
            catch { return RedirectToAction("Index"); }


            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);

            ViewBag.Title = Resource.Authorization + " " + Resource.Requisition + " " + Resource.Folio + ": " + vm.Folio;
            ViewBag.Action = "Authorization";

            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.CostCenter = CompanyData.CompanySystemAlteration.CostCenter;
            ViewBag.PrefixSale = CompanyData.CompanyStartFolio.PrefixSale;
            ViewBag.CostCenter_data = _IComboBox.GetCostCenter(CurrentCompanyId, true);

            ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"));
            ViewBag.DisableDepartament = (CompanyData.RFC == "IRG0706078Q1");
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            return View("Requisition", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Authorization(RequisitionVM vm)
        {
            

            try
            {
                if (vm.Authorize == null)
                    ModelState.AddModelError("Authorize", Resource.Required);
                else if (!vm.Authorize.Value)
                {
                    if (vm.Authorized_Comments == null || vm.Authorized_Comments == "")
                        ModelState.AddModelError("Authorized_Comments", Resource.AuthorizationRejectedComments);
                }

                if (ModelState.IsValid)
                {
                    var Requisition = _RequisitionRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                    if (Requisition == null || Requisition.Cat_CompanyId_FK != CurrentCompanyId)
                        return RedirectToAction("Index");

                    if (Requisition.Sys_PurchaseStatusId_FK != 1)
                        return RedirectToAction("Index");

                    Requisition.AuthorizationRequisition(vm.Authorize.Value, vm.Authorized_Comments, CurrentUserId);

                    _unitOfWork.Commit();
                    _NotificationServices.AuthorizedRequisition(vm.Id);

                    return RedirectToAction("Detail", "Requisitions", new { vm.Id });
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, null);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(null);

            ViewBag.Title = Resource.Authorization + " " + Resource.Requisition + " " + Resource.Folio + ": " + vm.Folio;
            ViewBag.Action = "Authorization";
            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.CostCenter = CompanyData.CompanySystemAlteration.CostCenter;
            ViewBag.PrefixSale = CompanyData.CompanyStartFolio.PrefixSale;
            ViewBag.CostCenter_data = _IComboBox.GetCostCenter(CurrentCompanyId, true);

            ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"));
            ViewBag.DisableDepartament = (CompanyData.RFC == "IRG0706078Q1");
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            return View("Requisition", vm);
        }

        public ActionResult Detail(int Id)
        {
            

            RequisitionVM vm = new RequisitionVM();
            try
            {
                var Requisition = _RequisitionRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Requisition == null || Requisition.Cat_CompanyId_FK != CurrentCompanyId)
                    return RedirectToAction("Index");

                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin") || User.IsInRole("Compras"))
                    Admin = true;

                var DepartmentOwnerIds = _CompanyStructureRepository.GetDepartmentOwnerByUser(CurrentUserId);
                vm = new RequisitionVM(Requisition, Admin, DepartmentOwnerIds);

                if (!Admin)
                    if (Requisition.Created_User != CurrentUserId && !vm.DepartmentOwner)
                        return RedirectToAction("Index");
            }
            catch { return RedirectToAction("Index"); }


            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, null);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(null);

            ViewBag.Title = Resource.Detail + " " + Resource.Requisition + " " + Resource.Folio + ": " + vm.Folio;
            ViewBag.Action = "Detail";
            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.CostCenter = CompanyData.CompanySystemAlteration.CostCenter;
            ViewBag.PrefixSale = CompanyData.CompanyStartFolio.PrefixSale;
            ViewBag.CostCenter_data = _IComboBox.GetCostCenter(CurrentCompanyId, true);

            ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"));
            ViewBag.DisableDepartament = (CompanyData.RFC == "IRG0706078Q1");
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            return View("Requisition", vm);
        }

        public ActionResult PDFPurchaseRequisition(int Id)
        {
            PDFRequisitionVM vm = new PDFRequisitionVM();
            try
            {
                var datos = _RequisitionRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (datos == null)
                    return RedirectToAction("Index");

                vm = new PDFRequisitionVM(datos, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixRequisition));
            }
            catch
            {
                return RedirectToAction("Index");
            }

            var builder = new PDFResult(this, "PDFRequisition", vm, false, "");
            return builder.GetPdf();
        }

        public FileResult Download(int Id)
        {
            var file = _RequisitionFileRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Requisition", file.Requisition.Folio.ToString(), file.Name);

            byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);
            string fileName = file.Name;
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }

        #endregion
         
        #region Report 

        public ActionResult Report()
        {
            ICollection<RequisitionVM> Result = new List<RequisitionVM>();
            try
            {
                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    Admin = true;
                
                var DepartmentOwnerIds = _CompanyStructureRepository.GetDepartmentOwnerByUser(CurrentUserId);
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _RequisitionRepository.GetRequisitions(Admin, CurrentUserId, DepartmentOwnerIds, DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, null, users))
                    Result.Add(new RequisitionVM(item, Admin, DepartmentOwnerIds, true, _PolicyRepository.GetAll().Where(w=> w.Sys_PolicyProcessTypeId_FK==120).Select(s => new PolicyItemReQ { Folio = s.Folio, ReferenceId = s.ReferenceId, Sys_PolicyProcessTypeId_FK = s.Sys_PolicyProcessTypeId_FK }).ToList()));

                ViewBag.CostCenterActive = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.CostCenter;
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Report(DateTime DateStart, DateTime DateEnd, int? Location, int? Department, int? Group, int? Status)
        {
            ICollection<RequisitionVM> Result = new List<RequisitionVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    Admin = true;

                var DepartmentOwnerIds = _CompanyStructureRepository.GetDepartmentOwnerByUser(CurrentUserId);
                var Requisitions = _RequisitionRepository
                    .GetRequisitions(Admin, CurrentUserId, DepartmentOwnerIds, DateStart, DateEnd, CurrentCompanyId, Location, Department, Group, Status, users);

                foreach (var item in Requisitions)
                    Result.Add(new RequisitionVM(item, Admin, DepartmentOwnerIds,true, _PolicyRepository.GetAll().Where(w => w.Sys_PolicyProcessTypeId_FK == 120).Select(s=> new PolicyItemReQ { Folio= s.Folio, ReferenceId=s.ReferenceId, Sys_PolicyProcessTypeId_FK=s.Sys_PolicyProcessTypeId_FK}).ToList()));
                ViewBag.CostCenterActive = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.CostCenter;
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Requisitions/Index";

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);


            return View(Result);
        }
        #endregion

        #region Ajax

        public ActionResult GetDepartments(int LocationId)
        {
            try
            {
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    return Json(_IComboBox.GetDepartmentByLocation(LocationId, true, CurrentUserId));
                else
                    return Json(_IComboBox.GetDepartmentByLocationForUser(CurrentCompanyId, LocationId, CurrentUserId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetArticlesByGroup(int GroupId)
        {
            try
            {
                return Json(CbmArticlesByGroup(GroupId));
            }
            catch { return Json(0); }
        }

        public ActionResult GetInfoArticle(int ArticleId)
        {
            try
            {
                var Article = _ArticleRepository.GetSingle(a => a.Id == ArticleId, a => a.UnitOfMeasure);
                if (Article == null)
                    return Json(0);

                return Json(new { Article.Code, Article.Name
                    , UnitOfMeasure = string.Format("{0} | {1}", Article.UnitOfMeasure.Code, Article.UnitOfMeasure.Name)
                    , Article.AverageCost
                    , ConversionsUnitMeasurement = _IComboBox.GetConversionsUnitMeasurement(Article.Cat_UnitOfMeasureId_FK, true)
                });
            }
            catch { return Json(0); }
        }

        public ActionResult ValidateSale(int SaleFolio)
        {
            try
            {
                var _Sale = _SaleRepository.GetSingle(a => a.Folio == SaleFolio && a.SA_StatusId_FK != 1 && a.SA_StatusId_FK != 3, a => a.Customer);
                if (_Sale == null)
                    return Json(2);

                if (_Sale.Cat_CompanyId_FK != CurrentCompanyId)
                    return Json(0);

                string Customer = string.Format("{0} | {1}", _Sale.Customer.Code, _Sale.Customer.Name);

                return Json(new { _Sale.Id, Customer });
            }
            catch { return Json(0); }
        }

        public ActionResult CancelRequisition(int Requisition)
        {
            try
            {
                var _Requisition = _RequisitionRepository.GetSingle(a => a.Id == Requisition);
                if (_Requisition == null || _Requisition.Sys_PurchaseStatusId_FK == 4 || _Requisition.Cat_CompanyId_FK != CurrentCompanyId)
                    return Json(0);

                if (!_Requisition.RequisitionItem.Any(a => a.Qtn_QuotationId_FK == null))
                    return Json(0);

                _Requisition.CancelRequisition(CurrentUserId);

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult GetSalesForCustomer(int CustomerId)
        {
            try
            {
                return Json(CbmSAlesForCustomer(CustomerId));

            }
            catch
            {

                return Json(0);
            }
        }

        public ActionResult AddRemodereferenceOV(int RequisitionId, bool Reference, int? SaleId)
        {
            try
            {
                var data = _RequisitionRepository.GetSingle(a => a.Id == RequisitionId);

                if (data == null)
                    return Json(0);

                data.OrderReference = Reference;
                if (Reference)
                    data.SA_SaleId_FK = SaleId;
                else
                    data.SA_SaleId_FK = null;
                _RequisitionRepository.Edit(data);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch
            {

                return Json(0);
            }
        }
        public ActionResult GetArticleCost(int ArticleId, int ConversionUM_Id)
        {
            try
            {
                var data = _ArticleRepository.GetSingle(a => a.Id == ArticleId);
                var dataUM = _UnitOfMeasureConversionRepository.GetSingle(a => a.Id == ConversionUM_Id);

                if (data == null || dataUM == null)
                    return Json(0);

                decimal AverageCost = 0;
                if(data.AverageCost>0)
                    AverageCost= data.AverageCost / dataUM.Equivalent;

                return Json(AverageCost.ToString("#.######"));

            }
            catch
            {

                return Json(0);
            }

        }

        public ActionResult GetSuggestPriceOnRequestByGroup(int GroupId)
        {
            try
            {
                var DataGroup = _GroupRepository.GetSingle(a => a.Id == GroupId && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataGroup == null)
                    return Json(false);

                return Json(DataGroup.SuggestPriceOnRequest);
            }
            catch 
            {

                return Json(false);
            }
            
        }
        #endregion

        #region Private

        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "1" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "2" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "3" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "4" };
            }
        }

        private IEnumerable<SelectListItem> CbmArticlesByGroup(int GroupId)
        {
            IEnumerable<int> TypeProducts = new List<int>()
            {
                1//Materia Prima
                ,3//Miceleanos
                ,5//Inderectos
                ,4//Servicios
            };

            var Article = _ArticleRepository
                .FindBy(a =>
                    a.SubGroup.Cat_GroupId_FK == GroupId
                    && a.Cat_CompanyId_FK == CurrentCompanyId
                    && a.ArticleTypeProduct.Any(b =>  TypeProducts.Contains(b.Sys_TypeProductId_FK))
                    && a.Active
                );

            foreach (var item in Article)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                    ,Value = item.Id.ToString()
                };
            }
        }

        private string GetStatus(int StatusId)
        {
            string StatusName = "";

            if (StatusId == 1)
                StatusName = Resource.Created;
            else if (StatusId == 2)
                StatusName = Resource.Authorized;
            else if (StatusId == 3)
                StatusName = Resource.Rejected;
            else if (StatusId == 4)
                StatusName = Resource.Cancelled;

            return StatusName;
        }

        private IEnumerable<SelectListItem> CbmSAlesForCustomer(int CustomerId)
        {

            string ParameterMonth = _ParameterRepository.GetParameter("Sales", "MaximumMonthsToBringSales");

            int MaximonMonts = ParameterMonth == "" || ParameterMonth == null ? 2 : int.Parse(ParameterMonth);
            DateTime DateStart = DateTime.Now.AddMonths(-MaximonMonts);


            var Sales = _SaleRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                    a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1) &&
                                                    a.Cat_CustomerId_FK == CustomerId &&
                                                    (a.SA_StatusId_FK == 2 || a.SA_StatusId_FK == 4) 
                                                    );



            foreach (var item in Sales)
                yield return new SelectListItem { Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixSale, item.Folio), Value = item.Id.ToString() };



        }

        #endregion
    }
}