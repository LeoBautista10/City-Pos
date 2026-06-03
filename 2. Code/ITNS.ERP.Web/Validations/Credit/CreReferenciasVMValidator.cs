using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreReferenciasVMValidator : AbstractValidator<CreReferenciasVM>
{
 public CreReferenciasVMValidator(){

	RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Nombre).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.ApPaterno).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.ApPaterno).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.ApMaterno).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.ApMaterno).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	
	//RuleFor(r => r.Email).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Email).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.Email).EmailAddress();

	RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);

	RuleFor(r => r.Telefono).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Telefono).MinimumLength(10).WithMessage(Resource.MinStringLength + "10");
	
	//RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);

	RuleFor(r => r.CodigoPostal).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.CodigoPostal).MinimumLength(5).WithMessage(Resource.MinStringLength + "5");


	RuleFor(r => r.Cat_StateId).NotEmpty().WithMessage(Resource.State + " " + Resource.Required);
	RuleFor(r => r.Cat_StateId).GreaterThan(0);

	RuleFor(r => r.Cat_CityId).NotEmpty().WithMessage(Resource.City + " " + Resource.Required);
	RuleFor(r => r.Cat_CityId).GreaterThan(0);

	RuleFor(r => r.Calle).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.NumeroExterior).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Colonia).NotEmpty().WithMessage(Resource.Required);



		}
	}
}
