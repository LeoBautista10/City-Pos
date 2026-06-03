using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CompanySystemAlterationVMValidator : AbstractValidator<CompanySystemAlterationVM>
    {
        public CompanySystemAlterationVMValidator()
        {
            RuleFor(r => r.AutogenerateFolio_Customer).NotNull().WithMessage(Resource.Required);
            When(m => m.AutogenerateFolio_Customer == true, () =>
            {
                RuleFor(c => c.FolioCustomer).NotEmpty().WithMessage(Resource.Required);
            });

            RuleFor(r => r.AutogenerateFolio_Provider).NotNull().WithMessage(Resource.Required);
            When(m => m.AutogenerateFolio_Provider == true, () =>
            {
                RuleFor(c => c.FolioProvider).NotEmpty().WithMessage(Resource.Required);
            });

            RuleFor(r => r.AutogenerateSeries).NotNull().WithMessage(Resource.Required);
            When(m => m.AutogenerateSeries == true, () =>
            {
                RuleFor(c => c.StartAutogenerateSeries).NotEmpty().WithMessage(Resource.Required)
                                                        .GreaterThan(0).WithMessage(Resource.GreaterThanZero);
                
            });

            RuleFor(r => r.SaleProject).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.ReceptionWithInvoice).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.InventoryWithShelf).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.MaximumAssortedWarehouseVoucher).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.GeneratePolicies).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.FreePrice).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.InternalOrder).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.PurchaseOrderExternal).NotNull().WithMessage(Resource.Required);

            When(r => r.PurchaseOrderExternal == true, () => {

                RuleFor(r => r.CSVPathFile).NotEmpty().WithMessage(Resource.Required);
            });

            RuleFor(r => r.LotQuantity).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.ZeroRate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RewritingPaymentMethods).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SingleUseImportRequest).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CounterSale).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SellerOnlySeesTheirOperations).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ExpensesPurchaseOrder).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.HistoricGeneral).NotEmpty().WithMessage(Resource.Required);


            RuleFor(r => r.CostFinancing).NotNull().WithMessage(Resource.Required);

            When(r => r.CostFinancing == true, () => {

                RuleFor(r => r.Percentage_CostFinancing).NotEmpty().WithMessage(Resource.Required)
                                                        .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            });



            RuleFor(r => r.MarineInsurance).NotNull().WithMessage(Resource.Required);

            When(r => r.MarineInsurance == true, () => {

                RuleFor(r => r.Percentage_MarineInsurance).NotEmpty().WithMessage(Resource.Required)
                                                          .GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
            });
            When(r => r.CreditInsurance == true, () => {

                RuleFor(r => r.Percentage_CreditInsurance).NotEmpty().WithMessage(Resource.Required)
                                                          .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            });

            RuleFor(r => r.ImmediateTaxCancellation).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.ProductionConnectionWithSomeAPI).NotNull().WithMessage(Resource.Required);
            
            RuleFor(r => r.StampedPaymentComplement).NotNull().WithMessage(Resource.Required);

            When(a => a.ChangePasswordsFromTimeToTime == true, () => {
                RuleFor(a => a.NumberOfDaysToChangePassword).NotEmpty().WithMessage(Resource.Required)
                                                            .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            });

            RuleFor(a => a.CurrentCfdiVersion).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.TMA_AceptAll_MinQty).NotEmpty().WithMessage(Resource.Required)
                                               .GreaterThan(0).WithMessage(Resource.GreaterThan + " {0}");

            RuleFor(a => a.ReceptionWithSurplusesPercentage).NotNull().WithMessage(Resource.Required)
                                                            .GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");
            RuleFor(a => a.PickingListWithSurplusesPercentage).NotNull().WithMessage(Resource.Required)
                                                            .GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");

        }
    }
}