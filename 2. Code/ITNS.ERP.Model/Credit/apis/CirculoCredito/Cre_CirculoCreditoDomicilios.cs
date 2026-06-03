using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoDomicilios :CommonTableTrackingWithId
    {
        public string Direccion { get; set; }
        public string ColoniaPoblacion { get; set; }
        public string DelegacionMunicipio { get; set; }
        public string Ciudad { get; set; }
        public string Estado { get; set; }
        public string CP { get; set; }
        public DateTime? FechaResidencia { get; set; }
        public DateTime? FechaRegistroDomicilio { get; set; }
        public string NumeroTelefono { get; set; }
        public int? Cre_Cat_CC_TipoDomicilio_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoTipoDomicilio CC_TipoDomicilio { get; set; }

        public int? Cre_Cat_CC_TipoAsentamiento_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoTipoAsentamiento CC_TipoAsentamiento { get; set; }

        public int? Cre_CirculoCredito_FK { get; set; }

        public virtual CreCirculoCredito CirculoCredito { get; set; }

        public Cre_CirculoCreditoDomicilios() { }

    }
}
