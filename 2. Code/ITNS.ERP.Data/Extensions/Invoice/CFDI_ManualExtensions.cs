using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions { 
    public static class CFDI_ManualExtensions
    {
        public static int NextCode(this IEntityBaseRepository<CFDI_Manual> _CFDI_ManualRepository, int CompanyId)
        {

            var data = _CFDI_ManualRepository.FindBy(a => a.CompanyId_FK == CompanyId);

            if (data != null && data.Count()>=1)
                return data.Max(a => a.Folio) + 1;
            else
                return 1;
        }

        public static IQueryable<CFDI_Manual> Get_CFDI_Manual(
          this IEntityBaseRepository<CFDI_Manual> _CFDI_ManualRepository
          , DateTime DateStart
          , DateTime DateEnd
          , int CompanyId
          , int? CustomerId
          , int? TypeInvoice
          
          )
        {
            return _CFDI_ManualRepository
                .FindBy(a =>
                    a.CompanyId_FK == CompanyId
                    && a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    &&(TypeInvoice==null ||  a.Sys_TypeDocumentId_FK == TypeInvoice)
                )
                .OrderBy(a => a.Created_Date);
        }

    }
}
