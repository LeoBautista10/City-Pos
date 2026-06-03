using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales.POS
{
    public class POSVMValidator: AbstractValidator<POSVM>
    {
        public POSVMValidator()
        {
            RuleFor(r => r.RetailTypeSaleId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.BranchOfficeId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_CustomerId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RequireInvoice).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Comments).MaximumLength(250).WithMessage(Resource.MaxStringLength+" 250");
            RuleFor(r=>r.PosItems).NotNull().WithMessage(Resource.Required);

       
            When(a => a.Action == "Create", () => { //falata optimizarlo
                RuleFor(r => r.Lst_PaymentMethods).NotNull().WithMessage(Resource.Required);

                RuleForEach(r => r.Lst_PaymentMethods).SetValidator(new POSPaymentsMethodVMValidator());


                When(a => a.TypeSaleItsAPayment == true && a.SA_POS_OriginId==null, () => {
                    RuleFor(r => r.POSMonthlyPaymentVM).NotNull().WithMessage(Resource.Required);

                    When(a => a.POSMonthlyPaymentVM != null, () =>
                    {
                        When(r => r.IsTag == true, () =>
                        {
                            RuleFor(r => r.POSMonthlyPaymentVM.Tag).NotNull().WithMessage(Resource.Required)
                                                              .MaximumLength(250).WithMessage(Resource.MaxStringLength + " 250");
                        });


                        When(r => r.IsTag == false, () =>
                        {
                            RuleFor(r => r.POSMonthlyPaymentVM.PhoneNumber).NotNull().WithMessage(Resource.Required)
                                                                           .MaximumLength(10).WithMessage(Resource.MaxStringLength + " 10");
                        });
                    });
                });

                When(a => a.FinancialCompany == Model.System.enums.Retail.FinancialCompanies.PayJoy, () =>
                {
                    //RuleFor(r => r.POSCreditPayJoyVM.Folio).NotNull().WithMessage(Resource.Required);
                    //RuleFor(r => r.POSCreditPayJoyVM.WeeklyAmount).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.POSCreditPayJoyVM.WeeklyAmount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
                    RuleFor(r => r.POSCreditPayJoyVM.WeeksToSettlePaymentId).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.POSCreditPayJoyVM.DownPaymentAmount).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.POSCreditPayJoyVM.DownPaymentAmount).GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");
                    RuleFor(r => r.POSCreditPayJoyVM.TotalAmount).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.POSCreditPayJoyVM.TotalAmount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

                    RuleFor(r => r.POSCreditPayJoyVM.TotalAmount).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.POSCreditPayJoyVM.TotalAmount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

                    RuleFor(r => r.POSCreditPayJoyVM.TAG).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.POSCreditPayJoyVM.IMEI).NotNull().WithMessage(Resource.Required);

                    RuleFor(r => r.POSCreditPayJoyVM.PhoneNumber).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.POSCreditPayJoyVM.PhoneNumber).MaximumLength(10).WithMessage(Resource.MaxStringLength + " 10");
                    RuleFor(r => r.POSCreditPayJoyVM.Email).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.POSCreditPayJoyVM.Email).EmailAddress().WithMessage(Resource.EmailInvalid);

                    RuleFor(r => r.POSCreditPayJoyVM.OrdinaryFixedAnnualRate).NotNull().WithMessage(Resource.Required)
                                                                             .GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
                    RuleFor(r => r.POSCreditPayJoyVM.CreditAmount).NotNull().WithMessage(Resource.Required)
                                                                             .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
                    RuleFor(r => r.POSCreditPayJoyVM.TotalAmountToPay).NotNull().WithMessage(Resource.Required)
                                                                             .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

                    RuleFor(r => r.POSCreditPayJoyVM.ProspectName).NotNull().WithMessage(Resource.Required);

                });

                When(a => a.IsItSellingTelephoneRecharges==true, () => {
                    RuleFor(r => r.PosItems).Must(AnyCellPhoneTime).WithMessage("Ocurrio un error al buscar el tiempo aire, favor de contactar a soporte");
                });

                When(a => a.companyRFC == "RIGR880531N59", () =>
                {
                    When(a => a.Withdrawal == false, () => {
                        RuleFor(r => r.SellerId).NotEmpty().WithMessage(Resource.Required);
                    });
                    When(a => a.Withdrawal == true, () => {
                        RuleFor(r => r.ReasonCancelationId).NotEmpty().WithMessage(Resource.Required);
                        RuleFor(r => r.ProspectadorId).NotEmpty().WithMessage(Resource.Required);
                    });

                });



            });
            
            When(a => a.Action == "AddInvoiceData", () => {
                RuleFor(r => r.POSInvoiceDataVM).NotNull().WithMessage(Resource.Required);

                RuleFor(a => a.POSInvoiceDataVM.ProspectName).MaximumLength(120).WithMessage(string.Format("{0} 120", Resource.MaxStringLength));

                RuleFor(a => a.POSInvoiceDataVM.CustomerBillToVM.RFC).NotEmpty().WithMessage(Resource.Required)
                                                                     .MinimumLength(12).WithMessage(string.Format("{0} 12", Resource.MinStringLength))
                                                                     .MaximumLength(13).WithMessage(string.Format("{0} 13", Resource.MaxStringLength));

                RuleFor(a => a.POSInvoiceDataVM.Email).NotEmpty().WithMessage(Resource.Required)
                                                      .EmailAddress().WithMessage(Resource.EmailInvalid)
                                                      .MaximumLength(120).WithMessage(string.Format("{0} 120", Resource.MaxStringLength));

                RuleFor(a => a.POSInvoiceDataVM.PhoneNumber).MaximumLength(20).WithMessage(string.Format("{0} 20", Resource.MaxStringLength));

                RuleFor(a => a.POSInvoiceDataVM.CustomerBillToVM.LegalName).NotEmpty().WithMessage(Resource.Required)
                                                          .MaximumLength(300).WithMessage(string.Format("{0} 300", Resource.MaxStringLength));

                RuleFor(a => a.POSInvoiceDataVM.SAT_UseOfCfdiId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(a => a.POSInvoiceDataVM.SAT_TaxRegimeId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(a => a.POSInvoiceDataVM.SAT_PaymentMethodId).NotEmpty().WithMessage(Resource.Required);

                RuleFor(a => a.POSInvoiceDataVM.PostalCode).NotEmpty().WithMessage(Resource.Required);

                

            });

            When(a => a.Action == "AddAuditData", () =>
            {
                RuleFor(r => r.Lst_POSAuditVM).NotNull().WithMessage(Resource.Required);
                RuleForEach(r => r.Lst_POSAuditVM).SetValidator(new POSAuditVMValidator());
            });


            When(a => a.Action != "Return", () => {
                
                RuleForEach(r => r.PosItems).SetValidator(new POSItemVMValidator());
            });

            When(a => a.Action == "Return", () =>
            {
                RuleForEach(r => r.PosItems).SetValidator(new POSItemVMValidator("Return"));
                RuleFor(r => r.ReasonCancelationId).NotNull().WithMessage(Resource.Required);
                //RuleFor(r => r.CommentsReturned).NotEmpty().WithMessage(Resource.Required);
            });

            When(a => a.Action == "Cancel", () =>
            {
                RuleFor(r => r.ReasonCancelationId).NotNull().WithMessage(Resource.Required);

                //When(r => r.CancelStatus ==Model.System.enums.Retail.POSStatus.CanceladoParcial, () => {

                RuleFor(r => r.PosItems).Must(CancelOne).WithMessage(Resource.DirectQuotationError2);
                //});
                
            });

            When(a => a.Action == "Swap", () => {
                RuleFor(r => r.POSSwapVM.TAG).NotNull().WithMessage(Resource.Required)
                                                        .MaximumLength(250).WithMessage(Resource.MaxStringLength + " 250");
                RuleFor(r => r.ReasonCancelationId).NotNull().WithMessage(Resource.Required);

                //RuleFor(r => r.POSSwapVM.ReasonForReturn).NotNull().WithMessage(Resource.Required)
                //                                        .MaximumLength(250).WithMessage(Resource.MaxStringLength + " 300");
            });

            When(a => a.Action == "LayawayAddProspectData", () => {
                RuleFor(r => r.ProspectName).NotNull().WithMessage(Resource.Required)
                                            .MaximumLength(120).WithMessage(Resource.MaxStringLength+" 120");
                RuleFor(r => r.ProspectEmail).NotNull().WithMessage(Resource.Required)
                                        .EmailAddress().WithMessage(Resource.EmailInvalid)
                                         .MaximumLength(120).WithMessage(Resource.MaxStringLength + " 250");

                RuleFor(r => r.ProspectPhone).NotNull().WithMessage(Resource.Required)
                                              .Must(a => a.Length == 10).WithMessage(Resource.Invalid);

                                            
            });
        }

        private bool CancelOne(IEnumerable<POSItemsVM> Items)
        {
            return Items.Any(a => a.Cancel);
        }

        private bool AnyCellPhoneTime(IEnumerable<POSItemsVM> Items)
        {
            return Items.Any(a => a.Cat_CellPhoneMinutesId != null || a.External_SKU!=null);
        }
    }

    public class POSItemVMValidator:AbstractValidator<POSItemsVM>
    {
        public POSItemVMValidator(string Action="")
        {
            RuleFor(r => r.ItemId).NotEmpty().WithMessage(Resource.Required);

            When(r => r.ItemSerie == true, () => {
                RuleFor(r => r.WHS_WarehouseLotItemId).NotEmpty().WithMessage(Resource.Required);
            });

            if(Action== "Return")
            {
                RuleFor(a => a.QuantityReturn).LessThanOrEqualTo(r => r.Quantity).WithMessage(string.Format("{0} {1}", Resource.LessThan, Resource.Sold.ToLower()));   
            }


            //RuleFor(r => r.WHS_WarehouseItemId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Quantity).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            When(a => a.Gift == false, () => {
                RuleFor(r => r.Price).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Price).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
            });

            

        }

    }

    public class POSPaymentsMethodVMValidator:AbstractValidator<POSPaymentsMethodVM>
    {
        public POSPaymentsMethodVMValidator()
        {
            RuleFor(a => a.Pay).NotNull().WithMessage(Resource.Required);
            When(a => a.Pay, () =>
            {
            RuleFor(r => r.Amount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");


            When(a => a.ItsCounpon==false && a.GenerateCoupon==false,()=>{

                When(r => r.RequireReference, () =>
                {
                    RuleFor(r => r.Reference).NotEmpty().WithMessage(Resource.Required);
                });

                When(r => r.RequireVoucher, () =>
                {
                    RuleFor(r => r.File_Voucher).NotNull().WithMessage(Resource.Required);
                });
            });


            });

            
        }
    }

    public class POSInvoiceDataVMVAlidator : AbstractValidator<POSInvoiceDataVM>
    {
        public POSInvoiceDataVMVAlidator()
        {
            RuleFor(a => a.ProspectName).NotEmpty().WithMessage(Resource.Required)
                                        .MaximumLength(120).WithMessage(string.Format("{0} 120", Resource.MaxStringLength));

            RuleFor(a => a.CustomerBillToVM.RFC).NotEmpty().WithMessage(Resource.Required)
                                        .MinimumLength(12).WithMessage(string.Format("{0} 12", Resource.MinStringLength))
                                        .MaximumLength(13).WithMessage(string.Format("{0} 13", Resource.MaxStringLength));

            RuleFor(a => a.Email).NotEmpty().WithMessage(Resource.Required)
                                  .EmailAddress().WithMessage(Resource.EmailInvalid)
                                  .MaximumLength(120).WithMessage(string.Format("{0} 120", Resource.MaxStringLength));

            RuleFor(a => a.PhoneNumber).MaximumLength(20).WithMessage(string.Format("{0} 20", Resource.MaxStringLength));

            RuleFor(a => a.CustomerBillToVM.LegalName).NotEmpty().WithMessage(Resource.Required)
                                                      .MaximumLength(300).WithMessage(string.Format("{0} 300", Resource.MaxStringLength));

            RuleFor(a => a.SAT_UseOfCfdiId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.SAT_TaxRegimeId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.SAT_PaymentMethodId).NotEmpty().WithMessage(Resource.Required);


        }
    }

    public class POSCreditPayJoyVMValidator:AbstractValidator<POSCreditPayJoyVM>
    {
        public POSCreditPayJoyVMValidator()
        {
            RuleFor(r => r.Folio).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.WeeklyAmount).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.WeeklyAmount).GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
            RuleFor(r => r.DownPaymentAmount).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.DownPaymentAmount).GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");
            RuleFor(r => r.TotalAmount).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TotalAmount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            RuleFor(r => r.TotalAmount).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TotalAmount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            RuleFor(r => r.TAG).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.IMEI).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.PhoneNumber).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.PhoneNumber).MaximumLength(10).WithMessage(Resource.MaxStringLength+" 10");
            RuleFor(r => r.Email).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Email).EmailAddress().WithMessage(Resource.EmailInvalid);

            RuleFor(r => r.ProspectName).NotNull().WithMessage(Resource.Required);

        }
        
    }

    public class POSAuditVMValidator : AbstractValidator<POSAuditVM>
    {
        public POSAuditVMValidator()
        {
            RuleFor(a => a.Cat_RetailTypeFileId).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.FileUpload).NotNull().WithMessage(Resource.Required);
        }
    }
}