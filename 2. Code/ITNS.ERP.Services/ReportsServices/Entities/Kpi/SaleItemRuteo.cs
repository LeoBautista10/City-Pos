using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Kpi
{
    public  class SaleItemRuteo
    {
        /// se agrega para reporte 
        public DateTime? ProgramLoadDate { get; set; }
        public string VehicleIdentification { get; set; }
        public string Seller { get; set; }
        public string Company { get; set; }
        public string Warehouse { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string PickingFolio { get; set; }
        public string Lot { get; set; }
        public string SaleFolio { get; set; }
        public DateTime CommitmentDate { get; set; }
        public decimal Quantity { get; set; }
        public string Group { get; set; }
        public string CustomerName { get; set; }
    }
}
