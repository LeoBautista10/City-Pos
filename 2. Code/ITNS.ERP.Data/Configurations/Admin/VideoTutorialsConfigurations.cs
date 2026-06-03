using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class VideoTutorialsConfigurations : EntityTypeConfiguration<VideoTutorials>
    {
        public VideoTutorialsConfigurations()
        {
            this.ToTable("Tb_Admin_VideoTutorials");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Code).IsUnique();

            this.HasOptional(m => m.ParentVideoTutorials)
                .WithMany(m => m.ChildrenVideoTutorials)
                .HasForeignKey(m => m.ParentId);

            this.Property(u => u.ParentId).IsOptional();
            this.Property(a => a.Code).IsRequired();
            this.Property(a => a.Name).IsRequired().HasMaxLength(120);
            this.Property(a => a.Description).IsOptional().HasMaxLength(300);
            this.Property(a => a.NameFile).IsOptional().HasMaxLength(300); ;
            this.Property(u => u.Order).IsRequired();
            this.Property(u => u.Active).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}

