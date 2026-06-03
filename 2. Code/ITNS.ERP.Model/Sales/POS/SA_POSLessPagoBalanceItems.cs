using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSLessPagoBalanceItems : CommonTableTrackingWithId
    {
        public int SA_POSLessPagoBalanceId_FK { get; set; }

        public string IdMiembro { get; set; }
        public string NombreDelCliente { get; set; }
        public string NumeroDePedido { get; set; }
        public string NumeroDeTelefonoAntiguo { get; set; }
        public string NumeroDeTelefonoActual { get; set; }
        public string IdDispositivo { get; set; }
        public string ModeloDeCelular { get; set; }
        public decimal PrecioConIva { get; set; }
        public decimal PagoInicial { get; set; }
        public decimal MontoFinanciado { get; set; }
        public int PlazosPagados { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal Remanente { get; set; }
        public decimal MontoTotalDeLaDeuda { get; set; }
        public int PlanDePagos { get; set; }
        public bool EstaVencido { get; set; }
        public string MetodoDeFinanciamiento { get; set; }
        public DateTime FechaDeCompra { get; set; }
        public string Imei { get; set; }
        public string Tienda { get; set; }
        public string Vendedor { get; set; }
        public PayJoyBalanceItemStatus Status { get; set; }

        public int? SA_POSId_FK { get; set; }
        public int? SA_POSItemId_FK { get; set; }
        public int? Cat_ItemId_FK { get; set; }

        public int? WHS_BranchOfficeId_FK { get; set; }
        public int? DeviceFoundIn_WHS_BranchId_FK { get; set; }


        public SA_POSLessPagoBalance SA_POSLessPagoBalance { get; set; }
        public  SA_POS SA_POS { get; set; }
        public SA_POSItems SA_POSItems { get; set; }
        public Article Article { get; set; }
        public Warehouse Warehouse { get; set; }
        public Warehouse DeviceFound_Warehouse { get; set; }
    }
}
