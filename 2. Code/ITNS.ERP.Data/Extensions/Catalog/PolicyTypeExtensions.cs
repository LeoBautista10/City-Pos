using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions
{
   public static class PolicyTypeExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<PolicyType> PolicyTypeRepository, string Code, int? PolicyTypeID)
        {
            bool _codeExists = false;

            _codeExists = PolicyTypeRepository.GetAll()
                .Any(a => a.Code == Code && (PolicyTypeID == null || a.Id != PolicyTypeID));

            return _codeExists;
        }
    }
}
