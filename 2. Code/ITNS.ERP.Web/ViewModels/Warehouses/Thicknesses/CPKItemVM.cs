using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Thicknesses
{
    public class CPKItemVM
    {
        public int Plate { get; set; }
        public int Index { get; set; }
        public decimal LS { get; set; }
        public decimal LI { get; set; }
        public decimal Medidori_A { get; set; }
        public bool OutOfRange_A { get; set; }
        public decimal Medidori_B { get; set; }
        public bool OutOfRange_B { get; set; }
        public decimal Medidori_C { get; set; }
        public bool OutOfRange_C { get; set; }


        public CPKItemVM(Warehouse_ThicknessesItem ti, decimal LS, decimal LI)
        {
            this.Plate = ti.Plate;
            this.Index = ti.Index;
            this.LS = LS;
            this.LI = LI;

            this.Medidori_A = ti.Reading_A;
            if (Medidori_A > LS || Medidori_A < LI)
                OutOfRange_A = true;

            this.Medidori_B = ti.Reading_B;
            if (Medidori_B > LS || Medidori_B < LI)
                OutOfRange_B = true;

            this.Medidori_C = ti.Reading_C;
            if (Medidori_C > LS || Medidori_C < LI)
                OutOfRange_C = true;
        }

        public CPKItemVM() { }
    }
}