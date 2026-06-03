using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_PolGroupConfigurations : EntityTypeConfiguration<Trav_PolGroup>
    {
        public Trav_PolGroupConfigurations()
        {
            this.ToTable("Tb_Trav_PolGroup");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Trav_Card)
                .WithMany(a => a.Trav_PolGroup)
                .HasForeignKey(a => a.Trav_CardId_FK);

            this.Property(u => u.DatePolicy).IsRequired(); 


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}