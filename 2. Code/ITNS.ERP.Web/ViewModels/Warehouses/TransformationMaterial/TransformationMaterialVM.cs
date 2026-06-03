using ITNS.ERP.Web.Validations.Warehouses.TrasnformationMaterial;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.TransformationMaterial
{
    public class TransformationMaterialVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int Folio { get; set; }
        public string FolioWithPrefix { get; set; }
        public string Comments { get; set; }
        public DateTime? CreateDate { get; set; }
        public string UserCreate { get; set; }
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }

        public List<TransformationMaterialItemVM> Product_MP { get; set; }
        public List<TransformationMaterialItemVM> Product_PT { get; set; }

        public TransformationMaterialVM(Model.TransformationMaterial m)
        {
            this.Id = m.Id;
            this.Folio = m.Folio;
            this.FolioWithPrefix = string.Format("{0}{1}", m.Company.CompanyStartFolio.PrefixConvertMP, m.Folio);
            this.Comments = m.Comments;
            this.CreateDate = m.Created_Date;
            this.UserCreate = m.User.UserName;
            this.WarehouseId = m.WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}", m.Warehouse?.Code, m.Warehouse?.Name);
            if (m.TransformationMaterialItem != null)
            {
                List<TransformationMaterialItemVM> lst_MP = new List<TransformationMaterialItemVM>();
                foreach (var item in m.TransformationMaterialItem.Where(a => a.ItIsMaterialRaw))
                    lst_MP.Add(new TransformationMaterialItemVM(item));

                this.Product_MP = lst_MP;

                List<TransformationMaterialItemVM> lst_PT = new List<TransformationMaterialItemVM>();
                foreach (var item in m.TransformationMaterialItem.Where(a => !a.ItIsMaterialRaw))
                    lst_PT.Add(new TransformationMaterialItemVM(item));
                this.Product_PT = lst_PT;


            }

        }

        public TransformationMaterialVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            return new TrasnformationMaterialVMValidator().Validate(this).Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}