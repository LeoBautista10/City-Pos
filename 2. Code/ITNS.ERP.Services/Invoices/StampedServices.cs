using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Stamped.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ITNS.ERP.Services.Stamped
{
    
    //Operation to expose
    #region Interfaces
    public interface IStampedServices
    {
        ResponseStamped StampInvoiceTraslate(int TrasladteId, int InvoiceOriginId,bool CurrentAppPruduction);
        ResponseStamped StampedInvoice(int InvoiceId, bool CurrentAppPruduction, List<string> UUidsRelacionados = null, string TipoRelacion = "");

        ResponseStamped StampedCreditNote(int CreditNoteId, bool CurrentAppPruduction);

        
    }
    #endregion
    
    public class StampedServices : IStampedServices
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<Model.CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<Model.CFDI_InvoiceItemTaxes> _InvoiceItemTaxesRepository;
        private readonly IEntityBaseRepository<Model.Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Model.Currency> _CurrencyRepository;
       
        protected readonly IUnitOfWork _unitOfWork;

        #endregion

        #region Constructor
        public StampedServices(
            IEntityBaseRepository<Model.CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<Model.CFDI_InvoiceItem> InvoiceItemRepository
            , IEntityBaseRepository<Model.CFDI_InvoiceItemTaxes> InvoiceItemTaxesRepository
            , IEntityBaseRepository<Model.Parameter> ParameterRepository
            , IEntityBaseRepository<Model.Currency> CurrencyRepository
           
            , IUnitOfWork unitOfWork
            ) {
            _unitOfWork = unitOfWork;
            _InvoiceRepository = InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _InvoiceItemTaxesRepository = InvoiceItemTaxesRepository;
            _ParameterRepository = ParameterRepository;
            _CurrencyRepository = CurrencyRepository;
        
        }



        #endregion

        #region Actions
        public ResponseStamped StampInvoiceTraslate(int TraslateId, int InvoiceOriginId, bool CurrentAppPruduction)
        {

            try
            {

                int Company = 0;
                //string FolioInvoice = "";
                RingingData data = new RingingData();
                var dataTranslate = _InvoiceRepository.GetSingle(
                                                                    a => a.Id == TraslateId,
                                                                    a => a.SAT_UseCFDI,
                                                                    a => a.Company,
                                                                    a => a.Customer,
                                                                    a => a.SAT_TypeRelation,
                                                                    a => a.SAT_TypeDocument,
                                                                    a => a.Currency,
                                                                    a => a.CFDI_InvoiceItem.Select(s => s.Article),
                                                                    a => a.Currency,
                                                                    a => a.CFDI_InvoiceTransferInformation.Seguros,
                                                                    a => a.CFDI_InvoiceTransferInformation.TiposFigura,
                                                                    a => a.CFDI_InvoiceTransferInformation.Remolques,
                                                                    a => a.CFDI_InvoiceTransferInformation.Remolques.SAT_CPorte_SubTipoRemolque,
                                                                    a => a.CFDI_InvoiceTransferInformation.AutoTransporte,
                                                                    a => a.CFDI_InvoiceTransferInformation.IdentificacionVehicular,
                                                                    a => a.CFDI_InvoiceTransferInformation.IdentificacionVehicular.SAT_CPorte_ConfiguracionVehicular
                                                                    );


                var InvoiceOrigin = _InvoiceRepository.GetSingle(a => a.Id == InvoiceOriginId,
                a => a.Customer,
                a => a.Customer.CustomerShipTo
                );

                if (dataTranslate == null || InvoiceOrigin == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataTranslate.Cat_CompanyId_FK;

                ///Facturas relacionadas
                ///
                data.CFDIRelacionados = new CFDIRelacionados();
                List<ComprobanteCfdiRelacionadosCfdiRelacionado> list = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();
                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                Stamped timbre = new Stamped();


                ComprobanteCfdiRelacionadosCfdiRelacionado cfdiRelacionado = new ComprobanteCfdiRelacionadosCfdiRelacionado
                {
                    UUID = InvoiceOrigin.UUID
                };
                list.Add(cfdiRelacionado);


                data.CFDIRelacionados.ListCFDIRelacionado = list;
                data.CFDIRelacionados.TipoRelacion = dataTranslate.SAT_TypeRelation.Code; ;// "03";

                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataTranslate.Company.RFC,
                    RegimenFiscal = "601",
                    RazonSocial = dataTranslate.Company.LegalName
                };

                //receptor
                data.DataReceptor = new DataReceptor
                {
                    //RFC = dataTranslate.Company.RFC,//dataTranslate.Customer.RFC,
                    RFC = dataTranslate.Customer.RFC,
                    RazonSocial = dataTranslate.Customer.Name,//dataTranslate.Company.LegalName,
                    UsoCFDI = InvoiceOrigin.CurrentCfdiVersion == Model.System.enums.CfdiVersion.cfdi_33 ? "P01" : "S01",
                    DomicioFIscal = dataTranslate.Customer.PostalCode,//dataTranslate.Company.PostalCode,
                    RegimenFiscalReceptor = dataTranslate.Customer.SAT_TaxRegime?.Code,
                };

                //XEXX010101000

                if (dataTranslate.Customer.Foreign)
                    data.DataReceptor.RFC = "XEXX010101000";

                if (dataTranslate.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);



                if (data.DataReceptor.RFC == "XAXX010101000" || data.DataReceptor.RFC == "XEXX010101000")
                    data.DataReceptor.DomicioFIscal = dataTranslate.Company.PostalCode;
                //concepto

                if (dataTranslate.CFDI_InvoiceItem != null)
                {
                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataTranslate.CFDI_InvoiceItem.AsParallel())
                    {
                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {

                            ValorUnitario = 0m,
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = decimal.Parse(item.Quantity.ToString("0.00")),
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            Importe = 0m,

                            Descripcion = item.Article.SAT_ProdServ_KeyDescription,

                        };
                        // oConcepto.Descuento = 0.00m;

                        lstConceptos.Add(oConcepto);
                    }

                    data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                }

                ///Comprobante
                ///
                data.DataComprobante = new DataComprobante
                {
                    //datos de comprobamte

                    CodigoPostal = dataTranslate.Company.PostalCode.ToString(),
                    TipoDeComprobante = dataTranslate.SAT_TypeDocument.Code,
                    Moneda = "XXX",
                };

                data.DataComprobante.CodigoPostal = dataTranslate.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataTranslate.Company.Prefix, "T", dataTranslate.Folio);
                data.DataComprobante.SubTotal = 0m;
                // data.DataComprobante.Descuento = 0.00m;
                data.DataComprobante.Moneda = dataTranslate.Currency.Code;
                data.DataComprobante.PurchaseOrder = dataTranslate.PurchaseOrder;

                data.DataComprobante.Total = 0m;


                #region Carta Porte
                if (dataTranslate.CFDI_InvoiceTransferInformation != null)
                {

                    data.DataReceptor.RFC = dataTranslate.Company.RFC;
                    data.DataReceptor.RegimenFiscalReceptor = "601";
                    data.DataReceptor.RazonSocial = dataTranslate.Company.LegalName;
                    data.DataReceptor.UsoCFDI = InvoiceOrigin.CurrentCfdiVersion == Model.System.enums.CfdiVersion.cfdi_33 ? "P01" : "S01";
                    data.DataReceptor.DomicioFIscal = dataTranslate.Company.PostalCode;//dataTranslate.Company.PostalCode,





                    data.CartaPorte = new CartaPorte
                    {
                        //data.CartaPorte.Ubicaciones;
                        TotalDistRec = 500.00m,
                        TotalDistRecSpecified = false,
                        TranspInternac = "No"//Sí || NO validar
                    };

                    #region Ubicacion

                    List<CartaPorteUbicacion> Lst_OrigenDestino = new List<CartaPorteUbicacion>
                {
                    new CartaPorteUbicacion()//Origen
                    {

                        FechaHoraSalidaLlegada = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                        Domicilio = new CartaPorteUbicacionDomicilio()
                        {
                            Calle=dataTranslate.Company.Street,
                            NumeroExterior=dataTranslate.Company.OutdoorNumber,
                            CodigoPostal = dataTranslate.Company.PostalCode.ToString(),
                            Municipio=dataTranslate.Company.City.SAT_Code,

                            Pais = dataTranslate.Company.City?.State?.Country?.Code,
                            Estado = dataTranslate.Company.City?.State.CustomCode,

                        },
                        TipoUbicacion = CartaPorteUbicacionTipoUbicacion.Origen,
                        IDUbicacion = "OR000001",
                        RFCRemitenteDestinatario = dataTranslate.Company.RFC,
                        NombreRemitenteDestinatario = dataTranslate.Company.LegalName,
                        
                        //DistanciaRecorrida=500m,


                    }
                };

                    var Destino = new CartaPorteUbicacion()//Destino
                    {
                        FechaHoraSalidaLlegada = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                        Domicilio = new CartaPorteUbicacionDomicilio()
                        {
                            Calle = InvoiceOrigin.CustomerShipTo.Street,
                            NumeroExterior = InvoiceOrigin.CustomerShipTo.OutdoorNumber,
                            CodigoPostal = InvoiceOrigin.CustomerShipTo.PostalCode.ToString(),
                            Municipio = InvoiceOrigin.CustomerShipTo.City.SAT_Code,
                            Pais = InvoiceOrigin.CustomerShipTo.City?.State?.Country?.Code,
                            Estado = InvoiceOrigin.CustomerShipTo.City?.State.CustomCode,

                        },
                        TipoUbicacion = CartaPorteUbicacionTipoUbicacion.Destino,
                        IDUbicacion = "DE000001",
                        RFCRemitenteDestinatario = (dataTranslate.Customer.Foreign ? "XEXX010101000" : dataTranslate.Customer.RFC),
                        NombreRemitenteDestinatario = dataTranslate.Customer.Name,
                        DistanciaRecorrida = dataTranslate.CFDI_InvoiceTransferInformation.DistanciaRecorrida ?? 0,
                        DistanciaRecorridaSpecified = true,
                    };
                    if (Destino.RFCRemitenteDestinatario == "XEXX010101000")
                    {

                        Destino.NumRegIdTrib = dataTranslate?.Customer.RFC; //origin?.CustomerShipTo?.TAxId;
                        Destino.NumEstacionSpecified = !string.IsNullOrEmpty(Destino.NumRegIdTrib);
                        if (Destino.NumEstacionSpecified)
                        {
                            Destino.ResidenciaFiscal = dataTranslate.Customer.CustomerBillTo.City?.State?.Country.Code;//origin.CustomerShipTo.City?.State?.Country?.Code;
                            Destino.ResidenciaFiscalSpecified = true;
                        }
                    }

                    Lst_OrigenDestino.Add(Destino);

                    data.CartaPorte.Ubicaciones = Lst_OrigenDestino.ToArray();

                    #endregion

                    #region Mercancias
                    List<CartaPorteMercanciasMercancia> Lst_mercancias = new List<CartaPorteMercanciasMercancia>();

                    foreach (var item in InvoiceOrigin.CFDI_InvoiceItem)
                    {
                        CartaPorteMercanciasMercancia cartaPorteMercancias = new CartaPorteMercanciasMercancia()
                        {
                            BienesTransp = item.Article.SAT_ProdServ_Key,
                            Descripcion = string.Format("{0}", item.Article.SAT_ProdServ_KeyDescription),
                            Cantidad = item.Amount,
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            PesoEnKg = item.Amount, ///Revisar como se usuara para irg
                            //MaterialPeligroso = 0,//CartaPorteMercanciasMercanciaMaterialPeligroso.No,
                            //MaterialPeligrosoSpecified=true,

                            //Embalaje = "",   
                        };



                        List<CartaPorteMercanciasMercanciaCantidadTransporta> _CartaPorteMercanciasMercanciaCantidadTransporta
                               = new List<CartaPorteMercanciasMercanciaCantidadTransporta>
                               {
                               new CartaPorteMercanciasMercanciaCantidadTransporta()
                               {

                                   Cantidad = item.Amount,
                                   IDOrigen = "OR000001",
                                   IDDestino = "DE000001"
                               }
                               };

                        cartaPorteMercancias.CantidadTransporta = _CartaPorteMercanciasMercanciaCantidadTransporta.ToArray();

                        Lst_mercancias.Add(cartaPorteMercancias);
                    }
                    decimal peso = Lst_mercancias.Sum(a => a.PesoEnKg);
                    data.CartaPorte.Mercancias = new CartaPorteMercancias
                    {
                        PesoBrutoTotal = peso,
                        UnidadPeso = "KGM",
                        NumTotalMercancias = Lst_mercancias.Count(),
                        Mercancia = Lst_mercancias.ToArray()
                    };


                    #endregion

                    var CartaPorteData = dataTranslate.CFDI_InvoiceTransferInformation;

                    #region AutoTransporte

                    string NumPermisoSCT = CartaPorteData.AutoTransporte.NumPermiso;

                    if (string.IsNullOrEmpty(CartaPorteData.AutoTransporte.NumPermiso))
                        NumPermisoSCT = "Permiso no contemplado en el catálogo";
                    CartaPorteMercanciasAutotransporte AutoTransporte = new CartaPorteMercanciasAutotransporte
                    {
                        PermSCT = CartaPorteData.AutoTransporte.SAT_CPorte_TipoPermiso.Code,//"TPAF01",
                        NumPermisoSCT = NumPermisoSCT//"0X2XTXZ0X5X0X3X2X1X0"
                        ,
                    };

                    ///-------------------------------------------------------------
                    ///##############Datos del vehiculo############################
                    ///-------------------------------------------------------------

                    if (CartaPorteData.IdentificacionVehicular != null)
                    {
                        CartaPorteMercanciasAutotransporteIdentificacionVehicular identificacionvehicular = new CartaPorteMercanciasAutotransporteIdentificacionVehicular
                        {
                            ConfigVehicular = CartaPorteData.IdentificacionVehicular.SAT_CPorte_ConfiguracionVehicular.Code,
                            PlacaVM = CartaPorteData.IdentificacionVehicular.Placa,// "501&&",///En este campo se deberá registrar la 
                                                                                   //placa del vehículo en el que se realiza el traslado de bienes y / o
                                                                                   //mercancías, se deben registrar solo los caracteres alfanuméricos, sin guiones y espacios
                                                                                   //data.CartaPorte.Mercancias.Autotransporte
                            AnioModeloVM = CartaPorteData.IdentificacionVehicular.AnioModelo,

                        };

                        AutoTransporte.IdentificacionVehicular = identificacionvehicular;
                    }

                    ///-------------------------------------------------------------
                    ///##############Datos del seguro############################
                    ///-------------------------------------------------------------

                    if (CartaPorteData.Seguros != null)
                    {

                        CartaPorteMercanciasAutotransporteSeguros seguro = new CartaPorteMercanciasAutotransporteSeguros
                        {
                            AseguraCarga = CartaPorteData.Seguros.AseguraCarga,// "SW Seguros",
                            AseguraRespCivil = CartaPorteData.Seguros.AseguraRespCivil,// "SW Seguros",
                            PolizaRespCivil = CartaPorteData.Seguros.PolizaRespCivil,// "123456789",
                                                                                     //AseguraMedAmbiente = CartaPorteData.Seguros,
                                                                                     //PolizaMedAmbiente = "",
                            PolizaCarga = CartaPorteData.Seguros.PolizaCarga,
                            PrimaSeguroSpecified = (CartaPorteData.Seguros.PrimaSeguro != null && CartaPorteData.Seguros.PrimaSeguro > 0),



                        };
                        seguro.PrimaSeguro = (seguro.PrimaSeguroSpecified ? CartaPorteData.Seguros.PrimaSeguro.Value : 0);

                        AutoTransporte.Seguros = seguro;
                    }

                    ////////if (CartaPorteData.Remolques != null)
                    ////////{
                    ////////    List<CartaPorteMercanciasAutotransporteRemolque> remolques = new List<CartaPorteMercanciasAutotransporteRemolque>();

                    ////////    CartaPorteMercanciasAutotransporteRemolque remolque = new CartaPorteMercanciasAutotransporteRemolque()
                    ////////    {
                    ////////        Placa = CartaPorteData.Remolques.Placa,
                    ////////        SubTipoRem = CartaPorteData.Remolques.SAT_CPorte_SubTipoRemolque.Code,
                    ////////    };

                    ////////    remolques.Add(remolque);



                    ////////    AutoTransporte.Remolques = remolques.ToArray();
                    ////////}





                    data.CartaPorte.Mercancias.Autotransporte = AutoTransporte;
                    #endregion

                    #region Figura Transporte


                    List<CartaPorteTiposFigura> Lst_CartaPorteTiposFiguraPartesTransporte = new List<CartaPorteTiposFigura>
                {
                    new CartaPorteTiposFigura()
                    {
                        TipoFigura = CartaPorteData.TiposFigura.SAT_CPorte_TiposFigura.Code,//"01",
                        RFCFigura = CartaPorteData.TiposFigura.RFCFigura,//"CUMP391215F4A",
                        NumLicencia = CartaPorteData.TiposFigura.NumeroLiciencia,//"000004",
                        NombreFigura=CartaPorteData.TiposFigura.NombreFigura,//"juanito Perez", 
                        
                        Domicilio=new CartaPorteTiposFiguraDomicilio()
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

                    data.CartaPorte.FiguraTransporte = Lst_CartaPorteTiposFiguraPartesTransporte.ToArray();
                    data.CartaPorte.TotalDistRec = data.CartaPorte.Ubicaciones.Where(a => a.DistanciaRecorridaSpecified == true).Sum(a => a.DistanciaRecorrida);
                    data.CartaPorte.TotalDistRecSpecified = true;
                    #endregion
                }
                #endregion


                string Patxml1 = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                Stamped timbre1 = new Stamped();

                string PassSAT = dataTranslate.Company.PasswordSAT;
                string PathCER = dataTranslate.Cat_CompanyId_FK + @"\" + dataTranslate.Company.FileName_Cer;
                string PathKEY = dataTranslate.Cat_CompanyId_FK + @"\" + dataTranslate.Company.FileName_Key;

                string UserPAQ = "";
                string PassPaq = "";
                Model.System.enums.PacTimbrado _PacTimbrado = Model.System.enums.PacTimbrado.SolucionFactible;



                if (dataTranslate.Company.ConfigPACS.Any(a => a.PACId == dataTranslate.Company.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = dataTranslate.Company.ConfigPACS.Where(a => a.PACId == dataTranslate.Company.CompanySystemAlteration.CurrentPAC).FirstOrDefault();
                    _PacTimbrado = dataTranslate.Company.CompanySystemAlteration.CurrentPAC;

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    _PacTimbrado = Model.System.enums.PacTimbrado.FacturaCenter;
                    UserPAQ = dataTranslate.Company.UserNamePac;
                    PassPaq = dataTranslate.Company.UserPasswordPac;

                }
                //}



                Stamped stamped = new Stamped();



                return stamped.NewStamped(
                    data,
                    Patxml,
                    Company,
                    dataTranslate.Folio.ToString(),
                    UserPAQ,
                    PassPaq,
                    PassSAT,
                    PathCER,
                    PathKEY,
                    CurrentAppPruduction,
                    dataTranslate.Company.CompanySystemAlteration.CurrentCfdiVersion,
                   _PacTimbrado
                    );


            }

            catch (Exception e)
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }

        }

        public ResponseStamped StampedInvoice(int InvoiceId, bool CurrentAppPruduction, List<string> UUidsRelacionados = null, string TipoRelacion = "")
        {
            try
            {
                var dataInvoiceLocal = _InvoiceRepository.GetSingle(
                 a => a.Id == InvoiceId
                 , a => a.SAT_WayToPay
                 , a => a.SAT_PaymentMethod
                 , a => a.Company
                 , a => a.CFDI_InvoiceItem
                 , a => a.SAT_UseCFDI
                 , a => a.SAT_UseCFDI
                 , a => a.CFDI_InvoiceItem.Select(s => s.Article)
                 , a => a.CFDI_InvoiceItem.Select(s => s.Article.UnitOfMeasure)
                 , a => a.CFDI_InvoiceItem.Select(b => b.PickingListItem.SaleItem.Sale)
                 , a => a.LegendInvoice
                 , a => a.PaymentTerms
                 , a => a.SAT_TypeDocument
                 , a => a.Currency
                 , a => a.Customer.SAT_TaxRegime
                 );

                if (dataInvoiceLocal == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                int Company = 0;
                string FolioInvoice = "";
                RingingData data = new RingingData
                {
                    DataComprobante = new DataComprobante()
                    {
                        TipoDeComprobante = dataInvoiceLocal.SAT_TypeDocument.Code,
                        MetodoPago = dataInvoiceLocal.SAT_PaymentMethod.Code,
                        FormaPago = dataInvoiceLocal.SAT_WayToPay.Code,
                        Serie = dataInvoiceLocal.Company.CompanyStartFolio.PrefixInvoice,
                        CondicionesDePago = dataInvoiceLocal.PaymentTerms?.Name,
                        CodigoPostal = dataInvoiceLocal.Company.PostalCode,
                        FolioInterno = string.Format("{0}-{1}", dataInvoiceLocal.Company.Prefix, dataInvoiceLocal.Folio)
                    }
                };
                decimal retention = 0;
                decimal Exchangerate_US = _CurrencyRepository.GetExchangeRateOfCurrency(2);

                Company = dataInvoiceLocal.Cat_CompanyId_FK;
                FolioInvoice = dataInvoiceLocal.Folio.ToString();

                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataInvoiceLocal.Company.RFC,
                    RegimenFiscal = "601",
                    RazonSocial = dataInvoiceLocal.Company.LegalName
                };

                data.DataReceptor = new DataReceptor
                {
                    RFC = dataInvoiceLocal.Customer.RFC,
                    UsoCFDI = dataInvoiceLocal.SAT_UseCFDI.Code,// "P01";
                    RegimenFiscalReceptor = dataInvoiceLocal.Customer.SAT_TaxRegime?.Code,
                    RazonSocial = dataInvoiceLocal.Customer.CustomerBillTo.LegalName,
                    DomicioFIscal = dataInvoiceLocal.Customer.CustomerBillTo.PostalCode
                };

                if (UUidsRelacionados != null)
                {
                    data.CFDIRelacionados = new CFDIRelacionados
                    {
                        TipoRelacion = TipoRelacion,
                        ListCFDIRelacionado = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>()
                    };

                    ComprobanteCfdiRelacionadosCfdiRelacionado comprobanteCfdiRelacionados = new ComprobanteCfdiRelacionadosCfdiRelacionado();

                    List<ComprobanteCfdiRelacionadosCfdiRelacionado> _UUID_relacionados = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();
                    UUidsRelacionados.ForEach(uuid => _UUID_relacionados.Add(new ComprobanteCfdiRelacionadosCfdiRelacionado() { UUID = uuid }));

                    data.CFDIRelacionados.ListCFDIRelacionado = _UUID_relacionados;
                }

                if (dataInvoiceLocal.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);


                if (dataInvoiceLocal.Customer.RFC == "XAXX010101000")
                    data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Company.PostalCode;
                

                if (dataInvoiceLocal.Customer.Foreign)
                {
                    data.DataReceptor.RFC = "XEXX010101000";
                    data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Customer.Company.PostalCode;

                }


                List<ComercioExterior20.ComercioExteriorMercancia> comercioExteriorMercancias = new List<ComercioExterior20.ComercioExteriorMercancia>();

                ////////////////////////////////////////////
                ///Conceptos a Facturar
                ////////////////////////////////////////////

                if (dataInvoiceLocal.CFDI_InvoiceItem == null || dataInvoiceLocal.CFDI_InvoiceItem.Count() == 0)
                    return new ResponseStamped("No hay Items para facturar", true);

                data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();

                var ItemsToInvoice = dataInvoiceLocal.CFDI_InvoiceItem.Where(w => w.UnitPrice != 0).ToList();
                foreach (var item in ItemsToInvoice.AsParallel())
                {

                    ComprobanteConcepto oConcepto = new ComprobanteConcepto
                    {
                        ClaveProdServ = item.Article.SAT_ProdServ_Key,
                        Cantidad = Tofixed._Tofixed(item.Quantity, 2),
                        ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                        Unidad = item.Article.UnitOfMeasure.DescriptionSAT,
                        Descripcion = dataInvoiceLocal.Cat_TypeInvoiceId_FK == 5 ? item.Article.SAT_ProdServ_KeyDescription : item.Article.GetFullName_POS,
                        ValorUnitario = decimal.Round(item.UnitPrice, 6),
                        //NoIdentificacion= string.IsNullOrEmpty(item.Article.TariffFraction)?string.Empty: item.Article.TariffFraction,

                    };

                    if (!string.IsNullOrEmpty(item.Article.TariffFraction))
                        oConcepto.NoIdentificacion = item.Article.TariffFraction;

                    //if (!item.CFDI_InvoiceItemTaxes.Any())
                    oConcepto.ValorUnitario = Tofixed._Tofixed(oConcepto.ValorUnitario, 4);


                    oConcepto.Importe = item.Amount; //Tofixed._Tofixed(oConcepto.Cantidad * oConcepto.ValorUnitario, 2);
                    if (item.Discount != null)
                        oConcepto.Descuento = item.Discount.Value;




                    List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                    List<ComprobanteConceptoImpuestosRetencion> lstImpuestosRetenidos = new List<ComprobanteConceptoImpuestosRetencion>();

                    ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado();


                    decimal TasaIva = dataInvoiceLocal.IVA;


                    var BaseOperaciones = decimal.Round(item.Amount, 2);

                    if (item.Discount != null)
                    {
                        BaseOperaciones -=decimal.Round( item.Discount.Value,2);
                        oImpuestoTrasladado.Base = decimal.Round(BaseOperaciones, 2);
                    }
                    else
                    {
                        oImpuestoTrasladado.Base = BaseOperaciones;//Tofixed._Tofixed(item.Amount, 2);
                    }

                    if (item.CFDI_InvoiceItemTaxes != null && item.CFDI_InvoiceItemTaxes.Any())
                    {
                        if (item.Article.Sys_TypeTaxeId_FK == 2)//impuestos incluidos
                        {
                            if (item.Invoice.InvoiceTaxSummary == false)//impuestos desglosados
                            {
                                decimal UnitPriceTax = 0, IvaSubtotal = 0, UnitPriceWithTax = item.UnitPrice, BaseIva = 0;

                                if (item.SaleItem != null)
                                {
                                    if (item.UnitPrice != item.SaleItem.UnitPrice)
                                        UnitPriceWithTax = item.SaleItem.UnitPrice;
                                }


                                foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.Percentage))
                                {
                                    ComprobanteConceptoImpuestosTraslado impuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                    {
                                        TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota",
                                        Impuesto = tax.ValueTaxes.Taxes.Code.ToString(),

                                    };

                                    impuestoTrasladado.Base = oImpuestoTrasladado.Base;//oConcepto.Cantidad;

                                    if (item.Discount > 0)
                                    {
                                        impuestoTrasladado.Base -= item.Discount.Value;
                                    }


                                    impuestoTrasladado.Importe = decimal.Round((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 6);
                                    tax.Total = impuestoTrasladado.Importe;

                                    impuestoTrasladado.TasaOCuota = tax.Value / 100;
                                    _InvoiceItemTaxesRepository.Edit(tax);

                                    if (tax.Iva)
                                    {
                                        BaseIva += (tax.Value * oConcepto.Cantidad);
                                        UnitPriceTax += decimal.Round(tax.Value, 6);
                                        IvaSubtotal += (tax.Value * tax.IvaValue) / 100;
                                    }
                                    else
                                    {
                                        UnitPriceWithTax -= decimal.Round(tax.Value, 6);

                                    }
                                    lstImpuestosTrasladados.Add(impuestoTrasladado);
                                }

                                foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                {
                                    oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                    oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();


                                    oImpuestoTrasladado.TasaOCuota = tax.Value / 100;

                                    var TempUnitP = (UnitPriceWithTax / (1 + (tax.Value / 100))) - UnitPriceTax;

                                    item.UnitPrice = decimal.Round(TempUnitP, 2);
                                    //(Tofixed._Tofixed((UnitPriceWithTax / (1 + (tax.Value / 100))) - UnitPriceTax, 6));
                                    BaseIva += (item.UnitPrice * oConcepto.Cantidad);
                                    oImpuestoTrasladado.Base = decimal.Round(BaseIva, 2);

                                    if (item.Discount > 0)
                                    {
                                        oImpuestoTrasladado.Base -= item.Discount.Value;
                                    }
                                    IvaSubtotal += (tax.Value * item.UnitPrice) / 100;

                                    oImpuestoTrasladado.Importe = (oImpuestoTrasladado.Base * tax.Value) / 100;


                                    //oImpuestoTrasladado.Importe = decimal.Round(IvaSubtotal * oConcepto.Cantidad, 2);

                                    tax.Total = oImpuestoTrasladado.Importe;

                                    oConcepto.ValorUnitario = decimal.Round(item.UnitPrice, 2);
                                    //Tofixed._Tofixed(item.UnitPrice, 2);
                                    //oConcepto.Importe = Tofixed._Tofixed(item.UnitPrice * oConcepto.Cantidad, 2);
                                    oConcepto.Importe = decimal.Round(item.UnitPrice * oConcepto.Cantidad, 2);


                                    lstImpuestosTrasladados.Add(oImpuestoTrasladado);

                                    _InvoiceItemTaxesRepository.Edit(tax);
                                }
                            }
                            else//Resumen de simpuestos 
                            {
                                ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                decimal UnitPriceTax = 0, IvaSubtotal = 0, UnitPriceWithTax = item.UnitPrice, BaseIva = 0;
                                decimal impuestoEstatal = 0;

                                foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.Percentage))
                                {
                                    ComprobanteConceptoImpuestosTraslado impuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                    {
                                        TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota",
                                        Impuesto = tax.ValueTaxes.Taxes.Code.ToString(),

                                    };

                                    impuestoTrasladado.Base = oConcepto.Cantidad;
                                    impuestoTrasladado.TasaOCuota = tax.Value / 100;


                                    impuestoTrasladado.Importe = Tofixed._Tofixed((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 2);

                                    tax.Total = impuestoTrasladado.Importe;

                                    _InvoiceItemTaxesRepository.Edit(tax);

                                    if (tax.Iva)
                                    {
                                        BaseIva += (tax.Value * oConcepto.Cantidad);
                                        UnitPriceTax += Tofixed._Tofixed(tax.Value, 6);
                                        IvaSubtotal += (tax.Value * tax.IvaValue) / 100;
                                    }
                                    else
                                    {
                                        UnitPriceWithTax -= Tofixed._Tofixed(tax.Value, 6);
                                        impuestoEstatal += Tofixed._Tofixed(tax.Value, 6);
                                    }



                                    lstImpuestosTrasladados.Add(impuestoTrasladado);
                                }


                                foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                {


                                    oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                    oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();
                                    oImpuestoTrasladado.TasaOCuota = tax.Value / 100;


                                    oConcepto.ValorUnitario = decimal.Round(item.UnitPrice, 6);
                                    oConcepto.Importe = decimal.Round(item.UnitPrice * oConcepto.Cantidad, 2);


                                    decimal UnitPrice = (decimal.Round((item.UnitPrice - impuestoEstatal) / (1 + (tax.Value / 100)) - UnitPriceTax, 6));


                                    //BaseIva += (item.UnitPrice * oConcepto.Cantidad);
                                    oImpuestoTrasladado.Base = decimal.Round((oConcepto.Importe - (impuestoEstatal * oConcepto.Cantidad)), 6);///BaseIva;


                                    IvaSubtotal += (tax.Value * UnitPrice) / 100;

                                    oImpuestoTrasladado.TasaOCuota = TasaIva / 100;
                                    oImpuestoTrasladado.Importe = decimal.Round((oImpuestoTrasladado.Base * tax.Value) / 100, 2);
                                    //Tofixed._Tofixed(IvaSubtotal * oConcepto.Cantidad, 6); //((item.UnitPrice * tax.Value) / 100) * oImpuestoTrasladado.Base;

                                    tax.Total = oImpuestoTrasladado.Importe;


                                    lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>
                                        {
                                            oImpuestoTrasladado
                                        };

                                    _InvoiceItemTaxesRepository.Edit(tax);
                                }

                            }
                        }
                        else//impuestos no incluidos
                        {

                            foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.Percentage))
                            {
                                ///if (tax.ValueTaxes.TaxClassId_FK == 1)//1=Traslado

                                ComprobanteConceptoImpuestosTraslado impuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                {
                                    TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota",
                                    Impuesto = tax.ValueTaxes.Taxes.Code.ToString(),

                                };

                                impuestoTrasladado.Base = oConcepto.Cantidad;
                                impuestoTrasladado.TasaOCuota = tax.Value / 100;


                                impuestoTrasladado.Importe = Tofixed._Tofixed((impuestoTrasladado.Base * tax.Value), 2);

                                tax.Total = impuestoTrasladado.Importe;

                                _InvoiceItemTaxesRepository.Edit(tax);

                                if (tax.Iva)
                                    oImpuestoTrasladado.Base += impuestoTrasladado.Importe;



                                lstImpuestosTrasladados.Add(impuestoTrasladado);
                            }

                            foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                            {

                                oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();




                                oImpuestoTrasladado.TasaOCuota = TasaIva / 100;
                                oImpuestoTrasladado.Importe = Tofixed._Tofixed((oImpuestoTrasladado.Base * (1 + oImpuestoTrasladado.TasaOCuota)), 2);
                                tax.Total = oImpuestoTrasladado.Importe;


                                lstImpuestosTrasladados.Add(oImpuestoTrasladado);

                                _InvoiceItemTaxesRepository.Edit(tax);
                            }
                        }
                    }
                    else
                    {
                        oImpuestoTrasladado.TasaOCuota = TasaIva;//!item.PickingListItem.SaleItem.ZeroRate?0.160000m:0.0m;
                        oImpuestoTrasladado.TipoFactor = "Tasa";
                        oImpuestoTrasladado.Impuesto = "002";
                        //oImpuestoTrasladado.Importe = Tofixed._Tofixed((oImpuestoTrasladado.Base * .16m), 2);
                        oImpuestoTrasladado.Importe = decimal.Round((oImpuestoTrasladado.Base * TasaIva), 2);


                        lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                    }


                    oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                    {
                        Traslados = lstImpuestosTrasladados.ToArray()
                    };

                    if (item.Invoice.Retention)
                    {

                        ComprobanteConceptoImpuestosRetencion impuestosRetencion = new ComprobanteConceptoImpuestosRetencion
                        {
                            Base = BaseOperaciones, //Tofixed._Tofixed(item.Amount, 2),
                            TasaOCuota = item.Invoice.RetentionRate.Value / 100,
                            TipoFactor = "Tasa",
                            Impuesto = "002",
                            Importe = decimal.Round((BaseOperaciones * item.Invoice.RetentionRate.Value) / 100, 2)// item.RetentionAmount.Value, 2)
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
                    //}



                    lstConceptos.Add(oConcepto);



                }
                data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;


                /*=======================================================================================================================================================
             * Nodo mercnacia para comercio exterior
             ========================================================================================================================================================*/



                ////aqui termina CE
                ///


                if (dataInvoiceLocal.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataInvoiceLocal.Currency.ExchangeRate));

                data.DataComprobante.SubTotal = decimal.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                data.DataComprobante.Moneda = dataInvoiceLocal.Currency.Code;
                data.DataComprobante.PurchaseOrder = dataInvoiceLocal.PurchaseOrder;

                data.DataComprobante.Total = decimal.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                data.DataComprobante.Descuento = dataInvoiceLocal.DiscountAmount == null ? 00 : dataInvoiceLocal.DiscountAmount.Value;
               
                data.DataComprobante.Total -= data.DataComprobante.Descuento;

                if (!dataInvoiceLocal.Customer.Foreign)
                {

                    //data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;

                    if (data.ListDataComprobanteConcepto.ListConceptos.Any(a => a.Impuestos != null))
                    {
                        decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 
                        decimal descuento = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Descuento); //dataInvoiceLocal.Total; 

                        decimal impuesto = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));

                        data.DataComprobante.Total = decimal.Round((impuesto + (sub - descuento)), 2); ////el IVA se busacara por cliente

                        if (dataInvoiceLocal.Retention)
                        {
                            retention = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Retenciones.Sum(b => b.Importe));
                            data.DataComprobante.Total -= retention;
                        }
                    }
                }

                dataInvoiceLocal.Total = data.DataComprobante.Total;
                dataInvoiceLocal.ToPay = data.DataComprobante.Total;
                dataInvoiceLocal.SubTotal = data.DataComprobante.SubTotal;
                dataInvoiceLocal.RetentionAmount = retention;

                _InvoiceRepository.Edit(dataInvoiceLocal);
                _unitOfWork.Commit();


                if (string.IsNullOrEmpty(dataInvoiceLocal.Company.FileName_Cer) ||
                    string.IsNullOrEmpty(dataInvoiceLocal.Company.FileName_Key) || string.IsNullOrEmpty(dataInvoiceLocal.Company.PasswordSAT))
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                Security security = new Security();



                string PassSAT = dataInvoiceLocal.Company.PasswordSAT;
                string PathCER = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + dataInvoiceLocal.Company.FileName_Cer;
                string PathKEY = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + dataInvoiceLocal.Company.FileName_Key;
                string UserPAQ = "";
                string PassPaq = "";




                if (dataInvoiceLocal.Company.ConfigPACS.Any(a => a.PACId == dataInvoiceLocal.Company.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = dataInvoiceLocal.Company.ConfigPACS.Where(a => a.PACId == dataInvoiceLocal.Company.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = dataInvoiceLocal.Company.UserNamePac;
                    PassPaq = dataInvoiceLocal.Company.UserPasswordPac;
                }

                Stamped stamped = new Stamped();

                return stamped.NewStamped(data,
                       Patxml,
                       Company,
                       FolioInvoice,
                       UserPAQ,
                       PassPaq,
                       PassSAT,
                       PathCER,
                       PathKEY,
                       CurrentAppPruduction,
                        dataInvoiceLocal.Company.CompanySystemAlteration.CurrentCfdiVersion,
                        dataInvoiceLocal.Company.CompanySystemAlteration.CurrentPAC
                       );

            }
            catch (Exception e)
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }

        public ResponseStamped StampedCreditNote(int CreditNoteId, bool CurrentAppPruduction)
        {
            try
            {
                int Company = 0;
                //string FolioInvoice = "";
                RingingData DataATimbrar = new RingingData();
                var dataCreditNote = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId,
                                                                       a => a.SAT_PaymentMethod,
                                                                       a => a.SAT_WayToPay,
                                                                       a => a.SAT_UseCFDI,
                                                                       a => a.Company,
                                                                       a => a.Customer,
                                                                       a => a.Currency,
                                                                       a => a.CFDI_InvoiceItem.Select(s => s.Article));

                if (dataCreditNote == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataCreditNote.Cat_CompanyId_FK;

                decimal retention = 0;
                decimal Exchangerate_US = _CurrencyRepository.GetExchangeRateOfCurrency(2);


                ///Facturas relacionadas
                ///
                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                List<ComprobanteCfdiRelacionadosCfdiRelacionado> listOrigins = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();

                dataCreditNote.InvoiceRelationNC
                              .ToList()
                              .ForEach(invoiceOrigin => listOrigins.Add(new ComprobanteCfdiRelacionadosCfdiRelacionado() { UUID = invoiceOrigin.Invoice_OR.UUID })
                              );
                DataATimbrar.CFDIRelacionados = new CFDIRelacionados();



                Stamped timbre = new Stamped();

                DataATimbrar.CFDIRelacionados.ListCFDIRelacionado = listOrigins;
                DataATimbrar.CFDIRelacionados.TipoRelacion = "03";

                ///Emisor
                DataATimbrar.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataCreditNote.Company.RFC,
                    RegimenFiscal = "601",
                    RazonSocial = dataCreditNote.Company.LegalName
                };

                //receptor
                DataATimbrar.DataReceptor = new DataReceptor
                {
                    RFC = dataCreditNote.Customer.RFC,
                    UsoCFDI = dataCreditNote.SAT_UseCFDI.Code,// "P01";
                    RegimenFiscalReceptor = dataCreditNote.Customer.SAT_TaxRegime?.Code,


                };

                //XEXX010101000
                if (dataCreditNote.Customer.Foreign)
                    DataATimbrar.DataReceptor.RFC = "XEXX010101000";
                else
                    DataATimbrar.DataReceptor.RFC = dataCreditNote.Customer.RFC;

                if (dataCreditNote.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);

                DataATimbrar.DataReceptor.RazonSocial = dataCreditNote.Customer.CustomerBillTo.LegalName;
                DataATimbrar.DataReceptor.DomicioFIscal = dataCreditNote.Customer.CustomerBillTo.PostalCode;

                if (DataATimbrar.DataReceptor.RFC == "XAXX010101000" || DataATimbrar.DataReceptor.RFC == "XEXX010101000")
                    DataATimbrar.DataReceptor.DomicioFIscal = dataCreditNote.Company.PostalCode;


                //concepto

                if (dataCreditNote.CFDI_InvoiceItem != null)
                {
                    DataATimbrar.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataCreditNote.CFDI_InvoiceItem)
                    {
                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = Tofixed._Tofixed(item.Quantity, 2),
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            Descripcion = item.Article.SAT_ProdServ_KeyDescription,
                            ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 4)
                        };

                        if (dataCreditNote.SA_POSInvoice != null && dataCreditNote.SA_POSInvoice.Count > 0)
                        {
                            oConcepto.Descripcion = item.Article.GetFullName_POS;
                        }
                        oConcepto.Importe = Tofixed._Tofixed(oConcepto.ValorUnitario * oConcepto.Cantidad, 2);

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _InvoiceItemRepository.Edit(item);

                        //if (!dataCreditNote.Customer.Foreign && origin.CFDI_InvoiceItem.Any(a=>a.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)  )
                        // {
                        decimal TasaIva = dataCreditNote.IVA;

                        if (dataCreditNote.ZeroRate || dataCreditNote.Customer.Foreign)
                            TasaIva = 0.000000m;

                        #region Impuestos
                        List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                        List<ComprobanteConceptoImpuestosRetencion> lstImpuestosRetenidos = new List<ComprobanteConceptoImpuestosRetencion>();

                        ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado();


                        var BaseOperaciones = Tofixed._Tofixed(item.Amount, 2);

                        if (item.Discount != null)
                        {
                            BaseOperaciones -= item.Discount.Value;
                            oImpuestoTrasladado.Base = Tofixed._Tofixed(BaseOperaciones, 2);
                        }
                        else
                        {
                            oImpuestoTrasladado.Base = BaseOperaciones;//Tofixed._Tofixed(item.Amount, 2);
                        }

                        if (item.CFDI_InvoiceItemTaxes != null && item.CFDI_InvoiceItemTaxes.Any())
                        {
                            if (item.Article.Sys_TypeTaxeId_FK == 2)//impuestos incluidos
                            {
                                if (item.Invoice.InvoiceTaxSummary == false)//impuestos desglosados
                                {
                                    decimal UnitPriceTax = 0, IvaSubtotal = 0, UnitPriceWithTax = item.UnitPrice, BaseIva = 0;

                                    if (item.SaleItem != null)
                                    {
                                        if (item.UnitPrice != item.SaleItem.UnitPrice)
                                            UnitPriceWithTax = item.SaleItem.UnitPrice;
                                    }


                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.Percentage))
                                    {
                                        ComprobanteConceptoImpuestosTraslado impuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                        {
                                            TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota",
                                            Impuesto = tax.ValueTaxes.Taxes.Code.ToString(),

                                        };

                                        impuestoTrasladado.Base = oConcepto.Cantidad;



                                        impuestoTrasladado.Importe = Tofixed._Tofixed((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 6);
                                        tax.Total = impuestoTrasladado.Importe;

                                        impuestoTrasladado.TasaOCuota = tax.Value / 100;
                                        _InvoiceItemTaxesRepository.Edit(tax);

                                        if (tax.Iva)
                                        {
                                            BaseIva += (tax.Value * oConcepto.Cantidad);
                                            UnitPriceTax += Tofixed._Tofixed(tax.Value, 6);
                                            IvaSubtotal += (tax.Value * tax.IvaValue) / 100;
                                        }
                                        else
                                        {
                                            UnitPriceWithTax -= Tofixed._Tofixed(tax.Value, 6);

                                        }
                                        lstImpuestosTrasladados.Add(impuestoTrasladado);
                                    }

                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                    {
                                        oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                        oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();


                                        oImpuestoTrasladado.TasaOCuota = tax.Value / 100;

                                        var TempUnitP = (UnitPriceWithTax / (1 + (tax.Value / 100))) - UnitPriceTax;

                                        item.UnitPrice = decimal.Round(TempUnitP, 2);
                                        //(Tofixed._Tofixed((UnitPriceWithTax / (1 + (tax.Value / 100))) - UnitPriceTax, 6));
                                        BaseIva += (item.UnitPrice * oConcepto.Cantidad);
                                        oImpuestoTrasladado.Base = decimal.Round(BaseIva, 2);
                                        //Tofixed._Tofixed(BaseIva, 2);


                                        IvaSubtotal += (tax.Value * item.UnitPrice) / 100;

                                        //oImpuestoTrasladado.TasaOCuota = TasaIva;
                                        //oImpuestoTrasladado.Importe =decimal.Round(IvaSubtotal * oConcepto.Cantidad, 2); 
                                        oImpuestoTrasladado.Importe = decimal.Round(IvaSubtotal * oConcepto.Cantidad, 2);

                                        tax.Total = oImpuestoTrasladado.Importe;

                                        oConcepto.ValorUnitario = decimal.Round(item.UnitPrice, 2);
                                        //Tofixed._Tofixed(item.UnitPrice, 2);
                                        //oConcepto.Importe = Tofixed._Tofixed(item.UnitPrice * oConcepto.Cantidad, 2);
                                        oConcepto.Importe = decimal.Round(item.UnitPrice * oConcepto.Cantidad, 2);


                                        lstImpuestosTrasladados.Add(oImpuestoTrasladado);

                                        _InvoiceItemTaxesRepository.Edit(tax);
                                    }
                                }
                                else//Resumen de simpuestos 
                                {
                                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                    decimal UnitPriceTax = 0, IvaSubtotal = 0, UnitPriceWithTax = item.UnitPrice, BaseIva = 0;
                                    decimal impuestoEstatal = 0;

                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.Percentage))
                                    {
                                        ComprobanteConceptoImpuestosTraslado impuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                        {
                                            TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota",
                                            Impuesto = tax.ValueTaxes.Taxes.Code.ToString(),

                                        };

                                        impuestoTrasladado.Base = oConcepto.Cantidad;
                                        impuestoTrasladado.TasaOCuota = tax.Value / 100;


                                        impuestoTrasladado.Importe = Tofixed._Tofixed((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 2);

                                        tax.Total = impuestoTrasladado.Importe;

                                        _InvoiceItemTaxesRepository.Edit(tax);

                                        if (tax.Iva)
                                        {
                                            BaseIva += (tax.Value * oConcepto.Cantidad);
                                            UnitPriceTax += Tofixed._Tofixed(tax.Value, 6);
                                            IvaSubtotal += (tax.Value * tax.IvaValue) / 100;
                                        }
                                        else
                                        {
                                            UnitPriceWithTax -= Tofixed._Tofixed(tax.Value, 6);
                                            impuestoEstatal += Tofixed._Tofixed(tax.Value, 6);
                                        }



                                        lstImpuestosTrasladados.Add(impuestoTrasladado);
                                    }


                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                    {


                                        oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                        oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();
                                        oImpuestoTrasladado.TasaOCuota = tax.Value / 100;





                                        decimal UnitPrice = (Tofixed._Tofixed((item.UnitPrice - impuestoEstatal) / (1 + (tax.Value / 100)) - UnitPriceTax, 6));


                                        oConcepto.ValorUnitario = decimal.Round(UnitPrice, 2);
                                        oConcepto.Importe = decimal.Round(UnitPrice * oConcepto.Cantidad, 2);

                                        //BaseIva += (item.UnitPrice * oConcepto.Cantidad);
                                        oImpuestoTrasladado.Base = decimal.Round((oConcepto.Importe - (impuestoEstatal * oConcepto.Cantidad)), 2);///BaseIva;


                                        IvaSubtotal += (tax.Value * UnitPrice) / 100;

                                        oImpuestoTrasladado.TasaOCuota = TasaIva / 100;
                                        oImpuestoTrasladado.Importe = decimal.Round((oImpuestoTrasladado.Base * tax.Value) / 100, 2);
                                        //Tofixed._Tofixed(IvaSubtotal * oConcepto.Cantidad, 6); //((item.UnitPrice * tax.Value) / 100) * oImpuestoTrasladado.Base;

                                        tax.Total = oImpuestoTrasladado.Importe;


                                        lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>
                                        {
                                            oImpuestoTrasladado
                                        };

                                        _InvoiceItemTaxesRepository.Edit(tax);
                                    }

                                }
                            }
                            else//impuestos no incluidos
                            {

                                foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.Percentage))
                                {
                                    ///if (tax.ValueTaxes.TaxClassId_FK == 1)//1=Traslado

                                    ComprobanteConceptoImpuestosTraslado impuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                    {
                                        TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota",
                                        Impuesto = tax.ValueTaxes.Taxes.Code.ToString(),

                                    };

                                    impuestoTrasladado.Base = oConcepto.Cantidad;
                                    impuestoTrasladado.TasaOCuota = tax.Value / 100;


                                    impuestoTrasladado.Importe = Tofixed._Tofixed((impuestoTrasladado.Base * tax.Value), 2);

                                    tax.Total = impuestoTrasladado.Importe;

                                    _InvoiceItemTaxesRepository.Edit(tax);

                                    if (tax.Iva)
                                        oImpuestoTrasladado.Base += impuestoTrasladado.Importe;



                                    lstImpuestosTrasladados.Add(impuestoTrasladado);
                                }

                                foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                {

                                    oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                    oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();




                                    oImpuestoTrasladado.TasaOCuota = TasaIva;
                                    oImpuestoTrasladado.Importe = Tofixed._Tofixed((oImpuestoTrasladado.Base * TasaIva), 2);
                                    tax.Total = oImpuestoTrasladado.Importe;


                                    lstImpuestosTrasladados.Add(oImpuestoTrasladado);

                                    _InvoiceItemTaxesRepository.Edit(tax);
                                }
                            }
                        }
                        else
                        {
                            oImpuestoTrasladado.TasaOCuota = TasaIva;//!item.PickingListItem.SaleItem.ZeroRate?0.160000m:0.0m;
                            oImpuestoTrasladado.TipoFactor = "Tasa";
                            oImpuestoTrasladado.Impuesto = "002";
                            //oImpuestoTrasladado.Importe = Tofixed._Tofixed((oImpuestoTrasladado.Base * .16m), 2);
                            oImpuestoTrasladado.Importe = Tofixed._Tofixed((oImpuestoTrasladado.Base * TasaIva), 2);


                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                        }


                        oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                        {
                            Traslados = lstImpuestosTrasladados.ToArray()
                        };

                        #endregion

                        ////////List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                        ////////ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                        ////////{
                        ////////    Base = Tofixed._Tofixed(item.Amount, 2),//oImpuestoTrasladado.Base = 9;
                        ////////    TasaOCuota = TasaIva,// 0.160000m,
                        ////////    TipoFactor = "Tasa",
                        ////////    Impuesto = "002",
                        ////////    Importe = Tofixed._Tofixed((item.Amount * TasaIva), 2)
                        ////////    //Importe = Tofixed._Tofixed((item.Amount * .16m), 2)
                        ////////};

                        ////////lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                        ////////oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                        ////////{
                        ////////    Traslados = lstImpuestosTrasladados.ToArray()
                        ////////};
                        ////////// }
                        lstConceptos.Add(oConcepto);
                    }

                    DataATimbrar.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                }

                ///Comprobante
                ///
                DataATimbrar.DataComprobante = new DataComprobante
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
                if (dataCreditNote.Currency.Code != "MXN")
                    DataATimbrar.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataCreditNote.Currency.ExchangeRate));

                DataATimbrar.DataComprobante.SubTotal = Tofixed._Tofixed(DataATimbrar.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                DataATimbrar.DataComprobante.Moneda = dataCreditNote.Currency.Code;
                DataATimbrar.DataComprobante.PurchaseOrder = dataCreditNote.PurchaseOrder;

                DataATimbrar.DataComprobante.Total = Tofixed._Tofixed(DataATimbrar.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                DataATimbrar.DataComprobante.Descuento = (dataCreditNote.DiscountAmount == null ? 00 : dataCreditNote.DiscountAmount.Value);

                DataATimbrar.DataComprobante.Total -= DataATimbrar.DataComprobante.Descuento;

                if (!dataCreditNote.Customer.Foreign)
                {

                    //data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;

                    if (DataATimbrar.ListDataComprobanteConcepto.ListConceptos.Any(a => a.Impuestos != null))
                    {
                        decimal sub = DataATimbrar.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 
                        decimal descuento = DataATimbrar.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Descuento); //dataInvoiceLocal.Total; 

                        decimal impuesto = DataATimbrar.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));

                        DataATimbrar.DataComprobante.Total = Tofixed._Tofixed((impuesto + (sub - descuento)), 2); ////el IVA se busacara por cliente

                        if (dataCreditNote.Retention)
                        {
                            retention = DataATimbrar.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Retenciones.Sum(b => b.Importe));
                            DataATimbrar.DataComprobante.Total -= retention;
                        }
                    }
                }

                dataCreditNote.Total = DataATimbrar.DataComprobante.Total;
                dataCreditNote.ToPay = DataATimbrar.DataComprobante.Total;
                dataCreditNote.SubTotal = DataATimbrar.DataComprobante.SubTotal;
                dataCreditNote.RetentionAmount = retention;





                ////DataATimbrar.DataComprobante.SubTotal = Tofixed._Tofixed(DataATimbrar.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                ////                                                                                                                        //  data.DataComprobante.Descuento = 0.0m;


                ////DataATimbrar.DataComprobante.Total = Tofixed._Tofixed(DataATimbrar.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;

                //if (dataCreditNote.Customer.Foreign)
                //    data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                //else
                //{
                //    if (data.ListDataComprobanteConcepto.ListConceptos.Any(a => a.Impuestos != null))
                //    {
                //        decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 

                //        decimal impuesto = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));

                //        data.DataComprobante.Total = Tofixed._Tofixed((impuesto + sub), 2); ////el IVA se busacara por cliente
                //    }

                //}






                //dataCreditNote.Total = DataATimbrar.DataComprobante.Total;
                //dataCreditNote.ToPay = DataATimbrar.DataComprobante.Total;
                //dataCreditNote.SubTotal = DataATimbrar.DataComprobante.SubTotal;
                _InvoiceRepository.Edit(dataCreditNote);
                _unitOfWork.Commit();

                string Patxml1 = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                Stamped timbre1 = new Stamped();


                //string UserPAQ = dataCreditNote.Company.UserNamePac;
                //string PassPaq = dataCreditNote.Company.UserPasswordPac;
                string PassSAT = dataCreditNote.Company.PasswordSAT;
                string PathCER = dataCreditNote.Cat_CompanyId_FK + @"\" + dataCreditNote.Company.FileName_Cer;
                string PathKEY = dataCreditNote.Cat_CompanyId_FK + @"\" + dataCreditNote.Company.FileName_Key;



                GetUserPAssPac(dataCreditNote, out string UserName, out string PassWord);



                Stamped stamped = new Stamped();
                var ResponseData = stamped.NewStamped(
                    DataATimbrar,
                    Patxml,
                    Company,
                    dataCreditNote.Folio.ToString(),
                    UserName,
                    PassWord,
                    PassSAT,
                    PathCER,
                    PathKEY,
                    CurrentAppPruduction,
                    dataCreditNote.Company.CompanySystemAlteration.CurrentCfdiVersion,
                    dataCreditNote.Company.CompanySystemAlteration.CurrentPAC
                    );

                if (!ResponseData.Error)
                {

                    string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    string PathXml = Path.Combine(PathSystem, dataCreditNote.Cat_CompanyId_FK.ToString(), "Egreso", dataCreditNote.Folio.ToString(), string.Format("{0}_Timbrado.xml", dataCreditNote.Folio));


                    string uuid = new XMlToClassCFDI(dataCreditNote.CurrentCfdiVersion, PathXml).Get_UUID();

                    if (uuid != "")
                    {
                        var DataNC = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId);

                        DataNC.UUID = uuid;
                        _InvoiceRepository.Edit(DataNC);
                        _unitOfWork.Commit();

                    }
                }


                return ResponseData;


            }

            catch
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }

              #endregion

        #region Private
        private void GetUserPAssPac(Model.CFDI_Invoice Invoice, out string UserName, out string PassWord)
        {


            var _CurrentPAC = Invoice.Company.CompanySystemAlteration.CurrentPAC;
            if (Invoice.Company.ConfigPACS.Any(a => a.PACId == _CurrentPAC))
            {
                var dataCurrentPac = Invoice.Company.ConfigPACS.Where(a => a.PACId == _CurrentPAC).FirstOrDefault();

                UserName = EncryptionService.Decrypt(dataCurrentPac.UserName);
                PassWord = EncryptionService.Decrypt(dataCurrentPac.Password);
            }
            else
            {
                UserName = Invoice.Company.UserNamePac;
                PassWord = Invoice.Company.UserPasswordPac;
            }
        }

      
        #endregion

    }


}
