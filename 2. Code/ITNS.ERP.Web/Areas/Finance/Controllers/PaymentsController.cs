using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Invoice;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class PaymentsController : BaseController
    {
        #region Properties

        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CFDI_TransactionInvoice> _TransactionInvoiceRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly PolicyService _IPolicyService;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;

        #endregion

        #region Constructor
        public PaymentsController(
             IEntityBaseRepository<CFDI_Invoice> InvoiceReposirotry
            , IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CFDI_TransactionInvoice> TransactionInvoiceRepository
            , IEntityBaseRepository<Model.Bank> BankRepository
            , PolicyService IPolicyService
            , INotificationServices NotificationServices
            , IComboBox ComboBoxExtensions
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _InvoiceRepository = InvoiceReposirotry;
            _InvoiceItemRepository = InvoiceItemRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _IPolicyService = IPolicyService;
            _NotificationServices = NotificationServices;
            _CurrencyRepository = CurrencyRepository;
            _CompanyRepository = CompanyRepository;
            _ParameterRepository = ParameterRepository;
            _TransactionInvoiceRepository = TransactionInvoiceRepository;
            _BankRepository = BankRepository;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<InvoiceVM> vm = new List<InvoiceVM>();
            try
            {
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
                ViewBag.Cunrrencys = _ComboBoxExtensions.GetCurrency(true);
                var currency = _CurrencyRepository.GetSingle(a => a.Id == 2);

                ViewBag.Name = currency.Name;
                ViewBag.ExchangeRate = currency.ExchangeRate;

                if (currency.Modified_Date != null)
                    ViewBag.DateUpdate = currency.Modified_Date;
                else
                    ViewBag.DateUpdate = currency.Created_Date;

                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now;

                var data = _InvoiceRepository.GetPayments(DateStart, DateEnd, null, CurrentCompanyId, null, null, null);

                var DataC = _BankTransactionRepository.GetAll().Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId 
                && w.TransactionInvoice.Count != 0 && w.CFDI_InvoiceId_FK == null
                && (w.Date_Bank >= DateStart && w.Date_Bank < DbFunctions.AddDays(DateEnd, 1)));

                var dataNCP = _BankTransactionRepository.GetAll().Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId 
                && w.TransactionInvoice.Count() > 0 
                && w.CFDI_InvoiceId_FK == null 
                &&  w.CFDI_Invoice.Cat_CompanyId_FK==CurrentCompanyId
                && (w.Date_Bank >= DateStart && w.Date_Bank < DbFunctions.AddDays(DateEnd, 1)));

                foreach (var item in data)
                    vm.Add(new InvoiceVM(item, "CP"));


                foreach (var item in dataNCP)
                    vm.Add(new InvoiceVM(item));


                foreach (var item in DataC)
                    vm.Add(new InvoiceVM(item));

                if (data != null)
                    ViewBag.Users = GetUser(data);
                else
                    ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);

                ViewBag.Status = GetStatus();
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Finance/Payments/Index";
            ViewBag.Lststatus = new List<int>();
            return View("Index", vm.OrderBy(o=> o.Created_Date));
        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? ApplicantId, int? CurrencyId, List<int> StatusId)
        {
            ICollection<InvoiceVM> vm = new List<InvoiceVM>();
            try
            {
                ViewBag.Lststatus = StatusId; ;
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
                ViewBag.Cunrrencys = _ComboBoxExtensions.GetCurrency(true);
                var currency = _CurrencyRepository.GetSingle(a => a.Id == 2);

                ViewBag.Name = currency.Name;
                ViewBag.ExchangeRate = currency.ExchangeRate;

                if (currency.Modified_Date != null)
                    ViewBag.DateUpdate = currency.Modified_Date;
                else
                    ViewBag.DateUpdate = currency.Created_Date;


                var data = _InvoiceRepository.GetPayments(DateStart, DateEnd, CustomerId, CurrentCompanyId, ApplicantId, CurrencyId, StatusId);

                if (StatusId != null)
                    data = data.Where((n) => (StatusId.Contains(n.InvoiceStatusId_FK)));

                foreach (var item in data)
                    vm.Add(new InvoiceVM(item, "CP"));

                if (StatusId == null)
                {
                    var DataC = _BankTransactionRepository.GetAll().Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                    && w.TransactionInvoice.Count != 0 && w.CFDI_InvoiceId_FK == null
                    && (w.TransactionInvoice.Any(a => a.Invoice.Cat_CustomerId_FK == CustomerId) || CustomerId == null)
                    && (w.TransactionInvoice.Any(a => a.Invoice.Created_User == ApplicantId) || ApplicantId == null)
                    && (w.Bank.Cat_CurrencyId_FK == CurrencyId || CurrencyId == null)
                    && (w.Date_Bank >= DateStart && w.Date_Bank < DbFunctions.AddDays(DateEnd, 1)));

                    var dataNCP = _BankTransactionRepository.GetAll().Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                    && w.TransactionInvoice.Count() > 0
                    && w.CFDI_InvoiceId_FK == null
                    && (w.TransactionInvoice.Any(a => a.Invoice.Cat_CustomerId_FK == CustomerId) || CustomerId == null)
                    && (w.TransactionInvoice.Any(a => a.Invoice.Created_User == ApplicantId) || ApplicantId == null)
                    && (w.Bank.Cat_CurrencyId_FK == CurrencyId || CurrencyId == null)
                    && (w.Date_Bank >= DateStart && w.Date_Bank < DbFunctions.AddDays(DateEnd, 1)));

                    foreach (var item in dataNCP)
                        vm.Add(new InvoiceVM(item));

                    foreach (var item in DataC)
                        vm.Add(new InvoiceVM(item));

                }

                if (data != null)
                    ViewBag.Users = GetUser(data);
                else
                    ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
                ViewBag.Status = GetStatus();

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Exchange Payments;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch (Exception e) { }

            ViewBag.ActionMenuUrl = "/Finance/Payments/Index";

            return View("Index", vm.OrderBy(o=> o.Created_Date));
        }

        public ActionResult Report()
        {
            ICollection<InvoiceVM> vm = new List<InvoiceVM>();
            try
            {
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
                ViewBag.Cunrrencys = _ComboBoxExtensions.GetCurrency(true);
                var currency = _CurrencyRepository.GetSingle(a => a.Id == 2);

                ViewBag.Name = currency.Name;
                ViewBag.ExchangeRate = currency.ExchangeRate;

                if (currency.Modified_Date != null)
                    ViewBag.DateUpdate = currency.Modified_Date;
                else
                    ViewBag.DateUpdate = currency.Created_Date;

                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now;


                var dataNCP = _BankTransactionRepository.GetAll().Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId 
                && w.TransactionInvoice.Count() > 0
                && (w.Date_Bank >= DateStart && w.Date_Bank < DbFunctions.AddDays(DateEnd, 1)));

                foreach (var item in dataNCP)
                    vm.Add(new InvoiceVM(item));

                ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);  
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Finance/Payments/Report";
            ViewBag.Lststatus = new List<int>();
            return View(vm.OrderBy(o => o.Date));
        }

        [HttpPost]
        public ActionResult Report(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? ApplicantId, int? CurrencyId, List<int> StatusId)
        {
            ICollection<InvoiceVM> vm = new List<InvoiceVM>();
            try
            {
                ViewBag.Lststatus = StatusId; ;
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
                ViewBag.Cunrrencys = _ComboBoxExtensions.GetCurrency(true);
                var currency = _CurrencyRepository.GetSingle(a => a.Id == 2);

                ViewBag.Name = currency.Name;
                ViewBag.ExchangeRate = currency.ExchangeRate;

                if (currency.Modified_Date != null)
                    ViewBag.DateUpdate = currency.Modified_Date;
                else
                    ViewBag.DateUpdate = currency.Created_Date;


                var dataNCP = _BankTransactionRepository.GetAll().Where(w =>
                w.Bank.Cat_CompanyId_FK == CurrentCompanyId 
                && w.TransactionInvoice.Count() > 0
                && (w.TransactionInvoice.Any(a => a.Invoice.Cat_CustomerId_FK == CustomerId) || CustomerId == null)
                && (w.TransactionInvoice.Any(a => a.Invoice.Created_User == ApplicantId) || ApplicantId == null)
                && (w.Bank.Cat_CurrencyId_FK == CurrencyId || CurrencyId == null)
                && (w.Date_Bank >= DateStart && w.Date_Bank < DbFunctions.AddDays(DateEnd, 1)));



                foreach (var item in dataNCP)
                    vm.Add(new InvoiceVM(item));

                ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId); 
            }
            catch (Exception e) { }

            ViewBag.ActionMenuUrl = "/Finance/Payments/Report";

            return View( vm.OrderBy(o => o.Date));
        }

        public ActionResult DowloadXMLCancellation(int Id)
        {
            try
            {
                var CustomerRequest = _InvoiceRepository.GetSingle((a => a.Id == Id));
                if (CustomerRequest == null)
                    return null;


                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePath = DefaulFolder + "/" + CustomerRequest.Cat_CompanyId_FK + "/Cancelacion/" + CustomerRequest.Folio + "/" + CustomerRequest.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePath);


                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, CustomerRequest.Folio + "_Timbrado.xml");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        #endregion

        #region ajax

        #region Cancelations

        [HttpPost]
        public ActionResult GetDataInvoice(int Id)
        {
            try
            {
                var data = _InvoiceRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return Json(0);

                string PrefixInvoice = "CP"; 

                return Json(string.Format("{0}{1}", PrefixInvoice, data.Folio));

            }
            catch
            { 
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult CancelCFDI(int Id, string Observations)
        {
            try
            {
                if (Observations == "" || Observations == null)
                    return Json(new ResponseStamped(string.Format("{0} {1}", Resource.Observations, Resource.Required2), true));


                var data = _InvoiceRepository.FindBy(a => a.Id == Id && a.InvoiceStatusId_FK !=8 && a.InvoiceStatusId_FK !=9 && a.InvoiceStatusId_FK != 10).FirstOrDefault();

                if (data == null)
                    return Json(new ResponseStamped( Resource.NoDataFound, true));

                
                var cancelado = SendInvoiceCancel(Id);

                if (!cancelado.Error)
                {
                    if (cancelado.Msj == "9")
                    {
                        data.InvoiceStatusId_FK = 9;
                        if (data.BankTransaction.Count > 0)
                        {
                            CP_Return(data.BankTransaction.FirstOrDefault().Id);
                        }
                    }
                    else
                    {
                        data.InvoiceStatusId_FK = 8;
                        data.StatusCancelPolicy = false;
                    }

                    data.Observations = string.Format("{0}*******{1}**********{2}", data.Observations, Resource.Comments + " " + Resource.CancellationComments, Observations);
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;
                    _unitOfWork.Commit();
                }

                return Json(cancelado);
            }
            catch(Exception e)
            {

                return Json(0);
            }
        }


        [HttpPost]
        public ActionResult CancelPago(int Id, string Observations)
        {
            try
            {
                if (Observations == "" || Observations == null)
                    return Json(new ResponseStamped(string.Format("{0} {1}", Resource.Observations, Resource.Required2), true));


                var data = _BankTransactionRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (data == null)
                    return Json(new ResponseStamped(Resource.NoDataFound, true));


                CP_Return(data.Id);

                return Json(1);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }

        /// <summary>
        /// Reversa en codigo de un complemento de pago.
        /// </summary>
        /// <param name="Id"></param>
        public void CP_Return(int Id)
        { 
            BankTransaction BT = _BankTransactionRepository.GetSingle(s => s.Id== Id);
            if (BT.CFDI_Invoice != null)
            {
                BT.CFDI_Invoice.Total = BT.Deposit;
                BT.CFDI_Invoice.ExchangeRate = BT.CFDI_Invoice.Currency.ExchangeRate == 1 ? 1 : BT.ExchangeRate.Value;
                _InvoiceRepository.Edit(BT.CFDI_Invoice);
                _unitOfWork.Commit();
            }

            foreach (var Inv in BT.TransactionInvoice)
            {
                Inv.Invoice.ToPay = Inv.Invoice.ToPay + Inv.Amount;
                if (Inv.Invoice.ToPay >= Inv.Invoice.Total)
                {
                    Inv.Invoice.InvoiceStatusId_FK = 1;
                }
                else
                {
                    Inv.Invoice.InvoiceStatusId_FK = 6;
                }
                _InvoiceRepository.Edit(Inv.Invoice);
                _unitOfWork.Commit();
            }
            BT.Bank.Balance -= BT.Deposit;
            _BankRepository.Edit(BT.Bank);
            _unitOfWork.Commit(); 
            // poliza 113
            var r = _IPolicyService.CreatePolicy(113, BT.Id, CurrentCompanyId); 
            _TransactionInvoiceRepository.DeleteWhere(w => w.Bk_BankTransactionId_FK == BT.Id);
            _BankTransactionRepository.Delete(BT);
            _unitOfWork.Commit();


        }
        #endregion


        public ActionResult SendEmail(int Id)
        {
            try
            {
                _NotificationServices.PPInvoiceBankTransaction(Id);
                return Json(1);
            }
            catch { return Json(0); }
        }
        #endregion

        #region Private
        public IEnumerable<SelectListItem> GetUser(IEnumerable<CFDI_Invoice> data)
        {
            foreach (var item in data.Select(a => new { a.Created_User, a.User.FullName }).Distinct())
            {
                yield return new SelectListItem
                {
                    Text = item.FullName
                    ,
                    Value = item.Created_User.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetStatus()
        {
            yield return new SelectListItem {Text = Resource.Pending,Value = 1.ToString()};
            yield return new SelectListItem {Text = string.Format("{0}{1}", "Pre", Resource.Cancelled),Value = 8.ToString()};
            yield return new SelectListItem {Text = Resource.Cancelled,Value = 9.ToString()};
            yield return new SelectListItem {Text = Resource.CanceledWithErrors, Value = 10.ToString()};
        }

        private ResponseStamped SendInvoiceCancel(int Id)
        {
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                string PathFiles = Path.Combine(Server.MapPath("~/Files/SAT_Files/"), Path.Combine(CurrentCompanyId.ToString(), CurrentCompanyId + ".pfx"));



                var DtaCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);

                string UserPAQ = DtaCompany.UserNamePac;
                string PassPaq = DtaCompany.UserPasswordPac;
                string PassSAT = DtaCompany.PasswordSAT;
                string PathCER = CurrentCompanyId + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = CurrentCompanyId + @"\" + DtaCompany.FileName_Key;
                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");


                if (!System.IO.File.Exists(PathFiles))
                {
                    PFX pfx = new PFX();
                    string DirectoryOPenSSL = _ParameterRepository.GetParameter("Admin", "DirectoryOPenSSL");
                    var Response = pfx.GeneratePFX(PathCER, PathKEY, PassSAT, CurrentCompanyId,DirectoryOPenSSL);

                    if (Response.Error)
                        return new ResponseStamped(Response.Msj, Response.Error);
                }
                var CurrenPAc = DtaCompany.CompanySystemAlteration.CurrentPAC;

                if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                CancelInvoice cancel = new CancelInvoice(); 
                return cancel.Cancel(PathFiles, PassSAT, data.UUID, data.Customer.Foreign == true ? "XEXX010101000" : data.Customer.RFC, data.Company.RFC, UserPAQ, PassPaq, data.Total, Patxml, CurrentCompanyId, data.Folio, CurrentAppPruduction, CurrenPAc, PathCER, PathKEY);


            }
            catch 
            {

                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }

        }
        #endregion

    }
}