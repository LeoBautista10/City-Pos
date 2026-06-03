using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreArticuloCaracteristicasVM
    {
        public int Id { get; set; }
        public int ArticuloId_FK { get; set; }
        public int TipoProductoCaracteristicaId_FK { get; set; }
        public string Nombre { get; set; }
        public string Alias { get; set; }
        public string Valor { get; set; }

        public CreArticuloCaracteristicasVM() { }
    }
}