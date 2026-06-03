using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Invoice.Traslate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales.CartaPorte
{
    public class InvoiceTransferInformation_GoodsVMValidator : AbstractValidator<InvoiceTransferInformation_GoodsVM>
    {
        public InvoiceTransferInformation_GoodsVMValidator(bool InternationalTransport=false)
        {
            RuleFor(a => a.BienesTransp).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.BienesTransp).MaximumLength(10).WithMessage(Resource.MaxStringLength+" 10");
            RuleFor(a => a.ClaveSTCC).MaximumLength(10).WithMessage(Resource.MaxStringLength + " 10");
            RuleFor(a => a.Descripcion).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.Descripcion).MaximumLength(1000).WithMessage(Resource.MaxStringLength + " 1000");
            RuleFor(a => a.Cantidad).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.Cantidad).GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
            RuleFor(a => a.Peso_Kg).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.Peso_Kg).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            RuleFor(a => a.UnitOfMeasureId).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.Dimensiones).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(a => a.MaterialPeligroso).NotNull().WithMessage(Resource.Required);

            When(a => a.MaterialPeligroso == true, () => {
                RuleFor(a => a.MaterialPeligrosoId).NotNull().WithMessage(Resource.Required);
                //RuleFor(a => a.CveMaterialPeligroso).MaximumLength(12).WithMessage(Resource.MaxStringLength + " 12");
                RuleFor(a => a.DescripEmbalaje).MaximumLength(100).WithMessage(Resource.MaxStringLength + " 100");
                RuleFor(a => a.TipoEmbalajeId).NotNull().WithMessage(Resource.Required);
            });
            if(InternationalTransport)
            {
                RuleFor(a => a.FraccionArancelaria).NotNull().WithMessage(Resource.Required);
                RuleFor(a => a.Sys_TipoMateriaId).NotNull().WithMessage(Resource.Required);
            }
            RuleFor(a => a.FraccionArancelaria).MaximumLength(15).WithMessage(Resource.MaxStringLength + " 15");
            RuleFor(a => a.UUIDComercioExt).MaximumLength(40).WithMessage(Resource.MaxStringLength + " 40");
            RuleFor(a => a.UUIDComercioExt).Matches("[a-f0-9A-F]{8}-[a-f0-9A-F]{4}-[a-f0-9A-F]{4}-[a-f0-9A-F]{4}-[a-f0-9A-F]{12}").WithMessage(Resource.NoStandard);

              
        }
    }
}