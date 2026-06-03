using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class TravelExpenses : CommonTableTrackingWithId
    {
        public TravelExpenses() 
        {
            this.TravelExpensesTickets = new HashSet<TravelExpensesTickets>();
            this.TravelExpensesReservationFiles = new HashSet<TravelExpensesReservationFiles>();
            this.TravelExpensesLog = new HashSet<TravelExpensesLog>();
        }
        public int CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int CurrencyId_FK { get; set; }
        public ResponsibleDepartment TypeDiem { get; set; }
        public TravelExpensesStatus Status { get; set; }
        public bool Flights { get; set; }
        //public PerDiemLodging? PerDiemLodging { get; set; }
        public bool? PerDiemLodging { get; set; }
        public bool Lodging { get; set; } //Lodging(Hopedaje)
        public decimal? AccommodaAtionmount { get; set; }
        public int OriginId_FK { get; set; }
        public int DestinationId_FK { get; set; }
       
        public DateTime DateDeparture { get; set; }
        public DateTime DateReturn { get; set; }
        public string Reason { get; set; }
        public int ContractExcepcionServiceId_FK { get; set; }
        public bool Transport { get; set; }
        public int? TypeTransportId_Fk { get; set; }
        public bool Food { get; set; }
        public bool Taxis { get; set; }
        public bool ExpensesPurchaseCash { get; set; }
        public string ReasonExpensesPurchaseCash { get; set; }
        public int TravelDays { get; set; }
        public decimal? TransportAmount { get; set; }
        public decimal? FoodAmount { get; set; }
        public decimal? TaxisAmount { get; set; }
        public decimal? TollboothAmount { get; set; }
        public decimal? CashAmount { get; set; }
        public decimal? TotalDepositAmount { get; set; }
        public decimal? ExtraAmount { get; set; }
        public decimal? TotalExpenditureProject { get; set; }


        public string AdminTechnicians_LastObservations { get; set; }
        public string Administration_LastObservations { get; set; }
        public string Reservations_Observations { get; set; }
        public string TravelAllowance_Observations { get; set; }
        public string TravelAllowance_File { get; set; }
        public string ExpenseAccount_LastObservations { get; set; }

        public virtual TravelExpensesExpenseAccount TravelExpensesExpenseAccount { get; set; }

        public virtual User User { get; set; }
        public virtual Company Company { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual City CityOrigin { get; set; }
        public virtual City CityDestination { get; set; }
        public virtual ContractExceptionService ContractExceptionService { get; set; }
        public virtual TypeOfTransport TypeOfTransport { get; set; }

        public virtual ICollection<TravelExpensesTickets> TravelExpensesTickets { get; set; }
        public virtual ICollection<TravelExpensesReservationFiles> TravelExpensesReservationFiles { get; set; }
        public virtual ICollection<TravelExpensesLog> TravelExpensesLog { get; set; }
    }
}
