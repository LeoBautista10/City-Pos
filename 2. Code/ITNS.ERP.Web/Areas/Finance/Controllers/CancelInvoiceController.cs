using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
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
using System.Drawing;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class CancelInvoiceController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository; 
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;
        private readonly IDataToSync _IDataToSync;
        #endregion

        #region Constructor
        public CancelInvoiceController(
            IEntityBaseRepository<Sale> SaleRepository
            ,IEntityBaseRepository<SaleItem> SaleItemRepository
            ,IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            ,IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository 
            ,IEntityBaseRepository<Customer> CustomerRepository
            ,IEntityBaseRepository<Currency> CurrencyRepository
            ,IEntityBaseRepository<Parameter> ParameterRepository
            ,IComboBox ComboBoxExtensions
            ,IEntityBaseRepository<User> UserRepository
            ,IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<Warehouse> WarehouseRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,INotificationServices NotificationServices
            , PolicyService IPolicyService
            ,IDataToSync iDataToSync
            ,IUnitOfWork _iunitOfWork
            
            ) : base(_iunitOfWork)
        {
            _InvoiceItemRepository = InvoiceItemRepository;
            _InvoiceRepository = InvoiceRepository;
            _CustomerRepository = CustomerRepository;
            _CurrencyRepository = CurrencyRepository;
            _ParameterRepository = ParameterRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _UserRepository = UserRepository;
            _NotificationServices = NotificationServices;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _IPolicyService = IPolicyService;
            _CompanyRepository = CompanyRepository; 
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _IPolicyService = IPolicyService;
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _IDataToSync = iDataToSync;
        }
        #endregion

        #region Actions

        //TODO: No se utiliza
        //public ActionResult Index()
        //{
        //    ICollection<CreditNoteReturnVM> CN = new List<CreditNoteReturnVM>();
        //    ViewBag.cmbCustomer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
        //    ViewBag.ActionMenuUrl = "/Finance/CancelInvoice/Index";
        //    try
        //    {
        //        DateTime DateStart = DateTime.Now.AddMonths(-2);
        //        DateTime DateEnd = DateTime.Now;

        //        decimal USD = _CurrencyRepository.GetSingle(a => a.Id == 2).ExchangeRate;
        //        decimal MXN = _CurrencyRepository.GetSingle(a => a.Id == 1).ExchangeRate;
        //        decimal IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

        //        var data = _InvoiceRepository.GetInvoiceCancel(DateStart, DateEnd, null, CurrentCompanyId);
        //        if (data != null)
        //        {
        //            foreach (var item in data)
        //                CN.Add(new CreditNoteReturnVM(item, IVA, USD, MXN, true));
        //        }

        //    }
        //    catch { }
        //    return View("Index", CN);

        //}

        //[HttpPost]
        //public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? cmbCustomer)
        //{

        //    ICollection<CreditNoteReturnVM> CN = new List<CreditNoteReturnVM>();
        //    ViewBag.cmbCustomer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
        //    ViewBag.ActionMenuUrl = "/Finance/CancelInvoice/Index";
        //    try
        //    {
        //        decimal USD = _CurrencyRepository.GetSingle(a => a.Id == 2).ExchangeRate;
        //        decimal MXN = _CurrencyRepository.GetSingle(a => a.Id == 1).ExchangeRate;
        //        decimal IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

        //        var data = _InvoiceRepository.GetInvoiceCancel(DateStart, DateEnd, cmbCustomer, CurrentCompanyId);
        //        if (data != null)
        //        {
        //            foreach (var item in data)
        //                CN.Add(new CreditNoteReturnVM(item, IVA, USD, MXN,true));
        //        }

        //    }
        //    catch { }
        //    return View("Index", CN);
        //}
          
        public ActionResult Detail(int Id)
        {
            CreditNoteReturnVM vm = new CreditNoteReturnVM();
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (data != null)
                {
                    vm = new CreditNoteReturnVM(data); 
                    vm.FolioCreditNotereturn = string.Format("{0}{1}", data.Company.CompanyStartFolio.PrefixInvoice, data.Folio);
                }
            }
            catch
            {
                return View("Index");
            }
            ViewBag.Action = "Detail";
            ViewBag.FacAction = "Cancel";
            ViewBag.Title = Resource.CreditNoteReturn + " " + Resource.Detail;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Concept = _ComboBoxExtensions.GetCreditNoteConcept(CurrentCompanyId, true);
            ViewBag.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));
            ViewBag.Error = false;
            ViewBag.ActionMenuUrl = "/Finance/CancelInvoice/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Detail(int? InvoiceId, string Observations)
        {

            int NewCalcelId = 0;
            Comprobante comprobante = new Comprobante();
            Stamped timbre = new Stamped();
            CFDI_Invoice creditNoteReturn = new CFDI_Invoice();

            try
            {
                if (InvoiceId == null)
                    ModelState.AddModelError("", Resource.SelectAtLeastOneInvoice);

                var data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");
                decimal Tax = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));


                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        creditNoteReturn.NewCreditNoteReturn(data, CurrentUserId, Folio);
                        creditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;
                        creditNoteReturn.ToPay = data.ToPay;
                        creditNoteReturn.Total = data.Total;
                        creditNoteReturn.SubTotal = data.Total ;
                        creditNoteReturn.Cat_CompanyId_FK = CurrentCompanyId;
                        creditNoteReturn.Cat_PaymentTermsId_FK = data.Cat_PaymentTermsId_FK;
                        creditNoteReturn.Observations = Observations;

                        CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation();
                        InvoiceRelation.InvoiceId_OR = data.Id;
                        InvoiceRelation.InvoiceId_AP = data.Id;
                        InvoiceRelation.Created_Date = DateTime.Now;
                        InvoiceRelation.Created_User = CurrentUserId;
                        InvoiceRelation.Amount = data.Total;

                        creditNoteReturn.InvoiceRelationNC.Add(InvoiceRelation);

                        _InvoiceRepository.Add(creditNoteReturn);

                        data.ToPay = 0;
                        data.InvoiceStatusId_FK = 3;
                        _InvoiceRepository.Edit(data);
                        _unitOfWork.Commit();

                        foreach (var item in data.CFDI_InvoiceItem)
                        {
                            var itemFac = _InvoiceItemRepository.GetSingle(s => s.Id == item.Id);
                            itemFac.QuantityReturn = itemFac.Quantity;
                            _InvoiceItemRepository.Edit(item);

                            //se revive la venta 
                            item.PickingListItem.SaleItem.QuantityPickingList -= item.PickingListItem.AssortedQuantity.Value;
                            item.PickingListItem.SaleItem.Sale.SA_StatusId_FK = 4;

                            _SaleRepository.Edit(item.PickingListItem.SaleItem.Sale);
                            _SaleItemRepository.Edit(item.PickingListItem.SaleItem);
                            _unitOfWork.Commit();


                            #region Inventario
                            if (item.PickingListItem.PickingListItemLot != null)
                            {
                                foreach (var itemLot in item.PickingListItem.PickingListItemLot)
                                {

                                    #region Inventario Fisico
                                    var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                    if (LotFisico != null)
                                    {
                                        LotFisico.CurrentQuantity += itemLot.Quantity;
                                        LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                        LotFisico.Finished = false;
                                        _Warehouse_LotItemRepository.Edit(LotFisico);
                                    }

                                    #region Historico de movimientos
                                    decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                    Warehouse_Historical _Historical = new Warehouse_Historical();
                                    _Historical.AddWarehouseHistorical(LotFisico, 11, creditNoteReturn.Id, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, creditNoteReturn.Folio, (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity), AverageCost, AverageCost);
                                    _Warehouse_HistoricalRepository.Add(_Historical);

                                    #endregion
                                    #endregion
                                    _unitOfWork.Commit();
                                }
                            }
                            #endregion
                        }

                        _InvoiceRepository.Edit(data);

                        _unitOfWork.Commit();


                        var response = SendInvoicePack(creditNoteReturn.Id, data);
                        if (!response.Error)
                        {
                            NewCalcelId = creditNoteReturn.Id;
                            scope.Complete();
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, NewCalcelId, CurrentUserId, CurrentCompanyId);

                        }
                        else
                            ModelState.AddModelError("", response.Msj);
                    }


                    if (NewCalcelId > 0)
                    {
                        var CreditNote = _InvoiceRepository.FindBy(a => a.Id == NewCalcelId).FirstOrDefault();

                        if (CreditNote != null)
                        {
                            /*
                            string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            string PathTemp = Patxml;


                            Patxml += "/" + CreditNote.Cat_CompanyId_FK + "/Egreso/" + CreditNote.Folio + "/" + CreditNote.Folio + "_Timbrado.xml";
                            comprobante = timbre.XMlToClassSAT(Patxml);

                            string uuid = comprobante.TimbreFiscalDigital.UUID;
                            */

                            string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            string PathXml = Path.Combine(PathSystem, CreditNote.Cat_CompanyId_FK.ToString(), "Egreso", CreditNote.Folio.ToString(), string.Format("{0}_Timbrado.xml", CreditNote.Folio));


                            string uuid = new XMlToClassCFDI(CreditNote.CurrentCfdiVersion, PathXml).Get_UUID();

                            if (uuid != "")
                            {
                                CreditNote.UUID = uuid;
                                _InvoiceRepository.Edit(CreditNote);
                                _unitOfWork.Commit();
                            }

                            ////********************************
                            /////poliza aqui
                            ///////********************************

                            /*
                             *  Póliza Contable 111
                             *  
                             *  Parámetros requeridos por la función CreatePolicy():
                             *  
                             *      Id Compañía
                             *      Cuenta contable Cargo
                             *      Cuenta contable Abono
                             *      Importe total de la póliza en moneda nacional
                             *      Concepto de la póliza
                             *      
                             */
                            //decimal ExchangeRate = CreditNote.ExchangeRate;
                            //string ChargeAccount = _IPolicyService.GetGeneralAccount(11);   //  Ventas Producción
                            //string SubscriptionAccount = _IPolicyService.GetGeneralAccount(CreditNote.Cat_CurrencyId_FK == 1 ? 3 : 2);  //  CLIENTES NACIONALES (3) / CLIENTES EXTRANJEROS (2)
                            //decimal Ammount = CreditNote.Total * ExchangeRate;
                            //string Concept = "NC" + CreditNote.Folio.ToString() + " Cancelación de factura " + data.Folio.ToString() + " " + data.Customer.Name;

                            //_IPolicyService.ERPOperation(111);
                            //_IPolicyService.ReferenceId(CreditNote.Id);
                            //_IPolicyService.Company(CurrentCompanyId);//CreditNote.CompanyId_FK
                            //_IPolicyService.ChargeAccount(ChargeAccount);
                            //_IPolicyService.SubscriptionAccount(SubscriptionAccount);
                            //_IPolicyService.Ammount(Ammount);
                            //_IPolicyService.Concept(Concept);
                            _IPolicyService.CreatePolicy(111, CreditNote.Id, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, CreditNote.Id, CurrentUserId, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, InvoiceId.Value, CurrentUserId, CurrentCompanyId);

                        }
                    }

                    return RedirectToAction("Index", "CreditNoteReturn");
                }

            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return RedirectToAction("Index");

        }

        public ActionResult PdfCreditNote(int Id)
        {
            InvoicePDF vm = new InvoicePDF();
            Stamped timbre = new Stamped();

            Comprobante comprobante = new Comprobante();
            string fullPath = "";
            try
            {
                var data = _InvoiceRepository.GetSingle(a => a.Id == Id, a => a.SAT_PaymentMethod, a => a.SAT_WayToPay, a => a.SAT_UseCFDI, a => a.Company, a => a.Customer, a => a.CFDI_InvoiceItem.Select(s => s.Article), a => a.InvoiceRelationNC.Select(s => s.Invoice_OR));

                if (data == null)
                    return RedirectToAction("Index");

                vm = new InvoicePDF(data)
                {
                    Folio = data.Folio.ToString()
                };

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string PathTemp = Patxml;


                Patxml += "/" + data.Cat_CompanyId_FK + "/Egreso/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Egreso/" + vm.Folio + "/" + vm.Folio + ".png";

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

                if (Impuestos == 0)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", data.Currency.Code);
                }


                ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                Image img = Base64ToImage(comprobante.QR);
                img.Save(fullPath);
                ViewBag.IMG = fullPath;



                vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote), data.Folio);

            }
            catch
            {

                return RedirectToAction("Index");
            }
            var builder = new PDFResult(this, "PdfCreditNote", vm);

            var pdf = builder.GetPdf();
            System.IO.File.Delete(fullPath);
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
                    ShipTo.Add(new ViewModels.Catalog.CustomerShipToVM(item));

                return Json(
                            new
                            {
                                Currency = data.Cat_CurrencyId_FK,
                                CreditDays = data.Cat_PaymentTermsId_FK,
                                Incoterm = data.Cat_IncotermId_FK,
                                WayToPay = data.Cat_SAT_WayToPayId_FK,
                                PayMethod = data.Cat_SAT_PaymentMethodId_FK,
                                data.Foreign,
                                ShipTo
                            }
                            );
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetInvoices(int CustomerId, int CurrencyId, DateTime DateStart, DateTime DateEnd)
        {
            List<CreditNoteReturnVM> vm = new List<CreditNoteReturnVM>();
            try
            {
                var data = _InvoiceRepository.GetInvoicesCN(DateStart, DateEnd, CustomerId, CurrentCompanyId, CurrencyId, new List<int>() { 1}).ToList();

                if (data == null)
                    return Json(0);

                foreach (var item in data)
                    vm.Add(new CreditNoteReturnVM(item));

                return Json(vm);

            }
            catch
            {
                return Json(0);
            }

        }
         
        #endregion
             
        #region Private
        private ResponseStamped SendInvoicePack(int Id, CFDI_Invoice origin)
        {
            try
            {
                int Company = 0;
                //string FolioInvoice = "";
                RingingData data = new RingingData();
                var dataCreditNote = _InvoiceRepository.GetSingle(a => a.Id == Id, a => a.SAT_PaymentMethod, a => a.SAT_WayToPay, a => a.SAT_UseCFDI, a => a.Company, a => a.Customer, a => a.CFDI_InvoiceItem.Select(s => s.Article), a => a.Currency );

                if (dataCreditNote == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataCreditNote.Cat_CompanyId_FK;

                ///Facturas relacionadas
                ///
                data.CFDIRelacionados = new CFDIRelacionados();
                List<ComprobanteCfdiRelacionadosCfdiRelacionado> list = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();
                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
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
                data.CFDIRelacionados.TipoRelacion = "03";

                ///Emisor
                data.DataEmisor = new DataEmisor();
                data.DataEmisor.RFCEmisor = dataCreditNote.Company.RFC;
                data.DataEmisor.RegimenFiscal = "601";
                data.DataEmisor.RazonSocial = dataCreditNote.Company.LegalName;

               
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
                data.DataReceptor.UsoCFDI = dataCreditNote.SAT_UseCFDI.Code;// "P01";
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
                        ComprobanteConcepto oConcepto = new ComprobanteConcepto();

                        //oConcepto.Importe = Tofixed._Tofixed(item.Amount, 2);   //oConcepto.Importe = 10m;
                        oConcepto.ValorUnitario = item.UnitPrice;
                        oConcepto.ClaveProdServ = item.Article.SAT_ProdServ_Key;
                        oConcepto.Cantidad = item.Quantity;//oConcepto.Cantidad = 1;
                        oConcepto.ClaveUnidad = item.Article.UnitOfMeasure.CodeSat;
                        oConcepto.Importe = Tofixed._Tofixed(oConcepto.Cantidad * oConcepto.ValorUnitario, 2);

                        oConcepto.Descripcion = item.Article.SAT_ProdServ_KeyDescription;//oConcepto.Descripcion = "Un misil para la guerra";
                        oConcepto.ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 4);//oConcepto.ValorUnitario = 10m;
                        oConcepto.Descuento = 0.0m;

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _InvoiceItemRepository.Edit(item);

                        //if (!dataCreditNote.Customer.Foreign)
                        //{

                        decimal TasaIva = 0.160000m;
                        if (dataCreditNote.Customer.Foreign)
                            TasaIva = 0.000000m;

                        List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                            ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                            {
                                Base = Tofixed._Tofixed(item.Amount, 2),//oImpuestoTrasladado.Base = 9;
                                TasaOCuota = TasaIva,//0.160000m,
                                TipoFactor = "Tasa",
                                Impuesto = "002",
                                Importe = Tofixed._Tofixed((item.Amount * .16m), 2)//oImpuestoTrasladado.Importe = 1.44m;
                            };

                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                            oConcepto.Impuestos = new ComprobanteConceptoImpuestos();
                            oConcepto.Impuestos.Traslados = lstImpuestosTrasladados.ToArray();
                        //}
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
                    FormaPago = dataCreditNote.SAT_WayToPay.Code,
                    Moneda = dataCreditNote.Currency.Code,
                    CondicionesDePago = dataCreditNote.PaymentTerms?.Name
                };
                /*
                data.DataComprobante = new DataComprobante
                {
                    //datos de comprobamte

                    CodigoPostal = dataCreditNote.Company.PostalCode.ToString(),
                    TipoDeComprobante = "E",
                    MetodoPago = dataCreditNote.SAT_PaymentMethod.Code//// "PUE";
                };*/
                if (dataCreditNote.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataCreditNote.Currency.ExchangeRate));


                data.DataComprobante.CodigoPostal = dataCreditNote.Company.PostalCode.ToString();

                //data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataCreditNote.Company.Prefix, "SO", dataCreditNote.Folio);
                //data.DataComprobante.FormaPago = dataCreditNote.SAT_WayToPay.Code;//CustomerRequest.Customer.WayToPay.Folio;
                data.DataComprobante.SubTotal = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                data.DataComprobante.Descuento = 0.0m;
                //data.DataComprobante.Moneda = dataCreditNote.Currency.Code;

                data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;

                if (dataCreditNote.Customer.Foreign)
                    data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                else
                {
                    decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 

                    decimal impuesto = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));

                    data.DataComprobante.Total = Tofixed._Tofixed((impuesto + sub), 2); ////el IVA se busacara por cliente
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

        public Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            ms.Write(imageBytes, 0, imageBytes.Length);
            return Image.FromStream(ms, true);

        }
        #endregion
         
    }
}