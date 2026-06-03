using ITNS.ERP.Web.Validations.Purchases.EntryOrders;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.EntryNote
{
    public class EntryNoteVM : IValidatableObject
    {
        public string Action { get; set; }
        public int? Id { get; set; }
        public string Folio { get; set; }
        public int? ProviderId { get; set; }
        public string Provider { get; set; }
        public int? WarehouseId { get; set; }
        public string WSH_Warehouse { get; set; }
        public DateTime? CreateDate { get; set; }
        public string UserCreated { get; set; }
        public List<EntryNoteItemVM> Lst_EntryNoteItems { get; set; }
        public int PurchaseOrderId { get; set; }
        public bool IsComplete { get; set; }
        public bool ItsAlreadyHasACost { get; set; }
        public CompanyVM _Company { get; set; } 
        public ProviderVM _Provider { get; set; } 
        public string Observations { get; set; }
        public int PO_Id { get; set; }
        public string PO_Folio { get; set; }
        public string RFC { get; set; } //ESTE QUIERO
        public int PhoneNumber { get; set; } //ESTE QUIERO
        public string Colony { get; set; } //ESTE QUIERO ESTOS VIENEN DE PROVEEDOR


        public int? PaymentTermsId { get; set; }
        public int? CurrencyId { get; set; }
        public bool ZeroRate { get; set; }
        public int? LocationId { get; set; }
        public int? DepartmentId { get; set; }
        public int? GroupId { get; set; }
        public bool ProviderForeign { get; set; }

        public string DeviceCode { get; set; }
        public int? DeviceId { get; set; }

        public bool SaveSendOrOnlySave { get; set; }//Save send=true, OnlySave=false
        public bool? IsItPaidInCash { get; set; }
        public bool ItsCanceled { get; set; }
        public bool IsItPossibleToReturnItems { get; set; }

        public EntryNoteVM(Model.Reception r, bool Edit=false)
        {
      
            this._Company = new CompanyVM(r.PurchaseOrder.Company);
            this.Id = r.Id;
            this.LocationId = r.PurchaseOrder.Quotation?.RequisitionItem.FirstOrDefault().Requisition.Cat_LocationId_FK;
            this.DepartmentId = r.PurchaseOrder.Quotation?.RequisitionItem.FirstOrDefault().Requisition.Cat_DepartmentId_FK;
            this.GroupId = r.PurchaseOrder.Quotation?.RequisitionItem.FirstOrDefault().Requisition.Cat_GroupId_FK;
            this.ProviderId = r.PurchaseOrder.Cat_ProviderId_FK;
            this.PaymentTermsId = r.PurchaseOrder.Cat_PaymentTermId_FK;
            this.CurrencyId = r.PurchaseOrder.Quotation.Cat_CurrencyId_FK;
            this._Provider = new ProviderVM(r.PurchaseOrder.Provider);



            this.PurchaseOrderId=r.PO_PurchaseOrderId_FK;
            this.Folio = string.Format("{0}{1}", r.Company.CompanyStartFolio.PrefixReception, r.Folio);
            this.ProviderId = r.PurchaseOrder.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}", r.PurchaseOrder.Provider.Code, r.PurchaseOrder.Provider.Name);
            this.WSH_Warehouse = string.Format("{0} | {1}", r.PurchaseOrder.Warehouse.Code, r.PurchaseOrder.Warehouse.Name);
            this.WarehouseId = r.PurchaseOrder.WHS_WarehouseId_FK;
            this.CreateDate = r.Created_Date;
            this.UserCreated = r.User.FullName;
            
                    
            

            
            if (r.ReceptionItem != null)
            {
                List<EntryNoteItemVM> lst = new List<EntryNoteItemVM>();
                if (Edit)
                {

                    foreach (var item in r.ReceptionItem)
                    {
                        
                        foreach(var itemItems in item.ReceptionItemItems)
                            lst.Add(new EntryNoteItemVM(itemItems));
                        
                    }
                        
                }
                else
                {
                    foreach (var item in r.ReceptionItem)
                        lst.Add(new EntryNoteItemVM(item));
                }
                
               

                this.Lst_EntryNoteItems = lst;
            }

            this.IsComplete = this.Lst_EntryNoteItems.All(a => a.Completed==true);
            this.ItsAlreadyHasACost= this.Lst_EntryNoteItems.All(a => a.ItsAlreadyHasACost==true);
            this.IsItPaidInCash=this.Lst_EntryNoteItems.All(a=>a.IsItPaidInCash==true);
            this.Observations = r.PurchaseOrder.Quotation?.RequisitionItem.Count == 0 ? "" : r.PurchaseOrder.Quotation?.RequisitionItem.FirstOrDefault().Requisition.Observations;

            this.PO_Id = r.PO_PurchaseOrderId_FK;
            this.PO_Folio = string.Format("{0}{1}", r.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, r.PurchaseOrder.Folio);
            this.ItsCanceled = (r.PurchaseOrder.Sys_PurchaseStatusId_FK == 26);

            if (r.ReceptionItem.Any())
            {
                this.IsItPossibleToReturnItems = r.ReceptionItem.All(a => a.Warehouse_LotItem?.Quantity >= a.ToReceive);
            }

        }
        public EntryNoteVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new EntryNoteVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}