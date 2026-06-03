using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Bird
{
    public class SendPublicidadVM
    {
        public ReceiverVM receiver { get; set; }
        public BodyPublicidad body { get; set; }
    }
    public class BodyPublicidad
    {
        public string type { get; set; }
        public PublicidadImageVM image { get; set; }
    }
    public class PublicidadImageVM
    {
        public List<PublicidadImagesVM> images { get; set; }
    }
    public class PublicidadImagesVM
    {
        public string altText { get; set; }
        public string mediaUrl { get; set; }
    }
}
