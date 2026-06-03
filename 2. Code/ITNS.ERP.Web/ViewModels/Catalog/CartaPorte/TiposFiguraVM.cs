using ITNS.ERP.Web.Validations.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.CartaPorte
{
    public class TiposFiguraVM:IValidatableObject
    {
        
        public int? Id { get; set; }
        public int? Sys_TipoFiguraId { get; set; }
        public string TipoFIgura { get; set; }
        public string RFCFigura { get; set; }
        public string NumeroLiciencia { get; set; }
        public string NombreFigura { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public bool Active { get; set; }
        public string FullAdress { get; set; }

        public TiposFiguraVM(Model.TiposFigura tp)
        {
            this.Id = tp.Id;
            this.Sys_TipoFiguraId = tp.Sys_TipoFiguraId_FK;
            this.TipoFIgura = string.Format("{0} | {1}", tp.SAT_CPorte_TiposFigura?.Code, tp.SAT_CPorte_TiposFigura?.Description);
            this.RFCFigura = tp.RFCFigura;
            this.NumeroLiciencia = tp.NumeroLiciencia;
            this.NombreFigura = tp.NombreFigura;
            this.CountryId = tp.City.State.Cat_CountryId_FK;
            this.StateId = tp.City.Cat_StateId_FK;
            this.CityId = tp.Cat_CityId_FK;
            this.Street = tp.Street;
            this.OutdoorNumber = tp.OutdoorNumber;
            this.InteriorNumber = tp.InteriorNumber;
            this.ReferenceStreet = tp.ReferenceStreet;
            this.Colony = tp.Colony;
            this.PostalCode = tp.PostalCode;
            this.Active = tp.Active;
            this.FullAdress = tp.FullAddres;
        }
        public TiposFiguraVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return new TiposFiguraVMValidator()
                                                  .Validate(this)
                                                  .Errors.Select(item =>
                                                   new ValidationResult(item.ErrorMessage,
                                                   new[] { item.PropertyName })
                                                   );


        }

        
    }
}