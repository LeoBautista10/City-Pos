using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Warehouses.DocumentWarehouses;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses
{
    public class SupplyDocumentWarehouseVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public int? PlanningId { get; set; }
        public string Planning { get; set; }
        public string PrefixFolio { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public string Observations { get; set; }
        public bool? Delivered { get; set; }
        public int? MaintenanceId { get; set; }
        public string Maintenance { get; set; }
        public string Machine { get; set; }
        public string CodeMachine { get; set; }
        public List<SupplyDocumentWarehouseItemVM> Item { get; set; }


        public SupplyDocumentWarehouseVM(DocumentWarehouse dw)
        {
            this.Id = dw.Id;
            this.Folio = dw.Folio;
            this.PrefixFolio = string.Format("{0}{1}", dw.Company.CompanyStartFolio.PrefixDocumentWarehouse, dw.Folio);
            this.Location = string.Format("{0} | {1}", dw.Location.Code, dw.Location.Name);

            if (dw.Cat_DepartmentId_FK != null)
            {
                this.Department = string.Format("{0} | {1}", dw.Department.Code, dw.Department.Name);
            }

            if (dw.Pln_PlanningHeadId_FK != null)
            {
                this.PlanningId = dw.Pln_PlanningHeadId_FK;
                this.Planning = string.Format("{0}{1}"
                    , dw.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                    , dw.PlanningHead.Folio
                    );
            }
                
            if (dw.MA_MaintenanceId_FK != null)
            {
                this.MaintenanceId = dw.MA_MaintenanceId_FK;
                this.Maintenance = string.Format("{0}{1}"
                    , dw.Maintenance.Company.CompanyStartFolio.PrefixMaintenance
                    , dw.Maintenance.Folio
                    );
                this.Machine = string.Format("{0} | {1}", dw.Maintenance.Machine.Code, dw.Maintenance.Machine.Name);
                this.CodeMachine = dw.Maintenance.Machine.Code;
            }
            this.WarehouseId = dw.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}", dw.Warehouse.Code, dw.Warehouse.Name);
            this.Created_User = dw.User.FullName;
            this.Created_Date = dw.Created_Date;
            this.Observations = dw.Observations;
            //this.Delivered = dw.Delivered;

            List<SupplyDocumentWarehouseItemVM> Item = new List<SupplyDocumentWarehouseItemVM>();
            if (dw.DocumentWarehouseItem != null)
                foreach (var item in dw.DocumentWarehouseItem)
                    Item.Add(new SupplyDocumentWarehouseItemVM(item));
            this.Item = Item;
        }

        public SupplyDocumentWarehouseVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new SupplyDocumentWarehouseVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}