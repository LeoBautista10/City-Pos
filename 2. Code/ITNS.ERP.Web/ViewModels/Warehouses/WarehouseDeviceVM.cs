using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class WarehouseDeviceVM
    {
        public WarehouseDeviceVM() { }
        public int Id { get; set; }
        public int WHS_WarehouseId_FK { get; set; }
        public int Cat_DeviceId_FK { get; set; }
        public virtual string Warehouse { get; set; }
        public virtual string Device { get; set; }
        public WarehouseDeviceVM(WarehouseDevice m) 
        {
            this.Id = m.Id;
            this.WHS_WarehouseId_FK = m.WHS_WarehouseId_FK;
            this.Cat_DeviceId_FK = m.Cat_DeviceId_FK;
            this.Warehouse = m.Warehouse.Code + " | " + m.Warehouse.Name;
            this.Device = m.Device.Name + " | " + m.Device.Serial;
        }

    }
}