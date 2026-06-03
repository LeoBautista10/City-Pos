using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Thicknesses
{
    public class CPKVM
    {
        public decimal Constant { get; set; }
        public decimal StandardDeviation { get; set; }
        public decimal LS { get; set; }
        public decimal LI { get; set; }
        public decimal CP { get; set; }
        public decimal CPU { get; set; }
        public decimal CPL { get; set; }
        public decimal CPK { get; set; }
        public decimal Averages_A { get; set; }
        public decimal Ranges_A { get; set; }
        public decimal Averages_B { get; set; }
        public decimal Ranges_B { get; set; }
        public decimal Averages_C { get; set; }
        public decimal Ranges_C { get; set; }
        public decimal AverageAverages { get; set; }
        public decimal AverageRanges { get; set; }
        public IEnumerable<CPKItemVM> Item { get; set; }


        public CPKVM(Warehouse_Thicknesses t, IEnumerable<int> Plates, IEnumerable<Warehouse_Thicknesses_ConstantsForChart> CPK_Constants)
        {
            this.LS = t.ToleranceB;
            this.LI = t.ToleranceA;

            ICollection<CPKItemVM> Item = new List<CPKItemVM>();
            if (t.Warehouse_ThicknessesItem != null)
                foreach (var item in t.Warehouse_ThicknessesItem.Where(a => Plates.Contains(a.Plate)).OrderBy(a => a.Plate).ThenBy(a => a.Index))
                    Item.Add(new CPKItemVM(item, this.LS, this.LI));
            this.Item = Item;

            this.Averages_A = Item.Average(a => a.Medidori_A);
            this.Averages_B = Item.Average(a => a.Medidori_B);
            this.Averages_C = Item.Average(a => a.Medidori_C);

            this.Ranges_A = Item.Max(a => a.Medidori_A) - Item.Min(a => a.Medidori_A);
            this.Ranges_B = Item.Max(a => a.Medidori_B) - Item.Min(a => a.Medidori_B);
            this.Ranges_C = Item.Max(a => a.Medidori_C) - Item.Min(a => a.Medidori_C);

            this.AverageAverages = (this.Averages_A + this.Averages_B + Averages_C) / 3;
            this.AverageRanges = (this.Ranges_A + this.Ranges_B + Ranges_C) / 3;

            this.Constant = CPK_Constants.Where(a => a.Number == Item.Count()).Select(a => a.Constants).DefaultIfEmpty(0).FirstOrDefault();
            this.StandardDeviation = this.AverageRanges / Constant;
            this.CP = (this.LS - this.LI) / (6 * this.StandardDeviation);
            this.CPU = (this.LS - this.AverageAverages) / (3 * this.StandardDeviation);
            this.CPL = (this.AverageAverages - this.LI) / (3 * this.StandardDeviation);
            if (this.CPU < this.CPL)
                this.CPK = this.CPU;
            else
                this.CPK = this.CPL;
        }

        public CPKVM() { }
    }
}