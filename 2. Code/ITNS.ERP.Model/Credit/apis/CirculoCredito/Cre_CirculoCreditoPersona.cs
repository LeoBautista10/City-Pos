using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreCirculoCreditoPersona :CommonTableTrackingWithId
    {
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Nombres { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string RFC { get; set; }
        public string Nacionalidad { get; set; }

        public int? Cre_Cat_CC_ResidenciaId_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoResidencia CC_Residencia { get; set; }

        public int? Cre_Cat_CC_EstadoCivil_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoEstadoCivil CC_EstadoCivil { get; set; }

        public TipoSexo? Sexo { get; set; }
        public int? NumeroDependientes { get; set; }


        public virtual ICollection<CreCirculoCredito> CirculoCredito { get; set; }

        public CreCirculoCreditoPersona() { }

    }
}
