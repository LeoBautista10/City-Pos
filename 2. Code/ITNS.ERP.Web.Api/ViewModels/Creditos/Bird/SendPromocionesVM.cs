using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.Bird
{
    public class SendPromocionesVM
    {
        public ReceiverVM receiver { get; set; }
        public BodyPromociones body { get; set; }
    }
    public class BodyPromociones
    {
        public string type { get; set; }
        public Image image { get; set; }
    }



    public class Image
    {
        public List<Images> images { get; set; }
    }

    public class Images
    {
        public string altText { get; set; }
        public string mediaUrl { get; set; }
    }

}