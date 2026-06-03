using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Validations.NC;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NC.Dynamic
{
    public class DynamicVM : IValidatableObject
    {
        public int Id { get; set; }

        public string NomCovenio { get; set; }
        public int ConvenioId { get; set; }

        public string NomSocio { get; set; }
        public int SocioId { get; set; }


        public decimal? PonderacionCliente { get; set; }
        public decimal? PonderacionCredito { get; set; }
        public decimal? PonderacionRenovacion { get; set; }

        public int DiasRetraso { get; set; }

        public decimal Total { get; set; }
        public DynamicVM(){ }
        public DynamicVM(Cre_Dinamico CreDinamico)
        {
            Id = CreDinamico.Id;

            NomCovenio = CreDinamico.Cre_Convenio.Name;
            ConvenioId = CreDinamico.Cre_ConvenioId_FK;

            NomSocio = CreDinamico.Cre_Socio.Name;
            SocioId = CreDinamico.Cre_SocioId_FK;


            PonderacionCliente = CreDinamico.PonderacionCliente;
            PonderacionCredito = CreDinamico.PonderacionCredito;
            PonderacionRenovacion = CreDinamico.PonderacionRenovacion;

            DiasRetraso = CreDinamico.DiasRestraso;

            Total = CreDinamico.PonderacionCliente + CreDinamico.PonderacionCredito + CreDinamico.PonderacionRenovacion;

        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DynamicVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

}