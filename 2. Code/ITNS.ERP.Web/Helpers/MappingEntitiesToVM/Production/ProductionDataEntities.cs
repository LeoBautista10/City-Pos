using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Production.ProductionData;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Production
{
    public static class ProductionDataEntities
    {
        public static void UpdateProduccionData(this ProductionData pd, ProductionDataVM History, ProductionDataVM vm, int Folio, bool New, int CompanyId, int UserId)
        {
            pd.Project = vm.Project;
            pd.MonthlyAmount = vm.MonthlyAmount.Value;
            pd.StandardPack = vm.StandardPack.Value;
            pd.Seller = vm.Seller;
            pd.PartCustomer = vm.CustomerPartNumber;

            #region Machines
            ICollection<ProductionDataMachine> Machines = new List<ProductionDataMachine>();
            foreach (var item in vm.Machine)
            {
                Machines.Add(new ProductionDataMachine
                {
                    Prd_ProductionDataId_FK = pd.Id
                    ,Cat_MachineId_FK = item.MachineId
                    ,Cat_OptionalMachineId_FK = item.OptionalMachineId
                    ,Hours = item.Hours.Value
                    ,Order = item.Order
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                });
            }
            pd.ProductionDataMachine = Machines;
            #endregion

            #region Materiasl
            ICollection<ProductionDataArticle> Articles = new List<ProductionDataArticle>();
            foreach (var item in vm.Article)
            {
                Articles.Add(new ProductionDataArticle
                {
                    Prd_ProductionDataId_FK = pd.Id
                    ,Car_ArticleId_FK = item.ArticleId.Value
                    ,Cat_ProviderId_FK = item.ProviderId.Value
                    ,Quantity = item.Quantity.Value
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                });
            }
            pd.ProductionDataArticle = Articles;
            #endregion

            
            pd.Cat_CustomerId_FK = vm.CustomerId.Value;

            if (New)
            {
                
                pd.Cat_CompanyId_FK = CompanyId;
                pd.Folio = Folio;
                pd.Cat_ArticleId_FK = vm.ArticleId.Value;

                pd.Created_User = UserId;
                pd.Created_Date = DateTime.Now;
            }
            else
            {
                #region History

                ProductionData_History PDHistory = new ProductionData_History
                {
                    Prd_ProductionDataId_FK = History.Id,
                    Project = History.Project,
                    MonthlyAmount = History.MonthlyAmount.Value,
                    Seller = History.Seller,
                    Created_User = History.User_Created_Id,
                    Created_Date = History.Created_Date,
                    Modified_User = History.User_Modified_Id,
                    Modified_Date = History.Modified_Date
                };

                #region Machines
                ICollection<ProductionData_HistoryMachine> HistoryMachines = new List<ProductionData_HistoryMachine>();
                foreach (var item in History.Machine)
                {
                    HistoryMachines.Add(new ProductionData_HistoryMachine
                    {
                        Prd_ProductionData_HistoryId_FK = PDHistory.Id
                        ,Cat_MachineId_FK = item.MachineId
                        ,Cat_OptionalMachineId_FK = item.OptionalMachineId
                        ,Hours = item.Hours.Value
                        ,Order = item.Order
                        ,Created_User = History.User_Created_Id
                        ,Created_Date = History.Created_Date
                    });
                }
                PDHistory.ProductionData_HistoryMachine = HistoryMachines;
                #endregion

                #region Materiasl
                ICollection<ProductionData_HistoryArticle> HistoryArticles = new List<ProductionData_HistoryArticle>();
                foreach (var item in History.Article)
                {
                    HistoryArticles.Add(new ProductionData_HistoryArticle
                    {
                        Prd_ProductionData_HistoryId_FK = PDHistory.Id
                        ,Car_ArticleId_FK = item.ArticleId.Value
                        ,Cat_ProviderId_FK = item.ProviderId.Value
                        ,Quantity = item.Quantity.Value
                        ,Created_User = History.User_Created_Id
                        ,Created_Date = History.Created_Date
                    });
                }
                PDHistory.ProductionData_HistoryArticle = HistoryArticles;
                #endregion

                if (pd.ProductionData_History.Any())
                {
                    pd.ProductionData_History.Add(PDHistory);
                }
                else
                {
                    ICollection<ProductionData_History> PDHistorys = new List<ProductionData_History>();
                    PDHistorys.Add(PDHistory);

                    pd.ProductionData_History = PDHistorys;
                }

                #endregion

                pd.Modified_User = UserId;
                pd.Modified_Date = DateTime.Now;
            }
        }
    }
}