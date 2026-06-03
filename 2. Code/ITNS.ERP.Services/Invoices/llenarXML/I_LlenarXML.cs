using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Stamped.llenarXML
{
    interface I_LlenarXML
    {
        string Url_Initial { get; set; }
        string Url_Final { get; set; }
        double VersionCfdi { get; set; }
        string FolioInvoice { get; set; }
        RingingData DataInvoice { get; set; }
        string PathCer { get; set; }
        string PathKey { get; set; }
        string PrivateKey { get; set; }

        
    }
}
