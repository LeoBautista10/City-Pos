using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.EntryNote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.ReceptionsManifiesto
{
    public class ReceptionsManifiestoItemItemsVM
    {
        public int? Id { get; set; }
        public int? RE_ReceptionItemId { get; set; }
        public int? NumberPallet { get; set; }
        public int? NumberBox { get; set; }
        public decimal? GrossWeigth { get; set; }
        public decimal? NetWeigth { get; set; }
        public decimal? PalletWeigth { get; set; }
        public decimal? BoxAverageWeigth { get; set; }
        public int GrupoId { get; set; }
        public string GroupName { get; set; }

        public ReceptionsManifiestoItemItemsVM(ReceptionItemManifiesto rim)
        {
            this.Id = rim.Id;
            this.RE_ReceptionItemId = rim.RE_ReceptionItemId_FK;
            this.NumberPallet = rim.NumberPallet;
            this.NumberBox = rim.NumberBox;
            this.GrossWeigth = rim.GrossWeight;
            this.NetWeigth = rim.NetWeight;
            this.BoxAverageWeigth = rim.BoxAverangeWeight;
            this.GrupoId = rim.Article.SubGroup.Cat_GroupId_FK;
        }
        public ReceptionsManifiestoItemItemsVM()
        {

        }
    }
}