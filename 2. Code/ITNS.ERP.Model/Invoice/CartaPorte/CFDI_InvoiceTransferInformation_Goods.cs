using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CFDI_InvoiceTransferInformation_Goods : CommonTableTrackingWithId
    {

        public CFDI_InvoiceTransferInformation_Goods()
        {
            this.CFDI_InvoiceTransferInformation_GoodsPedimentos = new HashSet<CFDI_InvoiceTransferInformation_GoodsPedimentos>();
            this.CFDI_InvoiceTransferInformation_GoodsIdentificationGuides = new HashSet<CFDI_InvoiceTransferInformation_GoodsIdentificationGuides>();
            this.CFDI_InvoiceTransferInformation_GoodsQuantityTransported = new HashSet<CFDI_InvoiceTransferInformation_GoodsQuantityTransported>();
        }


        public int CFDI_InvoiceTransferInformationId_FK { get; set; }

      

        #region DetalleMercancia
        public string BienesTransp { get; set; }//clave producto/servicio (SAT)
        public decimal Cantidad { get; set; }
        public int UnitOfMeasureId_FK { get; set; }
        public decimal? PesoBruto { get; set; }//
        public decimal? PesoNeto { get; set; }//
        public decimal? PesoTara { get; set; }//
        public int? NumPiezas { get; set; }//

        
        public string ClaveSTCC { get; set; }//se ocupara para tarsnporte ferroviario 
        public string Descripcion { get; set; }
        public string Dimensiones { get; set; }//Atributo opcional para expresar las medidas del empaque de los bienes y/o mercancías que se trasladan en los distintos medios de transporte. Se debe registrar la longitud, la altura y la anchura en centímetros o en pulgadas, separados dichos valores con una diagonal, i.e. 30/40/30cm.
        public decimal Peso_Kg { get; set; }

        public bool MaterialPeligroso { get; set; }
        public int? MaterialPeligrosoId_FK { get; set; }
        public int? TipoEmbalajeId_FK { get; set; }
        public string DescripEmbalaje { get; set; }
        public int? Sys_SAT_CPorte_TipoMateriaId_FK { get; set; }
        public decimal? ValorMercancia { get; set; }
        public int? CurrencyId_FK { get; set; }
        public string FraccionArancelaria { get; set; }
        public string UUIDComercioExt { get; set; }
        #endregion






        public virtual UnitOfMeasure UnitOfMeasure { get; set; }  
        public virtual SAT_CPorte_TipoEmbalaje SAT_CPorte_TipoEmbalaje { get; set; }
        public virtual CFDI_InvoiceTransferInformation CFDI_InvoiceTransferInformation { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual SAT_CPorte_MaterialPeligroso SAT_CPorte_MaterialPeligroso { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_GoodsPedimentos> CFDI_InvoiceTransferInformation_GoodsPedimentos { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_GoodsIdentificationGuides> CFDI_InvoiceTransferInformation_GoodsIdentificationGuides { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_GoodsQuantityTransported> CFDI_InvoiceTransferInformation_GoodsQuantityTransported { get; set; }
        public virtual SAT_CPorte_TipoMateria SAT_CPorte_TipoMateria { get; set; }
    }
}
