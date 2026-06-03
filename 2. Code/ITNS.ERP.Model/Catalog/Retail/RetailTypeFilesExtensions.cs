using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RetailTypeFilesExtensions : CommonTableTrackingWithId
    {
        public RetailTypeFilesExtensions()
        {

        }
        public int RetailTypeFilesId_FK { get; set; }
        public int FileExtensionsId_FK { get; set; }
        public virtual RetailTypeFiles RetailTypeFiles { get; set; }
        public virtual FileExtensions FileExtensions { get; set; }
    }
}
