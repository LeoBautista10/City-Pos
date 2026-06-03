using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class IncotermConfigurations : EntityTypeConfiguration<Incoterm>
    {
        public IncotermConfigurations()
        {
            this.ToTable("Tb_Cat_Incoterm");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            { m.Code
            }).IsUnique();
             

            this.Property(c => c.Code).IsRequired().HasMaxLength(3);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.ShipTo).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
