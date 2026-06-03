using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.RequestQuotations;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class RequestQuotationEntities
    {
        public static void AddRequestQuotation(this RequestQuotation rq, OpeningQuoteRequestVM vm, int Folio, int CompanyId, int UserId, int? Version)
        {
            rq.Cat_CompanyId_FK = CompanyId;
            rq.Folio = Folio;
            rq.ProyectName = vm.ProyectName;
            rq.ProductName = vm.ProductName;
            rq.Cat_CustumerId_FK = vm.CustumerId.Value;
            rq.PartCustomer = vm.PartCustomer;
            rq.Contact = vm.Contact;
            rq.DateApplication = DateTime.Now;
            rq.Sys_RequestQuotationStatusId_FK = 1;
            rq.Old = false;
            rq.Created_User = UserId;
            rq.Created_Date = DateTime.Now;
            if (vm.Clone==true)
            {
                rq.ParentId_Fk = vm.ParentId_Fk;
                rq.Version = Version;
            }
            else
            {
                rq.Version = 1;
            }

            ICollection<RequestQuotationLog> NewLog = new List<RequestQuotationLog>();
            NewLog.Add(new RequestQuotationLog
            {
                RQ_RequestQuotationId_FK = rq.Id
                ,Sys_RequestQuotationStatusId_FK = 1
                ,Hours = 0
                ,Created_User = UserId
                ,Created_Date = DateTime.Now
            });

            rq.RequestQuotationLog = NewLog;
        }

        public static void UpdateMaterialData(this RequestQuotationMaterialData rq, RequestQuotationVM vm, int CompanyId, int UserId, bool Create)
        {
            rq.RequestQuotationID_FK = vm.Id;
            rq.Admin_UserId_FK = UserId;
            rq.NumberPresentationPieces = vm.MaterialData.NumberPresentationPieces.Value;
            rq.Cat_RQ_ApplicationId_FK = vm.MaterialData.ApplicationID.Value;
            rq.Material01 = "";
            rq.Material02 = "";
            rq.Material03 = "";
            rq.WorkingConditions = vm.MaterialData.WorkingConditions.Value;
            rq.Description = vm.MaterialData.Description;
            rq.UnitOfMeasureID_FK = vm.MaterialData.UnitOfMeasureID.Value;
            rq.Adhesive = vm.MaterialData.Adhesive.Value;
            rq.Cat_RQ_AdhesiveBaseId_FK = vm.MaterialData.BaseAdhesiveID;
            rq.Cat_RQ_AdhesiveTypeId_FK = vm.MaterialData.TypeAdhesiveID;
            rq.Cat_RQ_TypeSupportId_FK = vm.MaterialData.TypeSupportID;
            rq.Cat_RQ_AdhesiveAreaId_FK = vm.MaterialData.AdhesiveAreaID;
            rq.QtyMonthly = vm.MaterialData.QtyMonthly.Value;
            rq.QtyAnnual = vm.MaterialData.QtyMonthly.Value * 12;
            rq.TimeReqInProduction = vm.MaterialData.TimeReqInProduction.Value;
            rq.NumberOfSamplesForApproval = vm.MaterialData.NumberOfSamplesForApproval.Value;
            rq.Cat_RQ_BusinessTypeId_FK = vm.MaterialData.BusinessTypeID.Value;
            rq.IsDeliveredDraw = vm.MaterialData.IsDeliveredDraw.Value;
            rq.IsDeliveredSample = vm.MaterialData.IsDeliveredSample.Value;
            rq.IsDeliveredTemplate = vm.MaterialData.IsDeliveredTemplate.Value;
            rq.CurrentReview = vm.MaterialData.CurrentReview;
            rq.MaterialSpecifications = vm.MaterialData.MaterialSpecifications;
            rq.ApplicableStandardInt = vm.MaterialData.ApplicableStandardInt;
            rq.Cat_RQ_ToleranceId_FK = vm.MaterialData.ToleranceID.Value;
            rq.Cat_RQ_TypeMarketId_FK = vm.MaterialData.TypeMarketID.Value;
            rq.Cat_RQ_PresentationId_FK = vm.MaterialData.PresentationID.Value;
            rq.IsDesvirado = vm.MaterialData.IsDesvirado.Value;
            rq.Cat_RQ_ArrangementId_FK = vm.MaterialData.ArrangementID.Value;
            rq.Cat_RQ_PackagingId_FK = vm.MaterialData.PackagingID.Value;
            rq.RoHS = vm.MaterialData.RoHS.Value;
            rq.REACH = vm.MaterialData.REACH.Value;
            rq.IMDS = vm.MaterialData.IMDS.Value;
            rq.UL = vm.MaterialData.UL.Value;
            rq.Cat_RQ_PPAPId_FK = vm.MaterialData.PPAPID.Value;
            rq.APQP = vm.MaterialData.APQP.Value;
            rq.CertificateMaterials = vm.MaterialData.CertificateMaterials.Value;
            rq.DimensionalReport = vm.MaterialData.DimensionalReport.Value;
            rq.Cat_RQ_LabelIRGSAId_FK = vm.MaterialData.LabelID.Value;
            rq.MasterLabel = vm.MaterialData.MasterLabel.Value;
            rq.Cat_RQ_TypeFlooringId_FK = vm.MaterialData.TypeFlooringID.Value;
            rq.Cat_RQ_TypeBoxId_FK = vm.MaterialData.TypeBoxID.Value;
            rq.PackingList = vm.MaterialData.PackingList.Value;
            rq.PartSAI = "N/A";
            rq.Returned = false;
            rq.Cat_RQ_DesignBasisId_FK = vm.MaterialData.DesignBasis.Value;
            rq.SpecialRequirements = vm.MaterialData.SpecialRequirements;
            rq.NumberPiecesToDimension = vm.MaterialData.NumberPiecesToDimension.Value;
            rq.ManufacturingProgram = vm.MaterialData.Manufacture.Value;

            if (Create)
            {
                rq.Created_User = UserId;
                rq.Created_Date = DateTime.Now;
            }
            else
            {
                rq.Modified_User = UserId;
                rq.Modified_Date = DateTime.Now;
            }
        }

        public static void AddMaterialDataMaterial(this RequestQuotationMaterialDataMaterial rqmdm, MaterialDataMaterialVM vm, int RQId, int UserId, bool Create)
        {
            rqmdm.RequestQuotationId_FK = RQId;
            rqmdm.Material = vm.Material;
            if (Create)
            {
                rqmdm.Created_User = UserId;
                rqmdm.Created_Date = DateTime.Now;
            }
            else
            {
                rqmdm.Modified_User = UserId;
                rqmdm.Modified_Date = DateTime.Now;
            }
        }

        public static void AddPurchases(this RequestQuotationPurchases rqp, RQ_PurchaseVM vm, int RQ_PurchaseId, int UserId, bool Create,decimal ExchangeRate, DateTime? ExchangeRateDate)
        {
            rqp.RequestQuotationID_FK = RQ_PurchaseId;
            rqp.Observation = vm.PurchaseObservation;
            rqp.ExchangeRate = ExchangeRate;
            rqp.ExchangeRateDate = ExchangeRateDate;
            if (Create)
            {
                rqp.Created_User = UserId;
                rqp.Created_Date = DateTime.Now;
            }
            else
            {
                rqp.Modified_User = UserId;
                rqp.Modified_Date = DateTime.Now;
            }
        }

        public static void AddPurchaseItem(this RequestQuotationPurchasesItems rqpi, RQ_PurchaseMaterialVM vm, int RQ_PurchaseItemId, int UserId, bool Create)
        {
            rqpi.RQ_RequestQuotationID_FK = RQ_PurchaseItemId;
            rqpi.RQ_MaterialID_FK = vm.MaterialId;
            rqpi.RQ_ProviderID_FK = vm.AssignedProviderId;
            rqpi.CostFreeOnBoard = vm.CostFreeOnBoard;
            rqpi.AmountQuoted = vm.AmountQuoted;
            rqpi.DeliveryTime = vm.DeliveryTime;
            rqpi.CostFree = vm.CostFree;
            rqpi.SampleDeliveryTime = vm.SampleDeliveryTime;

            if(Create)
            {
                rqpi.Created_User = UserId;
                rqpi.Created_Date = DateTime.Now;
            }
            else
            {
                rqpi.Modified_User = UserId;
                rqpi.Modified_Date = DateTime.Now;
            }
        }

        public static void AddEngineer(this RequestQuotationEngineer rqe, RQ_EngineerVM vm, int RQ_EngineerId, int UserId, bool Create)
        {
            rqe.RQ_RequestQuotationId_FK = RQ_EngineerId;
            rqe.TypeMaterial = vm.TypeMaterial.Value;
            rqe.TechnicalSpecification = vm.TechnicalSpecification.Value;
            rqe.Cost = vm.Cost.Value;
            if (Create)
            {
                rqe.Created_User = UserId;
                rqe.Created_Date = DateTime.Now;
            }
            else
            {
                rqe.Modified_User = UserId;
                rqe.Modified_Date = DateTime.Now;
            }
        }

        public static void AddProcess(this RequestQuotationProcess rq, RQ_ProcessVM vm, int RQ_ProcessId, int UserId, bool Create)
        {
            rq.RequestQuotationId_FK = RQ_ProcessId;
            rq.ProcessType = vm.ProcessType.Value;
            rq.ToolingType = vm.ToolingType.Value;
            rq.Tolerance = vm.Tolerance.Value;
            rq.CompleteDraw = vm.CompleteDraw.Value;
            rq.RecivedSample = vm.RecivedSample.Value;
            rq.MeasurementEquip = vm.MeasurementEquip.Value;
            rq.Cavities = vm.Cavities.Value;
            rq.PiecesPerPresentation = vm.PiecesPerPresentation.Value;
            rq.Observation = vm.Observation;
            if (Create)
            {
                rq.Created_User = UserId;
                rq.Created_Date = DateTime.Now;
            }
            else
            {
                rq.Modified_User = UserId;
                rq.Modified_Date = DateTime.Now;
            }
        }

        public static void AddProcessItem(this RequestQuotationProcessItem rq, RQ_ProcessItemVM vm, int RQ_ProcessItemId, int UserId, bool Create)
        {
            rq.RQ_RequestQuotationId_FK = RQ_ProcessItemId;
            rq.Cat_MachineId_FK = vm.MachineId.Value;
            rq.Cat_OptionalMachineId_FK = vm.OptionalMachineId;
            rq.Order = vm.Order.Value;
            if (Create)
            {
                rq.Created_User = UserId;
                rq.Created_Date = DateTime.Now;
            }
            else
            {
                rq.Modified_User = UserId;
                rq.Modified_Date = DateTime.Now;
            }
        }

        public static void AddProduction(this RequestQuotationProduction rq, RQ_ProductionVM vm, int RQ_ProductionId, int UserId, bool Create)
        {
            rq.RQ_RequestQuotationId_FK = RQ_ProductionId;
            rq.ProcessingCapacity = vm.ProcessingCapacity.Value;
            rq.InstallationCapacity = vm.InstallationCapacity.Value;
            rq.EstimatedAmountForMonthlyDelivery = 0;
            rq.PartsHours = 0;
            rq.Time = 0;
            rq.Observation = vm.ProductionObservation;
            rq.TypeMachinery = vm.AgreeTypeMachinery.Value;
            rq.TypeTooling = vm.AgreeTypeTooling.Value;
            rq.Presentation = vm.Presentation.Value;
            if (Create)
            {
                rq.Created_User = UserId;
                rq.Created_Date = DateTime.Now;
            }
            else
            {
                rq.Modified_User = UserId;
                rq.Modified_Date = DateTime.Now;
            }
        }

        public static void AddPlanning(this RequestQuotationPlanning rq, RQ_PlanningVM vm, int RQ_PLanningId, int UserId, bool Create)
        {
            rq.RequestQuotationId_FK = RQ_PLanningId;
            rq.SamplesTE = vm.SamplesTE.Value;
            rq.ProductionTE = vm.ProductionTE.Value;
            rq.Observation = vm.PlanningObservation;
            rq.CalculationOfMaterial = 0;

            if (Create)
            {
                rq.Created_User = UserId;
                rq.Created_Date = DateTime.Now;
            }
            else
            {
                rq.Modified_User = UserId;
                rq.Modified_Date = DateTime.Now;
            }
        }

        public static void AddQuoter(this RequestQuotationQuoter rq, RQ_QuoterVM vm, int RQ_QuoterId, int UserId, bool Create)
        {
            rq.RequestQuotationId_FK = RQ_QuoterId;
            rq.TotalCostProduction = vm.TotalCostProduction;
            rq.SellingExpense = vm.SellingExpense;
            rq.SellingExpensePercentage = vm.SellingExpensePercentage;
            rq.AdmonExpenses = vm.AdmonExpenses;
            rq.AdmonExpensesPercentage = vm.AdmonExpensesPercentage;
            rq.OtherExpenses = vm.OtherExpenses;
            rq.OtherExpensesPercentage = vm.OtherExpensesPercentage;
            rq.FinancialExpenses = vm.FinancialExpenses;
            rq.FinancialExpensesPercentage = vm.FinancialExpensesPercentage;
            rq.TotalExpensesSalesAdmon = vm.TotalExpensesSalesAdmon;
            rq.TotalCost = vm.TotalCost;
            rq.TotalUnitCost = vm.TotalUnitCost;
            rq.CreditDays = vm.CreditDays;
            rq.FinancingRate = vm.FinancingRate;
            rq.CostFinancing = vm.CostFinancing;
            rq.DesiredProfit = vm.DesiredProfit;
            rq.MonthlyValueProject = vm.MonthlyValueProject;
            rq.MonthlyProfitProject = vm.MonthlyProfitProject;
            rq.UnitSellingPrice = vm.UnitSellingPrice;
            rq.UnitSellingPriceUSD = vm.UnitSellingPriceUSD;
            rq.Max = 0;
            rq.Min = 0;

            if(Create)
            {
                rq.Created_User = UserId;
                rq.Created_Date = DateTime.Now;
            }
            else
            {
                rq.Modified_User = UserId;
                rq.Modified_Date = DateTime.Now;
            }
        }

        public static void AddFile(this RequestQuotationFiles rq, RQ_FileVM vm, int RQ_FileId, int UserId, bool Create)
        {
            rq.RequestQuotationID_FK = RQ_FileId;
            rq.Department = vm.Department;
            rq.Name = vm.Name;
            rq.Route = "";

            if (Create)
            {
                rq.Created_Date = DateTime.Now;
                rq.Created_User = UserId;
            }
            else
            {
                rq.Modified_Date = DateTime.Now;
                rq.Modified_User = UserId;
            }
        }

        public static void AddLog(this RequestQuotationLog rq, LogVM vm, int RQ_LogId, int UserId, int CurrentStatus, int Hours , bool Create)
        {
            rq.RQ_RequestQuotationId_FK = RQ_LogId;
            rq.Sys_RequestQuotationStatusId_FK = CurrentStatus;
            rq.Hours = Hours;
            if (rq.Cat_CauseRejectionId_FK != null)
            {
                rq.CauseRejection.Name = vm.CauseRejection;
                rq.DepartmentReject = vm.DepartmentReject;
                rq.DepartmentReturn = vm.DepartmentReturn;
                rq.Observation = vm.Observation;
            }

            if(Create)
            {
                rq.Created_User = UserId;
                rq.Created_Date = DateTime.Now;
            }
            else
            {
                rq.RequestQuotation.Modified_Date = DateTime.Now;
                rq.RequestQuotation.Modified_User = UserId;
            }
        }
    }
}