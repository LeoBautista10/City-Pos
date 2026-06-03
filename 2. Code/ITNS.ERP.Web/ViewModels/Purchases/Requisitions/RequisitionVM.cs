using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Purchases.Requisitions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Requisitions
{
    public class RequisitionVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public string PrefixFolio { get; set; }
        public int StatusId { get; set; }
        public string Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public DateTime? RequiredDate { get; set; }
        public int? LocationId { get; set; }
        public string Location { get; set; }
        public int? DepartmentId { get; set; }
        public string Department { get; set; }
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public bool? OrderReference { get; set; }
        public int? Reference { get; set; }
        public string SaleOrderReference { get; set; }
        public int? SaleId { get; set; }
        public string Customer { get; set; }
        public string Observations { get; set; }
        public bool? Authorize { get; set; }
        public int? Authorized_UserId { get; set; }
        public string Authorized_User { get; set; }
        public DateTime? Authorized_Date { get; set; }
        public string Authorized_Comments { get; set; }
        public bool CanAuthorize { get; set; }
        public bool CanCancel { get; set; }
        public bool DepartmentOwner { get; set; }
        public string Provider { get; set; }
        public string POReference { get; set; }
        public int? POId { get; set; }
        public string REReference { get; set; }
        public int? REId { get; set; }
        public string Police { get; set; }
        public bool IVA { get; set; }
        public string PolicyFolio { get; set; } 
        public List<RequisitionItemVM> Item { get; set; }
        public List<RequisitionFileVM> Req_File { get; set; }
        public bool SuggestedPriceByGroup { get; set; }
        public bool CostCenterActive { get; set; }
        public bool DisabledDepartament { get; set; }
        
        
        public RequisitionVM(Requisition r)
        {
            HelpRequisitionVM.Fill(this, r);

            List<RequisitionItemVM> Item = new List<RequisitionItemVM>();
            if (r.RequisitionItem != null)
                foreach (var item in r.RequisitionItem)
                    Item.Add(new RequisitionItemVM(item));
            this.Item = Item;
        }

        public RequisitionVM(Requisition r, bool Admin, IEnumerable<int> DepartmentOwnerIds)
        {
            HelpRequisitionVM.Fill(this, r);

            this.DepartmentOwner = false;

            if (Admin)
                this.CanAuthorize = true;
            else
            {
                if (DepartmentOwnerIds.Contains(r.Cat_DepartmentId_FK))
                {
                    this.DepartmentOwner = true;
                    this.CanAuthorize = true;
                }
                else
                    this.CanAuthorize = false;
            }

            List<RequisitionItemVM> Item = new List<RequisitionItemVM>();
            if (r.RequisitionItem != null)
                foreach (var item in r.RequisitionItem)
                    Item.Add(new RequisitionItemVM(item));
            this.Item = Item;

            List<RequisitionFileVM> File = new List<RequisitionFileVM>();
            if (r.RequisitionFile != null)
                foreach (var item in r.RequisitionFile)
                    File.Add(new RequisitionFileVM(item));
            this.Req_File = File;

            this.SuggestedPriceByGroup = r.Group.SuggestPriceOnRequest;//this.Item.Any(a=>a.Subgroup.Where(b=>b.))  this.Item.Any(a => a.SuggestPrice != null);
            this.CostCenterActive = r.Company.CompanySystemAlteration.CostCenter;
            
        }

        public RequisitionVM(Requisition r, bool Admin, IEnumerable<int> DepartmentOwnerIds, bool Report, List<PolicyItemReQ> _PolicyRepository)
        {
            HelpRequisitionVM.Fill(this, r);

            this.DepartmentOwner = false;

            if (Admin)
                this.CanAuthorize = true;
            else
            {
                if (DepartmentOwnerIds.Contains(r.Cat_DepartmentId_FK))
                {
                    this.DepartmentOwner = true;
                    this.CanAuthorize = true;
                }
                else
                    this.CanAuthorize = false;
            }

            List<RequisitionItemVM> Item = new List<RequisitionItemVM>();
            if (r.RequisitionItem != null)
                foreach (var item in r.RequisitionItem)
                    Item.Add(new RequisitionItemVM(item, Report));
            this.Item = Item;

            List<RequisitionFileVM> File = new List<RequisitionFileVM>();
            if (r.RequisitionFile != null)
                foreach (var item in r.RequisitionFile)
                    File.Add(new RequisitionFileVM(item));
            this.Req_File = File;

            if (this.REId != null)
                if(_PolicyRepository.Any(s => s.ReferenceId == this.REId && s.Sys_PolicyProcessTypeId_FK == 120))
                this.PolicyFolio = _PolicyRepository.Single(s => s.ReferenceId == this.REId && s.Sys_PolicyProcessTypeId_FK == 120).Folio+"";
        }
        public RequisitionVM(Requisition r, bool ForQuotation)
        {
            HelpRequisitionVM.Fill(this, r);

            List<RequisitionItemVM> Item = new List<RequisitionItemVM>();
            if (r.RequisitionItem != null)
                foreach (var item in r.RequisitionItem.Where(a => a.Qtn_QuotationId_FK == null))
                    Item.Add(new RequisitionItemVM(item));
            this.Item = Item;
        }

        public RequisitionVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new RequisitionVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

    public class PolicyItemReQ
    {
        public PolicyItemReQ() { }
        public int ReferenceId { get; set; }
        public int Sys_PolicyProcessTypeId_FK { get; set; }
        public int Folio { get; set; }


    }

    public static class HelpRequisitionVM
    {
        public static void Fill(this RequisitionVM vm, Requisition r)
        {
            vm.Id = r.Id;
            vm.Folio = r.Folio;
            vm.PrefixFolio = string.Format("{0}{1}", r.Company.CompanyStartFolio.PrefixRequisition, r.Folio);
            vm.StatusId = r.Sys_PurchaseStatusId_FK;
            vm.Created_User = r.User_Created_User.FullName;
            vm.Created_Date = r.Created_Date;
            vm.RequiredDate = r.RequiredDate;
            vm.LocationId = r.Cat_LocationId_FK;
            vm.Location = string.Format("{0} | {1}", r.Location.Code, r.Location.Name);
            vm.DepartmentId = r.Cat_DepartmentId_FK;
            vm.Department = string.Format("{0} | {1}", r.Department.Code, r.Department.Name);
            vm.GroupId = r.Cat_GroupId_FK;
            vm.Group = string.Format("{0} | {1}", r.Group.Code, r.Group.Name);
            vm.OrderReference = r.OrderReference;
            vm.Observations = r.Observations;

            if (r.OrderReference)
            {
                if (r.SA_SaleId_FK != null)
                {
                    vm.Reference = r.Sale.Folio;
                    vm.SaleOrderReference = string.Format("{0}{1}", r.Sale.Company.CompanyStartFolio.PrefixSale, r.Sale.Folio);
                    vm.SaleId = r.SA_SaleId_FK; ;
                    vm.Customer = string.Format("{0} | {1}", r.Sale.Customer.Code, r.Sale.Customer.Name);
                }
            }
            if (r.RequisitionItem.Any(s => s.PurchaseOrderItem != null))
            {  
                var poI = r.RequisitionItem.Where(s => s.PurchaseOrderItem != null).Select(s => s.PurchaseOrderItem).FirstOrDefault();
                if (poI.PurchaseOrder != null)
                {
                    try
                    {
                        var po = r.RequisitionItem.Where(s => s.PurchaseOrderItem != null).Select(s => s.PurchaseOrderItem.PurchaseOrder).FirstOrDefault();
                        if (po != null)
                        {
                            vm.POReference = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
                            vm.POId = po.Id;
                            vm.Provider = po.Provider.Name;
                            vm.IVA = po.Provider.Foreign == true ? false : true;
                        }
                    }
                    catch
                    { }
                }
                if (poI.ReceptionItem != null)
                {
                    var RE = poI.ReceptionItem.FirstOrDefault();

                    if (RE != null)
                    {
                        vm.REId = RE.RE_ReceptionId_FK;
                        vm.REReference = string.Format("{0}{1}", poI.PurchaseOrder.Company.CompanyStartFolio.PrefixReception, RE.Reception.Folio);
                    }
                }
            }

            if (r.Authorized_Admin_UserId_FK != null)
            {
                vm.Authorized_UserId = r.Authorized_Admin_UserId_FK;
                vm.Authorized_User = r.User_Authorized_User.FullName;
                vm.Authorized_Date = r.Authorized_Date;
                vm.Authorized_Comments = r.Authorized_Comments;
            }

            vm.CanCancel = false;
            if (r.Sys_PurchaseStatusId_FK != 4)
                if (r.RequisitionItem.Any(a => a.Qtn_QuotationId_FK == null))
                    vm.CanCancel = true;
        }
    }
}