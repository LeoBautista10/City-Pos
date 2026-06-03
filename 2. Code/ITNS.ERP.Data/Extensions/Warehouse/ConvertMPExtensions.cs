using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class ConvertMPExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<ConvertMP> _ConvertMPRepository
            , IEntityBaseRepository<Company> _CompanyRepository
            , int CompanyId
            )
        {
            int Folio = _ConvertMPRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max();
            if (Folio != 0)
                return Folio + 1;
            else
                return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.ConvertMP;
        }
    }
}
