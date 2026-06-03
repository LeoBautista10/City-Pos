using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.AddendaSoriana
{
    public class DatosAddendaSoriana
    {
        public int Id { get; set; } = 0;
        public Model.System.enums.CfdiVersion CfdiVersion { get; set; }
        public TipoAddendaSoriana TipoAddenda { get; set; } = TipoAddendaSoriana.ConPedido;
        public string Serie { get; set; }
        public int Folio { get; set; }
        public decimal Total { get; set; }
        public DateTime Fecha { get; set; }
        public string Proveedor { get; set; }
        public string UUID { get; set; } = string.Empty;
        public string Pedido { get; set; } = string.Empty; // Invoice.PurchaseOrder
        public string Tienda { get; set; } = string.Empty; // CustomerShipTo.TAxId
        public string Cita { get; set; } = string.Empty;
        public string FolioNotaEntrada { get; set; } = string.Empty;
        public double CantidadBultos { get; set; } = 1;
        public DateTime FechaEntregaMercancia { get; set; }
        public bool IsCedis { get; set; } = false;
        public List<AddendaSorianaVMItem> Items { get; set; }
        public DatosAddendaSoriana()
        {
            Items = new List<AddendaSorianaVMItem>();
        }
        public DatosAddendaSoriana(Model.CFDI_Invoice _Invoice)
        {
            Items = new List<AddendaSorianaVMItem>();
            if (_Invoice != null)
            {
                CfdiVersion = _Invoice.CurrentCfdiVersion;
                Serie = string.IsNullOrEmpty(_Invoice.Company.CompanyStartFolio.PrefixInvoice) ? "I" : _Invoice.Company.CompanyStartFolio.PrefixInvoice;
                Folio = _Invoice.Folio;
                Total = _Invoice.Total;
                Fecha = _Invoice.Created_Date;
                Proveedor = _Invoice.Customer.ProviderCode;
                FechaEntregaMercancia = _Invoice.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CommitmentDate;

                Id = _Invoice.Id;
                UUID = _Invoice.UUID.ToString();
                Pedido = _Invoice.PurchaseOrder;
                Tienda = _Invoice.CustomerShipTo.TAxId;
                if (_Invoice.CFDI_InvoiceItem.Any())
                {
                    CantidadBultos = (double) _Invoice.CFDI_InvoiceItem.Sum(a => a.Quantity);

                    foreach (var CFDI_InvoiceItem in _Invoice.CFDI_InvoiceItem)
                    {
                        Items.Add(new AddendaSorianaVMItem
                        {
                            Cantidad = CFDI_InvoiceItem.Quantity,
                            Codigo = CFDI_InvoiceItem.Article.Code,
                            Precio = CFDI_InvoiceItem.UnitPrice,
                            Descripcion = CFDI_InvoiceItem.Article.Description,
                            CodigoSoriana = string.IsNullOrEmpty(CFDI_InvoiceItem.Article.UPC) ? string.Empty : CFDI_InvoiceItem.Article.UPC
                        }); ;
                    }
                }

                if (_Invoice.Cat_CustomerShipToId_FK!=null)
                {
                    this.IsCedis = _Invoice.CustomerShipTo.PlaceShipto == Model.System.enums.Catalogs.PlaceShipto.Cedis ? true : false;
                }

            }
        }

    }
    public class AddendaSorianaVMItem
    {
        public decimal Cantidad { get; set; } // CFDI_InvoiceItem.Quantity
        public string Codigo { get; set; } // CFDI_InvoiceItem.Article.Code
        public decimal Precio { get; set; } // CFDI_InvoiceItem.UnitPrice
        public string Descripcion { get; set; } // CFDI_InvoiceItem.Article.Description
        public string CodigoSoriana { get; set; } // CFDI_InvoiceItem.Article.UPC

    }

    public enum TipoAddendaSoriana { 
        ConPedido = 1,
        SinPedido = 2
    }
}
