using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Web.ViewModels.Finance.TravelExpenses;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class PerDiemFormatEnitites
    {
        public static void UpdateFormat(this TravelExpenses mi, TravelExpensesVM vm, int UserId, int CompanyId, bool Create)
        {
            
             mi.Status = vm.IsRequest? TravelExpensesStatus.Requested: TravelExpensesStatus.Created;
            mi.TypeDiem = vm.TypeDiem.Value;
            
            mi.Flights = vm.Flights;
            mi.PerDiemLodging = vm.PerDiemLodging;
            mi.Lodging = vm.Lodging;
            mi.AccommodaAtionmount = vm.AccommodaAtionmount;
            mi.OriginId_FK = vm.OriginId.Value;
            mi.DestinationId_FK = vm.DestinationId.Value;
            mi.DateDeparture = vm.DateDeparture.Value;
            mi.DateReturn = vm.DateReturn.Value;
            mi.Reason = vm.Reason;
            mi.ContractExcepcionServiceId_FK =  vm.ContractExcepcionServiceId.Value;
            mi.Transport = vm.Transport;
            mi.TypeTransportId_Fk = vm.TypeTransportId;
            mi.Food = vm.Food;
            mi.Taxis = vm.Taxis;
            mi.ExpensesPurchaseCash = vm.ExpensesPurchaseCash;
            mi.ReasonExpensesPurchaseCash = vm.ReasonExpensesPurchaseCash;
            mi.TravelDays = vm.TravelDays.Value;
            mi.TransportAmount = vm.TransportAmount;
            mi.FoodAmount = vm.FoodAmount;
            mi.TaxisAmount = vm.TaxisAmount;
            mi.TollboothAmount = vm.TollboothAmount;
            mi.CashAmount = vm.CashAmount;
            mi.TotalDepositAmount = vm.TotalDepositAmount;
            mi.ExtraAmount = vm.ExtraAmount;
            mi.TotalExpenditureProject = vm.TotalExpenditureProject;
            mi.CurrencyId_FK = vm.CurrencyId.Value;


            ICollection<TravelExpensesTickets> ItemsTicket = new List<TravelExpensesTickets>();
            if (vm.TicketIds != null)
            {
                foreach (var j in vm.TicketIds)
                {
                    ItemsTicket.Add(new TravelExpensesTickets()
                    {
                        FolioId_FK = j,
                        TravelExpensesId_FK = mi.Id,
                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    });
                }
                mi.TravelExpensesTickets = ItemsTicket;

            }
            if (Create)
            {
                mi.Folio = vm.Folio.Value;
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.CompanyId_FK = CompanyId; 
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }

        }
        public static void AddLog(this TravelExpensesLog l, TravelExpensesLogVM vm, int UserId )
        {
            l.TravelExpensesId_FK = vm.TravelExpensesId.Value;
            l.EntryStatus = vm.EntryStatus;
            l.ExitStatus = vm.ExitStatus;
            l.Comments = vm.Comments;
            l.AverageTime = vm.AverageTime;
            l.Created_User = UserId;
            l.Created_Date = DateTime.Now;
        }
    }
}