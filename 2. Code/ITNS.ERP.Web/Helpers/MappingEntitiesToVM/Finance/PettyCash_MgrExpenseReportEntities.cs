using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Finance.PettyCashRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance
{
    public static class PettyCash_MgrExpenseReportEntities
    {
        public static void NewOrUpdate(this PettyCash_MgrExpenseReport ER, PettyCash_MgrExpenseReportVM vm, int UserId, int CompanyId, bool Create)
        {
            ER.PettyCashId_FK = vm.PettyCashId.Value;
            ER.ReplenishmentMoney = vm.ReplenishmentMoney;
            ER.Comments = vm.Comments;
            ER.Status= Model.System.enums.Finance.PettyCashRequestExpense_Status.Requested;

            if (Create)
            {
                ER.CompanyId_FK = CompanyId;
                ER.Created_Date = DateTime.Now;
                ER.Created_User = UserId;
                ER.Folio = vm.Folio.Value;
                
            }
            else
            {
                ER.Modified_Date = DateTime.Now;
                ER.Modified_User = UserId;
            }

            var Items = new List<PettyCash_MgrExpenseReportItems>();

            vm.Items.Where(a => a.Report == true)
                    .ToList()
                    .ForEach(item => Items
                                         .Add(new PettyCash_MgrExpenseReportItems()
                                         {
                                             PettyCash_MgrExpenseReportId_FK = ER.Id,
                                             PettyCashRequestId_FK = item.RequestId.Value,
                                             Created_Date=DateTime.Now,
                                             Created_User=UserId
                                         }));

            ER.PettyCashRequest_MgrExpenseReportItems = Items;
            ER.Amount = vm.Items.Sum(a => a.Amount);

        }
    }
}