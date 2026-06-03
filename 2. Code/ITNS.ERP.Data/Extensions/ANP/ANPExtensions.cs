using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class ANPExtensions
    {
        public static IQueryable<ANP> GetANP(
          this IEntityBaseRepository<ANP> _ANPRepository
          , DateTime DateStart
          , DateTime DateEnd
          , int CompanyId
          , int? Department
          )
        {
            #region Department
            ICollection<int> Status = new List<int>();

            switch (Department)
            {
                case 1:
                    Status.Add(1);
                    Status.Add(2);
                    Status.Add(3);
                    Status.Add(4);
                    Status.Add(5);
                    Status.Add(6);
                    Status.Add(7);
                    Status.Add(8);
                    Status.Add(9);
                    Status.Add(10);
                    Status.Add(11);
                    Status.Add(13);
                    Status.Add(14);
                    Status.Add(15);
                    break;
                case 2:
                    Status.Add(2);
                    Status.Add(3);
                    break;
                case 4:
                    Status.Add(4);
                    Status.Add(5);
                    break;
                case 6:
                    Status.Add(6);
                    Status.Add(7);
                    break;
                case 8:
                    Status.Add(8);
                    Status.Add(9);
                    break;
                case 10:
                    Status.Add(10);
                    Status.Add(11);
                    break;
                case 11:
                    Status.Add(11);
                    break;
                case 12:
                    Status.Add(12);
                    break;
                case 14:
                    Status.Add(14);
                    break;
                case 15:
                    Status.Add(15);
                    break;
            }
            #endregion

            return _ANPRepository
                    .FindBy(a => a.DateApproval >= DateStart
                        && a.DateApproval < DbFunctions.AddDays(DateEnd, 1)
                        && a.Cat_CompanyId_FK == CompanyId
                        && (Status.Count() == 0 || Status.Contains(a.Sys_ANPStausId_FK))
                    )
                    .OrderByDescending(a => a.Folio);
        }
    }
}
