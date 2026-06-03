using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Validations.NC;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NC.Dynamic
{
    public class DynamicClientPointsVM 
    {
        public int Id { get; set; }
        public string Valor { get; set; }
        public int? Puntos { get; set; }


        public DynamicClientPointsVM() { }
        public DynamicClientPointsVM(Cre_DinamicoPuntosCliente DinamicoPuntosCliente)
        {
            this.Id = DinamicoPuntosCliente.Id;
            this.Valor = DinamicoPuntosCliente.Valor;
            this.Puntos = DinamicoPuntosCliente.Puntos;
        }

    }

    public class DynamicClientPointsGroupVM : IValidatableObject
    {
        public CriterioEvaluacionCliente Criterio { get; set; }
        public int CriterioValor { get; set; }
        public string CriterioNombre { get; set; }

        public string TipoDato { get; set; }

        public bool IsRango { get; set; }
        public List<DynamicClientPointsVM> Items { get; set; } = new List<DynamicClientPointsVM>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DynamicClientPointsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }

}