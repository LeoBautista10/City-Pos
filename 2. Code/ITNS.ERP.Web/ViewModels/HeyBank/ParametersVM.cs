using ITNS.ERP.Model.HeyBank.CAAS;
using ITNS.ERP.Model.HeyBank.DAAS;
using ITNS.ERP.Model.HeyBank.DATR;
using ITNS.ERP.Model.HeyBank.TAAS;
using ITNS.ERP.Model.HeyBank.VAAS;
using ITNS.ERP.Web.Validations.HeyBank.DATR.Parameters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.HeyBank
{
    public class ParametersVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Valor { get; set; }
        public bool Encrypt { get; set; }

        public ParametersVM(){ }
        public ParametersVM(HeyBankDATRConfig DATRConfig)
        {
            this.Id = DATRConfig.Id;
            this.Nombre = DATRConfig.Nombre;
            this.Valor = DATRConfig.Valor;
            this.Encrypt = DATRConfig.Encrypt;
        }
        public ParametersVM(HeyBankTAASConfig TAASConfig)
        {
            this.Id = TAASConfig.Id;
            this.Nombre = TAASConfig.Nombre;
            this.Valor = TAASConfig.Valor;
            this.Encrypt = TAASConfig.Encrypt;
        }
        public ParametersVM(HeyBankVAASConfig VAASConfig)
        {
            this.Id = VAASConfig.Id;
            this.Nombre = VAASConfig.Nombre;
            this.Valor = VAASConfig.Valor;
            this.Encrypt = VAASConfig.Encrypt;
        }
        public ParametersVM(HeyBankDAASConfig DAASConfig)
        {
            this.Id = DAASConfig.Id;
            this.Nombre = DAASConfig.Nombre;
            this.Valor = DAASConfig.Valor;
            this.Encrypt = DAASConfig.Encrypt;
        }
        public ParametersVM(HeyBankCAASConfig CAASConfig)
        {
            this.Id = CAASConfig.Id;
            this.Nombre = CAASConfig.Nombre;
            this.Valor = CAASConfig.Valor;
            this.Encrypt = CAASConfig.Encrypt;
        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ParametersValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}