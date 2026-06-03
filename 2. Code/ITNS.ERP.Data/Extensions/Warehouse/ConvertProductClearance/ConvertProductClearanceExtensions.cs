using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
   public static class ConvertProductClearanceExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<Model.ConvertProductClearance> _TransformationMaterialRepository,
IEntityBaseRepository<Model.CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _TransformationMaterialRepository.GetAll().Where(a => a.CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).ConvertMP;
            else
                return CurrentFolio + 1;
        }

    }
}
