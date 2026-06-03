using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification.Entities
{
   public class TravelExpensesNotification
    {
        [NotificationEmailField("Folio")]
        public string Folio { get; set; } = " ";
        [NotificationEmailField("CreatedUser")]
        public string CreatedUser { get; set; } = " ";
        [NotificationEmailField("AmountRequested")]
        public string AmountRequested { get; set; } = " ";
        [NotificationEmailField("Reason")]
        public string Reason { get; set; } = " ";
        [NotificationEmailField("Comments")]
        public string Comments { get; set; } = " ";
        [NotificationEmailField("AmountExpenseAccount")]
        public decimal AmountExpenseAccount { get; set; } = 0;
        [NotificationEmailField("User")]
        public string User { get; set; } = " ";
        [NotificationEmailField("ApprovedRejected")]
        public string ApprovedRejected { get; set; } = " ";
        [NotificationEmailField("Status")]
        public string Status { get; set; } = " ";
        public TravelExpensesNotification(Model.TravelExpenses travel)
        {
            this.Folio =string.Format("{0}{1}",travel.Company.CompanyStartFolio.PrefixHelpDesk, travel.Folio);
            this.CreatedUser = travel.User.FullName;
            this.AmountRequested =string.Format("{0:c2}",travel.TotalExpenditureProject);
            this.Reason = travel.Reason;
            this.User = travel.User.FullName;

            switch (travel.Status)
            {
                case TravelExpensesStatus.Created:
                    this.Status = Resource.Created;
                    break;

                case TravelExpensesStatus.Requested:
                    this.Status = Resource.Requested;
                    break;
                case TravelExpensesStatus.AdminTechnicians_Authorized:
                    this.Status = string.Format("{0}-Admin {1}", Resource.Authorization, Resource.Technicians);
                    break;
                case TravelExpensesStatus.AdminTechnicians_Reject:
                    this.Comments = travel.AdminTechnicians_LastObservations;
                    this.Status = string.Format("{0}-Admin {1}", Resource.AuthorizationDenied, Resource.Technicians);
                    break;
                case TravelExpensesStatus.Administration_Authorized:
                    this.Status = string.Format("{0}-{1}", Resource.Authorized, Resource.Administration);
                    break;
                case TravelExpensesStatus.Administration_Reject:
                    this.Status = string.Format("{0}-{1}", Resource.AuthorizationDenied, Resource.Administration);
                    this.Comments = travel.Administration_LastObservations;
                    break;
                case TravelExpensesStatus.Reservations_Authorized:
                    this.Status = string.Format("{0}-{1}", Resource.Authorized, Resource.Reservations);
                    break;
                case TravelExpensesStatus.TravelAllowance_Authorized:
                    this.Status = string.Format("{0}-{1}", Resource.Authorized, Resource.TravelAllowance);
                    break;
                case TravelExpensesStatus.WorkingTravelExpenses:
                    this.Status = string.Format("{0}-{1}", Resource.Working, Resource.ExpenseAccount);
                    break;
                case TravelExpensesStatus.SentTravelExpenses:
                    this.Status = string.Format("{0}-{1}", Resource.ExpenseAccount, Resource.Sent);
                    this.AmountExpenseAccount = travel.TravelExpensesExpenseAccount.AmountToVerify;
                    this.Comments = travel.TravelExpensesExpenseAccount.Comments;
                    break;
                case TravelExpensesStatus.TravelExpensesAuthorized:
                    this.Status = string.Format("{0}", Resource.Finished);
                    this.ApprovedRejected = Resource.Authorized;
                    this.AmountExpenseAccount = travel.TravelExpensesExpenseAccount.AmountToVerify;
                    this.Comments = travel.ExpenseAccount_LastObservations;
                    break;
                case TravelExpensesStatus.TravelExpensesReject:
                    this.Comments = travel.ExpenseAccount_LastObservations;
                    this.ApprovedRejected = Resource.Rejected;
                    this.AmountExpenseAccount = travel.TravelExpensesExpenseAccount.AmountToVerify;
                    this.Status = string.Format("{0}-{1}", Resource.ExpenseAccount, Resource.Rejected);
                    break;

            }

          
        }
        public  TravelExpensesNotification()
        { 
        
        }
    }
}
