using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Finance.QuotesPrices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.DownloadReports.Finance
{
    public static class QuotesPrices
    {
        public static byte[] GetExcelData(List<FreightVM> freight)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Origen (País|Estado|Ciudad)", typeof(string));
            DT.Columns.Add("Destino (País|Estado|Ciudad)", typeof(string));
            DT.Columns.Add("Fecha de creación", typeof(string));
            DT.Columns.Add("Fecha de modificación", typeof(string));
            DT.Columns.Add("Tarifa por carga", typeof(decimal));
            DT.Columns.Add("Out bound", typeof(string));

            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;

            freight.ForEach(item => DT.Rows.Add(
                item.OCity,
                item.DCity,
                item.Created_Date,
                item.Modified_Date,
                item.Payment,
                item.Outbound?"Si":"No"
                ));

            string FileName = "Fletes";
            return Utilities.DataTableToExcel(DT, FileName, true);
        }

    }
}