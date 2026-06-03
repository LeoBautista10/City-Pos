using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Services;
using ITNS.ERP.Services.DataToSync;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class CreditNoteReturnController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceRelation> _CFDI_InvoiceRelationRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<SAT_PaymentMethod> _SAT_PaymentMethodRepository;
        private readonly IEntityBaseRepository<CreditNoteConcept> _CreditNoteConceptRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;
        private readonly IDataToSync _IDataToSync;
        #endregion

        #region Constructor
        public CreditNoteReturnController(
            IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            , IEntityBaseRepository<CFDI_InvoiceRelation> CFDI_InvoiceRelationRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IComboBox ComboBoxExtensions
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<SAT_PaymentMethod> SAT_PaymentMethodRepository
            , IEntityBaseRepository<CreditNoteConcept> CreditNoteConceptRepository
            , INotificationServices NotificationServices
            , PolicyService IPolicyService
            , IDataToSync iDataToSync
            , IUnitOfWork _iunitOfWork
            ) : base(_iunitOfWork)
        {
            _ArticleRepository = ArticleRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _InvoiceRepository = InvoiceRepository;
            _CustomerRepository = CustomerRepository;
            _CurrencyRepository = CurrencyRepository;
            _ParameterRepository = ParameterRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _UserRepository = UserRepository;
            _NotificationServices = NotificationServices;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _IPolicyService = IPolicyService;
            _CompanyRepository = CompanyRepository;
            _CFDI_InvoiceRelationRepository = CFDI_InvoiceRelationRepository;
            _SAT_PaymentMethodRepository = SAT_PaymentMethodRepository;
            _CreditNoteConceptRepository = CreditNoteConceptRepository;
            _IDataToSync = iDataToSync;
        }
        #endregion

        #region Actions 
        public ActionResult Index()
        {
            ICollection<CreditNoteReturnVM> CN = new List<CreditNoteReturnVM>();
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Finance/CreditNoteReturn/Index";
            ViewBag.ActionMenuOperation = "Detail";
            
            try
            {
                var _CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
                ViewBag.IsManifiesto = _CompanySystemAlteration.IsManifiesto;

                int? SellerId = null;
                if ( User.IsInRole("Vendedor") && _CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;

                bool Admin = false;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;
                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now;

                Currency USD = _CurrencyRepository.GetSingle(a => a.Id == 2, i => i.ExchangeRateHistoric);
                Currency MXN = _CurrencyRepository.GetSingle(a => a.Id == 1, i => i.ExchangeRateHistoric); 
                decimal IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                var data = _InvoiceRepository.GetCreditNoteDev(DateStart, DateEnd, null, CurrentCompanyId,SellerId);
              
                    foreach (var item in data)
                        CN.Add(new CreditNoteReturnVM(item, IVA, USD, MXN));
                

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
              + "; Busqueda ; Catalogo CreditNoteReturn;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch(Exception e) { }
            return View("Index", CN);

        }
        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? cmbCustomer)
        {

            ICollection<CreditNoteReturnVM> CN = new List<CreditNoteReturnVM>();
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Finance/CreditNoteReturn/Index";
            ViewBag.ActionMenuOperation = "Detail";
            try
            {

                var _CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
                ViewBag.IsManifiesto = _CompanySystemAlteration.IsManifiesto;


                bool Admin = false;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                Currency USD = _CurrencyRepository.GetSingle(a => a.Id == 2, i=> i.ExchangeRateHistoric);
                Currency MXN = _CurrencyRepository.GetSingle(a => a.Id == 1, i => i.ExchangeRateHistoric);
                decimal IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                int? SellerId = null;
                if ( User.IsInRole("Vendedor") && _CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;

                var data = _InvoiceRepository.GetCreditNoteDev(DateStart, DateEnd, cmbCustomer, CurrentCompanyId,SellerId).ToList();
                if (data != null)
                {
                    foreach (var item in data)
                        CN.Add(new CreditNoteReturnVM(item, IVA, USD, MXN));
                }

            }
            catch (Exception e)
            { }
            return View("Index", CN);
        }

        public ActionResult CreditNoteReturn()
        {
            CreditNoteReturnVM vm = new CreditNoteReturnVM();
            var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.Error = false;
            try
            {

                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
                ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
                ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
                ViewBag.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));
                ViewBag.EnableManifiesto = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;

                vm.User = CurrentUserFullName;
                vm.FolioCreditNotereturn = "000000";
                vm.Date = DateTime.Now;
                vm.InEnglish = InEnglish;
                ViewBag.Concept = _ComboBoxExtensions.GetCreditNoteConcept(CurrentCompanyId, true);
            }
            catch
            {

            }
            ViewBag.InEnglish = InEnglish;
            ViewBag.Title = Resource.CreditNoteReturn;
            ViewBag.Action = "CreditNoteReturn";
            ViewBag.ActionMenuUrl = "/Finance/CreditNoteReturn/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreditNoteReturn(CreditNoteReturnVM vm)
        {
            ViewBag.ActionMenuUrl = "/Finance/CreditNoteReturn/Index";
            ViewBag.ActionMenuOperation = "Write";
            var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            var StampInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.StampInvoice;
            try
            {
                int NewCalcelId = 0;
                ViewBag.Error = true;
                bool IsPaymend = false;
                Comprobante comprobante = new Comprobante();
                Stamped timbre = new Stamped();
                CFDI_Invoice creditNoteReturn = new CFDI_Invoice();
                if (vm.CreditNoteReturnItemsJson == "")
                {
                    ModelState.AddModelError("", Resource.AnUnexpectedError);
                    goto _return;
                }

                decimal Tax = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));
                vm.InEnglish = InEnglish;
                if (InEnglish)
                {
                    vm.PaymentMethodId = _SAT_PaymentMethodRepository.GetSingle(x=>x.Id==1).Id;

                    vm.CreditNoteConceptId = _CreditNoteConceptRepository.GetSingle(x => x.Id == 3).Id;
                }
                var ListItem = new JavaScriptSerializer().
                Deserialize<List<CreditNoteReturnItemsVM>>(vm.CreditNoteReturnItemsJson);

                if (ListItem != null)
                    vm.ListItems = ListItem;

                if (!vm.ListItems.Any(a => a.Amount > 0))
                    ModelState.AddModelError("", Resource.ErrorServiceOrder1);

                if (vm.ListItems.Any(a => a.AmountInvoice < a.Amount))
                    ModelState.AddModelError("", Resource.ErrorCreditNoteReturn);

                var id = vm.ListItems.Select(a => a.InvoiceId.Value).FirstOrDefault();
                var data = _InvoiceRepository.FindBy(a => a.Id == id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (data == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);



                foreach (var item in data)
                {
                    foreach (var item2 in item.CFDI_InvoiceItem.Where(w=> w.Article.Inventory))
                    {
                        var amount = vm.ListItems.Where(a => a.InvoiceItemId == item2.Id).FirstOrDefault();
                        decimal QuantityInvoiced = 0;

                        QuantityInvoiced = item2.Quantity - (item2.QuantityReturn == null ? 0 : item2.QuantityReturn.Value);

                        if (item.InvoiceStatusId_FK != 5)
                        {
                            if (QuantityInvoiced < amount.Amount)
                                ModelState.AddModelError("", Resource.ErrorCreditNoteReturn);
                        }
                    }
                }

                decimal Topaid = 0;
                int invoiceIdx = 0;

                foreach (var item in ListItem.Where(s => s.Amount > 0).ToList())
                {
                    invoiceIdx = item.InvoiceId.Value;
                    var cri = _InvoiceItemRepository.GetSingle(a => a.Id == item.InvoiceItemId);
                    if (cri != null)
                    {
                        Topaid += item.Amount.Value * cri.UnitPrice;
                    }
                }

                var Invoice = _InvoiceRepository.FindBy(a => a.Id == invoiceIdx).FirstOrDefault();
                vm.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));
                if (Invoice != null)
                {
                    if (!Invoice.Customer.Foreign)
                    {
                        if (!Invoice.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1) && !Invoice.ZeroRate)
                            Topaid += ((Topaid * Tax) / 100);
                    }

                    decimal topayInvoice = Invoice.ToPay + (decimal).5;

                    if (Topaid > topayInvoice && Invoice.InvoiceStatusId_FK != 5)
                        ModelState.AddModelError("", Resource.ErrorCreditNoteReturn);

                    if (Invoice.InvoiceStatusId_FK == 5 && Invoice.Company.CompanySystemAlteration.Branch)
                        IsPaymend = true;
                }

                if (ModelState.IsValid)
                {
                    if (!IsPaymend)
                    {
                        using (TransactionScope scope = new TransactionScope())
                        {
                            vm.ExchangeRate = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId).ExchangeRate;
                            int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                            vm.ZeroRate = Invoice.ZeroRate; 

                            vm.Folio = Folio;
                            creditNoteReturn.NewCreditNoteReturn(vm, CurrentUserId);
                            creditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;
                            creditNoteReturn.ToPay = Topaid;
                            creditNoteReturn.Total = Topaid;
                            creditNoteReturn.SubTotal = Topaid;
                            creditNoteReturn.Cat_CompanyId_FK = CurrentCompanyId;
                            creditNoteReturn.Cat_PaymentTermsId_FK = Invoice.Cat_PaymentTermsId_FK;
                            if (StampInvoice == false)
                                creditNoteReturn.UUID = Guid.NewGuid().ToString().ToUpper();
                            CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation
                            {
                                InvoiceId_OR = Invoice.Id,
                                InvoiceId_AP = Invoice.Id,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                Amount = Topaid
                            };

                            creditNoteReturn.InvoiceRelationNC.Add(InvoiceRelation);
                            _InvoiceRepository.Add(creditNoteReturn);

                            if (Invoice.InvoiceStatusId_FK != 5)
                            {
                                Invoice.ToPay -= ((Topaid * vm.ExchangeRate.Value) / Invoice.Currency.ExchangeRate);
                                Invoice.InvoiceStatusId_FK = Invoice.ToPay <= 0 ? 3 : Invoice.InvoiceStatusId_FK;
                            }

                            _InvoiceRepository.Edit(Invoice);

                            if (Invoice.Customer.CreditLimit)
                            {
                                Invoice.Customer.CreditUsed -= ((Topaid * vm.ExchangeRate.Value) / Invoice.Currency.ExchangeRate) * Invoice.ExchangeRate;
                                Invoice.Customer.CreditUsed = Invoice.Customer.CreditUsed < 0 ? 0 : Invoice.Customer.CreditUsed;

                                _CustomerRepository.Edit(Invoice.Customer);
                            } 
                            _unitOfWork.Commit(); 

                            foreach (var invitem in vm.ListItems.Where(s => s.Amount > 0))
                            {

                                var item = _InvoiceItemRepository.GetSingle(s => s.Id == invitem.Id);
                                item.QuantityReturn = invitem.Amount.Value + (item.QuantityReturn == null ? 0 : item.QuantityReturn.Value);
                                _InvoiceItemRepository.Edit(item);

                                #region Inventario
                                if (item.PickingListItem.PickingListItemLot != null)
                                {
                                    decimal Amount = invitem.AnyConversion==true? (decimal)invitem.TotalLot * invitem.Amount.Value : invitem.Amount.Value;

                                    foreach (var itemLot in item.PickingListItem.PickingListItemLot)
                                    {
                                        if (Amount <= 0)
                                            break;

                                        #region Inventario Fisico
                                        var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                        if (LotFisico != null)
                                        {
                                            if (Amount <= itemLot.Quantity)
                                            {
                                                LotFisico.CurrentQuantity += Amount;
                                                LotFisico.Warehouse_Lot.WarehouseItem.Quantity += Amount;

                                                #region Historico de movimientos
                                                decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                Warehouse_Historical _Historical = new Warehouse_Historical();
                                                _Historical.AddWarehouseHistorical(LotFisico, 11, creditNoteReturn.Id, (LotFisico.CurrentQuantity - Amount), Amount, true, CurrentUserId, creditNoteReturn.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - Amount, AverageCost, AverageCost);
                                                _Warehouse_HistoricalRepository.Add(_Historical);

                                                #endregion
                                                Amount -= Amount;
                                            }
                                            else
                                            {
                                                LotFisico.CurrentQuantity += itemLot.Quantity;
                                                LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;

                                                #region Historico de movimientos
                                                decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                Warehouse_Historical _Historical = new Warehouse_Historical();
                                                _Historical.AddWarehouseHistorical(LotFisico, 11, creditNoteReturn.Id, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, creditNoteReturn.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity, AverageCost, AverageCost);
                                                _Warehouse_HistoricalRepository.Add(_Historical);

                                                #endregion
                                                Amount -= itemLot.Quantity;
                                            }
                                            LotFisico.Finished = false;
                                            _Warehouse_LotItemRepository.Edit(LotFisico);
                                        }

                                        #endregion
                                        _unitOfWork.Commit();
                                    }
                                }
                                #endregion
                            }
                            if (StampInvoice)
                            {
                                var PaqResul = SendInvoicePack(creditNoteReturn.Id, Invoice, true);
                                if (!PaqResul.Error)
                                {
                                    NewCalcelId = creditNoteReturn.Id;
                                    scope.Complete();
                                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, NewCalcelId, CurrentUserId, CurrentCompanyId);
                                }
                                else
                                    ModelState.AddModelError("", PaqResul.Msj);
                            }
                            else
                            {
                                NewCalcelId = creditNoteReturn.Id;
                                scope.Complete();
                                _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, NewCalcelId, CurrentUserId, CurrentCompanyId);
                            }
                            

                        }

                        if (NewCalcelId > 0)
                        {
                            var Cancel = _InvoiceRepository.FindBy(a => a.Id == NewCalcelId).FirstOrDefault();

                            if (Cancel != null)
                            {
                                /*
                                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string PathTemp = Patxml;


                                Patxml += "/" + Cancel.Cat_CompanyId_FK + "/Egreso/" + Cancel.Folio + "/" + Cancel.Folio + "_Timbrado.xml";
                                comprobante = timbre.XMlToClassSAT(Patxml);

                                string uuid = comprobante.TimbreFiscalDigital.UUID;
                                */
                             
                          

                                string uuid = "";

                                if (StampInvoice)
                                {
                                    string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                    string PathXml = Path.Combine(PathSystem, Cancel.Cat_CompanyId_FK.ToString(), "Egreso", Cancel.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cancel.Folio));

                                    uuid = new XMlToClassCFDI(Cancel.CurrentCfdiVersion, PathXml).Get_UUID();
                                }
                                else
                                {
                                    uuid = Guid.NewGuid().ToString().ToUpper();
                                }

                                if (!string.IsNullOrEmpty(uuid))
                                {
                                    Cancel.UUID = uuid;
                                    _InvoiceRepository.Edit(Cancel);
                                    _unitOfWork.Commit();
                                }

                            }
                            _IPolicyService.CreatePolicy(110, creditNoteReturn.Id, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, NewCalcelId, CurrentUserId, CurrentCompanyId);

                            return RedirectToAction("Index");
                        }
                    }
                    else
                    {
                          

                        using (TransactionScope scope = new TransactionScope())
                        {
                            vm.ExchangeRate = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId).ExchangeRate;
                            int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId); 
                            vm.IVA = Invoice.IVA;    

                            var customer = _CustomerRepository.GetSingle(a => a.Id == Invoice.Cat_CustomerId_FK);

                            vm.ZeroRate = Invoice.ZeroRate; 
                            NCInvoiceItemsVM itemCN = new NCInvoiceItemsVM(); 
                            if (!customer.Foreign && !vm.ZeroRate.Value)
                            {
                                if (customer.CustomerShipTo.Any(a => a.TypeOperationId == 1))
                                    itemCN.Imp = 0;
                                else
                                    itemCN.Imp =  Topaid / (1+(Invoice.IVA / 100));

                            }
                            else
                                itemCN.Imp = 0;
                            itemCN.Equivalent = itemCN.Imp;
                            itemCN.ArticleId = _ArticleRepository.GetSingle(s => s.Code == "DES" ).Id;

                            vm.Folio = Folio;
                            creditNoteReturn.NewCreditNoteReturnDiscount(vm, itemCN, CurrentUserId,Folio);
                            creditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;
                            creditNoteReturn.ToPay = Topaid;
                            creditNoteReturn.Total = Topaid;
                            creditNoteReturn.SubTotal = itemCN.Imp.Value;
                            creditNoteReturn.Cat_CompanyId_FK = CurrentCompanyId;
                            creditNoteReturn.Cat_PaymentTermsId_FK = Invoice.Cat_PaymentTermsId_FK;
                              
                            creditNoteReturn.InvoiceStatusId_FK = 1;
                            creditNoteReturn.Cat_CompanyId_FK = CurrentCompanyId;
                            creditNoteReturn.Cat_PaymentTermsId_FK = _CustomerRepository.GetSingle(s => s.Id == vm.CustomerId).Cat_PaymentTermsId_FK.Value;
                            creditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;
                            if (StampInvoice == false)
                                creditNoteReturn.UUID = Guid.NewGuid().ToString().ToUpper();

                            CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation
                            {
                                InvoiceId_OR = Invoice.Id,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                Amount = itemCN.Equivalent.Value + itemCN.Imp.Value
                            };

                            creditNoteReturn.InvoiceRelationNC.Add(InvoiceRelation);


                            _InvoiceRepository.Add(creditNoteReturn); 
                            _unitOfWork.Commit(); 

                            foreach (var invitem in vm.ListItems.Where(s => s.Amount > 0))
                            {

                                var item = _InvoiceItemRepository.GetSingle(s => s.Id == invitem.Id);
                                item.QuantityReturn = invitem.Amount.Value + (item.QuantityReturn == null ? 0 : item.QuantityReturn.Value);
                                _InvoiceItemRepository.Edit(item);

                                #region Inventario
                                if (item.PickingListItem.PickingListItemLot != null)
                                {
                                    decimal Amount = invitem.Amount.Value;

                                    if (item.Article.Serialized)
                                    {
                                        foreach (var itemLot in item.PickingListItem.PickingListItemLot.Where(w=> w.Warehouse_LotItem.NoSerie== invitem.Series))
                                        {
                                            if (Amount <= 0)
                                                break;

                                            #region Inventario Fisico
                                            var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                            if (LotFisico != null)
                                            {
                                                if (Amount <= itemLot.Quantity)
                                                {
                                                    LotFisico.CurrentQuantity += Amount;
                                                    LotFisico.Warehouse_Lot.WarehouseItem.Quantity += Amount;

                                                    #region Historico de movimientos
                                                    decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                    Warehouse_Historical _Historical = new Warehouse_Historical();
                                                    _Historical.AddWarehouseHistorical(LotFisico, 11, creditNoteReturn.Id, (LotFisico.CurrentQuantity - Amount), Amount, true, CurrentUserId, creditNoteReturn.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - Amount, AverageCost, AverageCost);
                                                    _Warehouse_HistoricalRepository.Add(_Historical);

                                                    #endregion
                                                    Amount -= Amount;
                                                }
                                                else
                                                {
                                                    LotFisico.CurrentQuantity += itemLot.Quantity;
                                                    LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;

                                                    #region Historico de movimientos
                                                    decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                    Warehouse_Historical _Historical = new Warehouse_Historical();
                                                    _Historical.AddWarehouseHistorical(LotFisico, 11, creditNoteReturn.Id, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, creditNoteReturn.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity, AverageCost, AverageCost);
                                                    _Warehouse_HistoricalRepository.Add(_Historical);

                                                    #endregion
                                                    Amount -= itemLot.Quantity;
                                                }
                                                LotFisico.Finished = false;
                                                _Warehouse_LotItemRepository.Edit(LotFisico);
                                            }

                                            #endregion
                                            _unitOfWork.Commit();
                                        }
                                    }

                                    else
                                    {
                                        foreach (var itemLot in item.PickingListItem.PickingListItemLot)
                                        {
                                            if (Amount <= 0)
                                                break;

                                            #region Inventario Fisico
                                            var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                            if (LotFisico != null)
                                            {
                                                if (Amount <= itemLot.Quantity)
                                                {
                                                    LotFisico.CurrentQuantity += Amount;
                                                    LotFisico.Warehouse_Lot.WarehouseItem.Quantity += Amount;

                                                    #region Historico de movimientos
                                                    decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                    Warehouse_Historical _Historical = new Warehouse_Historical();
                                                    _Historical.AddWarehouseHistorical(LotFisico, 11, creditNoteReturn.Id, (LotFisico.CurrentQuantity - Amount), Amount, true, CurrentUserId, creditNoteReturn.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - Amount, AverageCost, AverageCost);
                                                    _Warehouse_HistoricalRepository.Add(_Historical);

                                                    #endregion
                                                    Amount -= Amount;
                                                }
                                                else
                                                {
                                                    LotFisico.CurrentQuantity += itemLot.Quantity;
                                                    LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;

                                                    #region Historico de movimientos
                                                    decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                    Warehouse_Historical _Historical = new Warehouse_Historical();
                                                    _Historical.AddWarehouseHistorical(LotFisico, 11, creditNoteReturn.Id, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, creditNoteReturn.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity, AverageCost, AverageCost);
                                                    _Warehouse_HistoricalRepository.Add(_Historical);

                                                    #endregion
                                                    Amount -= itemLot.Quantity;
                                                }
                                                LotFisico.Finished = false;
                                                _Warehouse_LotItemRepository.Edit(LotFisico);
                                            }

                                            #endregion
                                            _unitOfWork.Commit();
                                        }
                                    }
                                }
                                #endregion
                            }

                            if (StampInvoice)
                            {
                                var PaqResul = SendInvoicePack(creditNoteReturn.Id, Invoice, false);
                                if (!PaqResul.Error)
                                {
                                    NewCalcelId = creditNoteReturn.Id;
                                    if (customer.CreditLimit)
                                    {
                                        customer.CreditUsed -= (creditNoteReturn.SubTotal * creditNoteReturn.ExchangeRate);
                                        customer.CreditUsed = customer.CreditUsed < 0 ? 0 : customer.CreditUsed;

                                        _CustomerRepository.Edit(customer);

                                    }
                                }
                                else
                                {
                                    ModelState.AddModelError("", PaqResul.Msj);
                                    return View(vm);
                                }
                            }
                          

                            scope.Complete();

                        }

                        if (NewCalcelId > 0)
                        {
                            var Cancel = _InvoiceRepository.FindBy(a => a.Id == NewCalcelId).FirstOrDefault();

                            if (Cancel != null)
                            { 
                                //string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                //string PathXml = Path.Combine(PathSystem, Cancel.Cat_CompanyId_FK.ToString(), "Egreso", Cancel.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cancel.Folio));
                                 
                                //string uuid = new XMlToClassCFDI(Cancel.CurrentCfdiVersion, PathXml).Get_UUID();
                                //if (uuid != "")
                                //{
                                //    Cancel.UUID = uuid;
                                //    _InvoiceRepository.Edit(Cancel);
                                //    _unitOfWork.Commit();
                                //}

                                string uuid = "";

                                if (StampInvoice)
                                {
                                    string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                    string PathXml = Path.Combine(PathSystem, Cancel.Cat_CompanyId_FK.ToString(), "Egreso", Cancel.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cancel.Folio));

                                    uuid = new XMlToClassCFDI(Cancel.CurrentCfdiVersion, PathXml).Get_UUID();
                                }
                                else
                                {
                                    uuid = Guid.NewGuid().ToString().ToUpper();
                                }

                                if (!string.IsNullOrEmpty(uuid))
                                {
                                    Cancel.UUID = uuid;
                                    _InvoiceRepository.Edit(Cancel);
                                    _unitOfWork.Commit();
                                }

                            } 

                            _IPolicyService.CreatePolicy(200, Cancel.Id, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, Cancel.Id, CurrentUserId, CurrentCompanyId);

                            return RedirectToAction("Index", "FinancialCreditNote");
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ViewBag.Error = true;
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
            ViewBag.Action = "CreditNoteReturn";

            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));
            ViewBag.EnableManifiesto = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
           
            ViewBag.InEnglish = InEnglish;
            vm.User = CurrentUserFullName;
            vm.FolioCreditNotereturn = "000000";
            vm.Date = DateTime.Now;
            ViewBag.Concept = _ComboBoxExtensions.GetCreditNoteConcept(CurrentCompanyId, true);
            return View(vm);

        }

        public ActionResult Detail(int Id)
        {
            CreditNoteReturnVM vm = new CreditNoteReturnVM();
            var StampInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.StampInvoice;
            var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            try
            {
                var Cancel = _InvoiceRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (Cancel != null)
                {
                    /*
                    string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    string PathTemp = Patxml;


                    Patxml += "/" + Cancel.Cat_CompanyId_FK + "/Egreso/" + Cancel.Folio + "/" + Cancel.Folio + "_Timbrado.xml";
                    comprobante = timbre.XMlToClassSAT(Patxml);

                    string uuid = comprobante.TimbreFiscalDigital.UUID;
                    */
                    string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    if (StampInvoice)
                    {
                        string PathXml = Path.Combine(PathSystem, Cancel.Cat_CompanyId_FK.ToString(), "Egreso", Cancel.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cancel.Folio));

                        string uuid = new XMlToClassCFDI(Cancel.CurrentCfdiVersion, PathXml).Get_UUID();

                        if (uuid != "")
                        {
                            Cancel.UUID = uuid;
                            _InvoiceRepository.Edit(Cancel);
                            _unitOfWork.Commit();
                        }
                    }
                  

                }


                var data = _InvoiceRepository.GetSingle(a => a.Id == Id, a => a.SAT_PaymentMethod, a => a.SAT_WayToPay, a => a.SAT_UseCFDI, a => a.Company, a => a.Customer, a => a.CFDI_InvoiceItem.Select(s => s.Article), a => a.InvoiceRelationNC.Select(s => s.Invoice_OR));
                if (data != null)
                    vm = new CreditNoteReturnVM(data);
            }
            catch
            {
                return RedirectToAction("Index");
            }
            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.CreditNoteReturn + " " + Resource.Detail;

            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Concept = _ComboBoxExtensions.GetCreditNoteConcept(CurrentCompanyId, true);
            ViewBag.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));
            ViewBag.EnableManifiesto = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;

            ViewBag.Error = false;
            ViewBag.InEnglish = InEnglish;
            ViewBag.ActionMenuUrl = "/Finance/CreditNoteReturn/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View("CreditNoteReturn", vm);
        }

        public ActionResult PdfCreditNote(int Id)
        {
            InvoicePDF vm = new InvoicePDF();
       
            CFDI_Invoice data = new CFDI_Invoice();
          
            string  PathTemp = "";
            try
            {
                 data = _InvoiceRepository.GetSingle(a => a.Id == Id, a => a.SAT_PaymentMethod, a => a.SAT_WayToPay, a => a.SAT_UseCFDI, a => a.Company, a => a.Customer, a => a.CFDI_InvoiceItem.Select(s => s.Article), a => a.InvoiceRelationNC.Select(s => s.Invoice_OR));
               
                if (data == null)
                    return RedirectToAction("Index");
                if (data.Company.CompanySystemAlteration.StampInvoice == false)
                    return RedirectToAction("GetNonTaxInvoiceCreditNotePDF", new { InvoiceId = Id });

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                 PathTemp = Patxml;
                Patxml += "/" + data.Cat_CompanyId_FK + "/Egreso/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Egreso/" + data.Folio + "/" + data.Folio + ".png";
                PathTemp = Server.MapPath(PathTemp);


                switch (data.CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data, _XMlToClassCFDI.GetDataCfdi_33())
                        {
                            CadenaOriginal = _XMlToClassCFDI.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data, _XMlToClassCFDI40.GetDataCfdi_40())
                        {
                            CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                }

            




                ViewBag.IVA = data.IVA;

                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, data.Currency.Code == "MXN" ? "pesos" :"", data.Currency.Code);
                }


                //ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                Image img = Base64ToImage(vm.QR_Base64);
                img.Save(PathTemp);
                ViewBag.IMG = PathTemp;

                /*


                comprobante = timbre.XMlToClassSAT(Patxml);

                ViewBag.DataXML = comprobante;

                vm.CertificationDate = comprobante.Fecha;

                vm.IssuerCertificate = comprobante.NoCertificado;
                vm.SATcertificate = comprobante.Certificado;
                ViewBag.IVA = data.IVA;

                decimal Total = 0, SubTotal = 0, Impuestos = 0;

                if (comprobante != null)
                {
                    Total += comprobante.Conceptos.Sum(a => a.Importe);
                    SubTotal = Total;

                    if (comprobante.Impuestos != null)
                        Impuestos += comprobante.Impuestos.TotalImpuestosTrasladados;

                    Total += Impuestos;
                }

                ViewBag.Total = Total;
                ViewBag.SubTotal = SubTotal;
                ViewBag.Impuestos = Impuestos;

                fullPath = Server.MapPath(PathTemp);
                comprobante.PathTempQR = fullPath;

                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(Total, false, "", data.Currency.Code);
                else
                    ViewBag.Numbertxt = NumberToText_ES.Convert(Total, false, "", data.Currency.Code);


                ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                Image img = Base64ToImage(comprobante.QR);
                img.Save(fullPath);
                ViewBag.IMG = fullPath;



                vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote), comprobante.Folio);//data.Folio);
                */



            }
            catch
            {
                return RedirectToAction("Index");
            }

            PDFResult builder;
            if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                builder = new PDFResult(this, "PdfCreditNote", vm, false, Resource.Cancelled);
            else
                builder = new PDFResult(this, "PdfCreditNote", vm);

            var pdf = builder.GetPdf();
            System.IO.File.Delete(PathTemp);
            return pdf;



            //return View("GetPdfInvoice",vm);
        }
        public ActionResult GetNonTaxInvoiceCreditNotePDF(int InvoiceId)
        {
            ViewBag.FormatDate = CurrentFormatDate;
            InvoicePDF vm = new InvoicePDF();

            CFDI_Invoice data = new CFDI_Invoice();
         
            string PathTemp = "";
            try
            {
                data = _InvoiceRepository.GetSingle(a => a.Id == InvoiceId, a => a.SAT_PaymentMethod, a => a.SAT_WayToPay, a => a.SAT_UseCFDI, a => a.Company, a => a.Customer, a => a.CFDI_InvoiceItem.Select(s => s.Article), a => a.InvoiceRelationNC.Select(s => s.Invoice_OR));

                if (data == null)
                    return RedirectToAction("Index");


                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;
                Patxml += "/" + data.Cat_CompanyId_FK + "/Egreso/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Egreso/" + data.Folio + "/" + data.Folio + ".png";
                PathTemp = Server.MapPath(PathTemp);


                switch (data.CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data)
                        {
                           
                        };
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data)
                        {
                            
                        };
                        break;
                }






                ViewBag.IVA = data.IVA;

                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, data.Currency.Code == "MXN" ? "pesos" : "", data.Currency.Code);
                }

              

             

            }
            catch
            {
                return RedirectToAction("Index");
            }

            PDFResult builder;
            if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                builder = new PDFResult(this, "PdfCreditNoteNonTax", vm, false, Resource.Cancelled);
            else
                builder = new PDFResult(this, "PdfCreditNoteNonTax", vm);

            var pdf = builder.GetPdf();
            return pdf;

        }

        public ActionResult DowloadXML(int Id)
        {
            try
            {
                var CustomerRequest = _InvoiceRepository.GetSingle((a => a.Id == Id));
                if (CustomerRequest == null)
                    return null;


                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePath = DefaulFolder + "/" + CustomerRequest.Cat_CompanyId_FK + "/Egreso/" + CustomerRequest.Folio + "/" + CustomerRequest.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePath);


                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, CustomerRequest.Folio + "_Timbrado.xml");
            }
            catch
            {
                return Content("No file name provided");
            }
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

        #region Ajax 

        [HttpPost]
        public ActionResult GetInvoices(int CustomerId, int CurrencyId, DateTime DateStart, DateTime DateEnd, string Folio)
        {
            List<CreditNoteReturnVM> vm = new List<CreditNoteReturnVM>();
            try
            {
                var data = _InvoiceRepository.GetInvoicesCN(DateStart, DateEnd, CustomerId, CurrentCompanyId, CurrencyId, new List<int>() { 1 }, Folio).ToList();

                if (data == null)
                    return Json(0);

                foreach (var item in data)
                    vm.Add(new CreditNoteReturnVM(item, true));

                var jsonResult = Json(vm);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult; 

            }
            catch
            {
                return Json(0);
            }

        }

        [HttpPost]
        public ActionResult GetInvoiceItem(int InvoiceId)
        {
            List<CreditNoteReturnItemsVM> list = new List<CreditNoteReturnItemsVM>();
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId).FirstOrDefault();
                if (data == null)
                    return Json(0);

                decimal IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));
                Currency USD = _CurrencyRepository.GetSingle(a => a.Id == 1, i=> i.ExchangeRateHistoric);
                Currency MXN = _CurrencyRepository.GetSingle(a => a.Id == 1, i => i.ExchangeRateHistoric);

                foreach (var inv in data.CFDI_InvoiceItem)
                {
                    if (inv.Article.Inventory)
                    {
                        if (inv.Article.Serialized)
                        {
                            foreach (var itemSerie in inv.PickingListItem.PickingListItemLot)
                                list.Add(new CreditNoteReturnItemsVM(itemSerie, inv));
                        }
                        else
                        {
                            list.Add(new CreditNoteReturnItemsVM(inv, IVA, USD, MXN));

                        }
                    }                        
                }               

                return Json(list);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetCustomerCurrency(int CustomerId)
        {
            try
            {
                var Customer = _CustomerRepository.GetSingle(a => a.Id == CustomerId);

                if (Customer != null)
                    return Json(Customer.Cat_CurrencyId_FK);
                else
                    return Json(0);
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetWayTopay(int CustomerId)
        {
            try
            {
                var data = _CustomerRepository.GetSingle(a => a.Id == CustomerId);
                if (data == null)
                    return Json(0);

                return Json(data.Cat_SAT_WayToPayId_FK);

            }
            catch
            {
                return Json(0);
            }
        }


        [HttpPost]
        public ActionResult GetDataInvoice(int Id)
        {
            try
            {
                var data = _InvoiceRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return Json(0);

                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                return Json(string.Format("{0}{1}", PrefixInvoice, data.Folio));

            }
            catch
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult CancelCFDI(int Id, string Comments)
        {
            try
            {
                if (Comments == "" || Comments == null)
                    return Json(new ResponseStamped(string.Format("{0} {1}", Resource.Observations, Resource.Required2), true));


                var CreditNote =
                    _InvoiceRepository.FindBy(a =>
                                                a.Id == Id &&
                                                a.InvoiceStatusId_FK != 8 &&
                                                a.InvoiceStatusId_FK != 9 &&
                                                a.InvoiceStatusId_FK != 10 &&
                                                a.Cat_SAT_TypeDocumentId_FK == 2 &&
                                                a.Cat_SAT_TypeRelationId_FK == 3)
                                                .Include(a =>
                                                             a.InvoiceRelationNC.Select(s => s.Invoice_OR))
                                                .Include(a =>
                                                             a.InvoiceRelationNC.Select(s => s.Invoice_AP)
                                                             ).FirstOrDefault();

                if (CreditNote == null)
                    return Json(new ResponseStamped(Resource.NoDataFound, true));


                

                CFDI_Invoice Factura = new CFDI_Invoice(); ;

                if (CreditNote.InvoiceRelationNC.Count > 0)
                {
                    if (CreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR != null)
                        Factura = CreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_AP;
                    else
                        return Json(new ResponseStamped(Resource.NoDataFound, true));
                }


                foreach (var item in CreditNote.CFDI_InvoiceItem)
                {

                    var Article = Factura.CFDI_InvoiceItem.Where(a => a.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault();
                    decimal Amount = item.Quantity;

                    if (Article.PickingListItem != null)
                    {
                        if (Article.PickingListItem.SaleItem.PickingListItem != null)
                        {
                            foreach (var itemLot in Article.PickingListItem.PickingListItemLot)
                            {
                                #region Inventario

                                if (Amount <= 0)
                                    break;

                                var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK && !a.Finished).FirstOrDefault();

                                if (LotFisico != null)
                                {
                                    if (Amount <= itemLot.Quantity) 
                                        Amount -= Amount;
                                    else
                                        Amount -= itemLot.Quantity;
                                    
                                }
                                else
                                    return Json(new ResponseStamped(Resource.ErrorcancelCreditNOteReturn, true));


                                #endregion



                            }
                        }
                    }

                    if (Amount > 0)
                        return Json(new ResponseStamped(Resource.ErrorcancelCreditNOteReturn, true));

                }



                var cancelado = SendInvoiceCancel(Id);

                if (!cancelado.Error)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        #region Limite de credito

                        if (CreditNote.Customer.CreditLimit)
                        {
                            CreditNote.Customer.CreditUsed += (CreditNote.ToPay * CreditNote.ExchangeRate);
                            // Invoice.Customer.CreditUsed = Invoice.Customer.CreditUsed < 0 ? 0 : Invoice.Customer.CreditUsed;

                            //if (CreditNote.Customer.Suspended)
                            //    CreditNote.Customer.Suspended = CreditNote.Customer.CreditLimitValue <= CreditNote.Customer.CreditUsed;

                            _CustomerRepository.Edit(CreditNote.Customer);
                        }

                        #endregion

                        if (cancelado.Msj == "9")
                        {
                            try
                            {
                                CreditNote.InvoiceStatusId_FK = 9;
                                Factura.ToPay += CreditNote.ToPay;


                            

                                foreach (var item in CreditNote.CFDI_InvoiceItem)
                                {

                                    var Article = Factura.CFDI_InvoiceItem.Where(a => a.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault();

                                    if (Article.PickingListItem != null)
                                    {
                                        if (Article.PickingListItem.PickingListItemLot != null)
                                        {
                                            decimal Amount = item.Quantity;

                                            foreach (var itemLot in Article.PickingListItem.PickingListItemLot)
                                            {
                                                #region Inventario

                                                if (Amount <= 0)
                                                    break;

                                                var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK && !a.Finished).FirstOrDefault();

                                                if (LotFisico != null)
                                                {
                                                    if (Amount <= itemLot.Quantity)
                                                    {
                                                        Warehouse_Historical _Historical = new Warehouse_Historical();
                                                        decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                                        //_Historical.AddWarehouseHistorical(LotFisico, 14, data.Id, LotFisico.CurrentQuantity, Amount, false, CurrentUserId, data.Folio, LotFisico.WarehouseLot.WarehouseItem.Quantity, AverageCost, AverageCost);

                                                        LotFisico.CurrentQuantity -= Amount;
                                                        LotFisico.Warehouse_Lot.WarehouseItem.Quantity -= Amount;

                                                        #region Historico de movimientos
                                                        _Historical.AddWarehouseHistorical(LotFisico, 14, CreditNote.Id, (LotFisico.CurrentQuantity + Amount), Amount, false, CurrentUserId, CreditNote.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity + Amount, AverageCost, AverageCost);
                                                        _Warehouse_HistoricalRepository.Add(_Historical);



                                                        #endregion
                                                        item.QuantityReturn -= Amount;
                                                        Amount -= Amount;
                                                    }
                                                    else
                                                    {
                                                        Warehouse_Historical _Historical = new Warehouse_Historical();
                                                        decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                                        //_Historical.AddWarehouseHistorical(LotFisico, 14, data.Id, LotFisico.CurrentQuantity, Amount, false, CurrentUserId, data.Folio, LotFisico.WarehouseLot.WarehouseItem.Quantity, AverageCost, AverageCost);


                                                        LotFisico.CurrentQuantity -= itemLot.Quantity;
                                                        LotFisico.Warehouse_Lot.WarehouseItem.Quantity -= itemLot.Quantity;

                                                        #region Historico de movimientos
                                                        //decimal AverageCost = LotFisico.WarehouseLot.WarehouseItem.Article.AverageCost;

                                                        //Warehouse_Historical _Historical = new Warehouse_Historical();
                                                        _Historical.AddWarehouseHistorical(LotFisico, 14, CreditNote.Id, (LotFisico.CurrentQuantity + itemLot.Quantity), itemLot.Quantity, false, CurrentUserId, CreditNote.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity + itemLot.Quantity, AverageCost, AverageCost);
                                                        _Warehouse_HistoricalRepository.Add(_Historical);

                                                        #endregion

                                                        Article.QuantityReturn -= itemLot.Quantity;

                                                        _InvoiceItemRepository.Edit(Article);

                                                        Amount -= itemLot.Quantity;
                                                    }

                                                    if (LotFisico.CurrentQuantity <= 0)
                                                    {
                                                        LotFisico.Finished = true; 
                                                        if (LotFisico.Warehouse_Ubication != null)
                                                            LotFisico.Warehouse_Ubication.In_use = false;
                                                    }

                                                    _Warehouse_LotItemRepository.Edit(LotFisico);
                                                    _InvoiceItemRepository.Edit(item);

                                                    _unitOfWork.Commit();


                                                }
                                                #endregion


                                            }
                                        }
                                    }

                                }

                            }
                            catch
                            {
                                CreditNote.InvoiceStatusId_FK = 10;
                            }

                            _unitOfWork.Commit();

                            if (Factura.BankTransaction.Any())
                                Factura.InvoiceStatusId_FK = 6; ///se Pasa a Pago parcial
                            else
                                Factura.InvoiceStatusId_FK = 1;   ///se Pasa a Inicial
                        }
                        else
                        {
                            CreditNote.InvoiceStatusId_FK = 8;
                            CreditNote.StatusCancelPolicy = false;
                        }

                        CreditNote.Observations = string.Format("{0}*******{1}**********{2}", CreditNote.Observations, Resource.CancellationComments, Comments);
                        CreditNote.Modified_Date = DateTime.Now;
                        CreditNote.Modified_User = CurrentUserId;

                        _unitOfWork.Commit();


                        scope.Complete();
                    }

                    if (cancelado.Msj == "9")
                    {
                        try
                        {
                            /////Poliza #Pepe
                            //int Sys_PolicyProcessTypeId_FK = 112;
                            //DateTime dt = DateTime.Now;
                            //int Company = CurrentCompanyId;
                            //decimal Ammount = CreditNote.Total * CreditNote.ExchangeRate;    // aquí va el importe 
                            //string Concept = "CNC" + CreditNote.Folio.ToString() + " Cancelación Nota de credito (devolución)";

                            //bool bIVA = _IPolicyService.IVAApply(CreditNote.Customer);

                            //string SubscriptionAccount = bIVA ? "40050010001" : "40060010000";
                            //string ChargeAccount = bIVA ? "11040100000" : "11040200000";

                            //_IPolicyService.Company(Company); _IPolicyService.ERPOperation(Sys_PolicyProcessTypeId_FK); _IPolicyService.ReferenceId(Id);
                            //_IPolicyService.Ammount(Ammount); _IPolicyService.Concept(Concept);
                            //_IPolicyService.ChargeAccount(ChargeAccount); _IPolicyService.SubscriptionAccount(SubscriptionAccount);
                            //_IPolicyService.PolicyDate(dt);

                            //if (Ammount > 0)
                             _IPolicyService.CreatePolicy(112, Id, CurrentCompanyId);

                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, CreditNote.Id, CurrentUserId, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, Factura.Id, CurrentUserId, CurrentCompanyId);
                        }
                        catch
                        {
                        }
                    }
                }

                return Json(cancelado);
            }
            catch
            {

                return Json(0);
            }
        }

        #endregion

        #region Private
        private ResponseStamped SendInvoicePack(int Id, CFDI_Invoice origin, bool Return)
        {
            try
            {
                int Company = 0;
                //string FolioInvoice = "";
                RingingData data = new RingingData();
                var dataCreditNote = _InvoiceRepository.GetSingle(a => a.Id == Id, 
                    a => a.SAT_PaymentMethod, 
                    a => a.SAT_WayToPay, 
                    a => a.SAT_UseCFDI, 
                    a => a.Company, 
                    a=>a.Company.SAT_TaxRegime,
                    a => a.Customer, 
                    a => a.CFDI_InvoiceItem.Select(s => s.Article));

                if (dataCreditNote == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataCreditNote.Cat_CompanyId_FK;

                ///Facturas relacionadas
                ///
                List<ComprobanteCfdiRelacionadosCfdiRelacionado> list = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();
                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string ParameterInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);
                //_ParameterRepository.GetParameter("Invoice", "NomenclatureFolio");
                //string FolioInvoice = "";

                Stamped timbre = new Stamped();
                if (Return)
                {
                    data.CFDIRelacionados = new CFDIRelacionados();
                    ComprobanteCfdiRelacionadosCfdiRelacionado cfdiRelacionado = new ComprobanteCfdiRelacionadosCfdiRelacionado
                    {
                        UUID = origin.UUID
                    };
                    list.Add(cfdiRelacionado);

                    data.CFDIRelacionados.ListCFDIRelacionado = list;
                    data.CFDIRelacionados.TipoRelacion = "03";
                }
                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataCreditNote.Company.RFC,
                    RegimenFiscal = "601",
                    RazonSocial = dataCreditNote.Company.LegalName
                };

                if (dataCreditNote.Company.SAT_TaxRegime != null)
                    data.DataEmisor.RegimenFiscal = dataCreditNote.Company.SAT_TaxRegime.Name;


                //receptor
                data.DataReceptor = new DataReceptor
                {
                    RFC = dataCreditNote.Customer.RFC,
                    
                    UsoCFDI = dataCreditNote.SAT_UseCFDI.Code,// "P01";
                    RegimenFiscalReceptor = dataCreditNote.Customer.SAT_TaxRegime?.Code,
                    
                    
                };

                

                //XEXX010101000
                if (dataCreditNote.Customer.Foreign)
                    data.DataReceptor.RFC = "XEXX010101000";
                else
                    data.DataReceptor.RFC = dataCreditNote.Customer.RFC;

                if (dataCreditNote.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);

                data.DataReceptor.RazonSocial = dataCreditNote.Customer.CustomerBillTo.LegalName;
                data.DataReceptor.DomicioFIscal = dataCreditNote.Customer.CustomerBillTo.PostalCode;

                if (data.DataReceptor.RFC == "XAXX010101000" || data.DataReceptor.RFC == "XEXX010101000")
                    data.DataReceptor.DomicioFIscal = dataCreditNote.Company.PostalCode;


                //concepto

                if (dataCreditNote.CFDI_InvoiceItem != null)
                {
                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataCreditNote.CFDI_InvoiceItem)
                    {
                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {

                            // oConcepto.Importe = Tofixed._Tofixed(item.Amount, 2);   //oConcepto.Importe = 10m;
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = Tofixed._Tofixed(item.Quantity, 2),
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,

                            Descripcion = item.Article.SAT_ProdServ_Key + "/" + item.Article.SAT_ProdServ_KeyDescription + "/" + item.Article.Name,//oConcepto.Descripcion = "Un misil para la guerra";
                            ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 4)//oConcepto.ValorUnitario = 10m;
                        };
                        //oConcepto.Descuento = 0.0m;
                        oConcepto.Importe = Tofixed._Tofixed(oConcepto.ValorUnitario * oConcepto.Cantidad, 2);

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _InvoiceItemRepository.Edit(item);

                        //if (!dataCreditNote.Customer.Foreign && origin.CFDI_InvoiceItem.Any(a=>a.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)  )
                       // {
                            decimal TasaIva = 0.160000m;
                         
                        if (dataCreditNote.ZeroRate || dataCreditNote.Customer.Foreign || origin.CFDI_InvoiceItem.Any(a => a.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId == 1))
                                TasaIva = 0.000000m;


                            List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                            ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                            {
                                Base = Tofixed._Tofixed(item.Amount, 2),//oImpuestoTrasladado.Base = 9;
                                TasaOCuota = TasaIva,// 0.160000m,
                                TipoFactor = "Tasa",
                                Impuesto = "002",
                                Importe = Tofixed._Tofixed((item.Amount * TasaIva), 2)
                                //Importe = Tofixed._Tofixed((item.Amount * .16m), 2)
                            };

                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                            oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                            {
                                Traslados = lstImpuestosTrasladados.ToArray()
                            };
                       // }
                        lstConceptos.Add(oConcepto);
                    }

                    data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                }

                ///Comprobante
                ///
                data.DataComprobante = new DataComprobante
                {
                    //datos de comprobamte
                    FolioInterno = string.Format("{0}-{1}{2}", dataCreditNote.Company.Prefix, "SO", dataCreditNote.Folio),
                    CodigoPostal = dataCreditNote.Company.PostalCode.ToString(),
                    TipoDeComprobante = "E",
                    MetodoPago = dataCreditNote.SAT_PaymentMethod.Code,//// "PUE";
                    FormaPago= dataCreditNote.SAT_WayToPay.Code,
                    Moneda = dataCreditNote.Currency.Code,
                    CondicionesDePago=dataCreditNote.PaymentTerms?.Name
                };
                if (dataCreditNote.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataCreditNote.Currency.ExchangeRate));


                

                
                
                data.DataComprobante.SubTotal = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
              //  data.DataComprobante.Descuento = 0.0m;
                

                data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;

                if (dataCreditNote.Customer.Foreign)
                    data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                else
                {
                    if (data.ListDataComprobanteConcepto.ListConceptos.Any(a => a.Impuestos != null))
                    {
                        decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 

                        decimal impuesto = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));

                        data.DataComprobante.Total = Tofixed._Tofixed((impuesto + sub), 2); ////el IVA se busacara por cliente
                    }

                }

                dataCreditNote.Total = data.DataComprobante.Total;
                dataCreditNote.ToPay = data.DataComprobante.Total;
                dataCreditNote.SubTotal = data.DataComprobante.SubTotal;
                _InvoiceRepository.Edit(dataCreditNote);
                _unitOfWork.Commit();

                string Patxml1 = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                Stamped timbre1 = new Stamped();


                //string UserPAQ = dataCreditNote.Company.UserNamePac;
                //string PassPaq = dataCreditNote.Company.UserPasswordPac;
                string PassSAT = dataCreditNote.Company.PasswordSAT;
                string PathCER = dataCreditNote.Cat_CompanyId_FK + @"\" + dataCreditNote.Company.FileName_Cer;
                string PathKEY = dataCreditNote.Cat_CompanyId_FK + @"\" + dataCreditNote.Company.FileName_Key;

                string UserPAQ = "";
                string PassPaq = "";
                if (dataCreditNote.Company.ConfigPACS.Any(a => a.PACId == dataCreditNote.Company.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = dataCreditNote.Company.ConfigPACS.Where(a => a.PACId == dataCreditNote.Company.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = dataCreditNote.Company.UserNamePac;
                    PassPaq = dataCreditNote.Company.UserPasswordPac;
                }

                Stamped stamped = new Stamped();
                return stamped.NewStamped(
                    data, 
                    Patxml, 
                    Company, 
                    dataCreditNote.Folio.ToString(), 
                    UserPAQ, 
                    PassPaq, 
                    PassSAT, 
                    PathCER, 
                    PathKEY, 
                    CurrentAppPruduction,
                    dataCreditNote.Company.CompanySystemAlteration.CurrentCfdiVersion,
                    dataCreditNote.Company.CompanySystemAlteration.CurrentPAC
                    );


            }

            catch
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }

         
        public Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            ms.Write(imageBytes, 0, imageBytes.Length);
            return Image.FromStream(ms, true);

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
                return cancel.Cancel(PathFiles, PassSAT, data.UUID, data.Customer.Foreign == true ? "XEXX010101000" : data.Customer.RFC,
                    data.Company.RFC, UserPAQ, PassPaq, data.Total, Patxml, CurrentCompanyId, data.Folio, CurrentAppPruduction, CurrenPAc, PathCER, PathKEY);


            }
            catch (Exception)
            {

                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }

        }

        #endregion 
    }
}