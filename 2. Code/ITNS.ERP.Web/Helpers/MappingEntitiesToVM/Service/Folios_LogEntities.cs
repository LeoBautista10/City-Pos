using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Service.Folios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class Folios_LogEntities
    {
  

        public static void AddLog(this Folios_Log l, Folios_LogVM vm, int UserId)
        {
            l.FolioId_FK = vm.FolioId.Value;
            l.SubStatusFolioId_FK = vm.SubStatusId;
            l.Comment = vm.Comment;
            l.AverageTime = vm.AverageTime;
            l.Created_User = UserId;
            l.Created_Date = DateTime.Now;
           
            
            if(vm.Lst_LogBreathalyserVM!=null && vm.Lst_LogBreathalyserVM.Count > 0)
            {
                ICollection<Folios_Log_Breathalyser> lst = new List<Folios_Log_Breathalyser>();

                vm.Lst_LogBreathalyserVM.ForEach(li =>
                                                        lst.Add(new Folios_Log_Breathalyser()
                                                        {
                                                            FolioLogId_FK = l.Id,
                                                            FolioBreathalyserId_FK = li.Folio_BreathalyserId.Value,
                                                            EntryStatus = li.EntryStatus,
                                                            ExitStatus = li.ExitStatus,
                                                            Created_User=UserId,
                                                            Created_Date=DateTime.Now
                                                        }));
                l.Folios_Log_Breathalyser = lst;
            }
        }
    }
}