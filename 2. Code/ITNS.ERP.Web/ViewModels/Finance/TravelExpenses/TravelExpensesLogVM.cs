using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.TravelExpenses
{
    public class TravelExpensesLogVM
    {
        public int? Id { get; set; }
        public int? TravelExpensesId { get; set; }
        public TravelExpensesStatus? EntryStatus { get; set; }
        public TravelExpensesStatus? ExitStatus { get; set; }
        public string EntryStatusText { get; set; }
        public string ExitStatusText { get; set; }
        public string Comments { get; set; }
        public decimal AverageTime { get; set; }
        
        public DateTime CreatedDate { get; set; }
        public string UserCreated { get; set; }

        public TravelExpensesLogVM(TravelExpensesLog l) {
            this.Id = l.Id;
            this.EntryStatus = l.EntryStatus;
            this.ExitStatus = l.ExitStatus;
            this.EntryStatusText = TextStatus(l.EntryStatus);
            this.ExitStatusText =TextStatus( l.ExitStatus);
            this.Comments = l.Comments;
            this.AverageTime = l.AverageTime;
            this.CreatedDate = l.Created_Date;
            this.UserCreated = l.User.FullName;
        }
        public TravelExpensesLogVM() { }

        private string TextStatus(TravelExpensesStatus? Status)
        {
            switch (Status)
            {
                case TravelExpensesStatus.Created:
                    return Resource.Created;
                case TravelExpensesStatus.Requested:
                    return Resource.Requested;
                case TravelExpensesStatus.AdminTechnicians_Authorized:
                    return string.Format("{0}-Admin {1}", Resource.Authorization, Resource.Technicians);
                case TravelExpensesStatus.AdminTechnicians_Reject:
                    return string.Format("{0}-Admin {1}", Resource.AuthorizationDenied, Resource.Technicians);
                case TravelExpensesStatus.Administration_Authorized:
                    return string.Format("{0}-{1}", Resource.Authorized, Resource.Administration);
                case TravelExpensesStatus.Administration_Reject:
                    return string.Format("{0}-{1}", Resource.AuthorizationDenied, Resource.Administration);
                case TravelExpensesStatus.Reservations_Authorized:
                    return string.Format("{0}-{1}", Resource.Authorized, Resource.Reservations);
                case TravelExpensesStatus.TravelAllowance_Authorized:
                    return string.Format("{0}-{1}", Resource.Authorized, Resource.TravelAllowance);
                case TravelExpensesStatus.WorkingTravelExpenses:
                    return string.Format("{0}-{1}", Resource.Working, Resource.ExpenseAccount);
                case TravelExpensesStatus.SentTravelExpenses:
                    return string.Format("{0}-{1}", Resource.ExpenseAccount, Resource.Sent);
                case TravelExpensesStatus.TravelExpensesReject:
                    return string.Format("{0}-{1}", Resource.ExpenseAccount, Resource.Rejected);
                case TravelExpensesStatus.TravelExpensesAuthorized:
                    return string.Format("{0}", Resource.Finished);
                default:
                    return "";



            }
        }
    }
}