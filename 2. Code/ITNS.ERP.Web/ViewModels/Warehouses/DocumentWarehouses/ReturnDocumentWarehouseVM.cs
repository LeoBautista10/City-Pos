using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Warehouses.DocumentWarehouses;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses
{
    public class ReturnDocumentWarehouseVM : IValidatableObject
    {
        public int DocumentWarehouseId { get; set; }
        public int Folio { get; set; }
        public string Planning { get; set; }
        public string PrefixFolio { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public string Observations { get; set; }
        public List<ReturnDocumentWarehouseItemVM> Item { get; set; }


        public ReturnDocumentWarehouseVM(DocumentWarehouse dw)
        {
            this.DocumentWarehouseId = dw.Id;
            this.Folio = dw.Folio;
            this.PrefixFolio = string.Format("{0}{1}", dw.Company.CompanyStartFolio.PrefixDocumentWarehouse, dw.Folio);
            this.Location = string.Format("{0} | {1}", dw.Location.Code, dw.Location.Name);

            if (dw.Cat_DepartmentId_FK != null)
            {
                this.Department = string.Format("{0} | {1}", dw.Department.Code, dw.Department.Name);
            }

            if (dw.Pln_PlanningHeadId_FK != null)
                this.Planning = string.Format("{0}{1}"
                    ,dw.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                    ,dw.PlanningHead.Folio
                    );

            this.WarehouseId = dw.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}", dw.Warehouse.Code, dw.Warehouse.Name);
            this.Created_User = dw.User.FullName;
            this.Created_Date = dw.Created_Date;
            this.Observations = dw.Observations;

            List<ReturnDocumentWarehouseItemVM> Item = new List<ReturnDocumentWarehouseItemVM>();
            if (dw.DocumentWarehouseItem != null)
                foreach (var item in dw.DocumentWarehouseItem)
                    if (item.DocumentWarehouseItemLot != null)
                        foreach (var item2 in item.DocumentWarehouseItemLot)
                            Item.Add(new ReturnDocumentWarehouseItemVM(item2));
            this.Item = Item;
        }

        public ReturnDocumentWarehouseVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ReturnDocumentWarehouseVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}