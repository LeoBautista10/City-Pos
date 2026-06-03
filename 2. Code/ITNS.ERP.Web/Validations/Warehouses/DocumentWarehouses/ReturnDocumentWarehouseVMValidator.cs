using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Validations.Warehouses.DocumentWarehouses
{
    public class ReturnDocumentWarehouseVMValidator : AbstractValidator<ReturnDocumentWarehouseVM>
    {
        public ReturnDocumentWarehouseVMValidator()
        {
            RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.DocumentWarehouseError1).OverridePropertyName("");

            RuleFor(x => x.Item).Must(ReceiveOne).WithMessage(Resource.ReturnDocumentWarehouseError2).OverridePropertyName("");

            RuleForEach(c => c.Item).SetValidator(new ReturnDocumentWarehouseItemVMValidator());
        }

        private bool ReceiveOne(IEnumerable<ReturnDocumentWarehouseItemVM> Items)
        {
            if (Items.Any(a => a.ToReturn > 0))
                return true;
            else
                return false;
        }
    }
}