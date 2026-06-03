using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CostCenterVM: IValidatableObject
    {
        public int? Id { get; set; }
        public int? Cat_CompanyId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public int? Cat_DepartamentId { get; set; }
        public string Departament { get; set; }


        public CostCenterVM(Model.CostCenter c)
        {
            this.Id = c.Id;
            this.Cat_CompanyId = c.Cat_CompanyId_FK;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Description = c.Description;
            this.Active = c.Active;
            this.Cat_DepartamentId = c.Cat_DepartamentId_FK;
            this.Departament = string.Format("{0} | {1}", c.Department.Code, c.Department.Name);

        }
        public CostCenterVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CostCenterVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}