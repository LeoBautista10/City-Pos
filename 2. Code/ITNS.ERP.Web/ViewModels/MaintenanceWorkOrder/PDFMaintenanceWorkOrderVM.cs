using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Maintenances;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.MaintenanceWorkOrder
{
    public class PDFMaintenanceWorkOrderVM : MaintenanceWorkOrderVM
    {
        public string CompanyName { get; set; }
        public PDFMaintenanceWorkOrderVM(Maintenance m)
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
            this.Cat_PriorityId_Fk = m.Cat_PriorityId_Fk;
            this.PriorityName = m.Priority?.Name;


            List<MaintenanceFileVM> File = new List<MaintenanceFileVM>();
            if (m.MaintenanceFile.Any())
            {
                foreach (var item in m.MaintenanceFile)
                    File.Add(new MaintenanceFileVM(item));
            }
            this.MA_File = File;

            List<MaintenanceLogVM> Log = new List<MaintenanceLogVM>();
            if (m.MaintenanceLog.Any())
            {
                foreach (var item in m.MaintenanceLog)
                    Log.Add(new MaintenanceLogVM(item));
            }

            this.Log = Log;

            List<TechnicianVM> Tech = new List<TechnicianVM>();
            if (m.MaintenanceTechnician.Any())
            {
                foreach (var item in m.MaintenanceTechnician)
                    Tech.Add(new TechnicianVM(item));
            }
            this.ListTechnicians = Tech;


            this.FolioS = m.Folio;
            this.ProcessId = m.Machine?.Cat_ProcessId_FK;
            this.UserCraetedName = m.User.FullName;
            this.ProcessName = string.Format("{0} | {1}", m.Machine?.Process.Code, m.Machine?.Process.Name);
            this.CompanyName = m.Company.Name;
        }
        public PDFMaintenanceWorkOrderVM() { }
    }
}