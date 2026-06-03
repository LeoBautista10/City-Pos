using ITNS.ERP.Web.ViewModels.Invoice.Complementos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.Traslate
{
    public class InvoiceTransferInformation_GoodsVM
    {
        public int? CFDI_InvoiceTransferInformationId { get; set; }
        public string BienesTransp { get; set; }//clave producto/servicio (SAT)
        public string ClaveSTCC { get; set; }//se ocupara para tarsnporte ferroviario 
        public string Descripcion { get; set; }
        public decimal? Cantidad { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public string UnitOfMeasure { get; set; }
        public string Dimensiones { get; set; }//Atributo opcional para expresar las medidas del empaque de los bienes y/o mercancías que se trasladan en los distintos medios de transporte. Se debe registrar la longitud, la altura y la anchura en centímetros o en pulgadas, separados dichos valores con una diagonal, i.e. 30/40/30cm.
        public decimal? Peso_Kg { get; set; }
        public List<InvoiceTransferInformation_GoodsQuantityTransportedVM> Lst_QuantityTransportedVM{ get; set;}
        public bool? MaterialPeligroso { get; set; } = false;
        public int? MaterialPeligrosoId { get; set; } = null;
        public string CveMaterialPeligroso { get; set; }
        public int? TipoEmbalajeId { get; set; } = null;
        public string TipoEmbalaje { get; set; }
        public string DescripEmbalaje { get; set; }

        public decimal? ValorMercancia { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public string FraccionArancelaria { get; set; }
        public string Pedimentos { get; set; }
        public string UUIDComercioExt { get; set; }
        public string InputExtra { get; set; } = "";
        public int? Cat_ArticleId { get; set; }
        public int? Sys_TipoMateriaId { get; set; }
        public InvoiceTransferInformation_GoodsVM(Model.CFDI_InvoiceTransferInformation_Goods Goods)
        {
            this.CFDI_InvoiceTransferInformationId = Goods.CFDI_InvoiceTransferInformationId_FK;
            this.BienesTransp = Goods.BienesTransp;
            this.ClaveSTCC = Goods.ClaveSTCC;
            this.Descripcion = Goods.Descripcion;
            this.Cantidad =decimal.Round( Goods.Cantidad,2);
            this.UnitOfMeasureId = Goods.UnitOfMeasureId_FK;
            this.UnitOfMeasure = Goods.UnitOfMeasure.Code;
            this.Dimensiones = Goods.Dimensiones;
            this.Peso_Kg =decimal.Round( Goods.Peso_Kg,2);
            this.MaterialPeligroso = Goods.MaterialPeligroso;
            //this.CveMaterialPeligroso = Goods.CveMaterialPeligroso;
            this.MaterialPeligrosoId = Goods.MaterialPeligrosoId_FK;
            this.CveMaterialPeligroso = Goods.SAT_CPorte_MaterialPeligroso?.Code;

            this.TipoEmbalajeId = Goods.TipoEmbalajeId_FK;
            TipoEmbalaje = Goods.SAT_CPorte_TipoEmbalaje?.Code;
            this.DescripEmbalaje = Goods.DescripEmbalaje;
            this.ValorMercancia = Goods.ValorMercancia;
            this.CurrencyId = Goods.CurrencyId_FK;
            this.Currency = Goods.Currency?.Code;
            this.FraccionArancelaria = Goods.FraccionArancelaria;
            this.UUIDComercioExt = Goods.UUIDComercioExt;

            var Lst_Quantity = new List<InvoiceTransferInformation_GoodsQuantityTransportedVM>();
            if (Goods.CFDI_InvoiceTransferInformation_GoodsQuantityTransported != null && Goods.CFDI_InvoiceTransferInformation_GoodsQuantityTransported.Any())
                Goods.CFDI_InvoiceTransferInformation_GoodsQuantityTransported.ToList().ForEach(quantity => Lst_Quantity.Add(new InvoiceTransferInformation_GoodsQuantityTransportedVM(quantity)));
            this.Lst_QuantityTransportedVM = Lst_Quantity; 

            StringBuilder sb = new StringBuilder();
            Goods.CFDI_InvoiceTransferInformation_GoodsPedimentos.ToList().ForEach(pedimento => sb.Append(string.Format("{0}, ", pedimento.Pedimento)));
            this.Pedimentos = sb.ToString();
            this.Sys_TipoMateriaId = Goods.Sys_SAT_CPorte_TipoMateriaId_FK;
        }
        
        public InvoiceTransferInformation_GoodsVM()
        {

        }
    }
}