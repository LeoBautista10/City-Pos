using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.Complementos
{
    public class InvoiceTransferInformation_GoodsQuantityTransportedVM
    {
        public int? Id { get; set; }
        public int? CFDI_InvoiceTransferInformation_GoodsId { get; set; }
        public decimal? Quantity { get; set; }
        public string IDOrigen { get; set; }
        public string IDDestino { get; set; }
        public int? CvesTransporteId { get; set; }

        public InvoiceTransferInformation_GoodsQuantityTransportedVM(Model.CFDI_InvoiceTransferInformation_GoodsQuantityTransported QT)
        {
            this.Id = QT.Id;
            this.CFDI_InvoiceTransferInformation_GoodsId = QT.CFDI_InvoiceTransferInformation_GoodsId_FK;
            this.Quantity = QT.Quantity;
            this.IDOrigen = QT.IDOrigen;
            this.IDDestino = QT.IDDestino;
            this.CvesTransporteId = QT.CvesTransporteId_FK;
        }

        public InvoiceTransferInformation_GoodsQuantityTransportedVM() { }
    }
}