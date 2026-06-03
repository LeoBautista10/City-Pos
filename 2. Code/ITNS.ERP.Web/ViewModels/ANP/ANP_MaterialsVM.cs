using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.RequestQuotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace ITNS.ERP.Web.ViewModels
{
    public class ANP_MaterialsVM
    {
        public int ANP_Id { get; set; }
        public int MaterialId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal? Amoount { get; set; }
        public ANP_MaterialsVM() { }
        public ANP_MaterialsVM(ANP_Materials anp_m)
        {
            this.ANP_Id = anp_m.ANP_ApprovalNewProductsId_FK;
            this.MaterialId = anp_m.ArticleId_FK;
            this.Code = anp_m.Code;
            this.Name = anp_m.Name;
            this.Amoount = anp_m.ConsumedAmount;

        }
    }
}