using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit.AppMovil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Credit
{
    public class CreAppMsgPopupVMValidator : AbstractValidator<CreAppMsgPopupVM>
	{
		public CreAppMsgPopupVMValidator()
		{
			RuleFor(r => r.MensajeHeader).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.MensajeHeader).MaximumLength(100).WithMessage($"{Resource.MaxStringLength} 100");

			RuleFor(r => r.MensajeDetalle).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.ImagenBase64).NotEmpty().WithMessage(Resource.Required);

		}

	}
}