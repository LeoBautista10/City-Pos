using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MonthlyClosureConfigurations : EntityTypeConfiguration<MonthlyClosure>
    {
        public MonthlyClosureConfigurations()
        {
            this.ToTable("Tb_Pln_MonthlyClosure");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Year
                ,m.Month
            });

            this.HasRequired(s => s.Company)
                .WithMany(c => c.MonthlyClosure)
                .HasForeignKey(c => c.Cat_CompanyId_FK);

            this.HasRequired(s => s.User_Created)
                .WithMany(c => c.MonthlyClosure_Created)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(s => s.User_Modified)
                .WithMany(c => c.MonthlyClosure_Modified)
                .HasForeignKey(c => c.Modified_User);

            this.Property(c => c.Year).IsRequired();
            this.Property(c => c.Month).IsRequired();
            this.Property(c => c.TotalPlanning).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.StandardTotalMaterial).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.StandardTotalMachine).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.StandardTotalMan).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.StandardTotal).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.RealTotalMaterial).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.RealTotalMachine).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.RealTotalMan).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.RealTotal).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExtraTotalMaterial).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExtraTotalMachine).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExtraTotalMan).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExtraTotal).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Closed).IsRequired();
            this.Property(c => c.PolicyDate).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}