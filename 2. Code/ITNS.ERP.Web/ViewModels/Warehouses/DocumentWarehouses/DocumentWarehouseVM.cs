using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Warehouses.DocumentWarehouses;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses
{
    public class DocumentWarehouseVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public int? PlanningHeadId { get; set; }
        public string Planning { get; set; }
        public int? MaintenanceId { get; set; }
        public string Maintenance { get; set; }
        public string Machine { get; set; }
        public bool? PlanningHeadClose { get; set; }
        public int StatusId { get; set; }
        public string PrefixFolio { get; set; }
        public int? LocationId { get; set; }
        public string Location { get; set; }
        public int? DepartmentId { get; set; }
        public string Department { get; set; }
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public string Observations { get; set; }
        public List<DocumentWarehouseItemVM> Item { get; set; }
        public List<DocumentWarehouseItemLotVM> Lot { get; set; }

        public string UserThatSupplies { get; set; }
        public DateTime? SupplyDate { get; set; }
        public string UsersThatReturn { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public string Sample { get; set; }

        public DocumentWarehouseVM(DocumentWarehouse dw, List<User> Users)
        {            
            this.Id = dw.Id;
            this.Folio = dw.Folio;
            this.StatusId = dw.Sys_DocumentWarehouseStatusId_FK;
            this.PrefixFolio = string.Format("{0}{1}", dw.Company.CompanyStartFolio.PrefixDocumentWarehouse, dw.Folio);
            this.LocationId = dw.Cat_LocationId_FK;
            this.Location = string.Format("{0} | {1}", dw.Location.Code, dw.Location.Name);

            if (dw.Cat_DepartmentId_FK != null)
            {
                this.DepartmentId = dw.Cat_DepartmentId_FK;
                this.Department = string.Format("{0} | {1}", dw.Department.Code, dw.Department.Name);
            }


            if (dw.Pln_PlanningHeadId_FK != null)
            {
                this.PlanningHeadId = dw.Pln_PlanningHeadId_FK;
                this.Planning = string.Format("{0}{1}"
                    , dw.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                    , dw.PlanningHead.Folio
                    );

                if (dw.PlanningHead.SaleItem.Sale.Sys_TypeSaleId_FK == 2)
                {
                    this.PlanningHeadClose = null;
                }
                else
                    this.PlanningHeadClose = dw.PlanningHead.PlanningMachine.FirstOrDefault().Close;
            }

            if (dw.MA_MaintenanceId_FK != null)
            {
                this.MaintenanceId = dw.MA_MaintenanceId_FK;
                this.Maintenance = string.Format("{0}{1}"
                    ,dw.Maintenance.Company.CompanyStartFolio.PrefixMaintenance
                    ,dw.Maintenance.Folio
                    );
                this.Machine = string.Format("{0} | {1}", dw.Maintenance.Machine.Code, dw.Maintenance.Machine.Name);
            }
            this.Sample = string.Format("{0}", dw.SampleApplication?.Folio);
            this.WarehouseId = dw.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}", dw.Warehouse.Code, dw.Warehouse.Name);
            this.Created_User = dw.User.FullName;
            this.Created_Date = dw.Created_Date;
            this.Observations = dw.Observations;
            //this.Delivered = dw.Delivered;

            List<DocumentWarehouseItemVM> Item = new List<DocumentWarehouseItemVM>();
            if (dw.DocumentWarehouseItem != null)
                foreach (var item in dw.DocumentWarehouseItem)
                    Item.Add(new DocumentWarehouseItemVM(item));
            this.Item = Item;

            List<DocumentWarehouseItemLotVM> Lot = new List<DocumentWarehouseItemLotVM>();
            if (dw.DocumentWarehouseItem != null)
                foreach (var item in dw.DocumentWarehouseItem)
                    if (item.DocumentWarehouseItemLot != null)
                        foreach (var lot in item.DocumentWarehouseItemLot)
                            Lot.Add(new DocumentWarehouseItemLotVM(lot));
            this.Lot = Lot;


            if (dw.DocumentWarehouseItem.Any(a => a.DocumentWarehouseItemLot != null && a.DocumentWarehouseItemLot.Count > 0))
            {
                var Search = dw.DocumentWarehouseItem.FirstOrDefault(a => a.DocumentWarehouseItemLot != null && a.DocumentWarehouseItemLot.Count > 0).DocumentWarehouseItemLot.FirstOrDefault();
                this.UserThatSupplies = Users.FirstOrDefault(a => a.Id == Search.Created_User).FullName;
                this.SupplyDate = Search.Created_Date;
            }

            this.UsersThatReturn = "";
            if (dw.ReturnDocumentWarehouse != null && dw.ReturnDocumentWarehouse.Any())
            {
                foreach (var item in dw.ReturnDocumentWarehouse)
                {
                    this.UsersThatReturn += string.Format("{0}, "
                        ,Users.FirstOrDefault(a => a.Id == item.Created_User).FullName
                        );
                    this.ReturnedDate = item.Created_Date;
                }
            }
        }

        public DocumentWarehouseVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DocumentWarehouseVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}