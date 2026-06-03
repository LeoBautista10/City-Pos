using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Web.ViewModels.Sales.POS.PayJoyBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS.LessPagoBalance
{
    public class LessPagoBalanceVM
    {
        public int? Id { get; set; }
        public HttpPostedFileBase FileUpload { get; set; }
        public string FileUploadName { get; set; }
        public string Action { get; set; }
        public int? Folio { get; set; }
        public DateTime? TrasanccionDate { get; set; }
        public PayJoyBalanceStatus Status { get; set; }
        public string StatusName { get; set; }
        public int? QuantityDevices { get; set; }
        public int? CFDI_InvoiceId { get; set; }
        public string FolioInvoice { get; set; }
        public DateTime? LastSync { get; set; }
        public DateTime CreatedDate { get; set; }

        public decimal ToTalSale { get; set; }
        public decimal ToTalToInvoice { get; set; }
        public int? BranchOfficeId { get; set; }
        public PayJoyBalanceFiltersVM Filters { get; set; }
        public List<LessPagoBalanceItemsVM> Items { get; set; } = new List<LessPagoBalanceItemsVM>();
        public LessPagoMetodoFinanciamiento MetodoFinanciamiento { get; set; }
        public string MetodoDeFinanciamientoTxt { get; set; }
        public LessPagoBalanceVM() { }

    }
    public class LessPagoBalanceItemsVM
    {
        public int Id { get; set; }
        public bool ShowToChecKToProcess { get; set; }
        public bool ToProcess { get; set; }
        public string IdMiembro { get; set; }
        public string NombreDelCliente { get; set; }
        public string NumeroDePedido { get; set; }
        public string NumeroDeTelefonoAntiguo { get; set; }
        public string NumeroDeTelefonoActual { get; set; }
        public string IdDispositivo { get; set; }
        public string ModeloDeCelular { get; set; }
        public decimal PrecioConIva { get; set; }
        public decimal PagoInicial { get; set; }
        public decimal MontoFinanciado { get; set; }
        public int PlazosPagados { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal Remanente { get; set; }
        public decimal MontoTotalDeLaDeuda { get; set; }
        public int PlanDePagos { get; set; }
        public bool EstaVencido { get; set; }
        public string FechaPagoMasReciente { get; set; }

        public string MetodoDeFinanciamiento { get; set; }
        public DateTime FechaDeCompra { get; set; }
        public string Imei { get; set; }
        public string Tienda { get; set; }
        public string Vendedor { get; set; }
        public PayJoyBalanceItemStatus Status { get; set; }
        public string StatusName { get; set; }
        public string Ticket { get; set; }
        public int? TicketId { get; set; }
        public int? BranchOfficeId { get; set; }
        public string BranchOffice { get; set; }
        public decimal? TotalPOs { get; set; }
        public int? DeviceFoundIn_WHS_BranchId { get; set; }
        public int? Cat_ItemId { get; set; }
        public int? SA_POSItemId { get; set; }
        public string BranchOffice_TypeCode { get; set; }
        public LessPagoBalanceItemsVM(Model.SA_POSLessPagoBalanceItems i)
        {
            this.Id = i.Id;
            
            this.Status = i.Status;
            this.StatusName = Helpers.Utilities.GetDisplayName(i.Status);
            this.Ticket = i.SA_POS?.Folio;
            this.TicketId = i.SA_POSId_FK;
            this.BranchOfficeId = i.WHS_BranchOfficeId_FK;
            this.BranchOffice = i.Warehouse?.Name;
            this.TotalPOs = i.SA_POS?.Total;

            this.IdMiembro = i.IdMiembro;
            this.NombreDelCliente = i.NombreDelCliente;
            this.NumeroDePedido = i.NumeroDePedido;
            this.NumeroDeTelefonoAntiguo = i.NumeroDeTelefonoAntiguo;
            this.NumeroDeTelefonoActual = i.NumeroDeTelefonoActual;
            this.IdDispositivo = i.IdDispositivo;
            this.ModeloDeCelular = i.ModeloDeCelular;
            this.PrecioConIva = i.PrecioConIva;
            this.PagoInicial = i.PagoInicial;
            this.MontoFinanciado = i.MontoFinanciado;
            this.PlazosPagados = i.PlazosPagados;
            this.MontoPagado = i.MontoPagado;
            this.Remanente = i.Remanente;
            this.MontoTotalDeLaDeuda = i.MontoTotalDeLaDeuda;
            this.PlanDePagos = i.PlazosPagados;
            this.EstaVencido = i.EstaVencido;
            this.MetodoDeFinanciamiento = i.MetodoDeFinanciamiento;
            this.FechaDeCompra = i.FechaDeCompra;
            this.Imei = i.Imei;
            this.Tienda = i.Tienda;
            this.Vendedor = i.Vendedor;

            this.BranchOfficeId = i.WHS_BranchOfficeId_FK;
            this.BranchOffice = string.Format("{0} | {1}", i.Warehouse?.Code, i.Warehouse?.Name);
            this.DeviceFoundIn_WHS_BranchId = i.DeviceFoundIn_WHS_BranchId_FK;
            BranchOffice_TypeCode = i.Warehouse?.BranchType?.Code;

            if (this.Status == PayJoyBalanceItemStatus.WithoutTicket ||
                this.Status == PayJoyBalanceItemStatus.NoFound ||
                this.Status == PayJoyBalanceItemStatus.ToAdjust ||
                this.Status == PayJoyBalanceItemStatus.InTransit
                )
            {
                this.ShowToChecKToProcess = (this.BranchOffice_TypeCode == "5" || this.BranchOffice_TypeCode == "6");
            }


        }
        public LessPagoBalanceItemsVM() { }
    }
    public class LessPagoBalanceBuilder
    {
        private readonly LessPagoBalanceVM _lessPago = new LessPagoBalanceVM();
        public LessPagoBalanceBuilder(Model.SA_POSLessPagoBalance l)
        {
            _lessPago.Id = l.Id;
            _lessPago.Folio = l.Folio;
            _lessPago.TrasanccionDate = l.TrasanccionDate;
            _lessPago.Status = l.Status;
            _lessPago.QuantityDevices = l.QuantityDevices;
            _lessPago.CFDI_InvoiceId = l.CFDI_InvoiceId_FK;
            _lessPago.FolioInvoice = string.Format("{0}{1}", "FAC", l.CFDI_Invoice?.Folio);
            _lessPago.LastSync = l.LastSync;
            _lessPago.CreatedDate = l.Created_Date;
            _lessPago.ToTalSale = l.TotalTickets;
            _lessPago.ToTalToInvoice = l.TotalFactura;
            _lessPago.StatusName = Helpers.Utilities.GetDisplayName(l.Status);
            _lessPago.MetodoFinanciamiento = l.MetodoFinanciamiento;
            _lessPago.MetodoDeFinanciamientoTxt= Helpers.Utilities.GetDisplayName(l.MetodoFinanciamiento);
            _lessPago.Items = new List<LessPagoBalanceItemsVM>();

        }
        public LessPagoBalanceBuilder()
        {
            _lessPago.Items = new List<LessPagoBalanceItemsVM>();
        }
        public LessPagoBalanceBuilder AddItem(LessPagoBalanceItemsVM item)
        {
            _lessPago.Items.Add(item);
            return this;
        }
        public LessPagoBalanceBuilder AddItems(List<LessPagoBalanceItemsVM> items)
        {
            _lessPago.Items.AddRange(items);
            return this;
        }
        public LessPagoBalanceBuilder AddItems(List<Model.SA_POSLessPagoBalanceItems> items)
        {
            _lessPago.Items.AddRange(items.Select(a => new LessPagoBalanceItemsVM(a)));
            return this;
        }
        public LessPagoBalanceVM Build()
        {
            return _lessPago;
        }
    }



}