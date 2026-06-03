using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.MetaMap
{
    public class MetaMapReferenciaVM
    {
        public int Id { get; set; }
        public string Referencia { get; set; }
        public string VerificationId { get; set; }
    }

    public class MetaMapRequestReferenciaVM
    {
        public MetaMapReferenciaVM MetaMapReference { get; set; }
        public int WarehouseId { get; set; }
        public int CreatedUserId { get; set; }
        public bool IsBiometricVerificacionId { get; set; }
    }

}
