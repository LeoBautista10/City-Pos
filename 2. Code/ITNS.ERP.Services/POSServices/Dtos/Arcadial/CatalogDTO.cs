using ITNS.ERP.Model.System.enums.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.Arcadial
{
    public class CatalogDTO
    {
        public RespuestaCatalogo RespuestaCatalogo { get; set; }
    }

    public class Producto
    {
        public string SkuCode { get; set; }
        public string Grupo { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public decimal Comision { get; set; }
        public string Operador { get; set; }
        public string Categoria { get; set; }
        public decimal CostoTransaccion { get; set; }
        public bool Activo { get; set; }
        public decimal CostoCadena { get; set; }
        public decimal PrecioSugerido { get; set; }
        public bool PrecioFijo { get; set; }
        public double  MontoMinimo { get; set; }
        public double MontoMaximo { get; set; }
        public bool TieneConsulta { get; set; }
        public bool Cancelable { get; set; }
        public string Vigencia { get; set; }
        public SupplierTAE SupplierTAE { get; set; }
    }


    public class RespuestaCatalogo
    {
        public Respuesta Respuesta { get; set; }
        public List<Producto> Productos { get; set; }
    }
}
