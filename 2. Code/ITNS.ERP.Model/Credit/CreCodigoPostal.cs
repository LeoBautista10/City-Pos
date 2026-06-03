using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCodigoPostal : CommonTableTrackingWithId
    {
        public int CodigoPostal { get; set; }
        public int ColoniaId { get; set; }
        public string ColoniaNombre { get; set; }

        public int? Cat_CityId_FK { get; set; }
        public int? Cat_StateId_FK { get; set; }

    }

}
