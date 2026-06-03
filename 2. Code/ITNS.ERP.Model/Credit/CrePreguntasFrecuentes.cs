using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CrePreguntasFrecuentes : CommonTableTrackingWithId
    {
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }
        public string ImgPath { get; set; }
        public bool Activo { get; set; }

    }
}
