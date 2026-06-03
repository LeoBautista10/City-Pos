using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class SPMachineEfficiencyVM
    {
        public SPMachineEfficiencyVM()
        {
        }
        #region Factura
        public string InvoiceFolio { get; set; }
        public string Artcile { get; set; }
        public DateTime Invoice_Date { get; set; }
        public string Currency { get; set; }
        public int Lot { get; set; }
        public decimal PIKQuantity { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal InvoiceSubtotal { get; set; }
        public decimal InvoiceSubtotal_MXN { get; set; }
        public decimal PickSubtotal_MXN { get; set; }
        #endregion

        #region Planeacion 
        public string PlannerFolio { get; set; }
        public string Machine { get; set; }
        public decimal Hours { get; set; }
        public decimal MachineCost { get; set; }
        public decimal MachineSubtotal { get; set; }
        #endregion

        #region Calculo 
        public decimal P_Sale { get; set; }
        public decimal P_Machine { get; set; }
        public decimal P_Contribution { get; set; }
        public decimal Total_Sale { get; set; }
        #endregion

        public SPMachineEfficiencyVM(SPMachineEfficiency sp, List<SPMachineEfficiency> List)
        {
            this.InvoiceFolio = sp.InvoiceFolio;
            this.Artcile = sp.Artcile;
            this.Currency = sp.Currency;
            this.Invoice_Date = sp.Invoice_Date;
            this.Quantity = sp.Quantity;
            this.UnitPrice = sp.UnitPrice;
            this.InvoiceSubtotal = sp.InvoiceSubtotal;
            this.PlannerFolio = sp.PlannerFolio;
            this.Machine = sp.Machine;
            this.Hours = sp.Hours;
            this.MachineCost = sp.MachineCost;
            this.MachineSubtotal = sp.MachineSubtotal;
            this.InvoiceSubtotal_MXN = sp.InvoiceSubtotal * sp.ExchangeRate;
            this.PickSubtotal_MXN =(sp.PIKQuantity*sp.UnitPrice) * sp.ExchangeRate;
            this.ExchangeRate = sp.ExchangeRate;
            this.Lot = sp.Lot;
            this.PIKQuantity = sp.PIKQuantity;

            this.Total_Sale = List.Select(s => new { s.InvoiceFolio, s.Artcile, s.InvoiceSubtotal, s.ExchangeRate })
                .Distinct().Sum(s => s.InvoiceSubtotal * s.ExchangeRate );

            decimal Venta = List.Where(s => s.InvoiceFolio == InvoiceFolio && s.Artcile == Artcile)
                .Select(s => new { s.InvoiceFolio, s.Artcile, s.InvoiceSubtotal, s.ExchangeRate })
                .Distinct().Sum(s => s.InvoiceSubtotal * s.ExchangeRate);

            this.P_Sale = (List.Where(s => s.InvoiceFolio == InvoiceFolio && s.Artcile == Artcile)
                .Select(s => new { s.InvoiceFolio, s.Artcile, s.InvoiceSubtotal, s.ExchangeRate })
                .Distinct().Sum(s => s.InvoiceSubtotal * s.ExchangeRate))/ Total_Sale;

            this.P_Machine = (this.MachineSubtotal)/ List.Where(s => s.InvoiceFolio == InvoiceFolio && s.Artcile == Artcile && s.PlannerFolio == PlannerFolio)
                .Select(s => new { s.InvoiceFolio, s.Artcile, s.MachineSubtotal, s.PlannerFolio  }).Sum(s => s.MachineSubtotal);

           decimal PTotal_Machine = (this.MachineSubtotal) / List.Where(s => s.InvoiceFolio == InvoiceFolio && s.Artcile == Artcile).Sum(s => s.MachineSubtotal);

            this.P_Contribution = (Venta * PTotal_Machine) / Total_Sale ;
        }

    }
}