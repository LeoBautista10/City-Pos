using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.DownloadReports.Catalog
{
    public  static class ItemsReports
    {
        public static byte[]  GetExcelItems(List<Model.Article> Items)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Código", typeof(string));
            DT.Columns.Add("Nombre", typeof(string));
            DT.Columns.Add("Descripción", typeof(string));
            DT.Columns.Add("Descripción US", typeof(string));
            DT.Columns.Add("Marca", typeof(string));
            DT.Columns.Add("Promedio", typeof(decimal));
            DT.Columns.Add("Unidad de medida", typeof(string));
            DT.Columns.Add("Tipo", typeof(string));
            DT.Columns.Add("Clase", typeof(string));
            DT.Columns.Add("Grupo", typeof(string));
            DT.Columns.Add("Subgrupo", typeof(string));
            DT.Columns.Add("Tipo producto", typeof(string));
            DT.Columns.Add("Activo", typeof(string));
            DT.Columns.Add("SAT Código" , typeof(string));
            DT.Columns.Add("SAT Descripción", typeof(string));
            DT.Columns.Add("Fecha de creación", typeof(DateTime));

            Items.ForEach(item =>
            {
                ArticleVM Arti = new ArticleVM(item);
                DT.Rows.Add(
                       Arti.Code,
                       Arti.Name,
                       Arti.Description,
                       Arti.DescriptionUS,
                       Arti.Brand,
                       Arti.AverageCost,
                       Arti.UnitOfMeasure,
                       Arti.Type,
                       Arti.Class,
                       Arti.Group,
                       Arti.Subgroup,
                       Arti.TypeProducts,
                       Arti.Active==true?Resource.Yes: Resource.No,
                       Arti.SAT_ProdServ_Key,
                       Arti.SAT_ProdServ_KeyDescription,
                       Arti.CreateDate
                       );
            });

            string FileName = "Artículo";
            return Utilities.DataTableToExcel(DT, FileName, true);

            
            
        }
        public static byte[] GetExcelItemsServer(List<Model.Article> Items, string c1, string c2, string c3, string c4, string c5,
                                                 string c8, string c9, string c10, string c11, string c12, string c13, string c14)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Id", typeof(int));
            DT.Columns.Add(Resource.Code, typeof(string));
            DT.Columns.Add(Resource.Name, typeof(string));
            DT.Columns.Add(Resource.Description, typeof(string));
            DT.Columns.Add(Resource.DescriptionUS, typeof(string));
            DT.Columns.Add(Resource.Brand, typeof(string));
            DT.Columns.Add(Resource.Average, typeof(decimal));
            DT.Columns.Add(Resource.LastPurchasePrice, typeof(decimal));
            DT.Columns.Add("UOM", typeof(string));
            DT.Columns.Add(Resource.Type, typeof(string));
            DT.Columns.Add(Resource.Class, typeof(string));
            DT.Columns.Add(Resource.Group, typeof(string));
            DT.Columns.Add(Resource.Subgroup, typeof(string));
            DT.Columns.Add(Resource.TypeProduct, typeof(string));
            DT.Columns.Add(Resource.Active, typeof(string));

            bool showCl1 = !string.IsNullOrEmpty(c1) && c1 != Resource.Classification1;
            bool showCl2 = !string.IsNullOrEmpty(c2) && c2 != Resource.Classification2;
            bool showCl3 = !string.IsNullOrEmpty(c3) && c3 != Resource.Classification3;
            bool showCl4 = !string.IsNullOrEmpty(c4) && c4 != Resource.Classification4;
            bool showCl5 = !string.IsNullOrEmpty(c5) && c5 != Resource.Classification5;
            bool showCl6 = !string.IsNullOrEmpty(c8) && c8 != Resource.Classification6;
            bool showCl7 = !string.IsNullOrEmpty(c9) && c9 != Resource.Classification7;
            bool showCl8 = !string.IsNullOrEmpty(c10) && c10 != Resource.Classification8;
            bool showCl9 = !string.IsNullOrEmpty(c11) && c11 != Resource.Classification9;
            bool showCl10 = !string.IsNullOrEmpty(c12) && c12 != Resource.Classification10;
            bool showCl11 = !string.IsNullOrEmpty(c13) && c13 != Resource.Classification11;
            bool showCl12 = !string.IsNullOrEmpty(c14) && c14 != Resource.Classification12;

            if (showCl1) DT.Columns.Add(c1, typeof(string));
            if (showCl2) DT.Columns.Add(c2, typeof(string));
            if (showCl3) DT.Columns.Add(c3, typeof(string));
            if (showCl4) DT.Columns.Add(c4, typeof(string));
            if (showCl5) DT.Columns.Add(c5, typeof(string));
            if (showCl6) DT.Columns.Add(c8, typeof(string));
            if (showCl7) DT.Columns.Add(c9, typeof(string));
            if (showCl8) DT.Columns.Add(c10, typeof(string));
            if (showCl9) DT.Columns.Add(c11, typeof(string));
            if (showCl10) DT.Columns.Add(c12, typeof(string));
            if (showCl11) DT.Columns.Add(c13, typeof(string));
            if (showCl12) DT.Columns.Add(c14, typeof(string));

            DT.Columns.Add("SAT "+Resource.Code, typeof(string));
            DT.Columns.Add("SAT " + Resource.Description, typeof(string));
            DT.Columns.Add("GTIN/UPC", typeof(string));
            DT.Columns.Add("Label", typeof(string));
            DT.Columns.Add(Resource.CreatedDate, typeof(DateTime));

            Items.ForEach(item =>
            {
                ArticleVM Arti = new ArticleVM(item);

                var rowData = new List<object>
                {
                    Arti.Id,
                    Arti.Code,
                    Arti.Name,
                    Arti.Description,
                    Arti.DescriptionUS,
                    Arti.Brand,
                    Arti.AverageCost,
                    Arti.OCCost,
                    Arti.UnitOfMeasure,
                    Arti.Type,
                    Arti.Class,
                    Arti.Group,
                    Arti.Subgroup,
                    Arti.TypeProducts,
                    Arti.Active == true ? Resource.Yes : Resource.No
                };

                if (showCl1) rowData.Add(Arti.Cl1);
                if (showCl2) rowData.Add(Arti.Cl2);
                if (showCl3) rowData.Add(Arti.Cl3);
                if (showCl4) rowData.Add(Arti.Cl4);
                if (showCl5) rowData.Add(Arti.Cl5);
                if (showCl6) rowData.Add(Arti.Cl6);
                if (showCl7) rowData.Add(Arti.Cl7);
                if (showCl8) rowData.Add(Arti.Cl8);
                if (showCl9) rowData.Add(Arti.Cl9);
                if (showCl10) rowData.Add(Arti.Cl10);
                if (showCl11) rowData.Add(Arti.Cl11);
                if (showCl12) rowData.Add(Arti.Cl12);

                rowData.Add(Arti.SAT_ProdServ_Key);
                rowData.Add(Arti.SAT_ProdServ_KeyDescription);
                rowData.Add(Arti.UPC);
                rowData.Add(Arti.StandarLabelsREQ);
                rowData.Add(Arti.CreateDate);

                DT.Rows.Add(rowData.ToArray());
            });

            string FileName = "Artículo";
            return Utilities.DataTableToExcel(DT, FileName, true);



        }
    }
}