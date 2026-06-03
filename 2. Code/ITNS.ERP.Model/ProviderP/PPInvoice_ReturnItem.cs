using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PPInvoice_ReturnItem : CommonTableTrackingWithId
    {
        public PPInvoice_ReturnItem()
        {
            this.PPInvoice_ReturnItemLot = new HashSet<PPInvoice_ReturnItemLot>();
        }

        public int PP_Invoice_ReturnId_FK { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Quantity { get; set; }
        public decimal Received { get; set; }
        public decimal ToReturn { get; set; }


        public virtual PPInvoice_Return PPInvoice_Return { get; set; }
        public virtual Article Article { get; set; }
        public virtual ICollection<PPInvoice_ReturnItemLot> PPInvoice_ReturnItemLot { get; set; }
    }
}