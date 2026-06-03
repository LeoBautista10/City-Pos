using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Sales.POS
{
    public static  class  POSExtensions
    {
        public static double NextFolioPOS(this IEntityBaseRepository<Warehouse> _WarehouseRepository,int CompanyId, int BranchId)
        {
            return _WarehouseRepository.GetSingle(a => a.Id == BranchId && a.Cat_CompanyId_FK == CompanyId).POS_NextFolio??0;
            
        }



        public static IEnumerable<SA_POS> GetPOs(
            this IEntityBaseRepository<SA_POS> _POSRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int? CreatedUserId
            , int? CustomerId
            , int? TypeSale
            , int CompanyId
            , int? BranchOfficeId
            , string Folio
            , bool IsTheUserAnSupervisor
            , int? PlazaId
             , int? GroupId
            , int? SubgroupId
            , int? Group3Id
            , int? ZoneId
            , bool UserIsAdmin=false
            
            )
        {
            if (!string.IsNullOrEmpty(Folio))
                return _POSRepository.FindBy(a =>a.Cat_CompanyId_FK==CompanyId && 
                                        (BranchOfficeId == null || a.Cat_BranchOfficeId_FK == BranchOfficeId) &&
                                        Folio.Equals(a.Folio));


            if(UserIsAdmin)
            {
                return _POSRepository.FindBy(a =>
                                                            a.Created_Date >= DateStart &&
                                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                            (CreatedUserId == null || a.Created_User == CreatedUserId) &&
                                                            (CustomerId == null || a.Cat_CustomerId_FK == CustomerId) &&
                                                            ///(PlazaId == null || a.Warehouse.Cat_PlazaId_FK == PlazaId) &&
                                                            (TypeSale == null || a.RetailTypeSaleId_FK == TypeSale) &&
                                                            (BranchOfficeId == null || a.Cat_BranchOfficeId_FK == BranchOfficeId) &&
                                                            a.Cat_CompanyId_FK == CompanyId
                                                            &&
                                                            (GroupId == null || a.SA_POSItems.Any(b => b.Article.SubGroup.Cat_GroupId_FK == GroupId)) &&
                                                            (SubgroupId == null || a.SA_POSItems.Any(b => b.Article.Cat_SubgroupId_FK == SubgroupId)) &&
                                                            (Group3Id == null || a.SA_POSItems.Any(b => b.Article.Cat_ThirdGroupId_FK == Group3Id)) && 
                                                            (ZoneId == null || a.Warehouse.Cat_ZoneId_FK==ZoneId)
                                                )
                                                .Include(a => a.SA_POSInvoice.CFDI_Invoice)
                                                .OrderByDescending(a => a.Created_Date)
                                                //.AsNoTracking()
                                                .ToList();

        

                
            }
            if (IsTheUserAnSupervisor)
            {
                return _POSRepository.FindBy(a =>
                a.Created_Date >= DateStart &&
                a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                (CreatedUserId == null || a.Created_User == CreatedUserId) &&
                (CustomerId == null || a.Cat_CustomerId_FK == CustomerId) &&
                (a.Warehouse.Cat_PlazaId_FK == PlazaId) &&
                (TypeSale == null || a.RetailTypeSaleId_FK == TypeSale) &&
                (BranchOfficeId == null || a.Cat_BranchOfficeId_FK == BranchOfficeId) &&
                 a.Cat_CompanyId_FK == CompanyId

                ).Include(a => a.SA_POSInvoice.CFDI_Invoice).OrderByDescending(a => a.Created_Date).ToList();

            }

            return _POSRepository
                .FindBy(
                    a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (CreatedUserId == null || a.Created_User == CreatedUserId)
               
                    && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                    && (a.Warehouse.Cat_PlazaId_FK == PlazaId)
                    && (TypeSale == null || a.RetailTypeSaleId_FK == TypeSale)
                    && (BranchOfficeId == null || a.Cat_BranchOfficeId_FK == BranchOfficeId)
                    && a.Cat_CompanyId_FK == CompanyId
                ).Include(a => a.SA_POSInvoice.CFDI_Invoice).OrderByDescending(a => a.Created_Date);

        }


        public static IEnumerable<SA_POS> GetPOs(
            this IEntityBaseRepository<SA_POS> _POSRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int CompanyId
            , int? CreatedUserId
            , int? CustomerId
            , int? TypeSale
            , int? BranchOfficeId
            , int? PlazaId
            , int? ZoneId
            , string Folio
            , int? GroupId
            , int? SubgroupId
            , int? Group3Id
            , List<POSStatus> Status
           
            )
        {
            if (!string.IsNullOrEmpty(Folio))
                return _POSRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                        (BranchOfficeId == null || a.Cat_BranchOfficeId_FK == BranchOfficeId) &&
                                        Folio.Equals(a.Folio)).Include(a => a.SA_POSInvoice.CFDI_Invoice);


            if (Status == null)
                Status = new List<POSStatus>();
            else
            {
                if (Status.Where(a => a == POSStatus.VentaCerrada).Any())
                    Status.Add(POSStatus.VentaTerminada);
                
            }

            return _POSRepository.FindBy(a =>
                                            a.Created_Date >= DateStart &&
                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                            a.Cat_CompanyId_FK==CompanyId &&
                                            (CreatedUserId == null || a.Created_User == CreatedUserId) &&
                                            (CustomerId == null || a.Cat_CustomerId_FK == CustomerId) &&
                                            (TypeSale == null || a.RetailTypeSaleId_FK == TypeSale) &&
                                            (BranchOfficeId == null || a.Cat_BranchOfficeId_FK == BranchOfficeId) &&
                                            (Status.Count==0 || Status.Contains(a.Status)) &&
                                            (PlazaId==null || a.Warehouse.Cat_PlazaId_FK == PlazaId) &&
                                            (ZoneId == null || a.Warehouse.Cat_ZoneId_FK == ZoneId) &&
                                            (GroupId == null || a.SA_POSItems.Any(b => b.Article.SubGroup.Cat_GroupId_FK == GroupId)) &&
                                            (SubgroupId == null || a.SA_POSItems.Any(b => b.Article.Cat_SubgroupId_FK == SubgroupId)) &&
                                            (Group3Id == null || a.SA_POSItems.Any(b => b.Article.Cat_ThirdGroupId_FK == Group3Id)) 
                                            
                                           )
                                           .Include(a => a.SA_POSInvoice.CFDI_Invoice)
                                           .OrderByDescending(a => a.Created_Date)
                                           //.AsNoTracking()
                                           .ToList();



        }


        public static IEnumerable<SA_POSItems> GetPOSItems(
            this IEntityBaseRepository<SA_POSItems> _POSRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int? CreatedUserId
            , int? CustomerId
            , int? TypeSale
            , int CompanyId
            , int? BranchOfficeId
            , string Folio
            , bool IsTheUserAnSupervisor
            , int? PlazaId
             , int? GroupId
            , int? SubgroupId
            , int? Group3Id
            , int? BrandId
            , int? Cl2
            , int? Plaza
            )
        {
            if (!string.IsNullOrEmpty(Folio))
                return _POSRepository.FindBy(a => a.SA_POS.Cat_CompanyId_FK == CompanyId &&
                                        (BranchOfficeId == null || a.SA_POS.Cat_BranchOfficeId_FK == BranchOfficeId) &&
                                        Folio.Equals(a.SA_POS.Folio));


            return _POSRepository
                .FindBy(
                    a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (CreatedUserId == null || a.Created_User == CreatedUserId)
                    && (CustomerId == null || a.SA_POS.Cat_CustomerId_FK == CustomerId)
                    && (GroupId == null ||   a.Article.SubGroup.Cat_GroupId_FK == GroupId )
                    && (SubgroupId == null || a.Article.Cat_SubgroupId_FK == SubgroupId)
                    && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (BrandId == null || a.Article.Cat_BrandId_FK == BrandId)
                    && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                    && (Plaza == null || a.SA_POS.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (IsTheUserAnSupervisor || a.SA_POS.Warehouse.Cat_PlazaId_FK == PlazaId) 
                    && (TypeSale == null || a.SA_POS.RetailTypeSaleId_FK == TypeSale)
                    && (BranchOfficeId == null || a.SA_POS.Cat_BranchOfficeId_FK == BranchOfficeId) 
                    && a.SA_POS.Cat_CompanyId_FK == CompanyId
                ).OrderByDescending(a => a.Created_Date);
        }

        public static IEnumerable<SA_POSItems> GetPOSItemsForReportPOSbyArticle(
            this IEntityBaseRepository<SA_POSItems> _POSRepository,
            DateTime DateStart, DateTime DateEnd, int? Brand, int? Cl1, int? Cl2, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio, int? Group, int? SubgroupId, int? Group3Id,int? PlazaId,int CompanyId, bool IsSoriana)
        {
            if (!string.IsNullOrEmpty(Folio))
                return _POSRepository.FindBy(a => a.SA_POS.Cat_CompanyId_FK == CompanyId && Folio.Equals(a.SA_POS.Folio));


            return _POSRepository
                .FindBy(
                    a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (CustomerId == null || a.SA_POS.Cat_CustomerId_FK == CustomerId)
                    && (Group == null || a.Article.SubGroup.Cat_GroupId_FK == Group)
                    && (SubgroupId == null || a.Article.Cat_SubgroupId_FK == SubgroupId)
                    && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (PlazaId==null|| a.SA_POS.Warehouse.Cat_PlazaId_FK == PlazaId)
                    && (RetailTypeSale == null || a.SA_POS.RetailTypeSaleId_FK == RetailTypeSale)
                    //&& (BranchOfficeId == null || a.SA_POS.Cat_BranchOfficeId_FK == BranchOfficeId)

                   && ((IsSoriana && BranchOfficeId == null)? (a.SA_POS.Warehouse.SalesWithin_Soriana == true&& a.SA_POS.Warehouse.Active == true): (BranchOfficeId == null || a.SA_POS.Cat_BranchOfficeId_FK == BranchOfficeId)
   )

                    && (Brand == null || a.Article.Cat_BrandId_FK == Brand)
                    && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
                    && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                    && a.SA_POS.Cat_CompanyId_FK == CompanyId
                    //&& (a.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado )
                   && (a.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado || a.SA_POS.Company.RFC == "RIGR880531N59")
                ).OrderByDescending(a => a.Created_Date);
        }



        public static IEnumerable<SA_POS> GetPOSItemsForReportPOSbyArticleSoriana(
        this IEntityBaseRepository<SA_POS> _POSRepository,
        DateTime DateStart, DateTime DateEnd,
        int? Brand, int? Cl1, int? Cl2,
        int? RetailTypeSale, int? BranchOfficeId,
        int? CustomerId, string Folio,
        int? Group, int? SubgroupId, int? Group3Id,
        int? PlazaId, int CompanyId, bool IsSoriana)
        {
            return _POSRepository.FindBy(a =>
                a.Created_Date >= DateStart &&
                a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&

                (CustomerId == null || a.Cat_CustomerId_FK == CustomerId) &&
                (RetailTypeSale == null || a.RetailTypeSaleId_FK == RetailTypeSale) &&
                (PlazaId == null || a.Warehouse.Cat_PlazaId_FK == PlazaId) &&

                ((IsSoriana && BranchOfficeId == null)
                    ? (a.Warehouse.SalesWithin_Soriana == true && a.Warehouse.Active == true)
                    : (BranchOfficeId == null || a.Cat_BranchOfficeId_FK == BranchOfficeId)) &&

                a.Cat_CompanyId_FK == CompanyId &&

                (a.Status != Model.System.enums.Retail.POSStatus.Cancelado
                    || a.Company.RFC == "RIGR880531N59") &&

                a.SA_POSPaymentsMethod.Any(x => x.ItsClubPago) &&
                a.RetailTypeSale.ItsACancel == false &&

               
                (Brand == null || a.SA_POSItems.Any(i => i.Article.Cat_BrandId_FK == Brand)) &&
                (Cl1 == null || a.SA_POSItems.Any(i => i.Article.Cat_Classification_1Id_FK == Cl1)) &&
                (Cl2 == null || a.SA_POSItems.Any(i => i.Article.Cat_Classification_2Id_FK == Cl2)) &&
                (Group == null || a.SA_POSItems.Any(i => i.Article.SubGroup.Cat_GroupId_FK == Group)) &&
                (SubgroupId == null || a.SA_POSItems.Any(i => i.Article.Cat_SubgroupId_FK == SubgroupId)) &&
                (Group3Id == null || a.SA_POSItems.Any(i => i.Article.Cat_ThirdGroupId_FK == Group3Id)) &&

                (string.IsNullOrEmpty(Folio) || a.Folio == Folio)
            )
            .OrderByDescending(a => a.Created_Date);
        }
        public static IEnumerable<SA_POSItems> GetPOSItemsForReportPOSbyArticleGroupIE(
       this IEntityBaseRepository<SA_POSItems> _POSRepository,
       DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio, int? Group, int? SubgroupId, int? Group3Id,
       int? PlazaId, int CompanyId, int? ZonaId, int? Divisionid)
        {
            if (!string.IsNullOrEmpty(Folio))
                return _POSRepository.FindBy(a => a.SA_POS.Cat_CompanyId_FK == CompanyId && Folio.Equals(a.SA_POS.Folio));


            return _POSRepository
                .FindBy(
                    a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (CustomerId == null || a.SA_POS.Cat_CustomerId_FK == CustomerId)
                    && (Group == null || a.Article.SubGroup.Cat_GroupId_FK == Group)
                    && (SubgroupId == null || a.Article.Cat_SubgroupId_FK == SubgroupId)
                    && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (PlazaId == null || a.SA_POS.Warehouse.Cat_PlazaId_FK == PlazaId)
                    && (ZonaId == null || a.SA_POS.Warehouse.Cat_ZoneId_FK == ZonaId)
                    && (Divisionid == null || a.SA_POS.Warehouse.Cat_DivisionId_FK == Divisionid)
                    && (RetailTypeSale == null || a.SA_POS.RetailTypeSaleId_FK == RetailTypeSale)
                    && (BranchOfficeId == null || a.SA_POS.Cat_BranchOfficeId_FK == BranchOfficeId)
                    //&& a.SA_POS.Cat_CompanyId_FK == CompanyId
                    && a.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado
                    && a.Article.SubGroup.Group.Result == true
                ).OrderByDescending(a => a.Created_Date);
        }

    }
}
