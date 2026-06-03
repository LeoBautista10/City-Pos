using ITNS.ERP.Model.System.enums.Sales.Logistic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class LogisticAcuse : CommonTableTrackingWithId
    {
        public LogisticAcuse() { }
        public LogisticAcuseStatus Status { get; set; }
        public int SA_SaleItemId_FK { get; set; }
        public DateTime DateOfReceipt { get; set; }
        public string PurcharseOrder { get; set; }
        public decimal Box { get; set; }
        public decimal Kg { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Cost { get; set; }
        public int Folio { get; set; }

        public virtual SaleItem SaleItem { get; set; }
        public virtual User User { get; set; }
    }
}
