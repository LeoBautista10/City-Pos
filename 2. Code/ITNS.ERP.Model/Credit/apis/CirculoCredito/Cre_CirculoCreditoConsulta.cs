using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoConsulta : CommonTableTrackingWithId
    {
        public DateTime? FechaConsulta { get; set; }
        public string NombreOtorgante { get; set; }
        public string TelefonoOtorgante { get; set; }
        public string TipoCredito { get; set; }

        public int? Cre_Cat_CC_UnidadMonetaria_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoUnidadMonetaria CC_UnidadMonetaria { get; set; }

        public decimal? ImporteCredito { get; set; }
        public int? Cre_Cat_CC_TipoResponsabilidad_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoTipoResponsabilidad CC_TipoResponsabilidad { get; set; }

        public int? Cre_CirculoCredito_FK { get; set; }
        public virtual CreCirculoCredito CirculoCredito { get; set; }

        public Cre_CirculoCreditoConsulta() { }

    }
}
