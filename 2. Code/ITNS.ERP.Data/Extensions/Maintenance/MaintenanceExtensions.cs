using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class MaintenanceExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<Maintenance> _MaintenanceRepository
            ,IEntityBaseRepository<Company> _CompanyRepository
            ,int CompanyId
            )
        {
            int Folio = _MaintenanceRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max();
            if (Folio != 0)
                return Folio + 1;
            else
                return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.Maintenance;
        }

        public static IQueryable<Maintenance> GetMaintenances(
            this IEntityBaseRepository<Maintenance> _MaintenanceRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? TypeMaintenanceId
            , int? ObjectMaintenanceId
            , int? Folio
            ,int? StatusId
            , int? PriorityId = null
            , int? TechnicianId = null 
            , int? UserId=null // para filtrar por usuarios de creacion
            , int? Machine = null
            , int? Process = null
            )
        {
            return _MaintenanceRepository
                .FindBy(a =>
                    a.MaintenanceDate >= DateStart
                    && a.MaintenanceDate < DbFunctions.AddDays(DateEnd, 1)
                    && a.Cat_CompanyId_FK == CompanyId
                    && (TypeMaintenanceId == null || a.Cat_TypeMaintenanceId_FK == TypeMaintenanceId)
                    && (ObjectMaintenanceId == null || a.Cat_ObjectMaintenanceId_FK == ObjectMaintenanceId)
                    && (Folio == null || a.Folio == Folio)
                    && (StatusId == null || a.Sys_MaintenanceStatusId_FK == StatusId)
                    && (PriorityId == null || a.Cat_PriorityId_Fk == PriorityId)
                    && (UserId == null || a.Created_User== UserId)
                    && (Machine == null || a.Cat_MachineId_FK == Machine)
                    && (Process == null || a.Machine.Cat_ProcessId_FK == Process)
                      && (TechnicianId == null || a.MaintenanceTechnician
                    .Any(t => t.TechnicianId_FK == TechnicianId && t.Active))
                )
                .OrderByDescending(a => a.Folio);
        }
    }
}
