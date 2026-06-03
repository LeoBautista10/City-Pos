using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory.Audit
{
    public class SerieReassignmentVM
    {
        public int SerieId { get; set; }
        public int ArticleId { get; set; }
        public int WarehouseId { get; set; }
    }
}