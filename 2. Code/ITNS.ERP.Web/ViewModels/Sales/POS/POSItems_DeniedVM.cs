using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Sales.POS;
using ITNS.ERP.Web.ViewModels.Catalog.Customer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class POSItems_DeniedVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int? Cat_ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemBrand { get; set; }
        public int? Cat_CustomerId { get; set; }
        public string Customer { get; set; }
        public int? Cat_BrandId { get; set; }
        public string Brand { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Observation { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Price { get; set; }
        public string ProductLine { get; set; }
        public string Category { get; set; }
        public string Model { get; set; }
        public string Description { get; set; }
        public string UserCreated { get; set; }
        public string Date { get; set; }
        public bool ContainsArticleFk { get; set; }

        public string WarehouseName { get; set; }

        public int? LotItemIdOrLotId { get; set; }
        public ProspectVM vm { get; set; } // vm prospectos
        public bool? CanYouChangeBranch { get; set; } = false;

        public int Cat_WarehouseId { get; set; }
        public int? RetailTypeSaleId { get; set; }


        public int? Atributo_CatC1_Id { get; set; }
        public int? Cat_GrupoId { get; set; }
        public int? Cat_SubGrupoId { get; set; }
        public int? Cat_ThirdgrupoId { get; set; }
        public int? Model_CatC4_Id { get; set; }


        public int? Cat_ProspectId { get; set; }

        public POSItems_DeniedVM() { }
        public POSItems_DeniedVM(Model.POSItems_Denied PID)
        {
            this.Id = PID.Id;
            this.Cat_ItemId = PID.Cat_ItemId_FK;
            this.ItemCode = PID.Article?.Code;
            this.ItemName = PID.Article?.Name;
            this.ItemDescription = PID.Article?.Description;
            this.ItemBrand = PID.Article?.Cat_Brand?.Name;
            this.Cat_CustomerId = PID.Cat_CustomerId_FK==null?0: PID.Cat_CustomerId_FK;
            this.Customer = PID.Customer?.Name;
            this.Brand = PID.Brand?.Name;
            this.Code = PID.Code==null?PID.Article?.Code: PID.Code;
            this.Name = PID.Name;
            this.Observation = PID.Observation;
            this.Quantity = PID.Quantity;
            this.Price = PID.Price;
            this.ProductLine = PID.ProductLine;
            this.Category = PID.Category;
            this.Model = PID.Model;
            this.Description = PID.Description;
            this.UserCreated = PID.User.FullName;
            this.Date = string.Format("{0:yyyy-MM-dd}", PID.Created_Date);

            this.ContainsArticleFk = PID.Cat_ItemId_FK != null;

            this.WarehouseName = PID.Warehouse.Name;
            this.Cat_WarehouseId = PID.Cat_WarehouseId_FK.Value;

            this.vm =(PID.Customer!=null)? new ProspectVM(PID.Customer):null;

            this.Cat_BrandId = PID.Cat_BrandId_Fk;
            this.Atributo_CatC1_Id = PID.Atributo_Cat_Classification1Id_FK;
            this.Cat_GrupoId=PID.SubGroup?.Cat_GroupId_FK;
            this.Cat_SubGrupoId = PID.Cat_SubGroupId_FK;
            this.Cat_ThirdgrupoId = PID.Cat_ThirdGroupId_FK;
            this.Model_CatC4_Id = PID.Model_Cat_Classification4Id_FK;



        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new POSItems_DeniedVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }


    }
}