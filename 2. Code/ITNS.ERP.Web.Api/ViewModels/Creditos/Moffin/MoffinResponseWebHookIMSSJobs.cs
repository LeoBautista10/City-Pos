using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.Moffin
{
    public class MoffinResponseWebHookIMSSJobs
    {
        public string status { get; set; }
        public MoffinResponse response { get; set; }
    }

    public class MoffinResponse
    {
        public string name { get; set; }
        public string nss { get; set; }
        public string curp { get; set; }
        public List<MoffinJobs> jobs { get; set; }    
    }
    public class MoffinJobs
    {
        public string terminationDate { get; set; } = null;
        public string startDate { get; set; } = null;
        public string income { get; set; } = null;
        public string entidadFederativa { get; set; } = null;
        public string contractor { get; set; } = null;
        public string contractorId { get; set; } = null; 

    }
}