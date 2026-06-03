using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Services;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Dashboard.Sale;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class Kpi_ExpensesEntities
    {
        public static void UpdateKpi_Expenses(this Kpi_Expense mi, DashboarExpenseDetail vm, int UserId, bool Create)
        {
            mi.Year = vm.Start.Year; //revisar
            mi.Month = vm.Start.Month; //revisar
            mi.ExpenseAmount = vm.TotalEX;
            mi.SaleAmount = vm.TotalSale;
            mi.InventoryAmount = vm.TotalInv;
            mi.TransitAmount = vm.TotalTran;
            mi.TotalNotApply = vm.TotalNA;
            mi.TotalSinPO = vm.TotalSPO;
            mi.TotalOtherPol = vm.TotalOtherPol;


            ICollection<Kpi_ExpensePO> LstKpi_ExpensePO = new List<Kpi_ExpensePO>();
            ICollection<Kpi_ExpenseArt> LstKpi_ExpenseArt = new List<Kpi_ExpenseArt>();
            if (vm.DashPOMAtriz != null)
            {
                foreach (var item in vm.DashPOMAtriz)
                {

                    Kpi_ExpensePO _item = new Kpi_ExpensePO()
                    {
                        Kpi_ExpenseId_FK = mi.Id,
                        PurchaseOrderId_FK = item.POId,
                        TotalKG = item.TotalKG,
                        TotalExpense = item.TotalEX,
                        ExpenseKG = item.TotalEXxKG,
                        Created_User = UserId,
                        Created_Date = DateTime.Now,
                    };


                    foreach (var items in item.POArt)
                    {
                        Kpi_ExpenseArt art = new Kpi_ExpenseArt()
                        {
                            Kpi_ExpensePOId_FK = _item.Id,
                            ArticleId_FK = items.ArtId,
                            UnitCost = items.UnitCost,
                            Type = items.Type,
                            TotalKG = items.TotalKG,
                            NewUnitCost = items.UnitCost + items.TotalEXxKG,
                            TotalEXInv = item.TotalEXInv,
                            Created_User = UserId,
                            Created_Date = DateTime.Now
                        };
                        _item.Kpi_ExpenseArt.Add(art);
                    }


                    foreach (var items in item.POAccount)
                    {
                        Kpi_ExpenseAcount art = new Kpi_ExpenseAcount()
                        {
                            Kpi_ExpensePOId_FK = _item.Id,
                            AccountCode = items.Account,
                            Total = items.Total,
                            AccountId_FK = items.AccountId,
                            Created_User = UserId,
                            Created_Date = DateTime.Now
                        };
                        _item.Kpi_ExpenseAcount.Add(art);
                    }

                    mi.Kpi_ExpensePO.Add(_item);
                }
            }


            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }

        }
    }

}