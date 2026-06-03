using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using System;

namespace ITNS.ERP.Web.ViewModels.Maintenances
{
    public class MaintenanceLogVM
    {
        public string User { get; set; }
        public int StatusId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public string DateS { get; set; }
        public EventType? EventTypeEnum { get; set; }
        public decimal? Hours { get; set; }
        public int? UserId { get; set; }
        public MaintenanceLogVM(MaintenanceLog ml)
        {
            this.User = ml.User.FullName;
            this.StatusId = ml.Sys_MaintenanceStatusId_FK;
            this.Date = ml.Created_Date;
            this.Description = ml.Description;
            this.Status = ml.MaintenanceStatus.Name;
            this.DateS = ml.Created_Date.ToString();
            if (ml.EventTypeEnum!=null)
                this.EventTypeEnum = ml.EventTypeEnum.Value;

            this.Hours = ml.Hours;
            this.UserId = ml.Created_User;
        }

        public MaintenanceLogVM() { }
    }
}