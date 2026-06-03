using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningMaterialConfigurations : EntityTypeConfiguration<PlanningMaterial>
    {
        public PlanningMaterialConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningMaterial");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Article)
                .WithMany(c => c.PlanningMaterial)
                .HasForeignKey(c => c.Cat_ArticleId_FK);

            this.HasRequired(s => s.PlanningHead)
                .WithMany(c => c.PlanningMaterial)
                .HasForeignKey(c => c.Pln_PlanningHeadId_FK);
              
            this.Property(c => c.QtyPize).IsRequired().HasPrecision(18, 6);
             

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
