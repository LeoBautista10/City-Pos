using ITNS.ERP.Services.Credit.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Truora
{
    public class TruoraMediaProcessResultVM
    {
        public TruoraMediaProcessResultVM() { }
        public TruoraMediaProcessResultVM(TruoraMediaImageType truoraMediaImageType, string url)
        {
            this.ImageType = truoraMediaImageType;
            this.Url = url;
        }
        public TruoraMediaImageType ImageType { get; set; }
        public string Url { get; set; }
        //public string IneFrente { get; set; }
        //public string IneReverso { get; set; }
        //public string SalesConfirmationImage { get; set; }
    }

    #region API

    public class TruoraMediaApiResponseVM
    {
        public string media_id { get; set; }
        public string name { get; set; }
        public string media_type { get; set; }
        public string mime_type { get; set; }
        public int content_length { get; set; }
        public string status { get; set; }
        public string url { get; set; }
        public DateTime url_expiry { get; set; }
    }

    #endregion
}
