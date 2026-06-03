using ITNS.ERP.Model;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using ITNS.ERP.Web.Validations.Catalog;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class UnitOfMeasureConversionByItemVM :UnitOfMeasureConversionVM, IValidatableObject
    {
        public int? ItemId { get; set; }
        public string Item { get; set; }
        

        public int? UM_BaseId { get; set; }
        public int? UM_ConvertId { get; set; }

        public int? UM_BaseId_1 { get; set; }
        public int? UM_ConvertId_1 { get; set; }
        public decimal? Equivalent_1 { get; set; }
        public bool Active_1 { get; set; }


        public UnitOfMeasureConversionByItemVM(UnitOfMeasureConversion umc)
        {
            this.Id = umc.Id;            
            this.UnitOfMeasureIdBase = umc.UM_Convert_UnitOfMeasureId_FK;
            this.CodeUnitMeasureBase =umc.UM_Base_UnitOfMeasure.Code; 
            this.ConvertaUnitOfMeasureId = umc.UM_Convert_UnitOfMeasureId_FK;
            this.CodeUnitMeasureConvert = umc.UM_Convert_UnitOfMeasure.Code;
            this.Equivalent = umc.Equivalent;
            this.Active = umc.Active;
            this.ItemId = umc.UnitOfMeasureConversionByItem.Cat_ItemId_FK;
            this.Item = string.Format("{0} | {1}", umc.UnitOfMeasureConversionByItem.Items.Code, umc.UnitOfMeasureConversionByItem.Items.Name);
        }

        public UnitOfMeasureConversionByItemVM() { }

        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new UnitOfMeasureConversionByItemVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}