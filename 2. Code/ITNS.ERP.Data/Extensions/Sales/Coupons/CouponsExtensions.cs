using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Sales.Coupons
{
   public static class CouponsExtensions
    {
        //public static int NextCoupon()
        //{
        //    Random random = new Random();
        //   var NewFolio= random.Next(100000, 9999999);
        //    return NewFolio;
        //}

        public static int NextCoupon(this IEntityBaseRepository<Model.Coupons> _CouponsRepository, int CompanyId)
        {
           var Next=(int)_CouponsRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Code).DefaultIfEmpty(1000).Max() + 1;

            return Next;
            
        }

        public static IEnumerable<Model.Coupons> GetCoupons(
            this IEntityBaseRepository<Model.Coupons> _CouponsRepository
            ,int CompanyId
            , DateTime StarDate
            , DateTime EndDate
            , bool? Used
            , bool? Discount
            , int? BranchOfficeId
            , int? PlazaId
            , int? ZoneId
            )
        {
            return _CouponsRepository.FindBy(a => a.Created_Date >= StarDate &&
                                               a.Created_Date <= EndDate &&
                                               a.Cat_CompanyId_FK == CompanyId &&
                                               (Used == null || a.Used == Used) &&
                                               (Discount == null || a.Discount == Discount.Value) &&
                                               (BranchOfficeId == null || a.WHS_WarehouseId_FK == BranchOfficeId) &&
                                               (PlazaId == null || a.Warehouse.Cat_PlazaId_FK == PlazaId) &&
                                               (ZoneId == null || a.Warehouse.Cat_ZoneId_FK == ZoneId)
                                                )
                            .ToList();

        }

        public static bool PhoneHasAnyActiveCupon(this IEntityBaseRepository<Model.Coupons> _CouponRepository, int CompanyId, FinancialCompanies? financial, string PhoneNumber, DateTime Date )
        {
          return  _CouponRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                       (a.OnlyValidForSaleWithFinancial == null || a.OnlyValidForSaleWithFinancial == financial) &&
                                       a.CustomerPhoneNumber == PhoneNumber && 
                                       a.Created_Date.Year == Date.Year && a.Created_Date.Month == Date.Month &&
                                       a.Created_Date.Day == Date.Day
                                       ).Any();
        }
    }
}
