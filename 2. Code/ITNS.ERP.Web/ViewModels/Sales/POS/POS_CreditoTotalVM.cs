using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POS_CreditoTotalVM : POSCreditPayJoyVM
    {

        public int? CreditoId { get; set; }
        public int? ClienteId { get; set; }
        public string ClienteNombreCompleto { get; set; }
        public int? CurrentCompanyId { get; set; }
        public List<POSItemsVM> PosItems { get; set; }
        public int OperationType { get; set; }
        public List<int> Amortizaciones { get; set; }
        public List<decimal> PagoAmortizacion { get; set; }

        public decimal? MontoAFinanciar { get; set; } = 0;
        public int? Semanas { get; set; }
        public decimal? PagoInicial { get; set; } = 0;
        public decimal? PagoAdicional { get; set; } = 0;
        public decimal? PagoSemanal { get; set; } = 0;
        public decimal? TotalCredito { get; set; } = 0;
        public decimal? Intereses { get; set; } = 0;
        public decimal? Capital { get; set; } = 0;
        public int? DiaPago { get; set; } = 0;
        public decimal? MontoPagoComisiones { get; set; } = 0;
        public decimal? MontoPagoDiferencial { get; set; } = 0;
        public decimal? PrecioVentaEquipo { get; set; } = 0;
        public decimal? PrecioLista { get; set; } = 0;
        public decimal PorcentajeEnganche { get; set; }
        public decimal? InteresOrdinarioAnual { get; set; } = 0;

        public CreCliente_MetaMap MetaMap { get; set; }
        public string VideoAgreementConfigurationId { get; set; }
        public string MetaMapReferencia { get; set; }
        public int MetaMapReferenciaId { get; set; }
        public string MetaMapVerificationId { get; set; }
        public int MetaMapInterval { get; set; }
        public int MetaMapVideoInterval { get; set; }
        public int MetaMapVideoAttempts { get; set; }
        public int CreditStep { get; set; }

        public int RetailTypeSaleId { get; set; }

        public string EquipoAdquirido_Descripcion { get; set; }
        public string EquipoAdquirido_IMEI { get; set; }

        public string EquipoSwap_Descripcion { get; set; }
        public string EquipoSwap_IMEI { get; set; }

        public bool SalesWithin_Soriana { get; set; } = false;

        public string SalesConfirmationProcessId { get; set; }
        public int SalesConfirmationInterval { get; set; }

        public int IdentityVerificationProvider { get; set; }

        public string CLABE_STP { get; set; }
        public string Ref_Oxxo { get; set; }

        public POS_CreditoTotalVM(Model.SA_POSCreditPayJoy pj)
        {

            this.SA_POSId = pj.SA_POSId_FK;
            this.Folio = pj.Folio;
            this.DownPaymentAmount = pj.DownPaymentAmount;
            this.WeeklyAmount = pj.WeeklyAmount;
            this.TotalAmount = pj.TotalAmount;
            this.WeeksToSettlePayment = pj.WeeksToSettlePayment;
            this.TAG = pj.TAG;
            this.IMEI = pj.IMEI;


            this.PhoneNumber = pj.SA_POS.Prospect?.PhoneNumber;
            this.Email = pj.SA_POS.Prospect?.Email;
            this.ProspectName = pj.SA_POS.Prospect?.Name;
            this.PhoneNumber_Chip = pj.PhoneNumber;

        }
        public POS_CreditoTotalVM() { SalesWithin_Soriana = false; }
    }

    
}