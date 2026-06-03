namespace ITNS.ERP.Model
{
    public class WarehouseItem_Historical : CommonTableTracking
    {
        public WarehouseItem_Historical()
        {
        }
        public int Id { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public int WHS_WarehouseItemId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal Reserved { get; set; }
        public decimal Total { get; set; }
        public decimal AverageCost { get; set; }
        //LMX Guardar con sincronizador el Inventario(al actual agregar) (ID, LOTE, PO, Costo Esp, Subtotal)
        public int? ID_Lot { get; set; }
        public int? Lot { get; set; }
        public decimal? SpecificCost { get; set; }
        public decimal? Subtotal { get; set; }
        public int? PurchaseOrderId_FK { get; set; }
        public bool HistoricGeneral { get; set; }
         
         
        public virtual WarehouseItem WarehouseItem { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }
    }
}
