using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CompanyConfigPOS : CommonTableTracking
    {
        public CompanyConfigPOS() { }

        public int Cat_CompanyId_FK { get; set; }
        public int Arq_Postponed { get; set; }
        public string Arq_Time1 { get; set; }
        public string Arq_Time2 { get; set; }
        public string Arq_Time3 { get; set; }
        public string BC_Time1 { get; set; }//hora de corte de caja automatico
        public string BC_Time2 { get; set; }// hora de notificacion sin deposito cortes de caja 0
        public int MassTransferDay { get; set; } //Dias maximos para la recepcion automatica 
        public int MaximumDaysSwapPayJoy { get; set; }//Maixmo de dias permitidos para ahacer swap payjoy
        public int DownPaymentPercentage { get; set; }//Porcentaje de enganche para apartados
        public int DaysToPayOffTheDebt { get; set; }//Dias para pagar apartados
        public string TimePreInventory { get; set; } // hora lanzar el PreInventario
        public int InventoryDesviationPercentage { get; set; }//Porcentaje de % de desviación de inventario
        public int MassTransferRepositionDay { get; set; }//Dias de Reposición
        public int MassTransferSaleDay { get; set; }//Dias de Búsqueda en solicitud de venta
        public string MassTransferJsonGroupId { get; set; }//Grupos permitidos en el surtido Transferencia masiva 
        public decimal MaximumPaymentAmount_PayJoy { get; set; }///Monto Maximo de pagos semanalas PayJoys
        public int MaximumDaysCancel { get; set; }//Maixmo de dias permitidos para cancelar una venta
        public int MaximumDaysCancelPayjoy { get; set; }//Maixmo de dias permitidos para cancelar una venta
        public int MaximumDaysReturn { get; set; }//Maixmo de dias permitidos para ahacer swap payjoy
        public int? MaximumItemAutoSave { get; set; }//Maximos de items al autoguardar
        public bool IsBranchBlocked{ get; set; } // se utiliza para activar el bloqueo de suscrsalkes cuando los inventarios no se han realizado
        public DayOfWeek? DayBlocked { get; set; } // es el dia en que bloqueara la auditoria 
        public decimal? MaximumAdjust_Audit { get; set; }///Monto Maximo de ajuste en la Auditoria
        public string Label_Sale { get; set; } // Se mostrar en la venta 
        public bool IsPrice_Fijo { get; set; } // Bit para manejar el bloqueo del precio
        public string Label_LeyendTicket { get; set; } // leyenda para el footer del ticket
        public int? MaximumBoxCutVal { get; set; }//Maixmo de % de diferencia en la captura del corte de caja 
        public int? MinimBoxCutVal { get; set; }//Minimo de % de diferencia en la captura del corte de caja 
        
        public decimal MaxCouponAmount { get; set; }//Monto maximo por cupon
        public decimal MaxCouponPercentage { get; set; }//porcentaje maximo por cupon
        public bool SendTicket_WhatsApp { get; set; }//enviar ticket por whatsapp
        public bool SendCupon_WhatsApp { get; set; }//enviar cupon por whatsaap en ventas PJ
        public int? WHS_WarehouseIdOnline_FK { get; set; }//se utiliza para establecer el ALmacen que tomaremos como tope de busqueda mediante la geolocalizacion
        public int? OnlineOrderOverdueWarningDays { get; set; }//se utiliza para marcar las ventas atrasadas en base a este parametro
        public bool ClosingPreinventory { get; set; } // bit acyivar el porcentage para el cierre de preinventario
        public int? PercentagePreinventory { get; set; } // porcentaje 1 preinventario 
        public int? PercentagePreinventory2 { get; set; } // porcentaje 2 preinventario 

        public virtual Company Company { get; set; }
    }
}
