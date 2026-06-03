using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.TransformationMaterial
{
    public class TransformationMaterialItemVM
    {
        public int? Index { get; set; }
        public int? Id { get; set; }
        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public int? UMId { get; set; }
        public string UM { get; set; }
        public decimal? Amount { get; set; }
        public string Comments { get; set; }
        public List<TransformationMaterialItemLotVM> Lst_TransformationMaterialItemLotVM { get; set; }
        public string JsonLots { get; set; }
        public bool? ItIsMaterialRaw { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? PercentageUnitCost { get; set; }
        public decimal? AverageCost { get; set; }

        public DateTime? ReceptionDate { get; set; }
        public DateTime? ExpireDate { get; set; }

        public TransformationMaterialItemVM(Model.TransformationMaterialItem i)
        {
            this.Id = i.Id;
            this.Article =string.Format("{0} | {1}",i.Article.Code, i.Article.Name);
            this.ArticleId = i.ArticleId_FK;
            this.UM = i.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.UMId = i.UnitOfMeasurementId_FK;
            this.Amount = i.Quantity;
            this.Comments = i.Comments;
            this.ItIsMaterialRaw = i.ItIsMaterialRaw;
            this.UnitCost = i.UnitCost;
            this.AverageCost = i.UnitCost;
            this.PercentageUnitCost = i.PercentageUnitCost;
            this.ReceptionDate = i.ReceptionDate;
            this.ExpireDate = i.ExpireDate;
            List<TransformationMaterialItemLotVM> lst_lot = new List<TransformationMaterialItemLotVM>();
            foreach (var item in i.TransformationMaterialItemLot)
                lst_lot.Add(new TransformationMaterialItemLotVM(item));

            this.JsonLots= JsonConvert.SerializeObject(lst_lot);
        }
        public TransformationMaterialItemVM()
        {

        }

    }
}