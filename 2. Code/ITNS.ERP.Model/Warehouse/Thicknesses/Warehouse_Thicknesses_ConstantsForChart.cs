using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Warehouse_Thicknesses_ConstantsForChart : CommonTableTrackingWithId
    {
        public Warehouse_Thicknesses_ConstantsForChart()
        {
        }

        public int Number { get; set; }
        public decimal Constants { get; set; }
    }
}
