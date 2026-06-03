using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.CirculoCredito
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