using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NetSuite
{
    public class NSSaleVM
    {
        public NSSaleVM() { rows = new List<SaleOrderVM>(); }
        public List<SaleOrderVM> rows { get; set; }

        public string next_page { get; set; }
        public bool last_page { get; set; }
        public int  rows_retrieved { get; set; }

    }

    public class SaleOrderVM
    {
        public SaleOrderVM() { }
        public string custbodyrfc { get; set; }
        public string custbody_uso_cfdi_name { get; set; }
        public string custbody_cfdi_carta_porte { get; set; }
        public string custbody_print_total { get; set; } 
        public string custbody_esc_created_date { get; set; }
        public string internalid { get; set; }
        public string custbody_esc_last_modified_date { get; set; }
        public string actualshipdate { get; set; }
        public string custbody_print_subtotal { get; set; } 
        public string custbody_cfdi_metpago_sat_name { get; set; }
        public string custbody_cfdi_formadepago_typeid { get; set; }
        public string custbody_taxtotal { get; set; }
        public string custbody_phone_invoice { get; set; }

        //Dias de credito
        public string terms_name { get; set; }
        public string custbody_cfdi_formadepago_name { get; set; }
        public string currencyname { get; set; }
        public string email { get; set; }

        public string custbody_memo_journalentry { get; set; } 
        public string custbody9 { get; set; } 
        public string custbody8 { get; set; }

        //Folio
        public int tranid { get; set; }
        //Orden de compra cliente
        public string otherrefnum { get; set; }
        //Fecha requerida
        public DateTime trandate { get; set; }

        public string shippingaddress_country { get; set; }
        public string shippingaddress_state { get; set; }
        public string shippingaddress_city { get; set; }
        public string shippingaddress_addrphone { get; set; }
        public string shippingaddress_attention { get; set; }
        public string shippingaddress_zip { get; set; }

        //Direccion completa
        public string shippingaddress_addrtext { get; set; }
        //Nombre
        public string shippingaddress_addressee { get; set; } 
        //Colonia
        public string shippingaddress_addr2 { get; set; }
        //Calle y numero
        public string shippingaddress_addr1 { get; set; }
        //Estatus
        public string custbody151_name { get; set; }
    }

    public class NSSaleItemVM
    {
        public NSSaleItemVM() { rows = new List<SaleOrderItemVM>(); }
        public List<SaleOrderItemVM> rows { get; set; }

        public string next_page { get; set; }
        public bool last_page { get; set; }
        public int rows_retrieved { get; set; }
    }

    public class SaleOrderItemVM
    {
        public SaleOrderItemVM() { }
        /// <summary>
        /// Relacion OV
        /// </summary>
        public string fk_internalid { get; set; }
        /// <summary>
        /// Codigo del proveedor
        /// </summary>
        public string custcol_itemcolcodprove { get; set; }
        /// <summary>
        /// Linea en OV
        /// </summary>
        public string line { get; set; }
        /// <summary>
        /// Total
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        ///  IdArticulo Netsuite
        /// </summary>
        public string item_id { get; set; }
        /// <summary>
        ///  Impuesto Aplicado
        /// </summary>
        public string taxrate1 { get; set; }
        /// <summary>
        ///  Observaciones
        /// </summary>
        public string custcol3 { get; set; } 
        /// <summary>
        /// Cantidad
        /// </summary>
        public string quantity { get; set; }
        /// <summary>
        /// Nombre del articulo
        /// </summary>
        public string item_name { get; set; }
        /// <summary>
        /// Unidad de medida
        /// </summary>
        public string units { get; set; }
        /// <summary>
        /// Warehouse
        /// </summary>
        public string location { get; set; }
        /// <summary>
        /// Costo unitario
        /// </summary>
        public decimal rate { get; set; }

        public string custcol_oz_itemtype { get; set; }
    }
}