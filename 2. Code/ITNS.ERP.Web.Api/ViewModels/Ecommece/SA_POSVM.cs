using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Retail;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class SA_POSVM
    {
        public int POSId { get; set; }
        [JsonIgnore]
        public string Id_C { get; set; }
        public string Folio { get; set; }
        [JsonIgnore]
        public POSStatus Status { get; set; }
        public string StatusName { get; set; }
        public int CustomerId { get; set; }
        [JsonIgnore]
        public string Cat_Customer { get; set; }
        [JsonIgnore]
        public string FolioPrefix { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Total { get; set; }
        
        public int? QuantityItems { get; set; }
        public List<POSItemsVM> PosItems { get; set; }

        public SA_POSVM(Model.SA_POS pos)
        {
            this.POSId = pos.Id;
            this.Folio = pos.Folio;
            this.FolioPrefix = pos.Folio; //string.Format("{0}{1}", pos.Company.CompanyStartFolio.PrefixSale, pos.Folio);
            this.Total = pos.Total;
            this.Status = pos.Status;
            this.CustomerId = pos.Cat_CustomerId_FK;
            this.Cat_Customer = pos.Customer.Name;
            this.Subtotal = pos.Subtotal;
            this.PosItems = new List<POSItemsVM>();
            this.PosItems = pos.SA_POSItems.Select(PosItem => new POSItemsVM(PosItem)).ToList();
            this.QuantityItems = ((int)(this.PosItems.Sum(a => a.Quantity) ?? 0) - (int)(this.PosItems.Sum(a => a.QuantityReturn) ?? 0));
            this.StatusName = GetStatusName(pos.Status, pos.SwapOriginPOSId_FK != null);
        }

        public string GetStatusName(POSStatus status, bool AnyOrigin = false)
        {

            switch (status)
            {
                case POSStatus.Ticket:
                    return Resource.Ticket;
                case POSStatus.CapturandoDatosFactura:
                    return Resource.CapturingInvoiceData;
                case POSStatus.CapturandoDatosAuditoria:
                    return Resource.CapturingEvidence;
                case POSStatus.VentaCerrada:
                    return (AnyOrigin ? Resource.Applied : string.Format("{0} {1}", Resource.Sale, Resource.Closed));
                case POSStatus.VentaTerminada:
                    return (AnyOrigin ? Resource.Applied : string.Format("{0} {1}", Resource.Sale, Resource.Finished));

                case POSStatus.Facturado:
                    return Resource.Invoiced;
                case POSStatus.CanceladoParcial:
                    return Resource.PartialCanceled;
                case POSStatus.Cancelado:
                    return Resource.Cancelled;
                case POSStatus.CapturandoProspecto:
                    return Resource.Working;
                case POSStatus.Apartado:
                    return Resource.Layaway;
                case POSStatus.EsperandoPago:
                    return Resource.WaitingForPayment;
                case POSStatus.VentaNoProcesada:
                    return "Venta no procesada";
                case POSStatus.RecoleccionPendiente:
                    return "Recolección pendiente";
                default:
                    return "N/A";
            }

        }

    }
}