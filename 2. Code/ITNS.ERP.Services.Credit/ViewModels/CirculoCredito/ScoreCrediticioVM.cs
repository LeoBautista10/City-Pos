using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CirculoCredito
{
    public class ScoreCrediticioVM
    {
        public string folio { get; set; }
        public Persona persona { get; set; }
    }
    public class Persona : PersonaVM
    {
        public string nombres { get; set; }
    }
}
