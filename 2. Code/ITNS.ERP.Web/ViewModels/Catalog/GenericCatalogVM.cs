using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class GenericCatalogVM: IValidatableObject
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public int? Index { get; set; }//For initial charge in Import controller

        public GenericCatalogVM(Country c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
        }

        public GenericCatalogVM(CustomerShipTo s)
        {
            this.Id = s.Id;
            this.Name = s.Name;
        }
        public GenericCatalogVM(CustomsRegime c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public GenericCatalogVM(Model.Type c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }

        public GenericCatalogVM(Model.Class c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }

        public GenericCatalogVM(Model.Group c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }

        public GenericCatalogVM(Model.SubGroup c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }

        public GenericCatalogVM(SAT_PaymentMethod c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
        }

        public GenericCatalogVM(SAT_TypeDocument c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
        }

        public GenericCatalogVM(SAT_TypeRelation c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
        }

        public GenericCatalogVM(SAT_WayToPay c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
        }

        public GenericCatalogVM(Model.Department c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }

        public GenericCatalogVM(CustomerType c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Description = c.Description;
            this.Active = c.Active;
        }

        public GenericCatalogVM(SaleType c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Description = c.Description;
            this.Active = c.Active;
        }

        public GenericCatalogVM(ProductSpecification p)
        {
            this.Id = p.Id;
            this.Code = p.Code;
            this.Name = p.Name;
            this.Description = p.Description;
            this.Active = p.Active;

        }

        public GenericCatalogVM(ObjectMaintenance o)
        {
            this.Id = o.Id;
            this.Code = o.Code;
            this.Name = o.Name;
            this.Description = o.Description;
            this.Active = o.Active;

        }

        public GenericCatalogVM(TypeMaintenance t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.Classification_1 t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.Classification_2 t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.Classification_3 t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.Classification_4 t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.Classification_5 t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.TypeContract t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.InvoicePComment t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.TypeServices t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.Channel t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.ServiceOffice t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.AssetsManagers t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }
        public GenericCatalogVM(Model.Questions t)
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;

        }

        public GenericCatalogVM(ExpenseType et)
        {
            this.Id = et.Id;
            this.Code = et.Code;
            this.Name = et.Name;
            this.Description = et.Description;
            this.Active = et.Active;
        }
        public GenericCatalogVM(TypeOfTransport et)
        {
            this.Id = et.Id;
            this.Code = et.Code;
            this.Name = et.Name;
            this.Description = et.Description;
            this.Active = et.Active;
        }
        public GenericCatalogVM(ContractExceptionService et)
        {
            this.Id = et.Id;
            this.Code = et.Code;
            this.Name = et.Name;
            this.Description = et.Description;
            this.Active = et.Active;
        }
        public GenericCatalogVM(TypeDocumentApproval et)
        {
            this.Id = et.Id;
            this.Code = et.Code;
            this.Name = et.Name;
            this.Description = et.Description;
            this.Active = et.Active;
        }

        public GenericCatalogVM(GroupVale et)
        {
            this.Id = et.Id;
            this.Code = et.Code;
            this.Name = et.Name;
            this.Description = et.Description;
            this.Active = et.Active;
        }
        public GenericCatalogVM(Retail_PayjoyModel et)
        {
            this.Id = et.Id;
            this.Code = et.Code;
            this.Name = et.Name;
            this.Description = et.Description;
            this.Active = et.Active;
        }


        /// <summary>
        /// constructur generico solo envuiarle el Model que tenga las caractericas de un model generico 
        /// </summary>
        public GenericCatalogVM(dynamic Gm)
        {
            this.Id = Gm.Id;
            this.Code = Gm.Code;
            this.Name = Gm.Name;
            this.Description = Gm.Description;
            this.Active = Gm.Active;

        }
        public GenericCatalogVM() { }

    

        
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new GenericCatalogVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.Active)] = Resource.Active,
                [MemberInfoGetting.GetMemberName(() => this.Description)] = Resource.Description
            };

            return Dic;
        }
    }
}