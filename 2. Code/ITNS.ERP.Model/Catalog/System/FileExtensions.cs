using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class FileExtensions : CommonCat
    {
        public FileExtensions()
        {
            this.RetailTypeFilesExtensions = new HashSet<RetailTypeFilesExtensions>();
        }
        public virtual Company Company { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<RetailTypeFilesExtensions> RetailTypeFilesExtensions { get; set; }
    }
}
