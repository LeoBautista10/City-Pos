using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ConfigPACsVM
    {
        public int? Id { get; set; }
        public int? Cat_CompanyId { get; set; }
        public string PacName { get; set; }
        
        public string UserName { get; set; }
        [AllowHtml]
        public string Password { get; set; }//cifrar
        public bool Active { get; set; }
        public string Description { get; set; }
        public PacTimbrado? PACId { get; set; }

        public ConfigPACsVM(Model.ConfigPACS ConfigP)
        {
            this.Id = ConfigP.Id;
            this.Cat_CompanyId = ConfigP.Cat_CompanyId_FK;
            this.PACId = ConfigP.PACId;
            this.UserName = EncryptionService.Decrypt(ConfigP.UserName);
            this.Password = EncryptionService.Decrypt(ConfigP.Password);
            this.Active = ConfigP.Active;
            this.Description = ConfigP.Description;
            var _PacName= (PacTimbrado)ConfigP.PACId;
            this.PacName = _PacName.ToString();

        }
        public ConfigPACsVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ConfigPACsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}