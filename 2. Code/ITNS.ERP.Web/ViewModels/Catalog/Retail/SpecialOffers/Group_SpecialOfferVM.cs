using ITNS.ERP.Web.Validations.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers
{
    public class Group_SpecialOfferVM:GenericCatalogVM, IValidatableObject
    {
        public bool? IsItAGiftGroup { get; set; }//Grupo Regalo=True Grupo Promocion =false
        public List<Group_SpecialOfferItemsVM> Items { get; set; }

        public Group_SpecialOfferVM(Model.Group_SpecialOffer Offer)
        {
            this.Id = Offer.Id;
            this.Code = Offer.Code;
            this.Name = Offer.Name;
            this.Description = Offer.Description;
            this.Active = Offer.Active;
            this.IsItAGiftGroup = Offer.IsItAGiftGroup;
            this.Items = new List<Group_SpecialOfferItemsVM>();
            Offer.Group_SpecialOfferItems.ToList()
                                         .ForEach(item => Items.Add(new Group_SpecialOfferItemsVM(item)));
        }
        public Group_SpecialOfferVM()
        {

        }

        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {

            return new Group_SpecialOfferVMValidator()
                                                 .Validate(this)
                                                 .Errors
                                                 .Select(item =>
                                                                new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })
                                                          );
            
        }
    }
}