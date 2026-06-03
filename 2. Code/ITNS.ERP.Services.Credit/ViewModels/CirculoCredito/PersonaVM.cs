using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CirculoCredito
{
    public class PersonaVM
    {
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string fechaNacimiento { get; set; }
        public string RFC { get; set; }
        public DomicilioBase domicilio { get; set; }


    }
    public class DomicilioBase
    {
        public string direccion { get; set; }
        public string coloniaPoblacion { get; set; }
        public string delegacionMunicipio { get; set; }
        public string ciudad { get; set; }
        public string estado { get; set; }
        public string CP { get; set; }
    }
}
