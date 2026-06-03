using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Sales
{
    public static class SalesExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<Sale> _CustomerRequestRepository,
       IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _CustomerRequestRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).Sale;
            else
                return CurrentFolio + 1;
        }



        public static IEnumerable<Sale> GetCustomerRequestForUser(
            this IEntityBaseRepository<Sale> _CustomerRequestRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int? ApplicantId
            ,int? CustomerId
            ,List<int> Status
            ,int UserId
            ,int? CurrencyId
            ,int? TypeSale
            ,int CompanyId
            ,int? SellerId
            ,int? WarehouseId
            , bool? OrderReference
           , int? SaleId
            )
        {
             if(SaleId != null)
               return _CustomerRequestRepository.FindBy(a => a.Id == SaleId && a.Cat_CompanyId_FK == CompanyId);
            

            return _CustomerRequestRepository
                .FindBy(
                    a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (ApplicantId == null || a.Created_User == ApplicantId)
                    && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                    && (Status.Count==0|| Status.Contains( a.SA_StatusId_FK))
                    && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                    && (TypeSale == null || a.Sys_TypeSaleId_FK == TypeSale)
                    && (SellerId == null || a.SellerId_FK==SellerId)
                    && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                    && (OrderReference == null || a.OrderReference == OrderReference)
                    //&& (AutCreditLimit==null || a.AutCreditLimit== AutCreditLimit)
                    && a.Cat_CompanyId_FK == CompanyId
                ).OrderByDescending(a => a.Folio);
        }

        public static IEnumerable<Sale> GetProfitProjectSale(
            this IEntityBaseRepository<Sale> _SaleRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int? CustomerId
            ,int? SaleFolio
            ,int CompanyId
            )
        {
            return _SaleRepository
                .FindBy(a =>
                    a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Cat_CompanyId_FK == CompanyId
                    && a.Sys_TypeSaleId_FK == 2
                    && a.SA_StatusId_FK >= 2
                    && a.SA_StatusId_FK != 3
                    && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                    && (SaleFolio == null || a.Folio == SaleFolio)
                );
        }


        public static IEnumerable<Sale> GetSalesTracking(
          this IEntityBaseRepository<Sale> _CustomerRequestRepository
          , DateTime DateStart
          , DateTime DateEnd
          , int? ApplicantId
          , int? CustomerId
          , int? Status
          , int? CurrencyId
          , int? TypeSale
          , int CompanyId
          , int? SaleOrderId
          )
        {
            return _CustomerRequestRepository
                .FindBy(
                    a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (ApplicantId == null || a.Created_User == ApplicantId)
                    && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                    && (Status == null || a.SA_StatusId_FK == Status)
                    && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                    && (TypeSale == null || a.Sys_TypeSaleId_FK == TypeSale)
                    && (SaleOrderId==null || a.Id==SaleOrderId)
                    && a.Cat_CompanyId_FK == CompanyId
                   // && a.SaleChildren.Count()>=1
                   // && a.SaleParent==null
                    && !a.SaleReference
                ).OrderByDescending(a => a.Created_Date);
        }

    }
}
