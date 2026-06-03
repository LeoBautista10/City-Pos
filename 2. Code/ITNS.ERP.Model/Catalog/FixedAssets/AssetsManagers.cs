using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class AssetsManagers : CommonCat
    {

        public AssetsManagers()
        {
            this.Assets = new HashSet<Assets>();
            this.Des_AssetsTemExist = new HashSet<AssetsTemExist>();
            this.Ori_AssetsTemExist = new HashSet<AssetsTemExist>();
            this.AssetsServicesManager = new HashSet<AssetsServices>();
            this.AssetsServicesNotification = new HashSet<AssetsServices>();
        }
        public Company Company { get; set; }

        public virtual ICollection<Assets> Assets { get; set; }
        public virtual ICollection<AssetsTemExist> Des_AssetsTemExist { get; set; }
        public virtual ICollection<AssetsTemExist> Ori_AssetsTemExist { get; set; }
        public virtual ICollection<AssetsServices> AssetsServicesManager { get; set; }
        public virtual ICollection<AssetsServices> AssetsServicesNotification { get; set; }
        
    }
}
