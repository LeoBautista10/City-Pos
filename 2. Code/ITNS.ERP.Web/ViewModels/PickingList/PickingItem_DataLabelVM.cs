using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PickingItem_DataLabelVM
    {
        public int Id { get; set; }
        public string ItemBarCode { get; set; }
        public string ItemCode { get; set; }

        public DateTime ProductionDate { get; set; }
        public decimal Weight { get; set; }
        public string OtherData { get; set; }
        public int? Pallet { get; set; }

        public PickingItem_DataLabelVM(Model.PickingItem_DataLabel l)
        {
            this.Id = l.Id;
            this.Weight = l.Weight;
            this.ItemBarCode = l.ValueLabel;
            this.ProductionDate = l.ProductionDate;

            if (this.ProductionDate == null)
                this.ProductionDate = DateTime.Now;

           var Interprete= ITNS.ERP.Services._Utils.GS1Parser.GetDataFromBarCodeGS1128(l.ValueLabel);
            if (Interprete != null)
            {
                var _ItemCode = Interprete.ObtenerPorAI("01")?.Valor;
                if (_ItemCode != null)
                    this.ItemCode = _ItemCode.ToString();

                var _OtherData = Interprete.ObtenerPorAI("21")?.Valor;

                if(_OtherData!=null)
                    this.OtherData = _OtherData.ToString();
                 
    //           var _ProductionDate = Interprete.ObtenerPorAI("13")?.Valor;

    //            if(_ProductionDate==null)
    //                _ProductionDate = Interprete.ObtenerPorAI("11")?.Valor;

    //            if (_ProductionDate!=null)
    //            {
    //                string formato = "yyMMdd";
    //                if (DateTime.TryParseExact(_ProductionDate.ToString(), formato,
    //CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaValida))
    //                {
    //                    this.ProductionDate = fechaValida;
    //                }

                    
    //            }

            }


            this.Pallet = l.Pallet;
        }

        public PickingItem_DataLabelVM()
        {

        }
    }
}