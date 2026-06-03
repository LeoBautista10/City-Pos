using ITNS.ERP.Web.Validations.Warehouses.Inventory.Audit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory.Audit
{
    public class AuditVM: IValidatableObject
    {
        public int? Id { get; set; }
        public string Folio { get; set; }
        public string Type_Audit { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string CretedUser { get; set; }
        public DateTime CreatedDate { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public DateTime? CloseDate { get; set; }
        public string UserClosed { get; set; }
        public List<int> Sellers { get; set; }
        public List<int> AuditorsId { get; set; }
        public List<string> Auditors { get; set; }
        public bool PartOfTheAuditTeam { get; set; }
        public string CurrentAuditor { get; set; }
        public List<AuditItemsVM> Items { get; set; }
        public List<int> GroupsToAudit { get; set; }
        public bool? SaveSend { get; set; }

        public string Division { get; set; }
        public string Plaza { get; set; }
        public AuditVM() { }

        //Index
        public AuditVM(Model.Inventory i, int CurrentUser, string CurrentUserName) {
            this.Id = i.Id;
            this.Folio = string.Format("1{0}{1:D6}", i.Warehouse.Code, i.Folio);
            this.WarehouseId = i.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0}|{1}", i.Warehouse.Code, i.Warehouse.Name);
            this.CretedUser = i.User.FullName;
            this.CreatedDate = i.Created_Date;
            this.StatusId = i.Sys_InventoryStatusId_FK;
            this.StatusName = i.InventoryStatus.Name;
            this.AuditorsId = i.InventoryAuditorUsers?.Select(a => a.UserAuditorId_FK).ToList();
            this.PartOfTheAuditTeam = this.AuditorsId.Contains(CurrentUser);


            this.Auditors = i.InventoryAuditorUsers.Select(a => a.User.FullName).ToList();
            this.CurrentAuditor = CurrentUserName;
            this.Type_Audit = i.TypeInventory.Name;
            this.Division = i.Warehouse.Division?.Name;
            this.Plaza = i.Warehouse.Plaza?.Name;

        }

        public AuditVM(Model.Inventory i)
        {
            this.Id = i.Id;
            this.Folio = string.Format("1{0}{1:D6}", i.Warehouse.Code, i.Folio);
            this.WarehouseId = i.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0}|{1}", i.Warehouse.Code, i.Warehouse.Name);
            this.CretedUser = i.User.FullName;
            this.CreatedDate = i.Created_Date;
            this.StatusId = i.Sys_InventoryStatusId_FK;
            this.StatusName = i.InventoryStatus.Name;
            this.AuditorsId = i.InventoryAuditorUsers?.Select(a => a.UserAuditorId_FK).ToList();
            this.Auditors = i.InventoryAuditorUsers.Select(a => a.User.FullName).ToList();
            this.Items = i.InventoryCount.Select(a => new AuditItemsVM(a)).ToList();


        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new AuditVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}