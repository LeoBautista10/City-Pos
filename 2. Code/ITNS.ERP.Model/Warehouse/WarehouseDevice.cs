using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class WarehouseDevice
    {
        public WarehouseDevice()
        {
        }
        public int Id { get; set; }
        public int WHS_WarehouseId_FK { get; set; }
        public int Cat_DeviceId_FK { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual CompanyDevices Device { get; set; }
    }
}
