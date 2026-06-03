using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.MaintenanceWorkOrder
{
    public class GeneralPerformanceReportVM
    {
        public int? Id { get; set; }

        public int? ProcessId { get; set; }
        public string ProcessName { get; set; }

        public int? MachineId { get; set; }
        public string MachineName { get; set; }

        public int TotalTickets { get; set; }

        public decimal TotalEffectiveTime { get; set; }
        public decimal TotalTimeReal { get; set; }

        public decimal AverageEffectiveTime { get; set; }

        public GeneralPerformanceReportVM ()
        {

        }
        public GeneralPerformanceReportVM(Maintenance m)
        {
            this.ProcessId = m.Machine?.Cat_ProcessId_FK;
            this.ProcessName = m.Machine?.Process?.Name;

            this.MachineId = m.Cat_MachineId_FK;
            this.MachineName = m.Machine?.Name;

            this.TotalEffectiveTime = m.MaintenanceLog
                .Where(x =>
                    x.EventTypeEnum != ITNS.ERP.Model.System.enums.EventType.RESUME
                    && x.EventTypeEnum != ITNS.ERP.Model.System.enums.EventType.COMMENT)
                .Sum(x => x.Hours ?? 0);

            this.TotalTimeReal= m.MaintenanceLog.Sum(x => x.Hours ?? 0);
        }
    }
}