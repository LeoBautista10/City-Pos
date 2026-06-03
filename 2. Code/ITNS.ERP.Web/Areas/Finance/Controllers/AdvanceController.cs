using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.ViewModels.Invoice;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Transactions;
using System.Web.Mvc;


namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class AdvanceController : BaseController
    {
        #region Properties 
        private Dictionary<string, string> Errors;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItemRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceRelation> _CFDI_InvoiceRelationRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _IComboBox;

        #endregion

        #region Constructor 
        public AdvanceController(
            IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> CFDI_InvoiceItemRepository
            , IEntityBaseRepository<CFDI_InvoiceRelation> CFDI_InvoiceRelationRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IComboBox IComboBox
            , PolicyService IPolicyService
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _CFDI_InvoiceItemRepository = CFDI_InvoiceItemRepository;
            _CFDI_InvoiceRelationRepository = CFDI_InvoiceRelationRepository;
            _CurrencyRepository = CurrencyRepository;
            _CompanyRepository = CompanyRepository;
            _ArticleRepository = ArticleRepository;
            _ParameterRepository = ParameterRepository;
            _CustomerRepository = CustomerRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _IComboBox = IComboBox;
            _IPolicyService = IPolicyService;
        }
        #endregion

        #region Actions
          
        public ActionResult SaveAssigned(InvoceAdvanceVM Com)
        { 
            try
            {
                StringBuilder errors;
                int NewCalcelId = 0;
                Comprobante comprobante = new Comprobante();
                Stamped timbre = new Stamped();
                CFDI_Invoice creditNoteReturn = new CFDI_Invoice();
                using (TransactionScope scope = new TransactionScope())
                {
                    CFDI_Invoice Advance = _CFDI_InvoiceRepository.GetAll().Where(w => w.Id == Com.AdvanceList).Include(i=> i.InvoiceRelationOR.Select(s=> s.Invoice_NC.CFDI_InvoiceItem)).FirstOrDefault();
                    CFDI_Invoice Invoice = _CFDI_InvoiceRepository.GetAll().Where(w => w.Id == Com.InvoiceList).FirstOrDefault();
                    decimal? use = Advance.InvoiceRelationOR.Where(w => w.Invoice_NC.InvoiceStatusId_FK != 9).Sum(s => s.Amount);
                    decimal Saldo =Advance.Total- use.Value;
                    if (Com.TotalA <= Saldo)
                    {
                        decimal AdvanceTotal = Com.TotalA;
                        decimal Subtotal = Com.TotalA;
                        decimal ResultIva = 0;
                        decimal ExchangeRate = Advance.Currency.ExchangeRate;
                        decimal IVA = 0;

                        if (!Advance.Customer.Foreign)
                        {
                            if (!Invoice.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1))
                            {
                                IVA = Invoice.IVA;
                                Subtotal = Tofixed._Tofixed(AdvanceTotal / (1 + (IVA / 100)),2);
                                ResultIva = AdvanceTotal - Subtotal;
                            }
                        }

                        int Folio = _CFDI_InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        int Cat_ArticleId_FK = _ArticleRepository.GetAll().Any(s => s.Code == "ACT")? _ArticleRepository.GetSingle(s => s.Code == "ACT").Id: _ArticleRepository.GetSingle(s => s.Code == "DES").Id;
                        CFDI_Invoice CFDIInvoice = new CFDI_Invoice();
                        CFDI_InvoiceItem CFDIInvoiceItem = new CFDI_InvoiceItem();

                        if (Invoice != null)
                        {
                            creditNoteReturn.NewCreditNoteReturnAdvance(Advance, CurrentUserId, Folio);
                            creditNoteReturn.IVA = Invoice.IVA;
                            creditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;
                            creditNoteReturn.SubTotal = Subtotal;
                            creditNoteReturn.Total = AdvanceTotal;
                            creditNoteReturn.Cat_SAT_WayToPayId_FK = 18; /*Advance.SAT_PaymentMethod.Code == "PPD" ? 20 : Advance.Cat_SAT_WayToPayId_FK;*/
                            creditNoteReturn.Cat_SAT_PaymentMethodId_FK = 1;
                            creditNoteReturn.ExchangeRate = ExchangeRate;
                            //creditNoteReturn.Cat_SAT_UseCFDIId_FK = Advance.Cat_SAT_UseCFDIId_FK ;
                            creditNoteReturn.CFDI_InvoiceItem.Add(new CFDI_InvoiceItem()
                            {
                                Quantity = 1,
                                Amount = Subtotal,
                                AverageCost = 1,
                                UnitPrice = Subtotal,
                                Observations = Advance.Observations,
                                Cat_ArticleId_FK = Cat_ArticleId_FK,
                                IVA = IVA,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            });
                            creditNoteReturn.Cat_CompanyId_FK = CurrentCompanyId;
                            creditNoteReturn.Cat_PaymentTermsId_FK = Advance.Cat_PaymentTermsId_FK;

                            CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation();
                            InvoiceRelation.InvoiceId_OR = Advance.Id;
                            InvoiceRelation.InvoiceId_AP = Invoice.Id;
                            InvoiceRelation.Created_Date = DateTime.Now;
                            InvoiceRelation.Created_User = CurrentUserId;
                            InvoiceRelation.Amount = AdvanceTotal;

                            creditNoteReturn.InvoiceRelationNC.Add(InvoiceRelation);
                            _CFDI_InvoiceRepository.Add(creditNoteReturn);

                            Invoice.ToPay = Invoice.ToPay - ((AdvanceTotal * ExchangeRate) / Invoice.Currency.ExchangeRate);
                            if (Invoice.ToPay < (decimal)0.06)
                                Invoice.InvoiceStatusId_FK = 5;
                            else
                                Invoice.InvoiceStatusId_FK = 6;

                            _CFDI_InvoiceRepository.Edit(Invoice);
                            _unitOfWork.Commit();

                            var PaqResul = SendInvoicePack(creditNoteReturn.Id, Invoice);

                            if (!PaqResul.Error)
                            {
                                NewCalcelId = creditNoteReturn.Id;
                            }
                            else
                                ModelState.AddModelError("", Resource.ThereWasAnErrorWhenBilling);


                            if (NewCalcelId > 0)
                            {
                                var Cancel = _CFDI_InvoiceRepository.FindBy(a => a.Id == NewCalcelId).FirstOrDefault();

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
                                        _CFDI_InvoiceRepository.Edit(Cancel);
                                        _unitOfWork.Commit();
                                    }

                                } 
                                _IPolicyService.CreatePolicy(201, creditNoteReturn.Id, CurrentCompanyId); 
                            }

                            if (!PaqResul.Error)
                            {
                                scope.Complete();
                            }
                            else
                                ModelState.AddModelError("", PaqResul.Msj);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("TotalA", Resource.TotalA);
                        Errors = new Dictionary<string, string>();
                        foreach (KeyValuePair<string, ModelState> state in ModelState)
                        {
                            if (state.Value.Errors.Count > 0)
                            {
                                errors = new StringBuilder();
                                foreach (ModelError err in state.Value.Errors)
                                {
                                    errors.AppendLine(err.ErrorMessage);
                                }
                                this.Errors.Add(state.Key, errors.ToString());
                            }
                        }
                        return Json(new { success = false,errors = Errors });
                    }
                }

            }
            catch(Exception e)
            {
                return Json(new { success = false });
            }

            return Json(new { success = true });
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
                var dataCreditNote = _CFDI_InvoiceRepository.GetSingle(a => a.Id == Id, 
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
                //data.DataReceptor.UsoCFDI = dataCreditNote.SAT_UseCFDI.Code;// "P01"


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

                        oConcepto.Importe = Tofixed._Tofixed(item.Amount, 2);   //oConcepto.Importe = 10m;
                        oConcepto.ClaveProdServ = item.Article.SAT_ProdServ_Key;
                        oConcepto.Cantidad = item.Quantity;//oConcepto.Cantidad = 1;
                        oConcepto.ClaveUnidad = item.Article.UnitOfMeasure.CodeSat;

                        oConcepto.Descripcion = item.Article.SAT_ProdServ_KeyDescription;//oConcepto.Descripcion = "Un misil para la guerra";
                        oConcepto.ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 2);//oConcepto.ValorUnitario = 10m;
                        //oConcepto.Descuento = 0.0m;

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _CFDI_InvoiceItemRepository.Edit(item);

                        decimal TasaCouta =(dataCreditNote.IVA/100);
                        if (dataCreditNote.ZeroRate || dataCreditNote.Customer.Foreign)
                            TasaCouta = 0.000000m;


                        //if (dataCreditNote.Customer.Foreign )
                        //{
                        if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR != null)
                        {
                            if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CustomerShipTo != null)
                            {
                                //if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CustomerShipTo.TypeOperationId != 1 )
                                //{

                                if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CustomerShipTo.TypeOperationId == 1)
                                    TasaCouta = 0.000000m;

                                List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                                ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                {
                                    Base = Tofixed._Tofixed(item.Amount, 2),
                                    TasaOCuota = TasaCouta,//0.160000m,
                                    TipoFactor = "Tasa",
                                    Impuesto = "002",
                                    Importe = Tofixed._Tofixed(Math.Round((item.Amount * TasaCouta), 2, MidpointRounding.ToEven), 2)
                                    //Importe = Tofixed._Tofixed((item.Amount * .16m), 2)
                                };

                                lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                                oConcepto.Impuestos = new ComprobanteConceptoImpuestos();
                                oConcepto.Impuestos.Traslados = lstImpuestosTrasladados.ToArray();
                                //}

                            }
                            else if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                            {
                                //if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale
                                //    .CustomerShipTo.TypeOperationId != 1)
                                //{

                                if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.CustomerShipTo.TypeOperationId == 1)
                                    TasaCouta = 0.000000m;

                                List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                                ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                {
                                    Base = Tofixed._Tofixed(item.Amount, 2),
                                    TasaOCuota = TasaCouta,//0.160000m,
                                    TipoFactor = "Tasa",
                                    Impuesto = "002",
                                    Importe = Tofixed._Tofixed((item.Amount * TasaCouta), 2)
                                };

                                lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                                oConcepto.Impuestos = new ComprobanteConceptoImpuestos();
                                oConcepto.Impuestos.Traslados = lstImpuestosTrasladados.ToArray();
                                //}
                            }
                        }
                        else
                        {
                            //if (!dataCreditNote.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1))
                            //{
                            if (dataCreditNote.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1))
                                TasaCouta = 0.000000m;

                            List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                            ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                            {
                                Base = Tofixed._Tofixed(item.Amount, 2),//oImpuestoTrasladado.Base = 9;
                                TasaOCuota = TasaCouta, //0.160000m,
                                TipoFactor = "Tasa",
                                Impuesto = "002",
                                Importe = Tofixed._Tofixed((item.Amount * TasaCouta), 2)//oImpuestoTrasladado.Importe = 1.44m;
                            };

                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                            oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                            {
                                Traslados = lstImpuestosTrasladados.ToArray()
                            };
                            //}
                        }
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

                    CodigoPostal = dataCreditNote.Company.PostalCode.ToString(),
                    TipoDeComprobante = "E",
                    MetodoPago = dataCreditNote.SAT_PaymentMethod.Code,//// "PUE";
                    CondicionesDePago = dataCreditNote.PaymentTerms?.Name
                };


                if (dataCreditNote.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataCreditNote.Currency.ExchangeRate));


                data.DataComprobante.CodigoPostal = dataCreditNote.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataCreditNote.Company.Prefix, "SO", dataCreditNote.Folio);
                data.DataComprobante.FormaPago =  dataCreditNote.SAT_WayToPay.Code;//CustomerRequest.Customer.WayToPay.Folio;
                data.DataComprobante.SubTotal = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                data.DataComprobante.Descuento = 0.0m;
                data.DataComprobante.Moneda = dataCreditNote.Currency.Code;

                data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;

                if (dataCreditNote.Customer.Foreign)
                    data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                else
                {
                    if (!dataCreditNote.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1))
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

                if (dataCreditNote.SubTotal < dataCreditNote.Total)
                {
                    foreach (var item in dataCreditNote.CFDI_InvoiceItem)
                    {
                        dataCreditNote.IVA = item.IVA;
                        item.IVA = Tofixed._Tofixed((item.Amount * (dataCreditNote.IVA/100)), 2);
                        _CFDI_InvoiceItemRepository.Edit(item);
                    }
                }
                _CFDI_InvoiceRepository.Edit(dataCreditNote);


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
        #endregion 
    }
}