using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Web.Api.ViewModels;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;
using System.Web.Hosting;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Ecommerce
{
    [AllowAnonymous]
    [RoutePrefix("api/ecommerce_Invoice")]
    public class Ecommerce_InvoiceController : BaseAPIController
    {


        #region Properties
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<SA_POSInvoice> _SA_POSInvoiceRepository;
        private readonly IStampedServices _IStampedServices;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<ApiKey> _APIKeyRepository;
        #endregion

        #region Constructor
        public Ecommerce_InvoiceController(
            IEntityBaseRepository<SA_POS> SA_POSRepository,
            IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository,
            IEntityBaseRepository<Customer> CustomerRepository,
            IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceRepository,
            IEntityBaseRepository<CFDI_InvoiceItem> CFDI_InvoiceItemRepository,
            IEntityBaseRepository<Parameter> ParameterRepository,
            IEntityBaseRepository<Company> CompanyRepository,
            IEntityBaseRepository<SA_POSInvoice> SA_POSInvoiceRepository,
            IStampedServices IStampedServices,
             PolicyService IPolicyService,
             IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository,
            IComboBox IComboBox,
            IUnitOfWork unitOfWork,
            IEntityBaseRepository<ApiKey> APIKeyRepository
            ) : base(unitOfWork)
        {
            _IComboBox = IComboBox;
            _SA_POSRepository = SA_POSRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _CustomerRepository = CustomerRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _CFDI_InvoiceItemRepository = CFDI_InvoiceItemRepository;
            _ParameterRepository = ParameterRepository;
            _CompanyRepository = CompanyRepository;
            _IStampedServices = IStampedServices;
            _IPolicyService = IPolicyService;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _SA_POSInvoiceRepository = SA_POSInvoiceRepository;
            _APIKeyRepository = APIKeyRepository;
        }
        #endregion

        // GET: Ecommerce_Invoice

        [HttpPost]
        [Route("validate")]
        public HttpResponseMessage ValidateTicket( ValidateTicketRequestVM vm)
        {
            try
            {
                var dateLimit =new DateTime(DateTime.Now.Year,DateTime.Now.Month,1);
               dateLimit= dateLimit.AddDays(-1);
                var data = _SA_POSRepository.FindBy(x => x.Cat_CompanyId_FK == 1 && x.Folio == vm.Folio && x.Total == vm.Total && 
                                                         x.Created_Date > dateLimit &&
                                                         x.RetailTypeSaleId_FK == 32 && (
                                                         x.Status == POSStatus.VentaCerrada ||
                                                         x.Status == POSStatus.VentaTerminada ||
                                                         x.Status == POSStatus.RecoleccionPendiente)
                ).FirstOrDefault();

                if (data == null)
                    return Request.CreateResponse(
                            HttpStatusCode.NotFound,
                            $"No se encontro el Folio: {vm.Folio}"
                            );



                if (data.Status == POSStatus.RecoleccionPendiente)
                    return Request.CreateResponse(
                            HttpStatusCode.BadRequest,
                            $"El pedido aún no ha sido enviado. Por favor, intente nuevamente más tarde. Folio: {data.Folio}"
                            );



                var vmResponse = new SA_POSVM(data);
                    

                    return Request.CreateResponse(HttpStatusCode.OK, vmResponse);
            }
            catch (Exception ex)
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

      

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(POSInvoiceDataVM vm)
        {
            if (!ModelState.IsValid)
            {
                return Request.CreateResponse(
                    HttpStatusCode.BadRequest,
                    ModelState
                );
            }
            try
            {
                var pos = _SA_POSRepository.GetSingle(x =>
                    x.Id == vm.POSId &&
                    (x.Status == POSStatus.VentaTerminada|| x.Status==POSStatus.VentaCerrada) &&
                    x.Cat_CompanyId_FK == 1);

                if (pos == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "POS no encontrado");

                if (pos.Invoiced)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "La venta ya ha sido facturada.");

               


                Customer prospect = null;
                string rfc = vm.RFC?.Trim().ToUpper();

              
                if (vm.CustomerId != null)
                {
                    prospect = _CustomerRepository.GetSingle(x =>
                        x.Id == vm.CustomerId.Value &&
                        x.RFC == rfc &&
                        x.Cat_CompanyId_FK == 1);
                }

             
                if (prospect == null && !string.IsNullOrEmpty(rfc))
                {
                    prospect = _CustomerRepository.GetSingle(x =>
                        x.RFC == rfc &&
                        x.Cat_CompanyId_FK == 1);
                }

                
                if (prospect == null)
                {
                    prospect = new Customer();

                    var prospectVM = new ProspectVM()
                    {
                        Name = vm.NameCustomer,
                        Contact_Name = vm.NameCustomer,
                        RFC = rfc,
                        Email = vm.Email?.Trim(),
                        PostalCode = vm.PostalCode?.Trim(),
                        Cat_SAT_UseCFDIId = vm.SAT_UseOfCfdiId,
                        SAT_TaxRegimeId = vm.SAT_TaxRegimeId,
                        Cat_SAT_PaymentMethodId = 1,
                        Cat_SAT_WayToPayId = 1
                    };

                    prospectVM.CustomerBillTo = new CustomerBillToVM
                    {
                        LegalName = vm.NameCustomer?.Trim(),
                        PostalCode = vm.PostalCode?.Trim()
                    };

                    UpdateProspectApi(
                        prospect,
                        prospectVM,
                        1,
                        true,
                        1,
                        true
                    );

                    _CustomerRepository.Add(prospect);
                    _unitOfWork.Commit();
                }
                else
                {
                   
                    var updateVM = new ProspectVM(prospect);

                    updateVM.Name = vm.NameCustomer;
                    updateVM.Contact_Name = vm.NameCustomer;
                    updateVM.RFC = rfc;
                    updateVM.Email = vm.Email?.Trim();
                    updateVM.PostalCode = vm.PostalCode?.Trim();
                    updateVM.Cat_SAT_UseCFDIId = vm.SAT_UseOfCfdiId;
                    updateVM.SAT_TaxRegimeId = vm.SAT_TaxRegimeId;
                    updateVM.Cat_SAT_PaymentMethodId = 1;
                    updateVM.Cat_SAT_WayToPayId = 1;

                    if (updateVM.CustomerBillTo == null)
                        updateVM.CustomerBillTo = new CustomerBillToVM();

                    updateVM.CustomerBillTo.LegalName = vm.NameCustomer?.Trim();
                    updateVM.CustomerBillTo.PostalCode = vm.PostalCode?.Trim();

                    UpdateProspectApi(
                        prospect,
                        updateVM,
                        1,
                        false,
                        1,
                        false
                    );

                    _CustomerRepository.Edit(prospect);
                    _unitOfWork.Commit();
                }

              
                pos.Cat_ProspectId_FK = prospect.Id;



                pos.RequireInvoice = true;
                pos.Modified_Date = DateTime.Now;
                pos.Modified_User = 1;

                pos.Status = pos.RetailTypeSale?.FinancialCompanyData == null
                    ? POSStatus.VentaCerrada
                    : POSStatus.CapturandoDatosAuditoria;

                _SA_POSRepository.Edit(pos);
                _unitOfWork.Commit();


                int newInvoiceId = 0;
                if (!pos.Invoiced)
                {
                    bool isPrd = bool.Parse(ConfigurationManager.AppSettings["ProjectInProduction"]);
                    newInvoiceId=NewInvoice(pos.Id, 1, 1, isPrd);
                }

                if (newInvoiceId > 0)
                {
                    var InvoiceData = _CFDI_InvoiceRepository.FindBy(a => a.Id == newInvoiceId)
                    .Select(a => new
                    {
                        InvoiceId = a.Id,
                        a.Folio,
                        a.UUID,
                        a.Created_Date,
                        a.Total

                    }).FirstOrDefault();


                    return Request.CreateResponse(HttpStatusCode.OK, InvoiceData);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Error desconocido");
                }
                
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("downloadInvoice/{invoiceId}/{isPdf}")]
        public async Task<HttpResponseMessage> DownloadInvoiceByPos(
        int invoiceId,
        bool isPdf
)
        {
            var invoice = _CFDI_InvoiceRepository.FindBy(a => a.Id == invoiceId &&
                                                            a.Company.CompanySystemAlteration.POSType != 0 &&
                                                            a.InvoiceStatusId_FK != 8 &&
                                                            a.InvoiceStatusId_FK != 9 &&
                                                            a.SA_POSInvoice.Any()// filtrar por tipo de venta ecommerce
                                                            )

                                               .AsNoTracking()
                                               .FirstOrDefault();
            try
            {



                if (invoice == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        "El POS no tiene factura asociada"
                    );

                string Key = _APIKeyRepository.FindBy(a => a.Description == "Ecommerce-ERP-Facturacion" && a.Active)
                                  .Select(a => a.Key)
                                  .FirstOrDefault();

                if(string.IsNullOrEmpty(Key))
                    throw new Exception("Key no encontrado");

                string erpWebSite = ConfigurationManager.AppSettings["ERP_WEB_SITE"];

                if (string.IsNullOrWhiteSpace(erpWebSite))
                    throw new Exception("ERP_WEB_SITE no configurado");


                string PrefixInvoice = invoice.Company.CompanyStartFolio.PrefixInvoice;

                byte[] pdfBytes = await GetInvoiceFilesFromWeb(invoice.Id, erpWebSite, isPdf, Key);

                if (pdfBytes == null || pdfBytes.Length == 0)
                    return Request.CreateResponse(
                        HttpStatusCode.InternalServerError,
                        "No se pudieron obtener los archivos de la factura"
                    );

                var fileResponse = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(pdfBytes)
                };

                if (isPdf)
                {
                    fileResponse.Content.Headers.ContentType =
                        new MediaTypeHeaderValue("application/pdf");

                    fileResponse.Content.Headers.ContentDisposition =
                        new ContentDispositionHeaderValue("attachment")
                        {
                            FileName = $"{PrefixInvoice}{invoice.Folio}.pdf"
                        };

                }
                else
                {
                    fileResponse.Content.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
                    fileResponse.Content.Headers.ContentDisposition =
                        new ContentDispositionHeaderValue("attachment")
                        {
                            FileName = $"{PrefixInvoice}{invoice.Folio}.xml"
                        };
                }
                return fileResponse;
            }
            catch (Exception e)
            {
                return Request.CreateResponse(
                    HttpStatusCode.InternalServerError,
                    "Error al descargar la factura"
                );
            }
        }



        // GET CATALOGOS 
        [HttpGet]
        [Route("getUsoCFDI")]
        public HttpResponseMessage UsoUsoCFDI()
        {
            try
            {
                var usoCFDI = _IComboBox.GetUsoCFDI(true)
                                        .Select(x => new OptionDTO
                                        {
                                            Id = int.Parse(x.Value),
                                            Text = x.Text
                                        })
                                        .ToList();

                return Request.CreateResponse(HttpStatusCode.OK, usoCFDI);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(
                    HttpStatusCode.InternalServerError,
                    Resource.AnUnexpectedError
                );
            }
        }

        [HttpGet]
        [Route("getTaxRegime")]
        public HttpResponseMessage TaxRegime()
        {
            try
            {
                var usoCFDI = _IComboBox.GetSatTaxRegime(true)
                                        .Select(x => new OptionDTO
                                        {
                                            Id = int.Parse(x.Value),
                                            Text = x.Text
                                        })
                                        .ToList();

                return Request.CreateResponse(HttpStatusCode.OK, usoCFDI);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(
                    HttpStatusCode.InternalServerError,
                    Resource.AnUnexpectedError
                );
            }
        }


        [HttpPost]
        [Route("getRfcData")]
        public HttpResponseMessage RfcData(string rfc)
        {
            try
            {
                var data = _CustomerRepository.GetSingle(x =>
                    x.RFC == rfc &&
                    x.Cat_CompanyId_FK == 1
                );

                var response = new CustomerVM();

                if (data != null)
                {
                    response.CustomerId = data.Id;
                    response.RFC = data.RFC;
                    response.NameCustomer = data.CustomerBillTo?.LegalName;
                    response.UsoCFDI = data.Cat_SAT_UseCFDIId_FK;
                    response.TaxRegime = data.SAT_TaxRegime_FK;
                    response.PostalCode = data.CustomerBillTo?.PostalCode;
                    response.Email = data.Email;
                }
                else
                {
                    response.RFC = rfc;
                }

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception)
            {
                return Request.CreateResponse(
                    HttpStatusCode.InternalServerError,
                    "Ocurrió un error inesperado."
                );
            }
        }
   

        [HttpPost]
        [Route("findInvoicesByCustomer")]
        public HttpResponseMessage InvoicesByYMRE(InvoicesByYMREVM vm)
        {
            if (!ModelState.IsValid)
            {
                return Request.CreateResponse(
                    HttpStatusCode.BadRequest,
                    ModelState
                );
            }
            try
            {
                var DataCustomer = _CustomerRepository.GetSingle(x => x.RFC == vm.RFC && x.Email == vm.Email && 
                x.Cat_CompanyId_FK == 1);

                if (DataCustomer == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Cliente no encontrado");

                var startDate = new DateTime(vm.Year, vm.Month, 1);
                var endDate = startDate.AddMonths(1);

                var dataInvoice = _CFDI_InvoiceRepository
                                .FindBy(x =>
                                            x.Customer.RFC == DataCustomer.RFC &&
                                            x.Created_Date >= startDate &&
                                            x.Created_Date < endDate
                                        )
                                        .AsNoTracking()
                                        .Select(x => new
                                        {
                                            InvoiceId = x.Id,
                                            x.Folio,
                                            x.UUID,
                                            x.Created_Date,
                                            x.Total
                                        })
                                        .ToList();
                if (dataInvoice.Count==0)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No se encontraron datos de facturas");


                return Request.CreateResponse(HttpStatusCode.OK, dataInvoice);

            }
            catch (Exception)
            {

                return Request.CreateResponse(
                   HttpStatusCode.InternalServerError,
                   "Ocurrió un error inesperado."
               );
            }
        }

        [NonAction]
        private void UpdateProspectApi(
        Customer c,
        ProspectVM VM,
        int UserId,
        bool Create,
        int CompanyId,
        bool isProspect)
        {
            c.Name = VM.Name?.ToUpper();
            c.RFC = VM.RFC ?? (VM.CustomerBillTo?.RFC == null ? "XEXX010101000" : VM.CustomerBillTo.RFC);
            c.RFC = c.RFC?.Trim();

            c.Street = VM.Street;
            c.OutdoorNumber = VM.OutdoorNumber;
            c.InteriorNumber = VM.InteriorNumber;
            c.ReferenceStreet = VM.ReferenceStreet;
            c.Colony = VM.Colony;
            c.PostalCode = VM.PostalCode?.Trim();
            c.PhoneNumber = VM.PhoneNumber?.Trim();
            c.Contact_Name = VM.Name?.ToUpper();
            c.Email = VM.Email?.Trim();

            c.Foreign = VM.Foreign ?? false;

            c.Cat_SAT_PaymentMethodId_FK = VM.Cat_SAT_PaymentMethodId;
            c.Cat_SAT_WayToPayId_FK = VM.Cat_SAT_WayToPayId;
            c.Cat_SAT_UseCFDIId_FK = VM.Cat_SAT_UseCFDIId;
            c.SAT_TaxRegime_FK = VM.SAT_TaxRegimeId;

            c.TypeCustomer = isProspect ? TypeCustomer.Prospect : TypeCustomer.Contact;
            c.Mayoreo = VM.ProspectToCustomer;

            if (VM.ProspectToCustomer)
                c.Suspended = false;

            if (Create)
            {
                c.Suspended = true;
                c.Code = _CustomerRepository.NextCode(CompanyId, true).ToString();
                c.Created_User = UserId;
                c.Created_Date = DateTime.Now;
                c.Cat_CompanyId_FK = CompanyId;
                c.ProspectBelongsBranchId_FK = VM.BranchId;
            }
            else
            {
                c.Modified_User = UserId;
                c.Modified_Date = DateTime.Now;
            }

            // =========================
            // BILL TO
            // =========================
            if (VM.CustomerBillTo != null)
            {
                if (c.CustomerBillTo == null)
                {
                    c.CustomerBillTo = new CustomerBillTo
                    {
                        Created_Date = DateTime.Now,
                        Created_User = UserId
                    };
                }

                c.CustomerBillTo.LegalName = VM.CustomerBillTo?.LegalName?.ToUpper()?.Trim();
                c.CustomerBillTo.Cat_CityId_FK = VM.CustomerBillTo?.Cat_CityId;
                c.CustomerBillTo.Street = VM.CustomerBillTo?.Street;
                c.CustomerBillTo.OutdoorNumber = VM.CustomerBillTo?.OutdoorNumber;
                c.CustomerBillTo.InteriorNumber = VM.CustomerBillTo?.InteriorNumber;
                c.CustomerBillTo.ReferenceStreet = VM.CustomerBillTo?.ReferenceStreet;
                c.CustomerBillTo.Colony = VM.CustomerBillTo?.Colony;
                c.CustomerBillTo.PostalCode = VM.CustomerBillTo?.PostalCode;

                c.CustomerBillTo.Modified_User = UserId;
                c.CustomerBillTo.Modified_Date = DateTime.Now;
            }
        }

        private bool EsRfcGenerico(string rfc)
        {
            if (string.IsNullOrWhiteSpace(rfc))
                return false;

            rfc = rfc.Trim().ToUpper();

            return rfc == "XAXX010101000" || rfc == "XEXX010101000";
        }



        private int NewInvoice(int posId, int companyId, int userId, bool isProduction)
        {
            int newInvoiceId = 0;
            try
            {
                var pos = _SA_POSRepository.GetSingle(x =>
                    x.Id == posId &&
                    x.Cat_CompanyId_FK == companyId &&
                    x.RequireInvoice &&
                    !x.Invoiced);

                if (pos == null)
                    return newInvoiceId;

                if (pos.Warehouse?.ValueTaxes == null)
                {
                    pos.ErrorInvoiced = true;
                    pos.ErrorInvoiceDescription =
                        "Almacen no tiene asignado tasa de IVA, favor de contactar a administracion";

                    _SA_POSRepository.Edit(pos);
                    _unitOfWork.Commit();
                    return newInvoiceId;
                }

                ResponseStamped responseStamp = new ResponseStamped();
          

                decimal impuestoIva = pos.Warehouse.ValueTaxes.Value;

              
                var company = _CompanyRepository.GetSingle(x => x.Id == companyId);

                var cfdiVersion =
                    company?.CompanySystemAlteration?.CurrentCfdiVersion
                    ?? Model.System.enums.CfdiVersion.cfdi_40;

                InvoiceVM cfdiVM = new InvoiceVM
                {
                    CustomerId = pos.Cat_ProspectId_FK,
                    Cat_CurrencyId = 1,
                    ExchangeRate = 1,
                    Retention = false,
                    Discount = false,
                    ZeroRate = false,
                    Cat_SAT_UseCFDIId = pos.Prospect.Cat_SAT_UseCFDIId_FK,
                    Cat_SAT_WayToPayId = pos.Prospect.Cat_SAT_WayToPayId_FK,
                    Cat_SAT_PaymentMethodId = pos.Prospect.Cat_SAT_PaymentMethodId_FK,
                    IVA = impuestoIva,
                    WithIVA = true,
                    CfdiVersion = cfdiVersion
                };

                int folio =_CFDI_InvoiceRepository.NextFolio(_CompanyStartFolioRepository, 1);


                cfdiVM.Folio = folio;

                List<InvoiceItemVM> items = new List<InvoiceItemVM>();

                using (TransactionScope scope = new TransactionScope(
                    TransactionScopeOption.RequiresNew,
                    new TimeSpan(0, 5, 0)))
                {
                    foreach (var item in pos.SA_POSItems)
                    {
                        items.Add(new InvoiceItemVM
                        {
                            PosItemId = item.Id,
                            QuantityToBeSupplied = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            AverageCost = item.UnitPrice,
                            ArticleId = item.Cat_ItemId_FK,
                            Importe = item.Total,
                            Impuesto = 0,
                            IVA = impuestoIva
                        });
                    }

                    cfdiVM.Lst_items = items;

                    CFDI_Invoice newInvoice = new CFDI_Invoice();
                    NewInvoicePOS(newInvoice,cfdiVM, userId, companyId);
                    newInvoice.InvoiceStatusId_FK = 5;

                    var valueTaxes = pos.Warehouse.ValueTaxes;

                    foreach (var invItem in newInvoice.CFDI_InvoiceItem)
                    {
                        invItem.CFDI_InvoiceItemTaxes.Add(
                            new CFDI_InvoiceItemTaxes
                            {
                                ValueTaxesId_FK = pos.Warehouse.ValueTaxesId_Fk.Value,
                                Value = valueTaxes.Value,
                                Percentage = valueTaxes.Percentage,
                                Iva = valueTaxes.Iva,
                                IvaValue = valueTaxes.IvaValue,
                                Created_Date = DateTime.Now,
                                Created_User = userId,
                                Total = 0,
                                IvaTotal = 0
                            });
                    }

                    _CFDI_InvoiceRepository.Add(newInvoice);
                    _unitOfWork.Commit();

                    responseStamp =
                        _IStampedServices.StampedInvoice(newInvoice.Id, isProduction);

                    if (!responseStamp.Error)
                    {
                        newInvoiceId = newInvoice.Id;
                        scope.Complete();
                    }
                }

                if (newInvoiceId>0)
                {


                    SA_POSInvoice NewPosInvoice = new SA_POSInvoice()
                    {
                        SA_POSId_FK = posId,
                        InvoiceId_FK = newInvoiceId,
                        Created_Date = DateTime.Now,
                        Created_User = 1,
                    };

                    pos.Invoiced = true;
                    pos.ErrorInvoiced = false;
                    pos.ErrorInvoiceDescription = "";

                    _SA_POSRepository.Edit(pos);
                    _SA_POSInvoiceRepository.Add(NewPosInvoice);

                    _unitOfWork.Commit();

            
                    var invoice = _CFDI_InvoiceRepository
                        .GetSingle(x => x.Id == newInvoiceId);

                    if (invoice != null)
                    {
                        string pathSystem =
                            _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                        string pathXml = Path.Combine(
                            pathSystem,
                            invoice.Cat_CompanyId_FK.ToString(),
                            "Ingreso",
                            invoice.Folio.ToString(),
                            $"{invoice.Folio}_Timbrado.xml"
                        );

                        string uuid =
                            new XMlToClassCFDI(invoice.CurrentCfdiVersion, pathXml)
                            .Get_UUID();

                        if (!string.IsNullOrEmpty(uuid))
                        {
                            invoice.UUID = uuid;
                            _unitOfWork.Commit();
                        }
                    }

                    _IPolicyService.CreatePolicy(100, newInvoiceId, companyId);
                }
                else
                {
                    pos.ErrorInvoiced = true;
                    pos.ErrorInvoiceDescription = responseStamp.Msj;

                    _SA_POSRepository.Edit(pos);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex)
            {
                var posError = _SA_POSRepository.GetSingle(x => x.Id == posId);

                if (posError != null)
                {
                    posError.ErrorInvoiced = true;
                    posError.ErrorInvoiceDescription = ex.Message;

                    _SA_POSRepository.Edit(posError);
                    _unitOfWork.Commit();
                }
            }

            return newInvoiceId;
        }

        private void NewInvoicePOS(CFDI_Invoice C, InvoiceVM vm, int UserId, int CompanyId, bool FromInvoiceDayly = false)
        {
            C.CurrentCfdiVersion = vm.CfdiVersion.Value;
            C.Cat_CompanyId_FK = CompanyId;
            C.IVA = vm.IVA ?? 0;
            C.Folio = vm.Folio.Value;
            C.Cat_CustomerId_FK = vm.CustomerId.Value;
            C.Cat_CurrencyId_FK = vm.Cat_CurrencyId.Value;
            C.ExchangeRate = vm.ExchangeRate ?? 1;
            C.Observations = vm.Observations;
            C.Cat_SAT_TypeRelationId_FK = 6;//Factura generada por los traslados previos
            C.Cat_SAT_TypeDocumentId_FK = 1;///Ingreso
            C.InvoiceStatusId_FK = 1;//Creado
            C.Cat_TypeInvoiceId_FK = 1;//Factura de ingreso

            C.LastMonthExchangeRate = C.ExchangeRate;
            C.PurchaseOrder = vm.PurchaseOrder;
            C.Cat_CustomerShipToId_FK = vm.ShipTo;

            C.Cat_PaymentTermsId_FK = vm.Cat_PaymentTermsId; //hay que quitar 
            C.Cat_SAT_UseCFDIId_FK = vm.Cat_SAT_UseCFDIId.Value;
            C.Cat_SAT_WayToPayId_FK = vm.Cat_SAT_WayToPayId.Value;
            C.Cat_SAT_PaymentMethodId_FK = vm.Cat_SAT_PaymentMethodId.Value;


            C.StartDateForCreditDays = vm.StartDateForCreditDays;
            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.WHS_WarehouseId_FK = vm.WarehouseId;

            decimal RetentionRate = 0;

            if (vm.Retention == true && !vm.ZeroRate == true)
            {
                C.Retention = vm.Retention;
                C.Cat_ValueTaxesId_FK = vm.ValueTaxesId.Value;
                C.RetentionRate = vm.RetentionRate;

                RetentionRate = vm.RetentionRate.Value / 100;
            }

            decimal RetentionRateLocal = 0;
            if (vm.RetentionLocal == true && !vm.ZeroRate == true)
            {
                C.Retention_Local = vm.RetentionLocal;
                C.Cat_ValueTaxes_RL_Id_FK = vm.ValueTaxes_RL_Id.Value;
                C.RetentionRate_Local = vm.Retention_local_Rate;

                RetentionRateLocal = vm.Retention_local_Rate.Value / 100;
            }


            if (vm.Discount)
                C.DiscountRate = vm.DiscountRate;

            C.ThisInvoiceHasAnyTransferInvoice = vm.AddCfDI_Transfer;


            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();

            if (FromInvoiceDayly)
            {
                ICollection<Model.SA_POSInvoice> InvoicePOS = new List<SA_POSInvoice>();
                foreach (var itemPos in vm.Lst_PosItems)
                {
                    foreach (var item in itemPos.Items)
                    {
                        var _Item = new CFDI_InvoiceItem()
                        {
                            Quantity = item.QuantityToBeSupplied.Value,
                            //Pil_PickingItemId_FK = item.Id,
                            //SA_SaleItemId_FK = item.SA_SaleItemId_FK,
                            SA_POSItemId_FK = item.PosItemId,
                            UnitPrice = item.UnitPrice.Value,
                            AverageCost = 0,// item.AverageCost.Value,
                            Cat_ArticleId_FK = item.ArticleId.Value,
                            Amount = item.Importe.Value,
                            IVA = item.Impuesto.Value,
                            Observations = item.Observation,
                            Created_User = UserId,
                            Created_Date = DateTime.Now,
                            ZeroRate = vm.ZeroRate ?? false,
                            // Discount = (vm.Discount ? ((vm.DiscountRate.Value * item.Importe) / 100) : null),

                        };


                        if (!item.Inventory && vm.RetentionLocal)
                        {
                            _Item.RetentionLocalAmount = RetentionRateLocal * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));
                        }

                        if (vm.Discount)
                        {
                            if (vm.DiscountRate != null)
                            {
                                _Item.Discount = ((vm.DiscountRate.Value * item.Importe) / 100);
                            }
                            else
                            {
                                if (item.Discount)
                                    _Item.Discount = item.DiscountValue;
                            }
                        }



                        _Item.RetentionAmount = RetentionRate * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));

                        items.Add(_Item);
                    }

                    InvoicePOS.Add(new SA_POSInvoice()
                    {
                        SA_POSId_FK = itemPos.OperationToInvoiceId.Value,
                        InvoiceId_FK = C.Id,
                        Created_Date = DateTime.Now,
                        Created_User = UserId,

                    });
                }
                C.SA_POSInvoice = InvoicePOS;

            }
            else
            {
                foreach (var item in vm.Lst_items)
                {

                    var _Item = new CFDI_InvoiceItem()
                    {
                        Quantity = item.QuantityToBeSupplied.Value,
                        Pil_PickingItemId_FK = item.Id,
                        SA_SaleItemId_FK = item.SA_SaleItemId_FK,
                        SA_POSItemId_FK = item.PosItemId,
                        UnitPrice = item.UnitPrice.Value,
                        AverageCost = item.AverageCost.Value,
                        Cat_ArticleId_FK = item.ArticleId.Value,
                        Amount = item.Importe.Value,
                        IVA = item.Impuesto.Value,
                        Observations = item.Observation,
                        Created_User = UserId,
                        Created_Date = DateTime.Now,
                        ZeroRate = vm.ZeroRate.Value,
                        Discount = (vm.Discount ? ((vm.DiscountRate.Value * item.Importe) / 100) : null),



                    };

                    if (!item.Inventory && vm.RetentionLocal)
                    {
                        _Item.RetentionLocalAmount = RetentionRateLocal * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));
                    }
                    _Item.RetentionAmount = RetentionRate * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));

                    items.Add(_Item);


                }
            }



            C.CFDI_InvoiceItem = items;
            C.ZeroRate = vm.ZeroRate.Value;

            var Subtotal = C.CFDI_InvoiceItem.Select(a => a.Amount).Sum();

            if (vm.Discount)
            {




                //var DisacountValue = (vm.DiscountRate * Subtotal) / 100;
                C.DiscountAmount = items.Sum(a => a.Discount); //DisacountValue;
                Subtotal -= C.DiscountAmount.Value;
            }

            if (vm.Foreign == true || vm.ZeroRate == true)
            {
                C.SubTotal = Subtotal;
                C.Total = Subtotal;
                C.ToPay = Subtotal;
                C.IVA = 0;
            }
            else
            {
                C.SubTotal = Subtotal;

                decimal IVA = Subtotal * C.IVA / 100;
                C.RetentionAmount = C.CFDI_InvoiceItem.Select(a => a.RetentionAmount).DefaultIfEmpty(0).Sum();
                C.Total = Subtotal + IVA - C.RetentionAmount.Value;
                C.ToPay = C.Total;
            }

            C.ImmediateTaxCancellation = false;
            C.FromPortalC = false;
            C.InvoiceTaxSummary = vm.PDFInvoiceTaxDetail;


        }

        private async Task<byte[]> GetInvoiceFilesFromWeb(int invoiceId, string url_ERp_web, bool donwloadPdf, string Key)
        {
          


            url_ERp_web = url_ERp_web.TrimEnd('/') + "/";

            string urlToDownloadFiles =
                $"{url_ERp_web}Sales/Invoices/GetfilesInvoiceInternal?invoiceId={invoiceId}&&donwloadPdf={donwloadPdf}";
            byte[] PDF;
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("X-API-Key", Key);
                var response = await client.GetAsync(urlToDownloadFiles);

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {

                    throw new Exception(
                        $"ERP ERROR {(int)response.StatusCode}: {content}"
                    );
                }

                 PDF = await response.Content.ReadAsByteArrayAsync();
            }
            return PDF;
        }


    }
}