using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.SampleApplication
{
    public static class SampleApplicationExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<Model.SampleApplication> _SampleApplicationRepository
            , int CompanyId)
        {
            return _SampleApplicationRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max() + 1;
        }

        public static bool FolioReleaseExists(this IEntityBaseRepository<Model.SampleApplication> _SampleApplicationRepository, string FolioRelease)
        {
            bool Exists = false;

            if (FolioRelease == null || FolioRelease == " ")
                return Exists;

            var Result = _SampleApplicationRepository.GetAll();
            if (Result != null)
                if (Result.Any(a => a.FolioRelease == FolioRelease))
                    Exists = true;

            return Exists;
        }
    }
}
