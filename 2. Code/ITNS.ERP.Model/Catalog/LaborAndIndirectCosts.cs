namespace ITNS.ERP.Model
{
    public class LaborAndIndirectCosts : CommonTableTracking
    {
        public LaborAndIndirectCosts()
        {
        }

        public int Cat_MachineId_FK { get; set; }
        public decimal MachineHourCost { get; set; }
        public decimal ManHourCost { get; set; }


        public virtual Machine Machine { get; set; }
        public virtual User User_Created { get; set; }
        public virtual User User_Modified { get; set; }
    }
}
