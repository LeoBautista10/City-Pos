using ITNS.ERP.Web.ViewModels.ProviderP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.DownloadReports.ProviderP
{
    public  static class InvoicesProvider
    {
        public static byte[] GetExcelData(List<PPInvoiceVM> invoices)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Estatus", typeof(string));
            DT.Columns.Add("Origen", typeof(string));
            DT.Columns.Add("Tipo Factura", typeof(string));
            DT.Columns.Add("Folio", typeof(string));
            DT.Columns.Add("Factura", typeof(string));
            DT.Columns.Add("Emisor", typeof(string));
            DT.Columns.Add("RFC(TaxId) Emisor", typeof(string));
            DT.Columns.Add("RFC(TaxId) Receptor", typeof(string));
            DT.Columns.Add("Comentarios", typeof(string));
            DT.Columns.Add("Unidad de medida", typeof(string));
            DT.Columns.Add("Total solicitado", typeof(decimal));
            DT.Columns.Add("Proveedor OC", typeof(string));
            DT.Columns.Add("OC", typeof(string));
            DT.Columns.Add("UUID", typeof(string));
            DT.Columns.Add("Otros gastos", typeof(decimal));
            DT.Columns.Add("Otros gastos(KG)", typeof(decimal));
            DT.Columns.Add("Total OC", typeof(string));
            DT.Columns.Add("Total", typeof(string));
            DT.Columns.Add("Por Pagar", typeof(string));
            DT.Columns.Add("Moneda", typeof(string));
            DT.Columns.Add("Tipo de cambio", typeof(string));
            DT.Columns.Add("Fecha factura", typeof(DateTime));
            DT.Columns.Add("Fecha subir factura", typeof(DateTime));
            DT.Columns.Add("Usuario subio", typeof(string));
            DT.Columns.Add("Fecha programación", typeof(DateTime));
            DT.Columns.Add("Nota de crédito", typeof(string));
            DT.Columns.Add("Usuario autorizo", typeof(string));
            DT.Columns.Add("Comentarios rechazado", typeof(string));
            DT.Columns.Add("Folio recepción", typeof(string));
            DT.Columns.Add("Folio conciliación", typeof(string));
            DT.Columns.Add("Forma de pago", typeof(string));
            DT.Columns.Add("Método de pago", typeof(string));
            DT.Columns.Add("Sucursal", typeof(string));

            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;


            invoices.ForEach(item =>
            {
                string TipoDeComprobante = "";

                if (item.TipoDeComprobante != "P")
                {
                    if (item.TypeInvoice != "")
                        TipoDeComprobante = item.TypeInvoice;

                    if (item.Complement && !item.CreditNote)
                        TipoDeComprobante = "Complementaria";
                    else if (!item.Complement && item.CreditNote)
                        TipoDeComprobante = "Nota de credito";
                    else if (!item.Complement && item.InvoiceCP)
                        TipoDeComprobante = "Complemento de pago";

                    if (item.Tax)
                        TipoDeComprobante = "Impuesto";

                    if (item.Advance)
                        TipoDeComprobante = "Anticipo";


                    if (item.Third_Parties)
                        TipoDeComprobante = "Terceros";

                }
                else
                {
                    TipoDeComprobante = "Complemento de pago";
                }
                string OC = "";
                if (item.TipoDeComprobante == null || item.TipoDeComprobante == "I" || item.TipoDeComprobante == "E")
                {
                    List<string> ocs = new List<string>();
                    if (item.POId != null)
                        ocs = item.POId.Select(a => a.Text).ToList();

                    if (item.PickId != null && item.PickId.Count > 0)
                        ocs.AddRange(item.PickId.Select(a => a.Text).ToList());

                    OC = string.Join(",", ocs);
                }

                DT.Rows.Add(
                            item.Status,
                            (item.FromPortalP ? "Portal Proveedor" : "Azul"),
                            TipoDeComprobante,
                            item.Invoice,
                            "",
                            item.ProviderName,
                            item.ProviderRFC,
                            item.ClientRFC,
                            item.Comment,
                            item.UnitOfMeasureCode,
                            item.TotalProduct.ToString("0.0000"),
                            item.PP_POSelect,
                            OC,
                            item.UUID,
                            item.PO_Relation,
                            item.PO_Expense,
                            item.AmountOC,
                            item.Amount,
                            item.ToPay,
                            item.TypeCoin,
                            item.Rate,
                            item.InvoiceDate,
                            item.CreateDate,
                            item.UserUpload,
                            item.PrograminDate,
                            string.Join(",", item.NCFolio),
                            item.User_Aut,
                            item.Comment_Reject,
                            string.Join(",", item.ReceptionDate?.Select(a => a.Text).ToList()),
                            (item.ToPay == null ? "" : string.Join(",", item.PayDate?.Select(a => a.Text).ToList())),
                            item.WayToPay,
                            item.PaymentMethod,
                            string.Join(",", item.BranchList?.Select(a => a.Text).ToList())
                            );

            });

            string FileName = "Facturas";
            return Utilities.DataTableToExcel(DT, FileName, true);
        }
    }
}