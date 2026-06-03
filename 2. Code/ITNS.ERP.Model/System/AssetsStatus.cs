using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class AssetsStatus
    {
        public AssetsStatus()
        {
            this.Assets = new HashSet<Assets>();
            this.AssetsServices = new HashSet<AssetsServices>();
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }

        public virtual ICollection<Assets> Assets { get; set; }
        public virtual ICollection<AssetsServices> AssetsServices { get; set; }

    }
}
