using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Validations.HeyBanco.WebHooks.Create
{
    public class CreateWebHookOAuthValidatorVM : AbstractValidator<CreateWebHookOAuth>
    {
        public CreateWebHookOAuthValidatorVM()
        {
            RuleFor(x => x.authenticationType)
                .NotEmpty().WithMessage(Resource.Required)
                .Must(x => x == "A" || x == "C")
                .WithMessage(Resource.HeyAuthenticationType);

            RuleFor(x => x.clientId)
                .NotEmpty().WithMessage(Resource.Required)
                .When(x => x.authenticationType == "C");

            RuleFor(x => x.clientSecret)
                .NotEmpty().WithMessage(Resource.Required)
                .When(x => x.authenticationType == "C");

            RuleFor(x => x.authenticationUrl)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(8).WithMessage($"{Resource.MinStringLength} 8")
                .MaximumLength(1000).WithMessage($"{Resource.MaxStringLength} 1000")
                .Must(BeAValidNotificationOrAuthorizationUrl).WithMessage(Resource.ItDoesNotFollowTheRequiredFormat)
                .When(x => x.authenticationType == "C");


            RuleFor(x => x.notificationUrl)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(8).WithMessage($"{Resource.MinStringLength} 8")
                .MaximumLength(1000).WithMessage($"{Resource.MaxStringLength} 1000")
                .Must(BeAValidNotificationOrAuthorizationUrl).WithMessage(Resource.ItDoesNotFollowTheRequiredFormat);

            // RuleFor(x => x.authorizationUrl)
            //     .NotEmpty().WithMessage(Resource.Required)
            //     .MinimumLength(8).WithMessage($"{Resource.MinStringLength} 8")
            //     .MaximumLength(1000).WithMessage($"{Resource.MaxStringLength} 1000")
            //     .Must(BeAValidNotificationOrAuthorizationUrl).WithMessage(Resource.ItDoesNotFollowTheRequiredFormat);

            RuleFor(x => x.events)
                .NotEmpty().WithMessage(Resource.ItMustContainAtLeastOneItem);
        }
        //private bool BeAValidUrl(string url)
        //{
        //    return Uri.TryCreate(url, UriKind.Absolute, out _);
        //}

        private bool BeAValidNotificationOrAuthorizationUrl(string url)
        {
            return url.StartsWith("https://") &&
                   url.Contains("/callback-api/") &&
                   (url.Contains("/notifications") || url.Contains("/authorizations") || url.Contains("/authentication"));
        }


    }

    public class CreateWebHookApiKeyValidatorVM : AbstractValidator<CreateWebHookApiKey>
    {
        public CreateWebHookApiKeyValidatorVM()
        {
            RuleFor(x => x.authenticationType)
                .NotEmpty().WithMessage(Resource.Required)
                .Must(x => x == "A" || x == "C")
                .WithMessage(Resource.HeyAuthenticationType);

            RuleFor(x => x.token)
                .NotEmpty().WithMessage(Resource.Required)
                .When(x => x.authenticationType == "A");

            RuleFor(x => x.notificationUrl)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(8).WithMessage($"{Resource.MinStringLength} 8")
                .MaximumLength(1000).WithMessage($"{Resource.MaxStringLength} 1000")
                .Must(BeAValidNotificationOrAuthorizationUrl).WithMessage(Resource.ItDoesNotFollowTheRequiredFormat);

            RuleFor(x => x.authorizationUrl)
                .NotEmpty().WithMessage(Resource.Required)
                .MinimumLength(8).WithMessage($"{Resource.MinStringLength} 8")
                .MaximumLength(1000).WithMessage($"{Resource.MaxStringLength} 1000")
                .Must(BeAValidNotificationOrAuthorizationUrl).WithMessage(Resource.ItDoesNotFollowTheRequiredFormat);

            //RuleFor(x => x.events)
            //    .NotEmpty().WithMessage(Resource.ItMustContainAtLeastOneItem);
        }
        //private bool BeAValidUrl(string url)
        //{
        //    return Uri.TryCreate(url, UriKind.Absolute, out _);
        //}

        private bool BeAValidNotificationOrAuthorizationUrl(string url)
        {
            return url.StartsWith("https://") &&
                   url.Contains("/callback-api/") &&
                   (url.Contains("/notifications") || url.Contains("/authorization") || url.Contains("/authentication"));
        }


    }

}
