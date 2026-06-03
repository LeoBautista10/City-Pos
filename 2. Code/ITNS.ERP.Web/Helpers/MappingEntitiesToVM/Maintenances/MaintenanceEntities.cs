using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Maintenances;
using ITNS.ERP.Web.ViewModels.MaintenanceWorkOrder;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Maintenances
{
    public static class MaintenanceEntities
    {
        public static void UpdateMaintenance(this Maintenance m, MaintenanceVM vm, int Folio, int CompanyId, int UserId, bool Create)
        {
            m.Cat_TypeMaintenanceId_FK = vm.TypeMaintenanceId.Value;
            m.Cat_ObjectMaintenanceId_FK = vm.ObjectMaintenanceId.Value;

            if (m.Cat_ObjectMaintenanceId_FK == 1)
            {
                m.Cat_MachineId_FK = vm.MachineId.Value;
                m.Object = null;
            }   
            else
            {
                m.Cat_MachineId_FK = null;
                m.Object = vm.Object;
            }
                

            m.Name = vm.Name;
            m.Description = vm.Description;
            m.LessonLearned = vm.LessonLearned;
            m.MaintenanceDate = vm.MaintenanceDate.Value;
            if (Create)
            {
                m.Cat_CompanyId_FK = CompanyId;
                m.Folio = Folio;
                m.Sys_MaintenanceStatusId_FK = 1;

                m.MaintenanceLog = new List<MaintenanceLog>
                {
                    new MaintenanceLog()
                    {
                        MA_MaintenanceId_FK = m.Id
                        ,Description = "Creado"
                        ,Sys_MaintenanceStatusId_FK = 1
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    }
                };

                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateOrderMaintenance(this Maintenance m, MaintenanceWorkOrderVM vm, int Folio, int CompanyId, int UserId, bool Create)
        {
            m.Cat_TypeMaintenanceId_FK = vm.TypeMaintenanceId.Value;
            m.Cat_ObjectMaintenanceId_FK = vm.ObjectMaintenanceId.Value;

            if (m.Cat_ObjectMaintenanceId_FK == 1)
            {
                m.Cat_MachineId_FK = vm.MachineId.Value;
                m.Object = null;
            }
            else
            {
                m.Cat_MachineId_FK = null;
                m.Object = vm.Object;
            }


            m.Name = vm.Name;
            m.Description = vm.Description;
            m.LessonLearned = vm.LessonLearned;
            m.MaintenanceDate = vm.MaintenanceDate.Value;
            m.Cat_PriorityId_Fk = vm.Cat_PriorityId_Fk.Value;
            if (Create)
            {
                m.Cat_CompanyId_FK = CompanyId;
                m.Folio = Folio;
                m.Sys_MaintenanceStatusId_FK = 1;

                m.MaintenanceLog = new List<MaintenanceLog>
                {
                    new MaintenanceLog()
                    {
                        MA_MaintenanceId_FK = m.Id
                        ,Description = "Creado"
                        ,Sys_MaintenanceStatusId_FK = 1
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    }
                };

                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void ChangeMaintenanceStatus(this Maintenance m, int StatusId, int UserId)
        {
            m.Sys_MaintenanceStatusId_FK = StatusId;

            m.Modified_User = UserId;
            m.Modified_Date = DateTime.Now;
        }

        public static void AddMaintenanceLog(this MaintenanceLog ml, int MaintenanceId, int StatusId, string Comments, int UserId)
        {
            ml.MA_MaintenanceId_FK = MaintenanceId;
            ml.Description = Comments;
            ml.Sys_MaintenanceStatusId_FK = StatusId;

            ml.Created_User = UserId;
            ml.Created_Date = DateTime.Now;
        }

        public static void AddMaintenanceFile(this MaintenanceFile mf, MaintenanceFileVM vm, int MaintenanceId, int UserId, bool Create)
        {
            mf.MA_MaintenanceId_FK = MaintenanceId;
            mf.Name = vm.Name;

            if (Create)
            {
                mf.Created_Date = DateTime.Now;
                mf.Created_User = UserId;
            }
            else
            {
                mf.Modified_Date = DateTime.Now;
                mf.Modified_User = UserId;
            }
        }
    }
}