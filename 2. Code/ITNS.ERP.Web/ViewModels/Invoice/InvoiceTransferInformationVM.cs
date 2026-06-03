using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using ITNS.ERP.Web.ViewModels.Invoice.Traslate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class InvoiceTransferInformationVM
    {
        public int? InvoiceId { get; set; }
        public int? AutoTransporteId { get; set; }
        public AutoTransporteVM AutoTransporteVM { get; set; }
        public int? IdentificacionVehicularId { get; set; }
        public IdentificacionVehicularVM IdentificacionVehicularVM { get; set; }
        public RemolquesVM RemolquesVM { get; set; }
        public int? SeguroId { get; set; }
        public InsuranceVM Seguros { get; set; }
        public int? RemolqueId { get; set; }

        public int? TiposFiguraTransporteId { get; set; }
        public decimal? DistanciaRecorrida { get; set; }
        public TiposFiguraVM OperadoresVM { get; set; }
        public List<SendersRecipients> Lst_SendersRecipients { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public string UnitOfMeasurement { get; set; }
        public decimal? PesoBrutoTotal { get; set; }
        public bool? TranspInternac { get; set; } = false;
        public bool? EntradaSalidaMerc { get; set; } = false;//entrada=true
        public int? PaisOrigenDestinoId { get; set; }
        public string PaisOrigenDestino { get; set; }
        public int? ViaEntradaSalidaId { get; set; }
        public string ViaEntradaSalida { get; set; }
        public decimal? TotalDistanciaRec { get; set; }

        public DateTime? DepartureDate { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public string OriginFullAddress { get; set; }
        public string DestinationFullAddress { get; set; }

        public int? RegimenAduaneroId { get; set; }
        public string RegimenAduanero { get; set; }
        public string IdCCp { get; set; }
        public List<InvoiceTransferInformation_LocationsVM> Lst_LocationsVM { get; set; }
        public List<InvoiceTransferInformation_GoodsVM> Lst_GoodsVM { get; set; }

        public InvoiceTransferInformationVM(Model.CFDI_InvoiceTransferInformation it)
        {
            this.InvoiceId = it.CFDI_InvoiceId_FK;
            this.AutoTransporteId = it.AutoTransporteId_FK;
            this.TranspInternac = it.InternationalTransport;
            this.ViaEntradaSalida = string.Format("{0} | {1}", it.SAT_CPorte_CveTransporte?.Code, it.SAT_CPorte_CveTransporte?.Description);
            this.PaisOrigenDestino = string.Format("{0} | {1}", it.Country?.Code, it.Country?.Name);
            this.PaisOrigenDestinoId= it.CountryOriginOrDestinationId_FK;
            this.AutoTransporteVM = new AutoTransporteVM(it.AutoTransporte);
            
            this.IdentificacionVehicularId = it.IdentificacionVehicularId_FK;
            this.IdentificacionVehicularVM = new IdentificacionVehicularVM(it.IdentificacionVehicular);
            if(it.Remolques!=null)
                this.RemolquesVM = new RemolquesVM(it.Remolques);
            this.SeguroId = it.SeguroId_FK;
            this.Seguros = new InsuranceVM(it.Seguros);
            this.RemolqueId = it.RemolqueId_FK;
            this.TiposFiguraTransporteId = it.TiposFiguraTransporteId_FK;
            this.OperadoresVM = new TiposFiguraVM(it.TiposFigura);
            this.DistanciaRecorrida = it.DistanciaRecorrida;
            this.TotalDistanciaRec = it.DistanciaRecorrida;
            this.UnitOfMeasureId = it.UnitOfMeasureId_FK;
            this.UnitOfMeasurement = it.UnitOfMeasure?.CodeSat;
            //this.Lst_SendersRecipients = new SendersRecipients
            this.PesoBrutoTotal = it.PesoBrutoTotal;
            this.EntradaSalidaMerc = it.EntradaSalidaMerc;
            this.RegimenAduaneroId = it.Sys_SAT_CPorteReginemAduaneroId_FK;
            this.RegimenAduanero = string.Format("{0}||{1}", it.SAT_CPorte_RegimenAduanero?.Code, it.SAT_CPorte_RegimenAduanero?.Description);
            this.IdCCp = it.IdCCP;

            List<SendersRecipients> lst_sender = new List<SendersRecipients>
            {
                ///Remitente
                new SendersRecipients()
                {
                    IsItSender = true,
                    Name = it.CFDI_Invoice.Company.Name,
                    RFC = it.CFDI_Invoice.Company.RFC,
                    Address = it.CFDI_Invoice.Company.FullAddres,
                    DateEntryExit=it.CFDI_Invoice.Created_Date
                },


            };
            //destinatrios
            if (it.CFDI_Invoice.ParentCFDI_Invoice != null)
            {

                lst_sender.Add(new SendersRecipients()
                {
                    IsItSender = false,
                    Name = it.CFDI_Invoice.ParentCFDI_Invoice.CustomerShipTo.Customer.Name,
                    RFC = it.CFDI_Invoice.ParentCFDI_Invoice.CustomerShipTo.Customer.Foreign ? "XEXX010101000" : it.CFDI_Invoice.ParentCFDI_Invoice.CustomerShipTo.Customer.RFC,
                    Address = it.CFDI_Invoice.ParentCFDI_Invoice.CustomerShipTo.FullAddres,
                    DateEntryExit = it.CFDI_Invoice.ParentCFDI_Invoice.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.DateOfDelivery

                }); ;
            }

            this.Lst_SendersRecipients = lst_sender;

            List<InvoiceTransferInformation_GoodsVM> goods = new List<InvoiceTransferInformation_GoodsVM>();
            if (it.CFDI_InvoiceTransferInformation_Goods.Any())
                it.CFDI_InvoiceTransferInformation_Goods.ToList().ForEach(good => goods.Add(new InvoiceTransferInformation_GoodsVM(good)));
            this.Lst_GoodsVM = goods;

            List<InvoiceTransferInformation_LocationsVM> locations = new List<InvoiceTransferInformation_LocationsVM>();
            if (it.CFDI_InvoiceTransferInformation_Locations.Any())
                it.CFDI_InvoiceTransferInformation_Locations.ToList().ForEach(location => locations.Add(new InvoiceTransferInformation_LocationsVM(location)));
            this.Lst_LocationsVM = locations;
        }

      
        public InvoiceTransferInformationVM() {
            this.TranspInternac = false;
            this.EntradaSalidaMerc = false;
        }
    }
}