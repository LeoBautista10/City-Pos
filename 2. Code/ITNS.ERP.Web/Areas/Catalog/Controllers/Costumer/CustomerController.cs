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
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using System.Data;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class CustomerController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CustomerBillTo> _CustomerBillToRepository;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipToRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<UserInCharge> _UserInChargeRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly IDataToSync _IDataToSync;
        private readonly Sqids.SqidsEncoder _sqids;
        #endregion

        #region Constructor
        public CustomerController(IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<CustomerBillTo> CustomerBillToRepository
            , IEntityBaseRepository<CustomerShipTo> CustomerShipToRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<UserInCharge> UserInChargeRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
             , IEntityBaseRepository<SaleItem> SaleItemRepository
            , IComboBox ComboBoxExtensions
            ,IDataToSync iDataToSync
              , Sqids.SqidsEncoder sqids
            , IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _CustomerRepository = CustomerRepository;
            _CustomerBillToRepository = CustomerBillToRepository;
            _CustomerShipToRepository = CustomerShipToRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyRepository = CompanyRepository;
            _IDataToSync = iDataToSync;
            _UserInChargeRepository = UserInChargeRepository;
            _SaleRepository = SaleRepository;
            _sqids = sqids;
            _ParameterRepository = ParameterRepository;
            _SaleItemRepository = SaleItemRepository;
            

        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ICollection<CustomerVM> Result = new List<CustomerVM>();

            try
            {
                int? SellerId = null;

                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;

                var listUserChildIds = _UserInChargeRepository
                        .FindBy(x => x.UserParentId_FK == CurrentUserId)
                        .Select(x => x.UserChildId_Fk)
                        .ToList();


                var CustomerData = _CustomerRepository.GetCustomer(CurrentUserId, CurrentCompanyId, true, SellerId, listUserChildIds, TypeCustomer.Customer).Where(w=> w.Active==true);
                                                      


                foreach (var item in CustomerData)
                    Result.Add(new CustomerVM(item) { Id_Encode = _sqids.Encode(item.Code.ToInt32()) });
                

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo  Cliente ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");


            }
            catch (Exception e) { }
            ViewBag.PICK_automatico = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.ActionMenuUrl = "/Catalog/Customer/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            //ViewBag.Seller = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            ViewBag.Seller = _ComboBoxExtensions.GetUserByRole(CurrentCompanyId);
            ViewBag.PaymentDays = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            
            ViewBag.Admin = User.IsInRole("Admin");
            ViewBag.CustomerEncode = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.EncodedCodeCustomer ;
            ViewBag.AutomaticInvoiceCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutomaticInvoice;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? CurrencyId, int? SellerId, int? PaymentDays, bool? Foreign, bool? ExcededCredit, bool Active, bool? AutomaticInvoice, bool? Suspended, bool? SuspendedOVRequerid, bool? SuspendedBilling)
        {
            List<CustomerVM> Result = new List<CustomerVM>();
            try
            {
                //add
                
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;

                foreach (var item in _CustomerRepository.GetCustomerWithFilter(CurrentCompanyId, CurrencyId, SellerId, PaymentDays, Foreign, Active, AutomaticInvoice, Suspended, SuspendedOVRequerid, SuspendedBilling, TypeCustomer.Customer))
                    Result.Add(new CustomerVM(item) { Id_Encode = _sqids.Encode(item.Code.ToInt32()) });




                if (ExcededCredit != null)
                {
                    List<CustomerVM> dataRes = Result.Where(a => a.CreditLimit && a.CreditExceded == ExcededCredit.Value).ToList();
                    Result = dataRes;
                }
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Clientes ; CurrencyId:" + CurrencyId + " SellerId:" + SellerId + " PaymentDays:"
                    + PaymentDays + " Foreign:" + Foreign + " ExcededCredit:" + ExcededCredit;
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.PICK_automatico = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.ActionMenuUrl = "/Catalog/Customer/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            //ViewBag.Seller = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            ViewBag.Seller = _ComboBoxExtensions.GetUserByRole(CurrentCompanyId);
            ViewBag.PaymentDays = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Admin = User.IsInRole("Admin");
            ViewBag.CustomerEncode = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.EncodedCodeCustomer;
            ViewBag.AutomaticInvoiceCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutomaticInvoice;
            return View(Result);
        }
         
        public ActionResult Create()
        {

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;
            ViewBag.Action = "Create";
            //nombre de controlador
           
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            //ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByRole(CurrentCompanyId);
            //ViewBag.Companies = _ComboBoxExtensions.GetCompany(null, true);
            ViewBag.PayMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.SatUsoCFDI = _ComboBoxExtensions.GetUsoCFDI(true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.TypeOperation = _ComboBoxExtensions.GetTypeOperation( true);
            ViewBag.LegendInvoice = _ComboBoxExtensions.GetLegendForInvoice(true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.CustomerType = _ComboBoxExtensions.GetCustomerType(CurrentCompanyId, true);
            ViewBag.AccountUSD = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _ComboBoxExtensions.GetSatTaxRegime(true);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.PricesList = _ComboBoxExtensions.GetPricesList(CurrentCompanyId, true,true,true);
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();

            CustomerVM vM = new CustomerVM
            {
                ReportES_IN = true,
                AutogenerateFoliolCode = _CompanyRepository.CodeAutogenerateCustomer(CurrentCompanyId)
            };

            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
            ViewBag.ActionMenuUrl = "/Catalog/Customer/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.AutomaticInvoiceCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutomaticInvoice;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            if (InEnglish)
                vM.Cat_CurrencyId = int.Parse(((IEnumerable<SelectListItem>)ViewBag.Currency).First().Value);


            return View("Customer", vM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CustomerVM vm)
        {
            try
            {
                ViewBag.ActionMenuUrl = "/Catalog/Customer/Index";
                ViewBag.ActionMenuOperation = "Write";

                if (ModelState.IsValid)
                {
                    if (vm.Code != "" || vm.Code != null)
                    {
                        if (_CustomerRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                            ModelState.AddModelError("Code", Resource.CodeExists);
                    }

                    if (_CustomerRepository.RFCExists(vm.RFC, null, CurrentCompanyId))
                        ModelState.AddModelError("RFC", Resource.CodeExists);

                }



                if (ModelState.IsValid)
                {

                    vm.Code = !vm.AutogenerateFoliolCode ? vm.Code : _CustomerRepository.NextCode(CurrentCompanyId).ToString();

                    vm.Cat_CompanyId = CurrentCompanyId;
                    Customer NewCustomer = new Customer();
                    NewCustomer.UpdateCustomer(vm, CurrentUserId, true);

                    if (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin") || User.IsInRole("LimiteCredito_cliente")) {
                        NewCustomer.SuspendedBilling = vm.SuspendedBilling;
                        NewCustomer.Suspended = vm.Suspended;
                        NewCustomer.SuspendedOVRequerid = vm.SuspendedOVRequerid;

                        NewCustomer.CreditLimit = vm.CreditLimit;

                        NewCustomer.InsuranceCompanyCredit = vm.CreditLimit ? vm.InsuranceCompanyCredit : 0;
                        NewCustomer.ExtraCredit = vm.CreditLimit ? vm.ExtraCredit : 0;
                        var TotalExtraAseguradora = NewCustomer.InsuranceCompanyCredit + NewCustomer.ExtraCredit;
                        NewCustomer.CreditLimitValue = (decimal)(vm.CreditLimit ? TotalExtraAseguradora : 0);
                        NewCustomer.CreditUsed = 0;
                    }

                    CustomerBillTo NewCustomerBillTo = new CustomerBillTo();
                    NewCustomerBillTo.UpdateCustomerBillTo(vm.CustomerBillTo, CurrentUserId, NewCustomer.Id, true);

                    CustomerShipTo NewCustomerShipTo = new CustomerShipTo();
                    NewCustomerShipTo.NewCustomerShipTo(vm, NewCustomer.Id, CurrentUserId);


                    _CustomerRepository.Add(NewCustomer);
                    _CustomerBillToRepository.Add(NewCustomerBillTo);
                    _CustomerShipToRepository.Add(NewCustomerShipTo);

                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.Customer, NewCustomer.Id, CurrentUserId, CurrentCompanyId);


                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }

            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;
            ViewBag.Action = "Create";
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            //ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByRole(CurrentCompanyId);
            //ViewBag.Companies = _ComboBoxExtensions.GetCompany(null, true);
            ViewBag.PayMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.SatUsoCFDI = _ComboBoxExtensions.GetUsoCFDI(true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.TypeOperation = _ComboBoxExtensions.GetTypeOperation( true);
            ViewBag.LegendInvoice = _ComboBoxExtensions.GetLegendForInvoice(true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
            ViewBag.CustomerType = _ComboBoxExtensions.GetCustomerType(CurrentCompanyId, true);
            ViewBag.AccountUSD = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _ComboBoxExtensions.GetSatTaxRegime(true);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.AutomaticInvoiceCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutomaticInvoice;
            ViewBag.PricesList = _ComboBoxExtensions.GetPricesList(CurrentCompanyId, true, true, true);
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            if (InEnglish)
                vm.Cat_CurrencyId = int.Parse(((IEnumerable<SelectListItem>)ViewBag.Currency).First().Value);
            //nombre de controlador

            return View("Customer", vm);
        }

        public ActionResult Edit(int Id)
        {
            var Customer = _CustomerRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (Customer == null || Customer.InternalCustomerCompany != null)
                return RedirectToAction("Index");

            CustomerVM vm = new CustomerVM(Customer)
            {
                AutogenerateFoliolCode = _CompanyRepository.CodeAutogenerateCustomer(CurrentCompanyId)
            };

            ViewBag.Title = Resource.Edit + " " + Resource.Customer + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            //ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByRole(CurrentCompanyId);
            //ViewBag.Companies = _ComboBoxExtensions.GetCompany(null, true);
            ViewBag.PayMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.SatUsoCFDI = _ComboBoxExtensions.GetUsoCFDI(true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.TypeOperation = _ComboBoxExtensions.GetTypeOperation( true);
            ViewBag.LegendInvoice = _ComboBoxExtensions.GetLegendForInvoice(true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
            ViewBag.CustomerType = _ComboBoxExtensions.GetCustomerType(CurrentCompanyId, true);
            ViewBag.AccountUSD = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _ComboBoxExtensions.GetSatTaxRegime(true);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);

            ViewBag.PricesList = _ComboBoxExtensions.GetPricesList(CurrentCompanyId, true, true, true);
            bool Admin = true;
            if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                Admin = true;

            ViewBag.AdminOrCXC = Admin;
            ViewBag.ActionMenuUrl = "/Catalog/Customer/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.AutomaticInvoiceCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutomaticInvoice;
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            //nombre de controlador

            return View("Customer", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CustomerVM vm)
        {
            try
            {
                ViewBag.ActionMenuUrl = "/Catalog/Customer/Index";
                ViewBag.ActionMenuOperation = "Edit";

                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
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

                if (Customer.CreditLimit)
                {
                    var TotalCreditos = (vm.CreditLimit ? vm.InsuranceCompanyCredit : 0) + (vm.CreditLimit ? vm.ExtraCredit : 0);

                    if (TotalCreditos != Customer.CreditLimitValue)
                    {
                        if (!vm.CreditLimit && Customer.CreditUsed > 0)
                            ModelState.AddModelError("CreditLimit", Resource.Required);



                        if (!User.IsInRole("Contralor") && !User.IsInRole("Admin") && !User.IsInRole("AdminCompania") && !User.IsInRole("LimiteCredito_cliente"))
                        {
                            if (TotalCreditos < Customer.CreditUsed)
                                ModelState.AddModelError("CreditLimitValue", Resource.GreaterThanOrEqualTo + " " + Resource.CreditLimit + " " + Resource.Used);
                        }

                    }
                   
                }



                if (ModelState.IsValid)
                {
                    vm.Code = !vm.AutogenerateFoliolCode ? vm.Code : _CustomerRepository.NextCode(CurrentCompanyId).ToString();



                    var BillTo = _CustomerBillToRepository.GetSingle(a => a.Cat_CustomerId_FK == Customer.Id);

                    Customer.UpdateCustomer(vm, CurrentUserId, false);

                    if (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin") || User.IsInRole("LimiteCredito_cliente"))
                    {
                        Customer.SuspendedBilling = vm.SuspendedBilling;
                        Customer.Suspended = vm.Suspended;
                        Customer.SuspendedOVRequerid = vm.SuspendedOVRequerid;

                        //if (!(vm.CreditLimitValue < Customer.CreditUsed))  
                        //{
                        Customer.CreditLimit = vm.CreditLimit;
                        Customer.InsuranceCompanyCredit = vm.CreditLimit ? vm.InsuranceCompanyCredit : 0;
                        Customer.ExtraCredit = vm.CreditLimit ? vm.ExtraCredit : 0;
                        var TotalExtraAseguradora = Customer.InsuranceCompanyCredit + Customer.ExtraCredit;
                        Customer.CreditLimitValue = (decimal)(vm.CreditLimit ? TotalExtraAseguradora : 0);
                        //}
                        //Customer.CreditUsed = 0;
                    }


                    if (Customer.CustomerBillTo == null)
                    {
                        CustomerBillTo billTo = new CustomerBillTo();
                        billTo.UpdateCustomerBillTo(vm.CustomerBillTo, CurrentUserId, Customer.Id, true);
                        _CustomerBillToRepository.Add(billTo);
                    }
                    else
                        BillTo.UpdateCustomerBillTo(vm.CustomerBillTo, CurrentUserId, Customer.Id, false);

                    if (vm.Suspended && vm.SuspendedBilling)
                    {
                        var ListOC = _SaleRepository.FindBy(X => X.Cat_CustomerId_FK == vm.Id && X.SA_StatusId_FK == 1).ToList();
                        foreach (var item in ListOC)
                        {

                            item.SA_StatusId_FK = 8;
                            item.Modified_Date = DateTime.Now;
                            item.Modified_User = CurrentUserId;

                            _SaleRepository.Edit(item);
                        }


                    }
                    else if (!vm.Suspended && !vm.SuspendedBilling)
                    {
                        var ListOC = _SaleRepository.FindBy(X => X.Cat_CustomerId_FK == vm.Id && X.SA_StatusId_FK == 8).ToList();
                        foreach (var item in ListOC)
                        {

                            item.SA_StatusId_FK = 1;
                            item.Modified_Date = DateTime.Now;
                            item.Modified_User = CurrentUserId;

                            _SaleRepository.Edit(item);
                        }
                    }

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
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            //ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByRole(CurrentCompanyId);
            // ViewBag.Companies = _ComboBoxExtensions.GetCompany(null, true);
            ViewBag.PayMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.SatUsoCFDI = _ComboBoxExtensions.GetUsoCFDI(true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.TypeOperation = _ComboBoxExtensions.GetTypeOperation( true);
            ViewBag.LegendInvoice = _ComboBoxExtensions.GetLegendForInvoice(true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
            ViewBag.CustomerType = _ComboBoxExtensions.GetCustomerType(CurrentCompanyId, true);
            ViewBag.AccountUSD = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _ComboBoxExtensions.GetSatTaxRegime(true);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.AutomaticInvoiceCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutomaticInvoice;
            ViewBag.PricesList = _ComboBoxExtensions.GetPricesList(CurrentCompanyId, true, true, true);
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            //nombre de controlador

            return View("Customer", vm);
        }

        public ActionResult Detail(int Id)
        {
            CustomerVM vm = new CustomerVM();

            try
            {
                var Customer = _CustomerRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                vm = new CustomerVM(Customer);
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Title = Resource.Detail + " " + Resource.Customer + ": " + vm.Name;
            ViewBag.ActionMenuUrl = "/Catalog/Customer/Index";
            ViewBag.Action = "Detail";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DeleteButton = false;

            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            //ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByRole(CurrentCompanyId);
            ViewBag.PayMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.SatUsoCFDI = _ComboBoxExtensions.GetUsoCFDI(true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.TypeOperation = _ComboBoxExtensions.GetTypeOperation( true);
            ViewBag.LegendInvoice = _ComboBoxExtensions.GetLegendForInvoice(true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
            ViewBag.CustomerType = _ComboBoxExtensions.GetCustomerType(CurrentCompanyId, true);
            ViewBag.AccountUSD = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _ComboBoxExtensions.GetSatTaxRegime(null);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.AutomaticInvoiceCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutomaticInvoice;
            ViewBag.PricesList = _ComboBoxExtensions.GetPricesList(CurrentCompanyId, true, true, true);
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            //nombre de controlador

            return View("Detail", vm);
        }

        public ActionResult CustomerWithShipto()
        {
            ViewBag.CustomerId = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            List<CustomerVM> Result = new List<CustomerVM>();

            try
            {
                var customerData = _CustomerRepository.GetAll();

                foreach (var item in customerData)
                    Result.Add(new CustomerVM(item));

            }
            catch (Exception)
            {

                throw;
            }
            return View(Result);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CustomerWithShipto(int? CustomerId)
        {
            ViewBag.CustomerId = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            List<CustomerVM> Result = new List<CustomerVM>();

            try
            {
                var customerData = _CustomerRepository.GetAll()
                                                             .Where(m => (CustomerId == null || m.Id == CustomerId));


                foreach (var item in customerData)
                    Result.Add(new CustomerVM(item));

            }
            catch (Exception)
            {

                throw;
            }
            return View(Result);


        }

        [HttpGet]
        public ActionResult RecalculaCreditoUsado()
        {
            List<CustomerVM> customers = new List<CustomerVM>();
            try
            {
                _CustomerRepository.FindBy(
                                            a => a.Active && 
                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                            a.CreditLimit).ToList().ForEach(a => {
                                                var xx = new CustomerVM(a)
                                                {
                                                    Active = false
                                                };

                                                if (!xx.CreditUsedDB.Equals(xx.CreditUsed))
                                                    customers.Add(xx);
                                            });

            }
            catch (Exception)
            {

                throw;
            }
            
            return View(customers);
        }

        [HttpPost]
        public ActionResult RecalculaCreditoUsado(List<CustomerVM>  reca)
        {
            try
            {
                if (reca!=null && reca.Count > 0)
                {
                    foreach (var item in reca.Where(a => a.Active))
                    {
                        var CustomerData = _CustomerRepository.GetSingle(a => a.Id == item.Id && a.Active == true&& a.Cat_CompanyId_FK==CurrentCompanyId);

                        if (CustomerData != null)
                        {
                            CustomerData.CreditUsed = item.CreditUsed;
                            _CustomerRepository.Edit(CustomerData);
                            _unitOfWork.Commit();
                        }
                    }
                }
            }
            catch (Exception e)
            {

               
            }

            return View();
        }

        public ActionResult Clone(int Id)
        {
           var CustomerData= _CustomerRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            CustomerVM vm = new CustomerVM();

            if (CustomerData == null)
                return RedirectToAction("Index");

            vm = new CustomerVM(CustomerData);

            ViewBag.Title = Resource.Clone + " " + Resource.Customer + ": " + vm.Name;
            ViewBag.Action = "Create";
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            //ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.UserInCharge = _ComboBoxExtensions.GetUserByRole(CurrentCompanyId);
            ViewBag.PayMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.SatUsoCFDI = _ComboBoxExtensions.GetUsoCFDI(true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.TypeOperation = _ComboBoxExtensions.GetTypeOperation(true);
            ViewBag.LegendInvoice = _ComboBoxExtensions.GetLegendForInvoice(true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
            ViewBag.CustomerType = _ComboBoxExtensions.GetCustomerType(CurrentCompanyId, true);
            ViewBag.AccountUSD = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _ComboBoxExtensions.GetSatTaxRegime(null);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.AutomaticInvoiceCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutomaticInvoice;
            ViewBag.PricesList = _ComboBoxExtensions.GetPricesList(CurrentCompanyId, true, true, true);
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();

            bool Admin = true;
            if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                Admin = true;

            ViewBag.AdminOrCXC = Admin;
            ViewBag.ActionMenuUrl = "/Catalog/Customer/Index";
            ViewBag.ActionMenuOperation = "Create";
            ViewBag.AutomaticInvoiceCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutomaticInvoice;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            //nombre de controlador

            return View("Customer", vm);

            
            
        }

        public ActionResult GetExcelCustomers(int? CurrencyId, int? SellerId, int? PaymentDays, bool? Foreign, bool? ExcededCredit, bool Active, bool? AutomaticInvoice, bool? Suspended, bool? SuspendedOVRequerid, bool? SuspendedBilling)
        {

            try
            {
                DataTable DT = new DataTable();
                List<CustomerVM> Result = new List<CustomerVM>();

                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.RFC, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.LegalName, typeof(string));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.AccountingAccount, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.PaymentMethod, typeof(string));
                DT.Columns.Add(Resource.WayToPay, typeof(string));
                DT.Columns.Add(Resource.UseOfCFDI, typeof(string));
                DT.Columns.Add(Resource.DateOfLastInvoiceIssued, typeof(string));
                DT.Columns.Add(Resource.TaxRegime, typeof(string));

                DT.Columns.Add(string.Format("{0} {1}", Resource.Credit, Resource.Days), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Insurance2), typeof(decimal));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Extra), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Credit, Resource.Limit), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Credit, Resource.Invoiced), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1} {2}", Resource.Credit, Resource.Used, "(F+OV)"), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Credit, Resource.Available2), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Credit, Resource.Exceeded), typeof(string));

                DT.Columns.Add(Resource.Country, typeof(string));
                DT.Columns.Add(Resource.State, typeof(string));
                DT.Columns.Add(Resource.City, typeof(string));
                DT.Columns.Add(Resource.Street, typeof(string));
                DT.Columns.Add(Resource.OutdoorNumber, typeof(string));
                DT.Columns.Add(Resource.InteriorNumber, typeof(string));
                DT.Columns.Add(Resource.Colony, typeof(string));
                DT.Columns.Add(Resource.ZipCode, typeof(string));
                DT.Columns.Add(Resource.Email, typeof(string));
                DT.Columns.Add(Resource.Foreign, typeof(string));
                DT.Columns.Add(Resource.DateOfAdmission, typeof(string));
                DT.Columns.Add(Resource.Region, typeof(string));
                DT.Columns.Add(Resource.CustomerType, typeof(string));
                DT.Columns.Add(Resource.Comments, typeof(string));
                DT.Columns.Add(Resource.Active, typeof(string));



                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;

                foreach (var item in _CustomerRepository.GetCustomerWithFilter(CurrentCompanyId, CurrencyId, SellerId, PaymentDays, Foreign, Active, AutomaticInvoice, Suspended, SuspendedOVRequerid, SuspendedBilling, TypeCustomer.Customer))
                {
                    var DataVM = new CustomerVM(item) { Id_Encode = _sqids.Encode(item.Code.ToInt32()) };


                    if (ExcededCredit != null)
                    {
                        List<CustomerVM> dataRes = Result.Where(a => a.CreditLimit && a.CreditExceded == ExcededCredit.Value)
                            .OrderBy(a => a.Code)
                            .ToList();
                        Result = dataRes;
                    }


                    DT.Rows.Add(
                        DataVM.Code,
                        DataVM.RFC,
                        DataVM.Name,
                        DataVM.CustomerBillTo.LegalName,
                        DataVM.Currency,
                        DataVM.AccountingAccount,
                        DataVM.Seller,
                        DataVM.PaymentMethod,
                        DataVM.SAT_WayToPay,
                        DataVM.SAT_UseCDI,
                        DataVM.UltimateDateIssued,
                        DataVM.Sat_TaxRegime,

                        DataVM.PaymentTerm,
                        DataVM.InsuranceCompanyCredit,
                        DataVM.ExtraCredit,
                        DataVM.CreditLimitValue,
                        DataVM.TotalInvoiced,
                        DataVM.CreditUsedDB,
                        (DataVM.CreditAvailable < 0 ? 0 : DataVM.CreditAvailable),
                        DataVM.CreditExceded ? "Si" : "No",

                        DataVM.Country,
                        DataVM.State,
                        DataVM.City,
                        DataVM.Street,
                        DataVM.OutdoorNumber,
                        DataVM.InteriorNumber,
                        DataVM.Colony,
                        DataVM.PostalCode,
                        DataVM.Email,
                        DataVM.Foreign ? "Si" : "No",
                        DataVM.CreateAt,
                        DataVM.Region,
                        DataVM.CustomerType,
                        DataVM.Comments,
                        DataVM.Active ? "Si" : "No"

                        );
                }



                string FileName = string.Format("{0} {1}", Resource.Catalog, Resource.Customers);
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
                var ShipTo = _CustomerShipToRepository.GetSingle(a => a.Id == shipTo && a.SellerCenterId_FK==null);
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
        public ActionResult GetShipToV2(int shipTo)
        {
            try
            {
                var ShipTo = _CustomerShipToRepository.GetSingle(a => a.Id == shipTo && a.SellerCenterId_FK == null);
                if (ShipTo == null)
                    return Json(0);
                var _ShipTo = new CustomerShipToVM(ShipTo);
                return Json(new { _ShipTo, PlaceShipto = _ShipTo.PlaceShipto.ToString() });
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
                var ShipTo = _CustomerShipToRepository.FindBy(a => a.Cat_CustomerId_FK == Cat_CustomerId && a.SellerCenterId_FK==null);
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
                    var shipto = _CustomerShipToRepository.GetAll().Where(a => a.Cat_CustomerId_FK == vm.Cat_CustomerId && a.Active && a.SellerCenterId_FK==null).Count();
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
                }else
                    _CustomerShipToRepository.Delete(ShipTo);


                _unitOfWork.Commit();

                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }

         [HttpPost]

        //[ValidateAntiForgeryToken]
        public ActionResult GetCustomerDefaults(int CustomerId)
        {
            try
            {
                var _Customer = _CustomerRepository.GetSingle(a => a.Id == CustomerId);
                if (_Customer == null)
                    return Json(0);

                ICollection<SelectListItem> ShipTo = new List<SelectListItem>();
                _Customer.CustomerShipTo.ToList().ForEach(item => ShipTo.Add(new SelectListItem()
                {
                    Text = item.Name,
                    Value = item.Id.ToString()
                }));
                    

                var IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                return Json(new
                {
                    PaymentTermsId = _Customer.Cat_PaymentTermsId_FK
                    ,
                    CurrencyId = _Customer.Cat_CurrencyId_FK
                    ,
                    IncotermId = _Customer.Cat_IncotermId_FK
                    ,
                    _Customer.Foreign
                    ,
                    ShipTo
                    ,
                    IVA = _Customer.Foreign ? 0 : IVA
                    ,
                    _Customer.Suspended
                    ,
                    _Customer.SuspendedOVRequerid
                }); ;
            }
            catch { return Json(0); }
        }

        #endregion

        #region NetSuit 
        [HttpPost]
        public ActionResult SyncDataNetSuit()
        {
            try
            {
                NetsuitSync NS = new NetsuitSync();
                NS.SyncDataClientes(CurrentCompanyId, CurrentUserId);
                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }

        #endregion


    }

}