using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank
{
    public class HeyBankMetadataVM
    {
        public HeyBankMetadataPaginationVM pagination { get; set; }

    }
    public class HeyBankMetadataPaginationVM
    {
        public int page { get; set; }
        public int size { get; set; }
        public int total { get; set; }
        public int items { get; set; }
    }
}
