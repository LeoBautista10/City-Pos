using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreCandadoArticuloVM 
    {
        public List<CreCandadoVM> Candados { get; set; }
        public List<CreArticuloVM> Articulos{ get; set; }

        public CreCandadoArticuloVM(List<CreCandadoVM> ListaCandados, List<CreArticuloVM> ListaArticulos )
        {
            Candados = ListaCandados;
            Articulos = ListaArticulos;
        }

        public CreCandadoArticuloVM()
        {
            Candados = new List<CreCandadoVM>();
            Articulos = new List<CreArticuloVM>();
        }

    }

}
