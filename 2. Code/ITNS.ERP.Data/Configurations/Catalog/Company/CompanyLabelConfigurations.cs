
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanyLabelConfigurations : EntityTypeConfiguration<CompanyLabel>
    {
        public CompanyLabelConfigurations()
        {
            this.ToTable("Tb_Cat_CompanyLabel");
            this.HasKey(m => m.Id); 

            this.HasRequired(m => m.Company)
                .WithMany(m => m.CompanyLabel)
                .HasForeignKey(m => m.Cat_CompanyId_FK);
             
             
            this.Property(u => u.ArticleLabel1ES).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel2ES).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel3ES).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel4ES).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel5ES).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel6ES).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel7ES).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel8ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel9ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel10ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel11ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel12ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel13ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel14ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel15ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel16ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel17ES).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel18ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel19ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel20ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel21ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel22ES).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel23ES).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel1EN).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel2EN).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel3EN).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel4EN).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel5EN).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel6EN).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel7EN).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel8EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel9EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel10EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel11EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel12EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel13EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel14EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel15EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel16EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel17EN).IsOptional().HasMaxLength(300);

            this.Property(u => u.ArticleLabel18EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel19EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel20EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel21EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel22EN).IsOptional().HasMaxLength(300);
            this.Property(u => u.ArticleLabel23EN).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
