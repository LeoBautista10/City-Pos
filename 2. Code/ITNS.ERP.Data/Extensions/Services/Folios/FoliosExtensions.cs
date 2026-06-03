using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class FoliosExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<Folios> _FoliosRequestRepository,
        IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _FoliosRequestRepository.GetAll().Where(a => a.CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).HelpDesk.Value;
            else
                return CurrentFolio + 1;
        }

        public static List<Folios> GetFolios(
         this IEntityBaseRepository<Folios> _FoliosRepository
         , DateTime DateStart
         , DateTime DateEnd
         , int? UserId
         , int? Folio
         , int? FoliosStatus
         , int? Channel
         , int? TypeService
         , int? Office
         , int companyId
         , int? Technical
         , string Serie
         , ResponsibleDepartment? Departament
            
         )
        {

            return _FoliosRepository
                .FindBy(a =>
                                  a.Created_Date >= DateStart
                               && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                               && a.CompanyId_FK == companyId
                               && (Folio == null || a.Id == Folio)
                               && (string.IsNullOrEmpty(Serie) || a.Contract_Series.Warehouse_LotItem.NoSerie == Serie)
                               && (Channel == null || a.ChannelId_FK == Channel)
                               && (TypeService == null || a.Type_ServiceId_FK == TypeService)
                               && (FoliosStatus == null || a.EstatusId_Fk == FoliosStatus)
                               && (Technical == null || a.AssignedTechnicians.Any(at => at.Technical.Id == Technical && (at.StatusId_Fk == 1 || at.StatusId_Fk == 2)))
                               && (Office == null || a.AssignedTechnicians.Any(at => at.Technical.ServieOfficeId_FK == Office && (at.StatusId_Fk == 1 || at.StatusId_Fk == 2)))
                               && (Departament == null || a.ResponsibleDepartment == Departament)
               )
                .Include(a => a.Folios_Log)
                .Include(a => a.Folios_Log.Select(b => b.Folios_Log_Breathalyser.Select(c => c.Folios_Breathalyser)))
                .OrderBy(folio => folio.Folio)
                .ToList();


        }

        public static List<Folios> GetFoliosBreathalyzers(
  this IEntityBaseRepository<Folios> _FoliosRepository
  , DateTime DateStart
  , DateTime DateEnd
, int companyId
  , int? Folio
  , int? StatusId
  
  , string Serie
     , int? CustomerId
  )
        {

            return _FoliosRepository
                .FindBy(a =>
                                  a.Created_Date >= DateStart
                               && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                               && a.CompanyId_FK == companyId
                               && a.ResponsibleDepartment==ResponsibleDepartment.Alcoholimetros
                               && (Folio == null || a.Id == Folio)
                               && (string.IsNullOrEmpty(Serie) || a.Folios_Breathalyser.Any(b => b.NoSerie == Serie))
                               && (StatusId == null || a.EstatusId_Fk == StatusId)
                               && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)

               )
                .Include(a=>a.Folios_Log)
                .Include(a=>a.Folios_Log.Select(b=>b.Folios_Log_Breathalyser.Select(c=>c.Folios_Breathalyser)))
                .OrderByDescending(folio => folio.Folio)
                .ToList();


        }

    }
}
