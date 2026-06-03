using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Sales;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class InternalOrderVM : IValidatableObject
    {
        public int Id { get; set; }
        public int StatusId { get; set; }
        public string Folio { get; set; }
        public DateTime Date { get; set; }
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public DateTime? CommitmentDate { get; set; }
        public string Observations { get; set; }
        public bool? Status { get; set; }
        public bool? InAuthorization { get; set; }
        public string UserAuthorized { get; set; }
        public string CommentsAuthorization { get; set; }
        public DateTime DateAuthorization { get; set; }
        public List<InternalOrderItemVM> Item { get; set; }


        public InternalOrderVM(Model.Sale s)
        {
            this.Id = s.Id;
            this.StatusId = s.SA_StatusId_FK;
            this.Folio = string.Format("{0}{1}"
                ,s.Company.CompanyStartFolio.PrefixSale
                ,s.Folio
                );
            this.Date = s.Created_Date;
            this.WarehouseId = s.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}"
                ,s.Warehouse.Code
                ,s.Warehouse.Name
                );
            this.CustomerId = s.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}"
                ,s.Customer.Code
                ,s.Customer.Name
                );
            this.CommitmentDate = s.CommitmentDate;
            this.Observations = s.Observations;

            if (s.Authorized_Admin_UserId_FK != null)
            {
                this.UserAuthorized = s.User_Authorized_User.FullName;
                this.DateAuthorization = s.Authorized_Date.Value;
                this.CommentsAuthorization = s.Authorized_Comments;
            }

            List<InternalOrderItemVM> Item = new List<InternalOrderItemVM>();
            if (s.SaleItem != null)
                foreach (var item in s.SaleItem)
                    Item.Add(new InternalOrderItemVM(item));
            this.Item = Item;
        }

        public InternalOrderVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new InternalOrderVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}