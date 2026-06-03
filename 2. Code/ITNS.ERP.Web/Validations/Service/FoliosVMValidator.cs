using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Service;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;

namespace ITNS.ERP.Web.Validations
{
    public class FoliosVMValidator : AbstractValidator<FoliosVM>
    {
        public FoliosVMValidator()
        {

            RuleFor(r => r.Full_Name).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Phone).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Email).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Email).EmailAddress().WithMessage(Resource.EmailInvalid);

            RuleFor(r => r.ResponsibleDepartment).NotEmpty().WithMessage(Resource.Required);

           
            When(r =>r.ResponsibleDepartment == ResponsibleDepartment.Ingenieria ||r.ResponsibleDepartment == ResponsibleDepartment.Calidad, () =>
                  {
                     
                      RuleFor(r => r.Full_NameCustomer).NotEmpty().WithMessage(Resource.Required);
                      RuleFor(r => r.ChannelId).NotEmpty().WithMessage(Resource.Required);
                      RuleFor(r => r.TypeServiceId).NotEmpty().WithMessage(Resource.Required);
                  });

            When(r => r.ResponsibleDepartment == ResponsibleDepartment.Alcoholimetros, () =>
            {
                RuleFor(r => r.CustomerId).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.Lst_Breathalysers).NotNull().WithMessage(Resource.Required);
                RuleForEach(r => r.Lst_Breathalysers).SetValidator(new Folio_BreathalysersVMValidator());

            });

            When(r => r.EstatusId == 5, () =>
            {
                this.RuleFor(a => a.Lst_Answers).NotEmpty();
                this.RuleForEach(r => r.Lst_Answers).SetValidator(new Folio_Questions_AnswerVMValidator());
            });
        }
    }
}