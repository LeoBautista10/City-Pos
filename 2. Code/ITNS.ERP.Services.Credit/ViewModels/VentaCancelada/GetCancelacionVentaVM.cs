using ITNS.ERP.Localization;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.VentaCancelada
{
    public class GetCancelacionVentaVM
    {
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        public int CreditoId { get; set; }
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string Plaza { get; set; }
        public string Sucursal { get; set; }
        public string Vendedor { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string IMEI { get; set; }
        public string CausaCanceacion { get; set; }
        public int? CreCatMotivoVentaCanceladaId_FK { get; set; }
        public string TextoCatalogoMotivoCancelacion { get; set; }
        public GetCancelacionVentaVM(Cre_VentaCancelada VentaCancelada)
        {
            this.FechaCreacion = VentaCancelada.Created_Date;
            this.FechaActualizacion = VentaCancelada.Modified_Date;
            this.CreditoId = VentaCancelada.CreditoId_FK;
            this.Division = VentaCancelada.Warehouse?.Division?.Name;
            this.Zona = VentaCancelada.Warehouse?.Zone?.Name;
            this.Estado = VentaCancelada.Warehouse?.City?.State?.Name;
            this.Ciudad = VentaCancelada.Warehouse?.City?.Name;
            this.Plaza = VentaCancelada.Warehouse?.Plaza?.Name;
            this.Sucursal = VentaCancelada.Warehouse?.Name;
            this.Vendedor = VentaCancelada.Vendedor.FullName;
            this.Marca = VentaCancelada.Marca;
            this.Modelo = VentaCancelada.Modelo;
            this.IMEI = VentaCancelada.IMEI;

            this.CausaCanceacion = VentaCancelada.CausaCancelacion;

            if (VentaCancelada.CreCatMotivoVentaCanceladaId_FK != null)
            {
                this.CreCatMotivoVentaCanceladaId_FK = VentaCancelada.CreCatMotivoVentaCanceladaId_FK;
                this.TextoCatalogoMotivoCancelacion = VentaCancelada.Motivo.Code + " | " + VentaCancelada.Motivo.CausaCancelacion;
            }

        }

    }

}


