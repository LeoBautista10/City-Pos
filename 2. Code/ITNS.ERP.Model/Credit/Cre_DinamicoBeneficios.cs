using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class Cre_DinamicoBeneficios : CommonTableTrackingWithId
    {
        public int Cre_Dinamico_FK { get; set; }
        public virtual Cre_Dinamico Cre_Dinamico { get; set; }

        public int Valor { get; set; }
        public int Enganche { get; set; }
        public int Intereses { get; set; }

    }
}
