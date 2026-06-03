using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels
{
    public class ArticleContractVM
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Serie { get; set; }
        public ArticleContractVM() { }

        public ArticleContractVM(Model.Warehouse_LotItem a)
        {
            this.Id = a.Id;
            this.Name = a.Warehouse_Lot.WarehouseItem.Article.Name;
            this.Code = a.Warehouse_Lot.WarehouseItem.Article.Code;
            this.Serie = a.NoSerie;
        }

    }
}