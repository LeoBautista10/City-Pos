using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class AppoimentExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<Appoiment> _FoliosRequestRepository,
        IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _FoliosRequestRepository.GetAll().Where(a => a.CompanyId_Fk == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).HelpDeskAppoiment.Value;
            else
                return CurrentFolio + 1;
        }

    }
}
