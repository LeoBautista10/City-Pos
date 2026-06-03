using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Validations.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class RetailTypeSaleVM:GenericCatalogVM, IValidatableObject
    {
        public int? Order { get; set; }
        public bool? SpecificCustomer { get; set; }
        public int? Cat_CustomerId { get; set; }
        public string Customer { get; set; }

        public bool? ItsAPayment { get; set; }

        public List<int> PayMethods { get; set; }
        public List<int> SpecificItemsSale { get; set; }
        public List<int> TypeFiles { get; set; }
        public List<TypeItems> TypeItems { get; set; }
        public FinancialCompanies? RequireFinancialCompnyData { get; set; }

        public bool? ItsACancel { get; set; }
        public bool? ItsALayaway { get; set; }
        public bool? ItsAReturn { get; set; }
        public List<int> Group { get; set; }
        public List<int> SubgroupId { get; set; }
        public List<int> ThirdGroupId { get; set; }

        public int? Group2 { get; set; } 
        public int? Subgroup2Id { get; set; } 
        public int? ThirdGroup2Id { get; set; } 

        public decimal? MaximumAmountPerPayment { get; set; }
        public bool? IsChip { get; set; }
        public bool? IsTag { get; set; }
        public bool? Invoice { get; set; }
        public bool? Insurance { get; set; }
        public bool? Withdrawal { get; set; }
        public int? RetailTypeSaleInsurance { get; set; }
        public bool ShowPOS { get; set; } = false;
        public bool? IsItSellingTelephoneRecharges { get; set; }

        public bool IsTheSaleInSoriana { get; set; } 
  
        public int? Cat_ExternalConeccionId { get; set; }

        
        //para manejos, cobro comisiones por transaccion
        public bool TransaccionFee { get; set; }
        public decimal? AmountTransaccionFee { get; set; }
        public int? Cat_ArticleFeeId { get; set; }


        public bool ItsASwap { get; set; }
        public bool ChipGiftOptional { get; set; }
        public bool IsMaxPaymentPerDay { get; set; }
        public int? MaxPaymentPerDay { get; set; }

        public RetailTypeSaleVM(Model.RetailTypeSale Rts) {
            this.Id = Rts.Id;
            this.Code = Rts.Code;
            this.Name = Rts.Name;
            this.Description = Rts.Description;
            this.Active = Rts.Active;

            this.SpecificCustomer = Rts.SpecificCustomer;
            this.Cat_CustomerId = Rts.Cat_CustomerId_Fk;
            this.Customer = string.Format("{0}-{1}", Rts.Customer?.Code, Rts.Customer?.Name);

            this.PayMethods = Rts.RetailTypeSalePaymentMethods.Select(a => a.RetailPaymentMethodId_FK).ToList();
            this.SpecificItemsSale = Rts.RetailTypeSaleSpecificItems.Select(a => a.Cat_ItemId_FK).ToList();
            this.TypeFiles = Rts.RetailTypeSaleFiles.Select(a => a.RetailTypeFilesId_Fk).ToList();
            this.RequireFinancialCompnyData = Rts.FinancialCompanyData;
            this.TypeItems = Rts.RetailTypeSaleTypeItems.Select(a => a.RetailTypeItems).ToList();

            this.ItsAPayment = Rts.ItsAPayment;
            this.ItsALayaway = Rts.ItsALayaway;
            this.ItsACancel = Rts.ItsACancel;
            this.ItsAReturn = Rts.ItsAReturn;
            this.ItsASwap = Rts.ItsASwap;
            this.IsItSellingTelephoneRecharges=Rts.IsItSellingTelephoneRecharges;
            this.Group = Rts.RetailTypeSaleGroupOne.Select(a => a.Cat_GroupId_FK).ToList();
            this.SubgroupId = Rts.RetailTypeSaleSubGroup.Select(a => a.Cat_SubGroupId_FK).ToList();
            this.ThirdGroupId = Rts.RetailTypeSaleSubGroupTwo.Select(a => a.Cat_ThirdGroupId_FK).ToList();


            this.Group2 = Rts.RetailTypeSaleGroupOneDown.Select(a => a.Cat_GroupId_FK).FirstOrDefault();
            this.Subgroup2Id = Rts.RetailTypeSaleSubGroupDown.Select(a => a.Cat_SubGroupId_FK).FirstOrDefault();
            this.ThirdGroup2Id = Rts.RetailTypeSaleSubGroupTwoDown.Select(a => a.Cat_ThirdGroupId_FK).FirstOrDefault();

            this.MaximumAmountPerPayment = Rts.MaximumAmountPerPayment;
            this.IsChip = Rts.IsChips;
            this.IsTag = Rts.IsTag;
            this.Invoice = Rts.Invoice;
            this.Insurance = Rts.Insurance;
            this.Withdrawal = Rts.Withdrawal;
            this.RetailTypeSaleInsurance = Rts.Cat_ArticleId_Insurance;
            this.Order = Rts.Order;
            this.ShowPOS = Rts.ShowPOS;
            this.IsTheSaleInSoriana = Rts.IsTheSaleInSoriana;
            this.Cat_ExternalConeccionId = Rts.Cat_ExternalConnection_Id_FK;
            this.TransaccionFee = Rts.TransaccionFee;
            this.AmountTransaccionFee = Rts.AmountTransaccionFee;
            this.Cat_ArticleFeeId = Rts.Cat_ArticleFeeId_FK;
            this.ChipGiftOptional = Rts.ChipGiftOptional;
            this.IsMaxPaymentPerDay = Rts.IsMaxPaymentPerDay;
            this.MaxPaymentPerDay = Rts.MaxPaymentPerDay;
        }

        public RetailTypeSaleVM() {
            this.SpecificCustomer = false;
            this.ItsAPayment = false;
            this.IsTheSaleInSoriana = false;
            this.TransaccionFee = false;
      
        }

        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {

            return new RetailTypeSaleVMValidator().Validate(this)
                                                 .Errors
                                                 .Select(item => 
                                                                new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
     
        }
    }
}