using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.SampleApplication
{
    public class SampleApplicationMaterialConfigurations : EntityTypeConfiguration<SampleApplicationMaterial>
    {
        public SampleApplicationMaterialConfigurations()
        {
            this.ToTable("Tb_Sam_SampleApplication_Material");
            this.HasKey(m => new { m.SampleApplicationId_FK, m.ArticleId_FK });

            this.HasRequired(c => c.Article)
                    .WithMany(c => c.SampleApplicationMaterial)
                    .HasForeignKey(c => c.ArticleId_FK);

            this.HasRequired(c => c.SampleApplication)
                 .WithMany(c => c.SampleApplicationMaterial)
                 .HasForeignKey(c => c.SampleApplicationId_FK);

            this.Property(m => m.BatchOfMaterial).IsOptional().HasMaxLength(120);
            this.Property(m => m.ConsumedAmount).IsOptional();
            this.Property(m => m.Observation).IsOptional().HasMaxLength(250);
            this.Property(m => m.InStock).IsOptional();
            this.Property(m => m.DateScheduled).IsOptional();
            this.Property(m => m.DateReceived).IsOptional();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
