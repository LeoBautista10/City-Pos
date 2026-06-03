using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreReferencias : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public string ApPaterno { get; set; }
        public string ApMaterno { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public bool Activo { get; set; }

        public string Calle { get; set; }
        public string Colonia { get; set; }
        public string NumeroExterior { get; set; }
        public string NumeroInterior { get; set; }
        public string CalleReferencia { get; set; }
        public string CodigoPostal { get; set; }




        public int ClienteId_FK { get; set; }
        public virtual CreCliente Cliente { get; set; }

        public int? Cat_CityId_FK { get; set; }
        public virtual City City { get; set; }

    }

}
