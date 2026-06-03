using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Cre_MetaMapReferencia: CommonTableTrackingWithId
    {
        public Cre_MetaMapReferencia()
        {
            this.Transacciones = new HashSet<Cre_MetaMapTransacciones>();
        }
        public string Referencia { get; set; }
        public int SucursalId_FK { get; set; }
        public string MetaMapVerification_Id { get; set; }
        public string MetaMapVerificationVideoAgreement_Id { get; set; }

        public virtual ICollection<Cre_MetaMapTransacciones> Transacciones { get; set; }

        public virtual ICollection<CreCliente_MetaMap> CreCliente_MetaMap { get; set; }

    }
}
