using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
    public static class ArticleSubGroupExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.SubGroup> paymentTermRepository, string Code, int? Id, int CompanyId, int? GroupId)
        {
            bool _codeExists = false;

            _codeExists = paymentTermRepository.GetAll()
                .Any(a => a.Code == Code  && 
                (GroupId==null|| a.Cat_GroupId_FK==GroupId)
                && (Id == null || a.Id != Id)
                && a.Cat_CompanyId_FK == CompanyId);

            return _codeExists;
        }
        public static bool CodeExists(this IEntityBaseRepository<Model.ThirdGroup> paymentTermRepository, string Code, int? Id, int CompanyId, int? GroupId)
        {
            bool _codeExists = false;

            _codeExists = paymentTermRepository.GetAll()
                .Any(a => a.Code == Code &&
                (GroupId == null || a.Cat_SubGroupId_FK == GroupId)
                && (Id == null || a.Id != Id)
                && a.Cat_CompanyId_FK == CompanyId);

            return _codeExists;
        }
    }
}
