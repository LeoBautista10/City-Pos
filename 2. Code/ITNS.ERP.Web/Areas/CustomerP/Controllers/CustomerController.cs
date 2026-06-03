using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers; 
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Serialization;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System.IO;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.ConsultaCFDI;
using ITNS.ERP.Data.Extensions; 
using ITNS.ERP.Services; 
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;
using ITNS.ERP.Services.Stamped; 
using System.Transactions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using ITNS.ERP.Web.ViewModels.Catalog; 

namespace ITNS.ERP.Web.Areas.CustomerP
{
    public class CustomerController : BaseController
    {
        #region Properties           
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<ArticleTaxes> _ArticleTaxesRelation;


        #endregion

        #region Constructor 
        public CustomerController( 
              IComboBox IComboBox
            , INotificationServices NotificationServices
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<Model.PickingList> PickingListRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<ArticleTaxes> ArticleTaxesRelation
            , PolicyService IPolicyService
            , IUnitOfWork unitOfWork 
            ) : base(unitOfWork)
        { 
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices; 
            _IPolicyService = IPolicyService;
            _CompanyRepository = CompanyRepository;
            _CustomerRepository = CustomerRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _CurrencyRepository = CurrencyRepository;
            _ParameterRepository = ParameterRepository;
            _ArticleRepository = ArticleRepository;
            _SaleRepository = SaleRepository;
            _PickingListRepository = PickingListRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _ArticleTaxesRelation = ArticleTaxesRelation;
        }
        #endregion 
        public ActionResult UploadInvoice()
        {
            ViewBag.Action = "Create";
            try
            {
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                   + "; Busqueda ; Catalogo Customer;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadInvoice(InvoiceVM vm)
        {
            ViewBag.Action = "Create";
            var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
            foreach (var modelValue in ModelState.Values)
            {
                modelValue.Errors.Clear();
            }
            try
            { 
                if (vm != null)
                {
                    if (vm.Product)
                    {
                        if (vm.Lst_items != null)
                        {
                            if (vm.Lst_items.Any(a => a.Invoiced == true))
                            {
                                foreach (var item in vm.Lst_items.Where(a => a.Invoiced == true))
                                {
                                    var pick = _PickingListRepository.FindBy(a => a.Id == item.PickingListId).FirstOrDefault();

                                    if (pick == null)
                                        ModelState.AddModelError("", Resource.AnUnexpectedError);
                                    else
                                        if (pick.SA_StatusId_FK != 110)
                                        ModelState.AddModelError("", Resource.MsjInvoicesCancelPicking);
                                    else
                                    {

                                        var invoy = _PickingListRepository.GetSingle(a => a.Id == item.PickingListId);

                                        if (invoy.Sale.Sys_TypeSaleId_FK == 1 || invoy.Sale.Sys_TypeSaleId_FK == 4)
                                        {
                                            foreach (var piking in invoy.PickingListItem)
                                            {

                                                foreach (var loteRe in piking.PickingListItemLot)
                                                {
                                                    var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == loteRe.WHS_WarehouseLotItemId_FK && a.Quantity >= loteRe.Quantity).FirstOrDefault();

                                                    if (reservado == null)
                                                        ModelState.AddModelError("", string.Format("{0}: {1}", Resource.ErrorInvoiceReserved, loteRe.WHS_WarehouseLotItemId_FK));

                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                                ModelState.AddModelError("Lst_items", Resource.YouMustBillAtLeastPnePicking);
                        }
                    }
                }

                if (vm.xml == null)
                    ModelState.AddModelError("xml", Resource.Required); 

                if (ModelState.IsValid)
                {
                    if (vm.Product)
                    {
                        using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                        {
                            Comprobante33 ds = new Comprobante33();
                            CFDI_Invoice NewInvoice = new CFDI_Invoice();
                            Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                            Comprobante comprobante = new Comprobante();
                            Stamped timbre = new Stamped();

                            if (vm.xml != null)
                            {

                                int fileSize = vm.xml.ContentLength;
                                string fileName = vm.xml.FileName;
                                string mimeType = vm.xml.ContentType;
                                ICollection<InvoiceItemVM> ListToInvoice = new List<InvoiceItemVM>();
                                foreach (var l in vm.Lst_items.Where(s => s.Invoiced == true).ToList().SelectMany(s => s.Lst_item_items.Select(sm => sm.Id)))
                                {
                                    var Pick = _PickingListRepository.GetSingle(w => w.PickingListItem.Any(s => s.Id == l), i => i.PickingListItem);
                                    foreach (var item in Pick.PickingListItem)
                                    {
                                        if (!ListToInvoice.Any(a => a.Id == item.Id))
                                            ListToInvoice.Add(new InvoiceItemVM(item, "", (Com.CompanySystemAlteration.ZeroRate ? 0 : decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA")))));
                                    }
                                }

                                if (mimeType == "application/xml" || mimeType == "text/xml")
                                {
                                    System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                                    XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                                    ds = (Comprobante33)serial.Deserialize(fileContent);
                                    decimal total = Convert.ToDecimal(ds.Total);
                                    decimal pick = Convert.ToDecimal(ListToInvoice.Sum(s => s.Importe)) * Convert.ToDecimal((decimal)0.01);
                                    if ((total <= (ListToInvoice.Sum(s => s.Importe) - pick)) || (total >= (ListToInvoice.Sum(s => s.Importe) + pick)))
                                    {
                                        ModelState.AddModelError("xml", "El total de la factura es diferente a los piking");
                                        vm = new InvoiceVM();
                                        vm.IsItCompleteGetTaxesPerItem = false;
                                        return View(vm);
                                    }

                                    Customer Customer = _CustomerRepository.GetSingle(s => s.RFC == ds.Receptor.Rfc);
                                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                    NewInvoice.NewInvoicePP(ds, CurrentUserId, Customer, Curr, ListToInvoice, Com.CompanySystemAlteration.ZeroRate);

                                }
                                System.IO.Stream fileStream = vm.xml.InputStream;
                                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string DefaultPhysicalPathFiles = Server.MapPath(DefaulFolder.Replace('~', ' '));

                                string FilePathInvoice = DefaultPhysicalPathFiles + "/" + CurrentCompanyId + "/Ingreso/" + NewInvoice.Folio;

                                if (!Directory.Exists(FilePathInvoice))
                                {
                                    Directory.CreateDirectory(FilePathInvoice);
                                }

                                vm.xml.SaveAs(FilePathInvoice + "/" + NewInvoice.Folio + "_Timbrado.xml");
                                NewInvoice.Created_User = CurrentUserId;
                                NewInvoice.Created_Date = DateTime.Now;

                                _CFDI_InvoiceRepository.Add(NewInvoice);

                                _unitOfWork.Commit();

                                #region AddTax
                                foreach (var Itema in NewInvoice.CFDI_InvoiceItem)
                                    foreach (var tax in _ArticleTaxesRelation.GetAll().Where(w => w.Cat_ArticleId_FK == Itema.Cat_ArticleId_FK))
                                    {
                                        Itema.CFDI_InvoiceItemTaxes.Add(
                                            new CFDI_InvoiceItemTaxes
                                            {
                                                ValueTaxesId_FK = tax.Cat_ValueTaxesId_FK,
                                                Value = tax.ValueTaxes.Value,
                                                Percentage = tax.ValueTaxes.Percentage,
                                                Iva = tax.ValueTaxes.Iva,
                                                IvaValue = tax.ValueTaxes.IvaValue,
                                                Created_Date = DateTime.Now,
                                                Created_User = CurrentUserId,
                                                Total = 0,
                                                IvaTotal = 0,
                                            });
                                    }
                                _unitOfWork.Commit();

                                var CFDI_Invoice = _CFDI_InvoiceRepository.GetAll().Where(w => w.Id == NewInvoice.Id).FirstOrDefault();
                                if (ds.Conceptos.Count() == CFDI_Invoice.CFDI_InvoiceItem.Count)
                                {
                                    foreach (var Itema in ds.Conceptos)
                                    {
                                        decimal Cantidad = Convert.ToDecimal(Itema.Cantidad);
                                        decimal ValorUnitario = Convert.ToDecimal(Itema.ValorUnitario);
                                        decimal Importe = Convert.ToDecimal(Itema.Importe);
                                        var item = CFDI_Invoice.CFDI_InvoiceItem.Where(w => w.Quantity == Cantidad && w.CFDI_InvoiceItemTaxes.Any(a => a.Total == 0)).FirstOrDefault();
                                        item.UnitPrice = ValorUnitario;
                                        item.Amount = Importe;

                                        foreach (var tax in Itema.Impuestos.Traslados)
                                        {
                                            bool Percentage = tax.TipoFactor == "Cuota" ? false : true;
                                            var taxitem = item.CFDI_InvoiceItemTaxes.Where(w => w.Total == 0 && w.ValueTaxes.Taxes.Code == tax.Impuesto && w.Percentage == Percentage).FirstOrDefault();
                                            decimal TasaOCuota = Convert.ToDecimal(tax.TasaOCuota);
                                            decimal Base = Convert.ToDecimal(tax.Base);
                                            decimal ImporteT = Convert.ToDecimal(tax.Importe);
                                            taxitem.Total = ImporteT;
                                            taxitem.Value = TasaOCuota;
                                        }
                                    }
                                }
                                #endregion

                                foreach (var item in vm.Lst_items)
                                {
                                    if (item.Invoiced != null)
                                    {
                                        if (item.Invoiced.Value)
                                        {
                                            var invoy = _PickingListRepository.GetSingle(a => a.Id == item.PickingListId);

                                            invoy.Invoiced = true;

                                            if (vm.ValueTaxesId != null && vm.Retention == true && vm.Foreign == false && vm.ZeroRate == false)
                                            {
                                                invoy.Sale.Retention = true;
                                                invoy.Sale.RetentionRate = vm.RetentionRate;
                                                invoy.Sale.Cat_ValueTaxesId_FK = vm.ValueTaxesId.Value;

                                            }

                                            switch (invoy.Sale.Sys_TypeSaleId_FK)
                                            {
                                                case 1:
                                                case 4:
                                                    foreach (var piking in invoy.PickingListItem)
                                                    {
                                                        piking.Invoiced = true;


                                                        foreach (var loteRe in piking.PickingListItemLot)
                                                        {
                                                            var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == loteRe.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                                                            if (reservado != null)
                                                            {
                                                                reservado.UpdateWarehouseReserved(loteRe.WHS_WarehouseLotItemId_FK, loteRe.Quantity, reservado.Quantity, 2, NewInvoice.Id, CurrentUserId, false, false, NewInvoice.Folio);
                                                                _Warehouse_ReservedRepository.Edit(reservado);
                                                            }
                                                        }
                                                    }
                                                    break;

                                            }



                                            _PickingListRepository.Edit(invoy);

                                        }
                                    }
                                }

                                _CFDI_InvoiceRepository.Edit(CFDI_Invoice);
                                _unitOfWork.Commit();

                                #region Póliza 
                                if (NewInvoice.Id > 0)
                                {
                                    _IPolicyService.CreatePolicy(100, NewInvoice.Id, CurrentCompanyId);
                                }
                                #endregion
                            }

                            scope.Complete();
                            return RedirectToAction("Index", "Invoices", new { Area = "Sales" });
                        }
                    }
                    else
                    {
                        using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                        {
                            Comprobante33 ds = new Comprobante33();
                            CFDI_Invoice NewInvoice = new CFDI_Invoice();
                            Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                            Comprobante comprobante = new Comprobante();
                            Stamped timbre = new Stamped();

                            if (vm.xml != null)
                            {

                                int fileSize = vm.xml.ContentLength;
                                string fileName = vm.xml.FileName;
                                string mimeType = vm.xml.ContentType;
                                ICollection<InvoiceItemVM> ListToInvoice = new List<InvoiceItemVM>();
                             
                                if (mimeType == "application/xml" || mimeType == "text/xml")
                                {
                                    System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                                    XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                                    ds = (Comprobante33)serial.Deserialize(fileContent);
                                    Customer Customer = _CustomerRepository.GetSingle(s => s.RFC == ds.Receptor.Rfc);
                                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                    InvoiceItemVM item = new InvoiceItemVM();
                                    item.ArticleId = _ArticleRepository.GetSingle(s => s.Code == "ANT" && s.Cat_CompanyId_FK == CurrentCompanyId).Id;
                                    NewInvoice.NewInvoiceMAPP(ds, item, Customer, Curr, CurrentUserId);
                                    NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                    NewInvoice.Cat_PaymentTermsId_FK = _CustomerRepository.GetSingle(s => s.Id == NewInvoice.Cat_CustomerId_FK).Cat_PaymentTermsId_FK.Value;
                                 
                                }

                                System.IO.Stream fileStream = vm.xml.InputStream;
                                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string DefaultPhysicalPathFiles = Server.MapPath(DefaulFolder.Replace('~', ' '));

                                string FilePathInvoice = DefaultPhysicalPathFiles + "/" + CurrentCompanyId + "/Ingreso/" + NewInvoice.Folio;

                                if (!Directory.Exists(FilePathInvoice))
                                {
                                    Directory.CreateDirectory(FilePathInvoice);
                                }

                                vm.xml.SaveAs(FilePathInvoice + "/" + NewInvoice.Folio + "_Timbrado.xml");
                                NewInvoice.Created_User = CurrentUserId;
                                NewInvoice.Created_Date = DateTime.Now;

                                _CFDI_InvoiceRepository.Add(NewInvoice);

                                _unitOfWork.Commit();

                                #region Póliza 
                                if (NewInvoice.Id > 0)
                                {
                                    _IPolicyService.CreatePolicy(100, NewInvoice.Id, CurrentCompanyId);
                                }
                                #endregion
                            }

                            scope.Complete();
                            return RedirectToAction("Index", "ManualInv", new { Area = "Finance" });
                        }

                    }
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            return View(vm);
        }
         
        public ActionResult UploadCreditNote()
        {
            ViewBag.Action = "Create";
            try
            {
            }
            catch { }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadCreditNote(InvoiceVM vm)
        {
            ViewBag.Action = "Create";
            var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
            foreach (var modelValue in ModelState.Values)
            {
                modelValue.Errors.Clear();
            }
            try
            { 
                if (vm.xml == null)
                    ModelState.AddModelError("xml", Resource.Required);

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        Comprobante33 ds = new Comprobante33();
                        CFDI_Invoice NewInvoice = new CFDI_Invoice();
                        Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                        Comprobante comprobante = new Comprobante();
                        Stamped timbre = new Stamped();

                        if (vm.xml != null)
                        { 
                            int fileSize = vm.xml.ContentLength;
                            string fileName = vm.xml.FileName;
                            string mimeType = vm.xml.ContentType;
                              
                            if (mimeType == "application/xml" || mimeType == "text/xml")
                            {
                                System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                                XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                                ds = (Comprobante33)serial.Deserialize(fileContent);
                                decimal total = Convert.ToDecimal(ds.Total);


                                if (!_CFDI_InvoiceRepository.GetAll().Any(s => s.UUID == ds.CfdiRelacionados.CfdiRelacionado.UUID && s.InvoiceStatusId_FK != 9))
                                { 
                                    ModelState.AddModelError("xml", "No existe facturas relacionadas a esta NC");
                                    vm = new InvoiceVM();
                                    vm.IsItCompleteGetTaxesPerItem = false;
                                    return View(vm);
                                }

                                Customer Customer = _CustomerRepository.GetSingle(s => s.RFC == ds.Receptor.Rfc);
                                Currency Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                NCInvoiceItemsVM item = new NCInvoiceItemsVM();

                                ///Pendiente por terminar si no existe el item hay que crearlo
                                /*
                                int ArticleId = 0;
                                var ArticleDesc = _ArticleRepository.GetSingle(s => s.Code == "DES" && s.Cat_CompanyId_FK == CurrentCompanyId);

                                if (ArticleDesc == null)
                                {
                                    Article newItem = new Article();
                                    ArticleVM itemVM = new ArticleVM
                                    {
                                        Code = "DES",
                                         Name="Descuento",
                                         NameUS = "Discount",
                                         Description = "Descuento",
                                          DescriptionUS = "Discount",
                                          SAT_ProdServ_Key = "84111506",
                                          SAT_ProdServ_KeyDescription= "Servicios de Facturación",
                                        NumberDays=null,
                                         Inventory=false,
                                          TariffFraction="",
                                          SAT_CustomsUnitOfMeasureId=
                                          AccountId =null,
                                           Active=true,
                                           AverageCost=1,
                                            Expire=false,
                                            
                                    };


                                    newItem.UpdateArticle();
                                    _ArticleRepository.Add(newItem);
                                    

                                }
                                */
                                item.ArticleId = _ArticleRepository.GetSingle(s => s.Code == "DES" && s.Cat_CompanyId_FK == CurrentCompanyId).Id;


                                NewInvoice.NewCreditNoteReturnPP(ds, item, Customer, Curr, CurrentUserId); 
                                NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                NewInvoice.Cat_PaymentTermsId_FK = _CustomerRepository.GetSingle(s => s.Id == NewInvoice.Cat_CustomerId_FK).Cat_PaymentTermsId_FK.Value;
                            }
                            System.IO.Stream fileStream = vm.xml.InputStream;
                            string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            string DefaultPhysicalPathFiles = Server.MapPath(DefaulFolder.Replace('~', ' '));

                            string FilePathInvoice = DefaultPhysicalPathFiles + "/" + CurrentCompanyId + "/Egreso/" + NewInvoice.Folio;

                            if (!Directory.Exists(FilePathInvoice))
                            {
                                Directory.CreateDirectory(FilePathInvoice);
                            }

                            vm.xml.SaveAs(FilePathInvoice + "/" + NewInvoice.Folio + "_Timbrado.xml");
                            NewInvoice.Created_User = CurrentUserId;
                            NewInvoice.Created_Date = DateTime.Now;
                            CFDI_Invoice invoice = new CFDI_Invoice();
                            if (ds.CfdiRelacionados != null)
                            {
                                  invoice = _CFDI_InvoiceRepository.GetSingle(s => s.UUID == ds.CfdiRelacionados.CfdiRelacionado.UUID && s.InvoiceStatusId_FK!=9); 
                            }

                            CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation
                            {
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                Amount = NewInvoice.Total,
                                InvoiceId_AP = invoice.Id,
                                InvoiceId_OR = invoice.Id
                            };

                            invoice.ToPay -= NewInvoice.Total;
                            invoice.InvoiceStatusId_FK = invoice.ToPay <= 0 ? 3 : invoice.InvoiceStatusId_FK;
                            invoice.ToPay = invoice.ToPay <= 0 ? 0 : invoice.ToPay;

                            NewInvoice.InvoiceRelationNC.Add(InvoiceRelation);

                            _CFDI_InvoiceRepository.Add(NewInvoice);
                            _CFDI_InvoiceRepository.Edit(invoice);

                            _unitOfWork.Commit(); 

                            #region Póliza 
                            if (NewInvoice.Id > 0)
                            {
                                //_IPolicyService.CreatePolicy(200, Cancel.Id, CurrentCompanyId);
                            }
                            #endregion
                        }

                        scope.Complete();
                        return RedirectToAction("Index", "FinancialCreditNote", new { Area = "Finance" });
                    }
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            return View(vm);
        }

        public ActionResult ValidCFDI()
        {
            List<string> result = new List<string>(); 
            try
            {  
                Comprobante33 ds = new Comprobante33(); 
                ICollection<InvoiceVM> lst = new List<InvoiceVM>();
                bool Product = Convert.ToBoolean(Request.Form["Product"]);
                string ClientName = "";
                string Total = "";
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.StreamReader fileContent = new System.IO.StreamReader(file.InputStream);

                    XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));  
                    ds = (Comprobante33)serial.Deserialize(fileContent); 

                    Customer Cust = _CustomerRepository.GetSingle(s => s.RFC == ds.Receptor.Rfc && s.Cat_CompanyId_FK== CurrentCompanyId);
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                    ClientName = string.Format("{0} | {1}", Cust.RFC, Cust.Name);
                    Total = string.Format("{0:c2}", ds.Total);
                    if (!_CompanyRepository.GetAll().Any(a => a.RFC == ds.Emisor.Rfc && a.Id == CurrentCompanyId))
                    {
                        result.Add("La factura no corresponde a la compañia seleccionada.");
                    }
                    if(Cust==null)
                        result.Add("El cliente no existe.");
                    else
                    if (!_CustomerRepository.GetAll().Any(a => a.RFC == Cust.RFC && a.RFC == ds.Receptor.Rfc))
                    {
                        result.Add("La factura no coincide con el cliente.");
                    }

                    if (ds.Complemento.Count() == 1)
                        if (ds.Complemento[0].UUID != "" && ds.Complemento[0].UUID != null)
                        {
                            string UUID = ds.Complemento[0].UUID;
                            if (_CFDI_InvoiceRepository.GetAll().Any(a => a.UUID == UUID && a.InvoiceStatusId_FK != 9))
                            {
                                result.Add("La factura ya existe en el sistema.");
                            }
                        }

                    if (Period == 0)
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                        if (Convert.ToDateTime(ds.Fecha) < StartDate)
                            result.Add(Resource.ErrorPeriod);
                    }
                    else
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                        if (Convert.ToDateTime(ds.Fecha) < StartDate)
                            result.Add(Resource.ErrorPeriod);
                    }

                    if (CurrentConsultaCFDIService)
                    {
                        ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                        String Sello = ds.Sello.Substring((ds.Sello.Length - 8), 8);
                        string querySend = "?re=" + ds.Emisor.Rfc + "&rr=" + ds.Receptor.Rfc + "&tt=" + ds.Total + "&id=" + ds.Complemento.FirstOrDefault().UUID + "&fe=" + Sello;
                        Acuse ac = CFDI.Consulta(querySend);

                        if (ac.Estado != "Vigente")
                        {
                            result.Add("La factura no cumple los requerimientos del SAT." + ac.Estado);
                        }
                    }

                    if (result.Count == 0 && ds.TipoDeComprobante == "I")
                    {
                        if (Product)
                        {
                            try
                            {
                                var ZeroRateCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;

                                var data = _PickingListRepository
                                    .FindBy(a =>
                                        a.Sale.Cat_CustomerId_FK == Cust.Id
                                        && a.Sale.Cat_CurrencyId_FK == Curr.Id
                                        && a.Invoiced != true
                                        && a.SA_StatusId_FK == 110
                                    );

                                if (data == null)
                                    return Json(1);

                                foreach (var item in data)
                                {
                                    if (item.PickingListItem.Any(a => a.AssortedQuantity > 0))
                                        lst.Add(new InvoiceVM(
                                            item
                                            , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList)
                                            , (ZeroRateCompany ? 0 : decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA")))
                                        ));
                                }

                            }
                            catch (Exception e)
                            {
                                result.Add(e.Message);
                            }
                        }
                    }
                    else if(result.Count == 0 && ds.TipoDeComprobante=="E")
                    {
                        if (ds.CfdiRelacionados != null)
                        {
                            var invoice = _CFDI_InvoiceRepository.GetSingle(s => s.UUID == ds.CfdiRelacionados.CfdiRelacionado.UUID);
                            if(invoice !=null)
                            lst.Add(new InvoiceVM(invoice));
                        }

                        if(lst.Count==0)
                            result.Add("No existe facturas relacionadas a esta NC");

                    } 
                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result, lst= lst, ClientName = ClientName, Total = Total });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            {
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result });
                return Content(jsonData, "text/plain");
            }
        }

        public ActionResult GetSalesForCustomer(int CustomerId)
        {
            try
            {
                List<SelectListItem> Result = new List<SelectListItem>();
                var Sales = _SaleRepository.FindBy(a =>
                                                  (a.SaleItem.Any(a1=> a1.CFDI_InvoiceItem.Count() ==0)) &&
                                                   a.Cat_CustomerId_FK == CustomerId &&
                                                  (a.SA_StatusId_FK == 2 || a.SA_StatusId_FK == 4));  

                foreach (var item in Sales)
                    Result.Add(new SelectListItem { Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixSale, item.Folio), Value = item.Id.ToString()});

                return Json(Result);

            }
            catch
            {

                return Json(0);
            }
        }


        public ActionResult GetTaxesPerItem(int PickingId)
        {
            try
            {
                var ItemData = _PickingListRepository.GetSingle(a => a.Id == PickingId);


                if (ItemData == null)
                    return Json(1);

                List<ValueTaxesVM> taxes = new List<ValueTaxesVM>();

                foreach (var item in ItemData.PickingListItem.FirstOrDefault().SaleItem.Article.ArticleTaxes)
                    taxes.Add(new ValueTaxesVM(item.ValueTaxes));

                bool TaxInclude = (ItemData.PickingListItem.FirstOrDefault().SaleItem.Article.Sys_TypeTaxeId_FK == 2);

                return Json(new { Taxes = taxes, TaxInclude });   
            }
            catch (Exception)
            {

                return Json(0);
            }

        }
         
    }
}