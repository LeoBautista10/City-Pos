using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CompanyDefaultVMVMValidator : AbstractValidator<CompanyDefaultVM>
    {
        public CompanyDefaultVMVMValidator()
        {
            RuleFor(r => r.Location_Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Location_Code).Length(0, 20).WithMessage(Resource.MaxStringLength + "20");

            RuleFor(r => r.Location_Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Location_Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Department_Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Department_Code).Length(0, 20).WithMessage(Resource.MaxStringLength + "20");

            RuleFor(r => r.Department_Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Department_Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            //RuleFor(r => r.UserName).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.UserName).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            //RuleFor(r => r.User_Name).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.User_Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            //RuleFor(r => r.User_LastName).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.User_LastName).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            //RuleFor(r => r.User_Email).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.User_Email).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            #region Accounts

            RuleFor(r => r.Account_Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Account_Description).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            #region Position 1

            RuleFor(r => r.Account_Size_Position_1).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Account_Size_Position_1).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
            RuleFor(r => r.Account_Size_Position_1).LessThanOrEqualTo(5).WithMessage(Resource.LessThanOrEqualTo + "5");

            RuleFor(r => r.Account_Position_1).NotEmpty().WithMessage(Resource.Required);
            When(m => m.Account_Size_Position_1 != null, () => {
                RuleFor(r => r.Account_Position_1).Length(a => a.Account_Size_Position_1.Value, a => a.Account_Size_Position_1.Value);
            });

            #endregion

            #region Position 2

            When(m => m.Segments  >= 2, () => {
                RuleFor(r => r.Account_Size_Position_2).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Account_Size_Position_2).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
                RuleFor(r => r.Account_Size_Position_2).LessThanOrEqualTo(5).WithMessage(Resource.LessThanOrEqualTo + "5");

                When(m => m.Account_Size_Position_2 != null && m.Account_Size_Position_2 > 0, () => {
                    RuleFor(r => r.Account_Position_2).NotEmpty().WithMessage(Resource.Required);
                    RuleFor(r => r.Account_Position_2).Length(a => a.Account_Size_Position_2.Value, a => a.Account_Size_Position_2.Value);
                });
            });

            #endregion

            #region Position 3

            When(m => m.Segments >= 3, () => {
                RuleFor(r => r.Account_Size_Position_3).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Account_Size_Position_3).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
                RuleFor(r => r.Account_Size_Position_3).LessThanOrEqualTo(5).WithMessage(Resource.LessThanOrEqualTo + "5");

                When(m => m.Account_Size_Position_3 != null && m.Account_Size_Position_3 > 0, () => {
                    RuleFor(r => r.Account_Position_3).NotEmpty().WithMessage(Resource.Required);
                    RuleFor(r => r.Account_Position_3).Length(a => a.Account_Size_Position_3.Value, a => a.Account_Size_Position_3.Value);
                });
            });

            #endregion

            #region Position 4

            When(m => m.Segments >= 4, () => {
                RuleFor(r => r.Account_Size_Position_4).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Account_Size_Position_4).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
                RuleFor(r => r.Account_Size_Position_4).LessThanOrEqualTo(5).WithMessage(Resource.LessThanOrEqualTo + "5");

                When(m => m.Account_Size_Position_4 != null && m.Account_Size_Position_4 > 0, () => {
                    RuleFor(r => r.Account_Position_4).NotEmpty().WithMessage(Resource.Required);
                    RuleFor(r => r.Account_Position_4).Length(a => a.Account_Size_Position_4.Value, a => a.Account_Size_Position_4.Value);
                });
            });

            #endregion

            #endregion

            #region Address PT

            RuleFor(r => r.PT_WHS_Code).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PT_WHS_Name).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PT_WHS_InitialReceipt).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PT_WHS_InitialReceipt).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.PT_WHS_InitialLot).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PT_WHS_InitialLot).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.PT_WHS_CountryId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PT_WHS_StateId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PT_WHS_CityId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PT_WHS_Street).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PT_WHS_Street).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.PT_WHS_OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PT_WHS_OutdoorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.PT_WHS_InteriorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.PT_WHS_ReferenceStreet).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.PT_WHS_Colony).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PT_WHS_Colony).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.PT_WHS_PostalCode).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(p => p.PT_WHS_PostalCode).GreaterThanOrEqualTo(10000).WithMessage(Resource.GreaterThanOrEqualTo + "10000");
            //RuleFor(p => p.PT_WHS_PostalCode).LessThanOrEqualTo(99999).WithMessage(Resource.LessThanOrEqualTo + "99999");

            RuleFor(r => r.PT_WHS_PhoneNumber).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            #endregion

            #region Address MP

            RuleFor(r => r.MP_WHS_Code).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.MP_WHS_Name).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.MP_WHS_InitialReceipt).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MP_WHS_InitialReceipt).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.MP_WHS_InitialLot).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MP_WHS_InitialLot).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.MP_WHS_CountryId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.MP_WHS_StateId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.MP_WHS_CityId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.MP_WHS_Street).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MP_WHS_Street).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.MP_WHS_OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MP_WHS_OutdoorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.MP_WHS_InteriorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.MP_WHS_ReferenceStreet).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.MP_WHS_Colony).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MP_WHS_Colony).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.MP_WHS_PostalCode).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(p => p.MP_WHS_PostalCode).GreaterThanOrEqualTo(10000).WithMessage(Resource.GreaterThanOrEqualTo + "10000");
            //RuleFor(p => p.MP_WHS_PostalCode).LessThanOrEqualTo(99999).WithMessage(Resource.LessThanOrEqualTo + "99999");

            RuleFor(r => r.MP_WHS_PhoneNumber).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            #endregion
        }
    }
}