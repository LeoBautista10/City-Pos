using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ExitNoteItem: CommonTableTrackingWithId
    {
        public ExitNoteItem() { }

        public int Sa_SaleItemId_FK { get; set; }
        public int Index { get; set; }
        public decimal NetWeight { get; set; }
        public decimal? Tara { get; set; }
        public decimal TotalWeight { get; set; }
        public bool Completed { get; set; }
        public decimal? UnitPrice { get; set; }
        public string FileNetWeigth { get; set; }
        public string FileTare { get; set; }
        public int? WeighingMachineId_FK { get; set; }
        public string Comments { get; set; }

        public virtual SaleItem SaleItem { get; set; }
        public  virtual CompanyDevices CompanyDevices { get; set; }

    }
}
