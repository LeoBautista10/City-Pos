using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.MetaMap
{
    public class MetaMapOnDemandConfigurationVM
    {
        public MetaMapOnDemandConfigurationVM()
        {
            videoAgreement = new VideoAgreement();
        }
        public VideoAgreement videoAgreement { get; set; }
    }

    public class VideoAgreement
    {
        public string script { get; set; }
        public string language { get; set; }
    }

    public class ResponseOnDemandConfigurationVM
    {
        public string configurationId { get; set; }
    }

    public class MetaMapCreditInfoVM
    {
        public decimal Monto { get; set; }
        public string NumeroCredito { get; set; }
        public string Nombre { get; set; }
    }

    //Response MetaMap API GetConfigurationId
    public class MetaMapResponseConfigurationVM
    {
        public string ConfigurationId { get; set; }
    }

}
