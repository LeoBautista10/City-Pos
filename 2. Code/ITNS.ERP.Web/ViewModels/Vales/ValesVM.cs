
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Vale;
using ITNS.ERP.Web.Validations.Vales;

namespace ITNS.ERP.Web.ViewModels.Vales
{
    public class ValesVM : IValidatableObject
    {
       
        public int? Id { get; set; }
        public int Folio { get; set; }
        public int? Cat_ProviderId { get; set; }
        public string Provider { get; set; }
        public int? PO_PurchaseOrderId { get; set; }
        public string PurchaseOrder { get; set; }
        public int? CustomerId { get; set; }
        public int? PIC_PickingListId { get; set; }
        public string PickingList { get; set; }
        public string Comments { get; set; }
        public decimal? Ammount { get; set; }
       
       
        public string UserAuthorization { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
        public string StatusName { get; set; }
        public string StatusColor { get; set; }
        public StatusVale? Status { get; set; }
        public ValeApplyTo AppliesTo { get; set; }
        public string CommentsAuthorization { get; set; }
        public string FolioS { get; set; }
        public int? ClassificationVale_Id { get; set; }
        public string ClassificationVale { get; set; }
        public List<Vales_FileVM> FileVM { get; set; }

        public ValesVM(Model.Vales b)
        {

            this.Id = b.Id;
            this.Folio = b.Folio; 
            this.FolioS= string.Format("{0}{1:D4}", b.Company.CompanyStartFolio.PrefixVoucher, b.Folio);

            this.Status = b.Status;
            
            this.PO_PurchaseOrderId = b.PO_PurchaseOrderId_FK;
            this.PIC_PickingListId = b.PIC_PickingListId_FK;

            this.AppliesTo= b.ApplyTo;

            if (b.PurchaseOrder != null)
                this.PurchaseOrder =string.Format("{0}{1}", b.Company.CompanyStartFolio.PrefixPurchaseOrder,b.PurchaseOrder.Folio);

            if (b.PickingList != null)
                this.PickingList =string.Format("{0}{1}", b.Company.CompanyStartFolio.PrefixPickingList, b.PickingList.Folio);

            switch (this.AppliesTo)
            {
                case ValeApplyTo.PurchaseOrder:
                    this.Cat_ProviderId = b.PurchaseOrder?.Cat_ProviderId_FK;
                    this.Provider = b.PurchaseOrder?.Provider?.Name;
                    break;
                case ValeApplyTo.SaleOrder:
                    this.CustomerId = b.PickingList?.Sale?.Cat_CustomerId_FK;
                    this.Provider = b.PickingList?.Sale?.Customer?.Name;
                    break;
                case ValeApplyTo.None:
                    break;
            }


            this.FileVM = b.Vales_File?.Select(a => new Vales_FileVM(a)).ToList();

        


            this.CreateDate = b.Created_Date;
            this.CreateUser = b.UserCreate?.FullName;
            this.UserAuthorization = b.UserAuthorization?.FullName;

            this.Comments = b.Comments;
            this.Ammount = b.Ammount;
            this.StatusName = StatusText(b.Status);
            this.StatusColor = StatusColorR(b.Status);
            this.CommentsAuthorization = b.CommentsAuthoprization;
            this.ClassificationVale_Id = b.Cat_ClassificationValeId_Fk;
            this.ClassificationVale = b.ClassificationVale?.Name;

        }

        public ValesVM()
        {
            this.AppliesTo = ValeApplyTo.None;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ValesVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }


        private string StatusText(StatusVale id)
        {
            switch (id)
            {
                case StatusVale.Created:
                    return Resource.Created;
                case StatusVale.Authorized:
                    return Resource.Authorized;
                case StatusVale.Rejected:
                    return Resource.Rejected;
                case StatusVale.Deposit:
                    return Resource.BankDeposit;
                case StatusVale.Canceled:
                    return Resource.Cancelled;
                case StatusVale.Unassigned:
                    return Resource.Unassigned;
                default:
                    return "";
            }
        }
        private string StatusColorR(StatusVale id)
        {
            switch (id)
            {
                case StatusVale.Rejected:
                case StatusVale.Canceled:
                    return "bg-danger text-white";
                case StatusVale.Created:
                    return "alert-warning";
                case StatusVale.Authorized:
                case StatusVale.Unassigned:
                    return "alert-success";
                case StatusVale.Deposit:
                    return "alert-info"; 
                default:
                    return "";
            }
        }
    }
}
