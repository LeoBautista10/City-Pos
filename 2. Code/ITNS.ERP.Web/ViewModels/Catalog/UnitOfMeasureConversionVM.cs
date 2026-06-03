using ITNS.ERP.Model;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using ITNS.ERP.Web.Validations.Catalog;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class UnitOfMeasureConversionVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int? UnitOfMeasureIdBase { get; set; }
        public string CodeUnitMeasureBase { get; set; }
        public int? ConvertaUnitOfMeasureId { get; set; }
        public string CodeUnitMeasureConvert { get; set; }
        public decimal? Equivalent { get; set; }
        public bool Active { get; set; }
        public string Name_base { get; set; }
        public string NameConvert { get; set; }
      
  
        public UnitOfMeasureConversionVM(UnitOfMeasureConversion umc)
        {
            this.Id = umc.Id;            
            this.UnitOfMeasureIdBase = umc.UM_Convert_UnitOfMeasureId_FK;
            this.CodeUnitMeasureBase =umc.UM_Base_UnitOfMeasure.Code; 
            this.ConvertaUnitOfMeasureId = umc.UM_Convert_UnitOfMeasureId_FK;
            this.CodeUnitMeasureConvert = umc.UM_Convert_UnitOfMeasure.Code;
            this.Equivalent = umc.Equivalent;
            this.Active = umc.Active;

        }

        public UnitOfMeasureConversionVM() { }

         public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new UnitOfMeasureConversionVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}