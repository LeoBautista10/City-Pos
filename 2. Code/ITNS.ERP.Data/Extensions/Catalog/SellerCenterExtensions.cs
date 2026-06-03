using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class SellerCenterExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<ExternalConnection> _SellerCenterRepository, string Code, int? Id, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _SellerCenterRepository.GetAll()
                .Any(a =>
                    a.Code == Code
                    && (Id == null || a.Id != Id)
                    && a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }

        public static ExternalConnection GetConexionData(this IEntityBaseRepository<ExternalConnection> _ConexionesAPIRepository, string Code, int CompanyId)
        {

            return _ConexionesAPIRepository.FindBy(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId && a.Active)
                                           .AsNoTracking()
                                           .FirstOrDefault();

           
        }
    }
}
