using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ImportConfigurations : EntityTypeConfiguration<Import>
    {
        public ImportConfigurations()
        {
            this.ToTable("Tb_Cat_Import");
            this.HasKey(m => m.Id);
            this.Property(c => c.Id);


            this.HasRequired(s => s.City)
                .WithMany(c => c.Import)
                .HasForeignKey(c => c.CityId_FK);

            this.HasRequired(s => s.Group)
                .WithMany(c => c.Import)
                .HasForeignKey(c => c.GroupId_FK);

            this.Property(c => c.Payment).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
