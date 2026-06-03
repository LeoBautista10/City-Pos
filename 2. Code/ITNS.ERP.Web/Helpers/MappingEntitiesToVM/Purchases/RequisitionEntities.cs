using ITNS.ERP.Model;
using ITNS.ERP.Model.Purchases;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class RequisitionEntities
    {
        public static void UpdateRequisition(this Requisition r, RequisitionVM vm, int Folio, int CompanyId, int UserId, bool New)
        {
            r.RequiredDate = vm.RequiredDate.Value;
            r.Cat_LocationId_FK = vm.LocationId.Value;
            r.Cat_DepartmentId_FK = vm.DepartmentId.Value;
            r.Cat_GroupId_FK = vm.GroupId.Value;
            r.OrderReference = vm.OrderReference.Value;
            r.Observations = vm.Observations;

            if (r.OrderReference)
                r.SA_SaleId_FK = vm.SaleId;

            #region Articles
            ICollection<RequisitionItem> Items = new List<RequisitionItem>();
            if (vm.Item != null)
            {
                foreach (var item in vm.Item)
                {
                    
                    RequisitionItem _item = new RequisitionItem()
                    {
                        Req_RequisitionId_FK = r.Id
                        ,Quantity = item.Quantity.Value
                        ,UnitCost = item.UnitCost
                        ,Observations = item.Observations
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                        , UnitOfMeasureConversionId_FK=item.UnitOfMeasureId
                        , SuggestPrice=item.SuggestPrice
                        , Cat_CostCenterId_FK=item.CostCenterId
                    };

                    if (item.Manual)
                    {
                        Requisition_ManualArticle NewManual = new Requisition_ManualArticle()
                        {
                            Name = item.Name
                            ,Cat_UnitOfMeasureId_FK = item.UnitOfMeasureId.Value
                            ,Created_User = UserId
                            ,Created_Date = DateTime.Now
                        };

                        _item.Req_ManualArticleId_FK = NewManual.Id;
                        _item.Requisition_ManualArticle = NewManual;
                    }
                    else
                        _item.Cat_ArticleId_FK = item.ArticleId;

                    Items.Add(_item);
                }

                r.RequisitionItem = Items;
            }
            #endregion

            if (New)
            {
                r.Folio = Folio;
                r.Sys_PurchaseStatusId_FK = 1;
                r.Cat_CompanyId_FK = CompanyId;

                r.Created_User = UserId;
                r.Created_Date = DateTime.Now;
            }
            else
            {
                r.Modified_User = UserId;
                r.Modified_Date = DateTime.Now;
            }
        }

        public static void AddRequisitionItem(this RequisitionItem rI, RequisitionVM vm, int Folio, int CompanyId, int UserId, bool New)
        {
        }

        public static void AuthorizationRequisition(this Requisition r, bool Authorize, string Comments, int UserId)
        {
            if (Authorize)
                r.Sys_PurchaseStatusId_FK = 2;
            else
                r.Sys_PurchaseStatusId_FK = 3;

            r.Authorized_Admin_UserId_FK = UserId;
            r.Authorized_Date = DateTime.Now;
            r.Authorized_Comments = Comments;

            r.Modified_User = UserId;
            r.Modified_Date = DateTime.Now;
        }

        public static void CancelRequisition(this Requisition r, int UserId)
        {
            r.Sys_PurchaseStatusId_FK = 4;
            r.Modified_User = UserId;
            r.Modified_Date = DateTime.Now;
        }

        public static void AddRequisition_Manual(this Requisition_ManualArticle rm, string Name, int UnitOfMeasureId, int UserId)
        {
            rm.Name = Name;
            rm.Cat_UnitOfMeasureId_FK = UnitOfMeasureId;
            rm.Created_User = UserId;
            rm.Created_Date = DateTime.Now;
        }

        public static void AddQuotationToReqItem(this RequisitionItem ri, int QuotationId, int UserId)
        {
            ri.Qtn_QuotationId_FK = QuotationId;

            ri.Modified_User = UserId;
            ri.Modified_Date = DateTime.Now;
        }

        public static void AddRequisitionFile(this RequisitionFile rf, RequisitionFileVM vm, int RequisitionId, int UserId, bool Create)
        {
            rf.Req_RequisitionId_FK = RequisitionId;
            rf.Name = vm.Name;

            if (Create)
            {
                rf.Created_Date = DateTime.Now;
                rf.Created_User = UserId;
            }
            else
            {
                rf.Modified_Date = DateTime.Now;
                rf.Modified_User = UserId;
            }
        }
    }
}