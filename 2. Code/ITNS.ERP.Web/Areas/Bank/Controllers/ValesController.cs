using ExcelDataReader;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.PickingList;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Vale;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Sync;
using ITNS.ERP.Web.ViewModels.Vales;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Bank.Controllers
{
    public class ValesController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Model.Vales> _ValesRepository;
        private readonly IEntityBaseRepository<Model.Vales_File> _Vales_FileRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;

        #endregion

        #region Constructor 
        public ValesController(
            IEntityBaseRepository<Model.Vales> ValesRepository,
            IEntityBaseRepository<Model.Vales_File> Vales_FileRepository,
            IEntityBaseRepository<Model.PurchaseOrder> PurchaseOrderRepository,
            IEntityBaseRepository<Model.PickingList> PickingListRepository,
            IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            , INotificationServices NotificationServices
            ) : base(unitOfWork)
        {
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _PickingListRepository = PickingListRepository;
            _ValesRepository = ValesRepository; 
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices;
            _Vales_FileRepository = Vales_FileRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
        }
        #endregion

        #region Action

        public ActionResult Index()
        { 
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime DateEnd = DateStart.AddMonths(1);
            IEnumerable<ValesVM> Result = new List<ValesVM>();
            ViewBag.ActionMenuUrl = "/Bank/Vales/Index";
            ViewBag.ActionMenuOperation = "Detail";

            try
            {
                Result = _ValesRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && 
                                                      (a.Created_Date >= DateStart && a.Created_Date <= DateEnd))
                                            .OrderByDescending(a => a.Folio)
                                             .AsNoTracking()
                                             .ToList()
                                             .Select(a => new ValesVM(a));
                

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Vales;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch (Exception e)
            { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClassificationVale = _IComboBox.GetClassificationVale(CurrentCompanyId, true);
            ViewBag.CmbStatus = GetStatusCbm;
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? ProviderId, int? CustomerId, DateTime DateStart, DateTime DateEnd, List<StatusVale> Status, int? ClassificationValeId)
        {
            ViewBag.ActionMenuUrl = "/Bank/Vales/Index";
            ViewBag.ActionMenuOperation = "Detail";
            IEnumerable<ValesVM> Result = new List<ValesVM>();
            try
            {
                if (Status == null)
                    Status = new List<StatusVale>();

                Result = _ValesRepository.FindBy(a =>
                                                        a.Created_Date >= DateStart &&
                                                        a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                        a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                        (a.Cat_ProviderId_FK == ProviderId || ProviderId == null) &&
                                                        (CustomerId==null || a.PickingList.Sale.Cat_CustomerId_FK== CustomerId)&&
                                                        (Status.Count == 0 || Status.Contains(a.Status))
                                                        && (ClassificationValeId==null || a.Cat_ClassificationValeId_Fk== ClassificationValeId)
                                                        )
                                           .OrderByDescending(a => a.Folio)
                                          .AsNoTracking()
                     .ToList()
                     .Select(a => new ValesVM(a));

              

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Vales;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClassificationVale = _IComboBox.GetClassificationVale(CurrentCompanyId, true);
            ViewBag.CmbStatus = GetStatusCbm;
            return View(Result);
        }

        public ActionResult Create()
        {   
            ViewBag.Title =string.Format("{0} vale", Resource.New);
            ViewBag.Action = "Create";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClassificationVale = _IComboBox.GetClassificationVale(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Bank/Vales/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View("Vale", new ValesVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ValesVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            ViewBag.ActionMenuUrl = "/Bank/Vales/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
              
                if (ModelState.IsValid)
                {
                    Model.Vales NewVales = new Model.Vales
                    {
                        Folio = _ValesRepository.ValesNextFolio(_CompanyStartFolioRepository,CurrentCompanyId),
                        Cat_CompanyId_FK = CurrentCompanyId,
                        Comments = vm.Comments,
                        Ammount = vm.Ammount.Value,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now,
                        Status = StatusVale.Created,
                        ApplyTo=vm.AppliesTo,
                        Cat_ClassificationValeId_Fk=vm.ClassificationVale_Id
                    };

                    switch (vm.AppliesTo)
                    {
                        case ValeApplyTo.PurchaseOrder:
                            NewVales.PO_PurchaseOrderId_FK = vm.PO_PurchaseOrderId;
                            break;
                        case ValeApplyTo.SaleOrder:
                            NewVales.PIC_PickingListId_FK = vm.PIC_PickingListId;
                            break;

                    }
                  

                   

                    if (User.IsInRole("Vale_Autorizacion"))
                    {
                        NewVales.UserAuthorizationId_Fk = CurrentUserId;
                        NewVales.Status = StatusVale.Authorized;
                    }


                    _ValesRepository.Add(NewVales);

                    string PathFiles = CurrentPathFiles + CurrentCompanyId + @"\VALES\" + NewVales.Folio + @"\";
                    if (fileUpload != null)
                    {
                        foreach (var item in fileUpload)
                        {
                            if (item != null)
                            {
                                string fileName = item.FileName;


                                if (!Directory.Exists(PathFiles))
                                    Directory.CreateDirectory(PathFiles);


                                item.SaveAs(PathFiles + fileName);


                                Vales_File NewFile = new Vales_File
                                {
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now,
                                    Name = fileName
                                };

                                NewVales.Vales_File.Add(NewFile);
                            }


                        }
                    }

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            ViewBag.Title = string.Format("{0} vale", Resource.New);
            ViewBag.Action = "Create";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClassificationVale = _IComboBox.GetClassificationVale(CurrentCompanyId, true);

            return View("Vale", vm);
        }

        
        public ActionResult Authorize (int Id)
        {
            if (!User.IsInRole("Vale_Autorizacion") && !User.IsInRole("Admin"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            var ValeData = _ValesRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Status==StatusVale.Created);
            if (ValeData == null)
                return RedirectToAction("Index");

            var VM = new ValesVM(ValeData)
            {
                Status = null
            };


            ViewBag.Title = string.Format("{0} vale", Resource.Authorize);
            ViewBag.Action = "Authorize";

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClassificationVale = _IComboBox.GetClassificationVale(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Bank/Vales/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Vale", VM);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        
        public ActionResult Authorize(ValesVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            try
            {
                if (!User.IsInRole("Vale_Autorizacion") && !User.IsInRole("Admin"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                var ValeData = _ValesRepository.GetSingle(a => a.Id == vm.Id &&
                                                        a.Status == StatusVale.Created &&
                                                        a.Cat_CompanyId_FK == CurrentCompanyId);

                if (ValeData == null)
                    return RedirectToAction("Index");

                if (vm.Status == null)
                    ModelState.AddModelError("Status", Resource.Required);

                if (vm.Status == StatusVale.Rejected && string.IsNullOrEmpty(vm.CommentsAuthorization))
                    ModelState.AddModelError("CommentsAuthorization", Resource.Required);

                

                if (ModelState.IsValid)
                {
                    ValeData.Status = vm.Status.Value;
                    ValeData.UserAuthorizationId_Fk = CurrentUserId;
                    ValeData.CommentsAuthoprization = vm.CommentsAuthorization;
                    ValeData.Modified_Date = DateTime.Now;
                    ValeData.Modified_User = CurrentUserId;
                    _ValesRepository.Edit(ValeData);

                    string PathFiles = CurrentPathFiles + CurrentCompanyId + @"\VALES\" + ValeData.Folio + @"\";
                    if (fileUpload != null)
                    {
                        foreach (var item in fileUpload)
                        {
                            if (item != null)
                            {
                                string fileName = item.FileName;


                                if (!Directory.Exists(PathFiles))
                                    Directory.CreateDirectory(PathFiles);


                                item.SaveAs(PathFiles + fileName);


                                Vales_File NewFile = new Vales_File
                                {
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now,
                                    Name = fileName
                                };

                                ValeData.Vales_File.Add(NewFile);
                            }


                        }
                    }

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0} vale", Resource.Authorize);
            ViewBag.Action = "Authorize";
            ViewBag.ActionMenuUrl = "/Bank/Vales/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ClassificationVale = _IComboBox.GetClassificationVale(CurrentCompanyId, true);


            return View("Vale", vm);
        }

        public ActionResult Detail(int Id)
        {
           var ValeData= _ValesRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (ValeData == null)
                return RedirectToAction("Index");

            var VM = new ValesVM(ValeData);

            ViewBag.Title = string.Format("{0} vale", Resource.Detail);
            ViewBag.Action = "Detail";
            ViewBag.ActionMenuUrl = "/Bank/Vales/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.ClassificationVale = _IComboBox.GetClassificationVale(CurrentCompanyId, true);

            return View("Vale", VM);
        }

        public ActionResult Assign(int Id)
        {
            var ValeData = _ValesRepository.GetSingle(a => a.Id == Id &&
                                                           (a.Status == StatusVale.Unassigned || a.Status == StatusVale.Created) &&
                                                           a.Cat_CompanyId_FK == CurrentCompanyId);
            if (ValeData == null)
                return RedirectToAction("Index");

            var VM = new ValesVM(ValeData);

            ViewBag.Title = string.Format("{0} vale", Resource.Edit);
            ViewBag.Action = "Assign";
            ViewBag.ActionMenuUrl = "/Bank/Vales/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClassificationVale = _IComboBox.GetClassificationVale(CurrentCompanyId, true);

            return View("Vale", VM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Assign(ValesVM vm)
        {
            ViewBag.ActionMenuUrl = "/Bank/Vales/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                var ValeData = _ValesRepository.GetSingle(a => a.Id == vm.Id &&
                                                     (a.Status == StatusVale.Unassigned ||
                                                     a.Status == StatusVale.Created) &&
                                                     a.Cat_CompanyId_FK == CurrentCompanyId);

                switch (vm.AppliesTo)
                {
                    case ValeApplyTo.PurchaseOrder:
                        ValeData.PO_PurchaseOrderId_FK = vm.PO_PurchaseOrderId;
                        break;
                    case ValeApplyTo.SaleOrder:
                        ValeData.PIC_PickingListId_FK = vm.PIC_PickingListId;
                        break;

                }
                if(ValeData.Status==StatusVale.Unassigned)
                    ValeData.Status = StatusVale.Authorized;

                ValeData.Modified_Date = DateTime.Now;
                ValeData.Modified_User = CurrentUserId;
                _ValesRepository.Edit(ValeData);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            ViewBag.Title = string.Format("{0} vale", Resource.Edit);
            ViewBag.Action = "Assign";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.ClassificationVale = _IComboBox.GetClassificationVale(CurrentCompanyId, true);

            return View("Vale", vm);
        }
        #endregion

        #region Ajax  
        public ActionResult GetPosByProvider(int Cat_ProviderId)
        {
            ICollection<SelectListItem> Result = new List<SelectListItem>();
         
            try
            {
                DateTime Start = DateTime.Now.AddDays(-20);
                DateTime End = DateTime.Now.AddDays(1);
                var POs = _PurchaseOrderRepository.FindBy(w => 
                                                                w.Created_Date>Start && 
                                                                w.Created_Date<End &&
                                                                w.Sys_PurchaseStatusId_FK == 24 && 
                                                                w.Cat_ProviderId_FK == Cat_ProviderId && 
                                                                w.Cat_CompanyId_FK == CurrentCompanyId)
                                                    .AsNoTracking()
                                                    .ToList();

                
                foreach (var item in POs)
                    Result.Add(new SelectListItem { 
                                                    Value = item.Id.ToString(), 
                                                    Text =string.Format("{0}{1}",item.Company.CompanyStartFolio.PrefixPurchaseOrder,item.Folio) 
                                                    });

            }
            catch
            {
            }
            return Json(Result);
        }
        public ActionResult GetPickingLisByCustomer(int CustomerId)
        {
            ICollection<SelectListItem> Result = new List<SelectListItem>();
            DateTime Start = DateTime.Now.AddDays(-20);
            DateTime End = DateTime.Now.AddDays(1);
            try
            {
                IEnumerable<int> status = new List<int>() { 100,110};
                
                var PickingData = _PickingListRepository.GetPickingList(Start, End, CustomerId, null, status, CurrentCompanyId, null)
                                                       .AsNoTracking()
                                                       .ToList();
                    


                foreach (var item in PickingData)
                    Result.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Sale.Company.CompanyStartFolio.PrefixPickingList + item.Folio });

            }
            catch
            {
            }
            return Json(Result);
        }

        public ActionResult CancelVale(int Id, string Comments)
        {  
            try
            {
                var ValeData = _ValesRepository.GetSingle(a => a.Id == Id &&
                                                                a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Status != StatusVale.Deposit &&
                                                               a.Status != StatusVale.Canceled);

                if (ValeData == null)
                    return Json(0);



                ValeData.Modified_Date = DateTime.Now;
                ValeData.Modified_User = CurrentUserId;

                ValeData.Status = StatusVale.Canceled;
                ValeData.CommentsAuthoprization += string.Format(" Cancelacion: {0}", Comments);

                _ValesRepository.Edit(ValeData);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch
            {
            }
            return Json(0);
        }



        public ActionResult DeleteImage(int Id)
        {
            try
            {
                var DataImage = _Vales_FileRepository.GetSingle(a => a.Id == Id);

                if (DataImage == null)
                    return Json(0);

                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "VALES", DataImage.Vales.Folio.ToString());
                string fullPath = Path.Combine(pathString, DataImage.Name);

                if (!System.IO.File.Exists(fullPath))
                    return Content(Resource.NotFound);

                System.IO.File.Delete(fullPath);

                _Vales_FileRepository.Delete(DataImage);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch
            {

                return Json(0);
            }

        }



        #endregion

        #region Private

        private IEnumerable<SelectListItem> GetStatusCbm
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "1" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "2" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "3" };
                yield return new SelectListItem { Text = Resource.BankDeposit, Value = "4" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "5" };
                yield return new SelectListItem { Text = Resource.Unassigned, Value = "6" };

            }
        }
        #endregion

    }
}