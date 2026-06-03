using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Asset;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Asset
{
    public static class AssetsEntities
    {
        public static void UpdateAsset(this Assets C, AssetVM vm, int UserId, bool Create)
        {
            C.Cat_DepartmentId_FK = vm.DepartmentId.Value;
            C.Cat_LocationId_FK = vm.LocationId.Value;
            C.AssetsManagerId_FK = vm.Admin_UserManagerId.Value;
            C.Cat_AccountId_FK = vm.AccountId.Value;
            C.LabelNumber = vm.LabelNumber;
            C.EconomicNumber = vm.EconomicNumber;
            C.Comment = vm.Comment == null ? "" : vm.Comment;
            C.ExtraField1 = vm.ExtraField1 == null ? "" : vm.ExtraField1;
            C.ExtraField2 = vm.ExtraField2 == null ? "" : vm.ExtraField2;
            C.ExtraField3 = vm.ExtraField3 == null ? "" : vm.ExtraField3;
            C.ExtraField4 = vm.ExtraField4 == null ? "" : vm.ExtraField4;
            C.ExtraField5 = vm.ExtraField5 == null ? "" : vm.ExtraField5;
            C.ExtraField6 = vm.ExtraField6 == null ? "" : vm.ExtraField6;
            C.PurchaseOrder = vm.PurchaseOrder;
            C.Invoice = vm.Invoice;
            C.Cat_ProviderId_FK = vm.ProviderId.Value;
            C.DateAdquire = vm.DateAdquire.Value;
            if (Create)
            {
                ICollection<AssetDevaluations> items = new List<AssetDevaluations>(); 
                C.Cat_AssetClassificationId_FK = vm.AssetClassificationId.Value;
                C.Name = vm.Name;
                C.SerieNumber = vm.SerieNumber;
                C.Re_ReceptionItemId_FK = vm.ReceptionItemId;
                C.Cat_ArticleId_FK = vm.ArticleId.Value;
                 
                
                C.OriginalValue = vm.OriginalValue.Value;
                C.DateAdquire = vm.DateAdquire.Value;
                C.Cat_CurrencyId_FK = vm.CurrencyId.Value;
                


                C.LeavingDate = vm.LeavingDate.Value;
                C.StartDepreciationDate = vm.StartDepreciationDate.Value;
                C.BookValue = vm.BookValue.Value;
                C.DevaluationComulative = vm.DevaluationComulative??0;/////////////<<<<<<<<<
                C.MonthUser = vm.MonthUser.Value;
                C.DepreciationMethod = "Linea Recta";

                decimal DevaluationDe = 0;
                if (C.MonthUser>0)
                    DevaluationDe = decimal.Round(C.BookValue / C.MonthUser,6);

                DateTime Start = C.StartDepreciationDate;
                for (int i = 1; i <= vm.MonthUser; i++)
                {
                    items.Add(new AssetDevaluations()
                    {
                        Year = Start.Year,
                        Month = Start.Month,
                        Devaluation = DevaluationDe,
                        AccumulateDevaluation = DevaluationDe * i,
                        ValueBooks = C.BookValue - (DevaluationDe * i),
                        Created_Date = DateTime.Now,
                        Created_User = UserId

                    });
                    Start = Start.AddMonths(1);
                }
                C.AssetDevaluations = items;
                C.Sys_AssetsStatusId_FK = 1;
                C.Created_User = UserId;
                C.Created_Date = DateTime.Now;
            }
            else
            {
                C.OriginalValue = vm.OriginalValue.Value;
                C.Modified_User = UserId;
                C.Modified_Date = DateTime.Now;
                C.LeavingDate = vm.LeavingDate.Value;
                C.StartDepreciationDate = vm.StartDepreciationDate.Value;
                C.BookValue = vm.BookValue.Value;
                C.MonthUser = vm.MonthUser.Value;
            }
        }


        public static void UpdateAssetsServices(this AssetsServices C, AssetServiceVM vm, int UserId, bool Create)
        {
            C.AssetsId_FK = vm.AssetsId;
            C.Sys_AssetsStatusId_FK = vm.AssetsStatusId;
            C.Assets_UserManagerId_FK = vm.Admin_UserManagerId;
            C.Assets_UserNotificationId_FK = vm.Admin_UserNotificationId;
            C.DatePrograming = vm.DatePrograming;
            C.Description = vm.Description == null ? "" : vm.Description;
            C.Comment = vm.Comment == null ? "" : vm.Comment;

            if (Create)
            { 
                C.Created_User = UserId;
                C.Created_Date = DateTime.Now;
            }
            else
            {
                C.Modified_User = UserId;
                C.Modified_Date = DateTime.Now;
            }
        }
    }
}