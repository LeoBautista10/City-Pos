using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public  class SPMachineEfficiency
    {
        public SPMachineEfficiency()
        {
        }
        #region Factura
        public string InvoiceFolio { get; set; }
        public string Currency { get; set; }
        public DateTime Invoice_Date { get; set; }
        public decimal ExchangeRate { get; set; }
        public string Artcile { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal InvoiceSubtotal { get; set; }
        public string PlannerFolio { get; set; }
        public int Lot { get; set; }
        public decimal PIKQuantity { get; set; }
        public string Machine { get; set; }
        public decimal Hours { get; set; }
        public decimal MachineCost { get; set; }
        public decimal MachineSubtotal { get; set; }
        #endregion
      
    }
}
