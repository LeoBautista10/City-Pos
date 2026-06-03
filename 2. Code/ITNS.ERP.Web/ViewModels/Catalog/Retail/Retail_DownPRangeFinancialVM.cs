using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using ITNS.ERP.Web.Validations.Catalog.Retail;
using ITNS.ERP.Web.Helpers;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class Retail_DownPRangeFinancialVM: IValidatableObject
    {
        public int? Id { get; set; }
        public int? Retail_DownPaymentRangesId { get; set; }
        public decimal Retail_DownPaymentRange_Min { get; set; }
        public decimal Retail_DownPaymentRange_Max { get; set; }
        public FinancialCompanies? Financial { get; set; }
        public string FinancialTxt { get; set; }

        public bool DiscountPercentage_Amount { get; set; } = true;//True=percentage, False=Amount
        public decimal? PercentageDiscount { get; set; }
        public decimal? Coupon { get; set; }
        public bool NoExpirationDate { get; set; }
        public bool Active { get; set; }
        public string Description { get; set; }
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public DateTime? CreateDate { get; set; }
        public bool AnyWarehouse { get; set; }
        public List<SelectListItem>  Models { get; set; }
        public List<Retail_DownPRangeFinancialWHSVM> Warehouses { get; set; } = new List<Retail_DownPRangeFinancialWHSVM>();

        public Retail_DownPRangeFinancialVM(Model.Retail_DownPRangeFinancial retail_DownP, bool FromIndex=false)
        {

            this.Id = retail_DownP.Id;
            this.Retail_DownPaymentRangesId = retail_DownP.Retail_DownPaymentRangesId_FK;
            this.Retail_DownPaymentRange_Min = retail_DownP.Retail_DownPaymentRanges.Min;
            this.Retail_DownPaymentRange_Max = retail_DownP.Retail_DownPaymentRanges.Max;
            this.Financial = retail_DownP.Financial;
            this.FinancialTxt = this.Financial.GetDisplayName();
            this.PercentageDiscount = retail_DownP.PercentageDiscount;
            this.Coupon = retail_DownP.Coupon;
            this.Active = retail_DownP.Active;
            this.Description = retail_DownP.Description;
            this.CreateDate = retail_DownP.Created_Date;
            this.DateStart = retail_DownP.DateStart;
            this.DateEnd = retail_DownP.DateEnd;
            this.DiscountPercentage_Amount = retail_DownP.DiscountPercentage_Amount;
            this.NoExpirationDate = (this.DateStart == null && this.DateEnd == null);
            AnyWarehouse = retail_DownP.Retail_DownPRangeFinancialWhs.Any();

            if (FromIndex==false)
            {
                if (retail_DownP.Retail_DownPRangeFinancialWhs.Any())
                    Warehouses = retail_DownP.Retail_DownPRangeFinancialWhs.Select(a => new Retail_DownPRangeFinancialWHSVM(a)).ToList(); ;

                if (retail_DownP.Retail_DownPRangeFinancialModels.Any())
                {
                    this.Models = retail_DownP.Retail_DownPRangeFinancialModels.Select(a => new SelectListItem()
                    {
                        Value = a.Cat_ModelId_FK.ToString(),
                        Text = a.Model.Name,
                        Selected = true
                    }).ToList();
                }

            }
            
            
        }
        public Retail_DownPRangeFinancialVM()
        {

        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {

            return new Retail_DownPRangeFinancialVMValidator()
                                                 .Validate(this)
                                                 .Errors
                                                 .Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));

        }

    }

    public class Retail_DownPRangeFinancialWHSVM
    {
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public bool Enable { get; set; }

        public int? DivisionId { get; set; }
        public int? ZoneId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }
        public int? PlazaId { get; set; }
        public int? BranchClassificationId { get; set; }
        public int? BranchTypeId { get; set; }

        public Retail_DownPRangeFinancialWHSVM(Model.Warehouse w) {
            this.WarehouseId = w.Id;
            this.Warehouse = string.Format("{0} | {1}", w.Code, w.Name);
            this.Enable = false;

            this.DivisionId = w.Cat_DivisionId_FK;
            this.ZoneId = w.Cat_ZoneId_FK;
            this.StateId = w.City.Cat_StateId_FK;
            this.CityId = w.Cat_CityId_FK;
            this.PlazaId = w.Cat_PlazaId_FK;
            this.BranchClassificationId = w.Cat_BranchClassificationId_FK;
            this.BranchTypeId = w.Cat_BranchTypeId_FK;


        }

        public Retail_DownPRangeFinancialWHSVM(Model.Retail_DownPRangeFinancialWhs w)
        {
            
            this.WarehouseId = w.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}", w.Warehouse.Code, w.Warehouse.Name);
            this.Enable = true;

            this.DivisionId = w.Warehouse.Cat_DivisionId_FK;
            this.ZoneId = w.Warehouse.Cat_ZoneId_FK;
            this.StateId = w.Warehouse.City.Cat_StateId_FK;
            this.CityId = w.Warehouse.Cat_CityId_FK;
            this.PlazaId = w.Warehouse.Cat_PlazaId_FK;
            this.BranchClassificationId = w.Warehouse.Cat_BranchClassificationId_FK;
            this.BranchTypeId = w.Warehouse.Cat_BranchTypeId_FK;

        }

        
        public Retail_DownPRangeFinancialWHSVM() { }
    }

   



}
