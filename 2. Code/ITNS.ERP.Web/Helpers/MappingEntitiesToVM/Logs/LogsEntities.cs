using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Services;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using ITNS.ERP.Web.ViewModels.Catalog.Services;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;
using ITNS.ERP.Web.ViewModels.Service;
using System;
using System.Collections.Generic;
using System.Linq;


namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Logs
{
    public static class LogsEntities
    {
        public static void UpdateLog(this Log l, LogVM vm, int UserId, int CompanyId, bool Create)
        {
            l.Folio = vm.Folio;
            l.AddModify = vm.AddModify;
            l.OperationSuccessful = vm.OperationSuccessful;
            l.Comments = vm.Comments;
            l.LogType = vm.LogType;

            ICollection<LogItem> Items_LogItem = new List<LogItem>();
            if (vm.Items!=null)
            {
                foreach (var item in vm.Items)
                {
                    if (item.LogId == null)
                    {
                        LogItem _Item = new LogItem()
                        {
                            LogId_FK=l.Id,
                            ItemId=item.ItemId,
                            SKU=item.SKU,
                            OperationSuccessful=item.OperationSuccessful,
                            Comments=item.Comments,
                            Created_User = UserId,
                            Created_Date = DateTime.Now

                        };
                        l.LogItem.Add(_Item);
                    }
                }
            }





            if (Create)
            {
                l.Created_Date = DateTime.Now;
                l.Created_User = UserId;
                l.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                l.Modified_Date = DateTime.Now;
                l.Modified_User = UserId;
            }
        }
    }
}