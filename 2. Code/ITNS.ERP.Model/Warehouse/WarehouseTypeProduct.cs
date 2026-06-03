namespace ITNS.ERP.Model
{
    public class WarehouseTypeProduct : CommonTableTracking
    {
        public WarehouseTypeProduct()
        {
        }

        public int WHS_WarehouseId_FK { get; set; }
        public int Sys_TypeProductId_FK { get; set; }

        public virtual Warehouse Warehouse { get; set; }
        public virtual TypeProduct TypeProduct { get; set; }
    }
}
