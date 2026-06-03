using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Invoice.Traslate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales.CartaPorte
{
    public class InvoiceTransferInformation_LocationsVMValidator : AbstractValidator<InvoiceTransferInformation_LocationsVM>
    {
        public InvoiceTransferInformation_LocationsVMValidator() {
            RuleFor(a => a.TipoUbicacion).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.ID_Ubicacion).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.RFC_RemitenteDestinatario).NotNull().WithMessage(Resource.Required);
            When(a => a.RFC_RemitenteDestinatario.Equals("XEXX010101000"), () => {
                RuleFor(a => a.NumRegIdTrib).NotNull().WithMessage(Resource.Required);
                RuleFor(a => a.ResidenciaFiscalId).NotNull().WithMessage(Resource.Required);
            });

            RuleFor(a => a.NombreRemitenteDestinatario).MaximumLength(120).WithMessage(Resource.MaxStringLength+" 120");
            RuleFor(a => a.NumRegIdTrib).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 40");
            RuleFor(a => a.FechaHora_SalidaLlegada).NotNull().WithMessage(Resource.Required);
            When(a => a.TipoUbicacion == Model.System.enums.CartaPorteTipoUbicacion.Destino, () => {
                RuleFor(a => a.DistanciaRecorrida).NotNull().WithMessage(Resource.Required);
                RuleFor(a => a.DistanciaRecorrida).GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
            });

            //DOmicilio
            RuleFor(a => a.Street).MaximumLength(100).WithMessage(Resource.MaxStringLength + " 100");
            RuleFor(a => a.OutdoorNumber).MaximumLength(10).WithMessage(Resource.MaxStringLength + " 10");
            RuleFor(a => a.InteriorNumber).MaximumLength(10).WithMessage(Resource.MaxStringLength + " 10");
            RuleFor(a => a.Colony).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(a => a.Reference).MaximumLength(250).WithMessage(Resource.MaxStringLength + " 250");
            RuleFor(a => a.PostalCode).MaximumLength(12).WithMessage(Resource.MaxStringLength + " 12");

        }
    }
}