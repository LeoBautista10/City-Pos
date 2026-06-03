using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Validations.Sales.CartaPorte;
using ITNS.ERP.Web.ViewModels.Invoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class InvoiceTransferInformationVMValidator : AbstractValidator<InvoiceTransferInformationVM>
    {
        public InvoiceTransferInformationVMValidator(bool AddCartaPorte, bool ValidateLocationAndGoods = true)
        {
            if (AddCartaPorte)
            {
                RuleFor(r => r.AutoTransporteId).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.IdentificacionVehicularId).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.SeguroId).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.TiposFiguraTransporteId).NotNull().WithMessage(Resource.Required);

                When(r => r.TranspInternac == true, () => {
                    RuleFor(r => r.PaisOrigenDestinoId).NotNull().WithMessage(Resource.Required);
                    RuleFor(r => r.RegimenAduaneroId).NotNull().WithMessage(Resource.Required);
                });
            }
            if (ValidateLocationAndGoods)
            {
                RuleFor(r => r.Lst_LocationsVM).NotNull().WithMessage("Agregar al menos un origen y un destino");
                RuleForEach(r => r.Lst_LocationsVM).SetValidator(new InvoiceTransferInformation_LocationsVMValidator());
                RuleFor(r => r.Lst_GoodsVM).NotNull().WithMessage("Agregar al menos una mercancia");

            When(r => r.TranspInternac == true, () => {
                RuleForEach(r => r.Lst_GoodsVM).SetValidator(new InvoiceTransferInformation_GoodsVMValidator(true));
            });

            When(r => r.TranspInternac == false, () => {
                RuleForEach(r => r.Lst_GoodsVM).SetValidator(new InvoiceTransferInformation_GoodsVMValidator(false));
            });



            RuleFor(r => r.PesoBrutoTotal).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.PesoBrutoTotal).GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
            }
         


        }
    }
}