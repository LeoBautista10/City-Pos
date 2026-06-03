using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Credito
{
    public class dtoEvalData
    {
        public int ClienteId_FK { get; set; }
        public string Nombre { get; set; }
        public string ApPaterno { get; set; }
        public string ApMaterno { get; set; }
        public string CURP { get; set; }
        public string INE { get; set; }
        public string RFC { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public bool Activo { get; set; }
        public int? CreditoPreAutorizadoId { get; set; }

        public bool TieneCreditoPreAutorizado { get 
            {
                return CreditoPreAutorizadoId != null && CreditoPreAutorizadoId > 0;
            } 
        }
        public string NombreCompleto
        {
            get
            {
                return String.Format("{0} {1} {2}", this.Nombre, this.ApPaterno, string.IsNullOrEmpty(this.ApMaterno) ? string.Empty : this.ApMaterno);
            }
        }

        public string CreditoSucursal { get; set; }
        public bool EnBuroInterno { get; set; }

        public bool Vigencia_INE { get; set; }
        public bool TieneCreditoActivo { get; set; }


    }
}
