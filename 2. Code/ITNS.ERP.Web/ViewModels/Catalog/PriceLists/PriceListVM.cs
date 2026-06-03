using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog.PriceLists;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.PriceLists
{
    public class PriceListVM:IValidatableObject
    {
        public int? Id { get; set; }
        public string Folio { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; } = true;
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public int? Version { get; set; }
        public int? ParentPriceListId { get; set; }
        public bool EnabledBtnClone { get; set; }
        public bool? Clone { get; set; } = true;
        public bool EnableBtnVersion { get; set; }
        public bool IsThisAPriceList { get; set; }//precio lista=True, lista de ofertas=false
        public List<PriceListItemsVM> PriceListItems { get; set; }
        public bool POSMayoreo { get; set; }//precio MAYOREO=True, lista de POS=false
        public string Action { get; set; }
        public PriceListVM(PriceList PL, bool Edit=false) {
            this.Id = PL.Id;
            this.Folio = PL.Folio.ToString();

            if (PL.PriceList_Parent != null)
            {
                var GetParentData = GetParent(PL);
                this.Folio = string.Format("{0}-{1}", GetParentData.Folio, PL.Version);
            }

            this.Name = PL.Name;
            this.Description = PL.Description;
            this.Active = PL.Active;
            this.DateStart = PL.DateStart;
            this.DateEnd = PL.DateEnd;
            this.Version = PL.Version;
            this.ParentPriceListId = PL.ParentPriceListId_FK;

            this.PriceListItems = new List<PriceListItemsVM>();

            PL.PriceListItems.OrderBy(a => a.Article.Cat_SubgroupId_FK).ToList()
                              .ForEach(item => this.PriceListItems.Add(new PriceListItemsVM(item, Edit)));
            this.IsThisAPriceList = PL.IsThisAPriceList;

            this.EnabledBtnClone = !PL.PriceList_Children.Any();
            this.EnableBtnVersion = !PL.PriceList_Children.Any();
            this.POSMayoreo = PL.POSMayoreo;
        }

        public PriceListVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PriceListVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }


        private PriceList GetParent(PriceList p)
        {
            if (p.PriceList_Parent != null)
                return GetParent(p.PriceList_Parent);
            else
                return p;
        }




    }

    public class PriceListVMBuilder
    {
        private readonly PriceListVM _PriceList = new PriceListVM();


        public PriceListVMBuilder(Model.PriceList PL) 
        {
            _PriceList.Id= PL.Id;
            _PriceList.Folio=PL.Folio.ToString();

            if (PL.PriceList_Parent != null)
            {
                var GetParentData = GetParent(PL);
                _PriceList.Folio = string.Format("{0}-{1}", GetParentData.Folio, PL.Version);
            }

            _PriceList.Name = PL.Name;
            _PriceList.Description = PL.Description;
            _PriceList.Active = PL.Active;
            _PriceList.DateStart = PL.DateStart;
            _PriceList.DateEnd = PL.DateEnd;
            _PriceList.Version = PL.Version;
            _PriceList.ParentPriceListId = PL.ParentPriceListId_FK;

            _PriceList.PriceListItems = new List<PriceListItemsVM>();

            //PL.PriceListItems.OrderBy(a => a.Article.Cat_SubgroupId_FK).ToList()
            //                  .ForEach(item => _PriceList.PriceListItems.Add(new PriceListItemsVM(item, Edit)));
            _PriceList.IsThisAPriceList = PL.IsThisAPriceList;

            _PriceList.EnabledBtnClone = !PL.PriceList_Children.Any();
            _PriceList.EnableBtnVersion = !PL.PriceList_Children.Any();
            _PriceList.POSMayoreo = PL.POSMayoreo;

            
        }

        public PriceListVMBuilder AddItems(List<PriceListItems> Items, bool Edit=false)
        {
            if (Items != null)
            {
                Items.OrderBy(a => a.Article.Cat_SubgroupId_FK).ToList()
                             .ForEach(item => _PriceList.PriceListItems.Add(new PriceListItemsVM(item, Edit)));
            }

            return this;

            

        }

        public PriceListVM Build()
        {
            return _PriceList;
        }
        private PriceList GetParent(PriceList p)
        {
            if (p.PriceList_Parent != null)
                return GetParent(p.PriceList_Parent);
            else
                return p;
        }
    }


}