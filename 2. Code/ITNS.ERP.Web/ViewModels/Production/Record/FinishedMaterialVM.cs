using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Production.Record;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.Record
{
    public class FinishedMaterialVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Folio { get; set; }
        public int? PlanningHeadId { get; set; }
        public int? Quantity { get; set; }
        public int? StandardPack { get; set; }
        public string Observation { get; set; }
        public bool? Authorize { get; set; }
        public string Sale { get; set; }
        public string Customer { get; set; }
        public string Planning { get; set; }
        public string Article { get; set; }
        public DateTime RequiredDate { get; set; }
        public DateTime Date { get; set; }
        public string AuthorizeObservation { get; set; }
        public bool CanDelete { get; set; }


        public FinishedMaterialVM(PlanningFinishedProduct pfp)
        {
            this.Id = pfp.Id;
            this.Folio = string.Format("{0}{1}", pfp.PlanningHead.Company.CompanyStartFolio.PrefixFinishedProduct, pfp.Folio);
            this.PlanningHeadId = pfp.Pln_PlanningHeadId_FK;
            this.Quantity = pfp.Quantity;
            this.Observation = pfp.Observations;
            this.Authorize = pfp.Authorize;
            this.Sale = string.Format("{0}{1}-{2}"
                ,pfp.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,pfp.PlanningHead.SaleItem.Sale.Folio
                ,pfp.PlanningHead.SaleItem.Index
                );
            this.Customer = string.Format("{0} | {1}"
                ,pfp.PlanningHead.SaleItem.Sale.Customer.Code
                ,pfp.PlanningHead.SaleItem.Sale.Customer.Name
                );
            this.Planning = string.Format("{0}{1}"
                ,pfp.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                , pfp.PlanningHead.Folio
                );
            this.Article = string.Format("{0} | {1}"
                ,pfp.PlanningHead.SaleItem.Article.Code
                ,pfp.PlanningHead.SaleItem.Article.Name
                );
            this.RequiredDate = pfp.PlanningHead.SaleItem.RequiredDate;
            this.Date = pfp.Created_Date;
            this.AuthorizeObservation = pfp.AuthorizeObservations;
            this.CanDelete = pfp.PlanningHead.PlanningMachine.FirstOrDefault().Close == true ? false : true;
        }

        public FinishedMaterialVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new FinishedMaterialVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}