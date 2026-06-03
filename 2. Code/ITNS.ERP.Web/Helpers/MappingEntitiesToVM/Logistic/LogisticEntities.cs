using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Logistic;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class LogisticEntities
    {
        public static void AddLogistic(this Logistic q, LogisticVM vm, int UserId, bool Create)
        {
            q.Week = vm.Week;
            q.ETD_WS = vm.ETD_WS;
            q.ETAWeek = vm.ETAWeek;
            q.ETA_WS = vm.ETA_WS;

            q.Cat_CargoShip_CId_FK = vm.CargoShipOriId;
            q.ETA = vm.ETADate.Value;
            q.Cat_CargoShip_DId_FK = vm.CargoShipDesId;
            q.ETD = vm.ETDDate.Value;

            q.ATA = vm.ATADate; 
            q.ATD = vm.ATDDate;

            q.Cat_NavieraId_FK =vm.NavieraId;
            q.Container = vm.Container==null?"": vm.Container;
            q.BL = vm.BL;
            q.Booking = vm.Booking;
            q.seal_numbers = vm.Seal_numbers;
            q.Comments = vm.Comment == null ? "" : vm.Comment;
            q.National_Terr = vm.National_Terr;
            q.Cat_ProviderId_FK = vm.Cat_ProviderId_FK;
            q.Destiny = vm.Destiny;
            q.Cost = vm.Cost;
            q.UserManager_Id_FK = vm.UserManagerId;
            q.Cat_BuyerId_FK = vm.BuyerId_FK;

            q.Qyt_Box = vm.Qyt_Box;
            q.DistancyKM = vm.DistancyKM;
            q.UM_SAT = vm.UM_SAT;
            q.OR_WarehouseId_FK = vm.OR_WarehouseId_FK;
            q.OR_CityId_FK = vm.OR_CityId_FK; 
            q.OR_Street = vm.OR_Street;
            q.OR_OutdoorNumber = vm.OR_OutdoorNumber;
            q.OR_InteriorNumber = vm.OR_InteriorNumber;
            q.OR_ReferenceStreet = vm.OR_ReferenceStreet;
            q.OR_Colony = vm.OR_Colony;
            q.OR_PostalCode = vm.OR_PostalCode;
            q.Custody = vm.Custody;

            foreach (var i in vm.LogDestiny)
            {
                if (i.Id == 0)
                {
                    Logistic_Destiny LD = new Logistic_Destiny();
                    LD.DES_CityId_FK = i.DES_CityId_FK;
                    LD.DES_Street = i.DES_Street;
                    LD.DES_OutdoorNumber = i.DES_OutdoorNumber;
                    LD.DES_InteriorNumber = i.DES_InteriorNumber;
                    LD.DES_ReferenceStreet = i.DES_ReferenceStreet;
                    LD.DES_Colony = i.DES_Colony;
                    LD.DES_PostalCode = i.DES_PostalCode;
                    LD.IsWarehouse = (i.DES_PikingListS == "" || i.DES_PikingListS == null) 
                        && (i.DES_SaleListS == "" || i.DES_SaleListS == null) ? 
                        true : false;
                    LD.Created_User = UserId;
                    LD.Created_Date = DateTime.Now;

                    if (LD.IsWarehouse)
                    {
                        vm.Transfer = JsonConvert.DeserializeObject<List<int>>(i.JsonTransfer);
                        foreach (var ii in vm.Transfer)
                        {
                            Logistic_DesTrans LT = new Logistic_DesTrans();
                            LT.TransferId_FK = ii;
                            LT.Created_User = UserId;
                            LT.Created_Date = DateTime.Now;
                            LD.Logistic_DesTrans.Add(LT);
                        }
                    }
                    else
                    {
                        vm.PikingList = JsonConvert.DeserializeObject<List<int>>(i.JsonPikingList);
                        foreach (var ii in vm.PikingList)
                        {
                            Logistic_DesPik LP = new Logistic_DesPik();
                            LP.Created_User = UserId;
                            LP.Created_Date = DateTime.Now;
                            LP.PIK_PickingListId_FK = ii;
                            LD.Logistic_DesPik.Add(LP);
                        }

                        vm.SaleList = JsonConvert.DeserializeObject<List<int>>(i.JsonSaleList);
                        foreach (var ii in vm.SaleList)
                        {
                            Logistic_DesOV LP = new Logistic_DesOV();
                            LP.Created_User = UserId;
                            LP.Created_Date = DateTime.Now;
                            LP.SA_SaleId_FK = ii;
                            LD.Logistic_DesOV.Add(LP);
                        }
                    }
                    q.Logistic_Destiny.Add(LD);
                }
            }

            if (Create)
            {
                q.Cat_TypeLogisticId_FK = vm.TypeLogisticId.Value;
                q.PO_PurchaseOrderId_FK = vm.PurchaseOrderId.Value;
                q.Sys_StatusId_FK = 2;
                q.Created_User = UserId;
                q.Created_Date = DateTime.Now;
                q.ProblemIMP = false;

            }
            else
            {
                q.Modified_User = UserId;
                q.Modified_Date = DateTime.Now;
                q.ProblemIMP = vm.ProblemIMP;
                q.CommentProblemIMP = vm.CommentProblemIMP;
            } 
        }
        public static void AddLogFIles(this Logistic_File q, string FileName, string Comment, int TypeFile, int UserId)
        {
            q.Name = FileName;
            q.Comment = Comment;
            q.Cat_TypeFileId_FK = TypeFile;

            q.Created_User = UserId;
            q.Created_Date = DateTime.Now;
        }
    }
}