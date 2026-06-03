using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class RequisitionExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<Requisition> _RequisitionRepository
            ,IEntityBaseRepository<Company> _CompanyRepository
            ,int CompanyId
            )
        {
            int Folio = _RequisitionRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max();
            if (Folio != 0)
                return Folio + 1;
            else
                return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.Requisition;
        }

        public static IQueryable<Requisition> GetRequisitions(
            this IEntityBaseRepository<Requisition> _RequisitionRepository
            ,bool Admin
            ,int UserId
            ,IEnumerable<int> DepartmentOwnerIds
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? LocationId
            ,int? DepartmentId
            ,int? GroupId
            ,int? StatusId
            ,int? Groupusers
            )
        {
            if (Admin)
            {
                return _RequisitionRepository
                    .FindBy(a => a.RequiredDate >= DateStart
                        && a.RequiredDate < DbFunctions.AddDays(DateEnd, 1)
                        && a.Cat_CompanyId_FK == CompanyId
                        && (LocationId == null || a.Cat_LocationId_FK == LocationId)
                        && (DepartmentId == null || a.Cat_DepartmentId_FK == DepartmentId)
                        && (GroupId == null || a.Cat_GroupId_FK == GroupId)
                        && (StatusId == null || a.Sys_PurchaseStatusId_FK == StatusId)
                        //&& (users == null || a.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                        //&& (users == null || a.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                    )
                    .OrderByDescending(a => a.Folio);
            }
            else
            {
                var UserOwner = _RequisitionRepository
                    .FindBy(a => a.RequiredDate >= DateStart
                        && a.RequiredDate < DbFunctions.AddDays(DateEnd, 1)
                        && (LocationId == null || a.Cat_LocationId_FK == LocationId)
                        && (DepartmentId == null || a.Cat_DepartmentId_FK == DepartmentId)
                        && (GroupId == null || a.Cat_GroupId_FK == GroupId)
                        && (StatusId == null || a.Sys_PurchaseStatusId_FK == StatusId)
                        && (Groupusers != null || a.Created_User == UserId) 
                        && (Groupusers == null || a.Group.UserGroup.Any(b => b.Admin_UserId_FK == Groupusers))
                );


                var DepartmentOwner = _RequisitionRepository
                    .FindBy(a => a.RequiredDate >= DateStart
                        && a.RequiredDate < DbFunctions.AddDays(DateEnd, 1)
                        && (StatusId == null || a.Sys_PurchaseStatusId_FK == StatusId)
                        && (LocationId == null || a.Cat_LocationId_FK == LocationId)
                        && (DepartmentId == null || a.Cat_DepartmentId_FK == DepartmentId)
                        && (GroupId == null || a.Cat_GroupId_FK == GroupId)
                        && (StatusId == null || a.Sys_PurchaseStatusId_FK == StatusId)
                        && DepartmentOwnerIds.Contains(a.Cat_DepartmentId_FK)
                        && (Groupusers == null || a.Group.UserGroup.Any(b => b.Admin_UserId_FK == Groupusers))
                    );

                return UserOwner.Union(DepartmentOwner).OrderByDescending(a => a.Folio);
            }
        }
    }
}
