using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Catalog
{

    public static class LabelExtensions
    {
        public static bool LabelExists(this IEntityBaseRepository<Label_Desing> Label_DesingRepository, string Template)
        {
            bool _codeExists = false;

            _codeExists = Label_DesingRepository.GetAll()
                .Any(a => a.TemplateName == Template);

            return _codeExists;
        }
    }
}
