using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CompanyDevices: CommonTableTrackingWithId
    {
        public CompanyDevices()
        {
            this.ExitNoteItem = new HashSet<ExitNoteItem>();
            this.ReceptionItemItems = new HashSet<ReceptionItemItems>();
            this.WarehouseDevice = new HashSet<WarehouseDevice>();
            this.SA_POSPaymentsMethod = new HashSet<SA_POSPaymentsMethod>();
        }
        public int CompanyId_FK { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsItInputOrOutput { get; set; }//Input=true OutPut=false
        
        public string Description { get; set; }
        
        public bool Active { get; set; }

        public string Serial { get; set; }
        public int? Bk_BankId_FK { get; set; }
        public int? TypeDevicesId_FK { get; set; }

        public virtual Company Company { get; set; }
        public virtual Bank Bank { get; set; }
        public virtual TypeDevices TypeDevices { get; set; }
        public virtual ICollection< ExitNoteItem> ExitNoteItem { get; set; }
        public virtual ICollection<ReceptionItemItems> ReceptionItemItems { get; set; }
        public virtual ICollection<WarehouseDevice> WarehouseDevice { get; set; }
        public virtual ICollection<SA_POSPaymentsMethod> SA_POSPaymentsMethod { get; set; }



    }
}
