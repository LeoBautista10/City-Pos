using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Thicknesses
{
    public class Warehouse_Thicknesses_ItemVM
    {
        public int Plate { get; set; }
        public int Index { get; set; }
        public decimal Reading_A { get; set; }
        public decimal Reading_B { get; set; }
        public decimal Reading_C { get; set; }
        public DateTime Date { get; set; }


        public Warehouse_Thicknesses_ItemVM(Warehouse_ThicknessesItem wti)
        {
            this.Plate = wti.Plate;
            this.Index = wti.Index;
            this.Reading_A = wti.Reading_A;
            this.Reading_B = wti.Reading_B;
            this.Reading_C = wti.Reading_C;
            this.Date = wti.Created_Date;
        }

        public Warehouse_Thicknesses_ItemVM(Warehouse_Thicknesses_Historical wth)
        {
            this.Plate = wth.Plate;
            this.Index = wth.Index;
            this.Reading_A = wth.Reading_A;
            this.Reading_B = wth.Reading_B;
            this.Reading_C = wth.Reading_C;
            this.Date = wth.Created_Date;
        }

        public Warehouse_Thicknesses_ItemVM() { }
    }
}