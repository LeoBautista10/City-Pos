using ITNS.ERP.Model; 
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MenuConfigurations : EntityTypeConfiguration<Menu>
    {
        public MenuConfigurations()
        {
            this.ToTable("Tb_Admin_Menu");
            this.HasKey(m => m.Id);

            this.HasOptional(m => m.ParentMenu)
                .WithMany(m => m.ChildrenMenu)
                .HasForeignKey(m => m.ParentId);
                
            
            this.Property(u => u.Icon).IsOptional().HasMaxLength(120);
            this.Property(u => u.Url).IsRequired().HasMaxLength(120);
            this.Property(u => u.ParentId).IsOptional();
            this.Property(u => u.Order).IsRequired();
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.Es_mx).IsOptional().HasMaxLength(120);
            this.Property(u => u.En_us).IsOptional().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
