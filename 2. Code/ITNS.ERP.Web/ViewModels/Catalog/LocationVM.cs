using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class LocationVM : GenericCatalogVM,IValidatableObject
    {
        public int? Warehouse_PT_Id { get; set; }
        public int? Warehouse_MP_Id { get; set; }
        public string WarehouseMPLocation { get; set; }
        public string WarehousePTLocation { get; set; }

        public LocationVM(Location lo)
        {
            this.Id = lo.Id;
            this.Code = lo.Code;
            this.Name = lo.Name;
            this.Description = lo.Description;
            this.Warehouse_MP_Id = lo.WHS_Warehouse_MPId_FK;
            this.Warehouse_PT_Id = lo.WHS_Warehouse_PTId_FK;
            this.WarehouseMPLocation = string.Format("{0} | {1}", lo.Warehouse_MP.Code, lo.Warehouse_MP.Name);
            this.WarehousePTLocation = string.Format("{0} | {1}", lo.Warehouse_PT.Code, lo.Warehouse_PT.Name);
            this.Active = lo.Active;
        }

        public LocationVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new LocationVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));

        }
    }
}