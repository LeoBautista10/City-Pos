using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.SafeUEM
{
    public class UnenrollVM
    {
        public UnenrollVM()
        {
            Devices = new Dictionary<string, string>();
        }
        public Dictionary<string, string> Devices { get; set; }
        public bool Wipe { get; set; }
        public bool Disown { get; set; }
    }
}
