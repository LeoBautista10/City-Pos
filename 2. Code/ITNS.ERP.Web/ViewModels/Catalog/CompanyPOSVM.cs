using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CompanyPOSVM
    {
        public CompanyPOSVM() { }
        
        public int? Arq_Postponed { get; set; }
        public string Arq_Time1 { get; set; }
        public string Arq_Time2 { get; set; }
        public string Arq_Time3 { get; set; }
        public string BC_Time1 { get; set; }
        public string BC_Time2 { get; set; }
        public int? MaximumDaysSwapPayJoy { get; set; }
        public int? DownPaymentPercentage { get; set; }
        public int? MassTransferDay { get; set; }  
        public int? DaysToPayOffTheDebt { get; set; }//Dias para pagar apartados
        public string TimePreInventory { get; set; }
        public int? InventoryDesviationPercentage { get; set; }
        public int? MassTransferRepositionDay { get; set; }//Dias de Reposición
        public int? MassTransferSaleDay { get; set; }//Dias de Búsqueda en solicitud de venta
        public string MassTransferJsonGroupId { get; set; }//Grupos permitidos en el surtido Transferencia masiva 
        public decimal? MaximumPaymentAmount_PayJoy { get; set; }///Monto Maximo de pagos semanalas PayJoys
        public List<int> MTGroupId { get; set; }
        public int? MaximumDaysCancel { get; set; }//Maixmo de dias permitidos para cancelar una venta
        public int? MaximumDaysReturn { get; set; }//Maixmo de dias permitidos para hacer uma devolucion

        public int? MaximumDaysCancelPayjoy { get; set; }
        public int? MaximumItemAutoSave { get; set; }
        public bool IsBranchBlocked { get; set; }
        public DayOfWeek? DayBlocked { get; set; }
        public decimal? MaximumAdjust_Audit { get; set; }///Monto Maximo de ajuste Auditoria
        public string Label_Sale { get; set; }
        public bool IsPrice_Fijo { get; set; }
        public string Label_LeyendTicket { get; set; }

        public int? MaximumBoxCutVal { get; set; }
        public int? MinimBoxCutVal { get; set; }

        public decimal MaxCouponAmount { get; set; } = 0;//Monto maximo por cupon
        public decimal MaxCouponPercentage { get; set; } = 0;//porcentaje maximo por cupon
        public bool SendTicket_WhatsApp { get; set; } = false;//enviar ticket por whatsapp
        public bool SendCupon_WhatsApp { get; set; } = false;//enviar cupon por whatsaap en ventas PJ
        public int? WHS_WarehouseIdOnline { get; set; }//se utiliza para establecer el ALmacen que tomaremos como tope de busqueda mediante la geolocalizacion
        public int? OnlineOrderOverdueWarningDays { get; set; }//se utiliza para marcar las ventas atrasadas en base a este parametro
        public bool ClosingPreinventory { get; set; }
        public int? PercentagePreinventory { get; set; }
        public int? PercentagePreinventory2 { get; set; }
        public CompanyPOSVM(Model.CompanyConfigPOS m)
        {
            this.Arq_Postponed = m.Arq_Postponed;
            this.Arq_Time1 = m.Arq_Time1;
            this.Arq_Time2 = m.Arq_Time2;
            this.Arq_Time3 = m.Arq_Time3;
            this.BC_Time1 = m.BC_Time1;
            this.BC_Time2 = m.BC_Time2;
            this.MaximumDaysSwapPayJoy = m.MaximumDaysSwapPayJoy;
            this.DownPaymentPercentage = m.DownPaymentPercentage;
            this.DaysToPayOffTheDebt = m.DaysToPayOffTheDebt;
            this.MassTransferDay = m.MassTransferDay;
            this.TimePreInventory = m.TimePreInventory;
            this.InventoryDesviationPercentage = m.InventoryDesviationPercentage;
            this.MassTransferRepositionDay = m.MassTransferRepositionDay;
            this.MassTransferSaleDay = m.MassTransferSaleDay;
            this.MassTransferJsonGroupId = m.MassTransferJsonGroupId;
            this.MTGroupId = new List<int>();
            if (m.MassTransferJsonGroupId != null && m.MassTransferJsonGroupId != "")
                this.MTGroupId = JsonConvert.DeserializeObject<List<int>>(m.MassTransferJsonGroupId);
            this.MaximumPaymentAmount_PayJoy = m.MaximumPaymentAmount_PayJoy;
            this.MaximumDaysCancel = m.MaximumDaysCancel;
            this.MaximumDaysReturn = m.MaximumDaysReturn;
            this.MaximumDaysCancelPayjoy = m.MaximumDaysCancelPayjoy;
            this.MaximumItemAutoSave = m.MaximumItemAutoSave;
            this.IsBranchBlocked = m.IsBranchBlocked;
            this.DayBlocked = m.DayBlocked;
            this.MaximumAdjust_Audit = m.MaximumAdjust_Audit;
            this.Label_Sale = m.Label_Sale;
            this.IsPrice_Fijo = m.IsPrice_Fijo;
            this.Label_LeyendTicket = m.Label_LeyendTicket;
            this.MaximumBoxCutVal = m.MaximumBoxCutVal;
            this.MinimBoxCutVal = m.MinimBoxCutVal;
            this.MaxCouponAmount = m.MaxCouponAmount;
            this.MaxCouponPercentage = m.MaxCouponPercentage;
            this.SendCupon_WhatsApp = m.SendCupon_WhatsApp;
            this.SendTicket_WhatsApp = m.SendTicket_WhatsApp;
            this.WHS_WarehouseIdOnline = m.WHS_WarehouseIdOnline_FK;
            this.OnlineOrderOverdueWarningDays = m.OnlineOrderOverdueWarningDays;
            this.ClosingPreinventory = m.ClosingPreinventory;
            this.PercentagePreinventory = m.PercentagePreinventory;
            this.PercentagePreinventory2 = m.PercentagePreinventory2;
        }

    }
}