
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Label_ArtIconConfigurations : EntityTypeConfiguration<Label_ArtIcon>
    {
        public Label_ArtIconConfigurations()
        {
            this.ToTable("Tb_Cat_Label_ArtIcon");
            this.HasKey(m => new { m.Cat_ArticleId_FK, m.Cat_Label_IconId_FK });

            this.HasRequired(a => a.Article)
                .WithMany(a => a.Label_ArtIcon)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(a => a.Label_Icon)
                .WithMany(a => a.Label_ArtIcon)
                .HasForeignKey(a => a.Cat_Label_IconId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
