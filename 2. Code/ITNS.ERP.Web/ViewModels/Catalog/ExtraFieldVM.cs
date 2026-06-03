using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ExtraFieldVM
    {
        public ExtraFieldVM () { }
        public int Id { get; set; }
        public int AEF_Id { get; set; }
        public string Code { get; set; }
        public string Name_MX { get; set; }
        public string Name_US { get; set; }
        public string Catalog_Code { get; set; }
        public bool Requerid { get; set; }
        public bool Filter { get; set; }
        public bool Active { get; set; }
        public string DefaultValue { get; set; }

        public int TypeFieldId { get; set; }
        public string TypeFieldCode { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public ExtraFieldVM(ExtraField m)
        {
            this.Id = m.Id;
            this.Code = m.Code;
            this.Name_MX = m.Name_MX;
            this.Name_US = m.Name_US;
            this.Catalog_Code = m.Catalog_Code;
            this.Requerid = m.Requerid;
            this.Filter = m.Filter;
            this.Active = m.Active;
            this.TypeFieldId = m.Sys_TypeFieldId_FK;
            this.Cat_CompanyId_FK = m.Cat_CompanyId_FK;
            this.TypeFieldCode = m.TypeField.Code;
            this.DefaultValue = m.DefaultValue;
        }
        public ExtraFieldVM(ArticleExtraField m)
        {
            this.Id = m.Cat_ExtraFieldId_FK;
            this.AEF_Id = m.Id;
            this.Code = m.ExtraField.Code;
            this.Name_MX = m.ExtraField.Name_MX;
            this.Name_US = m.ExtraField.Name_US;
            this.Catalog_Code = m.ExtraField.Catalog_Code;
            this.Requerid = m.ExtraField.Requerid;
            this.Filter = m.ExtraField.Filter;
            this.Active = m.ExtraField.Active;
            this.TypeFieldId = m.ExtraField.Sys_TypeFieldId_FK;
            this.Cat_CompanyId_FK = m.ExtraField.Cat_CompanyId_FK;
            this.TypeFieldCode = m.ExtraField.TypeField.Code;
            this.DefaultValue = m.Value;
        }
    }
}