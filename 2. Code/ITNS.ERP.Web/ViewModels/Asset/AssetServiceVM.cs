
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Asset
{
    public class AssetServiceVM : IValidatableObject
    {
        public AssetServiceVM() { }
        public int? Id { get; set; }

        public int AssetsId { get; set; }
        public int  AssetsStatusId  { get; set; }
        public string Status { get; set; }
        public string Name { get; set; }
        public string LabelNumber { get; set; }
        public string SerieNumber { get; set; }
        public string EconomicNumber { get; set; }

        public string Description { get; set; }
        public string Comment { get; set; }
        public DateTime DatePrograming { get; set; }
        public int Admin_UserManagerId { get; set; }
        public string UserManager { get; set; }
        public int Admin_UserNotificationId { get; set; }
        public string UserNotification { get; set; }
        public AssetServiceVM(AssetsServices a) 
        {
            this.Id = a.Id;
            this.AssetsId = a.AssetsId_FK;
            this.AssetsStatusId = a.Sys_AssetsStatusId_FK;
            this.Status = a.AssetsStatus.Name;
            this.Name = a.Assets.Name;
            this.LabelNumber = a.Assets.LabelNumber;
            this.SerieNumber = a.Assets.SerieNumber;
            this.EconomicNumber = a.Assets.EconomicNumber;

            this.Comment = a.Comment;
            this.Description = a.Description;
            this.Admin_UserManagerId = a.Assets_UserManagerId_FK;
            this.UserManager = a.Manager.Name;
            this.Admin_UserNotificationId = a.Assets_UserNotificationId_FK;
            this.UserNotification = a.Notification.Name;
            this.DatePrograming = a.DatePrograming;
        } 
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new AssetServiceVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}