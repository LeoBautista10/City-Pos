using ITNS.ERP.Localization;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreConvenioComisionTransaccionesVM
    {
        public string Covenio { get; set; }
        public string Socio { get; set; }
        public string Sucursal { get; set; }
        public string CreditoId { get; set; }
        public string TipoOperacion { get; set; }
        public string EntidadDestino { get; set; }
        public string TipoEvento { get; set; }
        public string Descripcion { get; set; }
        public string TipoMonto { get; set; }
        public string Monto { get; set; }
        public string MontoOperado { get; set; }
        public bool Conciliado { get; set; }
        public string CreateDate { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string IMEI { get; set; }
        public string VendedorId { get; set; }
        public string Vendedor { get; set; }
        public string PlazoSemanas { get; set; }
        public string Prodcuto { get; set; }
        public string FechaConciliacion { get; set; }
        public string UserAutorizaConciliacion { get; set; }
        public bool Facturado { get; set; }

        public CreConvenioComisionTransaccionesVM(CreConvenioComisionTransacciones ComisionTransacciones)
        {
            this.Covenio = ComisionTransacciones.Cre_Convenio.Name;
            this.Socio = ComisionTransacciones.Cre_Socio.Name;
            this.Sucursal = ComisionTransacciones.Warehouse.Name;
            this.CreditoId = ComisionTransacciones.Cre_CreditoId_FK!=null? 
                ComisionTransacciones.Cre_CreditoId_FK.ToString():Resource.NA;

            this.TipoOperacion = Utilities.GetDisplayName(ComisionTransacciones.TipoOperacion);
            this.EntidadDestino = Utilities.GetDisplayName(ComisionTransacciones.EntidadDestino);
            this.TipoEvento = Utilities.GetDisplayName(ComisionTransacciones.TipoEvento);
            this.Descripcion = ComisionTransacciones.Descripcion;
            this.TipoMonto = Utilities.GetDisplayName(ComisionTransacciones.TipoMonto);

            this.Monto = ComisionTransacciones.Monto.ToString("C");
            this.MontoOperado = ComisionTransacciones.MontoOperado.ToString("C");
            this.Conciliado = ComisionTransacciones.Conciliado;
            this.CreateDate = Utilities.DateFormatViews(ComisionTransacciones.Created_Date);

            this.Marca = ComisionTransacciones.Marca ?? Resource.NA;
            this.Modelo = ComisionTransacciones.Modelo ?? Resource.NA;
            this.IMEI = ComisionTransacciones.IMEI ?? Resource.NA;
            this.VendedorId = ComisionTransacciones.VendedorId_FK != null? ComisionTransacciones.VendedorId_FK.ToString(): Resource.NA;
            this.Vendedor = ComisionTransacciones.NombreVendedor ?? Resource.NA;
            this.PlazoSemanas = ComisionTransacciones.Semanalidades !=null? ComisionTransacciones.Semanalidades.ToString():Resource.NA;
            this.Prodcuto = ComisionTransacciones.ProductoCredito ?? Resource.NA;
            this.FechaConciliacion = ComisionTransacciones.FechaConciliacion.HasValue ? Utilities.DateFormatViews(ComisionTransacciones.FechaConciliacion.Value) : Resource.NA;
            this.UserAutorizaConciliacion = ComisionTransacciones.UserAutorizaConciliacion?.FullName ?? Resource.NA;


        }
        public CreConvenioComisionTransaccionesVM(){ }
    }
}