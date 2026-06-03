namespace ITNS.ERP.Model
{
    public class PPInvoice_ReturnItemLot : CommonTableTrackingWithId
    {
        public PPInvoice_ReturnItemLot()
        {
        }

        public int PP_Invoice_ReturnItemId_FK { get; set; }
        public int WHS_WarehouseLotItemId_FK { get; set; }
        public decimal Quantity { get; set; }


        public virtual PPInvoice_ReturnItem PPInvoice_ReturnItem { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
    }
}