using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreSocioTipoProductoVM
    {
        public int SocioId { get; set; }
        public string SocioNombre { get; set; }
        public List<CreArticuloCaracteristicasVM> Articulos { get; set; }

        public CreSocioTipoProductoVM() { Articulos = new List<CreArticuloCaracteristicasVM>(); }
    }
}