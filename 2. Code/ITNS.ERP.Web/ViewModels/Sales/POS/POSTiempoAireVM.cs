using ITNS.ERP.Model.System.enums.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSTiempoAireVM
    {
        public string Operador { get; set; }
        public SupplierTAE? SupplierTAE { get; set; }
        public List<POSTiempoAireCategoria> Categorias { get; set; }


        public POSTiempoAireVM() { }

    }

    public class POSTiempoAireCategoria
    {
        public string Categoria { get; set; }
        public SupplierTAE? SupplierTAE { get; set; }/// lo utlizo para hit
        public string Sku { get; set; } /// lo utlizo para hit
        public string Operador { get; set; }
        public List<POSTiempoAireItemsVM> Items { get; set; }
    }

    public class POSTiempoAireItemsVM
    {
        public int? Id { get; set; }
        public string Categoria { get; set; }
        public string Descripcion { get; set; }
        public string Giro { get; set; }
        public string Grupo { get; set; }
        public string InformacionAdicional { get; set; }
        public double MontoMaximo { get; set; }
        public double MontoMinimo { get; set; }
        public string Operador { get; set; }
        public decimal Precio { get; set; }
        public string Sku { get; set; }
        public string TipoProducto { get; set; }
        public string Vigencia { get; set; }
        public string SkuHit { get; set; }
        public SupplierTAE? SupplierTAE { get; set; }

        public POSTiempoAireItemsVM() { }
    }
}