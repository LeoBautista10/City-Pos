using ITNS.ERP.Model.System.enums.Sales.Logistic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model 
{
   public class LogisticOVProgram : CommonTableTrackingWithId
    {
        public LogisticOVProgram() { }

        public int SA_SaleItemId_FK { get; set; }
        public DateTime ProgramLoadDate { get; set; } 
        public string Carrier { get; set; }
        public string Driver { get; set; }
        public string Comment { get; set; } 
        public int Week { get; set; }
        public string NoCita { get; set; }

        public decimal? BoxSend { get; set; }
        public decimal? KgSend { get; set; }
        public decimal? KgForBox { get; set; } //Se calcula en automtico
        public decimal? BoxRecibed { get; set; }
        public decimal? KgRecibed { get; set; }
        public string Label { get; set; } //se genera en el inventario por lote 

        public LogisticOVStatus Status { get; set; } 
        public virtual SaleItem SaleItem { get; set; }
        public virtual User User { get; set; }
    }
}
