using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Labels
{
    public class RawMaterial
    {
        public string Code { get; set; }
        public string Desc { get; set; }
        public string Lote { get; set; }
        public string Quantity { get; set; }
        public decimal Width { get; set; }
        public decimal Long { get; set; }
        public string M2 { get; set; } 
        public decimal? Weight { get; set; }
        public  string Thickness { get; set; }
        public string DZA_DENS { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? WarehouseDeadline { get; set; }
        public DateTime? EntryDate { get; set; }
        public List<CourtRecord> CourtRecords { get; set; }


        public RawMaterial()
        {
            
        }

    }
}