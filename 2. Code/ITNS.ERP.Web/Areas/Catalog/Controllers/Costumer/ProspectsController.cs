using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Services.DataToSync;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.Customer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Costumer
{
    public class ProspectsController : BaseController
    {

        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CustomerBillTo> _CustomerBillToRepository;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipToRepository;
        private readonly IDataToSync _IDataToSync;
        private readonly IComboBox _IComboBox;

        public ProspectsController(
              IEntityBaseRepository<Customer> CustomerRepository
            , IComboBox ComboBoxExtensions
             , IEntityBaseRepository<Company> CompanyRepository
             , IEntityBaseRepository<CustomerBillTo> CustomerBillToRepository
            , IEntityBaseRepository<CustomerShipTo> CustomerShipToRepository
            , IDataToSync iDataToSync
            , IComboBox IComboBox
            , IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _CustomerRepository = CustomerRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyRepository = CompanyRepository;
            _CustomerBillToRepository = CustomerBillToRepository;
            _CustomerShipToRepository = CustomerShipToRepository;
            _IDataToSync = iDataToSync;
            _IComboBox = IComboBox;
        }


        // GET: Catalog/Prospects
        public ActionResult Index()
        {
            ICollection<CustomerVM> Result = new List<CustomerVM>();

            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime DateEnd = DateTime.Now;

            try
            {

                int? PlazaId = null, ZonaId = null, BranchOfficeId = null, UserId = null;
                //var CustomerData = _CustomerRepository.GetCustomer(CurrentUserId, CurrentCompanyId, true, null, null,true).ToList();

                if (User.IsInRole("POS_Vendedor"))
                {
                    //UserId = CurrentUserId;
                    BranchOfficeId = CurrentUserWarehouseId;
                }
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;

                ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

                //foreach (var item in CustomerData)
                //    Result.Add(new CustomerVM(item));

            }
            catch (Exception e) { }
            ViewBag.PICK_automatico = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.ActionMenuUrl = "/Catalog/Prospects/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Type = CbmType;

            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? BranchOfficeId, TypeCustomer? Type)
        {
            ICollection<CustomerVM> Result = new List<CustomerVM>();

            try
            {

                int? PlazaId = null, ZonaId = null;

                if (User.IsInRole("POS_Vendedor"))
                {
                    //UserId = CurrentUserId;
                    BranchOfficeId = CurrentUserWarehouseId;
                }
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;
                ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

                var CustomerData = _CustomerRepository.GetCustomerProspect(CurrentUserId, DateStart, DateEnd,BranchOfficeId, CurrentCompanyId, true, null,null, Type);

                foreach (var item in CustomerData)
                    Result.Add(new CustomerVM(item));
            }
            catch (Exception e) { }
            ViewBag.PICK_automatico = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.ActionMenuUrl = "/Catalog/Prospects/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Type = CbmType;


            return View(Result);
        }


        public ActionResult Create()
        {
            ViewBag.UsoCFDI = _IComboBox.GetUsoCFDI(true);
            ViewBag.TaxRegimen = _IComboBox.GetSatTaxRegime(true);
            ViewBag.PaymentMethods = _IComboBox.GetPaymentMethod(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPay(true);
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Prospect;
            ViewBag.Action = "Create";
            return View();
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(ProspectVM vm)
        {
            if (vm.PhoneNumber==null)
                ModelState.AddModelError("PhoneNumber", Resource.Required);
            if (vm.Email == null)
                ModelState.AddModelError("Email", Resource.Required);
            if (vm.Name == null)
                ModelState.AddModelError("Name", Resource.Required);

            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                var CustomerData = _CustomerRepository.GetSearchCustomer(vm.RFC,vm.Email,vm.PhoneNumber);

                if (CustomerData != null)
                {
                    if(CustomerData.TypeCustomer==TypeCustomer.Prospect)
                        ModelState.AddModelError("", "El prospecto ya existe en la base de datos, favor de buscar por telefono, email o rfc para ubicarlo ");
                    else
                        ModelState.AddModelError("", "El cliente(mayoreo) ya existe en la base de datos, favor de buscar por telefono, email o rfc para ubicarlo ");
                }
                    

                if (!ModelState.IsValid)
                    goto _return;

               
                Customer NewProspect = new Customer();
                    NewProspect.UpdateProspect(vm, CurrentUserId, true, CurrentCompanyId,true);
                    NewProspect.Code = _CustomerRepository.NextCode(CurrentCompanyId, true).ToString();
                    NewProspect.ProspectBelongsBranchId_FK = CurrentUserWarehouseId;
                    _CustomerRepository.Add(NewProspect);
                    _unitOfWork.Commit();


                    return RedirectToAction("Index");
                
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }
           
          _return:
            ViewBag.Action = "Create";
            ViewBag.UsoCFDI = _IComboBox.GetUsoCFDI(true);
            ViewBag.TaxRegimen = _IComboBox.GetSatTaxRegime(true);
            ViewBag.PaymentMethods = _IComboBox.GetPaymentMethod(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPay(true);
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Prospect;
            return View("Create", vm);
        }
        public ActionResult Edit(int Id)
        {
            var Customer = _CustomerRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (Customer == null || Customer.InternalCustomerCompany != null)
                return RedirectToAction("Index");

            ProspectVM vm = new ProspectVM(Customer)
            {
                AutogenerateFoliolCode = _CompanyRepository.CodeAutogenerateCustomer(CurrentCompanyId)
            };

            ViewBag.Title = Resource.Edit + " " + Resource.Customer + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.UsoCFDI = _IComboBox.GetUsoCFDI(true);
            ViewBag.TaxRegimen = _IComboBox.GetSatTaxRegime(true);
            ViewBag.PaymentMethods = _IComboBox.GetPaymentMethod(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPay(true);
            ViewBag.ActionMenuUrl = "/Catalog/Prospects/Index";
            ViewBag.ActionMenuOperation = "Edit";
     

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProspectVM vm)
        {
            try
            {
                ViewBag.ActionMenuUrl = "/Catalog/Prospects/Index";
                ViewBag.ActionMenuOperation = "Edit";

                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Supervisor"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                if (vm.Code != "" || vm.Code != null)
                {
                    if (_CustomerRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);
                }

                var Customer = _CustomerRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Customer == null)
                    return RedirectToAction("Index");

          



                if (ModelState.IsValid)
                {
                    vm.Code = !vm.AutogenerateFoliolCode ? vm.Code : _CustomerRepository.NextCode(CurrentCompanyId).ToString();



                    var BillTo = _CustomerBillToRepository.GetSingle(a => a.Cat_CustomerId_FK == Customer.Id);
                    bool Prospect = vm.TypeCustome == TypeCustomer.Prospect;


                    Customer.UpdateProspect(vm, CurrentUserId, false, CurrentCompanyId, Prospect);

                





                    _unitOfWork.Commit();
                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.Customer, Customer.Id, CurrentUserId, CurrentCompanyId);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Customer + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.UsoCFDI = _IComboBox.GetUsoCFDI(true);
            ViewBag.TaxRegimen = _IComboBox.GetSatTaxRegime(true);
            ViewBag.PaymentMethods = _IComboBox.GetPaymentMethod(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPay(true);
            ViewBag.ActionMenuUrl = "/Catalog/Prospects/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        public ActionResult Detail(int Id)
        {
            ProspectVM vm = new ProspectVM();

            try
            {
                var Customer = _CustomerRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                vm = new ProspectVM(Customer);
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Title = Resource.Detail + " " + Resource.Customer + ": " + vm.Name;
            ViewBag.ActionMenuUrl = "/Catalog/Prospects/Index";
            ViewBag.Action = "Detail";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DeleteButton = false;

            ViewBag.UsoCFDI = _IComboBox.GetUsoCFDI(true);
            ViewBag.TaxRegimen = _IComboBox.GetSatTaxRegime(true);
            ViewBag.PaymentMethods = _IComboBox.GetPaymentMethod(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPay(true);
            //nombre de controlador
            return View("Create", vm);
        }

        public ActionResult CustomerTags()
        {
            return View();
        }


        #region Ajax

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult CreateProspect(ProspectVM vm)
        {
            try
            {
                vm.Code = _CustomerRepository.NextCode(CurrentCompanyId, true).ToString();

                Customer NewProspect = new Customer();
                NewProspect.UpdateProspect(vm, CurrentUserId, true, CurrentCompanyId,true);
                _CustomerRepository.Add(NewProspect);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }


        }



        #region Ajax

        [HttpPost]
        public ActionResult GetStatesForCountry(int country)
        {
            return Json(_ComboBoxExtensions.GetState(country, true));
        }

        [HttpPost]
        public ActionResult GetCitysForState(int state)
        {
            return Json(_ComboBoxExtensions.GetCity(state, true));
        }

        [HttpPost]
        public ActionResult GetShipTo(int shipTo)
        {
            try
            {
                var ShipTo = _CustomerShipToRepository.GetSingle(a => a.Id == shipTo && a.SellerCenterId_FK == null);
                if (ShipTo == null)
                    return Json(0);

                return Json(new CustomerShipToVM(ShipTo));
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetAllShipTo(int Cat_CustomerId)
        {
            try
            {
                var ShipTo = _CustomerShipToRepository.FindBy(a => a.Cat_CustomerId_FK == Cat_CustomerId && a.SellerCenterId_FK == null);
                if (ShipTo == null)
                    return Json(0);

                List<CustomerShipToVM> lst = new List<CustomerShipToVM>();
                foreach (var item in ShipTo)
                    lst.Add(new CustomerShipToVM(item));

                return Json(lst);
            }
            catch
            {
                return Json(0);
            }
        }

        public ActionResult UpdateShipTo(CustomerShipToVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var shipto = _CustomerShipToRepository.GetAll().Where(a => a.Cat_CustomerId_FK == vm.Cat_CustomerId && a.Active && a.SellerCenterId_FK == null).Count();
                    if (shipto == 1 && !vm.Active)
                        return Json("-1");

                    var ShipTo = _CustomerShipToRepository.GetSingle(a => a.Id == vm.Id);
                    if (ShipTo == null)
                        return Json(0);

                    ShipTo.UpdateCustomerShipTo(vm, CurrentUserId, false);
                    _unitOfWork.Commit();

                    return Json(1);
                }
                return Json(0);
            }
            catch
            {
                return Json(0);
            }
        }

        public ActionResult AddShipTo(CustomerShipToVM vm)
        {
            try
            {
                if (vm.Cat_CustomerId == null)
                    return Json(0);

                if (ModelState.IsValid)
                {
                    CustomerShipTo NewShipTo = new CustomerShipTo();
                    NewShipTo.UpdateCustomerShipTo(vm, CurrentUserId, true);

                    _CustomerShipToRepository.Add(NewShipTo);
                    _unitOfWork.Commit();

                    return Json(1);
                }

                return Json(0);
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }

        public ActionResult DeleteShipTo(int shipTo)
        {
            try
            {
                var ShipTo = _CustomerShipToRepository.GetSingle(a => a.Id == shipTo);
                if (ShipTo == null)
                    return Json(0);

                if (ShipTo.Sale.Any() || ShipTo.CFDI_Invoice.Any())
                {
                    ShipTo.Active = false;
                    _CustomerShipToRepository.Edit(ShipTo);
                }
                else
                    _CustomerShipToRepository.Delete(ShipTo);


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



        public ActionResult GetExcelProspect(DateTime DateStart, DateTime DateEnd, int? BranchOfficeId, TypeCustomer? Type)
        {
            try
            {
               

                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.RFC, typeof(string));
                DT.Columns.Add(Resource.PhoneNumber, typeof(string));
                DT.Columns.Add(Resource.Email, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(string.Format("{0}", Resource.LegalName), typeof(string));
                DT.Columns.Add(Resource.CustomerType, typeof(string));

                //DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.BranchOffice, typeof(string));
                DT.Columns.Add(Resource.User, typeof(string));
                DT.Columns.Add(Resource.CreatedDate, typeof(string));

                int? PlazaId = null, ZonaId = null;

                if (User.IsInRole("POS_Vendedor"))
                {
                    //UserId = CurrentUserId;
                    BranchOfficeId = CurrentUserWarehouseId;
                }
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;
                ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

                var CustomerData = _CustomerRepository.GetCustomerProspect(CurrentUserId, DateStart, DateEnd, BranchOfficeId, CurrentCompanyId, true, null, null, Type);



                foreach (var itemS in CustomerData)
                {
                    CustomerVM DataVM = new CustomerVM(itemS);
                    string LegalName = itemS.CustomerBillTo != null ? itemS.CustomerBillTo.LegalName : "";


                    DT.Rows.Add(
                        DataVM.Code,
                        DataVM.RFC,
                        DataVM.PhoneNumber,
                        DataVM.Email,
                        DataVM.Name,
                        LegalName,
                        DataVM.TypeCustomer,
                        //DataVM.Currency,
                        DataVM.BranchProspect,
                        DataVM.UserCreated,
                        DataVM.CreateAt
                        );
                }

                string FileName = string.Format("{0}", Resource.Prospects);
                byte[] FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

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






        private IEnumerable<SelectListItem> CbmType
        {
            get
            {

                yield return new SelectListItem { Text = "Prospecto", Value = "1" };
                yield return new SelectListItem { Text = "Contacto", Value = "2" };

            }
        }



        //private void NewProspect(ProspectVM vm, string ProspectName,
        // string PhoneNumber, string Email, string LastName, string MothersLastName, string Street, string Outdoor, string PostalCode, string Colony, int? Cat_CityId,
        // CustomerBillToVM CustomerBillToVM, int? SAT_UseOfCfdiId, int? SAT_TaxRegimeId, int? SAT_PaymentMethodId, int? SAT_WayToPayId)
        //{

        //    //if (CustomerBillToVM == null)
        //    //    _ProspectVM.CustomerBillTo = new ViewModels.Catalog.CustomerBillToVM();

        //    ProspectVM prospectVM = new ProspectVM(vm, vm.POSInvoiceDataVM?.CustomerBillToVM?.RFC)
        //    {
        //        Code = _CustomerRepository.NextCode(CurrentCompanyId, true).ToString(),
        //        Name = ProspectName + " " + LastName + " " + MothersLastName,
        //        Contact_Name = ProspectName + " " + LastName + " " + MothersLastName,
        //        PhoneNumber = PhoneNumber,
        //        Email = Email,
        //        Street = Street,
        //        OutdoorNumber = Outdoor,
        //        PostalCode = PostalCode,
        //        Colony = Colony,
        //        Cat_CityId = Cat_CityId,
        //        CustomerBillTo = CustomerBillToVM,
        //        Cat_SAT_UseCFDIId = SAT_UseOfCfdiId,
        //        SAT_TaxRegimeId = SAT_TaxRegimeId,
        //        Cat_SAT_WayToPayId = SAT_WayToPayId,
        //        Cat_SAT_PaymentMethodId = SAT_PaymentMethodId,





        //    };


        //    Customer NewProspect = new Customer();
        //    NewProspect.UpdateProspect(prospectVM, CurrentUserId, true, CurrentCompanyId);
        //    _CustomerRepository.Add(NewProspect);
        //    _unitOfWork.Commit();


        //}
    }
}