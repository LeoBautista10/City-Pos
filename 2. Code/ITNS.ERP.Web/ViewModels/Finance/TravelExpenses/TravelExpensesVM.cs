using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Web.ViewModels.Finance.TravelExpenses
{
    public class TravelExpensesVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int? Folio { get; set; }
        public string Prefix { get; set; }
        public int? CurrencyId { get; set; }
        public ResponsibleDepartment? TypeDiem { get; set; }
        public TravelExpensesStatus? Status { get; set; }
        public string StatusText { get; set; }
        public int? TypeDiemValue { get; set; }
        public bool Flights { get; set; }
        public bool Lodging { get; set; } 
        public bool? PerDiemLodging { get; set; }
        public int? PerDiemLodgingValue { get; set; }
        public decimal? AccommodaAtionmount { get; set; }
        public int? OriginId { get; set; }
        public int? StateOriginId { get; set; }
        public string CityOrigin { get; set; }
        public int? DestinationId { get; set; }
        public int? StateDestinationId { get; set; }
        public string CityDestination { get; set; }
        public DateTime? DateDeparture { get; set; }
        public string DateDepartureString { get; set; }
        public DateTime? DateReturn { get; set; }
        public string DateReturnString { get; set; }
        public string Reason { get; set; }
        public int? ContractExcepcionServiceId { get; set; }
        public bool Transport { get; set; }
        public bool? TransportRequireReservations { get; set; }
        public int? TypeTransportId { get; set; }
        public bool Food { get; set; }
        public bool Taxis { get; set; }
        public bool ExpensesPurchaseCash { get; set; }
        public string ReasonExpensesPurchaseCash { get; set; }
        public int? TravelDays { get; set; }
        public decimal? TransportAmount { get; set; } 
        public decimal? FoodAmount { get; set; } 
        public decimal? TaxisAmount { get; set; } 
        public decimal? TollboothAmount { get; set; } 
        public decimal? CashAmount { get; set; } 
        public decimal? TotalDepositAmount { get; set; } 
        public decimal? ExtraAmount { get; set; } 
        public decimal? TotalExpenditureProject { get; set; }

        public bool IsRequest { get; set; } = false;
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedDateString { get; set; }
        public List<int> TicketIds { get; set; } = null;
        public string Tickets { get; set; }

        public List<TravelExpensesTicketsVM> LstPerDiemFormatTicketVM { get; set; }
        public TravelExpensesAuthorizations AdminTechnicals_Authorization { get; set; }
        public TravelExpensesAuthorizations Administration_Authorization { get; set; }
        public TravelExpensesAuthorizations ExpenseAccount_Authorization { get; set; }

        public string AdminTechnicians_LastObservations { get; set; }
        public string Administration_LastObservations { get; set; }
        public string Reservations_Observations { get; set; }
        //public string ExpenseAccount_LastObservations { get; set; }

        public List<TravelExpensesReservationFilesVM> Lst_TravelExpensesReservationFilesVM { get; set; }

        public string TravelAllowance_LastObservations { get; set; }
        public HttpPostedFileBase TravelAllowance_File { get; set; }
        public string TravelAllowance_FileName { get; set; }
        public bool? AnyReservation { get; set; }

        public List<TravelExpensesLogVM> Lst_LogVM { get; set; }

        public TravelExpense_ExpenseAccountVM TravelExpense_ExpenseAccountVM { get; set; }
        public decimal? TotalRequest { get; set; }
        public  string Action { get; set; }
        public bool IsMime { get; set; } = false;
        public TravelExpensesVM() {
            this.TypeDiem = ResponsibleDepartment.Ingenieria;
            this.CurrencyId = 1;//MXN
            this.TotalDepositAmount = 0;
            this.TotalExpenditureProject = 0;

        }
        public TravelExpensesVM(Model.TravelExpenses pf, int CurrentUserId=-1)
        {
            this.Id = pf.Id;
            this.Folio = pf.Folio;
            this.Prefix = string.Format("{0}{1}", pf.Company.CompanyStartFolio.PrefixPerDiemFormat, pf.Folio);
            this.Status = pf.Status;
            this.CurrencyId = pf.CurrencyId_FK;
            this.TypeDiem = pf.TypeDiem;
            this.TypeDiemValue = (int?)pf.TypeDiem;
            this.Flights = pf.Flights;
            this.Lodging = pf.Lodging;//Lodging(Hopedaje)
            this.PerDiemLodging = pf.PerDiemLodging;
            this.AccommodaAtionmount = pf.AccommodaAtionmount;

            this.OriginId = pf.OriginId_FK;
            this.CityOrigin = pf.CityOrigin.Name;
            this.StateOriginId = pf.CityOrigin.Cat_StateId_FK;


            this.DestinationId = pf.DestinationId_FK;
            this.CityDestination = pf.CityDestination.Name;
            this.StateDestinationId = pf.CityDestination.Cat_StateId_FK;

            this.DateDeparture = pf.DateDeparture;
            this.DateDepartureString = pf.DateDeparture.ToString("yyyy-MM-dd") ;
            this.DateReturn = pf.DateReturn;
            this.DateReturnString= pf.DateReturn.ToString("yyyy-MM-dd");
            this.Reason = pf.Reason;
            this.ContractExcepcionServiceId = pf.ContractExcepcionServiceId_FK;
            this.Transport = pf.Transport;
            this.TypeTransportId = pf.TypeTransportId_Fk;

            if (this.Transport && pf.TypeOfTransport!=null)
                this.TransportRequireReservations = pf.TypeOfTransport?.ReservationRequired;

            
            
            this.Food = pf.Food;
            this.Taxis = pf.Taxis;
            this.ExpensesPurchaseCash = pf.ExpensesPurchaseCash;
            this.ReasonExpensesPurchaseCash = pf.ReasonExpensesPurchaseCash;
            this.TravelDays = pf.TravelDays;
            this.TransportAmount = pf.TransportAmount;
            this.FoodAmount = pf.FoodAmount;
            this.TaxisAmount = pf.TaxisAmount;
            this.TollboothAmount = pf.TollboothAmount;
            this.CashAmount = pf.CashAmount;
            this.TotalDepositAmount = pf.TotalDepositAmount;
            this.ExtraAmount = pf.ExtraAmount;
            this.TotalExpenditureProject = pf.TotalExpenditureProject;
          
            this.TicketIds = pf.TravelExpensesTickets?.Select(a => a.FolioId_FK).ToList(); ;
            //string Prefix= pf.Company.CompanyStartFolio.PrefixPerDiemFormat;
            //this.Tickets = string.Join(string.Format(",{0}", Prefix), pf.TravelExpensesTickets?.Select(a => a.Folios.Folio).ToList());

            string Prefix = pf.Company.CompanyStartFolio.PrefixPerDiemFormat;
            var ticketFolios = pf.TravelExpensesTickets?.Select(a => a.Folios.Folio);

            if (ticketFolios != null && ticketFolios.Any() && !string.IsNullOrEmpty(Prefix))
            {
                this.Tickets = string.Join(",", ticketFolios.Select(folio => Prefix + folio));
            }

            this.CreatedBy = pf.User.FullName;//tiene que ser FK a user
            this.CreatedDate = pf.Created_Date;
            this.CreatedDateString= pf.Created_Date.ToString("yyyy-MM-dd");

            this.AdminTechnicians_LastObservations = pf.AdminTechnicians_LastObservations;
            this.Administration_LastObservations = pf.Administration_LastObservations;
            this.Reservations_Observations = pf.Reservations_Observations;
            this.TravelAllowance_LastObservations = pf.TravelAllowance_Observations;

            this.AdminTechnicals_Authorization = new TravelExpensesAuthorizations()
            {
                Observation = AdminTechnicians_LastObservations
            };

            this.Administration_Authorization = new TravelExpensesAuthorizations()
            {
                Observation = Administration_LastObservations
            };

            this.ExpenseAccount_Authorization = new TravelExpensesAuthorizations()
            {
                Observation=pf.ExpenseAccount_LastObservations,
            };
            this.Lst_TravelExpensesReservationFilesVM = new List<TravelExpensesReservationFilesVM>();
            pf.TravelExpensesReservationFiles.ToList()
                                             .ForEach(file => Lst_TravelExpensesReservationFilesVM
                                             .Add(new TravelExpensesReservationFilesVM(file)));

            switch (pf.Status)
            {

                case TravelExpensesStatus.Created:
                    this.StatusText = Resource.Created;
                    break;
                case TravelExpensesStatus.Requested:
                    this.StatusText = Resource.Requested;
                    break;
                case TravelExpensesStatus.AdminTechnicians_Authorized:
                    this.StatusText =string.Format("{0}-Admin {1}", Resource.Authorization,Resource.Technicians);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Authorized;
                    break;
                case TravelExpensesStatus.AdminTechnicians_Reject:
                    this.StatusText = string.Format("{0}-Admin {1}", Resource.AuthorizationDenied, Resource.Technicians);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Reject;
                    break;
                case TravelExpensesStatus.Administration_Authorized:
                    this.StatusText = string.Format("{0}-{1}", Resource.Authorized, Resource.Administration);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Authorized;
                    Administration_Authorization.Authorize = TravelExpensesStatus.Administration_Authorized;
                    break;
                case TravelExpensesStatus.Administration_Reject:
                    this.StatusText = string.Format("{0}-{1}", Resource.AuthorizationDenied, Resource.Administration);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Authorized;
                    Administration_Authorization.Authorize = TravelExpensesStatus.Administration_Reject;
                    break;
                case TravelExpensesStatus.Reservations_Authorized:
                    this.StatusText = string.Format("{0}-{1}", Resource.Authorized, Resource.Reservations);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Authorized;
                    Administration_Authorization.Authorize = TravelExpensesStatus.Administration_Authorized;
                    break;
                case TravelExpensesStatus.TravelAllowance_Authorized:
                    this.StatusText = string.Format("{0}-{1}", Resource.Authorized, Resource.TravelAllowance);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Authorized;
                    Administration_Authorization.Authorize = TravelExpensesStatus.Administration_Authorized;
                    break;
                case TravelExpensesStatus.WorkingTravelExpenses:
                    this.StatusText = string.Format("{0}-{1}", Resource.Working, Resource.ExpenseAccount);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Authorized;
                    Administration_Authorization.Authorize = TravelExpensesStatus.Administration_Authorized;
                    break;
                case TravelExpensesStatus.SentTravelExpenses:
                    this.StatusText = string.Format("{0}-{1}", Resource.ExpenseAccount, Resource.Sent);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Authorized;
                    Administration_Authorization.Authorize = TravelExpensesStatus.Administration_Authorized;
                    break;
                case TravelExpensesStatus.TravelExpensesAuthorized:
                    this.StatusText = string.Format("{0}", Resource.Finished);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Authorized;
                    Administration_Authorization.Authorize = TravelExpensesStatus.Administration_Authorized;
                    ExpenseAccount_Authorization.Authorize = TravelExpensesStatus.TravelExpensesAuthorized;
                    break;
                case TravelExpensesStatus.TravelExpensesReject:
                    this.StatusText = string.Format("{0}-{1}", Resource.ExpenseAccount, Resource.Rejected);
                    AdminTechnicals_Authorization.Authorize = TravelExpensesStatus.AdminTechnicians_Authorized;
                    Administration_Authorization.Authorize = TravelExpensesStatus.Administration_Authorized;
                    ExpenseAccount_Authorization.Authorize = TravelExpensesStatus.TravelExpensesReject;
                    
                    break;

            }

            this.AnyReservation = (this.Flights || (this.Lodging&& this.PerDiemLodging==true) || this.Transport);
            this.TravelAllowance_FileName = pf.TravelAllowance_File;

            this.Lst_LogVM = new List<TravelExpensesLogVM>();
            pf.TravelExpensesLog.ToList()
                                .ForEach(log => this.Lst_LogVM.Add(new TravelExpensesLogVM(log)));

            this.TotalRequest = this.TotalExpenditureProject;

            this.TravelExpense_ExpenseAccountVM = pf.TravelExpensesExpenseAccount==null? 
                                                  new TravelExpense_ExpenseAccountVM(pf): 
                                                  new TravelExpense_ExpenseAccountVM(pf.TravelExpensesExpenseAccount); ;

            this.IsMime = pf.Created_User == CurrentUserId;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new TravelExpensesVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}