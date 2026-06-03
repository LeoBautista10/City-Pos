using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Maintenances;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Maintenances
{
    public class MaintenanceVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Folio { get; set; }
        public int? TypeMaintenanceId { get; set; }
        public string TypeMaintenance { get; set; }
        public int? ObjectMaintenanceId { get; set; }
        public string ObjectMaintenance { get; set; }
        public int? MachineId { get; set; }
        public string Object { get; set; }
        public string FinalObject { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string LessonLearned { get; set; }
        public DateTime? MaintenanceDate { get; set; }
        public DateTime Date { get; set; }
        public DateTime? DateFinish { get; set; }
        public int StatusId { get; set; }
        public string DocumentWarehouses { get; set; }
        public decimal Cost { get; set; }
        public List<MaintenanceLogVM> Log { get; set; }
        public List<MaintenanceDWVM> DW { get; set; }
        public List<MaintenanceFileVM> MA_File { get; set; }

        public MaintenanceVM(Maintenance m)
        {
            this.Id = m.Id;
            this.Folio = string.Format("{0}{1}", m.Company.CompanyStartFolio.PrefixMaintenance, m.Folio);
            this.TypeMaintenanceId = m.Cat_TypeMaintenanceId_FK;
            this.TypeMaintenance = string.Format("{0} | {1}", m.TypeMaintenance.Code, m.TypeMaintenance.Name);
            this.ObjectMaintenanceId = m.Cat_ObjectMaintenanceId_FK;
            this.ObjectMaintenance = string.Format("{0} | {1}", m.ObjectMaintenance.Code, m.ObjectMaintenance.Name);
            this.Name = m.Name;
            this.Description = m.Description;
            this.LessonLearned = m.LessonLearned;
            this.MaintenanceDate = m.MaintenanceDate;
            this.Date = m.Created_Date;
            this.StatusId = m.Sys_MaintenanceStatusId_FK;

            if (m.Cat_ObjectMaintenanceId_FK == 1)
            {
                this.MachineId = m.Cat_MachineId_FK;
                this.FinalObject = string.Format("{0} | {1}", m.Machine.Code, m.Machine.Name);
            }   
            else
            {
                this.Object = m.Object;
                this.FinalObject = m.Object;
            }

            List<MaintenanceLogVM> Log = new List<MaintenanceLogVM>();
            if (m.MaintenanceLog.Any())
                foreach (var item in m.MaintenanceLog)
                {
                    Log.Add(new MaintenanceLogVM(item));
                    if (item.Sys_MaintenanceStatusId_FK == 4 || item.Sys_MaintenanceStatusId_FK == 5)
                        this.DateFinish = item.Created_Date;
                }   
            this.Log = Log;

            List<MaintenanceFileVM> File = new List<MaintenanceFileVM>();
            if (m.MaintenanceFile.Any())
            {
                foreach (var item in m.MaintenanceFile)
                    File.Add(new MaintenanceFileVM(item));
            }
            this.MA_File = File;

            List<MaintenanceDWVM> DW = new List<MaintenanceDWVM>();
            if (m.DocumentWarehouse.Any())
            {
                foreach (var item in m.DocumentWarehouse)
                {
                    this.DocumentWarehouses += string.Format("{0}{1}, ", item.Company.CompanyStartFolio.PrefixDocumentWarehouse, item.Folio);

                    if (item.DocumentWarehouseItem.Any())
                        foreach (var item2 in item.DocumentWarehouseItem)
                            if (item2.DocumentWarehouseItemLot.Any())
                                foreach (var lot in item2.DocumentWarehouseItemLot)
                                    DW.Add(new MaintenanceDWVM(lot));
                }
            }
            this.DW = DW;
            this.Cost = this.DW.Sum(a => a.Cost);
        }

        public MaintenanceVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new MaintenanceVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}