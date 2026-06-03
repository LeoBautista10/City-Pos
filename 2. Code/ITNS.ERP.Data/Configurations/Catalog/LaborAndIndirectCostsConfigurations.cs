using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class LaborAndIndirectCostsConfigurations : EntityTypeConfiguration<LaborAndIndirectCosts>
    {
        public LaborAndIndirectCostsConfigurations()
        {
            this.ToTable("Tb_Cat_LaborAndIndirectCosts");
            this.HasKey(m => m.Cat_MachineId_FK);

            this.HasRequired(s => s.User_Created)
                .WithMany(c => c.LaborAndIndirectCosts_Created)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(s => s.User_Modified)
                .WithMany(c => c.LaborAndIndirectCosts_Modified)
                .HasForeignKey(c => c.Modified_User);

            this.Property(c => c.MachineHourCost).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ManHourCost).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
