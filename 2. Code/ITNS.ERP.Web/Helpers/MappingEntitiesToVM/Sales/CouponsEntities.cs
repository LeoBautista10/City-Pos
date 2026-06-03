using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Sales.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales
{
    public static class CouponsEntities
    {
        public static void NewCoupon(this Coupons Coupon, int Code, decimal Amount, DateTime DateStart, DateTime DateEnd, int CompanyId,int UserId, int? POSOriginId)
        {
            Coupon.Cat_CompanyId_FK = CompanyId;
            Coupon.Amount = Amount;
            Coupon.AmountPercentage = 0;
            Coupon.Percentage = false;
            Coupon.Code = Code;
            Coupon.DateStart = DateStart;
            Coupon.DateEnd = DateEnd;
            Coupon.SA_POS_OririginId_FK = POSOriginId;

            Coupon.Created_Date = DateTime.Now;
            Coupon.Created_User = UserId;
        }
        public static void NewCoupon(this Coupons Coupon, CouponVM vm, int CompanyId, int UserId, bool Create)
        {
          
            Coupon.WHS_WarehouseId_FK = vm.BranchOfficeId;
            Coupon.Percentage = vm.Percentage;
            Coupon.Discount = vm.Discount;
            Coupon.DateStart = vm.DateStart;
            Coupon.DateEnd = vm.DateEnd;
           

            if (vm.Percentage)
            {
                Coupon.AmountPercentage = vm.AmountPercentage??0;
                Coupon.Amount = 0;
            }
            else
            {
                Coupon.AmountPercentage = 0;
                Coupon.Amount = vm.Amount ?? 0;
            }

            if (Create)
            {
                Coupon.Cat_CompanyId_FK = CompanyId;
                Coupon.Code = vm.Code;
                Coupon.SA_POS_OririginId_FK = vm.SA_POS_OririginId;
                Coupon.Created_Date = DateTime.Now;
                Coupon.Created_User = UserId;
                Coupon.CustomerPhoneNumber = vm.CustomerPhoneNumber;
                Coupon.OnlyValidForSaleWithFinancial = vm.OnlyValidForSaleWithFinancial;
            }
            else
            {
                Coupon.Modified_Date = DateTime.Now;
                Coupon.Modified_User = UserId;
            }

           
           

         
        }
    }
}