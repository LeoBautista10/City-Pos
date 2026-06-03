
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Requisition_ManualArticleConfigurations : EntityTypeConfiguration<Requisition_ManualArticle>
    {
        public Requisition_ManualArticleConfigurations()
        {
            this.ToTable("Tb_Req_ManualArticle");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.UnitOfMeasure)
                .WithMany(a => a.Requisition_ManualArticle)
                .HasForeignKey(a => a.Cat_UnitOfMeasureId_FK);

            this.Property(u => u.Name).IsRequired().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}