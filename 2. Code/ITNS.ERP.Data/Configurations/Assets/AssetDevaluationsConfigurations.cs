
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AssetDevaluationsConfigurations : EntityTypeConfiguration<AssetDevaluations>
    {
        public AssetDevaluationsConfigurations()
        {
            this.ToTable("Tb_AssetDevaluations");
            this.HasKey(m => m.Id); 

            this.HasRequired(a => a.Assets)
                .WithMany(a => a.AssetDevaluations)
                .HasForeignKey(a => a.AssetsId_FK);
             
            this.Property(u => u.Year).IsRequired();
            this.Property(u => u.Month).IsRequired();
            this.Property(u => u.Devaluation).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.AccumulateDevaluation).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ValueBooks).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.DateApplication).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}