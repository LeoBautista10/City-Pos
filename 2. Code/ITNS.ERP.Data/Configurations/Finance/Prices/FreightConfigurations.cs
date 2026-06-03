using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class FreightConfigurations : EntityTypeConfiguration<Freight>
    {
        public FreightConfigurations()
        {
            this.ToTable("Tb_Cat_Freight");
            this.HasKey(m => m.Id);
            this.Property(c => c.Id);


            this.HasRequired(s => s.Destination)
                .WithMany(c => c.DFreight)
                .HasForeignKey(c => c.DCityId_FK);

            this.HasRequired(s => s.Origen)
                .WithMany(c => c.OFreight)
                .HasForeignKey(c => c.OCityId_FK);

            this.Property(c => c.Payment).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Outbound).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
