using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Credit
{
    public class SocioCreditVM:GenericCatalogVM, IValidatableObject
    {
      
        public int? Cre_ConvenioId { get; set; }
        public string NameConvenio { get; set; }
        public string Email { get; set; }
        public List<int> ConveniosId { get; set; }

        public List<string> ConveniosTxt { get; set; }
        public SocioCreditVM() { }
        public SocioCreditVM(Cre_Socio socio)
        {
            this.Id = socio.Id;
            this.Code = socio.Code;
            this.Name = socio.Name;
            this.Description = socio.Description;
            this.Active = socio.Active;
            this.Email = socio.Email;
            //this.Cre_ConvenioId = socio.Cre_ConvenioIdFk;
            //this.NameConvenio = socio.Cre_Convenio.Name;

            var _convenios= new List<int>();
            var _convenisoTxt = new List<string>();
            if(socio.Cre_SocioConvenios!=null)
            {
                _convenios=socio.Cre_SocioConvenios.Select(a => a.Cat_Cre_ConvenioId_FK).ToList();
                _convenisoTxt = socio.Cre_SocioConvenios.Select(a => a.Cre_Convenio.Name).ToList();
            }
            this.ConveniosId = _convenios;
            this.ConveniosTxt = _convenisoTxt;
        }

        public new  IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new SocioCreditVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}