using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class RetailTypeFiles:CommonCat
    {
        public RetailTypeFiles()
        {
            this.RetailTypeSaleFiles = new HashSet<RetailTypeSaleFiles>();
            this.SA_POSAuditFiles = new HashSet<SA_POSAuditFiles>();
            this.RetailTypeFilesExtensions = new HashSet<RetailTypeFilesExtensions>();
        }

        public virtual Company Company { get; set; }
        public virtual ICollection<RetailTypeSaleFiles> RetailTypeSaleFiles { get; set; }
        public virtual ICollection<SA_POSAuditFiles> SA_POSAuditFiles { get; set; }
        public virtual ICollection<RetailTypeFilesExtensions> RetailTypeFilesExtensions { get; set; }
    }
}
