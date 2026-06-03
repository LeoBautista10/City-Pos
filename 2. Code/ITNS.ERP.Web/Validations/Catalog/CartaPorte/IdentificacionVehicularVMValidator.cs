using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;

namespace ITNS.ERP.Web.Validations.Catalog.CartaPorte
{
    public class IdentificacionVehicularVMValidator : AbstractValidator<IdentificacionVehicularVM>
    {
        public IdentificacionVehicularVMValidator()
        {
            RuleFor(r => r.Sys_ConfiguracionVehicularId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_SegurosId).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.Cat_RegionId).NotEmpty().WithMessage(Resource.Required);//REGION NO ES REQUERIDO PARA EL sat(ESTE CATALOGO LO TRABAJARAN TODOS LO CLIEENTES, solo lo ocupa lmx)

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Placa).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Placa).Matches("^[a-zA-Z0-9]*$").WithMessage(Resource.OnlyAlphanumericAllowed);

            RuleFor(r => r.AnioModelo).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Max_Load).NotNull().WithMessage(Resource.Required)
                                    .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
        }
    }
}