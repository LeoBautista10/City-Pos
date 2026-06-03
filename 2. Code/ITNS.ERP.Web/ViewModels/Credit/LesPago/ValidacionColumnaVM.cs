using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class ValidacionColumnaVM
    {
        public int Id { get; set; }
        public string Columna { get; set; }
        public string Contexto { get; set; }
        public int Idx { get; set; }
        public TipoColumna Tipo { get; set; }
        public int TipoDato { get; set; }
        public string TipoColumna
        {
            get
            {
                var tipo = (TipoColumna)Enum.ToObject(typeof(TipoColumna), TipoDato);
                return tipo.ToString();
            }
        }


        public ValidacionColumnaVM() { }

        public ValidacionColumnaVM(string Columna, TipoColumna Tipo)
        {
            this.Columna = Columna;
            this.Tipo = Tipo;
        }
    }

    public enum TipoColumna
    {
        NoVacio = 01,
        Entero = 02,
        Decimal = 03,
        Fecha = 04
    }

}
