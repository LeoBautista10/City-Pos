using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Models
{
    public class UsuarioInfo
    {
        public int CompanyId { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        
        public int? WarehouseId { get; set; }

        public UsuarioInfo() { }
    }
}