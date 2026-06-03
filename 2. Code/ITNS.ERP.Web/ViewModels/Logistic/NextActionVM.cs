using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Logistic
{
    public class NextActionVM
    {
        public int Id { get; set; }
        public string Description { get; set; } 
        public bool Completed { get; set; }
        public DateTime RequeridDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public int Assigned_UserID { get; set; }
        public string Assigned_User { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string PurchaseOrder { get; set; }
        public bool InTime { get; set; }
        public int Id_Logistic { get; set; }
        public string Status { get; set; }

        public NextActionVM(NextAction Na) 
        {
            this.Id = Na.Id;
            this.Description = Na.Description;
            this.Completed = Na.Completed;
            this.RequeridDate = Na.RequeridDate;
            this.CompletedDate = Na.CompletedDate;
            this.Assigned_UserID = Na.Assigned_UserID;
            this.Assigned_User = Na.User.FullName;
            this.PurchaseOrder = string.Format("{0}{1}", Na.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, Na.PurchaseOrder.Folio);

            this.InTime = true;
            if (this.Completed == false)
            {
                if (this.RequeridDate < DateTime.Now)
                    this.InTime = false;
            }

            if(Na.PurchaseOrder.Logistic.Count!=0)
            this.Id_Logistic = Na.PurchaseOrder.Logistic.FirstOrDefault().Id;
        }


        public NextActionVM(LogisticLog Na)
        {
            this.Id = Na.Id;
            this.Description = Na.Comments; 
            this.Assigned_User = Na.User.FullName;
            this.RequeridDate = Na.Created_Date;
            this.Status = Na.Logistic_Status.Name;


        }
    }
}