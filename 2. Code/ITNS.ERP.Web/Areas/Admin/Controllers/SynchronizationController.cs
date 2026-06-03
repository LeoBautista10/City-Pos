using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Sync;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Configuration;
using Newtonsoft.Json;
using System.Data.Entity;
using System.Text;
using System.IO;
using System.IO.Compression;
using System.Net.Http.Headers;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class SynchronizationController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceReporistory;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<CFDI_TransactionInvoice> _TransactionInvoiceRepository;
        private readonly IEntityBaseRepository<ExternalConnection> _SellerCenterRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private  readonly string Url_base = ConfigurationManager.AppSettings["ApiAzulSyncSellerCenter"];
        private readonly IEntityBaseRepository<DataToSync> _DataToSyncRepository;
        private readonly IEntityBaseRepository<DataToSyncLog> _DataToSyncLogRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepostory;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepostory;
        #endregion

        #region Constructor 
        public SynchronizationController(
              IEntityBaseRepository<Warehouse> WarehouseRepository
            , PolicyService IPolicyService
            , IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceReporistory
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<Model.Bank> BankRepository
            , IEntityBaseRepository<CFDI_TransactionInvoice> TransactionInvoiceRepository
            , IEntityBaseRepository<ExternalConnection> SellerCenterRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<DataToSyncLog> DataToSyncLogRepository
            , IEntityBaseRepository<DataToSync> DataToSyncRepository
            ,IEntityBaseRepository<Article> ArticleRepository
        , IEntityBaseRepository<Model.PickingList> PickingListRepository
        ,IEntityBaseRepository<Sale> SaleRepostory
            , IEntityBaseRepository<Currency> CurrencyRepostory
            , IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _IPolicyService = IPolicyService;
            _CFDI_InvoiceReporistory = CFDI_InvoiceReporistory;
            _CustomerRepository = CustomerRepository;
            _WarehouseRepository = WarehouseRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _BankRepository = BankRepository;
            _TransactionInvoiceRepository = TransactionInvoiceRepository;
            _SellerCenterRepository = SellerCenterRepository;
            _UserRepository = UserRepository;
            _CompanyRepository = CompanyRepository;
            _DataToSyncRepository = DataToSyncRepository;
            _DataToSyncLogRepository = DataToSyncLogRepository;
            _ArticleRepository = ArticleRepository;
            _PickingListRepository = PickingListRepository;
            _SaleRepostory = SaleRepostory;
            _CurrencyRepostory = CurrencyRepostory;
        }
        #endregion

        #region Actions

        public ActionResult ManualSynchronization()
        {
            ViewBag.ActionMenuUrl = "/Admin/Synchronization/ManualSynchronization";

            return View(new ManualSynchronizationVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ManualSynchronization(ManualSynchronizationVM vm)
        {
            ViewBag.ActionMenuUrl = "/Admin/Synchronization/ManualSynchronization";

            bool Correct = true;
            try
            {
                if (vm.Policy)
                    Synchronizer.Program.UpdateRecords();

                if (vm.CheckInvoiceSAT)
                {
                    Synchronizer.Program.CheckInvoiceSAT();
                    CheckPolizeCancelInvoices();
                }

                if (vm.HistoricWarehouse)
                    if (!Synchronizer.Program.AddWarehouseHistorical())
                        Correct = false;

                if (vm.HistoricCXC_CXP)
                    Synchronizer.Program.AddCXC_CXPHistorical();
            }
            catch { Correct = false; }

            ViewBag.Correct = Correct;

            return View(vm);
        }

        public  void CheckPolizeCancelInvoices()
        {
            var data=_CFDI_InvoiceReporistory.FindBy(a => a.StatusCancelPolicy == false && (a.InvoiceStatusId_FK == 9 || a.InvoiceStatusId_FK == 10) && a.Total>1 ).ToList();

            if (data == null)
                return;

            foreach (var item in data)
            {
                try
                {
                    switch (item.Cat_TypeInvoiceId_FK)
                    {
                        case 1://Factura

                            _IPolicyService.CreatePolicy(115, item.Id, CurrentCompanyId);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _unitOfWork.Commit();

                            break;
                        case 2://Nota de Credito Financiera

                            _IPolicyService.CreatePolicy(112, item.Id, CurrentCompanyId);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _unitOfWork.Commit();

                            break;
                        case 3://Nota de Credito devolucion

                            _IPolicyService.CreatePolicy(112, item.Id, CurrentCompanyId);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _unitOfWork.Commit();

                            break;
                        case 4://Anticipo
                        case 5://Servicio
                            _IPolicyService.CreatePolicy(115, item.Id, CurrentCompanyId);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _unitOfWork.Commit();
                            break;
                        case 6://Pago
                            _IPolicyService.CreatePolicy(113, item.Id, CurrentCompanyId);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _unitOfWork.Commit();
                            break;
                    }
                }
                catch
                {

                   
                }
                
            }
        }

        public  ActionResult SyncSellerCenters() {

            //ViewBag.ActionMenuUrl = "/Admin/Synchronization/SyncSellerCenters";
            //ViewBag.ActionMenuOperation = "Write";

            List<SyncSellerCenterVM> Lst_SellerCenters = new List<SyncSellerCenterVM>();
            try
            {
                var Sellercenters = _SellerCenterRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

                if (Sellercenters != null)
                {
                    foreach(ExternalConnection sellerCenter in Sellercenters) 
                        Lst_SellerCenters.Add(new SyncSellerCenterVM(sellerCenter)); 
                }

                


            }
            catch (Exception)
            {

            }

            ViewBag.DateStart = DateTime.Now.AddDays(-2);
            ViewBag.DateEnd = DateTime.Now;
            ViewBag.FinishSync = false;
            ViewBag.LoginOk = false;
            return View(Lst_SellerCenters);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SyncSellerCenters(List<SyncSellerCenterVM> vm, DateTime DateStart, DateTime DateEnd, string Password)
        {
            try
            {

                if (!vm.Any(a => a.ToSync))
                    ModelState.AddModelError("",Resource.YouHaveToSelectAtLeastOneOption);

                if (string.IsNullOrEmpty(Url_base))
                     ModelState.AddModelError("", "No cuenta con una URL de la API erp-azul, favor de contactar al Administrador");

                ViewBag.FinishSync = false;
                ViewBag.LoginOk = true;

                Token token=new Token();

                if (vm.Any(a => a.ToSync))
                {
                    token = GetToken(Password);

                    if (token==null || string.IsNullOrEmpty(token.token))
                    {
                        ModelState.AddModelError("", Resource.InvalidUsernamePassword);
                        ViewBag.LoginOk = false;
                    }
                }



                if (ModelState.IsValid)
                {
                    

                    foreach (var item in vm.Where(a=>a.ToSync==true))
                    {
                       string _Url= string.Format("{0}/api/orders/sellercenter/sync/{1}?StartDate={2}&EndDate={3}&Code={4}", Url_base, item.APICode.ToLower(), DateStart.ToString("yyyy/MM/dd"), DateEnd.ToString("yyyy/MM/dd"),item.Code);
                        var client = new RestClient(_Url)
                        {
                            Timeout = -1
                        };
                        var request = new RestRequest(Method.GET);
                        request.AddHeader("Authorization", string.Format("Bearer {0}",token.token));

                        IRestResponse response = client.Execute(request);
                        
                        if(response.StatusCode==System.Net.HttpStatusCode.OK || response.StatusCode == System.Net.HttpStatusCode.Created)
                        {
                            ResponserAPiSynSellerCenter responserAPiSynSellerCenter= JsonConvert.DeserializeObject<ResponserAPiSynSellerCenter>(response.Content);
                            item.NewOrders = responserAPiSynSellerCenter.NewOrders;
                        }
                        else
                        {
                            item.NewOrders = 0;
                            item.Errors = response.Content;
                        }

                        
                        
                    }

                    ViewBag.FinishSync = true;
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", e.Message);
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            //ViewBag.ActionMenuUrl = "/Admin/Synchronization/SyncSellerCenters";
            //ViewBag.ActionMenuOperation = "Write";

            return View("SyncSellerCenters",vm);
        }

        public ActionResult LogSync()
        {
            DateTime DateStart = DateTime.Now.AddDays(-5);
            DateTime DateEnd = DateTime.Now;
            
            List<DataToSyncLogVM> lst_data = new List<DataToSyncLogVM>();
            try
            {
                var Data = _DataToSyncLogRepository.FindBy(a => a.Created_Date >= DateStart
                                                  && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                  && a.Cat_CompanyId_FK==CurrentCompanyId
                                                  );

                foreach (var item in Data)
                {
                    lst_data.Add(new DataToSyncLogVM(item));
                }
            }
            catch (Exception)
            {

                
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.IsAdmin = User.IsInRole("Admin");

            return View(lst_data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogSync(DateTime DateStart, DateTime DateEnd, bool? SuccesfullyProcessed)
        {
          

            List<DataToSyncLogVM> lst_data = new List<DataToSyncLogVM>();
            try
            {
                var Data = _DataToSyncLogRepository.FindBy(a => a.Created_Date >= DateStart
                                                  && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                  && a.Cat_CompanyId_FK == CurrentCompanyId
                                                  && (SuccesfullyProcessed==null || a.Success==SuccesfullyProcessed)
                                                  );

                foreach (var item in Data)
                {
                    lst_data.Add(new DataToSyncLogVM(item));
                }
            }
            catch (Exception)
            {


            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.IsAdmin = User.IsInRole("Admin");
            return View(lst_data);
        }

        public ActionResult GetjsonData(DateTime DateStart, DateTime? DateEnd, bool? SuccesfullyProcessed)
        {
            try
            {
                StringBuilder stringBuilder = new StringBuilder();

                bool? _SuccesfullyProcessed = SuccesfullyProcessed;


                var data = _DataToSyncLogRepository.FindBy(a => a.Created_Date >= DateStart
                                                  && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                  && a.Cat_CompanyId_FK == CurrentCompanyId
                                                  && (_SuccesfullyProcessed == null || a.Success == _SuccesfullyProcessed))
                                                  .OrderBy(a => a.Created_Date);


                if (data == null)
                    return Content("No file name provided");

                var pathFiles = new List<string>();


                foreach (var modelSync in data.GroupBy(a => a.ModelToSync))
                {
                    var _data = data.Where(a => a.ModelToSync == modelSync.Key).ToList();

                    if (_data == null)
                        continue;

                        switch (modelSync.Key)
                        {
                            case Model.System.enums.ModelsToSync.Article:
                                try
                                {
                                    List<int> lst_items = _data.Select(a => a.OperatioId).ToList();

                                if (lst_items == null || lst_items.Count() == 0)
                                    continue;

                                    var Lst_ArticleVM = new List<Synchronizer.ViewModels.HubSpot.ArticleVM>();
                                    _ArticleRepository.FindBy(a => lst_items.Contains(a.Id) && a.Cat_CompanyId_FK == CurrentCompanyId)
                                           .Include(a => a.Class)
                                           .Include(b => b.SubGroup)
                                           .Include(c => c.SubGroup.Group)
                                           .ToList()
                                           .ForEach(item => Lst_ArticleVM.Add(
                                                new Synchronizer.ViewModels.HubSpot.ArticleVM(item))
                                           );

                                    string JsonItems = JsonConvert.SerializeObject(Lst_ArticleVM, Formatting.Indented);
                                    //string SalePathFile = System.IO.Path.Combine(CurrentPathFiles, "Articulo_json.txt");
                                    //System.IO.File.WriteAllText(SalePathFile, JsonItems);
                                    //pathFiles.Add(SalePathFile);
                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine("***Aticulos****");
                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine(JsonItems);

                                }
                                catch (Exception)
                                {

                                    throw;
                                }
                                break;
                            case Model.System.enums.ModelsToSync.Customer:
                                try
                                {
                                    List<int> lst_customer = _data.Select(a => a.OperatioId).ToList();
                                if (lst_customer == null || lst_customer.Count() == 0)
                                    continue;

                                var Lst_CustomerVM = new List<Synchronizer.ViewModels.HubSpot.CustomerVM>();
                                    _CustomerRepository.FindBy(a => lst_customer.Contains(a.Id) && a.Cat_CompanyId_FK == CurrentCompanyId)
                                        .Include(a => a.PaymentTerms)
                                        .Include(a => a.City)
                                        .Include(a => a.City.State)
                                        .Include(a => a.City.State.Country)
                                        .Include(a => a.CustomerType)
                                        .Include(a => a.User)
                                        .Include(a => a.Region)
                                        .ToList()
                                        .ForEach(item => Lst_CustomerVM.Add(
                                            new Synchronizer.ViewModels.HubSpot.CustomerVM(item))
                                        );
                                    string JsonCustomer = JsonConvert.SerializeObject(Lst_CustomerVM, Formatting.Indented);
                                    //string CustomerPath = System.IO.Path.Combine(CurrentPathFiles, "Clientes_json.txt");
                                    //System.IO.File.WriteAllText(CustomerPath, JsonCustomer);
                                    //pathFiles.Add(CustomerPath);
                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine("***Clientes****");
                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine(JsonCustomer);
                                }
                                catch (Exception)
                                {


                                }

                                break;
                            case Model.System.enums.ModelsToSync.Sale:
                                List<int> lst_SalesId = _data.Select(a => a.OperatioId).ToList();
                            if (lst_SalesId == null || lst_SalesId.Count() == 0)
                                continue;

                            var Lst_SAlesVM = new List<Synchronizer.ViewModels.HubSpot.SaleOrderVM>();

                                var Currency = _CurrencyRepostory.GetAll().ToList();
                                _SaleRepostory.FindBy(a => lst_SalesId.Contains(a.Id) && a.Cat_CompanyId_FK == CurrentCompanyId)
                                    .Include(a => a.Company)
                                    .Include(a => a.Company.CompanyStartFolio)
                                    .Include(a => a.Warehouse)
                                    .Include(a => a.User_Seller)
                                    .Include(a => a.Customer)
                                    .OrderByDescending(a => a.Folio)


                                    .ToList().ForEach(item => Lst_SAlesVM.Add(new Synchronizer.ViewModels.HubSpot.SaleOrderVM(item, Currency)));
                                string JsonSale = JsonConvert.SerializeObject(Lst_SAlesVM, Formatting.Indented);
                                //string ArticuloPath = System.IO.Path.Combine(CurrentPathFiles, "Articulo_json.txt");
                                //System.IO.File.WriteAllText(ArticuloPath, JsonSale);
                                //pathFiles.Add(ArticuloPath);

                                stringBuilder.AppendLine("=============================================================");
                                stringBuilder.AppendLine("***Ventas****");
                                stringBuilder.AppendLine("=============================================================");
                                stringBuilder.AppendLine(JsonSale);
                                break;
                            case Model.System.enums.ModelsToSync.CFDI_Invoice:
                                try
                                {
                                    List<int> lst_InvoicesId = _data.Select(a => a.OperatioId).ToList();
                                if (lst_InvoicesId == null || lst_InvoicesId.Count == 0)
                                    continue;
                                        

                                    var Lst_InvoiceVM = new List<Synchronizer.ViewModels.HubSpot.InvoicVM>();

                                    var MNX = _CurrencyRepostory.GetSingle(a => a.Id == 1).ExchangeRate;
                                    var USD = _CurrencyRepostory.GetSingle(a => a.Id == 2).ExchangeRate;


                                    _CFDI_InvoiceReporistory.FindBy(a => lst_InvoicesId.Contains(a.Id)
                                            && a.Cat_CompanyId_FK == CurrentCompanyId
                                            && a.Cat_SAT_TypeDocumentId_FK == 1
                                            && a.Cat_SAT_TypeRelationId_FK == 6
                                            && a.Cat_TypeInvoiceId_FK == 1
                                            && ((a.Folio >= 1000 && (a.FromPortalC == false || a.FromPortalC == null)) || a.FromPortalC == true))
                                        .Include(a => a.InvoiceRelationAP.Select(s => s.Invoice_NC))
                                        .Include(a => a.InvoiceStatus)
                                        .Include(a => a.Customer)
                                        .Include(a => a.Customer.PaymentTerms)
                                        .Include(a => a.Company.CompanyStartFolio)
                                        .Include(a => a.CFDI_InvoiceItem)
                                        .OrderByDescending(a => a.Folio)
                                        .ToList()
                                        .ForEach(item => Lst_InvoiceVM.Add(
                                            new Synchronizer.ViewModels.HubSpot.InvoicVM(item, USD, MNX, null, true))
                                        );

                                    string JsonInvoice = JsonConvert.SerializeObject(Lst_InvoiceVM, Formatting.Indented);
                                    //string InvoicePath = System.IO.Path.Combine(CurrentPathFiles, "Facturas_json.txt");
                                    //System.IO.File.WriteAllText(InvoicePath, JsonInvoice);
                                    //pathFiles.Add(InvoicePath);

                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine("***Facturas****");
                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine(JsonInvoice);
                                }
                                catch (Exception)
                                {


                                }


                                try
                                {
                                    List<int> lst_CreditNoteId = _data.Select(a => a.OperatioId).ToList();

                                if (lst_CreditNoteId == null || lst_CreditNoteId.Count == 0)
                                    continue;
                                var Lst_CreditNoteVM = new List<Synchronizer.ViewModels.HubSpot.CreditNoteVM>();

                                    var USD = _CurrencyRepostory.GetSingle(a => a.Id == 2, i => i.ExchangeRateHistoric).ExchangeRateHistoric.ToList();


                                    _CFDI_InvoiceReporistory.FindBy(a => lst_CreditNoteId.Contains(a.Id)
                                            && a.Cat_CompanyId_FK == CurrentCompanyId
                                            && a.Cat_SAT_TypeDocumentId_FK == 2
                                            && (a.Cat_SAT_TypeRelationId_FK == 3 || a.Cat_SAT_TypeRelationId_FK == 1)
                                         )
                                            .Include(a => a.InvoiceRelationNC.Select(s => s.Invoice_OR))
                                            .Include(a => a.InvoiceRelationNC.Select(s => s.Invoice_AP))
                                        .OrderByDescending(a => a.Folio)
                                        .ToList()
                                        .ForEach(item =>
                                        {
                                            string OR = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixCreditNote, item.InvoiceRelationNC.FirstOrDefault().Invoice_OR.Folio);
                                            string AP = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixCreditNote, item.InvoiceRelationNC.FirstOrDefault().Invoice_AP.Folio);

                                            Lst_CreditNoteVM.Add(
                                            new Synchronizer.ViewModels.HubSpot.CreditNoteVM(item, USD, AP, OR));
                                        }
                                        );

                                    string JsonCreditNote = JsonConvert.SerializeObject(Lst_CreditNoteVM, Formatting.Indented);
                                    //string CNPath = System.IO.Path.Combine(CurrentPathFiles, "NotasCredito_json.txt");
                                    //System.IO.File.WriteAllText(CNPath, JsonCreditNote);
                                    //pathFiles.Add(CNPath);

                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine("***Notas de credito****");
                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine(JsonCreditNote);
                                }
                                catch (Exception)
                                {


                                }

                                break;
                            case Model.System.enums.ModelsToSync.PickingList:

                                try
                                {
                                    List<int> lst_PickingId = _data.Select(a => a.OperatioId).ToList();
                                if (lst_PickingId == null || lst_PickingId.Count == 0)
                                    continue;

                                var Lst_PickingVM = new List<Synchronizer.ViewModels.HubSpot.PickingVM>();
                                    _PickingListRepository.FindBy(a => lst_PickingId.Contains(a.Id))
                                           .ToList()
                                           .ForEach(item => Lst_PickingVM.Add(
                                                new Synchronizer.ViewModels.HubSpot.PickingVM(item))
                                           );

                                    string JsonPicking = JsonConvert.SerializeObject(Lst_PickingVM.Distinct(), Formatting.Indented);
                                    //string PickingPathFile = System.IO.Path.Combine(CurrentPathFiles, "picking_json.txt");
                                    //System.IO.File.WriteAllText(PickingPathFile, JsonPicking);
                                    //pathFiles.Add(PickingPathFile);

                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine("***Picking List****");
                                    stringBuilder.AppendLine("=============================================================");
                                    stringBuilder.AppendLine(JsonPicking);
                                }
                                catch (Exception)
                                {

                                    throw;
                                }
                                break;

                        }
                    
                }


                if (stringBuilder.Length > 0)
                {

                    try
                    {
                        var stream = new MemoryStream(Encoding.UTF8.GetBytes(stringBuilder.ToString()));


                        return new FileStreamResult(stream, contentType: "UTF8")
                        {
                            FileDownloadName = "Json_sync.txt"
                        };
                    }
                    catch (Exception)
                    {

                        throw;
                    }
                }
                if (pathFiles.Count > 0)
                {

                    return Json(9);
                }
                return Content("No file name provided");
            }
            catch (Exception)
            {

                return Content("No file name provided");
            }
        }


        #endregion

        #region Private
        private class ResponserAPiSynSellerCenter
        {
            public int NewOrders { get; set; }
            public string Message { get;set; }
        }
        
        private class Login
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string CompanyRFC { get; set; }
        }
        private class Token
        {
            public string token { get; set; }
            public DateTime Expire { get; set; }
            public string UserName { get; set; }
            public string Warehouse { get; set; }
        }
        private Token GetToken(string UserPassword)
        {
            Token token = new Token();

            try
            {
               
                var user = _UserRepository.GetSingle(a => a.Id == CurrentUserId);
                var cia = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                if (user == null || cia == null)
                    return token;

                Login login = new Login
                {
                    Username = user.UserName,
                    Password = UserPassword,
                    CompanyRFC = cia.RFC
                };


                var client = new RestClient(String.Format("{0}{1}", Url_base, "/api/login/v1"))
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
     

                string body = JsonConvert.SerializeObject(login);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                token = JsonConvert.DeserializeObject<Token>(response.Content);

            }
            catch (Exception)
            {

            }
            return token;
        }
        #endregion

        #region ajax
        [HttpPost]
        public ActionResult ReleaseDataErrors_sync(DateTime DateStart, DateTime DateEnd)
        {
            try
            {
                var Data = _DataToSyncLogRepository.FindBy(a =>
                a.Created_Date >= DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                a.Success == false && a.Reprocessed==false && a.Cat_CompanyId_FK == CurrentCompanyId).ToList();

                foreach (var item in Data)
                {
                    //var DataToSync= _DataToSyncRepository.GetSingle(a => a.OperatioId == item.OperatioId && a.ModelToSync == item.ModelToSync && a.Syncronized==true);

                    item.Reprocessed = true;
                    item.Modified_User = CurrentUserId;
                    item.Modified_Date = DateTime.Now;
                    _DataToSyncLogRepository.Edit(item);

                    _DataToSyncRepository.Add(new DataToSync()
                    {
                        Cat_CompanyId_FK = CurrentCompanyId,
                        Syncronized = false,
                        ModelToSync = item.ModelToSync,
                        OperatioId = item.OperatioId,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    });

                }
                _unitOfWork.Commit();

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