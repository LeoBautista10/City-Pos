
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MachineConfigurations : EntityTypeConfiguration<Machine>
    {
        public MachineConfigurations()
        {
            this.ToTable("Tb_Cat_Machine");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Machine)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Process)
                .WithMany(a => a.Machine)
                .HasForeignKey(a => a.Cat_ProcessId_FK);

            this.HasRequired(a => a.Location)
                .WithMany(a => a.Machine)
                .HasForeignKey(a => a.Cat_LocationId_FK);

            this.HasOptional(m => m.LaborAndIndirectCosts)
                .WithRequired(m => m.Machine);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.HourDefault).IsRequired();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}