using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Bank; 

namespace ITNS.ERP.Web.Validations.Bank
{
    public class BankVMValidator : AbstractValidator<BankVM>
    {
        public BankVMValidator()
        {
            When(a => a.AutogenerateCode == false, () => {
                RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Code).MaximumLength(12).WithMessage(Resource.MaxStringLength+" 12");
            });

            RuleFor(r => r.AccountNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AccountNumber).Length(0, 20).WithMessage(Resource.MaxStringLength + "20");

            RuleFor(r => r.Bank_Key).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Bank_Key).Length(18).WithMessage(Resource.TheLengthMustBeEqualTo + " 18");
            

            RuleFor(r => r.Bank_Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Bank_Name).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.AccountId).NotEmpty().WithMessage(Resource.Required);

            When(r => r.Is_PettyCash == true, () => {
                RuleFor(r => r.PettyCashVM).NotNull().WithMessage(Resource.Required);
                RuleFor(c => c.PettyCashVM).SetValidator(new PettyCashVMValidator());
            });

            When(r => r.Is_PettyCash == false, () => {//para los bancos que no san caja chica
                RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");



                RuleFor(r => r.ClientCode).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.ClientCode).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");


                RuleFor(r => r.BankBranch_Name).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.BankBranch_Name).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

                RuleFor(r => r.BankBranch_Number).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.BankBranch_Number).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

           


                RuleFor(r => r.Bank_RFC).NotEmpty().WithMessage(Resource.Required);

                #region Address

                RuleFor(r => r.CountryId).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.StateId).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.CityId).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.Street).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Street).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

                RuleFor(r => r.OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.OutdoorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

                RuleFor(r => r.InteriorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

                RuleFor(r => r.ReferenceStreet).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

                RuleFor(r => r.Colony).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Colony).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

                RuleFor(r => r.PostalCode).NotEmpty().WithMessage(Resource.Required);
                //RuleFor(p => p.PostalCode).GreaterThanOrEqualTo(10000).WithMessage(Resource.GreaterThanOrEqualTo + "10000");
                //RuleFor(p => p.PostalCode).LessThanOrEqualTo(99999).WithMessage(Resource.LessThanOrEqualTo + "99999");

                RuleFor(r => r.PhoneNumber).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

                #endregion
            });
        

        }
    }
}