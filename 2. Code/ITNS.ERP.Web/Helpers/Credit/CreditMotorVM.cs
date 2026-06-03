using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.Credit
{

    #region CapCredit
    public class CapCreditVM
    {
        public CapCreditVM() {
            this.Error = new List<string>();
        }
        public decimal califBuroCredito { get; set; }
        public decimal califBuro { get; set; }
        public decimal CalifCirculoCredito { get; set; }
        public decimal CreditoaOtorgar { get; set; }
        public int EvaluacionHistorico_Id { get; set; }
        public List<string> Error { get; set; }
    }
    #endregion

    #region CalculaPlazos
    public class CapPlazosVM
    {
        public CapPlazosVM() {
            this.Error = new List<string>();
            this.Plazos = new List<CapPlazosSemanasVM>();
        }
        public decimal MontoPreAutorizado { get; set; }
        public decimal MontoAFinanciar { get; set; }
        public decimal Enganche { get; set; }
        public decimal EngancheTotal { get; set; }
        public decimal EngancheAdicional { get; set; }
        public List<CapPlazosSemanasVM> Plazos { get; set; }
        public List<string> Error { get; set; }
        public decimal MontoPagoComisiones { get; set; }
        public decimal MontoPagoDiferencial { get; set; }
        public decimal MontoTotalCompra { get; set; }
        public decimal PorcentajeEnganche { get; set; }
        public decimal InteresSemanal { get; set; }
        public decimal InteresAnual { get; set; }

        public string PorcentajeDeEngancheOrigen { get; set; }
        public string InteresAnualOrigen { get; set; }
        public string InteresSemanalOrigen { get; set; }
    }
    public class CapPlazosSemanasVM
    {
        public CapPlazosSemanasVM() { }
        public int SemanasPlazos { get; set; }
        public decimal TotalSemanal { get; set; }
        public decimal TotalInteresPlazo { get; set; }
        public decimal TotalCredito { get; set; }
    }
    #endregion

    #region Estado de cuenta 
    public class CreReciboPagoConektaVM
    {
        public CreReciboPagoConektaVM(){}
        public string NumCredito { get; set; }
        public string NombreCliente { get; set; }
        public string NumReferencia { get; set; }
        public string MontoPagar { get; set; }
        public string FechaVencimiento { get; set; }
        public string FilePath { get; set; }
        
        public bool Full { get; set; }
        public PDFResult PDFResult { get; set; }
        public string CodigoBarrasBase64 { get; set; }
    }
    public class CreEstadoCuentaVM
    {
        public CreEstadoCuentaVM() { this.amortizaciones = new List<CreECAmortizacionesVM>(); }

        public string nombrCliente { get; set; }
        public decimal montoCredito { get; set; }
        public decimal pendientePago { get; set; }
        public DateTime fechaCredito { get; set; }
        public string numCredito { get; set; }
        public string banco { get; set; }
        public string clabe { get; set; }
        public string respPDF { get; set; }
        public string logoPath { get; set; }
        public string FilePath { get; set; }
        public bool Full { get; set; }
        public PDFResult PDFResult { get; set; }
        public PDFResult PDFResultFull { get; set; }
        public List<CreECAmortizacionesVM> amortizaciones { get; set; }
    }
    public class CreECAmortizacionesVM
    {
        public CreECAmortizacionesVM() { }

        public int numPago { get; set; }
        public DateTime fechaVencimiento { get; set; }
        public decimal montoAPagar { get; set; }
        public string Estatus { get; set; }
        public bool Pendiente { get; set; }
        public DateTime fechaPago { get; set; }
        public decimal montoPagado { get; set; } 
        public decimal capitalPagado { get; set; }
        public decimal interesPagado { get; set; }
        public decimal saldoPendienteCapital { get; set; }
        public decimal saldoPendienteIntereses { get; set; }
        public int Id { get; set; }
        public int PagoAmortizacionId_FK { get; set; }
        public int PagoId_FK { get; set; }
    }
    #endregion
}