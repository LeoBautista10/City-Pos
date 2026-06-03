using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using ITNS.ERP.Web.ViewModels.Warehouses.Report;

namespace ITNS.ERP.Web.Helpers.DownloadReports.Warehouse
{
    public static class HistoricWarehouseReports
    {
        public static byte[] GetExcelHistoricWarehouse(List<Model.WarehouseItem_Historical> HistoricWarehouse)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Fecha", typeof(DateTime));
            DT.Columns.Add("Almacén", typeof(string));
            DT.Columns.Add("Código", typeof(string));
            DT.Columns.Add("Nombre", typeof(string));
            DT.Columns.Add("Marca", typeof(string));
            DT.Columns.Add("Grupo", typeof(string));
            DT.Columns.Add("Subgrupo", typeof(string));
            DT.Columns.Add("Unidad de medida", typeof(string));

            DT.Columns.Add("Cantidad", typeof(decimal));
            DT.Columns.Add("Reservado", typeof(decimal));
            DT.Columns.Add("Total Cantidad", typeof(decimal));
            DT.Columns.Add("Costo promedio", typeof(decimal));
            DT.Columns.Add("Costo total Costo promedio", typeof(decimal));

            DT.Columns.Add("Lot Id", typeof(int));
            DT.Columns.Add("Lote", typeof(int));
            DT.Columns.Add("Costo específico", typeof(decimal));
            DT.Columns.Add("Subtotal", typeof(decimal));
            DT.Columns.Add("Orden de compra", typeof(string));
            DT.Columns.Add("Fecha Recepción", typeof(DateTime));
            DT.Columns.Add("Día", typeof(int));
            DT.Columns.Add("Proveedor", typeof(string));
            DT.Columns.Add("Tipo producto", typeof(string));
            DT.Columns.Add("País", typeof(string));
            DT.Columns.Add("Gastos X KG", typeof(decimal));

            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;

            List<HistoricWarehouseVM> Lst_HistoricWarehouseVM = new List<HistoricWarehouseVM>();

            
            try
            {

                HistoricWarehouse.ForEach(item => {
                    Lst_HistoricWarehouseVM.Add(new HistoricWarehouseVM(item));
                    //HistoricWarehouseVM _Item = new HistoricWarehouseVM(item);

                    //if (Lst_HistoricWarehouseVM.Count > 0)
                    //{
                    //    if (Lst_HistoricWarehouseVM.Any(a => a.ID_Lot == _Item.ID_Lot && a.WarehouseId == _Item.WarehouseId))
                    //    {
                    //        var ItemLot = Lst_HistoricWarehouseVM.Where(a => a.ID_Lot == _Item.ID_Lot && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();

                    //        ItemLot.Quantity += _Item.Quantity;
                    //        ItemLot.Total += _Item.Total;
                    //        ItemLot.Reserved += _Item.Reserved;
                    //        ItemLot.Subtotal += _Item.Subtotal;
                    //    }
                    //    else//
                    //        Lst_HistoricWarehouseVM.Add(_Item);
                    //}
                    //else
                    //    Lst_HistoricWarehouseVM.Add(_Item);


                });


                Lst_HistoricWarehouseVM.ForEach(Datavm =>
                {

                    DT.Rows.Add(
                        Datavm.Date,//string.Format("{0: yyyy-MM-dd}", Datavm.Date),
                        Datavm.Warehouse,
                        Datavm.ArticleCode,
                        Datavm.ArticleName,
                        Datavm.Brand,
                        Datavm.Group,
                        Datavm.SubGroup,
                        Datavm.UM,
                        Datavm.Quantity,
                        Datavm.Reserved,
                        Datavm.Total,
                        Datavm.AverageCost,
                        Datavm.Amount,
                        Datavm.ID_Lot,
                        Datavm.Lot,
                        Datavm.SpecificCost,
                        Datavm.Total * Datavm.SpecificCost,
                        Datavm.PO_Folio,
                        Datavm.ReceptionDate,//Datavm.ReceptionDate==null?null:string.Format("{0: yyyy-MM-dd}", Datavm.ReceptionDate),
                        Datavm.DaysPassed,
                        Datavm.Provider,
                        Datavm.TypeProduct,
                        Datavm.Country,
                        Datavm.Cost
                        );
                });

            }
            catch(Exception e)
            {

                
            }

            string FileName = "Histórico Almacén";
            return Utilities.DataTableToExcel(DT, FileName, true);
        }
    }
}