using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Admin
{
    public static class NotificationTemplateExtensions
    {
        public static bool NotificationTemplateExists(this IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository, string Template)
        {
            bool _codeExists = false;

            _codeExists = NotificationTemplateRepository.GetAll()
                .Any(a => a.TemplateName == Template);

            return _codeExists;
        }
    }
}
