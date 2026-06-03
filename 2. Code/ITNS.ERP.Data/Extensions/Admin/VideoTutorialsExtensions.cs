using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class VideoTutorialExtensions
    {
        public static bool ParentExists(this IEntityBaseRepository<VideoTutorials> _VideoTutorialsRepository, int code, int? Id)
        {
            bool _parentExists = false;

            _parentExists = _VideoTutorialsRepository.GetAll()
                .Any(
                    a => a.Code == code
                    && (Id == null || a.Id != Id)
                );

            return _parentExists;
        }
    }
}
