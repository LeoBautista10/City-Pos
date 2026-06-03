using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Sales.POS
{
   public enum PayJoyBalanceItemStatus
    {
        [Display(Name = "Error en Lote")]
        ErrorLot = -1,
        [Display(Name = "1 Creado")]
        Created =1,
        [Display(Name = "2 Conciliado")]
        Reconciled = 2,
        [Display(Name = "3 Diferencia en precio")]
        PriceDifference =3,
        [Display(Name = "4 Sin icket")]
        WithoutTicket = 4,
        [Display(Name = "5  Por ajustar")]
        ToAdjust = 5,
        [Display(Name = "6 No localizado")]
        NoFound =6,
        [Display(Name = "7 En otro almacen")]
        InOtherWarehouse = 7,
        [Display(Name = "8 Equipo sin factura ")]
        DeviceWithOutInvoice = 8,
        [Display(Name = "9 Suc. sin credenciales ")]
        BranchWithoutCredentials =9,
        [Display(Name = "10 Facturado ")]
        Invoiced =10,
        [Display(Name = "11 En tránsito ")]
        InTransit =11,//cuando se hace tma Y SE ESTA EN RESERVADO
        [Display(Name = "12 Diferencia en enganche")]
        DownPaymentDifference = 12,

    }
}
