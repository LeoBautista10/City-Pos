using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ITNS.ERP.Data.Extensions
{
    public static class ParameterExtensions
    {
        public static bool ParameterExists(this IEntityBaseRepository<Parameter> _ParameterRepository, string Category, string Name)
        {
            bool _codeExists = false;

            _codeExists = _ParameterRepository.GetAll()
                .Any(a => a.Category == Category && a.Name == Name);

            return _codeExists;
        }

        public static string GetParameter(this IEntityBaseRepository<Parameter> _ParameterRepository, string Category, string Name)
        {
            return _ParameterRepository.GetSingle(a => a.Category == Category && a.Name == Name).Value;
        }
    }
}
