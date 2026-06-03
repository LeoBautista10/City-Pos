using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Validations.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers
{
    public class SpecialOfferVM:IValidatableObject
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool Active { get; set; } = true;
        public List<SpecialOfferItemsVM> Items { get; set; }
        public List<SpecialOfferDaysVM> Days { get; set; }
        public List<SpecialOfferWarehousesVM> SpecificWarehouses { get; set; } = new List<SpecialOfferWarehousesVM>();
        public List<SpecialOfferCustomersVM> SpecificCustomers { get; set; } = new List<SpecialOfferCustomersVM>();
        public SpecialOfferVM(Model.SpecialOffer offer)
        {
            this.Id = offer.Id;
            this.Name = offer.Name;
            this.Description = offer.Description;
            this.DateStart = offer.DateStart;
            this.DateEnd = offer.DateEnd;
            this.Active = offer.Active;
            this.Items = new List<SpecialOfferItemsVM>();

            offer.SpecialOfferItems.ToList()
                                   .ForEach(item => this.Items.Add(new SpecialOfferItemsVM(item)));
                                

            this.Days = new List<SpecialOfferDaysVM>();

            offer.SpecialOfferDays.ToList()
                                  .ForEach(_Day => Days.Add(new SpecialOfferDaysVM(_Day)));

            int dia = 0;
            List<SpecialOfferDaysVM> dias = new List<SpecialOfferDaysVM>();
            while (dia < 7)
            {
                if (!this.Days.Any(a => a.Day == (DayOfWeek)dia))
                {
                    this.Days.Add(new SpecialOfferDaysVM()
                    {
                        Day = (DayOfWeek)dia,
                        DayName = Utilities.GetDayByDayOfWeek((DayOfWeek)dia),
                        Enable = false,
                    });
                }
          
                dia++;
            }
            this.Days=Days.OrderBy(a=>a.Day).ToList();

            offer.SpecialOfferSpecificWarehouses
                 .ToList()
                 .ForEach(warehouse => this.SpecificWarehouses.Add(new SpecialOfferWarehousesVM(warehouse)));

            offer.SpecialOfferSpecificCustomers
                 .ToList()
                 .ForEach(provider => this.SpecificCustomers.Add(new SpecialOfferCustomersVM(provider)));

        }
        public SpecialOfferVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return new SpecialOfferVMValidator()
                                                 .Validate(this)
                                                 .Errors
                                                 .Select(item =>
                                                                new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })
                                                          );
        }
    }
}