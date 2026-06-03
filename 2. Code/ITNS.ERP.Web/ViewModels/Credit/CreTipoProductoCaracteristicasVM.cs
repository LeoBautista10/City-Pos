using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreTipoProductoCaracteristicasVM
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int TipoProductoId_FK { get; set; }

        public CreTipoProductoCaracteristicasVM() { }
        public CreTipoProductoCaracteristicasVM(CreTipoProductoCaracteristica m) {
            this.Id = m.Id;
            this.Descripcion = m.Descripcion;
            this.Nombre = m.Nombre;
            this.TipoProductoId_FK = m.TipoProductoId_FK;
        }
    }
}