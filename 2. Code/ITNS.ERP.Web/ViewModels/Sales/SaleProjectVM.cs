using ITNS.ERP.Model;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Validations.Sales;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class SaleProjectVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Folio { get; set; }
        public int StatusId { get; set; }
        public string User { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? CommitmentDate { get; set; }
        public int? WarehouseId { get; set; }
        public int? CustomerId { get; set; }
        public bool? Foreign { get; set; }
        public int? CurrencyId { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime DateExchangeRate { get; set; }
        public int? PaymentTermsId { get; set; }
        public int? IncotermId { get; set; }
        public int? CustomerShipToId { get; set; }
        public string CustomerShipTo { get; set; }
        public string PurchaseOrderFileName { get; set; }
        public string RequestOffer { get; set; }
        public string ProjectName { get; set; }
        public bool? Retention { get; set; }
        public int? ValueTaxesId { get; set; }
        public string ValueTaxes { get; set; }

        public bool? Status { get; set; }
        public decimal? ProfitPercentage { get; set; }
        public string PurchaseOrder { get; set; }
        public string UserAuthorized { get; set; }
        public DateTime DateAuthorization { get; set; }
        public string CommentsAuthorization { get; set; }
        public string ResponsibleClient { get; set; }

        public decimal? IVA { get; set; }
        public decimal? IVA_Amount { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? Total { get; set; }
        public List<SaleProjectItemVM> Item { get; set; }
        public List<SaleProjectConceptVM> Concept { get; set; }

        public string Group { get; set; }
        public bool? Picking { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Index { get; set; }
        public bool? Clone { get; set; }

        public List<string> ObservationsFiles { get; set; }
        public List<SaleFilesVM> List_SaleFilesVM { get; set; }

        public SaleProjectVM(Model.Sale s)
        {
            this.Id = s.Id;
            this.Folio = string.Format("{0}{1}"
                , s.Company.CompanyStartFolio.PrefixSale, s.Folio
                );
            this.StatusId = s.SA_StatusId_FK;
            this.User = s.User_Created_User.FullName;
            this.Date = s.Created_Date;
            this.CommitmentDate = s.CommitmentDate;
            this.WarehouseId = s.WHS_WarehouseId_FK;
            this.CustomerId = s.Cat_CustomerId_FK;
            this.Foreign = s.Customer.Foreign;
            this.CurrencyId = s.Cat_CurrencyId_FK;
            this.PaymentTermsId = s.Cat_PaymentTermsId_FK;
            this.IncotermId = s.Cat_IncotermId_FK;
            this.CustomerShipToId = s.Cat_CustomerShipToId_FK;
            this.PurchaseOrder = s.PurchaseOrder;
            this.PurchaseOrderFileName = s.PurchaseOrderFileName;
            this.RequestOffer = s.Observations;
            this.ProjectName = s.ObservationsForCustomer;
            this.ResponsibleClient = s.ResponsibleClient;
            this.Retention = s.Retention == true ? true : false;
            this.ValueTaxesId = s.Cat_ValueTaxesId_FK;
            if (s.Cat_ValueTaxesId_FK != null)
            {
                this.ValueTaxes = string.Format("{0} | {1} | {2}%"
                    , s.ValueTaxes.Taxes.Name
                    , s.ValueTaxes.TaxClass.Name
                    , s.RetentionRate.Value.ToString("n2")
                    );
            }


            this.IVA = s.IVA;
            this.SubTotal = Tofixed._Tofixed(s.Sale_ProjectConcept.Sum(a => a.Sale_ProjectConceptItem.Sum(b => b.Quantity * b.UnitPrice)), 2);
            this.IVA_Amount = Tofixed._Tofixed((this.SubTotal.Value * (IVA / 100)).Value, 2);
            this.Total = Tofixed._Tofixed((this.SubTotal.Value + this.IVA_Amount).Value, 2);

            if (s.Authorized_Admin_UserId_FK != null)
            {
                this.UserAuthorized = s.User_Authorized_User.FullName;
                this.DateAuthorization = s.Authorized_Date.Value;
                this.CommentsAuthorization = s.Authorized_Comments;
                this.ProfitPercentage = s.ProfitPercentage;
            }

            List<SaleProjectConceptVM> Concept = new List<SaleProjectConceptVM>();
            if (s.Sale_ProjectConcept != null)
                foreach (var item in s.Sale_ProjectConcept)
                    Concept.Add(new SaleProjectConceptVM(item));
            this.Concept = Concept;

            List<SaleProjectItemVM> Item = new List<SaleProjectItemVM>();
            if (s.Sale_ProjectConcept.Any())
                foreach (var group in s.Sale_ProjectConcept)
                    foreach (var item in group.Sale_ProjectConceptItem)
                        Item.Add(new SaleProjectItemVM(item));
            this.Item = Item;

             List<SaleFilesVM> List_SaleFiles = new List<SaleFilesVM>();

            if (s.SaleFiles != null)
            {
                foreach (var itemfile in s.SaleFiles)
                    List_SaleFiles.Add(new SaleFilesVM(itemfile));

            }

            this.List_SaleFilesVM = List_SaleFiles;


    }


        public SaleProjectVM(Sale_ProjectConcept p)
        {
            this.Id = p.Id;
            this.Name =p.Name;
            this.Description = p.Description;
            this.Index = p.Index;
            //this.Group = p.Group;//TODO CONCEPTO
            this.Picking = true;
            if (p.Sale_ProjectConceptItem != null)
            {
                List<SaleProjectItemVM> lst = new List<SaleProjectItemVM>();
                foreach (var Project in p.Sale_ProjectConceptItem)
                    lst.Add(new SaleProjectItemVM(Project,true));
                this.Item = lst;
            }
        }

        public SaleProjectVM(int Index,string Name,string Description, IEnumerable<PickingListItem_ProjectGroupItem> p,bool Clone=false)
        {
                this.Picking = true;
            //this.Group = Group;
            this.Name = Name;
            this.Description = Description;
            this.Index = Index;
            

            List<SaleProjectItemVM> lst = new List<SaleProjectItemVM>();
            foreach (var Project in p)
                lst.Add(new SaleProjectItemVM(Project,Clone));

            this.Item = lst;
        }

        public SaleProjectVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new SaleProjectVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}