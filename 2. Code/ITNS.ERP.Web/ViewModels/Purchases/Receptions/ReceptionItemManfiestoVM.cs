using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Receptions
{
    public class ReceptionItemManfiestoVM
    {
        public int? ReceptionItemId { get; set; }
        public int? Index { get; set; }
        public int? ItemId { get; set; }
        public string Item { get; set; }
        public int? BultosCajas { get; set; }
        public decimal? KgBrutos { get; set; }
        public decimal? KgNetos { get; set; }
        public decimal? PesoTarima { get; set; }
        public decimal? KGPromedioCaja { get; set; }
        public decimal? QuantityReturn { get; set; }
        public decimal? QuantityToReturn { get; set; }
        public int? ArticleId { get; set; }

        public ReceptionItemManfiestoVM(Model.ReceptionItemManifiesto m) {
            this.Index = m.NumberPallet;
            this.ReceptionItemId = m.RE_ReceptionItemId_FK;
            this.ItemId = m.CatArticle_ItemId_FK;
            this.Item = m.Article.Name;
            this.BultosCajas = m.NumberBox;
            this.KgBrutos = m.GrossWeight;
            this.KgNetos = m.NetWeight;
            this.PesoTarima = m.PalletWeight;
            this.KGPromedioCaja = m.BoxAverangeWeight;
            this.QuantityReturn = m.ReceptionItem.Return??0;

        }
        public ReceptionItemManfiestoVM() { }
    }
}