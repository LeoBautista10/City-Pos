using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance.QuotesPrices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.DownloadReports.Finance
{
    public static class ReportPurchaeOrderArticles
    {
        public static byte[] GetExcelData(List<ReportQPPOVM> reports)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Folio", typeof(string));
            DT.Columns.Add("Referencia OV", typeof(string));

            DT.Columns.Add("Fecha", typeof(string));
            DT.Columns.Add("Fecha requerido", typeof(string));
            DT.Columns.Add("Proveedor", typeof(string));
            DT.Columns.Add("Codigo", typeof(string));
            DT.Columns.Add("Nombre", typeof(string));
            DT.Columns.Add("Grupo", typeof(string));
            DT.Columns.Add("SubGrupo", typeof(string));
            DT.Columns.Add("Clase", typeof(string));
            DT.Columns.Add("Marca", typeof(string));
            DT.Columns.Add("Comprador", typeof(string));
            DT.Columns.Add("KG", typeof(string));
            DT.Columns.Add("Origen", typeof(string));
            DT.Columns.Add("Destino", typeof(string));
            DT.Columns.Add("Almacén", typeof(string));
            DT.Columns.Add("Fecha recepción", typeof(string));
            DT.Columns.Add("Día inventario", typeof(double));
            DT.Columns.Add("Costo unitario", typeof(decimal));
            DT.Columns.Add("Importacion", typeof(decimal));
            DT.Columns.Add("Arancel", typeof(decimal));
            DT.Columns.Add("Flete", typeof(decimal));
            DT.Columns.Add("Almacenaje", typeof(decimal));
            DT.Columns.Add("Financiamiento", typeof(decimal));
            DT.Columns.Add("Custodia", typeof(decimal));
            DT.Columns.Add("Gasto total proyectado", typeof(decimal));
            DT.Columns.Add("Gasto real Ledger", typeof(decimal));
            DT.Columns.Add("Costo integrado", typeof(decimal));
            DT.Columns.Add("Zona Mty", typeof(decimal));
            DT.Columns.Add("Costo integrado MTY", typeof(decimal));
            DT.Columns.Add("Zona MEX", typeof(decimal));
            DT.Columns.Add("Costo integrado MEX", typeof(decimal));
            DT.Columns.Add("Zona GDL", typeof(decimal));
            DT.Columns.Add("Costo Integrado GDL", typeof(decimal));
            DT.Columns.Add("Markup", typeof(decimal));
            DT.Columns.Add("Region Destino", typeof(string));

            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;


            reports.ToList().ForEach(item =>
            DT.Rows.Add(
                item.Folio,
                item.OV,
                item.DateOC,
                item.DateRec,
                item.ProviderName,
                item.ArticleCode,
                item.ArticleName,
                item.Group,
                item.SubGroup,
                item.Class,
                item.Brand,
                item.Buyer,
                string.Format("{0:n4}", item.Kg),
                item.Origen,
                item.Destiny,
                item.Wharehouse,
                item.ReceptionDate,
                item.DayInventory,
                decimal.Round(item.UnitCost, 4),
                decimal.Round(item.Import, 4),
                decimal.Round(item.Tariff, 4),
                decimal.Round(item.Freight, 4),
                decimal.Round(item.Warehouse, 4),
                decimal.Round(item.Financia, 4),
                decimal.Round(item.Custody, 4),
                decimal.Round(item.TotalGP, 4),
                decimal.Round(item.TotalGRL, 4),
                decimal.Round(item.IntegralCost, 4),
                decimal.Round(item.ZMTY, 4),
                decimal.Round(item.IntegralCost_ZMTY, 4),
                decimal.Round(item.ZMEX, 4),
                decimal.Round(item.IntegralCost_ZMEX, 4),
                decimal.Round(item.ZGDL, 4),
                decimal.Round(item.IntegralCost_ZGDL, 4),
                decimal.Round(item.Markup, 4),
                item.RegionDestination
                ));
            string FileName = "Orden de compra Artículos";
            return Utilities.DataTableToExcel(DT, FileName, true);
        }
    }
}