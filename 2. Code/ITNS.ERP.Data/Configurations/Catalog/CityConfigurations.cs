using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CityConfigurations : EntityTypeConfiguration<City>
    {
        public CityConfigurations()
        {
            this.ToTable("Tb_Cat_City");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_StateId_FK
                ,m.Code
            }).IsUnique();

            this.HasRequired(s => s.State)
                .WithMany(c => c.City)
                .HasForeignKey(c => c.Cat_StateId_FK);
            
            this.Property(c => c.Code).IsRequired().HasMaxLength(20);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.Head).IsRequired().HasMaxLength(120);
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.SAT_Code).IsOptional().HasMaxLength(10);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
