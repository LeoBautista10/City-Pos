using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory.Audit
{
    public class ItemsVM: AuditItemsVM
    {
      
        public IEnumerable<SerialData> SeriesData { get; set; }

        public ItemsVM() { }
    }

    public class SerialData
    {
        public int Whs_WarehouseLotItemId  { get; set; }
        public string Serial { get; set; }
    }

  
}