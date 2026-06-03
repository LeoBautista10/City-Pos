using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RWarehouseVM
    {
        public string CodigoSucursal { get; set; }
        public string NombreSucursal { get; set; }
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Estado { get; set; }

        public string Ciudad { get; set; }
        public string Plaza { get; set; }
        public string TipoSucusal { get; set; }
        public bool Activo { get; set; }
        public string Convenio { get; set; }
        public string Socio { get; set; }
        public string PlantillaCredito { get; set; }
        public RWarehouseVM(){ }
        public RWarehouseVM(Warehouse Sucursal)
        {
            this.CodigoSucursal = Sucursal?.Code;
            this.NombreSucursal = Sucursal?.Name;
            this.Division = Sucursal.Division?.Name;
            this.Zona = Sucursal?.Zone?.Name;
            this.Estado = Sucursal?.City.State?.Name;
            this.Ciudad = Sucursal?.City?.Name;
            this.Plaza = Sucursal.Plaza?.Name;
            this.TipoSucusal = $"{Sucursal?.BranchType?.Name??string.Empty} - {Sucursal?.TypeWarehouse?.Name ?? string.Empty}";
            this.Activo = Sucursal.Active;
            this.Convenio = Sucursal?.Cre_Convenio?.Name;
            this.Socio = Sucursal?.Cre_Socio?.Name;
            this.PlantillaCredito = Sucursal?.CreTemplateCredito?.Name;

        }

    }
}
