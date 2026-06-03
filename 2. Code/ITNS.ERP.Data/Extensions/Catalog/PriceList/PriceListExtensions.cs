using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.PriceList
{
   public static class PriceListExtensions
    {
        public static int NextCode(this IEntityBaseRepository<Model.PriceList> _PriceListepository, int CompanyId)
        {
            return _PriceListepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio)+1 ?? 1000;
        }

        public static bool ExistName(this IEntityBaseRepository<Model.PriceList> _PriceListepository, int CompanyId,int? ListId, string ListName)
        {
            return _PriceListepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && a.Name==ListName && a.Active &&(ListId==null  || a.Id!=ListId)).Any();
        }


        public static IEnumerable<Model.PriceList> GetPriceList(
           this IEntityBaseRepository<Model.PriceList> _PriceListRepository
           , int CompanyId
           , DateTime DateStart
           , DateTime DateEnd
           , bool? Active
           , bool? PriceListOrOffer//Pricelist=tre || offer=false
            , bool? POSMayoreo
           )
        {
            return _PriceListRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                           a.DateStart >= DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                           (Active == null || a.Active == Active) &&
                                          (PriceListOrOffer == null || a.IsThisAPriceList == PriceListOrOffer) &&
                                          (POSMayoreo==null || a.POSMayoreo==POSMayoreo)
                                      );
        }
    }
}
