using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningCloseConfigurations : EntityTypeConfiguration<PlanningClose>
    {
        public PlanningCloseConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningClose");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PlanningHead)
                .WithMany(c => c.PlanningClose)
                .HasForeignKey(c => c.Pln_PlanningHeadId_FK);

            this.HasRequired(s => s.User)
                .WithMany(c => c.PlanningClose)
                .HasForeignKey(c => c.Created_User);

            this.Property(c => c.Quantity).IsRequired();
            this.Property(c => c.TotalMaterial).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.TotalMachine).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.TotalMan).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.UnitCost).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.RealTotalMaterial).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.RealTotalMachine).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.RealTotalMan).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.RealTotal).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.RealUnitCost).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
