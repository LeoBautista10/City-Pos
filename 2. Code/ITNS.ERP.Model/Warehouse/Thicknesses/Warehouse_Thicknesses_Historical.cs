namespace ITNS.ERP.Model
{
    public class Warehouse_Thicknesses_Historical : CommonTableTrackingWithId
    {
        public int WHS_ThicknessesId_FK { get; set; }
        public int Plate { get; set; }
        public int Index { get; set; }
        public decimal Reading_A { get; set; }
        public decimal Reading_B { get; set; }
        public decimal Reading_C { get; set; }


        public virtual Warehouse_Thicknesses Warehouse_Thicknesses { get; set; }
    }
}
