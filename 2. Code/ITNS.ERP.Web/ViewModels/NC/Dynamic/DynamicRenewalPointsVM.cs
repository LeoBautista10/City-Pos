using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Validations.NC;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NC.Dynamic
{
    public class DynamicRenewalPointsVM : IValidatableObject
    {
        public int Id { get; set; }

        public string NomConvenio { get; set; }
        public int ConvenioId { get; set; }

        public string NomSocio { get; set; }
        public int SocioId { get; set; }

        public int DinamicoId { get; set; }

        public int? Valor { get; set; }
        public int? Puntos { get; set; }

        public DynamicRenewalPointsVM() { }

        public DynamicRenewalPointsVM(Cre_DinamicoPuntosRenovacion DinamicoPuntosRenovacion)
        {
            this.Id = DinamicoPuntosRenovacion.Id;

            this.ConvenioId = DinamicoPuntosRenovacion.Cre_Dinamico.Cre_ConvenioId_FK;
            this.NomConvenio = DinamicoPuntosRenovacion.Cre_Dinamico.Cre_Convenio.Name;

            this.SocioId = DinamicoPuntosRenovacion.Cre_Dinamico.Cre_SocioId_FK;
            this.NomSocio = DinamicoPuntosRenovacion.Cre_Dinamico.Cre_Socio.Name;

            this.DinamicoId = DinamicoPuntosRenovacion.Cre_Dinamico_FK;


            this.Valor = DinamicoPuntosRenovacion.Valor;
            this.Puntos = DinamicoPuntosRenovacion.Puntos;


        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DynamicRenewalPointsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}