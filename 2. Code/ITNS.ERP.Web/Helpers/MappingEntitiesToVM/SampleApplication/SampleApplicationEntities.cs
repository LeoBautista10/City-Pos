using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.SampleApplication;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.SampleApplication
{
    public static class SampleApplicationEntities
    {
        public static void AddNewSample(this Model.SampleApplication sa, OpeningSampleApplicationVM vm, int CompanyId, int Folio, int UserId)
        {
            sa.Cat_CompanyId_FK = CompanyId;
            sa.Folio = Folio;
            sa.DateApplication = DateTime.Now;
            sa.DateRequired = vm.DateRequired.Value;
            sa.TypeRequestId_FK = vm.TypeRequestId;
            sa.Tooling = vm.Tooling.Value;
            sa.RequestQuotationId_FK = vm.RequestQuotationId;                     
            sa.StatusId_FK = 1;            
            sa.Created_User = UserId;
            sa.Created_Date = DateTime.Now;            

            ICollection<SampleApplicationLog> NewLog = new List<SampleApplicationLog>();
            NewLog.Add(new SampleApplicationLog
            {
                SampleApplicationId_FK = sa.Id
                , SampleApplicationStatusId_FK = 1
                , Hours = 0
                , Created_User = UserId
                , Created_Date = DateTime.Now
            });

            sa.SampleApplicationLog = NewLog;
        }

        public static void AddEngineer(this SampleApplicationEngineer se, Sam_EngineerVM vm, int EngineerId, int UserId, bool Create)
        {
            se.SampleApplicationId_FK = EngineerId;
            se.ProductNumber = vm.ProductNumber;
            se.NumberOfPieces = vm.NumberOfPieces.Value;
            se.MachineId_FK = vm.MachineId;
            se.TypeTappet = vm.TypeTappet;
            se.FullSelected = vm.FullSelected.Value;
            se.Observation = vm.Observation;
            se.PresentationId_FK = vm.PresentationId;
            se.ArrangementId_FK = vm.ArrangementId;
            se.PackagingId_FK = vm.PackagingId;
            se.SpecialRequirements = vm.SpecialRequirements;
            
            if (Create)
            {
                se.Created_User = UserId;
                se.Created_Date = DateTime.Now;
            }
            else
            {
                se.Modified_User = UserId;
                se.Modified_Date = DateTime.Now;
            }
        }

        public static void AddFile(this SampleApplicationFile sf, Sam_FileVM vm, int FileId, int UserId, bool Create)
        {
            sf.SampleApplicationId_FK = FileId;
            sf.Name = vm.Name;
            sf.Department = vm.Department;

            if (Create)
            {
                sf.Created_User = UserId;
                sf.Created_Date = DateTime.Now;
            }
            else
            {
                sf.Modified_User = UserId;
                sf.Modified_Date = DateTime.Now;
            }
        }

        public static void AddLog(this SampleApplicationLog sl, Sam_LogVM vm, int LogId, int CurrentStatus, int UserId, int Hours, bool Create)
        {
            sl.SampleApplicationId_FK = LogId;
            sl.SampleApplicationStatusId_FK = CurrentStatus;
            sl.Hours = Hours;

            if (sl.CauseRejectionId_FK != null)
            {
                sl.CauseRejection.Name = vm.CauseRejection;
                sl.DepartmentReject = vm.DepartmentReject;
                sl.DepartmentReturn = vm.DepartmentReturn;
                sl.Observation = vm.Observation;
            }

            if (Create)
            {
                sl.Created_User = UserId;
                sl.Created_Date = DateTime.Now;
            }
            else
            {
                sl.SampleApplication.Modified_User = UserId;
                sl.SampleApplication.Modified_Date = DateTime.Now;
            }
        }
    }
}