using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit.AppMovil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Credit
{
    public class CrePreguntasFrecuentesVMValidator : AbstractValidator<CrePreguntasFrecuentesVM>
	{
		public CrePreguntasFrecuentesVMValidator()
		{
			RuleFor(r => r.Pregunta).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.Pregunta).MaximumLength(200).WithMessage($"{Resource.MaxStringLength} 200");

			RuleFor(r => r.Respuesta).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.ImagenBase64).NotEmpty().WithMessage(Resource.Required);

		}
	}
}