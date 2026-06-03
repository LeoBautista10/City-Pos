using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers
{
    public class MassTransferReportItemVM
    { 
        public string Folio { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public int? Warehouse_Start_Id { get; set; }
        public string Warehouse_Start { get; set; }
        public string Warehouse_StartCode { get; set; }
        public string Warehouse_StartName { get; set; }
        public int? Warehouse_End_Id { get; set; }
        public string Warehouse_End { get; set; }
        public string Warehouse_EndCode { get; set; }
        public string Warehouse_EndName { get; set; }
        public string Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public string Created_DateS { get; set; }
        public string Received_User { get; set; }
        public DateTime? Received_Date { get; set; }
        public string Received_DateS { get; set; }
        public string Adjust_User { get; set; }
        public DateTime? Adjust_Date { get; set; }
        public string Adjust_DateS { get; set; }
        public string Send_User { get; set; }
        public DateTime? Send_Date { get; set; }
        public string Send_DateS { get; set; }
        public bool WithDifferences { get; set; }
        public bool Adjusted { get; set; }
        public string Series { get; set; }
        public bool Reception { get; set; }  
        public string Carrier { get; set; }
        public string TrackingNumber { get; set; }
        public int TypeMassTransfer { get; set; }
        public string TypeMassTransferName { get; set; }
        public bool MaxDay { get; set; }


        public string ArticleFullName { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string ArticleDes { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? ToReceive { get; set; } 
        public decimal? Received { get; set; }
        public decimal? Difference { get; set; }
    
        public string TPName { get; set; }

        public string Brand { get; set; }
        public string DivisionStart { get; set; }
        public string ZonaStart { get; set; }
        public string PlazaStart { get; set; }
        public string EstadoStart { get; set; }
        public string CiudadStart { get; set; }
        public string DivisionEnd { get; set; }
        public string ZonaEnd { get; set; }
        public string PlazaEnd { get; set; }
        public string EstadoEnd { get; set; }
        public string CiudadEnd { get; set; }

        public MassTransferReportItemVM(MassTransferItem mt, List<int> WarehouseList = null)
        { 
            this.Folio = string.Format("{0}{1}"
                , mt.MassTransfer.Company.CompanyStartFolio.PrefixMassTransfer
                , mt.MassTransfer.Folio
                );
            this.StatusId = mt.MassTransfer.Sys_MassTransferStatusId_FK;
            this.StatusName = mt.MassTransfer.MassTransferStatus.Name;
            this.Warehouse_Start_Id = mt.MassTransfer.WHS_Start_WarehouseId_FK;
            this.Warehouse_Start = string.Format("{0} | {1}", mt.MassTransfer.Warehouse_Start.Code, mt.MassTransfer.Warehouse_Start.Name);

            this.Warehouse_StartCode = mt.MassTransfer.Warehouse_Start.Code;
            this.Warehouse_StartName = mt.MassTransfer.Warehouse_Start.Name;

            this.Warehouse_End_Id = mt.MassTransfer.WHS_End_WarehouseId_FK;
            this.Warehouse_End = string.Format("{0} | {1}", mt.MassTransfer.Warehouse_End.Code, mt.MassTransfer.Warehouse_End.Name);

            this.Warehouse_EndCode = mt.MassTransfer.Warehouse_End.Code;
            this.Warehouse_EndName = mt.MassTransfer.Warehouse_End.Name;

            this.Created_User = mt.MassTransfer.User_Created.FullName;
            this.Created_Date = mt.MassTransfer.Created_Date;
            this.Created_DateS = mt.MassTransfer.Created_Date.ToShortDateString();
            this.TypeMassTransfer = mt.MassTransfer.TypeMassTransfer.Id;
            this.TypeMassTransferName = mt.MassTransfer.TypeMassTransfer.Name;
            if (mt.MassTransfer.Admin_Received_UserId_FK != null)
            {
                this.Received_User = mt.MassTransfer.User_Received.FullName;
                this.Received_Date = mt.MassTransfer.Received_Date.Value;
                this.Received_DateS = mt.MassTransfer.Received_Date.Value.ToShortDateString() ;
            }

            if (mt.MassTransfer.Admin_Adjust_UserId_FK != null)
            {
                this.Adjust_User = mt.MassTransfer.User_Adjust.FullName;
                this.Adjust_Date = mt.MassTransfer.Adjust_Date.Value;
                this.Adjust_DateS = mt.MassTransfer.Adjust_Date.Value.ToShortDateString();
            }

            if (mt.MassTransfer.Admin_Send_UserId_FK != null)
            {
                this.Send_User = mt.MassTransfer.User_Send.FullName;
                this.Send_Date = mt.MassTransfer.Send_Date.Value;
                this.Send_DateS = mt.MassTransfer.Send_Date.Value.ToShortDateString();
            }

            if (mt.MassTransfer.Cat_ProviderId_FK != null)
            {
                this.Carrier = mt.MassTransfer.Provider.Name;
                this.TrackingNumber = mt.MassTransfer.TrackingNumber;
            }
              
            int MassTransferDay = mt.MassTransfer.Warehouse_Start.Company.CompanyConfigPOS.MassTransferDay; 
            if (MassTransferDay != 0)
            {
                DateTime EndDay = mt.MassTransfer.Created_Date.AddDays(MassTransferDay);
                this.MaxDay = DateTime.Now > EndDay ? true : false;
            }


            this.ArticleFullName = string.Format("{0}-{1}-{2}-{3}-{4}-{5}-{6}-{7}",
                                                                    mt.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Code,
                                                                    mt.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Name,
                                                                    mt.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Description,
                                                                    "Atibuto1",
                                                                    "C1",
                                                                    mt.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_Brand?.Name,
                                                                    "Modelo",
                                                                    mt.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.UPC
                                                                    );

            this.ArticleCode = mt.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Code;
            this.ArticleName = mt.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Name;
            this.ArticleDes = mt.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Description;
            this.Quantity = mt.Quantity;
            this.ToReceive = mt.Quantity- mt.RealQuantity;
            this.Received =  mt.RealQuantity;
            this.Difference = mt.Difference;
            this.TPName = mt.TypeProductMassTransfer.Name;
            this.Brand = mt.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_Brand?.Name;


            this.DivisionStart = mt.MassTransfer.Warehouse_Start.Division?.Name;
            this.ZonaStart= mt.MassTransfer.Warehouse_Start.Zone?.Name;
            this.PlazaStart = mt.MassTransfer.Warehouse_Start.Plaza?.Name;
            this.EstadoStart = mt.MassTransfer.Warehouse_Start.City?.State?.Name;
            this.CiudadStart = mt.MassTransfer.Warehouse_Start.City?.Name;
            this.DivisionEnd = mt.MassTransfer.Warehouse_End.Division?.Name;
            this.ZonaEnd = mt.MassTransfer.Warehouse_End.Zone?.Name;
            this.PlazaEnd = mt.MassTransfer.Warehouse_End.Plaza?.Name;
            this.EstadoEnd = mt.MassTransfer.Warehouse_End.City?.State?.Name;
            this.CiudadEnd = mt.MassTransfer.Warehouse_End.City?.Name;


        }
    }
}