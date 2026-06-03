using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSItems:CommonTableTrackingWithId
    {
        public SA_POSItems()
        {
            this.SA_POSItemsLot = new HashSet<SA_POSItemsLot>();
            this.CFDI_InvoiceItem = new HashSet<CFDI_InvoiceItem>();
            this.SA_POSPayJoyBalanceItems = new HashSet<SA_POSPayJoyBalanceItems>();
            this.SA_POSHitBalanceItems = new HashSet<SA_POSHitBalanceItems>();
            this.SA_POSLessPagoBalanceItems = new HashSet<SA_POSLessPagoBalanceItems>();
        }
        public int SA_POSId_FK { get; set; }
        public int Cat_ItemId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
        public decimal? Discount { get; set; }
        public decimal? WithheldTax { get; set; }//Impuesto retenido
        public decimal? TransferTax { get; set; }//Impuesto trasladado
        public decimal? PercentageTransferTax { get; set; }//porcentaje Impuesto trasladado
        public decimal? PercentageWithheldTax { get; set; }//Porcentaje Impuesto retenido
        public decimal Total { get; set; }
        public decimal? QuantityReturn { get; set; }
        public decimal? TotalReturn { get; set; }
        public bool Cancelled { get; set; }
        public string PhoneNumber { get; set; }
        public bool ItIsAGift { get; set; }

        public int? Cat_CellPhoneMinutesId_FK { get; set; }
        public string AuthorizationCode { get; set; }///cuando son recargas/pago servicios/pago creditos, se manejan codigos de autorizacion
        public decimal? AverageCost { get; set; }
        public string External_SKU { get; set; }//se usuara para pagos de servicios/recargas

        public virtual SA_POS SA_POS { get; set; }
        public virtual Article Article { get; set; }
        public virtual CellPhoneMinutes CellPhoneMinutes { get; set; }
        public virtual ICollection<SA_POSItemsLot> SA_POSItemsLot { get; set; }
        public virtual ICollection<CFDI_InvoiceItem> CFDI_InvoiceItem { get; set; }
        public virtual ICollection<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItems { get; set; }
        public virtual ICollection<SA_POSHitBalanceItems> SA_POSHitBalanceItems { get; set; }
        public ICollection<SA_POSLessPagoBalanceItems> SA_POSLessPagoBalanceItems { get; set; }

    }
}
