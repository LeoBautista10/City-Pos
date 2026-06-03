using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Production.MonthlyClosings;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.MonthlyClosings
{
    public class MonthlyClosureVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public DateTime ClosingDate_Start { get; set; }
        public DateTime ClosingDate_End { get; set; }
        public decimal TotalPlanning { get; set; }
        public decimal StandardTotalMaterial { get; set; }
        public decimal StandardTotalMachine { get; set; }
        public decimal StandardTotalMan { get; set; }
        public decimal StandardTotal { get; set; }
        public decimal? RealTotalMaterial { get; set; }
        public decimal? RealTotalMachine { get; set; }
        public decimal? RealTotalMan { get; set; }
        public decimal? RealTotal { get; set; }
        public decimal? ExtraTotalMaterial { get; set; }
        public decimal? ExtraTotalMachine { get; set; }
        public decimal? ExtraTotalMan { get; set; }
        public decimal? ExtraTotal { get; set; }
        public bool NoData { get; set; }
        public DateTime Date { get; set; }
        public string User { get; set; }
        public bool Closed { get; set; }


        public MonthlyClosureVM(MonthlyClosure mc)
        {
            this.Id = mc.Id;
            this.Year = mc.Year;
            this.Month = mc.Month;
            this.ClosingDate_Start = new DateTime(mc.Year, mc.Month, 1);
            this.ClosingDate_End = this.ClosingDate_Start.AddMonths(1).AddDays(-1);
            this.TotalPlanning = mc.TotalPlanning;
            this.StandardTotalMaterial = mc.StandardTotalMaterial;
            this.StandardTotalMachine = mc.StandardTotalMachine;
            this.StandardTotalMan = mc.StandardTotalMan;
            this.StandardTotal = mc.StandardTotal;
            this.RealTotalMaterial = mc.RealTotalMaterial;
            this.RealTotalMachine = mc.RealTotalMachine;
            this.RealTotalMan = mc.RealTotalMan;
            this.RealTotal = mc.RealTotal;
            this.ExtraTotalMaterial = mc.ExtraTotalMaterial;
            this.ExtraTotalMachine = mc.ExtraTotalMachine;
            this.ExtraTotalMan = mc.ExtraTotalMan;
            this.ExtraTotal = mc.ExtraTotal;
            this.Closed = mc.Closed;

            if (mc.Modified_User != null)
            {
                this.User = mc.User_Modified.FullName;
                this.Date = mc.Modified_Date.Value;
            }
            else
            {
                this.User = mc.User_Created.FullName;
                this.Date = mc.Created_Date;
            }
        }

        public MonthlyClosureVM(int Year, int Month, IEnumerable<PlanningClose> mc)
        {
            this.Year = Year;
            this.Month = Month;
            this.TotalPlanning = mc.Count();
            this.StandardTotalMaterial = Math.Round(mc.Sum(a => a.TotalMaterial), 2);
            this.RealTotalMaterial = this.StandardTotalMaterial;
            this.ExtraTotalMaterial = 0;
            this.StandardTotalMachine = Math.Round(mc.Sum(a => a.TotalMachine), 2);
            this.StandardTotalMan = Math.Round(mc.Sum(a => a.TotalMan), 2);
            this.RealTotalMachine = this.StandardTotalMachine;
            this.RealTotalMan = this.StandardTotalMan;
            this.StandardTotal = Math.Round(mc.Sum(a => a.Total), 2);
            this.NoData = false;
        }

        public MonthlyClosureVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new MonthlyClosureVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}