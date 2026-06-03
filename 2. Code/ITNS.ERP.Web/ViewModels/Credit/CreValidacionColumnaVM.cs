using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreValidacionColumnaVM
    {
        public int Id { get; set; }
        public string Columna { get; set; }
        public string Contexto { get; set; }
        public int Idx { get; set; }
        public ValidacionTipoColumna TipoValidacion { get; set; }

        public CreValidacionColumnaVM() { }

        public CreValidacionColumnaVM(CreValidacionColumna m) {
            this.Id = m.Id;
            this.Columna = m.Columna;
            this.Contexto = m.Contexto;
            this.TipoValidacion = m.TipoValidacion;
        }

        public CreValidacionColumnaVM(string Columna, string Contexto)
        {
            this.Columna = Columna;
            this.Contexto = Contexto;
            this.TipoValidacion = ValidacionTipoColumna.NoVacio;
        }
    }

    

}
