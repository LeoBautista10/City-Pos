using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Logistic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.DownloadReports.Logistic
{
    public static class LogisticReport
    {
        public static byte[] GetExcelData(List<LogisticVM> Lts_DataLogistic)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Status", typeof(string));
            DT.Columns.Add("A tiempo", typeof(string));
            DT.Columns.Add("Orden de compra ", typeof(string));
            DT.Columns.Add("Artículo", typeof(string));
            DT.Columns.Add("INC PO", typeof(string));
            DT.Columns.Add("Orden de Venta", typeof(string));
            DT.Columns.Add("Fecha Compromiso cliente", typeof(DateTime));
            DT.Columns.Add("Agente Aduanal", typeof(string));
            DT.Columns.Add("Fecha requerido", typeof(DateTime));
            DT.Columns.Add("Proveedor", typeof(string));

            DT.Columns.Add("Logistica", typeof(string));
            DT.Columns.Add("Puerto de carga", typeof(string));
            DT.Columns.Add("Semana ETD", typeof(string));
            DT.Columns.Add("ETD Inicio", typeof(DateTime));
            DT.Columns.Add("ETD Fin", typeof(DateTime));
            DT.Columns.Add("ATD", typeof(DateTime));
            DT.Columns.Add("Naviera", typeof(string));
            DT.Columns.Add("Puerto destino", typeof(string));
            DT.Columns.Add("Semana ETA", typeof(string));
            DT.Columns.Add("ETA Inicio", typeof(DateTime));
            DT.Columns.Add("ETA Fin", typeof(DateTime));
            DT.Columns.Add("ATA", typeof(DateTime));
            DT.Columns.Add("Container", typeof(string));
            DT.Columns.Add("BL", typeof(string));
            DT.Columns.Add("Booking", typeof(string));
            DT.Columns.Add("Seal_numbers", typeof(string));
            DT.Columns.Add("Destino", typeof(string));
            DT.Columns.Add("Responsable", typeof(string));
            DT.Columns.Add("LC-INC", typeof(string));
            DT.Columns.Add("Comentarios", typeof(string)); 
            DT.Columns.Add("Fecha entrega real cliente", typeof(DateTime));
            DT.Columns.Add("¿Problemas de importación?", typeof(string));
            DT.Columns.Add("Almacen", typeof(string));

            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;

            Lts_DataLogistic.ForEach(item =>
            {
                string Status = "";
                if (!item.POCacel)
                {
                    switch (item.StatusId)
                    {
                        case 1:
                            Status = "Completa";
                            break;
                        case 2:
                            Status = "Operación";
                            break;
                        case 3:
                            Status = "Cancelado";
                            break;
                        case 4:
                            Status = "Distribución directa";
                            break;
                        case 5:
                            Status = "Pendientes";
                            break;
                        default:
                            Status = "Pendientes";
                            break;

                    }
                }
                else
                {
                    Status = "Orden de compra cancelado";
                }

                DT.Rows.Add(
                    Status,
                   item.Demora ? "SI" : "NO",
                   item.POFolio,
                   item.ArticleName,
                   item.INCPOFolio,
                   item.OVFolio,
                    item.Date_OVCommimet,
                    item.AProvider,
                    item.ReqDate,
                    item.Provider,
                    item.TypeLogistic,
                    item.CargoShipOri,
                    item.Week ? "SI" : "NO",
                     item.ETD_WS,
                     item.ETDDate,
                     item.ATDDate,
                     item.Naviera,
                     item.CargoShipDes,
                     item.ETAWeek ? "SI" : "NO",
                     item.ETA_WS,
                     item.ETADate,
                     item.ATADate,
                     item.Container,
                     item.BL,
                     item.Booking,
                     item.Seal_numbers,
                     item.Destiny,
                     item.usermanager,
                     item.buyerName,
                     item.Comment,
                     item.Date_Delivery,
                     item.CommentProblemIMP,
                     item.WarehouseName
                    );
            }
            );


            string FileName = "Logistica";
            return Utilities.DataTableToExcel(DT, FileName, true);

        }


        public static DataTable GetExcelDataDT(List<LogisticVM> Lts_DataLogistic)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Status", typeof(string));
            DT.Columns.Add("A tiempo", typeof(bool));
            DT.Columns.Add("Orden de compra ", typeof(string));
            DT.Columns.Add("Artículo", typeof(string));
            DT.Columns.Add("ArtículoCode", typeof(string));
            DT.Columns.Add("INC PO", typeof(string));
            DT.Columns.Add("Orden de Venta", typeof(string));
            DT.Columns.Add("Fecha Compromiso cliente", typeof(DateTime));
            DT.Columns.Add("Agente Aduanal", typeof(string));
            DT.Columns.Add("Fecha requerido", typeof(DateTime));
            DT.Columns.Add("Proveedor", typeof(string));

            DT.Columns.Add("Logistica", typeof(string));
            DT.Columns.Add("Puerto de carga", typeof(string));
            DT.Columns.Add("Semana ETD", typeof(bool));
            DT.Columns.Add("ETD Inicio", typeof(DateTime));
            DT.Columns.Add("ETD Fin", typeof(DateTime));
            DT.Columns.Add("ATD", typeof(DateTime));
            DT.Columns.Add("Naviera", typeof(string));
            DT.Columns.Add("Puerto destino", typeof(string));
            DT.Columns.Add("Semana ETA", typeof(bool));
            DT.Columns.Add("ETA Inicio", typeof(DateTime));
            DT.Columns.Add("ETA Fin", typeof(DateTime));
            DT.Columns.Add("ATA", typeof(DateTime));
            DT.Columns.Add("Container", typeof(string));
            DT.Columns.Add("BL", typeof(string));
            DT.Columns.Add("Booking", typeof(string));
            DT.Columns.Add("Seal_numbers", typeof(string));
            DT.Columns.Add("Destino", typeof(string));
            DT.Columns.Add("Responsable", typeof(string));
            DT.Columns.Add("LC-INC", typeof(string));
            DT.Columns.Add("Comentarios", typeof(string));
            DT.Columns.Add("Fecha entrega real cliente", typeof(DateTime));
            DT.Columns.Add("¿Problemas de importación?", typeof(string));
            DT.Columns.Add("Almacen", typeof(string));

            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;

            Lts_DataLogistic.ForEach(item =>
            {
                string Status = "";
                if (!item.POCacel)
                {
                    switch (item.StatusId)
                    {
                        case 1:
                            Status = "Completa";
                            break;
                        case 2:
                            Status = "Operación";
                            break;
                        case 3:
                            Status = "Cancelado";
                            break;
                        case 4:
                            Status = "Distribución directa";
                            break;
                        case 5:
                            Status = "Pendientes";
                            break;
                        default:
                            Status = "Pendientes";
                            break;

                    }
                }
                else
                {
                    Status = "Orden de compra cancelado";
                }

                DT.Rows.Add(
                    Status ?? "",
                   item.Demora,
                   item.POFolio ?? "",
                   item.ArticleName ?? "",
                   item.ArticleCode ?? "",
                   item.INCPOFolio ?? "",
                   item.OVFolio ?? "",
                    item.Date_OVCommimet,
                    item.AProvider ?? "",
                    item.ReqDate,
                    item.Provider ?? "",
                    item.TypeLogistic ?? "",
                    item.CargoShipOri ?? "",
                    item.Week,
                     item.ETD_WS,
                     item.ETDDate,
                     item.ATDDate,
                     item.Naviera ?? "",
                     item.CargoShipDes ?? "",
                     item.ETAWeek,
                     item.ETA_WS,
                     item.ETADate,
                     item.ATADate,
                     item.Container ?? "",
                     item.BL ?? "",
                     item.Booking ?? "",
                     item.Seal_numbers ?? "",
                     item.Destiny ?? "",
                     item.usermanager ?? "",
                     item.buyerName ?? "",
                     item.Comment ?? "",
                     item.Date_Delivery,
                     item.CommentProblemIMP ?? "",
                     item.WarehouseName ?? ""
                    );
            }
            );


            string FileName = "Logistica";

            return DT;
            //return Utilities.DataTableToExcel(DT, FileName, true);

        }

    }
}