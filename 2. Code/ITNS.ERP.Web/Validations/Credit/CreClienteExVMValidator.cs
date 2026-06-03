using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreClienteExVMValidator : AbstractValidator<CreClienteExVM>
{
 public CreClienteExVMValidator(){
	RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Nombre).Length(0, 150).WithMessage(Resource.MaxStringLength + "150");
	RuleFor(r => r.ApPaterno).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.ApPaterno).Length(0, 150).WithMessage(Resource.MaxStringLength + "150");
	//RuleFor(r => r.ApMaterno).NotEmpty().WithMessage(Resource.Required);
	//RuleFor(r => r.ApMaterno).Length(0, 150).WithMessage(Resource.MaxStringLength + "150");
	
	RuleFor(r => r.FechaNacimiento).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Cat_CountryId).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Cat_StateId).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Cat_CityId).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.DirCalle).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.DirCalle).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.DirCiudad).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.DirCiudad).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.DirCol).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.DirCol).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.DirEstado).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.DirEstado).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");

	RuleFor(r => r.CURP).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.CURP).Length(18).WithMessage(Resource.MinStringLength + "18");

	RuleFor(r => r.INE).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.INE).Length(18).WithMessage(Resource.MaxStringLength + "18");

	RuleFor(r=>r.NumeroExterior).NotEmpty().WithMessage(Resource.Required);

	RuleFor(r => r.Telefono).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Telefono).Length(10).WithMessage(Resource.MinStringLength + "10");


	RuleFor(r => r.CodigoPostal).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.CodigoPostal).MinimumLength(5).WithMessage(Resource.MinStringLength + "5");
	RuleFor(r => r.CodigoPostal).MaximumLength(5).WithMessage(Resource.MaxStringLength + "5");



		}
	}
}
