using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PolicyProcessType : CommonTableTrackingWithId
    {

        public PolicyProcessType()
        {
            this.SyncPOL = new HashSet<SyncPOL>();
            this.ManualPolicy = new HashSet<ManualPolicy>();
        }

        public int Code { get; set; }
        public string Description { get; set; }
        public int ChargeAccount { get; set; }
        public int SubscriptionAccount { get; set; }
        public virtual ICollection<SyncPOL> SyncPOL { get; set; }
        public virtual ICollection<ManualPolicy> ManualPolicy { get; set; }

    }


    public enum AccountingPolicyProcessType
    {
        Facturacion = 100,
        CostoDeVenta = 101,
        FacturacionAnticipo = 104,
        FacturacionServicio = 105,
        NotaCreditoDevolucion = 110,
        CancelacionFactura = 111,
        RecepcionDeMaterial = 120,
        ValeAlmacen = 130,
        ValeRegreso = 131,
        CierreTIR = 180,
        CxC = 190,
        NotaCreditoDescuento = 200,
        FacturaProveedor = 220,
        Bancos = 240,
        TransferenciaAlmacenes = 310,
        AjusteAlmacen = 320,
        ConversionMP = 410,
        PolizaDeCancelacion = 910,
    }

}

