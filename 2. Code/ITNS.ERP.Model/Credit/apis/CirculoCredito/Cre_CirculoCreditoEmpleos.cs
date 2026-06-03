using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoEmpleos : CommonTableTrackingWithId
    {
        public int Id { get; set; }
        public string NombreEmpresa { get; set; }
        public string Direccion { get; set; }
        public string ColoniaPoblacion { get; set; }
        public string DelegacionMunicipio { get; set; }
        public string Ciudad { get; set; }
        public string Estado { get; set; }
        public string CP { get; set; }
        public string NumeroTelefono { get; set; }
        public string Extension { get; set; }
        public string Fax { get; set; }
        public string Puesto { get; set; }
        public DateTime? FechaContratacion { get; set; }
        public int? Cre_Cat_CC_UnidadMonetaria_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoUnidadMonetaria CC_UnidadMonetaria { get; set; }
        public decimal? SalarioMensual { get; set; }
        public DateTime? FechaUltimoDiaEmpleo { get; set; }
        public DateTime? FechaVerificacionEmpleo { get; set; }

        public int? Cre_CirculoCredito_FK { get; set; }
        public virtual CreCirculoCredito CirculoCredito { get; set; }

        public Cre_CirculoCreditoEmpleos() { }

    }
}
