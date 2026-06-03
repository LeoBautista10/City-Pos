using System;
using System.Collections.Generic;

namespace ITNS.ERP.Services.Stamped
{
    public class RingingData
    {
       public DataComprobante DataComprobante { get; set; }
       public DataEmisor DataEmisor { get;set; }
       public DataReceptor DataReceptor { get; set; }
        public DataComprobanteConcepto ListDataComprobanteConcepto { get;set; }
        public DataComprobantePagoRelacion ListDataComprobantePagoRelacion { get; set; }
        public CFDIRelacionados CFDIRelacionados { get; set; }
        public DataLeyendasFiscales DataLeyendasFiscales { get; set; }
        public Base_ComercioExterior  ComercioExterior { get; set; }
        public ComercioExterior20.ComercioExterior ComercioExterior20 { get; set; }
        public  CartaPorte CartaPorte { get; set; }
        
        //public CartPorte30.CartaPorte CartaPorte30 { get; set; }
        public CartaPorte31.CartaPorte CartaPorte31 { get; set; }
        public Imp_local.ImpuestosLocales Imp_local { get; set; }

        public RingingData()
        {
            this.DataComprobante = new DataComprobante();
            this.DataEmisor = new DataEmisor();
            this.DataReceptor = new DataReceptor();

        }
    }

    ///<summary>
    ///datos leyendas
    /// </summary>
    /// 
    public class DataLeyendasFiscales
    {
        public LeyendasFiscales leyendasFisc { get; set; }
    } 

   

    /// <summary>
    /// Datios del comprobante
    /// </summary>
    public class DataComprobante
    {
        public string NumeroCertificado { get; set; }
        public string FolioInterno { get; set; }
        public string Serie { get; set; }
        public string FormaPago { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Descuento { get; set; }
        public string Moneda { get; set; }
        public string PurchaseOrder { get; set; }
        public decimal Total { get; set; }
        public decimal TotalPago { get; set; }
        public string TipoDeComprobante { get; set; }
        public string numOperacion { get; set; }
        public string RfcEmisorCtaBen { get; set; }
        public string MetodoPago { get; set; }
        public string CodigoPostal { get; set; }
        public decimal TipoDeCambio { get; set; }
        public Comprobante Comprobante { get; set; }
        public PagosPago ComprobantePago { get; set; }
        public DateTime? FechaPago { get; set; }
        public string CondicionesDePago { get; set; }
        //public string LugarDeExpedicion { get; set; }

    }
    /// <summary>
    /// Dtaos del emisor
    /// </summary>
    public class DataEmisor
    {
        public string RFCEmisor { get; set; }
        public string RazonSocial { get; set; }
        public string RegimenFiscal { get; set; }

        public Addresses ForeignTrade { get; set; }


    }
    /// <summary>
    /// Datos del receptor
    /// </summary>
    public class DataReceptor
    {
        public string RFC { get; set; }
        public string RazonSocial { get; set; }
        public string RecidenciaFIscal { get; set; }
        public string NumRegIdTrib { get; set; }
        public string UsoCFDI { get; set; }
        public string DomicioFIscal { get; set; }
        public string RegimenFiscalReceptor { get; set; }

        public Addresses ForeignTrade { get; set; }
        public Addresses RequestedRecipient { get; set; }

    }


    public class DataComprobanteConcepto
    {
        public List<ComprobanteConcepto> ListConceptos { get; set; }
    }
    public class DataComprobantePagoRelacion
    {
        
        
        public List<PagosPagoDoctoRelacionado> ListRelacion { get; set; }
        public List<PagosPagoDoctoRelacionado> ListRelacionFac { get; set; }

        public List<llenarXML.v4.PagosPagoDoctoRelacionado> ListRelacion40 { get; set; }
        

    }
    public class CFDIRelacionados
    {
        public string  TipoRelacion { get; set; }
        public List<ComprobanteCfdiRelacionadosCfdiRelacionado> ListCFDIRelacionado { get; set; }
        
    }

    public class Base_ComercioExterior 
    {
        public string MotivoTraslado { get; set; }
        public decimal ExchangeRateUSD { get; set; }
        public string Incoterm { get; set; }
        public string NumCertificadoOrigen { get; set; }
        public DataEmisor DataEmisor { get; set; }
        public DataReceptor DataReceptor { get; set; }
        public List<Commodity> Commodity { get; set; }

    }

    /*====================================================================================
     * Clases para Complemento de comercio exterior
    
     ======================================================================================*/
    public class Addresses
    {
        public string Name { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Locality { get; set; }
        public string Colony { get; set; }
        public string Street { get; set; }
        public string N_Exterior { get; set; }
        public string N_Interior { get; set; }
        public string Referencia { get; set; }
        public string NumRegIdTrib { get; set; }


    }
    public class Commodity
    {
        public decimal CantidadAduana { get; set; }
        public string FraccionArancelaria { get; set; }
        public string NoIdentificacion { get; set; }
        public string UnidadAduana { get; set; }
        public decimal ValorDolares { get; set; } 
        public decimal ValorUnitarioAduana { get; set; }
        public List<string> Marca { get; set; }
    }

   
}