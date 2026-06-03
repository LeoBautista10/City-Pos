using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreCirculoCredito : CommonTableTrackingWithId
    {
        public int FolioConsulta { get; set; }
        public string FolioConsultaOtorgante { get; set; }
        public int ClaveOtorgante { get; set; }
        public string DeclaracionesConsumidor { get; set; }

        public int Cre_CC_Persona_FK { get; set; }
        public virtual CreCirculoCreditoPersona CC_Persona { get; set; }

        public int? Cre_CC_Cliente_FK { get; set; }
        public CreCliente CC_CreCliente { get; set; }

        public virtual ICollection<Cre_CirculoCreditoConsulta> CC_Consultas { get; set; }
        public virtual ICollection<Cre_CirculoCreditoCreditos> CC_Creditos { get; set; }
        public virtual ICollection<Cre_CirculoCreditoDomicilios> CC_Domicilios { get; set; }
        public virtual ICollection<Cre_CirculoCreditoEmpleos> CC_Empleos { get; set; }
        public virtual ICollection<Cre_CirculoCreditoScore> CC_Score { get; set; }

        public virtual ICollection<CreCredito> Credito { get; set; }

        public CreCirculoCredito() { }

    }
}
