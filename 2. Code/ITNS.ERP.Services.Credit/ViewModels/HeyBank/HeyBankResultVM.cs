using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank
{

    public class HeyBankResultVM
    {
        public string code { get; set; }
        public string message { get; set; }
        public string data { get; set; }
        public HeyBankMetadataVM metadata { get; set; }
        public bool Succes { get; set; }

    }
    public class HeyBankResultVM<T>
    {
        public string code { get; set; }
        public string message { get; set; }
        public T data { get; set; }
        public HeyBankMetadataVM metadata { get; set; }
        public bool Succes { get; set; }
    }

    public class HeyBankListResultVM<T>
    {
        public string code { get; set; }
        public string message { get; set; }
        public List<T> data { get; set; }
        public HeyBankMetadataVM metadata { get; set; }
        public bool Succes { get; set; }

    }

}
