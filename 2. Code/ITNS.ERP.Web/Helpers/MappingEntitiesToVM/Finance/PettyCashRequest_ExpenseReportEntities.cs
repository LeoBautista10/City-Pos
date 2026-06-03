using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Web.ViewModels.Finance;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance
{
    public static class PettyCashRequest_ExpenseReportEntities
    {
        public static void New(this PettyCashRequest_ExpenseReport er, PettyCashRequest_ExpenseReportVM vm, int UserId, int CompanyId, bool Create, string pathString)
        {
            er.Description = vm.Description;
            er.PettyCashRequestId_FK = vm.PettyCashRequestId.Value;
            er.Status = vm.SendExpense ? PettyCashRequestExpense_Status.Requested : PettyCashRequestExpense_Status.Created;
            er.ReturnCash = vm.ReturnCash??false;
            if (er.ReturnCash)
                er.AmountToBeReturned = vm.AmountToBeReturned;

            if (Create)
            {
                er.CompanyId_FK = CompanyId;
                er.Created_Date = DateTime.Now;
                er.Created_User = UserId;
                er.Folio = vm.Folio.Value;

               
            }
            else
            {
                er.Modified_Date = DateTime.Now;
                er.Modified_User = UserId;
            }

            if (er.ReturnCash)
            {
                er.TotalExpenseReport = vm.AmountToBeReturned.Value;
            }
            else
            {
                ICollection<PettyCashRequest_ExpenseReportItems> Lst_items = new List<PettyCashRequest_ExpenseReportItems>();

                foreach (var item in vm.Lst_ExpenseReportItems)
                {
                    Lst_items.Add(new PettyCashRequest_ExpenseReportItems()
                    {
                        PettyCashRequest_ExpenseReportId_FK = er.Id,
                        VoucherDate = item.VoucherDate.Value,
                        VoucherFile = item.FileV?.FileName,
                        Cat_ExpenseTypeId_FK = item.Cat_ExpenseTypeId.Value,
                        Description = item.Description,
                        Amount = item.Amount.Value,
                        Created_Date = DateTime.Now,
                        Created_User = UserId
                    });

                    if (item.FileV == null)
                        continue;

                    string FileName = Path.GetFileName(item.FileV.FileName);
                    var physicalPath = Path.Combine(pathString, FileName);
                    item.FileV.SaveAs(physicalPath);
                }


                er.PettyCashRequest_ExpenseReportItems = Lst_items;

                er.TotalExpenseReport = er.PettyCashRequest_ExpenseReportItems.Sum(a => a.Amount);

                ICollection<PettyCashRequest_ExpenseReportFolios> lst_folios = new List<PettyCashRequest_ExpenseReportFolios>();
                vm.Lst_ExpenseReportFolios?.ForEach(folio => lst_folios.Add(new PettyCashRequest_ExpenseReportFolios()
                {
                    PettyCashRequest_ExpenseReportId_FK = er.Id,
                    PettyCashRequest_FolioId_FK = folio.PettyCashResquestId.Value,
                    Percentage = folio.AllocationPercentage.Value,
                    Amount = folio.Amount.Value,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                }));
                er.PettyCashRequest_ExpenseReportFolios = lst_folios;
            }
            

        }

    }
}