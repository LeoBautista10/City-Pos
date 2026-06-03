using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CirculoCredito
{
    public class CirculoCreditoFicoExtendedVM
    {
        public string folio { get; set; }
        public FicoExtendedPersonaVM persona { get; set; }
    }
    public class FicoExtendedPersonaVM: PersonaVM
    {
        public string nombres { get; set; }
    }
}
