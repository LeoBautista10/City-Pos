using ITNS.ERP.Model.System.enums.Creditos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ITNS.ERP.Services.Credit.ViewModels.ImagenesAdicionales
{
    public class ImagenAdicionalResponseVM
    {
        public bool Valido { get; set; }
        public string Mensaje { get; set; }
        public string UrlRuta { get; set; }
        public string IdReferencia { get; set; }
        public List<ImagenAdicionalItemResponseVM> ImagenAdicionalItemResponseList { get; set; }
    }

    public class ImagenAdicionalItemResponseVM
    {
        public ImagenesAdicionalesTagEnum ImagenTag { get; set; }
        public string ImagenReferencia { get; set; }
    }
    public class ImagenAdicionalSaveVM
    {
        public string IdReferencia { get; set; }
        public List<ImagenAdicionalItemSaveVM> ImagenesAdicionalesList { get; set; }
    }
    public class ImagenAdicionalItemSaveVM
    {
        public int? Id { get; set; }
        public ImagenesAdicionalesTagEnum ImagenTag { get; set; }
        public HttpPostedFileBase Imagen { get; set; }
    }

}
