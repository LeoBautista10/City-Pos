using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.MaintenanceWorkOrder;
using ITNS.ERP.Web.ViewModels.Maintenances;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.MaintenanceWorkOrder
{
    public class MaintenanceWorkOrderVM : MaintenanceVM, IValidatableObject

    {
        public int? Cat_PriorityId_Fk { get; set; }
        public int? ProcessId { get; set; }
        public string ProcessName { get; set; }
        public string PriorityName { get; set; }
        public MaintenanceWorkOrderVM() { }
        public string PathFiles { get; set; }
        public int FolioS { get; set; }
        public string UserCraetedName { get; set; }
        public List<TechnicianVM> ListTechnicians { get; set; }
        public string Status { get; set; }
        public bool CanStart { get; set; }
        public string Comment { get; set; }
        public bool CanComment { get; set; }
        public string Technicians { get; set; }
        public bool IsPaused { get; set; }
        public bool IsClosed { get; set; }
        public Model.System.enums.EventType? EventTypeEnum { get; set; }
        public int TabNumber { get; set; } = 1;
        public bool? EvalOption { get; set; } // mandar a revision
        public bool? ApproveOption { get; set; } // approvar
        public decimal? TimeLog { get; set; }
        public decimal? TimeTotal { get; set; }
        public bool Warning { get; set; }
        public Model.System.enums.EventType? LastEventType
        {
            get
            {
                if (Log == null || !Log.Any())
                    return null;

                return Log
                    .Where(x => x.EventTypeEnum.HasValue
                             && x.EventTypeEnum != Model.System.enums.EventType.COMMENT)
                    .OrderByDescending(x => x.Date)
                    .Select(x => x.EventTypeEnum)
                    .FirstOrDefault();
            }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new MaintenanceWorkOrderVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
    public class MaintenanceWorkOrderBuilder
    {
        private readonly MaintenanceWorkOrderVM _MaintenanceWorkOrder = new MaintenanceWorkOrderVM();
        public MaintenanceWorkOrderBuilder(Maintenance m, int currentUserId)
        {
            _MaintenanceWorkOrder.Id = m.Id;
            _MaintenanceWorkOrder.FolioS = m.Folio;
            _MaintenanceWorkOrder.StatusId = m.Sys_MaintenanceStatusId_FK;
            _MaintenanceWorkOrder.Status = m.MaintenanceStatus.Name;
            _MaintenanceWorkOrder.ProcessId = m.Machine.Cat_ProcessId_FK;
            _MaintenanceWorkOrder.TypeMaintenanceId = m.Cat_TypeMaintenanceId_FK;
            _MaintenanceWorkOrder.ObjectMaintenanceId = m.Cat_ObjectMaintenanceId_FK;
            _MaintenanceWorkOrder.Cat_PriorityId_Fk = m.Cat_PriorityId_Fk;
            _MaintenanceWorkOrder.ProcessName = m.Machine?.Process.Name;
            _MaintenanceWorkOrder.PriorityName = m.Priority?.Name;
            _MaintenanceWorkOrder.Folio = string.Format("{0}{1}", m.Company.CompanyStartFolio.PrefixMaintenance, m.Folio);
            _MaintenanceWorkOrder.UserCraetedName = m.User.FullName;
            _MaintenanceWorkOrder.PriorityName = m.Priority?.Name;
            _MaintenanceWorkOrder.Date = m.Created_Date;
            _MaintenanceWorkOrder.MaintenanceDate = m.MaintenanceDate;
            var logs = m.MaintenanceLog ?? Enumerable.Empty<MaintenanceLog>();
            _MaintenanceWorkOrder.DateFinish = logs
                                                .Where(x => x.Sys_MaintenanceStatusId_FK == 4 || x.Sys_MaintenanceStatusId_FK == 5)
                                                .Select(x => (DateTime?)x.Created_Date)
                                                .FirstOrDefault();

            _MaintenanceWorkOrder.TimeLog = logs.Where(x => x.EventTypeEnum != ITNS.ERP.Model.System.enums.EventType.RESUME && x.EventTypeEnum != ITNS.ERP.Model.System.enums.EventType.COMMENT)
            .Sum(x => x.Hours ?? 0);

            _MaintenanceWorkOrder.TimeTotal = logs.Sum(x=>x.Hours ?? 0);

            _MaintenanceWorkOrder.TypeMaintenance = string.Format("{0} | {1}", m.TypeMaintenance.Code, m.TypeMaintenance.Name);
            if (m.Cat_ObjectMaintenanceId_FK == 1)
            {
                _MaintenanceWorkOrder.MachineId = m.Cat_MachineId_FK;
                _MaintenanceWorkOrder.FinalObject = string.Format("{0} | {1}", m.Machine.Code, m.Machine.Name);
            }
            else
            {
                _MaintenanceWorkOrder.Object = m.Object;
                _MaintenanceWorkOrder.FinalObject = m.Object;
            }
            _MaintenanceWorkOrder.Description = m.Description;
            _MaintenanceWorkOrder.LessonLearned = m.LessonLearned;
            _MaintenanceWorkOrder.Technicians = string.Join(", ",
                                            m.MaintenanceTechnician?.Where(t=>t.Active)
                                            .Select(t => t.User.FullName)
                                            ?? Enumerable.Empty<string>());

            var dws = m.DocumentWarehouse ?? Enumerable.Empty<DocumentWarehouse>();
            decimal total = 0;

            if (dws != null && dws.Any())
            {
                _MaintenanceWorkOrder.DocumentWarehouses = string.Join(", ",
                    dws.Select(dw =>
                        $"{dw.Company.CompanyStartFolio.PrefixDocumentWarehouse}{dw.Folio}")
                );

                foreach (var lot in dws.SelectMany(dw => dw.DocumentWarehouseItem ?? Enumerable.Empty<DocumentWarehouseItem>())
                                       .SelectMany(dwi => dwi.DocumentWarehouseItemLot ?? Enumerable.Empty<DocumentWarehouseItemLot>()))
                {
                    var returned = lot.ReturnDocumentWarehouseItem?.Sum(r => r.Quantity) ?? 0;
                    var used = lot.Quantity - returned;
                    total += used * (lot.AverageCost);
                }
            }

            _MaintenanceWorkOrder.Cost = total;
            _MaintenanceWorkOrder.DW = new List<MaintenanceDWVM>();
            _MaintenanceWorkOrder.Log = new List<MaintenanceLogVM>();
            _MaintenanceWorkOrder.MA_File = new List<MaintenanceFileVM>();
            _MaintenanceWorkOrder.ListTechnicians = new List<TechnicianVM>();


            var principal = m.MaintenanceTechnician
            ?.FirstOrDefault(x => x.IsPrincipal && x.Active);

            _MaintenanceWorkOrder.CanStart = principal != null && principal.TechnicianId_FK == currentUserId;
            if (m.MaintenanceDate.Date < DateTime.Now.Date && m.Sys_MaintenanceStatusId_FK != 11)
                _MaintenanceWorkOrder.Warning = true;



        }
        public MaintenanceWorkOrderBuilder()
        {
            _MaintenanceWorkOrder.DW = new List<MaintenanceDWVM>();
            _MaintenanceWorkOrder.Log = new List<MaintenanceLogVM>();
            _MaintenanceWorkOrder.MA_File = new List<MaintenanceFileVM>();
        }
        public MaintenanceWorkOrderBuilder AddDW(List<MaintenanceDWVM> dw)
        {
            _MaintenanceWorkOrder.DW.AddRange(dw);
            return this;
        }
        public MaintenanceWorkOrderBuilder AddDW(List<Model.DocumentWarehouseItemLot> dw)
        {
            _MaintenanceWorkOrder.DW.AddRange(dw.Select(a => new MaintenanceDWVM(a)));
            return this;
        }
        public MaintenanceWorkOrderBuilder AddLog(List<MaintenanceLogVM> log)
        {
            _MaintenanceWorkOrder.Log.AddRange(log);
            return this;
        }
        public MaintenanceWorkOrderBuilder AddLog(List<Model.MaintenanceLog> log)
        {
            _MaintenanceWorkOrder.Log.AddRange(log.Select(a => new MaintenanceLogVM(a)));
            return this;
        }
        public MaintenanceWorkOrderBuilder AddFile(List<MaintenanceFileVM> file)
        {
            _MaintenanceWorkOrder.MA_File.AddRange(file);
            return this;
        }
        public MaintenanceWorkOrderBuilder AddFile(List<Model.MaintenanceFile> file)
        {
            _MaintenanceWorkOrder.MA_File.AddRange(file.Select(a => new MaintenanceFileVM(a)));
            return this;
        }
        public MaintenanceWorkOrderBuilder AddTechnician(List<TechnicianVM> Technician)
        {
            _MaintenanceWorkOrder.ListTechnicians.AddRange(Technician);
            return this;
        }
        public MaintenanceWorkOrderBuilder AddTechnician(List<Model.MaintenanceTechnician> Technician)
        {
            _MaintenanceWorkOrder.ListTechnicians.AddRange(Technician.Select(a => new TechnicianVM(a)));
            return this;
        }
        public MaintenanceWorkOrderVM Build()
        {
            return _MaintenanceWorkOrder;
        }


    }

    
}