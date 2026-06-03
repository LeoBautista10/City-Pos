using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.ServiceStatus
{
    public class ServiceStatusParametersVM
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Activo { get; set; }
        public ServiceStatusParametersVM(CreParametros parametros)
        {
            this.Id = parametros.Id;
            this.Nombre = parametros.Nombre;
            this.Activo = parametros.Activo;

        }
    }
}