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
using ITNS.ERP.Web.ViewModels.Contract;
using ITNS.ERP.Web.ViewModels.Service.Folios;

namespace ITNS.ERP.Web.Areas.Service.Controllers
{
    public class ContractController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Model.Contract> _ContractRepository;
        private readonly IEntityBaseRepository<Model.Contract_File> _FileRepository;
        private readonly IEntityBaseRepository<Model.Contract_Contact> _ContactRepository;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<Model.Warehouse_LotItem> _Warehouse_LotItem;
        private readonly IEntityBaseRepository<Model.Contract_Series> _Contract_Series;
        private readonly IEntityBaseRepository<Model.Appoiment_Folios> _Appoiment_FoliosRepository;
        private readonly IEntityBaseRepository<Model.User> _UserRepository;
        #endregion

        #region Constructor 
        public ContractController(IEntityBaseRepository<Model.Contract> ContractRepository
          , IEntityBaseRepository<Model.Contract_File> FileRepository
          , IEntityBaseRepository<Model.Contract_Contact> ContactRepository
          , IEntityBaseRepository<Model.Warehouse_LotItem> Warehouse_LotItem
          , IEntityBaseRepository<Model.Contract_Series> Contract_Series
          , IEntityBaseRepository<Model.Appoiment_Folios> Appoiment_FoliosRepository
          , IEntityBaseRepository<Model.User> UserRepository
          , INotificationServices NotificationServices, IComboBox IComboBox, IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _ContractRepository = ContractRepository;
            _FileRepository = FileRepository;
            _ContactRepository = ContactRepository;
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices;
            _Warehouse_LotItem = Warehouse_LotItem;
            _Contract_Series = Contract_Series;
            _Appoiment_FoliosRepository = Appoiment_FoliosRepository;
            _UserRepository = UserRepository;
        }
        #endregion

        // GET: Contract/Contract
        #region Actions
        [CustomActionFilter]
        public ActionResult Index()
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");

            //ZohoSync zs = new ZohoSync();
            //zs.SyncData(CurrentCompanyId, CurrentUserId);

            //Helpers.Zoho.ZohoCRM(CurrentCompanyId, CurrentUserId);

            //Helpers.Zoho.RefreshAccessToken();

            //NetsuitSync ns = new NetsuitSync();
            //ns.SyncDataClientes(CurrentCompanyId, CurrentUserId);

            ICollection<ContractVM> Result = new List<ContractVM>();
            //ViewBag.ActionMenuUrl = "/Contract/Contract/Index";
            ViewBag.ActionMenuOperation = "Detail";

            try
            {
                foreach (var item in _ContractRepository.GetAll().OrderBy(x => x.EndDate))
                    Result.Add(new ContractVM(item));

            }
            catch { }
            ViewBag.Status = _IComboBox.GetContractStatus();
            ViewBag.CotractNumber = _IComboBox.GetTypeContract(CurrentCompanyId, true);
            ViewBag.CustomerNumber = _IComboBox.GetCustomer(CurrentCompanyId, true);
            //ViewBag.Serie = _IComboBox.GetSerial(CurrentCompanyId);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/Service/Contract/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View(Result);
        }

        [HttpPost]
        [CustomActionFilter]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Status, int? CotractNumber, int? CustomerNumber, int? Serie)
        {
            ViewBag.HD_Admin = User.IsInRole("Hd_Admin") || User.IsInRole("Admin");
            ICollection<ContractVM> Result = new List<ContractVM>();
            ViewBag.ActionMenuUrl = "/Service/Contract/Index";
            ViewBag.ActionMenuOperation = "Detail";

            try
            {
                //foreach (var item in _ContractRepository.GetAll())
                //    Result.Add(new ContractVM(item));

                var contract = _ContractRepository.GetAll()
                    .Where(a => (a.StartDate >= DateStart) && (a.EndDate <= DateEnd) &&

                    (Status == null || a.ContractStatusId_FK == Status) && (CotractNumber == null || a.TypeContractId_FK == CotractNumber)
                    && (CustomerNumber == null || a.CustomerId_FK == CustomerNumber)
                    //&& (Serie == null || a.WarehouseLotItemId_FK == Serie))
                    ).OrderBy(x => x.EndDate);
                foreach (var item in contract)
                    Result.Add(new ContractVM(item));
            }
            catch { }
            ViewBag.Status = _IComboBox.GetContractStatus();
            ViewBag.CotractNumber = _IComboBox.GetTypeContract(CurrentCompanyId, true);
            ViewBag.CustomerNumber = _IComboBox.GetCustomer(CurrentCompanyId, true);
            //ViewBag.Serie = _IComboBox.GetSerial(CurrentCompanyId);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            return View(Result);
        }
        public ActionResult Create()
        {
            //ViewBag.Title = Resource.Edit + " " + Resource.Classification1;
            ViewBag.TypeContract = _IComboBox.GetTypeContract(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Status = _IComboBox.GetContractStatus();
            ViewBag.Serie = _IComboBox.GetWarehouseItem(CurrentCompanyId, true, true);
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.Create, Resource.OperationsContract);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.datecreate = true;

            ViewBag.ActionMenuUrl = "/Service/Contract/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View();
        }

        [HttpPost]
        [CustomActionFilter]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ContractVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            //ViewBag.Title = Resource.Edit + " " + Resource.Classification1;

            try
            {
                if (vm.NoContract != null)
                    if (_ContractRepository.CodeExists(vm.NoContract, null, CurrentCompanyId))
                        ModelState.AddModelError("NoContract", Resource.CodeExists);
                if (ModelState.IsValid)
                {


                    Model.Contract NewContract = new Model.Contract();

                    NewContract.UpdateContract(vm, CurrentUserId, CurrentCompanyId, true);



                    if (fileUpload != null && fileUpload.Count > 0)
                    {

                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "CO");
                        Directory.CreateDirectory(pathString);
                        string Department = "";
                        int i = 0;
                        foreach (var File in fileUpload)
                        {
                            if (File != null)
                            {
                                string FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                File.SaveAs(physicalPath);

                                Contract_File PO_FIles = new Contract_File();
                                PO_FIles.AddContractFile(NewContract.Id, FileName, vm.ObservationsFiles[i], CurrentUserId);
                                _FileRepository.Add(PO_FIles);
                            }
                            i++;
                        }
                    }
                    _ContractRepository.Add(NewContract);
                    _unitOfWork.Commit();


                    return RedirectToAction("Index");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Se produjo un error: {0}", ex.Message);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("Excepción interna: {0}", ex.InnerException.Message);
                }
            }
            ViewBag.TypeContract = _IComboBox.GetTypeContract(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Status = _IComboBox.GetContractStatus();
            ViewBag.Serie = _IComboBox.GetWarehouseItem(CurrentCompanyId, true, true);
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.Create, Resource.OperationsContract);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.datecreate = true;

            ViewBag.ActionMenuUrl = "/Service/Contract/Index";
            ViewBag.ActionMenuOperation = "Write";


            return View("Create", vm);
        }
        public ActionResult Edit(int Id)
        {
            var updateContractRepository = _ContractRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (updateContractRepository == null)
                return RedirectToAction("Index");

            ContractVM Model = new ContractVM(updateContractRepository);
            //var whsId = (int)Model.Warehouseid;
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Action = "Edit";
            ViewBag.TypeContract = _IComboBox.GetTypeContract(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Status = _IComboBox.GetContractStatus();
            //ViewBag.Serie = _IComboBox.GetWarehouseItem(whsId, true, true);
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Edit, Resource.OperationsContract, Model.Prefix);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.datecreate = false;

            ViewBag.ActionMenuUrl = "/Service/Contract/Index";
            ViewBag.ActionMenuOperation = "Edit";


            return View("Create", Model);
        }



        [HttpPost]
        [CustomActionFilter]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ContractVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            try
            {

                var updateContractRepository = _ContractRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (updateContractRepository == null)
                    return RedirectToAction("Index");


                if (_ContractRepository.CodeExists(vm.NoContract, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("NoContract", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateContractRepository.UpdateContract(vm, CurrentUserId, CurrentCompanyId, false);
                    if (fileUpload != null && fileUpload.Count > 0)
                    {

                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "CO");
                        Directory.CreateDirectory(pathString);
                        string Department = "";
                        int i = 0;
                        foreach (var File in fileUpload)
                        {
                            if (File != null)
                            {
                                string FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                File.SaveAs(physicalPath);

                                Contract_File PO_FIles = new Contract_File();
                                PO_FIles.AddContractFile(updateContractRepository.Id, FileName, vm.ObservationsFiles[i], CurrentUserId);
                                _FileRepository.Add(PO_FIles);
                            }
                            i++;
                        }
                    }

                    _ContractRepository.Edit(updateContractRepository);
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
            ViewBag.Action = "Create";
            ViewBag.TypeContract = _IComboBox.GetTypeContract(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Status = _IComboBox.GetContractStatus();
            ViewBag.Serie = _IComboBox.GetWarehouseItem(CurrentCompanyId, true, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Edit, Resource.OperationsContract, vm.Prefix);
            ViewBag.datecreate = false;
            ViewBag.ActionMenuUrl = "/Service/Contract/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }


        public ActionResult Detail(int Id)
        {
            ContractVM CVM = new ContractVM();
            try
            {
                var vnc = _ContractRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (vnc == null || vnc.Companyd_FK != CurrentCompanyId)
                    return RedirectToAction("Index");

                //if (!vnc)
                //    return RedirectToAction("Detail", new { NoContract });

                CVM = new ContractVM(vnc);
            }
            catch { }


            ViewBag.TypeContract = _IComboBox.GetTypeContract(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Status = _IComboBox.GetContractStatus();
            ViewBag.Serie = _IComboBox.GetWarehouseItem(CurrentCompanyId, true, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.datecreate = false;
            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Detail, Resource.OperationsContract, CVM.Prefix);

            ViewBag.ActionMenuUrl = "/Service/Contract/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View("Create", CVM);
        }

        public ActionResult ControlViews(int Id) 
        {

            ICollection<ContractVM> Result = new List<ContractVM>();
            //ViewBag.ActionMenuUrl = "/Contract/Contract/Index";
            //ViewBag.ActionMenuOperation = "Detail";

            //try
            //{
            //    foreach (var item in _ContractRepository.GetAll().OrderBy(x => x.EndDate))
            //        Result.Add(new ContractVM(item));

            //}
            //catch { }

            ICollection <Appoiment_FoliosVM> CVM = new List<Appoiment_FoliosVM>();
            try
            {
                
                //var appointment = _Appoiment_FoliosRepository.FindBy(x => x.Folios.Contract_SeriesId_Fk == Id && x.Folios.EstatusId_Fk==7);

                var appointment = _Appoiment_FoliosRepository
               .FindBy(x => x.Folios.Contract_SeriesId_Fk == Id && x.Folios.EstatusId_Fk == 7)
                .GroupBy(x => x.FoliosId_Fk)  // Agrupar por el campo "Folio"
                .Select(group => group.OrderByDescending(x => x.Created_Date).FirstOrDefault())  // Seleccionar el registro más reciente de cada grupo
                .ToList();

                if (appointment == null)
                    return RedirectToAction("Index");

                foreach (var item in appointment)
                    //var UserId = _UserRepository.FindBy(x => x.Technical.Select(c => c.UserId_Fk).FirstOrDefault();
                //item.Folios.AssignedTechnicians
                    CVM.Add(new Appoiment_FoliosVM(item));

                //CVM = new Appoiment_FoliosVM(appointment);
            }
            catch (Exception)
            {

                throw;
            }
            return View("pvView", CVM);
        }



        //crear otro controlador lista de contactos
        //[HttpGet]
        //[CustomActionFilter]
        //public ActionResult lst(int Id)
        //{
        //    var contactos = _ContactRepository.GetAll().FirstOrDefault(a => a.ContractId_FK == Id);
        //    var contactos = new { Name = "Juan", Phone = 86478569 };
        //   var result = new JsonResult { Data = contactos };
        //    return result;
        //}
        //public ActionResult Eliminar(int IdC, int Id)
        //{
        //    var updateContactRepository = _ContactRepository.GetAll().FirstOrDefault(a => a.Id == Id);

        //    if (updateContactRepository == null)
        //        return RedirectToAction("Index");

        //    _ContactRepository.Delete(updateContactRepository);
        //    _unitOfWork.Commit();
        //    var VM = _ContractRepository.GetAll().FirstOrDefault(a => a.Id == IdC);
        //    ContractVM Model = new ContractVM(VM);
        //    ViewBag.TypeContract = _IComboBox.GetTypeContract(CurrentCompanyId, true);
        //    ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
        //    ViewBag.Status = _IComboBox.GetContractStatus();
        //    ViewBag.Serie = _IComboBox.GetWarehouseItem(CurrentCompanyId, true, true);

        //    ViewBag.Action = "Eliminar";
        //    ViewBag.datecreate = false;
        //    return RedirectToAction("Edit", new RouteValueDictionary { { "Id", IdC } });
        //}

        public ActionResult DownloadFiles(int Id)
        {

            try
            {
                var FileData = _FileRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (FileData == null)
                    return null;

                string fullPath = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "CO", FileData.Name); ;
                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FileData.Name);
            }
            catch
            {
                return Content("No file name provided");
            }
        }


        #endregion

        #region Notification
        public ActionResult send(List<int> Ids)
        {

            try
            {
                //Ids = new List<int>();
                //Ids.Add(2028);
                //Ids.Add(2019);

                foreach (var item in Ids)
                {
                    _NotificationServices.Expiration(item);
                }

            }
            catch
            {
                return Json(0);
            }
            return Json(1);
        }

        #endregion



        #region Ajaxs

        public ActionResult sync()
        {
            try
            {
                Helpers.Zoho.ZohoCRM(CurrentCompanyId, CurrentUserId);
                return Json(1);

            }
            catch (Exception w)
            {
                Console.WriteLine(w);
                return Json(0);
            }
        }
          

        [HttpPost]
        public ActionResult SaveFile(FilesVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            
            if (fileUpload != null && fileUpload.Count > 0)
            {
                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "CO");
                Directory.CreateDirectory(pathString);
                string Department = "";
                int i = 0;
                int Id = vm.Id;
                foreach (var File in fileUpload)
                {
                    if (File != null)
                    {
                        string FileName = Department + Path.GetFileName(File.FileName);
                        var physicalPath = Path.Combine(pathString, FileName);
                        File.SaveAs(physicalPath);

                        Contract_File PO_FIles = new Contract_File
                        {
                            Contract_SeriesId_FK = Id, // Assuming FilesVM has a property named "Id" representing Contract_SeriesId_FK
                            Name = FileName,
                            Comment = vm.ObservationsFiles[i], // Assuming vm has a property named "ObservationsFiles" containing comments
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now
                    };

                        _FileRepository.Add(PO_FIles);
                    }
                    i++;
                }

                _unitOfWork.Commit();
                return Json(new { success = true });
            }

            return View("Error");
        }

        [HttpPost]
        public ActionResult ValidateSerie(int wli)
        {
            var contractExists = _Contract_Series
            .GetSingle(cs => cs.WarehouseLotItemId_FK == wli &&
                     cs.Contract.ContractStatusId_FK == 1);


            if (contractExists!=null)
            {
                return Json(1);
            }

            return Json(0);
        }

        public ActionResult GetDocumentsBySerie(int Id, int? ContractId)
        {
            try
            {
                ICollection<Contract_FileVM> Result = new List<Contract_FileVM>();
                var file = _FileRepository.FindBy(a => a.Contract_SeriesId_FK == Id);
                if (file != null)
                {
                    foreach (var item in file)
                    {
                        Result.Add(new Contract_FileVM(item));
                    }

                    return Json(Result); // Mover el return aquí para devolver todos los archivos encontrados.
                }

                return Json(0);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        public ActionResult GetArticleForWarehosue(int warehouse)
        {

            return Json(_IComboBox.GetWarehouseItemForLot(warehouse));
        }

        public ActionResult getInfoArticle(int WarehouseLotItemId)
        {
            try
            {
                var item = _Warehouse_LotItem.GetSingle(a => a.Id == WarehouseLotItemId);
                //var item = _Contract_Series.GetSingle(a => a.Warehouse_LotItem.Id== WarehouseLotItemId);
                if (item == null)
                    return Json(0);

                ArticleContractVM av = new ArticleContractVM(item);

                return Json(av);

            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult DeleteContact(List<int> contactDelete)
        {
            if (contactDelete != null && contactDelete.Count > 0)
            {
                foreach (var contactId in contactDelete)
                {
                    var contactToDelete = _ContactRepository.GetSingle(a => a.Id == contactId);
                    if (contactToDelete != null)
                    {
                        // Eliminar el registro de la base de datos
                        _ContactRepository.Delete(contactToDelete);
                        _unitOfWork.Commit();
                    }
                }
            }
            return RedirectToAction("Index");
        }


        #endregion






        #region API zoho





        #endregion



    }
}