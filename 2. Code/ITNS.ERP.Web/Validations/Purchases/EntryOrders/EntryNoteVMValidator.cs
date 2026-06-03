using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.EntryNote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Purchases.EntryOrders
{
    public class EntryNoteVMValidator : AbstractValidator<EntryNoteVM>
    {
        public EntryNoteVMValidator()
        {
            When(a => a.Action == "Create" || a.Action=="Edit", () =>
            {
                RuleForEach(c => c.Lst_EntryNoteItems).SetValidator(new EntryNoteItemVMValidator("Create"));
            });

            When(a => a.Action == "ReturnItems" , () =>
            {
                RuleForEach(c => c.Lst_EntryNoteItems).SetValidator(new EntryNoteItemVMValidator("ReturnItems"));
            });

            When(a => a.Action == "AddCost", () =>
            {
                RuleFor(a => a.IsItPaidInCash).NotEmpty().WithMessage(Resource.Required);
                RuleForEach(c => c.Lst_EntryNoteItems).SetValidator(new EntryNoteItemVMValidator("AddCost"));
            });





            RuleFor(a => a.LocationId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.DepartmentId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.GroupId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.ProviderId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.WarehouseId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.PaymentTermsId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.CurrencyId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.DeviceId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Observations).MaximumLength(250).WithMessage(Resource.LessThanOrEqualTo+" 250");

            RuleFor(c => c.Lst_EntryNoteItems).NotEmpty().WithMessage(Resource.Required);

            
        }

       
    }
}