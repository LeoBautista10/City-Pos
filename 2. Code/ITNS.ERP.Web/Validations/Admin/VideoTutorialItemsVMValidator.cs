using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Admin
{
    public class VideoTutorialItemsVMValidator : AbstractValidator<VideoTutorialItemVM>
    {
        public VideoTutorialItemsVMValidator()
        {

            RuleFor(a => a.Order).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(a => a.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
           // RuleFor(a => a.NameFile).NotEmpty().WithMessage(Resource.Required);

        }
    }
}