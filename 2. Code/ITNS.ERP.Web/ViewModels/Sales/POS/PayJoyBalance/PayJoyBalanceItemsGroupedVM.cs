using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS.PayJoyBalance
{
    public class PayJoyBalanceItemsGroupedVM
    {
       public DateTime FechaDetransaccion { get; set; }
       public string Almacen { get; set; } 
        public string Credencial { get; set; }
       public string Serie { get; set; }
       public string Ticket { get; set; }
       public decimal? PrecioDeVentaPayJoy { get; set; }
       public decimal? PrecioDeVentaAzul { get; set; }
       public decimal? DiferenciaEnVenta { get; set; }
        
        public decimal? EnganchePayJoy { get; set; }
        public decimal?  EngancheAzul { get; set; }
       public decimal? DiferenciaEnEnganche { get; set; }
        
        
       public decimal? CreditoPayJoy { get; set; }
       public decimal? CreditoAzul { get; set; }
       public decimal? DiferenciaEnCredito { get; set; }
        

        public decimal? DescuentoPayJoy { get; set; }

      public decimal?  DescuentoAzul { get; set; }
        public decimal? DiferenciaEnDescuentos { get; set; }
        public string Cliente { get; set; }
        public string Tipo { get; set; }
        public string ÚltimoMovimiento { get; set; }
        public string Dispositivo { get; set; }
        public string TAGPOS { get; set; }
        public string FamiliaDelDispositivo { get; set; }
        public string ModeloDelDispositivo { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string IdDelVendedor { get; set; }
        public string Vendedor { get; set; }
        public int Meses { get; set; }
        public string Caso { get; set; }

        public PayJoyBalanceItemsGroupedVM(Model.SA_POSPayJoyBalanceItems i) {
            this.FechaDetransaccion = i.TransactionTime;


            this.Almacen = i.SA_POS?.Warehouse.Name;
            this.Credencial = i.MerchantName;
            this.Serie = i.Imei;
            this.Ticket = i.SA_POS?.Folio;
            this.PrecioDeVentaPayJoy = i.OwedByPayJoy;
            this.PrecioDeVentaAzul = i.SA_POS?.SA_POSCreditPayJoy.TotalAmount;
            this.DiferenciaEnVenta = this.PrecioDeVentaPayJoy - this.PrecioDeVentaAzul;

        //this. EnganchePayJoy =i.
        //this. EngancheAzul =i.
        //this. DiferenciaEnEnganche =i.


        //this. CreditoPayJoy =i.
        //this. CreditoAzul =i.
        //this. DiferenciaEnCredito =i.


        //this. DescuentoPayJoy =i.

        //this. DescuentoAzul =i.
        //this. DiferenciaEnDescuentos =i.
        //this. Cliente =i.
        //this. Tipo =i.
        //this. ÚltimoMovimiento =i.
        //this. Dispositivo =i.
        //this. TAGPOS =i.
        //this. FamiliaDelDispositivo =i.
        //this. ModeloDelDispositivo =i.
        //this. Email =i.
        //this. Telefono =i.
        //this. IdDelVendedor =i.
        //this. Vendedor =i.
        //public int Meses =i.
        //this. Caso =i.

    }
    public PayJoyBalanceItemsGroupedVM() { }

    }
}