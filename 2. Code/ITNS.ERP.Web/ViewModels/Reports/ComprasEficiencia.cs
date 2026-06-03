using System;

namespace ITNS.ERP.Web.ViewModels.Reports
{
    public class ComprasEficiencia
    {
        public string Warehouse { get; set; }
        public int Reception { get; set; }
        public DateTime Date_PO { get; set; }
        public DateTime Date_PO_Required { get; set; }
        public DateTime Date_Reception { get; set; }
        public decimal Divider { get; set; }
        public decimal Dividend { get; set; }
        public decimal Quantity { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Cost { get; set; }
        public decimal Percentage { get; set; }
    }
}