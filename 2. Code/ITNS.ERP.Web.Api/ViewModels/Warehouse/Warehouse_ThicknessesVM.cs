using ITNS.ERP.Web.Api.Validations.Warehouse;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Warehouse
{
    public class Warehouse_ThicknessesVM : IValidatableObject
    {
        public int? WHS_WarehouseLotItemId { get; set; }
        public int? DcW_DocumentWarehouseId { get; set; }
        public int? Plates { get; set; }
        public int? PlatesToRead { get; set; }
        public decimal? ToleranceA { get; set; }
        public decimal? ToleranceB { get; set; }
        public string MachineName { get; set; }

        public List<Warehouse_ThicknessesItemVM> Lst_Warehouse_ThicknessesItem { get; set; }
        public List<Warehouse_ThicknessesItemVM> Lst_Warehouse_ThicknessesItem_Historical { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new Warehouse_ThicknessesVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new List<string> { item.PropertyName }));

        }
    }
}