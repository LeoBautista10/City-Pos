using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Services;
using ITNS.ERP.Services.DataToSync;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Transactions;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class ManualInvController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _invoiceItemsRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipToRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValuesTaxesRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<ArticlePrice> _ArticlePriceRepository;
        private readonly IDataToSync _IDataToSync;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;

        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<SA_POSInvoice> _SA_POSInvoiceRepository;
        private readonly IEntityBaseRepository<SA_POSPayJoyBalance> _SA_POSPayJoyBalanceRepository;
        private readonly IEntityBaseRepository<SA_POSPayJoyBalanceItems> _SA_POSPayJoyBalanceItemsRepository;
        private readonly IEntityBaseRepository<SAT_TypeRelation> _SAT_TypeRelationRepository;

        #endregion

        #region Constructor
        public ManualInvController(
             IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> invoiceItemsRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IComboBox ComboBoxExtensions
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<CustomerShipTo> CustomerShipToRepository
            , IEntityBaseRepository<ValueTaxes> ValuesTaxesRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , INotificationServices NotificationServices
            , IEntityBaseRepository<ArticlePrice> ArticlePriceRepository
            , PolicyService IPolicyService
            , IDataToSync iDataToSync
            , IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository
            , IEntityBaseRepository<SA_POS> SA_POSRepository
            , IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
            , IEntityBaseRepository<SA_POSInvoice> SA_POSInvoiceRepository
            , IEntityBaseRepository<SA_POSPayJoyBalance> SA_POSPayJoyBalanceRepository
            , IEntityBaseRepository<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItemsRepository
            , IEntityBaseRepository<SAT_TypeRelation> SAT_TypeRelationRepository
            , IUnitOfWork _iunitOfWork
            ) : base(_iunitOfWork)
        {
            _invoiceItemsRepository = invoiceItemsRepository;
            _InvoiceRepository = InvoiceRepository;
            _CustomerRepository = CustomerRepository;
            _CurrencyRepository = CurrencyRepository;
            _ParameterRepository = ParameterRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _UserRepository = UserRepository;
            _NotificationServices = NotificationServices;
            _IPolicyService = IPolicyService;
            _ArticleRepository = ArticleRepository;
            _CompanyRepository = CompanyRepository;
            _CustomerShipToRepository = CustomerShipToRepository;
            _ValuesTaxesRepository = ValuesTaxesRepository;
            _SaleRepository = SaleRepository;
            _ArticlePriceRepository = ArticlePriceRepository;
            _IDataToSync = iDataToSync;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;

            _SA_POSRepository = SA_POSRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _SA_POSInvoiceRepository = SA_POSInvoiceRepository;
            _SA_POSPayJoyBalanceRepository = SA_POSPayJoyBalanceRepository;
            _SA_POSPayJoyBalanceItemsRepository = SA_POSPayJoyBalanceItemsRepository;

            _SAT_TypeRelationRepository= SAT_TypeRelationRepository;
        }
        #endregion

        // GET: Finance/ManualInv
        #region Actions 
        public ActionResult Index()
        {
           

            ICollection<InvoiceVM> vm = new List<InvoiceVM>();
            ViewBag.cmbCustomer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.TypeInvoice = _ComboBoxExtensions.GetTypeInvoice().Where(w => w.Value == "4" || w.Value == "5");
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();

            ViewBag.ActionMenuUrl = "/Finance/ManualInv/Index";
            ViewBag.ActionMenuOperation = "Detail";

            try
            {
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                DateTime DateStart = DateTime.Now.AddMonths(-2);
                DateTime DateEnd = DateTime.Now;

                //var data = _InvoiceRepository.GetInvoiceManual(DateStart, DateEnd, null, CurrentCompanyId,null, null);
                //decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                //decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);

                //foreach (var item in data)
                //    vm.Add(new InvoiceVM(item, USD, MNX, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList)));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
              + "; Busqueda ; Catalogo Exchange ManualInv;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch 
            { }



            return View("Index", vm);
        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? cmbCustomer, int? cmbTypeInvoice, int? Status)
        {
            ViewBag.ActionMenuUrl = "/Finance/ManualInv/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();

            ICollection<InvoiceVM> vm = new List<InvoiceVM>();
            try
            {
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                var data = _InvoiceRepository.GetInvoiceManual(DateStart, DateEnd, cmbCustomer, CurrentCompanyId, cmbTypeInvoice, Status);
                decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);

                foreach (var item in data)
                    vm.Add(new InvoiceVM(item, USD, MNX, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList)));

            }
            catch (Exception e)
            {

            }
            ViewBag.cmbCustomer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.TypeInvoice = _ComboBoxExtensions.GetTypeInvoice().Where(w=> w.Value=="4" || w.Value=="5");
            return View("Index", vm);
        }

        public ActionResult Create()
        {
            var StampInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.StampInvoice;
            InvoiceVM vm = new InvoiceVM();
            try
            {
                vm.User = CurrentUserFullName;
                vm.FolioNomenclature = string.Format("{0}-{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), "0000");
                vm.Date = DateTime.Now;
                vm.Retention = false;
                vm.OrderReference = false;
                vm.TypeSale = 1;
                vm.ZeroRate = false;
                vm.InvoiceTransferInformationVM = new InvoiceTransferInformationVM();
               
            }
            catch
            {
            }
            ViewBag.Action = "Create";

                
            GetViewbags();
            ViewBag.ActionMenuUrl = "/Finance/ManualInv/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.New + " " + Resource.ServiceInvoice;
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);


            return View("Create", vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InvoiceVM vm)
        {
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            var StampInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.StampInvoice;
            int newInvoiceId = 0;
            Comprobante comprobante = new Comprobante();
            Stamped timbre = new Stamped();
            decimal ValueTaXR = 0;
            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                if (vm.Cat_SAT_UseCFDIId == null)
                    ModelState.AddModelError("Cat_SAT_UseCFDIId", Resource.Required);
                

                var CustomerF = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

                if (CustomerF == null)
                    ModelState.AddModelError("", string.Format("{0} {1}", Resource.Customer, Resource.NotFound));

                if (vm != null)
                {
                    if (vm.Lst_items == null)
                        ModelState.AddModelError("Lst_items", Resource.Required);
                    

                    if (vm.Retention)
                    {
                        ValueTaXR = _ValuesTaxesRepository.GetSingle(a => a.Id == vm.TaxeId).Value;
                        if (ValueTaXR == 0 || ValueTaXR < 0)
                            ModelState.AddModelError("",Resource.SelectedTaxNotValid);
                    }

                  
                  
                        if (CustomerF.CreditLimit)
                        {
                         
                            if (vm.Lst_items.Sum(b => b.Importe) > CustomerF.CreditLimitValue)
                                ModelState.AddModelError("", Resource.Error + ": " + Resource.ErrorLimitCreditSale);
                        }

                        if(CustomerF.SuspendedBilling)
                            ModelState.AddModelError("CustomerId", Resource.Warning + ": " + Resource.MSJ_SuspendedBilling);

                    

                }

                var invalidItems = ModelState.Where(ms => ms.Value.Errors.Any());
               

                if (ModelState.IsValid)
                {
                    #region ProcesoPrincipal
                    using (TransactionScope scope = new TransactionScope())
                    {

                        CustomerShipTo ST = CustomerF.CustomerShipTo.Where(w => w.Id == vm.ShipTo).FirstOrDefault();
                       
                        int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        CFDI_Invoice NewInvoice = new CFDI_Invoice
                        {
                            Cat_LegentInvoiceId_FK = ST.Cat_LegentInvoiceId_FK
                        };
                        if (ST.TypeOperationId == 1)
                            vm.ZeroRate = true;
                        var total = vm.Lst_items.Sum(b => b.Importe);
                        if (CustomerF.Foreign || vm.ZeroRate == true)
                            vm.Total = total;
                        else
                        {
                            //if (ST.TypeOperationId != 1)
                            //{
                                foreach (var v in vm.Lst_items)
                                {
                                    v.Impuesto = ((v.Importe * decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"))) / 100);
                                    v.RetentionAmount = vm.Retention ? ((v.Importe * ValueTaXR) / 100) : 0;
                                }

                                vm.RetentionAmount = vm.Retention ? ((total * ValueTaXR) / 100) : 0;
                                decimal subtotal_Iva = (total.Value * decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA")) / 100);
                                vm.Total = (total + subtotal_Iva) - (vm.RetentionAmount == null ? 0 : vm.RetentionAmount.Value);
                            //}
                            //else
                              //  vm.Total = total;
                        }

                        if (CustomerF.CreditLimit)
                        {
                            CustomerF.CreditUsed += (total.Value*(vm.ExchangeRate??1));
                            _CustomerRepository.Edit(CustomerF);
                        }

                        NewInvoice.NewInvoiceMA(vm, vm.Lst_items.ToList(), CurrentUserId, Folio, _CurrencyRepository.GetExchangeRateOfCurrency(vm.Cat_CurrencyId.Value));
                        NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                        NewInvoice.Cat_SellerId_FK = vm.SellerId;

                        NewInvoice.CurrentCfdiVersion = CurrentCfdiVersion;
                        List<int> IdArt = NewInvoice.CFDI_InvoiceItem.Select(s => s.Cat_ArticleId_FK).ToList();
                        var art = _ArticleRepository.GetAll().Where(a => IdArt.Contains(a.Id) && a.Code == "ANT").ToList();
                        if (art.Count() > 0)
                            NewInvoice.Cat_TypeInvoiceId_FK = 4;


                        NewInvoice.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                        if (CustomerF.Foreign || vm.ZeroRate == true)
                            NewInvoice.IVA = 0.000000m;

                        //if (!CustomerF.Foreign && ST.TypeOperationId != 1 && vm.ZeroRate==false)
                        if (!CustomerF.Foreign && vm.ZeroRate == false)
                        {
                            NewInvoice.SubTotal = NewInvoice.Total - ((NewInvoice.CFDI_InvoiceItem.Sum(s => s.Amount) * decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"))) / 100);
                            if (vm.Retention)
                            {
                                NewInvoice.Retention = true;
                                NewInvoice.RetentionRate = ValueTaXR;
                                NewInvoice.RetentionAmount = vm.RetentionAmount;
                            }
                        }
                        else
                        {
                            NewInvoice.SubTotal = NewInvoice.Total;
                        }
                        NewInvoice.Cat_PaymentTermsId_FK = _CustomerRepository.GetSingle(s => s.Id == NewInvoice.Cat_CustomerId_FK).Cat_PaymentTermsId_FK.Value;
                        _InvoiceRepository.Add(NewInvoice);

                        _unitOfWork.Commit();

                        if (StampInvoice)
                        {
                            var Response = SendInvoicePack(NewInvoice.Id);
                            if (!Response.Error)
                            {
                                newInvoiceId = NewInvoice.Id;
                                scope.Complete();

                            }
                            else
                                ModelState.AddModelError("", Response.Msj);
                        }
                        else
                        {
                            newInvoiceId = NewInvoice.Id;
                            scope.Complete();
                        }
                     
                    }
                    #endregion

                    #region Póliza
                    /*
                     *  Si hay una nueva factura, generar la póliza correspondiente
                     *  y enviar a la pantalla detalle de la factura
                     */
                    if (newInvoiceId > 0)
                    {
                        var Invoice = _InvoiceRepository.FindBy(a => a.Id == newInvoiceId).FirstOrDefault();

                        if (Invoice != null)
                        {
             


                            //string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            //string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));

                            //string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();

                            //if (uuid != "")
                            //{
                            //    Invoice.UUID = uuid;
                            //    _InvoiceRepository.Edit(Invoice);
                            //    _unitOfWork.Commit();
                            //}

                            string uuid = "";

                            if (StampInvoice)
                            {
                                string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));

                                uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();
                            }
                            else
                            {
                                uuid = Guid.NewGuid().ToString().ToUpper();
                            }

                            if (!string.IsNullOrEmpty(uuid))
                            {
                                Invoice.UUID = uuid;
                                _InvoiceRepository.Edit(Invoice);
                                _unitOfWork.Commit();
                            }

                        }


                        if (Invoice.Cat_TypeInvoiceId_FK == 4)
                        {
                            _IPolicyService.CreatePolicy(104,newInvoiceId, CurrentCompanyId);
                        }
                        else if (Invoice.Cat_TypeInvoiceId_FK == 5)
                        {
                            _IPolicyService.CreatePolicy(105, newInvoiceId, CurrentCompanyId);
                        } 

                       
                        if (StampInvoice)
                        {
                            SendMailInvoice(newInvoiceId);
                        }
                        else
                        {
                            SenNonStampedMail(newInvoiceId);
                        }
                        _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, newInvoiceId, CurrentUserId, CurrentCompanyId);

                        return RedirectToAction("Detail", new { Id = newInvoiceId });
                    }
                    #endregion

                }
                else
                {
                    ModelState.AddModelError("", Resource.ThereOneOrMoreErrorsMarckPleaseCheck);
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:

            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Finance/ManualInv/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.New + " " + Resource.ServiceInvoice;
            GetViewbags();

            return View("Create", vm);

        }
         
        public ActionResult Detail(int Id)
        {
            InvoiceVM vm = new InvoiceVM();
            try
            {
                

                var data = _InvoiceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK==CurrentCompanyId, i => i.InvoiceInvoicesRelatedAP.Select(s => s.Invoice_OR), i => i.InvoiceInvoicesRelatedOR.Select(s => s.Invoice_AP));
                if (data == null)
                    return RedirectToAction("Index");

                decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);

                vm = new InvoiceVM(data, USD, MNX,data.Company.CompanyStartFolio.PrefixPickingList );

            }
            catch
            {
                return RedirectToAction("Index");
            }
            //ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Action = "Detail";
            //ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            //ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            //ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/Finance/ManualInv/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.ServiceInvoice;
            //ViewBag.TaxIVA = _ParameterRepository.GetParameter("Admin", "IVA");
            //ViewBag.Article = _ComboBoxExtensions.GetArticleSE(CurrentCompanyId, true);
            //ViewBag.UsoCFDI = _ComboBoxExtensions.GetUsoCFDI(true);
            //ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 1, null);
            GetViewbags();
            return View("Create", vm);
        }

        public ActionResult GetPdfInvoice(int Id)
        {
            InvoicePDF vm = new InvoicePDF();
            Stamped timbre = new Stamped();

            Comprobante comprobante = new Comprobante();
            CFDI_Invoice data = new CFDI_Invoice();
            string PathTemp = "";
         
                data = _InvoiceRepository.GetSingle(a => a.Id == Id && 
                                                        a.Cat_CompanyId_FK==CurrentCompanyId, 
                                                        a => a.SAT_PaymentMethod, 
                                                        a => a.SAT_WayToPay, 
                                                        a => a.SAT_UseCFDI, 
                                                        a => a.Company, 
                                                        a => a.Customer, 
                                                        a => a.CustomerShipTo, 
                                                        a => a.CFDI_InvoiceItem.Select(s => s.Article), 
                                                        a => a.InvoiceRelationNC.Select(s => s.Invoice_OR),
                                                        a => a.InvoiceInvoicesRelatedAP.Select(b => b.Invoice_OR),
                                                        a => a.InvoiceInvoicesRelatedAP.Select(b => b.SAT_TypeRelation)

                                                        );

                if (data == null)
                    return RedirectToAction("Index");


            if (data.Company.CompanySystemAlteration.StampInvoice == false)
                return RedirectToAction("GetPdfInvoiceNonTax", new { InvoiceId = Id });

            vm = new InvoicePDF(data)
                {
                    Folio = data.Folio.ToString()
                };

            



                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;



                Patxml += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + ".png";
                PathTemp = Server.MapPath(PathTemp);

                switch (data.CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data, _XMlToClassCFDI.GetDataCfdi_33())
                        {
                            CadenaOriginal = _XMlToClassCFDI.GeneradorCadenas(data.CurrentCfdiVersion),
                            ObtenerCadenaTimbre = _XMlToClassCFDI.ObtenerCadenaTimbre(data.CurrentCfdiVersion)
                        };
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data, _XMlToClassCFDI40.GetDataCfdi_40())
                        {
                            CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(data.CurrentCfdiVersion),
                            ObtenerCadenaTimbre= _XMlToClassCFDI40.ObtenerCadenaTimbre(data.CurrentCfdiVersion)
                        };
                        break;
                }
                ViewBag.IVA = data.IVA;





                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, " ", data.Currency.Code);
                else
                { 
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, " ", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false,
                           data.Currency.Code == "MXN" ? "pesos " : " ",
                           " " + data.Currency.Code);
            } 

                Image img = Base64ToImage(vm.QR_Base64);
                img.Save(PathTemp);
                ViewBag.IMG = PathTemp;
    
            PDFResult builder;


            //if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
            //    builder = new PDFResult(this, "PdfCreditNote", vm, false, Resource.Cancelled);
            //else
            //    builder = new PDFResult(this, "PdfCreditNote", vm);

            if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                builder = new PDFResult(this, "PdfInvoice", vm, false, Resource.Cancelled);
            else
                builder = new PDFResult(this, "PdfInvoice", vm);



            var pdf = builder.GetPdf();
            System.IO.File.Delete(PathTemp);
            return pdf;

        }

        public ActionResult GetPdfInvoiceNonTax(int InvoiceId)
        {
            InvoicePDF vm = new InvoicePDF();
            Stamped timbre = new Stamped();
            ViewBag.FormatDate = CurrentFormatDate;
            Comprobante comprobante = new Comprobante();
            CFDI_Invoice data = new CFDI_Invoice();
            string PathTemp = "";

            data = _InvoiceRepository.GetSingle(a => a.Id == InvoiceId &&
                                                    a.Cat_CompanyId_FK == CurrentCompanyId,
                                                    a => a.SAT_PaymentMethod,
                                                    a => a.SAT_WayToPay,
                                                    a => a.SAT_UseCFDI,
                                                    a => a.Company,
                                                    a => a.Customer,
                                                    a => a.CustomerShipTo,
                                                    a => a.CFDI_InvoiceItem.Select(s => s.Article),
                                                    a => a.InvoiceRelationNC.Select(s => s.Invoice_OR),
                                                    a => a.InvoiceInvoicesRelatedAP.Select(b => b.Invoice_OR),
                                                    a => a.InvoiceInvoicesRelatedAP.Select(b => b.SAT_TypeRelation)

                                                    );

            if (data == null)
                return RedirectToAction("Index");


          

            vm = new InvoicePDF(data)
            {
                Folio = data.Folio.ToString()
            };





            string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
            PathTemp = Patxml;



           

            switch (data.CurrentCfdiVersion)
            {
                case Model.System.enums.CfdiVersion.cfdi_33:
                   
                    vm = new InvoicePDF(data)
                    {
                        
                    };
                    break;
                case Model.System.enums.CfdiVersion.cfdi_40:
                  
                    vm = new InvoicePDF(data)
                    {
              
                    };
                    break;
            }
            ViewBag.IVA = data.IVA;





            if (!data.Customer.ReportES_IN)
                ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, " ", data.Currency.Code);
            else
            {
                if (ViewBag.Language == 2)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, " ", data.Currency.Code);
                else
                    ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false,
                       data.Currency.Code == "MXN" ? "pesos " : " ",
                       " " + data.Currency.Code);
            }

           

            PDFResult builder;

            if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                builder = new PDFResult(this, "PdfInvoiceNonTax", vm, false, Resource.Cancelled);
            else
                builder = new PDFResult(this, "PdfInvoiceNonTax", vm);



            var pdf = builder.GetPdf();
           
            return pdf;

        }


        public ActionResult DowloadXML(int Id)
        {
            try
            {
                var CustomerRequest = _InvoiceRepository.GetSingle(a => a.Id == Id&& a.Cat_CompanyId_FK==CurrentCompanyId);
                if (CustomerRequest == null)
                    return null;


                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePath = DefaulFolder + "/" + CustomerRequest.Cat_CompanyId_FK + "/Ingreso/" + CustomerRequest.Folio + "/" + CustomerRequest.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePath);

                //  Patxml += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";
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
                var DataCfdi = _InvoiceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK==CurrentCompanyId);
                if (DataCfdi == null)
                    return null;


                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePath = DefaulFolder + "/" + DataCfdi.Cat_CompanyId_FK + "/Cancelacion/" + DataCfdi.Folio + "/" + DataCfdi.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePath);


                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, DataCfdi.Folio + "_Timbrado.xml");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
         
        public ResponseStamped InvoiceNCTotal(int InvoiceId, string Observations)
        {

            int NewCalcelId = 0;
            Comprobante comprobante = new Comprobante();
            Stamped timbre = new Stamped();
            CFDI_Invoice creditNoteReturn;
            ResponseStamped response = new ResponseStamped();
            
            try
            {
                if (InvoiceId == 0)
                    ModelState.AddModelError("", Resource.SelectAtLeastOneInvoice);

                var data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId && a.Cat_CompanyId_FK==CurrentCompanyId).FirstOrDefault();

                if (data == null)
                    return new ResponseStamped(Resource.AnUnexpectedError, true);

                decimal Tax = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                using (TransactionScope scope = new TransactionScope())
                {
                    creditNoteReturn = new CFDI_Invoice
                    {
                        Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId),
                        ExchangeRate = data.Currency.ExchangeRate,
                        Total = data.Total,
                        SubTotal = data.SubTotal, // data.Total - IVA,
                        Paid=0,
                        ToPay = data.Total,
                        Observations = Observations,
                        IVA=data.IVA,
                        InvoiceStatusId_FK = 7,
                        Cat_CustomerId_FK = data.Cat_CustomerId_FK,
                        Cat_PaymentTermsId_FK=data.Cat_PaymentTermsId_FK,
                        CAT_CreditNoteConceptId_FK = 2,
                        Cat_SAT_TypeRelationId_FK = 1,
                        Cat_SAT_WayToPayId_FK = data.Cat_SAT_WayToPayId_FK,
                        Cat_SAT_PaymentMethodId_FK = data.Cat_SAT_PaymentMethodId_FK,
                        Cat_SAT_UseCFDIId_FK = 2,
                        Cat_SAT_TypeDocumentId_FK = 2,
                        Cat_CurrencyId_FK = data.Cat_CurrencyId_FK,
                        Cat_CompanyId_FK=data.Cat_CompanyId_FK,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now,
                        Cat_TypeInvoiceId_FK = 2,
                        CurrentCfdiVersion=CurrentCfdiVersion
                        
                    };

                    ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();

                    foreach(var item in data.CFDI_InvoiceItem)
                    {
                        items.Add(new CFDI_InvoiceItem()
                        {
                            InvoiceId_FK = creditNoteReturn.Id,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            AverageCost = item.AverageCost,
                            Cat_ArticleId_FK =item.Cat_ArticleId_FK,
                            Amount = item.Amount,
                            IVA =item.IVA,
                            Observations = item.Observations,
                            Created_User =CurrentUserId,
                            Created_Date = DateTime.Now
                        });
                    }

                    creditNoteReturn.CFDI_InvoiceItem = items;

                    CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation
                    {
                        InvoiceId_NC= creditNoteReturn.Id,
                        InvoiceId_OR = data.Id,
                        InvoiceId_AP = data.Id,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        Amount = data.Total
                    };

                    creditNoteReturn.InvoiceRelationNC.Add(InvoiceRelation);

                    _InvoiceRepository.Add(creditNoteReturn);

                    _unitOfWork.Commit();

                    data.ToPay = 0;
                    data.Observations = string.Format("{0}*******{1}**********{2}", data.Observations, Resource.CancellationComments, Observations);
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;
                    data.InvoiceStatusId_FK = 3;

                    _unitOfWork.Commit();

                    response = SendInvoicePack(creditNoteReturn.Id, data);
                   
                    if (!response.Error)
                    {
                        NewCalcelId = creditNoteReturn.Id;
                        scope.Complete();
                    }
                    else
                    {
                        ModelState.AddModelError("", response.Msj);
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

                        string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                        string PathXml = Path.Combine(PathSystem, Cancel.Cat_CompanyId_FK.ToString(), "Egreso", Cancel.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cancel.Folio));

                        string uuid = new XMlToClassCFDI(Cancel.CurrentCfdiVersion, PathXml).Get_UUID();

                        if (uuid != "")
                        {
                            Cancel.UUID = uuid;
                            _InvoiceRepository.Edit(Cancel);
                            _unitOfWork.Commit();
                        }

                        


                    }

                    if (data.Customer.CreditLimit)
                    {
                        data.Customer.CreditUsed -= (data.SubTotal * data.ExchangeRate);
                        data.Customer.CreditUsed = data.Customer.CreditUsed < 0 ? 0 : data.Customer.CreditUsed;
                        // data.Customer.CreditUsed = data.Customer.CreditUsed < 0 ? 0 : data.Customer.CreditUsed;

                        //if (data.Customer.Suspended)
                        //    data.Customer.Suspended = data.Customer.CreditLimitValue <= data.Customer.CreditUsed;

                        _CustomerRepository.Edit(data.Customer);

                    }


                    _IPolicyService.CreatePolicy(111, Cancel.Id, CurrentCompanyId);

                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, NewCalcelId, CurrentUserId, CurrentCompanyId);
                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, InvoiceId, CurrentUserId, CurrentCompanyId);

                }
            }
            catch(Exception e)
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
            return response;
        }

        public ResponseStamped InvoiceCancel(int InvoiceId, string Observations)
        {
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId && a.Cat_CompanyId_FK==CurrentCompanyId).FirstOrDefault();

                var cancelado = SendInvoiceCancel(InvoiceId);

                if (!cancelado.Error)
                {
                    if (cancelado.Msj == "9")
                    { 
                        data.InvoiceStatusId_FK = 9; 
                        try
                        {
                            /*
                           *  Póliza Contable 115      
                           */
                            _IPolicyService.CreatePolicy(115, data.Id, CurrentCompanyId);
                             
                        }
                        catch { }

                        if (data.SA_POSPJB_PACommission != null && data.SA_POSPJB_PACommission.Count() > 0)
                        { 
                            var FirtsPJBalance = data.SA_POSPJB_PACommission.First();

                            if (FirtsPJBalance != null)
                            {
                                FirtsPJBalance.CFDI_InvoicePACComissionId_FK = null; 

                                if (FirtsPJBalance.CFDI_InvoiceId_FK == null && FirtsPJBalance.CFDI_InvoicePACComissionId_FK == null && FirtsPJBalance.CFDI_InvoicePOCommisionId_FK == null)
                                    FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.Conciliado;
                                else
                                    FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.FacturadoParcial;


                                List<int> ItemsToUpdateStatus = FirtsPJBalance.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "paymentCommission" || a.TransactionType == "paymentCommissionRefund"))
                                                                                                      .Select(a => a.Id)
                                                                                                      .ToList();

                                string QueryUpdateSql = string.Format("UPDATE Tb_SA_POSPayJoyBalanceItems SET Status=@StatusId, Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN ({0})", string.Join(", ", ItemsToUpdateStatus));
                                Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        {"StatusId", (int)PayJoyBalanceItemStatus.Reconciled },
                                        { "UserId", CurrentUserId },
                                    };
                                int ItemsToUpdated = _SA_POSPayJoyBalanceRepository.ExecuteSqlCommand(QueryUpdateSql, Parameters);

                                FirtsPJBalance.Modified_Date = DateTime.Now;
                                FirtsPJBalance.Modified_User = CurrentUserId;
                                _SA_POSPayJoyBalanceRepository.Edit(FirtsPJBalance);
                            }

                        }

                        if (data.SA_POSPJB_POCommission != null && data.SA_POSPJB_POCommission.Count > 0)
                        {
                            var FirtsPJBalance = data.SA_POSPJB_POCommission.First();

                            if (FirtsPJBalance != null)
                            {
                                FirtsPJBalance.CFDI_InvoicePOCommisionId_FK = null;


                                if (FirtsPJBalance.CFDI_InvoiceId_FK == null && FirtsPJBalance.CFDI_InvoicePACComissionId_FK == null && FirtsPJBalance.CFDI_InvoicePOCommisionId_FK == null)
                                    FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.Conciliado;
                                else
                                    FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.FacturadoParcial;

                                FirtsPJBalance.Modified_Date = DateTime.Now;
                                FirtsPJBalance.Modified_User = CurrentUserId; 

                                List<int> ItemsToUpdateStatus = FirtsPJBalance.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "purchaseCommission" || a.TransactionType == "purchaseCommissionRefund"))
                                                                                                       .Select(a => a.Id)
                                                                                                       .ToList();

                                string QueryUpdateSql = string.Format("UPDATE Tb_SA_POSPayJoyBalanceItems SET Status=@StatusId, Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN ({0})", string.Join(", ", ItemsToUpdateStatus));
                                Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        {"StatusId", (int)PayJoyBalanceItemStatus.Reconciled },
                                        { "UserId", CurrentUserId },
                                    };
                                int ItemsToUpdated = _SA_POSPayJoyBalanceRepository.ExecuteSqlCommand(QueryUpdateSql, Parameters); 
                                _SA_POSPayJoyBalanceRepository.Edit(FirtsPJBalance);
                            }
                        }


                    }
                    else
                    {
                        data.InvoiceStatusId_FK = 8;
                        data.StatusCancelPolicy = false;
                    }

                    data.Observations = string.Format("{0}*******{1}**********{2}", data.Observations, Resource.CancellationComments, Observations);
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;

                    if (data.Customer.CreditLimit)
                    {
                        data.Customer.CreditUsed -= data.SubTotal * data.ExchangeRate;
                        data.Customer.CreditUsed = data.Customer.CreditUsed < 0?0: data.Customer.CreditUsed;

                        //if (data.Customer.Suspended)
                        //    data.Customer.Suspended = data.Customer.CreditLimitValue <= data.Customer.CreditUsed;

                        _CustomerRepository.Edit(data.Customer);
                    }

                    _unitOfWork.Commit();
                }

                return cancelado;

            }
            catch 
            { 
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }

        public bool SendMailInvoice(int InvoiceId)
        {
            try
            {
                InvoicePDF vm = new InvoicePDF();
                Stamped timbre = new Stamped();

                Comprobante comprobante = new Comprobante();
                CFDI_Invoice data = new CFDI_Invoice();
                string PathImagen = "", Patxml="";
                try
                {
              

                    if (data == null)
                        return false;

                    vm = new InvoicePDF(data)
                    {
                        Folio = data.Folio.ToString()
                    };





                     Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    PathImagen = Patxml;



                    Patxml += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                    PathImagen += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + ".png";
                    PathImagen = Server.MapPath(PathImagen);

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
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, " ", data.Currency.Code);
                    else
                    {
                        if (ViewBag.Language == 2)
                            ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, " ", data.Currency.Code);
                        else
                            ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false,
                                data.Currency.Code == "MXN" ? "pesos " : " ",
                                " " + data.Currency.Code);
                    }

                    Image img = Base64ToImage(vm.QR_Base64);
                    img.Save(PathImagen);
                    ViewBag.IMG = PathImagen;

                    vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), data.Folio);

                }
                catch
                {

                    return false;
                }

                string patXMLAttschent = Server.MapPath(Patxml);

                List<Attachment> lst = new List<Attachment>();

                PDFResult builder;

                builder = new PDFResult(this, "PdfCreditNote", vm);


                    lst.Add(new Attachment(builder.GetPdfStream(), string.Format("{0}{1}", _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Prefix, vm.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));
                    lst.Add(new Attachment(patXMLAttschent, System.Net.Mime.MediaTypeNames.Application.Octet
                    ));
              

                var response = _NotificationServices.SendInvoice(InvoiceId, lst);
                if(System.IO.File.Exists(PathImagen))
                    System.IO.File.Delete(PathImagen);

                return response;

            }
            catch
            {
                return false;
            }
        }

        public bool SenNonStampedMail(int InvoiceId)
        {
            try
            {
                InvoicePDF vm = new InvoicePDF();
                Stamped timbre = new Stamped();

                Comprobante comprobante = new Comprobante();
                CFDI_Invoice data = new CFDI_Invoice();
                string PathImagen = "", Patxml = "";
                try
                {


                    if (data == null)
                        return false;

                    vm = new InvoicePDF(data)
                    {
                        Folio = data.Folio.ToString()
                    };





                    Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    PathImagen = Patxml;



                 

                    switch (data.CurrentCfdiVersion)
                    {
                        case Model.System.enums.CfdiVersion.cfdi_33:
                           
                            vm = new InvoicePDF(data)
                            {
                                
                            };
                            break;
                        case Model.System.enums.CfdiVersion.cfdi_40:
                            
                            vm = new InvoicePDF(data)
                            {
                                
                            };
                            break;
                    }
                    ViewBag.IVA = data.IVA;



                    if (!data.Customer.ReportES_IN)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, " ", data.Currency.Code);
                    else
                    {
                        if (ViewBag.Language == 2)
                            ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, " ", data.Currency.Code);
                        else
                            ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false,
                                data.Currency.Code == "MXN" ? "pesos " : " ",
                                " " + data.Currency.Code);
                    }

              

                    vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), data.Folio);

                }
                catch
                {

                    return false;
                }

                string patXMLAttschent = Server.MapPath(Patxml);

                List<Attachment> lst = new List<Attachment>();

                PDFResult builder;

                builder = new PDFResult(this, "PdfInvoiceNonTax", vm);


                lst.Add(new Attachment(builder.GetPdfStream(), string.Format("{0}{1}", _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Prefix, vm.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));
                lst.Add(new Attachment(patXMLAttschent, System.Net.Mime.MediaTypeNames.Application.Octet
                ));


                var response = _NotificationServices.SendInvoice(InvoiceId, lst);
                if (System.IO.File.Exists(PathImagen))
                    System.IO.File.Delete(PathImagen);

                return response;

            }
            catch
            {
                return false;
            }
        }

        public ActionResult Clone(int Id)
        {
            var vm = new InvoiceVM();
            try
            {


                var data = _InvoiceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId, i=> i.InvoiceInvoicesRelatedAP.Select(s=> s.Invoice_OR), i => i.InvoiceInvoicesRelatedOR.Select(s => s.Invoice_AP));
                if (data == null)
                    return RedirectToAction("Index");

                decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                 
                vm = new InvoiceVM(data, USD, MNX, data.Company.CompanyStartFolio.PrefixPickingList)
                {
                    User = CurrentUserFullName,
                    FolioNomenclature = string.Format("{0}-{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), "0000"),
                    Date = DateTime.Now,
                    TypeSale = 1,
                    
                };
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Finance/ManualInv/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.New + " " + Resource.ServiceInvoice;
            GetViewbags();
            ViewBag.FromClone = true;
            return View("Create", vm);
        }


        public ActionResult ReplacementXML(int Id)
        {
            var vm = new InvoiceVM();
            var StampInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.StampInvoice;
            try
            {


                var data = _InvoiceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (data == null)
                    return RedirectToAction("Index");

                decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);

                vm = new InvoiceVM(data, USD, MNX, data.Company.CompanyStartFolio.PrefixPickingList)
                {
                    User = CurrentUserFullName,
                    FolioNomenclature = string.Format("{0}-{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), "0000"),
                    Date = DateTime.Now,
                    TypeSale = 1,

                };
                vm.IdInvoiceR = Id;
                vm.FolioInvoiceR = string.Format("{0}-{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), data.Folio);
                vm.UUIDInvoiceR = data.UUID;
                vm.Created_Date = data.Created_Date.ToString();
                vm.User = data.User.FullName;
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.Action = "ReplacementXML";
            ViewBag.ActionMenuUrl = "/Finance/ManualInv/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.Replacement + " " + Resource.ServiceInvoice;
            GetViewbags();

            return View("Create", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReplacementXML(InvoiceVM vm)
        {
            int newInvoiceId = 0;
            Comprobante comprobante = new Comprobante();
            Stamped timbre = new Stamped();
            var StampInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.StampInvoice;
            decimal ValueTaXR = 0;
            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                if (vm.Cat_SAT_UseCFDIId == null)
                    ModelState.AddModelError("Cat_SAT_UseCFDIId", Resource.Required);


                var CustomerF = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

                if (CustomerF == null)
                    ModelState.AddModelError("", string.Format("{0} {1}", Resource.Customer, Resource.NotFound));

                if (vm != null)
                {
                    if (vm.Lst_items == null)
                        ModelState.AddModelError("Lst_items", Resource.Required);


                    if (vm.Retention)
                    {
                        ValueTaXR = _ValuesTaxesRepository.GetSingle(a => a.Id == vm.TaxeId).Value;
                        if (ValueTaXR == 0 || ValueTaXR < 0)
                            ModelState.AddModelError("", Resource.SelectedTaxNotValid);
                    }



                    if (CustomerF.CreditLimit)
                    {

                        if (vm.Lst_items.Sum(b => b.Importe) > CustomerF.CreditLimitValue)
                            ModelState.AddModelError("", Resource.Error + ": " + Resource.ErrorLimitCreditSale);
                    }

                    if (CustomerF.SuspendedBilling)
                        ModelState.AddModelError("CustomerId", Resource.Warning + ": " + Resource.MSJ_SuspendedBilling);



                }

                var invalidItems = ModelState.Where(ms => ms.Value.Errors.Any());


                if (ModelState.IsValid)
                {
                    #region ProcesoPrincipal
                    using (TransactionScope scope = new TransactionScope())
                    {

                        CustomerShipTo ST = CustomerF.CustomerShipTo.Where(w => w.Id == vm.ShipTo).FirstOrDefault();
                        int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        CFDI_Invoice NewInvoice = new CFDI_Invoice
                        {
                            Cat_LegentInvoiceId_FK = ST.Cat_LegentInvoiceId_FK
                        };

                        var total = vm.Lst_items.Sum(b => b.Importe);
                        if (CustomerF.Foreign || vm.ZeroRate == true)
                            vm.Total = total;
                        else
                        {
                            //if (ST.TypeOperationId != 1)
                            //{
                            foreach (var v in vm.Lst_items)
                            {
                                v.Impuesto = ((v.Importe * decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"))) / 100);
                                v.RetentionAmount = vm.Retention ? ((v.Importe * ValueTaXR) / 100) : 0;
                            }

                            vm.RetentionAmount = vm.Retention ? ((total * ValueTaXR) / 100) : 0;
                            decimal subtotal_Iva = (total.Value * decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA")) / 100);
                            vm.Total = (total + subtotal_Iva) - (vm.RetentionAmount == null ? 0 : vm.RetentionAmount.Value);
                            //}
                            //else
                            //  vm.Total = total;
                        }

                        if (CustomerF.CreditLimit)
                        {
                            CustomerF.CreditUsed += (total.Value * (vm.ExchangeRate ?? 1));
                            _CustomerRepository.Edit(CustomerF);
                        }

                        NewInvoice.NewInvoiceMA(vm, vm.Lst_items.ToList(), CurrentUserId, Folio, _CurrencyRepository.GetExchangeRateOfCurrency(vm.Cat_CurrencyId.Value));
                        NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;

                        NewInvoice.CurrentCfdiVersion = CurrentCfdiVersion;
                        List<int> IdArt = NewInvoice.CFDI_InvoiceItem.Select(s => s.Cat_ArticleId_FK).ToList();
                        var art = _ArticleRepository.GetAll().Where(a => IdArt.Contains(a.Id) && a.Code == "ANT").ToList();
                        if (art.Count() > 0)
                            NewInvoice.Cat_TypeInvoiceId_FK = 4;


                        NewInvoice.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                        if (CustomerF.Foreign || vm.ZeroRate == true)
                            NewInvoice.IVA = 0.000000m;
                         
                        if (!CustomerF.Foreign && vm.ZeroRate == false)
                        {
                            NewInvoice.SubTotal = NewInvoice.Total - ((NewInvoice.CFDI_InvoiceItem.Sum(s => s.Amount) * decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"))) / 100);
                            if (vm.Retention)
                            {
                                NewInvoice.Retention = true;
                                NewInvoice.RetentionRate = ValueTaXR;
                                NewInvoice.RetentionAmount = vm.RetentionAmount;
                            }
                        }
                        else
                        {
                            NewInvoice.SubTotal = NewInvoice.Total;
                        }
                        NewInvoice.Cat_PaymentTermsId_FK = _CustomerRepository.GetSingle(s => s.Id == NewInvoice.Cat_CustomerId_FK).Cat_PaymentTermsId_FK.Value;

                        if (vm.IdInvoiceR != 0)
                        {
                            CFDI_InvoiceInvoicesRelated IR = new CFDI_InvoiceInvoicesRelated
                            {
                                InvoiceId_OR_FK = vm.IdInvoiceR,
                                Sys_SAT_TypeRelationId_FK=_SAT_TypeRelationRepository.GetSingle(a=>a.Code=="04").Id,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId
                            };
                            NewInvoice.InvoiceInvoicesRelatedAP.Add(IR);
                        }

                        _InvoiceRepository.Add(NewInvoice);

                        _unitOfWork.Commit();
                        if (StampInvoice)
                        {
                            var Response = SendInvoicePack(NewInvoice.Id);
                            if (!Response.Error)
                            {
                                scope.Complete();
                                newInvoiceId = NewInvoice.Id;
                                //var Responses = InvoiceCancel(vm.IdInvoiceR, "");

                            }
                            else
                                ModelState.AddModelError("", Response.Msj);
                        }
                        else
                        {
                            scope.Complete();
                            newInvoiceId = NewInvoice.Id;
                        }

                  
                    }
                    #endregion

                    #region Póliza
                    /*
                     *  Si hay una nueva factura, generar la póliza correspondiente
                     *  y enviar a la pantalla detalle de la factura
                     */
                    if (newInvoiceId > 0)
                    {
                        var Invoice = _InvoiceRepository.FindBy(a => a.Id == newInvoiceId).FirstOrDefault();

                        if (Invoice != null)
                        {

                            //string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            //string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));

                            //string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();

                            //if (uuid != "")
                            //{
                            //    Invoice.UUID = uuid;
                            //    _InvoiceRepository.Edit(Invoice);
                            //    _unitOfWork.Commit();
                            //}

                            string uuid = "";

                            if (StampInvoice)
                            {

                                string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));

                                uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();
                            }
                            else
                            {
                                uuid = Guid.NewGuid().ToString().ToUpper();
                            }

                            if (!string.IsNullOrEmpty(uuid))
                            {
                                Invoice.UUID = uuid;
                                _InvoiceRepository.Edit(Invoice);
                                _unitOfWork.Commit();
                            }

                        }


                        if (Invoice.Cat_TypeInvoiceId_FK == 4)
                        {
                            _IPolicyService.CreatePolicy(104, newInvoiceId, CurrentCompanyId);
                        }
                        else if (Invoice.Cat_TypeInvoiceId_FK == 5)
                        {
                            _IPolicyService.CreatePolicy(105, newInvoiceId, CurrentCompanyId);
                        }

                        if (StampInvoice)
                        {
                            SendMailInvoice(newInvoiceId);
                        }
                        else
                        {
                            SenNonStampedMail(newInvoiceId);
                        }
                        _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, newInvoiceId, CurrentUserId, CurrentCompanyId);

                        return RedirectToAction("DetailCancel", new { Id = newInvoiceId });
                    }
                    #endregion

                }
                else
                {
                    ModelState.AddModelError("", Resource.ThereOneOrMoreErrorsMarckPleaseCheck);
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            _return:
            ViewBag.Action = "ReplacementXML";
            ViewBag.ActionMenuUrl = "/Finance/ManualInv/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.Replacement + " " + Resource.ServiceInvoice;
            GetViewbags();

            return View("Create", vm);

        }
         
        public ActionResult DetailCancel(int Id)
        {
            InvoiceVM vm = new InvoiceVM();
            try
            {


                var data = _InvoiceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId, i => i.InvoiceInvoicesRelatedAP.Select(s => s.Invoice_OR), i => i.InvoiceInvoicesRelatedOR.Select(s => s.Invoice_AP));
                if (data == null)
                    return RedirectToAction("Index");

                decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);

                vm = new InvoiceVM(data, USD, MNX, data.Company.CompanyStartFolio.PrefixPickingList);

            }
            catch
            {
                return RedirectToAction("Index");
            } 
            ViewBag.Action = "Detail"; 
            ViewBag.ActionMenuUrl = "/Finance/ManualInv/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.ServiceInvoice; 
            GetViewbags();
            return View("Create", vm);
        }
        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetDefaulValuesForCustomer(int CustomerId)
        {
            try
            {
                var data = _CustomerRepository.FindBy(a => a.Id == CustomerId).FirstOrDefault();
                if (data == null)
                    return Json(0);

                List<ViewModels.Catalog.CustomerShipToVM> ShipTo = new List<ViewModels.Catalog.CustomerShipToVM>();

                foreach (var item in data.CustomerShipTo)
                {
                    var _Shipto = new ViewModels.Catalog.CustomerShipToVM(item);
                    if (!string.IsNullOrEmpty(_Shipto.TypeOperationCode))
                        _Shipto.Name = string.Format("{0} ({1})", _Shipto.Name, _Shipto.TypeOperationCode);

                    ShipTo.Add(_Shipto);
                }

                return Json(
                            new
                            {
                                Currency = data.Cat_CurrencyId_FK,
                                CreditDays = data.Cat_PaymentTermsId_FK,
                                Incoterm = data.Cat_IncotermId_FK,
                                WayToPay = data.Cat_SAT_WayToPayId_FK,
                                PayMethod = data.Cat_SAT_PaymentMethodId_FK,
                                UseCFDI = data.Cat_SAT_UseCFDIId_FK,
                                ShipTo,
                                data.Foreign,
                                SalesCustomer = GetSalesForCustomer(CustomerId),
                                 data.SuspendedBilling,
                                 
                            }
                            );
            }
            catch
            {
                return Json(0);
            }
        }
        
        [HttpPost]
        public ActionResult GetValueTax(int Id)
        {
            try
            {
                var data = _ValuesTaxesRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return Json(0);

                return Json(data.Value);
                
            }
            catch
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetPriceArticle(int ArticleId, int CustomerId, int CurrencyId)
        {
            try
            {
                var ArticlePrice =_ArticlePriceRepository.FindBy(
                                                    a => a.Cat_ArticleId_FK == ArticleId &&
                                                    a.ArticleCustomer.Any(b => b.Cat_CustomerId_FK == CustomerId)&&
                                                    a.Article.Cat_CompanyId_FK==CurrentCompanyId
                                                    ).FirstOrDefault();
                
                bool FreePrice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.FreePrice;
 

                decimal Price = -1;

                if (ArticlePrice != null)
                {
                    decimal ExchangeRateLast = ArticlePrice.Currency.ExchangeRate;
                    decimal PriceDefault = ArticlePrice.Price.Value;
                    decimal Currency = _CurrencyRepository.FindBy(a => a.Id == CurrencyId && a.Active).FirstOrDefault().ExchangeRate;
                    Price = (PriceDefault * ExchangeRateLast) / Currency;
                }


                return Json(new { FreePrice, Price });
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetCporteRegimenAduanero(bool Importacion, bool Exportacion)
        {
            bool? _Importacion = null, _Exportacion=null;

            if (Importacion)
                _Importacion = true;

            if (Exportacion)
                _Exportacion = true;

            return Json(_ComboBoxExtensions.GetCporteRegimenAduanero(true, _Importacion, _Exportacion));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetInvoicesToLink(int CustomerId, int TypeRelationSAT)
        {
            List<int> StatusAEvitar = new List<int> { 8, 9, 10, 15 };

            DateTime DateStar = DateTime.Now.AddMonths(-12);

            List<InvoicesRelatedVM> Invoices = new List<InvoicesRelatedVM>();
            string TypeRelationCodeSAT = _SAT_TypeRelationRepository.FindBy(a => a.Id == TypeRelationSAT)
                                                                    .Select(a => a.Code)
                                                                    .FirstOrDefault();
            if (string.IsNullOrEmpty(TypeRelationCodeSAT))
                return Json(0);

            switch (TypeRelationCodeSAT)
            {
                case "04"://Sustitución de los CFDI previos
                    Invoices = _InvoiceRepository.FindBy(a =>
                                                       a.Created_Date >= DateStar &&
                                                       a.Cat_CustomerId_FK == CustomerId &&
                                                       a.InvoiceStatusId_FK == 9 &&
                                                       a.Cat_TypeInvoiceId_FK == 5//Servicio
                                                       )
                                             .AsNoTracking()
                                             .ToList().Select(a => new InvoicesRelatedVM(a))
                                             .ToList();
                    break;
                case "07"://CFDI por aplicación de anticipo
                    Invoices = _InvoiceRepository.FindBy(a =>
                                                       a.Created_Date >= DateStar &&
                                                       a.Cat_CustomerId_FK == CustomerId &&
                                                       !StatusAEvitar.Contains(a.InvoiceStatusId_FK) &&
                                                       (a.Cat_TypeInvoiceId_FK == 4) &&
                                                       (a.InvoiceInvoicesRelatedOR.Any() == false || a.InvoiceInvoicesRelatedOR.All(b => b.Invoice_AP.InvoiceStatusId_FK == 9))
                                                       )

                                             .AsNoTracking()
                                             .ToList().Select(a => new InvoicesRelatedVM(a))
                                             .ToList();
                    break;
            }




            InvoiceVM vm = new InvoiceVM
            {
                Lst_InvoicesRelated = Invoices
            };

            return PartialView("_pvModalInvoicesToLinkTBody", vm);

        }

        #region CancelCNF
        [HttpPost]
        public ActionResult GetDataInvoice(int Id)
        {
            try
            {
                var data = _InvoiceRepository.GetSingle(a =>
                                                            a.Id == Id &&
                                                            a.InvoiceStatusId_FK != 8 &&
                                                            a.InvoiceStatusId_FK != 9 &&
                                                            a.InvoiceStatusId_FK != 10 &&
                                                            a.Cat_SAT_TypeDocumentId_FK == 1 &&
                                                            a.Cat_SAT_TypeRelationId_FK == 6 &&
                                                            (a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5) && 
                                                                                    !a.InvoiceRelationAP.Any(b =>
                                                                                        b.Invoice_NC.InvoiceStatusId_FK != 9 &&
                                                                                        b.Invoice_NC.InvoiceStatusId_FK != 10
                                                                                    ) &&
                                                                                    !a.TransactionInvoice.Any()
                                                        );

                int Days = int.Parse(_ParameterRepository.GetParameter("Invoice", "MaximumDaysOfCancellation"));
                 

                if (data == null)
                    return Json(0);

              

                var mes1 = data.Created_Date.AddMonths(1);
                mes1 = mes1.AddDays(-data.Created_Date.Day);
                mes1 = mes1.AddDays(Days);

                bool CancelInvoice = false;

                if (data.Created_Date.Year == DateTime.Now.Year)
                {
                    if (data.Created_Date.Month == DateTime.Now.Month)
                        CancelInvoice = true;
                    else if (DateTime.Parse(DateTime.Now.ToShortDateString()) <= DateTime.Parse(mes1.ToShortDateString()))
                        CancelInvoice = true;
                }


                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);

                //return Json(string.Format("{0}{1}", PrefixInvoice, data.Folio));
                return Json(new
                               {
                                    Folio = string.Format("{0}{1}", PrefixInvoice, data.Folio)
                                   ,CancelInvoice
                               }
                           );

            }
            catch
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult CancelCFDI(int InvoiceId, string Comments)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Comments))
                    return Json(new ResponseStamped(string.Format("{0} {1}", Resource.Observations, Resource.Required2), true));


                var data =
                    _InvoiceRepository.FindBy(a =>
                                                a.Id == InvoiceId &&
                                                a.InvoiceStatusId_FK != 8 &&
                                                a.InvoiceStatusId_FK != 9 &&
                                                a.InvoiceStatusId_FK != 10 &&
                                                a.Cat_SAT_TypeDocumentId_FK == 1 &&
                                                a.Cat_SAT_TypeRelationId_FK == 6 &&
                                                (
                                                    a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5
                                                ) &&
                                                !a.InvoiceRelationOR.Any(
                                                                                b => b.Invoice_OR.InvoiceStatusId_FK != 9 &&
                                                                                b.Invoice_OR.InvoiceStatusId_FK != 10
                                                                            )
                                                                            &&
                                                    !a.InvoiceRelationAP.Any(b =>
                                                                                b.InvoiceId_AP != InvoiceId &&
                                                                                b.Invoice_AP.InvoiceStatusId_FK != 9 &&
                                                                                b.Invoice_AP.InvoiceStatusId_FK != 10
                                                                            )
                                                                            &&
                                                    !a.TransactionInvoice.Any()).FirstOrDefault();


                if (data == null)
                    return Json(new ResponseStamped(Resource.NoDataFound, true));




                int Days = int.Parse(_ParameterRepository.GetParameter("Invoice", "MaximumDaysOfCancellation"));


                var mes1 = data.Created_Date.AddMonths(1);
                mes1 = mes1.AddDays(-data.Created_Date.Day);
                mes1 = mes1.AddDays(Days);

                bool CancelInvoice = false;

                if (data.Created_Date.Year == DateTime.Now.Year)
                {
                    if (data.Created_Date.Month == DateTime.Now.Month)
                        CancelInvoice = true;
                    else if (DateTime.Parse(DateTime.Now.ToShortDateString()) <= DateTime.Parse(mes1.ToShortDateString()))
                        CancelInvoice = true;
                }


                _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, InvoiceId, CurrentUserId, CurrentCompanyId);
                if (CancelInvoice)
                {

                    var Response = InvoiceCancel(InvoiceId, Comments);
                    return Json(Response);
                }
                else
                {
                    ///Nota de credito Total
                    var response = InvoiceNCTotal(InvoiceId, Comments);

                    return Json(response);
                }

                




            }
            catch (Exception e)
            {

                return Json(0);
            }
        }



        [HttpPost]
        public ActionResult SendCancel(int IdInvoiceR)
        {
            try
            { 

                var data =
                    _InvoiceRepository.FindBy(a =>
                                                a.Id == IdInvoiceR &&
                                                a.InvoiceStatusId_FK != 8 &&
                                                a.InvoiceStatusId_FK != 9 &&
                                                a.InvoiceStatusId_FK != 10 &&
                                                a.Cat_SAT_TypeDocumentId_FK == 1 &&
                                                a.Cat_SAT_TypeRelationId_FK == 6 &&
                                                (
                                                    a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5
                                                ) &&
                                                !a.InvoiceRelationOR.Any(
                                                                                b => b.Invoice_OR.InvoiceStatusId_FK != 9 &&
                                                                                b.Invoice_OR.InvoiceStatusId_FK != 10
                                                                            )
                                                                            &&
                                                    !a.InvoiceRelationAP.Any(b =>
                                                                                b.InvoiceId_AP != IdInvoiceR &&
                                                                                b.Invoice_AP.InvoiceStatusId_FK != 9 &&
                                                                                b.Invoice_AP.InvoiceStatusId_FK != 10
                                                                            )
                                                                            &&
                                                    !a.TransactionInvoice.Any()).FirstOrDefault();


                if (data == null)
                    return Json(new ResponseStamped(Resource.NoDataFound, true));

                int Days = int.Parse(_ParameterRepository.GetParameter("Invoice", "MaximumDaysOfCancellation"));

                var mes1 = data.Created_Date.AddMonths(1);
                mes1 = mes1.AddDays(-data.Created_Date.Day);
                mes1 = mes1.AddDays(Days);

                bool CancelInvoice = false;

                if (data.Created_Date.Year == DateTime.Now.Year)
                {
                    if (data.Created_Date.Month == DateTime.Now.Month)
                        CancelInvoice = true;
                    else 
                    if (DateTime.Parse(DateTime.Now.ToShortDateString()) <= DateTime.Parse(mes1.ToShortDateString()))
                        CancelInvoice = true;
                }

                _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, IdInvoiceR, CurrentUserId, CurrentCompanyId);
                if (CancelInvoice)
                { 
                    var Response = InvoiceCancel(IdInvoiceR, "");
                    return Json(Response);
                }
                return Json(0);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }



        [HttpPost]
        public ActionResult SendCancelRe(int IdInvoiceR)
        {
            try
            {

                var data =
                    _InvoiceRepository.FindBy(a =>
                                                a.Id == IdInvoiceR &&
                                                a.InvoiceStatusId_FK != 8 &&
                                                a.InvoiceStatusId_FK != 9 &&
                                                a.InvoiceStatusId_FK != 10 &&
                                                a.Cat_SAT_TypeDocumentId_FK == 1 &&
                                                a.Cat_SAT_TypeRelationId_FK == 6 &&
                                                (
                                                    a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5
                                                ) &&
                                                !a.InvoiceRelationOR.Any(
                                                                                b => b.Invoice_OR.InvoiceStatusId_FK != 9 &&
                                                                                b.Invoice_OR.InvoiceStatusId_FK != 10
                                                                            )
                                                                            &&
                                                    !a.InvoiceRelationAP.Any(b =>
                                                                                b.InvoiceId_AP != IdInvoiceR &&
                                                                                b.Invoice_AP.InvoiceStatusId_FK != 9 &&
                                                                                b.Invoice_AP.InvoiceStatusId_FK != 10
                                                                            )
                                                                            &&
                                                    !a.TransactionInvoice.Any()).FirstOrDefault();


                if (data == null)
                    return Json(new ResponseStamped(Resource.NoDataFound, true));

                int Days = int.Parse(_ParameterRepository.GetParameter("Invoice", "MaximumDaysOfCancellation"));

                var mes1 = data.Created_Date.AddMonths(-2);

                bool CancelInvoice = false;

                if (data.Created_Date.Year == DateTime.Now.Year)
                {
                    CancelInvoice = true;
                }
                else if (DateTime.Parse(DateTime.Now.ToShortDateString()) >= DateTime.Parse(mes1.ToShortDateString()))
                {
                    CancelInvoice = true;
                }

                _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, IdInvoiceR, CurrentUserId, CurrentCompanyId);
                if (CancelInvoice)
                {
                    var Response = InvoiceCancel(IdInvoiceR, "");
                    return Json(Response);
                }
                return Json(0);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }

        public ActionResult Get_ShipTo_TypeOperationId(int shipToId)
        {
            try
            {
                var _ShipTo = _CustomerShipToRepository.GetSingle(a => a.Id == shipToId);
                if (_ShipTo == null)
                    return Json(0);



                return Json(new
                {
                    success = true,
                    TypeOperationId = _ShipTo.TypeOperationId
                }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(0);
            }
        }
        #endregion
        #endregion

        #region Private
        private ResponseStamped SendInvoicePack(int IdInvoice)
        {
            try
            {

                int Company = 0;
                string FolioInvoice = "";
                RingingData data = new RingingData();
                decimal  retention = 0;
                var dataInvoiceLocal = _InvoiceRepository.GetSingle(
                   a => a.Id == IdInvoice
                   , a => a.SAT_WayToPay
                   , a => a.SAT_PaymentMethod
                   , a => a.Company
                   , a => a.Company.SAT_TaxRegime
                   , a => a.CFDI_InvoiceItem
                   , a => a.SAT_UseCFDI
                   , a => a.CFDI_InvoiceItem.Select(s => s.Article)
                   , a => a.InvoiceRelationAP.Select(s => s.Invoice_OR)
                   , a => a.Customer.CustomerBillTo
                   ,a=>a.LegendInvoice
                   ,a=>a.CFDI_InvoiceTransferInformation
                   ,a => a.CFDI_InvoiceTransferInformation.Country
                   , a => a.CFDI_InvoiceTransferInformation.AutoTransporte
                   , a => a.CFDI_InvoiceTransferInformation.TiposFigura
                   , a => a.CFDI_InvoiceTransferInformation.Seguros
                   , a => a.CFDI_InvoiceTransferInformation.Remolques
                   , a => a.CFDI_InvoiceTransferInformation.UnitOfMeasure
                   , a => a.CFDI_InvoiceTransferInformation.IdentificacionVehicular
                   ,a => a.CFDI_InvoiceTransferInformation.SAT_CPorte_CveTransporte
                   , a => a.CFDI_InvoiceTransferInformation.SAT_CPorte_RegimenAduanero
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations.Select(b => b.City)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations.Select(b => b.City.State)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations.Select(b => b.City.State.Country)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.SAT_CPorte_TipoMateria)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b=>b.UnitOfMeasure)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.Currency)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.SAT_CPorte_TipoEmbalaje)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.SAT_CPorte_MaterialPeligroso)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.CFDI_InvoiceTransferInformation_GoodsQuantityTransported.Select(c=>c.SAT_CPorte_CveTransporte))
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.CFDI_InvoiceTransferInformation_GoodsPedimentos)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.CFDI_InvoiceTransferInformation_GoodsPedimentos.Select(c=>c.SAT_CPorte_DocAduaneros))
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.CFDI_InvoiceTransferInformation_GoodsIdentificationGuides)
                   , a => a.InvoiceInvoicesRelatedAP.Select(b => b.Invoice_OR)
                   , a => a.InvoiceInvoicesRelatedAP.Select(b => b.SAT_TypeRelation)



                   );

                if (dataInvoiceLocal == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataInvoiceLocal.Cat_CompanyId_FK;
                FolioInvoice = dataInvoiceLocal.Folio.ToString();



                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataInvoiceLocal.Company.RFC,
                    RegimenFiscal = "601", 
                    RazonSocial = dataInvoiceLocal.Company.LegalName
                };


                if (dataInvoiceLocal.Company.SAT_TaxRegimeId_FK != null)
                    data.DataEmisor.RegimenFiscal = dataInvoiceLocal.Company.SAT_TaxRegime.Code;
                
                //receptor
                data.DataReceptor = new DataReceptor
                {
                  
                    RegimenFiscalReceptor = dataInvoiceLocal.Customer.SAT_TaxRegime?.Code,
                    DomicioFIscal = dataInvoiceLocal.Customer.PostalCode


                };


                /*=======================================================================================================================================================
           * Nodo UUIDs Relacionados
          ========================================================================================================================================================*/
                if (dataInvoiceLocal.InvoiceInvoicesRelatedAP.Any())
                {
                    data.CFDIRelacionados = new CFDIRelacionados();


                    var CfdisRelacionados = dataInvoiceLocal.InvoiceInvoicesRelatedAP.Select(a => new ComprobanteCfdiRelacionadosCfdiRelacionado() { UUID = a.Invoice_OR.UUID }).ToList();




                    data.CFDIRelacionados.ListCFDIRelacionado = CfdisRelacionados;
                    data.CFDIRelacionados.TipoRelacion = dataInvoiceLocal.InvoiceInvoicesRelatedAP.First()?.SAT_TypeRelation.Code;

                }



                bool Foreign = dataInvoiceLocal.Customer.Foreign;
                //XEXX010101000
                if (Foreign)
                    data.DataReceptor.RFC = "XEXX010101000";
                else
                    data.DataReceptor.RFC = dataInvoiceLocal.Customer.RFC;

           


                if (dataInvoiceLocal.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);


                data.DataReceptor.RazonSocial = dataInvoiceLocal.Customer.CustomerBillTo.LegalName;
                data.DataReceptor.UsoCFDI = dataInvoiceLocal.SAT_UseCFDI.Code;
                data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Customer.CustomerBillTo.PostalCode;


                if (data.DataReceptor.RFC == "XAXX010101000" || data.DataReceptor.RFC == "XEXX010101000")
                    data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Company.PostalCode;

                //concepto

                if (dataInvoiceLocal.CFDI_InvoiceItem != null)
                {
                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataInvoiceLocal.CFDI_InvoiceItem)
                    {

                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {
                            Importe = decimal.Round(item.Amount, 6),   
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = item.Quantity,
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            Descripcion =item.Observations, //item.Article.SAT_ProdServ_KeyDescription,
                            ValorUnitario = decimal.Round(item.UnitPrice, 6),
                            //Unidad= item.Article.UnitOfMeasure
                            //Descuento = 0.0m
                        };

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _invoiceItemsRepository.Edit(item);

                        //if (!dataInvoiceLocal.Customer.Foreign && dataInvoiceLocal.CustomerShipTo.TypeOperationId != 1)
                        //{
                            List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                            List<ComprobanteConceptoImpuestosRetencion> lstImpuestosRetenidos = new List<ComprobanteConceptoImpuestosRetencion>();

                        decimal TasaIva = dataInvoiceLocal.IVA/100; //0.160000m;
                        //if (dataInvoiceLocal.Customer.Foreign || dataInvoiceLocal.CustomerShipTo.TypeOperationId == 1 || dataInvoiceLocal.ZeroRate==true)
                        if (dataInvoiceLocal.Customer.Foreign  || dataInvoiceLocal.ZeroRate == true)
                            TasaIva = 0.000000m;

                        ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                        {
                            Base = decimal.Round(item.Amount, 2),
                            TasaOCuota = TasaIva,//0.160000m,
                            TipoFactor = "Tasa",
                            Impuesto = "002",
                            Importe = decimal.Round((item.Amount * TasaIva), 2)
                            //Importe = Tofixed._Tofixed((item.Amount * .16m), 2)
                        };
                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                        

                            if (item.Invoice.Retention)
                            {
                                ComprobanteConceptoImpuestosRetencion impuestosRetencion = new ComprobanteConceptoImpuestosRetencion
                                {
                                    Base =decimal.Round(item.Amount, 2),
                                    TasaOCuota = item.Invoice.RetentionRate.Value / 100,
                                    TipoFactor = "Tasa",
                                    Impuesto = "002",
                                    Importe = decimal.Round(item.RetentionAmount.Value, 2)
                                };
                                lstImpuestosRetenidos.Add(impuestosRetencion);

                                oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                                {
                                    Traslados = lstImpuestosTrasladados.ToArray(),
                                    Retenciones = lstImpuestosRetenidos.ToArray()
                                };
                            }
                            else
                            {
                                oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                                {
                                    Traslados = lstImpuestosTrasladados.ToArray(),
                                };
                            }

                           
                        //
                        
                        if(item.ImportRequest!="" && item.ImportRequest != null)
                        {
                            List<ComprobanteConceptoInformacionAduanera> Pedimentos = new List<ComprobanteConceptoInformacionAduanera>();

                            ComprobanteConceptoInformacionAduanera pedimento = new ComprobanteConceptoInformacionAduanera
                            {
                                NumeroPedimento = item.ImportRequest
                            };

                            Pedimentos.Add(pedimento);

                            oConcepto.InformacionAduanera = Pedimentos.ToArray();
                        }

                        lstConceptos.Add(oConcepto);
                    }

                    data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                }


                ///Comprobante
                ///
                data.DataComprobante = new DataComprobante
                {
                    TipoDeComprobante = "I",
                    MetodoPago = dataInvoiceLocal.SAT_PaymentMethod.Code
                };

                if (dataInvoiceLocal.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataInvoiceLocal.Currency.ExchangeRate));


                data.DataComprobante.CodigoPostal = dataInvoiceLocal.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataInvoiceLocal.Company.Prefix, "SO", dataInvoiceLocal.Folio);
                data.DataComprobante.FormaPago = dataInvoiceLocal.SAT_WayToPay.Code;
                var _subtotal = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe);
                data.DataComprobante.SubTotal = Math.Round(_subtotal, 2, MidpointRounding.AwayFromZero); ;
                //data.DataComprobante.Descuento = 0.0m;
                data.DataComprobante.Moneda = dataInvoiceLocal.Currency.Code;
                data.DataComprobante.PurchaseOrder = dataInvoiceLocal.PurchaseOrder;

                data.DataComprobante.Total = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2, MidpointRounding.AwayFromZero);//dataInvoiceLocal.Total;
                data.DataComprobante.CondicionesDePago = dataInvoiceLocal.PaymentTerms?.Name;

                //if (!dataInvoiceLocal.Customer.Foreign && dataInvoiceLocal.CustomerShipTo.TypeOperationId != 1 && dataInvoiceLocal.ZeroRate==false)
                if (!dataInvoiceLocal.Customer.Foreign  && dataInvoiceLocal.ZeroRate == false)
                {
                    decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 

                    decimal impuesto = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe)), 2, MidpointRounding.AwayFromZero);

                    data.DataComprobante.Total =  Math.Round((impuesto + sub), 2, MidpointRounding.AwayFromZero);////el IVA se busacara por cliente

                    if (dataInvoiceLocal.Retention)
                    {
                        retention = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Retenciones.Sum(b => b.Importe)), 2, MidpointRounding.AwayFromZero);
                        data.DataComprobante.Total -= retention;
                    }
                }
                else
                {
                    data.DataComprobante.Total = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2,MidpointRounding.AwayFromZero);//dataInvoiceLocal.Total; 
                }

                dataInvoiceLocal.Total = data.DataComprobante.Total;
                dataInvoiceLocal.ToPay = data.DataComprobante.Total;
                dataInvoiceLocal.SubTotal = data.DataComprobante.SubTotal;
                dataInvoiceLocal.RetentionAmount = retention;

                if (dataInvoiceLocal.InvoiceInvoicesRelatedAP.Count != 0)
                {
                    
                        var ID = dataInvoiceLocal.InvoiceInvoicesRelatedAP.FirstOrDefault().InvoiceId_OR_FK;
                        var Origin = _InvoiceRepository.GetSingle(s => s.Id == ID);
                        var cfdiRelacionado = new ComprobanteCfdiRelacionadosCfdiRelacionado() { UUID = Origin.UUID } ;

                        //var cfdiRelacionado = dataInvoiceLocal.InvoiceReplacesAP.Select(a => new ComprobanteCfdiRelacionadosCfdiRelacionado() { UUID = a.Invoice_OR.UUID });


                        ///Facturas relacionadas
                        ///
                        data.CFDIRelacionados = new CFDIRelacionados();
                        List<ComprobanteCfdiRelacionadosCfdiRelacionado> list = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>
                        {
                            cfdiRelacionado
                        };


                        data.CFDIRelacionados.ListCFDIRelacionado = list;
                        data.CFDIRelacionados.TipoRelacion = "04";
                    
                }


                #region Carta Porte
                if (dataInvoiceLocal.CFDI_InvoiceTransferInformation != null)
                {




                    //data.CartaPorte = new CartaPorte
                    //data.CartaPorte30 = new CartaPorte31.CartaPorte
                    data.CartaPorte31 = new CartaPorte31.CartaPorte
                    {
                        TranspInternac = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport ? "Sí" : "No",

                        EntradaSalidaMerc = (dataInvoiceLocal.CFDI_InvoiceTransferInformation.EntradaSalidaMerc ? CartaPorteEntradaSalidaMerc.Entrada : CartaPorteEntradaSalidaMerc.Salida).ToString(),
                        EntradaSalidaMercSpecified = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport,
                        PaisOrigenDestino = dataInvoiceLocal.CFDI_InvoiceTransferInformation.Country?.Code,
                        PaisOrigenDestinoSpecified = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport,

                        TotalDistRec = dataInvoiceLocal.CFDI_InvoiceTransferInformation.DistanciaRecorrida.Value,
                        TotalDistRecSpecified = true,

                        ViaEntradaSalida = dataInvoiceLocal.CFDI_InvoiceTransferInformation.SAT_CPorte_CveTransporte?.Code,
                        ViaEntradaSalidaSpecified = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport,
                        //RegistroISTMO="No",
                        //RegistroISTMOSpecified=true,
                      //  RegimenAduanero = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport ? dataInvoiceLocal.CFDI_InvoiceTransferInformation.SAT_CPorte_RegimenAduanero.Code : "",//se tiene que sacar del catalogo
                        //RegimenAduaneroSpecified = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport
                      
                        IdCCP = dataInvoiceLocal.CFDI_InvoiceTransferInformation.IdCCP// Utilities.GetIdCCP()

                    };

                    if (dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport)
                    {
                        //data.CartaPorte31.RegimenesAduaneros=new

                        List<CartaPorte31.CartaPorteRegimenAduaneroCCP> regimenes = new List<CartaPorte31.CartaPorteRegimenAduaneroCCP>
                        {
                            new CartaPorte31.CartaPorteRegimenAduaneroCCP()
                            {
                                RegimenAduanero = dataInvoiceLocal.CFDI_InvoiceTransferInformation.SAT_CPorte_RegimenAduanero.Code
                            }
                        };
                        data.CartaPorte31.RegimenesAduaneros = regimenes.ToArray();
                    }
                    

                    #region Ubicacion

                    List<CartaPorte31. CartaPorteUbicacion> Lst_OrigenDestino = new List<CartaPorte31.CartaPorteUbicacion>();
                    foreach (var item in dataInvoiceLocal.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations)
                    {
                        
                        Lst_OrigenDestino.Add(new CartaPorte31.CartaPorteUbicacion()
                        {
                            TipoUbicacion = (item.TipoUbicacion == Model.System.enums.CartaPorteTipoUbicacion.Origen ? "Origen" : "Destino"),
                            IDUbicacion = item.ID_Ubicacion,
                            RFCRemitenteDestinatario = item.RFC_RemitenteDestinatario,
                            NombreRemitenteDestinatario = item.NombreRemitenteDestinatario,
                            NumRegIdTrib = item.NumRegIdTrib,
                            ResidenciaFiscal = item.Country?.Code,
                            ResidenciaFiscalSpecified = item.Country != null,
                            FechaHoraSalidaLlegada = item.FechaHora_SalidaLlegada.ToString("yyyy-MM-ddTHH:mm:ss"),
                            DistanciaRecorrida = item.DistanciaRecorrida,
                            DistanciaRecorridaSpecified = item.DistanciaRecorrida > 0,
                            Domicilio = new CartaPorte31.CartaPorteUbicacionDomicilio()
                            {
                                Calle = string.IsNullOrEmpty(item.Street) ? null : item.Street,
                                NumeroExterior = item.OutdoorNumber,
                                NumeroInterior = item.InteriorNumber,
                                Colonia = string.IsNullOrEmpty(item.Colony)?null: item.Colony,
                                Referencia = item.Reference,
                                Municipio = item.City.SAT_Code,
                                Estado = item.City.State.CustomCode,
                                Pais = item.City.State.Country.Code,
                                CodigoPostal = item.PostalCode,
                            },
                            

                        });
                    }

                    data.CartaPorte31.Ubicaciones = Lst_OrigenDestino.ToArray();

                    #endregion

                    #region Mercancias
                    List<CartaPorte31.CartaPorteMercanciasMercancia> Lst_mercancias = new List<CartaPorte31.CartaPorteMercanciasMercancia>();

                    foreach (var item in dataInvoiceLocal.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods)
                    {
                        CartaPorte31. CartaPorteMercanciasMercancia cartaPorteMercancias = new CartaPorte31.CartaPorteMercanciasMercancia()
                        {
                            BienesTransp = item.BienesTransp,
                            Descripcion = item.Descripcion,
                            Cantidad = item.Cantidad,
                            ClaveUnidad = item.UnitOfMeasure.CodeSat,
                            Dimensiones = item.Dimensiones,
                            PesoEnKg = item.Peso_Kg,
                            MaterialPeligroso = (item.MaterialPeligroso ? "Sí" : "No"),
                            MaterialPeligrosoSpecified = item.MaterialPeligroso,
                            CveMaterialPeligroso = item.MaterialPeligroso? item.SAT_CPorte_MaterialPeligroso?.Code:string.Empty,
                            CveMaterialPeligrosoSpecified = item.MaterialPeligroso,
                            Embalaje = item.MaterialPeligroso? item.SAT_CPorte_TipoEmbalaje?.Code:string.Empty,
                            DescripEmbalaje = item.MaterialPeligroso? item.DescripEmbalaje:null,
                            Moneda = item.Currency?.Code,
                            MonedaSpecified = item.Currency != null,
                            ValorMercancia = item.ValorMercancia ?? 0,
                            ValorMercanciaSpecified = item.ValorMercancia != null,
                            FraccionArancelaria = item.FraccionArancelaria,
                            FraccionArancelariaSpecified = !string.IsNullOrEmpty(item.FraccionArancelaria),
                            UUIDComercioExt = item.UUIDComercioExt,
                            TipoMateria=item.SAT_CPorte_TipoMateria.Code// "03"///Deberia sacarse del catalogo 
                            ,TipoMateriaSpecified= dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport,
                            
                        };

                        if (item.CFDI_InvoiceTransferInformation_GoodsPedimentos.Any())
                        {
                           var Aduanas = new List<CartaPorte31.CartaPorteMercanciasMercanciaDocumentacionAduanera>();
                            item.CFDI_InvoiceTransferInformation_GoodsPedimentos.ToList().ForEach(p => Aduanas.Add(new CartaPorte31.CartaPorteMercanciasMercanciaDocumentacionAduanera()
                            {
                                TipoDocumento="01"//=p.SAT_CPorte_DocAduaneros.Code //"01"//Pedimento, deberia tomarse del catalogo
                                , NumPedimento=p.Pedimento,
                                RFCImpo= data.DataReceptor.RFC,
                                
                                
                            }));
                            cartaPorteMercancias.DocumentacionAduanera = Aduanas.ToArray();

                            //List<CartaPorteMercanciasMercanciaPedimentos> pedimentos = new List<CartaPorteMercanciasMercanciaPedimentos>();

                            //item.CFDI_InvoiceTransferInformation_GoodsPedimentos.ToList().ForEach(p => pedimentos.Add(new CartaPorteMercanciasMercanciaPedimentos()
                            //{
                            //    Pedimento = p.Pedimento
                            //}));
                            //cartaPorteMercancias.Pedimentos = pedimentos.ToArray();
                        }
                        

                        var _CartaPorteMercanciasMercanciaCantidadTransporta = new List<CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta>();
                        foreach (var itemQuantity in item.CFDI_InvoiceTransferInformation_GoodsQuantityTransported)
                        {
                            _CartaPorteMercanciasMercanciaCantidadTransporta.Add(new CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta()
                            {
                                Cantidad = itemQuantity.Quantity,
                                IDDestino = itemQuantity.IDDestino,
                                IDOrigen = itemQuantity.IDOrigen,
                                CvesTransporte = itemQuantity.SAT_CPorte_CveTransporte?.Code,
                                CvesTransporteSpecified = itemQuantity.SAT_CPorte_CveTransporte != null
                               
                            });
                        }



                        cartaPorteMercancias.CantidadTransporta = _CartaPorteMercanciasMercanciaCantidadTransporta.ToArray();

                        Lst_mercancias.Add(cartaPorteMercancias);
                    }

                    data.CartaPorte31.Mercancias = new CartaPorte31.CartaPorteMercancias
                    {
                        PesoBrutoTotal = dataInvoiceLocal.CFDI_InvoiceTransferInformation.PesoBrutoTotal.Value,
                        UnidadPeso = dataInvoiceLocal.CFDI_InvoiceTransferInformation.UnitOfMeasure.CodeSat,
                        NumTotalMercancias = Lst_mercancias.Count(),
                        Mercancia = Lst_mercancias.ToArray()
                       
                    };


                    #endregion

                    var CartaPorteData = dataInvoiceLocal.CFDI_InvoiceTransferInformation;

                    #region AutoTransporte



                    string NumPermisoSCT = CartaPorteData.AutoTransporte.NumPermiso;

                    if (string.IsNullOrEmpty(CartaPorteData.AutoTransporte.NumPermiso))
                        NumPermisoSCT = "Permiso no contemplado en el catálogo";

                    CartaPorte31. CartaPorteMercanciasAutotransporte AutoTransporte = new CartaPorte31.CartaPorteMercanciasAutotransporte
                    {
                        PermSCT = CartaPorteData.AutoTransporte.SAT_CPorte_TipoPermiso.Code,
                        NumPermisoSCT = NumPermisoSCT,

                        
                    };

                    ///-------------------------------------------------------------
                    ///##############Datos del vehiculo############################
                    ///-------------------------------------------------------------

                    if (CartaPorteData.IdentificacionVehicular != null)
                    {
                        CartaPorte31.CartaPorteMercanciasAutotransporteIdentificacionVehicular identificacionvehicular = new CartaPorte31.CartaPorteMercanciasAutotransporteIdentificacionVehicular
                        {
                            ConfigVehicular = CartaPorteData.IdentificacionVehicular.SAT_CPorte_ConfiguracionVehicular.Code,
                            PlacaVM = CartaPorteData.IdentificacionVehicular.Placa,
                            AnioModeloVM = CartaPorteData.IdentificacionVehicular.AnioModelo,
                            PesoBrutoVehicular = string.Format("{0:0.00}", (CartaPorteData.IdentificacionVehicular.Max_Load??0))

                        };

                        AutoTransporte.IdentificacionVehicular = identificacionvehicular;
                    }

                    ///-------------------------------------------------------------
                    ///##############Datos del seguro############################
                    ///-------------------------------------------------------------

                    if (CartaPorteData.Seguros != null)
                    {

                        CartaPorte31.CartaPorteMercanciasAutotransporteSeguros seguro = new CartaPorte31.CartaPorteMercanciasAutotransporteSeguros
                        {
                            AseguraCarga = CartaPorteData.Seguros.AseguraCarga,// "SW Seguros",
                            AseguraRespCivil = CartaPorteData.Seguros.AseguraRespCivil,// "SW Seguros",
                            PolizaRespCivil = CartaPorteData.Seguros.PolizaRespCivil,// "123456789",

                            PolizaCarga = CartaPorteData.Seguros.PolizaCarga,
                            PrimaSeguroSpecified = (CartaPorteData.Seguros.PrimaSeguro != null && CartaPorteData.Seguros.PrimaSeguro > 0),



                        };

                        if (Lst_mercancias.Any(a => a.MaterialPeligroso == "Sí"))
                        {
                            seguro.AseguraMedAmbiente = CartaPorteData.Seguros.AseguraMedAmbiente;
                            seguro.PolizaMedAmbiente = CartaPorteData.Seguros.PolizaMedAmbiente;
                        }
                        seguro.PrimaSeguro = (seguro.PrimaSeguroSpecified ? CartaPorteData.Seguros.PrimaSeguro.Value : 0);

                        AutoTransporte.Seguros = seguro;
                    }

                    if (CartaPorteData.Remolques != null)
                    {
                        var remolques = new List<CartaPorte31.CartaPorteMercanciasAutotransporteRemolque>();
                        var remolque = new CartaPorte31.CartaPorteMercanciasAutotransporteRemolque()
                        {
                            Placa = CartaPorteData.Remolques.Placa,
                            SubTipoRem = CartaPorteData.Remolques.SAT_CPorte_SubTipoRemolque.Code,
                        };

                        remolques.Add(remolque);
                        AutoTransporte.Remolques = remolques.ToArray();
                    }
                    data.CartaPorte31.Mercancias.Autotransporte = AutoTransporte;
                    #endregion

                    #region Figura Transporte
                    List<CartaPorte31.CartaPorteTiposFigura> Lst_CartaPorteTiposFiguraPartesTransporte = new List<CartaPorte31.CartaPorteTiposFigura>
                {
                    new CartaPorte31.CartaPorteTiposFigura()
                    {
                        TipoFigura = CartaPorteData.TiposFigura.SAT_CPorte_TiposFigura.Code,//"01",
                        RFCFigura = CartaPorteData.TiposFigura.RFCFigura,//"CUMP391215F4A",
                        NumLicencia = CartaPorteData.TiposFigura.NumeroLiciencia,//"000004",
                        NombreFigura=CartaPorteData.TiposFigura.NombreFigura,//"juanito Perez", 
                        Domicilio=new CartaPorte31.CartaPorteTiposFiguraDomicilio()
                        {
                            Calle=CartaPorteData.TiposFigura.Street,//"5 de mayo",
                             NumeroExterior=CartaPorteData.TiposFigura.OutdoorNumber,//"22",
                             Municipio=CartaPorteData.TiposFigura.City.SAT_Code,//"001",
                             Estado=CartaPorteData.TiposFigura.City.State.CustomCode,//"AGU",
                             Pais=CartaPorteData.TiposFigura.City.State.Country.Code,//"MEX",
                             CodigoPostal=CartaPorteData.TiposFigura.PostalCode,//"20174", 
                        }

                    }
                };

                    data.CartaPorte31.FiguraTransporte = Lst_CartaPorteTiposFiguraPartesTransporte.ToArray();
                    data.CartaPorte31.TotalDistRec = data.CartaPorte31.Ubicaciones.Where(a => a.DistanciaRecorridaSpecified == true).Sum(a => a.DistanciaRecorrida);
                    data.CartaPorte31.TotalDistRecSpecified = true;
                    #endregion
                }
                #endregion

                /*=======================================================================================================================================================
               * Nodo Leyendas
              ========================================================================================================================================================*/


                if (dataInvoiceLocal.LegendInvoice != null)
                {

                    LeyendasFiscales leyenda = new LeyendasFiscales();
                    List<LeyendasFiscalesLeyenda> Lst_leyendas = new List<LeyendasFiscalesLeyenda>();

                    LeyendasFiscalesLeyenda LeyendaFiscal = new LeyendasFiscalesLeyenda
                    {
                        textoLeyenda = dataInvoiceLocal.LegendInvoice.Description
                    };


                    if (dataInvoiceLocal.LegendInvoice.TaxProvision != "" && dataInvoiceLocal.LegendInvoice.TaxProvision != null)
                    {
                        if (dataInvoiceLocal.LegendInvoice.TaxProvision.Length >= 1)
                            LeyendaFiscal.disposicionFiscal = dataInvoiceLocal.LegendInvoice.TaxProvision;
                    }

                    if (dataInvoiceLocal.LegendInvoice.Rule != "" && dataInvoiceLocal.LegendInvoice.Rule != null)
                    {
                        if (dataInvoiceLocal.LegendInvoice.Rule.Length >= 1)
                            LeyendaFiscal.norma = dataInvoiceLocal.LegendInvoice.Rule;
                    }


                    Lst_leyendas.Add(LeyendaFiscal);
                    leyenda.Leyenda = Lst_leyendas.ToArray();

                    DataLeyendasFiscales dataLeyendas = new DataLeyendasFiscales
                    {
                        leyendasFisc = leyenda
                    };

                    data.DataLeyendasFiscales = new DataLeyendasFiscales();
                    data.DataLeyendasFiscales = dataLeyendas;
                }

                _InvoiceRepository.Edit(dataInvoiceLocal);
                _unitOfWork.Commit();

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                
                Security security = new Security();

                var DtaCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);

                //string UserPAQ = DtaCompany.UserNamePac;
                //string PassPaq = DtaCompany.UserPasswordPac;
                string PassSAT = DtaCompany.PasswordSAT;
                string PathCER = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Key;

                string UserPAQ = "";
                string PassPaq = "";
                if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = DtaCompany.UserNamePac;
                    PassPaq = DtaCompany.UserPasswordPac;
                }


                Stamped stamped = new Stamped();
                return stamped.NewStamped(
                    data, 
                    Patxml,
                    Company, 
                    FolioInvoice, 
                    UserPAQ, 
                    PassPaq, 
                    PassSAT, 
                    PathCER, 
                    PathKEY, 
                    CurrentAppPruduction,
                    DtaCompany.CompanySystemAlteration.CurrentCfdiVersion,
                    DtaCompany.CompanySystemAlteration.CurrentPAC
                    );


            }

            catch(Exception e)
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
                var data = _InvoiceRepository.FindBy(a => a.Id == Id).Include(i=> i.InvoiceInvoicesRelatedOR.Select(s=> s.Invoice_AP)).FirstOrDefault();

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

                CancelInvoice cancel = new CancelInvoice(); 

                if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }

                var CurrenPAc = data.Company.CompanySystemAlteration.CurrentPAC;

                if (data.InvoiceInvoicesRelatedOR.Count() != 0)
                {
                    var UUID = data.InvoiceInvoicesRelatedOR.FirstOrDefault().Invoice_AP.UUID;
                     
                    return cancel.Cancel_01(PathFiles, PassSAT, data.UUID, data.Customer.Foreign == true ? "XEXX010101000" : data.Customer.RFC, 
                        data.Company.RFC, UserPAQ, PassPaq, data.Total, Patxml, CurrentCompanyId, data.Folio, CurrentAppPruduction,UUID, CurrenPAc,PathCER, PathKEY);
                }
                else
                { 
                    return cancel.Cancel(PathFiles, PassSAT, data.UUID, data.Customer.Foreign == true ? "XEXX010101000" : data.Customer.RFC,
                        data.Company.RFC, UserPAQ, PassPaq, data.Total, Patxml, CurrentCompanyId, data.Folio, CurrentAppPruduction, CurrenPAc, PathCER, PathKEY);
                }

            }
            catch
            {

                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }

        }
        private ResponseStamped SendInvoicePack(int Id, CFDI_Invoice origin)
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

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                if (origin.Id != 0)
                {
                    ///Facturas relacionadas
                    ///
                    data.CFDIRelacionados = new CFDIRelacionados();
                    List<ComprobanteCfdiRelacionadosCfdiRelacionado> list = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();
                    string ParameterInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);
                    //_ParameterRepository.GetParameter("Invoice", "NomenclatureFolio");
                    //string FolioInvoice = "";

                    Stamped timbre = new Stamped();
                    //foreach (var item in dataCreditNote)
                    //{
                    ComprobanteCfdiRelacionadosCfdiRelacionado cfdiRelacionado = new ComprobanteCfdiRelacionadosCfdiRelacionado
                    {
                        UUID = origin.UUID
                    };
                    list.Add(cfdiRelacionado);
                    //}

                    data.CFDIRelacionados.ListCFDIRelacionado = list;
                    data.CFDIRelacionados.TipoRelacion = "01";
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
                    RegimenFiscalReceptor=dataCreditNote.Customer.SAT_TaxRegime.Code,
                };

                //XEXX010101000
                if (dataCreditNote.Customer.Foreign)
                    data.DataReceptor.RFC = "XEXX010101000";
                else
                    data.DataReceptor.RFC = dataCreditNote.Customer.RFC;

                if (dataCreditNote.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);

                data.DataReceptor.RazonSocial = dataCreditNote.Customer.CustomerBillTo.LegalName;
                data.DataReceptor.UsoCFDI = dataCreditNote.SAT_UseCFDI.Code;// "P01";
                data.DataReceptor.DomicioFIscal = dataCreditNote.Customer.CustomerBillTo.PostalCode;


                if (data.DataReceptor.RFC == "XAXX010101000" || data.DataReceptor.RFC == "XEXX010101000")
                    data.DataReceptor.DomicioFIscal = dataCreditNote.Company.PostalCode;

                //concepto


                decimal IvaPercentage = origin.IVA / 100;
                bool ShipToImmex = origin.CustomerShipTo.TypeOperationId == 1; 
                
                if (dataCreditNote.CFDI_InvoiceItem != null)
                {
                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataCreditNote.CFDI_InvoiceItem)
                    {
                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {
                            Importe = Tofixed._Tofixed(item.Amount, 2),   //oConcepto.Importe = 10m;
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = item.Quantity,//oConcepto.Cantidad = 1;
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,

                            Descripcion = item.Article.SAT_ProdServ_KeyDescription,//oConcepto.Descripcion = "Un misil para la guerra";
                            ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 4)//oConcepto.ValorUnitario = 10m;
                        };
                        //oConcepto.Descuento = 0.0m;

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _invoiceItemsRepository.Edit(item);
                      

                        if (!dataCreditNote.Customer.Foreign)
                        {
                            if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR != null)
                            {
                                if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CustomerShipTo != null)
                                {
                                    ShipToImmex = dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CustomerShipTo.TypeOperationId == 1;
                                    if (ShipToImmex==false)
                                    {
                                        List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                                        ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                        {
                                            Base = Tofixed._Tofixed(item.Amount, 2),//oImpuestoTrasladado.Base = 9;
                                            TasaOCuota = IvaPercentage,//0.160000m,
                                            TipoFactor = "Tasa",
                                            Impuesto = "002",
                                            Importe = Tofixed._Tofixed((item.Amount * .16m), 2)//oImpuestoTrasladado.Importe = 1.44m;
                                        };

                                        lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                                        oConcepto.Impuestos = new ComprobanteConceptoImpuestos();
                                        oConcepto.Impuestos.Traslados = lstImpuestosTrasladados.ToArray();
                                    }
                                    else
                                    {
                                        List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                                        ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                        {
                                            Base = Tofixed._Tofixed(item.Amount, 2),//oImpuestoTrasladado.Base = 9;
                                            TasaOCuota = 0.0m,
                                            TipoFactor = "Tasa",
                                            Impuesto = "002",
                                            Importe = 0.0m
                                        };

                                        lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                                        oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                                        {
                                            Traslados = lstImpuestosTrasladados.ToArray()
                                        };
                                    }

                                }
                                else if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                                {
                                    if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale
                                        .CustomerShipTo.TypeOperationId != 1)
                                    {
                                        List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                                        ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                        {
                                            Base = Tofixed._Tofixed(item.Amount, 2),//oImpuestoTrasladado.Base = 9;
                                            TasaOCuota = IvaPercentage,
                                            TipoFactor = "Tasa",
                                            Impuesto = "002",
                                            Importe = Tofixed._Tofixed((item.Amount * .16m), 2)//oImpuestoTrasladado.Importe = 1.44m;
                                        };

                                        lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                                        oConcepto.Impuestos = new ComprobanteConceptoImpuestos();
                                        oConcepto.Impuestos.Traslados = lstImpuestosTrasladados.ToArray();
                                    }
                                }
                            }
                            else
                            {
                                //if (!dataCreditNote.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1))
                                if (ShipToImmex == false)
                                {
                                    List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                                    ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                    {
                                        Base = Tofixed._Tofixed(item.Amount, 2),//oImpuestoTrasladado.Base = 9;
                                        TasaOCuota = IvaPercentage,
                                        TipoFactor = "Tasa",
                                        Impuesto = "002",
                                        Importe = Tofixed._Tofixed((item.Amount * .16m), 2)//oImpuestoTrasladado.Importe = 1.44m;
                                    };

                                    lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                                    oConcepto.Impuestos = new ComprobanteConceptoImpuestos();
                                    oConcepto.Impuestos.Traslados = lstImpuestosTrasladados.ToArray();
                                }
                            }
                        }
                        lstConceptos.Add(oConcepto);
                    }

                    data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                }

                ///Comprobante
                ///
                data.DataComprobante = new DataComprobante
                {
                    //datos de comprobamte

                    CodigoPostal = dataCreditNote.Company.PostalCode.ToString(),
                    TipoDeComprobante = "E",
                    MetodoPago = dataCreditNote.SAT_PaymentMethod.Code//// "PUE";
                };
                if (dataCreditNote.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataCreditNote.Currency.ExchangeRate));


                data.DataComprobante.CodigoPostal = dataCreditNote.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataCreditNote.Company.Prefix, "SO", dataCreditNote.Folio);
                data.DataComprobante.FormaPago = dataCreditNote.SAT_WayToPay.Code;//CustomerRequest.Customer.WayToPay.Folio;
                data.DataComprobante.SubTotal = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                //data.DataComprobante.Descuento = 0.0m;
                data.DataComprobante.Moneda = dataCreditNote.Currency.Code;
                data.DataComprobante.PurchaseOrder = dataCreditNote.PurchaseOrder;

                data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;

                if (dataCreditNote.Customer.Foreign)
                    data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                else
                {
                    //if (!dataCreditNote.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1))
                    if(ShipToImmex==false)
                    {
                        decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 
                        decimal impuesto = 0;
                        if (data.ListDataComprobanteConcepto.ListConceptos.FirstOrDefault().Impuestos != null)
                        {
                            impuesto = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));
                        }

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
                //datos Dummy

                //string UserPAQ = "TEST010101ST1";
                //string PassPaq = "a";
                //string PassSAT = "12345678a";
                //string PathCER = dataCreditNote.CompanyId_FK + @"\" + "CSD01_AAA010101AAA.cer";
                //string PathKEY = dataCreditNote.CompanyId_FK + @"\" + "CSD01_AAA010101AAA.key";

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

        private IEnumerable<SelectListItem> GetSalesForCustomer(int CustomerId)
        {
            string ParameterMonth = _ParameterRepository.GetParameter("Sales", "MaximumMonthsToBringSales");

            int MaximonMonts = ParameterMonth == "" || ParameterMonth==null ? 2 : int.Parse(ParameterMonth);
            DateTime DateStart = DateTime.Now.AddMonths(-MaximonMonts);


            var Sales = _SaleRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                    a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1) &&
                                                    a.Cat_CustomerId_FK == CustomerId &&
                                                    (a.SA_StatusId_FK == 2 || a.SA_StatusId_FK == 4 || a.SA_StatusId_FK == 5 || a.SA_StatusId_FK == 6)
                                                    );



            foreach (var item in Sales)
                yield return new SelectListItem { Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixSale, item.Folio), Value = item.Id.ToString() };

        }

        private void GetViewbags()
        {
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);

            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Article = _ComboBoxExtensions.GetArticleSE(CurrentCompanyId, true);
            ViewBag.UsoCFDI = _ComboBoxExtensions.GetUsoCFDI(true);
            
            var DataCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            bool ZeroRate = DataCompany.CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            ViewBag.TaxIVA = _ParameterRepository.GetParameter("Admin", "IVA");
            ViewBag.CveTransporte = _ComboBoxExtensions.GetCveTransporte(true);
            ViewBag.Countries = _ComboBoxExtensions.GetCountry(true);
            ViewBag.UnitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);
            ViewBag.PackagingType = _ComboBoxExtensions.GetPackagingType(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.MaterialPeligroso = _ComboBoxExtensions.GetHazardousWaste(true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            ViewBag.UMPreselected = GetUMSelectDeafault();
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);

            //ViewBag.Ad = _ComboBoxExtensions.GetCporteRegimenAduanero(true,true);
            ViewBag.CPorteDocAduaneros = _ComboBoxExtensions.GetCPorteDocAduaneros(true);
            ViewBag.CPorte_TipoMateria = _ComboBoxExtensions.GetCPorte_TipoMateria(true);
            ViewBag.SAT_TypeRelation = _ComboBoxExtensions.GetSAT_TypeRelation(true, new List<string>() { "04", "07" });
            ViewBag.WarehouseInvoiceService = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.WarehouseInvoiceService;
            ViewBag.Sellers = _ComboBoxExtensions.GetUserSellers(CurrentCompanyId);
        }
        

        private IEnumerable<SelectListItem> GetUMSelectDeafault()
        {
        
            var unitOfMeasures = _UnitOfMeasureRepository.FindBy(a => a.Active == true);

            foreach (var item in unitOfMeasures)
                yield return new SelectListItem 
                {
                    Selected=(item.CodeSat=="KGM"), 
                    Text = string.Format("{0}", item.CodeSat), 
                    Value = item.Id.ToString() 
                };

        }
        #endregion
    }
}
